namespace Mqtt
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.grpConfig = new System.Windows.Forms.GroupBox();
            this.lblBrokerLabel = new System.Windows.Forms.Label();
            this.txtBroker = new System.Windows.Forms.TextBox();
            this.lblPortaLabel = new System.Windows.Forms.Label();
            this.txtPorta = new System.Windows.Forms.TextBox();
            this.lblTopicoLabel = new System.Windows.Forms.Label();
            this.txtTopico = new System.Windows.Forms.TextBox();
            this.btnConectar = new System.Windows.Forms.Button();
            this.btnDesconectar = new System.Windows.Forms.Button();
            this.grpDados = new System.Windows.Forms.GroupBox();
            this.lblContadorLabel = new System.Windows.Forms.Label();
            this.lblContador = new System.Windows.Forms.Label();
            this.lblTemperaturaLabel = new System.Windows.Forms.Label();
            this.lblTemperatura = new System.Windows.Forms.Label();
            this.lblPressaoLabel = new System.Windows.Forms.Label();
            this.lblPressao = new System.Windows.Forms.Label();
            this.grpHistorico = new System.Windows.Forms.GroupBox();
            this.lstHistorico = new System.Windows.Forms.ListBox();
            this.grpConfig.SuspendLayout();
            this.grpDados.SuspendLayout();
            this.grpHistorico.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(600, 45);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Cliente MQTT";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpConfig
            // 
            this.grpConfig.Controls.Add(this.lblBrokerLabel);
            this.grpConfig.Controls.Add(this.txtBroker);
            this.grpConfig.Controls.Add(this.lblPortaLabel);
            this.grpConfig.Controls.Add(this.txtPorta);
            this.grpConfig.Controls.Add(this.lblTopicoLabel);
            this.grpConfig.Controls.Add(this.txtTopico);
            this.grpConfig.Controls.Add(this.btnConectar);
            this.grpConfig.Controls.Add(this.btnDesconectar);
            this.grpConfig.Location = new System.Drawing.Point(12, 50);
            this.grpConfig.Name = "grpConfig";
            this.grpConfig.Size = new System.Drawing.Size(570, 90);
            this.grpConfig.TabIndex = 1;
            this.grpConfig.TabStop = false;
            this.grpConfig.Text = "Configurações MQTT";
            // 
            // lblBrokerLabel
            // 
            this.lblBrokerLabel.AutoSize = true;
            this.lblBrokerLabel.Location = new System.Drawing.Point(15, 22);
            this.lblBrokerLabel.Name = "lblBrokerLabel";
            this.lblBrokerLabel.Size = new System.Drawing.Size(44, 13);
            this.lblBrokerLabel.TabIndex = 0;
            this.lblBrokerLabel.Text = "Brocker";
            // 
            // txtBroker
            // 
            this.txtBroker.Location = new System.Drawing.Point(15, 40);
            this.txtBroker.Name = "txtBroker";
            this.txtBroker.Size = new System.Drawing.Size(140, 20);
            this.txtBroker.TabIndex = 0;
            // 
            // lblPortaLabel
            // 
            this.lblPortaLabel.AutoSize = true;
            this.lblPortaLabel.Location = new System.Drawing.Point(170, 22);
            this.lblPortaLabel.Name = "lblPortaLabel";
            this.lblPortaLabel.Size = new System.Drawing.Size(32, 13);
            this.lblPortaLabel.TabIndex = 1;
            this.lblPortaLabel.Text = "Porta";
            // 
            // txtPorta
            // 
            this.txtPorta.Location = new System.Drawing.Point(170, 40);
            this.txtPorta.Name = "txtPorta";
            this.txtPorta.Size = new System.Drawing.Size(80, 20);
            this.txtPorta.TabIndex = 1;
            // 
            // lblTopicoLabel
            // 
            this.lblTopicoLabel.AutoSize = true;
            this.lblTopicoLabel.Location = new System.Drawing.Point(265, 22);
            this.lblTopicoLabel.Name = "lblTopicoLabel";
            this.lblTopicoLabel.Size = new System.Drawing.Size(40, 13);
            this.lblTopicoLabel.TabIndex = 2;
            this.lblTopicoLabel.Text = "Topico";
            // 
            // txtTopico
            // 
            this.txtTopico.Location = new System.Drawing.Point(265, 40);
            this.txtTopico.Name = "txtTopico";
            this.txtTopico.Size = new System.Drawing.Size(140, 20);
            this.txtTopico.TabIndex = 2;
            // 
            // btnConectar
            // 
            this.btnConectar.Location = new System.Drawing.Point(425, 20);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(120, 28);
            this.btnConectar.TabIndex = 3;
            this.btnConectar.Text = "Conectar";
            this.btnConectar.UseVisualStyleBackColor = true;
            this.btnConectar.Click += new System.EventHandler(this.btnConectar_Click);
            // 
            // btnDesconectar
            // 
            this.btnDesconectar.Location = new System.Drawing.Point(425, 53);
            this.btnDesconectar.Name = "btnDesconectar";
            this.btnDesconectar.Size = new System.Drawing.Size(120, 28);
            this.btnDesconectar.TabIndex = 4;
            this.btnDesconectar.Text = "Desconectar";
            this.btnDesconectar.UseVisualStyleBackColor = true;
            this.btnDesconectar.Click += new System.EventHandler(this.btnDesconectar_Click);
            // 
            // grpDados
            // 
            this.grpDados.Controls.Add(this.lblContadorLabel);
            this.grpDados.Controls.Add(this.lblContador);
            this.grpDados.Controls.Add(this.lblTemperaturaLabel);
            this.grpDados.Controls.Add(this.lblTemperatura);
            this.grpDados.Controls.Add(this.lblPressaoLabel);
            this.grpDados.Controls.Add(this.lblPressao);
            this.grpDados.Location = new System.Drawing.Point(12, 150);
            this.grpDados.Name = "grpDados";
            this.grpDados.Size = new System.Drawing.Size(232, 300);
            this.grpDados.TabIndex = 2;
            this.grpDados.TabStop = false;
            this.grpDados.Text = "Dados Recebidos";
            // 
            // lblContadorLabel
            // 
            this.lblContadorLabel.AutoSize = true;
            this.lblContadorLabel.Location = new System.Drawing.Point(92, 29);
            this.lblContadorLabel.Name = "lblContadorLabel";
            this.lblContadorLabel.Size = new System.Drawing.Size(50, 13);
            this.lblContadorLabel.TabIndex = 0;
            this.lblContadorLabel.Text = "Contador";
            // 
            // lblContador
            // 
            this.lblContador.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblContador.Location = new System.Drawing.Point(53, 42);
            this.lblContador.Name = "lblContador";
            this.lblContador.Size = new System.Drawing.Size(120, 45);
            this.lblContador.TabIndex = 0;
            this.lblContador.Text = "0";
            this.lblContador.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTemperaturaLabel
            // 
            this.lblTemperaturaLabel.AutoSize = true;
            this.lblTemperaturaLabel.Location = new System.Drawing.Point(87, 110);
            this.lblTemperaturaLabel.Name = "lblTemperaturaLabel";
            this.lblTemperaturaLabel.Size = new System.Drawing.Size(67, 13);
            this.lblTemperaturaLabel.TabIndex = 1;
            this.lblTemperaturaLabel.Text = "Temperatura";
            // 
            // lblTemperatura
            // 
            this.lblTemperatura.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTemperatura.Location = new System.Drawing.Point(53, 133);
            this.lblTemperatura.Name = "lblTemperatura";
            this.lblTemperatura.Size = new System.Drawing.Size(120, 45);
            this.lblTemperatura.TabIndex = 1;
            this.lblTemperatura.Text = "0";
            this.lblTemperatura.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTemperatura.Click += new System.EventHandler(this.lblTemperatura_Click);
            // 
            // lblPressaoLabel
            // 
            this.lblPressaoLabel.AutoSize = true;
            this.lblPressaoLabel.Location = new System.Drawing.Point(92, 204);
            this.lblPressaoLabel.Name = "lblPressaoLabel";
            this.lblPressaoLabel.Size = new System.Drawing.Size(45, 13);
            this.lblPressaoLabel.TabIndex = 2;
            this.lblPressaoLabel.Text = "Pressão";
            // 
            // lblPressao
            // 
            this.lblPressao.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblPressao.Location = new System.Drawing.Point(53, 217);
            this.lblPressao.Name = "lblPressao";
            this.lblPressao.Size = new System.Drawing.Size(120, 45);
            this.lblPressao.TabIndex = 2;
            this.lblPressao.Text = "0";
            this.lblPressao.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpHistorico
            // 
            this.grpHistorico.Controls.Add(this.lstHistorico);
            this.grpHistorico.Location = new System.Drawing.Point(250, 150);
            this.grpHistorico.Name = "grpHistorico";
            this.grpHistorico.Size = new System.Drawing.Size(332, 300);
            this.grpHistorico.TabIndex = 3;
            this.grpHistorico.TabStop = false;
            this.grpHistorico.Text = "Histórico de Leituras";
            // 
            // lstHistorico
            // 
            this.lstHistorico.FormattingEnabled = true;
            this.lstHistorico.Location = new System.Drawing.Point(17, 20);
            this.lstHistorico.Name = "lstHistorico";
            this.lstHistorico.Size = new System.Drawing.Size(290, 264);
            this.lstHistorico.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 465);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.grpConfig);
            this.Controls.Add(this.grpDados);
            this.Controls.Add(this.grpHistorico);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cliente MQTT";
            this.grpConfig.ResumeLayout(false);
            this.grpConfig.PerformLayout();
            this.grpDados.ResumeLayout(false);
            this.grpDados.PerformLayout();
            this.grpHistorico.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox grpConfig;
        private System.Windows.Forms.Label lblBrokerLabel;
        private System.Windows.Forms.TextBox txtBroker;
        private System.Windows.Forms.Label lblPortaLabel;
        private System.Windows.Forms.TextBox txtPorta;
        private System.Windows.Forms.Label lblTopicoLabel;
        private System.Windows.Forms.TextBox txtTopico;
        private System.Windows.Forms.Button btnConectar;
        private System.Windows.Forms.Button btnDesconectar;
        private System.Windows.Forms.GroupBox grpDados;
        private System.Windows.Forms.Label lblContadorLabel;
        private System.Windows.Forms.Label lblContador;
        private System.Windows.Forms.Label lblTemperaturaLabel;
        private System.Windows.Forms.Label lblTemperatura;
        private System.Windows.Forms.Label lblPressaoLabel;
        private System.Windows.Forms.Label lblPressao;
        private System.Windows.Forms.GroupBox grpHistorico;
        private System.Windows.Forms.ListBox lstHistorico;
    }
}
