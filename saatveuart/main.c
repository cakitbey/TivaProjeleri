#include "stdint.h"
#include "stdbool.h"
#include "inc/hw_types.h"
#include "inc/hw_memmap.h"
#include "inc/hw_ints.h"
#include "inc/hw_uart.h"
#include "driverlib/sysctl.h"
#include "driverlib/gpio.h"
#include "driverlib/pin_map.h"
#include "driverlib/sysctl.c"
#include "driverlib/timer.h"
#include "driverlib/timer.c"
#include "driverlib/interrupt.h"
#include "driverlib/uart.h"

#define LCD_PORT    GPIO_PORTB_BASE
#define LCD_RS      GPIO_PIN_0
#define LCD_E       GPIO_PIN_1
#define LCD_DATA    (GPIO_PIN_4 | GPIO_PIN_5 | GPIO_PIN_6 | GPIO_PIN_7)

volatile int sn, dk, sa;

char rxBuf[32];      // gelen karakterlerin toplandýðý dizi
uint8_t rxIdx = 0;   // dizide sýradaki boþ kutu

/* ---------------- LCD (seninkiler aynen) ---------------- */
void bekle_ms(uint32_t ms) { SysCtlDelay((SysCtlClockGet() / 3000) * ms); }
void LCD_Yarim(uint8_t veri)
{
    GPIOPinWrite(LCD_PORT, LCD_DATA, veri & 0xF0);
    GPIOPinWrite(LCD_PORT, LCD_E, LCD_E);
    SysCtlDelay(40);
    GPIOPinWrite(LCD_PORT, LCD_E, 0);
    SysCtlDelay(40);
}
void LCD_Komut(uint8_t komut)
{
    GPIOPinWrite(LCD_PORT, LCD_RS, 0);
    LCD_Yarim(komut);
    LCD_Yarim(komut << 4);
    bekle_ms(2);
}
void LCD_Karakter(char c)
{
    GPIOPinWrite(LCD_PORT, LCD_RS, LCD_RS);
    LCD_Yarim(c);
    LCD_Yarim(c << 4);
    bekle_ms(2);
}
void LCD_Yazi(const char *s) { while (*s) LCD_Karakter(*s++); }
void LCD_Git(uint8_t satir, uint8_t sutun) {
    if (satir == 1) LCD_Komut(0x80 + sutun);
    else            LCD_Komut(0xC0 + sutun);
}
void LCD_Baslat(void)
{
    bekle_ms(20);
    GPIOPinWrite(LCD_PORT, LCD_RS, 0);
    LCD_Yarim(0x30); bekle_ms(5);
    LCD_Yarim(0x30); bekle_ms(5);
    LCD_Yarim(0x30); bekle_ms(5);
    LCD_Yarim(0x20); bekle_ms(5);
    LCD_Komut(0x28);
    LCD_Komut(0x0C);
    LCD_Komut(0x06);
    LCD_Komut(0x01);
}
void LCD_Temizle(){ LCD_Komut(0x01); }

/* ---------------- UART ---------------- */
void UART0_Baslat(void)
{
    SysCtlPeripheralEnable(SYSCTL_PERIPH_UART0);
    SysCtlPeripheralEnable(SYSCTL_PERIPH_GPIOA);
    GPIOPinConfigure(GPIO_PA0_U0RX);
    GPIOPinConfigure(GPIO_PA1_U0TX);
    GPIOPinTypeUART(GPIO_PORTA_BASE, GPIO_PIN_0 | GPIO_PIN_1);
    UARTConfigSetExpClk(UART0_BASE, SysCtlClockGet(), 9600,
        UART_CONFIG_WLEN_8 | UART_CONFIG_STOP_ONE | UART_CONFIG_PAR_NONE);
    UARTEnable(UART0_BASE);
}

void SaatiYaz(void)
{
    int h, m, s;
    IntMasterDisable();
    h = sa; m = dk; s = sn;
    IntMasterEnable();

    LCD_Git(1, 0);
    LCD_Karakter('0' + h / 10);
    LCD_Karakter('0' + h % 10);
    LCD_Karakter(':');
    LCD_Karakter('0' + m / 10);
    LCD_Karakter('0' + m % 10);
    LCD_Karakter(':');
    LCD_Karakter('0' + s / 10);
    LCD_Karakter('0' + s % 10);
}

void timerkesmesifonk(){
    TimerIntClear(TIMER0_BASE, TIMER_TIMA_TIMEOUT);
    sn++;
    if(sn==60){
        dk++; sn=0;
        if(dk==60){
            sa++; dk=0;
            if(sa==24){
                sa=0;
            }
        }
    }
    SaatiYaz();
}

int main(void)
{
    SysCtlClockSet(SYSCTL_SYSDIV_5 | SYSCTL_USE_PLL | SYSCTL_XTAL_16MHZ | SYSCTL_OSC_MAIN); // 40 MHz

    SysCtlPeripheralEnable(SYSCTL_PERIPH_GPIOB);
    GPIOPinTypeGPIOOutput(LCD_PORT, LCD_RS | LCD_E | LCD_DATA);

    SysCtlPeripheralEnable(SYSCTL_PERIPH_TIMER0);
    IntEnable(INT_TIMER0A);
    TimerConfigure(TIMER0_BASE, TIMER_CFG_PERIODIC);
    TimerLoadSet(TIMER0_BASE, TIMER_A, SysCtlClockGet() - 1);
    TimerIntEnable(TIMER0_BASE, TIMER_TIMA_TIMEOUT);
    TimerIntRegister(TIMER0_BASE, TIMER_A, timerkesmesifonk);
    TimerEnable(TIMER0_BASE, TIMER_A);
    IntMasterEnable();

    sn = 0; dk = 0; sa = 0;

    LCD_Baslat();
    UART0_Baslat();

    while (1) {

        if (UARTCharsAvail(UART0_BASE)) {
            char c = (char)UARTCharGet(UART0_BASE);

            if (c != '\n' && rxIdx < 31) {          // mesaj bitmedi: diziye ekle
                rxBuf[rxIdx] = c;
                rxIdx++;
            }
            else {                                  // mesaj bitti
                rxBuf[rxIdx] = '\0';

                if (rxBuf[0] == '#') {              // saat ayarý:
                    int h = (rxBuf[1] - '0') * 10 + (rxBuf[2] - '0');
                    int m = (rxBuf[4] - '0') * 10 + (rxBuf[5] - '0');
                    int s = (rxBuf[7] - '0') * 10 + (rxBuf[8] - '0');

                    if (h < 24 && m < 60 && s < 60) {
                        IntMasterDisable();
                        sa = h; dk = m; sn = s-1;
                        IntMasterEnable();

                    }
                }
                else {                              // düz yazý: alta bas
                    rxBuf[16] = '\0';
                    LCD_Git(2, 0);
                    LCD_Yazi("                ");
                    LCD_Git(2, 0);
                    LCD_Yazi(rxBuf);
                }

                rxIdx = 0;
            }
        }
    }
}
