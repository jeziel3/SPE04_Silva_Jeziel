namespace TallerPractico_Timer
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            timer1 = new System.Windows.Forms.Timer(components);
            lblTiempo = new Label();
            btnIniciar = new Button();
            btnDetener = new Button();
            lblSegundos = new Label();
            txtSegundos = new TextBox();
            btnReiniciar = new Button();
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // lblTiempo
            // 
            lblTiempo.AutoSize = true;
            lblTiempo.BackColor = Color.Transparent;
            lblTiempo.Font = new Font("Segoe UI", 12F);
            lblTiempo.ForeColor = Color.SpringGreen;
            lblTiempo.Location = new Point(248, 75);
            lblTiempo.Name = "lblTiempo";
            lblTiempo.Size = new Size(13, 21);
            lblTiempo.TabIndex = 0;
            lblTiempo.Text = ".";
            lblTiempo.Click += label1_Click;
            // 
            // btnIniciar
            // 
            btnIniciar.BackColor = Color.Lime;
            btnIniciar.Location = new Point(155, 126);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(75, 23);
            btnIniciar.TabIndex = 1;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = false;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // btnDetener
            // 
            btnDetener.Location = new Point(305, 126);
            btnDetener.Name = "btnDetener";
            btnDetener.Size = new Size(75, 23);
            btnDetener.TabIndex = 2;
            btnDetener.Text = "Detener";
            btnDetener.UseVisualStyleBackColor = true;
            btnDetener.Click += btnDetener_Click;
            // 
            // lblSegundos
            // 
            lblSegundos.AutoSize = true;
            lblSegundos.Location = new Point(478, 52);
            lblSegundos.Name = "lblSegundos";
            lblSegundos.Size = new Size(65, 15);
            lblSegundos.TabIndex = 3;
            lblSegundos.Text = "Segundos: ";
            // 
            // txtSegundos
            // 
            txtSegundos.Location = new Point(478, 89);
            txtSegundos.Name = "txtSegundos";
            txtSegundos.Size = new Size(172, 23);
            txtSegundos.TabIndex = 4;
            txtSegundos.Text = "10";
            txtSegundos.TextAlign = HorizontalAlignment.Right;
            // 
            // btnReiniciar
            // 
            btnReiniciar.Location = new Point(478, 128);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(75, 23);
            btnReiniciar.TabIndex = 5;
            btnReiniciar.Text = "Reiniciar";
            btnReiniciar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 285);
            Controls.Add(btnReiniciar);
            Controls.Add(txtSegundos);
            Controls.Add(lblSegundos);
            Controls.Add(btnDetener);
            Controls.Add(btnIniciar);
            Controls.Add(lblTiempo);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private Label lblTiempo;
        private Button btnIniciar;
        private Button btnDetener;
        private Label lblSegundos;
        private TextBox txtSegundos;
        private Button btnReiniciar;
    }
}
