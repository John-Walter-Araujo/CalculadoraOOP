namespace CalculadoraOOP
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            txtVisor = new TextBox();
            btn0 = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btn3 = new Button();
            btnPonto = new Button();
            btnIgual = new Button();
            btnSoma = new Button();
            btnSubtracao = new Button();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnMultiplicacao = new Button();
            btnDivisao = new Button();
            btnLimpar = new Button();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            lblNomeCalc = new Label();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // txtVisor
            // 
            txtVisor.BackColor = Color.FromArgb(64, 64, 64);
            txtVisor.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtVisor.ForeColor = Color.White;
            txtVisor.Location = new Point(33, 63);
            txtVisor.Name = "txtVisor";
            txtVisor.ReadOnly = true;
            txtVisor.Size = new Size(210, 50);
            txtVisor.TabIndex = 0;
            txtVisor.TextAlign = HorizontalAlignment.Right;
            txtVisor.TextChanged += txtVisor_TextChanged;
            // 
            // btn0
            // 
            btn0.BackColor = SystemColors.ControlDarkDark;
            btn0.FlatAppearance.BorderColor = SystemColors.ButtonShadow;
            btn0.FlatAppearance.BorderSize = 55;
            btn0.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn0.ForeColor = SystemColors.ControlLightLight;
            btn0.Location = new Point(33, 287);
            btn0.Name = "btn0";
            btn0.Size = new Size(102, 36);
            btn0.TabIndex = 1;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = false;
            btn0.Click += BotoesNumeros_Click;
            // 
            // btn1
            // 
            btn1.BackColor = SystemColors.ControlDarkDark;
            btn1.FlatAppearance.BorderColor = SystemColors.ButtonShadow;
            btn1.FlatAppearance.BorderSize = 55;
            btn1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn1.ForeColor = SystemColors.ControlLightLight;
            btn1.Location = new Point(33, 245);
            btn1.Name = "btn1";
            btn1.Size = new Size(48, 36);
            btn1.TabIndex = 2;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = false;
            btn1.Click += BotoesNumeros_Click;
            // 
            // btn2
            // 
            btn2.BackColor = SystemColors.ControlDarkDark;
            btn2.FlatAppearance.BorderColor = SystemColors.ButtonShadow;
            btn2.FlatAppearance.BorderSize = 55;
            btn2.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn2.ForeColor = SystemColors.ControlLightLight;
            btn2.Location = new Point(87, 245);
            btn2.Name = "btn2";
            btn2.Size = new Size(48, 36);
            btn2.TabIndex = 3;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = false;
            btn2.Click += BotoesNumeros_Click;
            // 
            // btn4
            // 
            btn4.BackColor = SystemColors.ControlDarkDark;
            btn4.FlatAppearance.BorderColor = SystemColors.ButtonShadow;
            btn4.FlatAppearance.BorderSize = 55;
            btn4.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn4.ForeColor = SystemColors.ControlLightLight;
            btn4.Location = new Point(33, 203);
            btn4.Name = "btn4";
            btn4.Size = new Size(48, 36);
            btn4.TabIndex = 4;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = false;
            btn4.Click += BotoesNumeros_Click;
            // 
            // btn5
            // 
            btn5.BackColor = SystemColors.ControlDarkDark;
            btn5.FlatAppearance.BorderColor = SystemColors.ButtonShadow;
            btn5.FlatAppearance.BorderSize = 55;
            btn5.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn5.ForeColor = SystemColors.ControlLightLight;
            btn5.Location = new Point(87, 203);
            btn5.Name = "btn5";
            btn5.Size = new Size(48, 36);
            btn5.TabIndex = 5;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = false;
            btn5.Click += BotoesNumeros_Click;
            // 
            // btn6
            // 
            btn6.BackColor = SystemColors.ControlDarkDark;
            btn6.FlatAppearance.BorderColor = SystemColors.ButtonShadow;
            btn6.FlatAppearance.BorderSize = 55;
            btn6.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn6.ForeColor = SystemColors.ControlLightLight;
            btn6.Location = new Point(141, 203);
            btn6.Name = "btn6";
            btn6.Size = new Size(48, 36);
            btn6.TabIndex = 6;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = false;
            btn6.Click += BotoesNumeros_Click;
            // 
            // btn3
            // 
            btn3.BackColor = SystemColors.ControlDarkDark;
            btn3.FlatAppearance.BorderColor = SystemColors.ButtonShadow;
            btn3.FlatAppearance.BorderSize = 55;
            btn3.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn3.ForeColor = SystemColors.ControlLightLight;
            btn3.Location = new Point(141, 245);
            btn3.Name = "btn3";
            btn3.Size = new Size(48, 36);
            btn3.TabIndex = 7;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = false;
            btn3.Click += BotoesNumeros_Click;
            // 
            // btnPonto
            // 
            btnPonto.BackColor = SystemColors.ControlDarkDark;
            btnPonto.FlatAppearance.BorderColor = SystemColors.ButtonShadow;
            btnPonto.FlatAppearance.BorderSize = 55;
            btnPonto.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPonto.ForeColor = SystemColors.ControlLightLight;
            btnPonto.Location = new Point(141, 287);
            btnPonto.Name = "btnPonto";
            btnPonto.Size = new Size(48, 36);
            btnPonto.TabIndex = 8;
            btnPonto.Text = ".";
            btnPonto.UseVisualStyleBackColor = false;
            // 
            // btnIgual
            // 
            btnIgual.BackColor = Color.MediumSeaGreen;
            btnIgual.FlatAppearance.BorderColor = SystemColors.ButtonShadow;
            btnIgual.FlatAppearance.BorderSize = 55;
            btnIgual.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnIgual.ForeColor = SystemColors.ControlLightLight;
            btnIgual.Location = new Point(195, 287);
            btnIgual.Name = "btnIgual";
            btnIgual.Size = new Size(48, 36);
            btnIgual.TabIndex = 9;
            btnIgual.Text = "=";
            btnIgual.UseVisualStyleBackColor = false;
            btnIgual.Click += btnIgual_Click;
            // 
            // btnSoma
            // 
            btnSoma.BackColor = Color.CornflowerBlue;
            btnSoma.FlatAppearance.BorderColor = SystemColors.ButtonShadow;
            btnSoma.FlatAppearance.BorderSize = 55;
            btnSoma.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSoma.ForeColor = SystemColors.ControlLightLight;
            btnSoma.Location = new Point(195, 245);
            btnSoma.Name = "btnSoma";
            btnSoma.Size = new Size(48, 36);
            btnSoma.TabIndex = 10;
            btnSoma.Text = "+";
            btnSoma.UseVisualStyleBackColor = false;
            btnSoma.Click += BotoesOperacao_Click;
            // 
            // btnSubtracao
            // 
            btnSubtracao.BackColor = Color.CornflowerBlue;
            btnSubtracao.FlatAppearance.BorderColor = SystemColors.ButtonShadow;
            btnSubtracao.FlatAppearance.BorderSize = 55;
            btnSubtracao.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSubtracao.ForeColor = SystemColors.ControlLightLight;
            btnSubtracao.Location = new Point(195, 203);
            btnSubtracao.Name = "btnSubtracao";
            btnSubtracao.Size = new Size(48, 36);
            btnSubtracao.TabIndex = 11;
            btnSubtracao.Text = "-";
            btnSubtracao.UseVisualStyleBackColor = false;
            btnSubtracao.Click += BotoesOperacao_Click;
            // 
            // btn7
            // 
            btn7.BackColor = SystemColors.ControlDarkDark;
            btn7.FlatAppearance.BorderColor = SystemColors.ButtonShadow;
            btn7.FlatAppearance.BorderSize = 55;
            btn7.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn7.ForeColor = SystemColors.ControlLightLight;
            btn7.Location = new Point(33, 161);
            btn7.Name = "btn7";
            btn7.Size = new Size(48, 36);
            btn7.TabIndex = 12;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = false;
            btn7.Click += BotoesNumeros_Click;
            // 
            // btn8
            // 
            btn8.BackColor = SystemColors.ControlDarkDark;
            btn8.FlatAppearance.BorderColor = SystemColors.ButtonShadow;
            btn8.FlatAppearance.BorderSize = 55;
            btn8.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn8.ForeColor = SystemColors.ControlLightLight;
            btn8.Location = new Point(87, 161);
            btn8.Name = "btn8";
            btn8.Size = new Size(48, 36);
            btn8.TabIndex = 13;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = false;
            btn8.Click += BotoesNumeros_Click;
            // 
            // btn9
            // 
            btn9.BackColor = SystemColors.ControlDarkDark;
            btn9.FlatAppearance.BorderColor = SystemColors.ButtonShadow;
            btn9.FlatAppearance.BorderSize = 55;
            btn9.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn9.ForeColor = SystemColors.ControlLightLight;
            btn9.Location = new Point(141, 161);
            btn9.Name = "btn9";
            btn9.Size = new Size(48, 36);
            btn9.TabIndex = 14;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = false;
            btn9.Click += BotoesNumeros_Click;
            // 
            // btnMultiplicacao
            // 
            btnMultiplicacao.BackColor = Color.CornflowerBlue;
            btnMultiplicacao.FlatAppearance.BorderColor = SystemColors.ButtonShadow;
            btnMultiplicacao.FlatAppearance.BorderSize = 55;
            btnMultiplicacao.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMultiplicacao.ForeColor = SystemColors.ControlLightLight;
            btnMultiplicacao.Location = new Point(195, 161);
            btnMultiplicacao.Name = "btnMultiplicacao";
            btnMultiplicacao.Size = new Size(48, 36);
            btnMultiplicacao.TabIndex = 15;
            btnMultiplicacao.Text = "X";
            btnMultiplicacao.UseVisualStyleBackColor = false;
            btnMultiplicacao.Click += BotoesOperacao_Click;
            // 
            // btnDivisao
            // 
            btnDivisao.BackColor = Color.CornflowerBlue;
            btnDivisao.FlatAppearance.BorderColor = SystemColors.ButtonShadow;
            btnDivisao.FlatAppearance.BorderSize = 55;
            btnDivisao.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDivisao.ForeColor = SystemColors.ControlLightLight;
            btnDivisao.Location = new Point(195, 119);
            btnDivisao.Name = "btnDivisao";
            btnDivisao.Size = new Size(48, 36);
            btnDivisao.TabIndex = 16;
            btnDivisao.Text = "÷";
            btnDivisao.UseVisualStyleBackColor = false;
            btnDivisao.Click += BotoesOperacao_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = Color.IndianRed;
            btnLimpar.FlatAppearance.BorderColor = SystemColors.ButtonShadow;
            btnLimpar.FlatAppearance.BorderSize = 55;
            btnLimpar.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpar.ForeColor = SystemColors.ControlLightLight;
            btnLimpar.Location = new Point(87, 119);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(102, 36);
            btnLimpar.TabIndex = 17;
            btnLimpar.Text = "C";
            btnLimpar.UseVisualStyleBackColor = false;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(13, 13);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(248, 343);
            pictureBox1.TabIndex = 18;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(33, 119);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(48, 36);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 19;
            pictureBox2.TabStop = false;
            // 
            // lblNomeCalc
            // 
            lblNomeCalc.AutoSize = true;
            lblNomeCalc.Font = new Font("Comic Sans MS", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNomeCalc.Location = new Point(72, 30);
            lblNomeCalc.Name = "lblNomeCalc";
            lblNomeCalc.Size = new Size(129, 30);
            lblNomeCalc.TabIndex = 20;
            lblNomeCalc.Text = "Calculadora";
            // 
            // pictureBox3
            // 
            pictureBox3.BackgroundImage = (Image)resources.GetObject("pictureBox3.BackgroundImage");
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(207, 24);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(48, 36);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 21;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackgroundImage = (Image)resources.GetObject("pictureBox4.BackgroundImage");
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(18, 21);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(48, 36);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 22;
            pictureBox4.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(279, 367);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(lblNomeCalc);
            Controls.Add(pictureBox2);
            Controls.Add(btnLimpar);
            Controls.Add(btnDivisao);
            Controls.Add(btnMultiplicacao);
            Controls.Add(btn9);
            Controls.Add(btn8);
            Controls.Add(btn7);
            Controls.Add(btnSubtracao);
            Controls.Add(btnSoma);
            Controls.Add(btnIgual);
            Controls.Add(btnPonto);
            Controls.Add(btn3);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(btn0);
            Controls.Add(txtVisor);
            Controls.Add(pictureBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Calculadora Simples";
            Load += Form1_Load;
            Click += BotoesOperacao_Click;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtVisor;
        private Button btn0;
        private Button btn1;
        private Button btn2;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btn3;
        private Button btnPonto;
        private Button btnIgual;
        private Button btnSoma;
        private Button btnSubtracao;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btnMultiplicacao;
        private Button btnDivisao;
        private Button btnLimpar;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label lblNomeCalc;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
    }
}
