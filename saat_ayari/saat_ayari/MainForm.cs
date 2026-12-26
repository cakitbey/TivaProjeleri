using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;

namespace saat_ayari
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        void MainFormLoad(object sender, EventArgs e)
        {
            string[] portlar = SerialPort.GetPortNames();
    Array.Sort(portlar, delegate(string a, string b) {
        int x = int.Parse(a.Substring(3));
        int y = int.Parse(b.Substring(3));
        return x.CompareTo(y);   // küçükten büyüğe
    });
    cmbPort.Items.Clear();
    cmbPort.Items.AddRange(portlar);
    if (cmbPort.Items.Count > 0) cmbPort.SelectedIndex = 0;   // en düşük COM seçili        
        }

        void BtnAcClick(object sender, EventArgs e)
        {
            serialPort1.PortName = cmbPort.Text;
    		serialPort1.BaudRate = 9600;
    		serialPort1.Open();
        }

        void BtnKapatClick(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen) serialPort1.Close();
        }

        void BtnGonderClick(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen)
                serialPort1.Write(txtMesaj.Text + "\n");
        }

        void BtnSaatAyarlaClick(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen)
        serialPort1.Write("#" + txtMesajSaat.Text + "\n");
        }
		void serialPortReceiveDataReceived(object sender, SerialDataReceivedEventArgs e)
{
    try
    {
        string line = serialPort1.ReadLine().Trim();
        this.BeginInvoke(new MethodInvoker(delegate {
            serialPortReceive.Text = line;
        }));
    }
    catch { }
}
		
    }
}