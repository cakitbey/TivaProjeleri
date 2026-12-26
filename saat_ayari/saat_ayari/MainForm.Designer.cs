/*
 * Created by SharpDevelop.
 * User: Sevilay
 * Date: 27.11.2026
 * Time: 22:25
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace saat_ayari
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.cmbPort = new System.Windows.Forms.ComboBox();
			this.btnAc = new System.Windows.Forms.Button();
			this.btnKapat = new System.Windows.Forms.Button();
			this.txtMesaj = new System.Windows.Forms.TextBox();
			this.btnGonder = new System.Windows.Forms.Button();
			this.btnSaatAyarla = new System.Windows.Forms.Button();
			this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
			this.txtMesajSaat = new System.Windows.Forms.TextBox();
			this.serialPortReceive = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// cmbPort
			// 
			this.cmbPort.FormattingEnabled = true;
			this.cmbPort.Location = new System.Drawing.Point(12, 41);
			this.cmbPort.Name = "cmbPort";
			this.cmbPort.Size = new System.Drawing.Size(121, 21);
			this.cmbPort.TabIndex = 0;
			// 
			// btnAc
			// 
			this.btnAc.Location = new System.Drawing.Point(12, 12);
			this.btnAc.Name = "btnAc";
			this.btnAc.Size = new System.Drawing.Size(75, 23);
			this.btnAc.TabIndex = 1;
			this.btnAc.Text = "Portu Ac";
			this.btnAc.UseVisualStyleBackColor = true;
			this.btnAc.Click += new System.EventHandler(this.BtnAcClick);
			// 
			// btnKapat
			// 
			this.btnKapat.Location = new System.Drawing.Point(12, 74);
			this.btnKapat.Name = "btnKapat";
			this.btnKapat.Size = new System.Drawing.Size(75, 23);
			this.btnKapat.TabIndex = 2;
			this.btnKapat.Text = "Portu Kapat";
			this.btnKapat.UseVisualStyleBackColor = true;
			this.btnKapat.Click += new System.EventHandler(this.BtnKapatClick);
			// 
			// txtMesaj
			// 
			this.txtMesaj.Location = new System.Drawing.Point(12, 140);
			this.txtMesaj.Name = "txtMesaj";
			this.txtMesaj.Size = new System.Drawing.Size(100, 20);
			this.txtMesaj.TabIndex = 3;
			this.txtMesaj.Text = "max16";
			// 
			// btnGonder
			// 
			this.btnGonder.Location = new System.Drawing.Point(118, 140);
			this.btnGonder.Name = "btnGonder";
			this.btnGonder.Size = new System.Drawing.Size(75, 23);
			this.btnGonder.TabIndex = 4;
			this.btnGonder.Text = "veriyiBas";
			this.btnGonder.UseVisualStyleBackColor = true;
			this.btnGonder.Click += new System.EventHandler(this.BtnGonderClick);
			// 
			// btnSaatAyarla
			// 
			this.btnSaatAyarla.Location = new System.Drawing.Point(342, 141);
			this.btnSaatAyarla.Name = "btnSaatAyarla";
			this.btnSaatAyarla.Size = new System.Drawing.Size(75, 23);
			this.btnSaatAyarla.TabIndex = 8;
			this.btnSaatAyarla.Text = "saat ayarla";
			this.btnSaatAyarla.UseVisualStyleBackColor = true;
			this.btnSaatAyarla.Click += new System.EventHandler(this.BtnSaatAyarlaClick);
			// 
			// serialPort1
			// 
			this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPortReceiveDataReceived);
			// 
			// txtMesajSaat
			// 
			this.txtMesajSaat.Location = new System.Drawing.Point(236, 141);
			this.txtMesajSaat.Name = "txtMesajSaat";
			this.txtMesajSaat.Size = new System.Drawing.Size(100, 20);
			this.txtMesajSaat.TabIndex = 9;
			// 
			// serialPortReceive
			// 
			this.serialPortReceive.Location = new System.Drawing.Point(236, 41);
			this.serialPortReceive.Name = "serialPortReceive";
			this.serialPortReceive.Size = new System.Drawing.Size(100, 20);
			this.serialPortReceive.TabIndex = 10;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(567, 214);
			this.Controls.Add(this.serialPortReceive);
			this.Controls.Add(this.txtMesajSaat);
			this.Controls.Add(this.btnSaatAyarla);
			this.Controls.Add(this.btnGonder);
			this.Controls.Add(this.txtMesaj);
			this.Controls.Add(this.btnKapat);
			this.Controls.Add(this.btnAc);
			this.Controls.Add(this.cmbPort);
			this.Name = "MainForm";
			this.Text = "saat_ayari";
			this.Load += new System.EventHandler(this.MainFormLoad);
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.TextBox serialPortReceive;
		private System.Windows.Forms.TextBox txtMesajSaat;
		private System.IO.Ports.SerialPort serialPort1;
		private System.Windows.Forms.Button btnSaatAyarla;
		private System.Windows.Forms.Button btnGonder;
		private System.Windows.Forms.TextBox txtMesaj;
		private System.Windows.Forms.Button btnKapat;
		private System.Windows.Forms.Button btnAc;
		private System.Windows.Forms.ComboBox cmbPort;
		

	}
}
