namespace CaixaEletronico {
    partial class Form1 {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            btnDepositar = new Button();
            btnSacar = new Button();
            btnConsultar = new Button();
            btnLimpar = new Button();
            textBox = new TextBox();
            txtValor = new TextBox();
            label1 = new Label();
            label2 = new Label();
            labelSaldo = new Label();
            SuspendLayout();
            // 
            // btnDepositar
            // 
            btnDepositar.Location = new Point(18, 266);
            btnDepositar.Name = "btnDepositar";
            btnDepositar.Size = new Size(154, 109);
            btnDepositar.TabIndex = 0;
            btnDepositar.Text = "Depositar";
            btnDepositar.UseVisualStyleBackColor = true;
            btnDepositar.Click += btnDepositar_Click;
            // 
            // btnSacar
            // 
            btnSacar.Location = new Point(194, 266);
            btnSacar.Name = "btnSacar";
            btnSacar.Size = new Size(154, 109);
            btnSacar.TabIndex = 1;
            btnSacar.Text = "Sacar";
            btnSacar.UseVisualStyleBackColor = true;
            btnSacar.Click += btnSacar_Click;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(18, 393);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(154, 109);
            btnConsultar.TabIndex = 2;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(194, 393);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(154, 109);
            btnLimpar.TabIndex = 3;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // textBox
            // 
            textBox.Location = new Point(12, 12);
            textBox.Multiline = true;
            textBox.Name = "textBox";
            textBox.Size = new Size(345, 167);
            textBox.TabIndex = 4;
            textBox.TextAlign = HorizontalAlignment.Right;
            // 
            // txtValor
            // 
            txtValor.Location = new Point(12, 218);
            txtValor.Name = "txtValor";
            txtValor.Size = new Size(345, 23);
            txtValor.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(96, 94);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 6;
            label1.Text = "Saldo Atual:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 200);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 7;
            label2.Text = "Valor:";
            // 
            // labelSaldo
            // 
            labelSaldo.AutoSize = true;
            labelSaldo.Location = new Point(172, 94);
            labelSaldo.Name = "labelSaldo";
            labelSaldo.Size = new Size(0, 15);
            labelSaldo.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(369, 560);
            Controls.Add(labelSaldo);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtValor);
            Controls.Add(textBox);
            Controls.Add(btnLimpar);
            Controls.Add(btnConsultar);
            Controls.Add(btnSacar);
            Controls.Add(btnDepositar);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDepositar;
        private Button btnSacar;
        private Button btnConsultar;
        private Button btnLimpar;
        private TextBox textBox;
        private TextBox txtValor;
        private Label label1;
        private Label label2;
        private Label labelSaldo;
    }
}
