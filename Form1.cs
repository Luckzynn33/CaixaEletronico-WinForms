namespace CaixaEletronico {
    public partial class Form1 : Form {

        decimal saldo = 0;

        public Form1() {
            InitializeComponent();
            AtualizarLabelSaldo();
        }
        private void AtualizarLabelSaldo() {
            labelSaldo.Text = $"R$ {saldo:N2}";
        }


        private void btnDepositar_Click(object sender, EventArgs e) {
            if (string.IsNullOrWhiteSpace(txtValor.Text)) {
                MessageBox.Show("Por favor, digite um valor para depositar!");
                return;
            } else if (decimal.TryParse(txtValor.Text, out decimal valor) && valor > 0) {
                saldo += valor;
                AtualizarLabelSaldo();
                txtValor.Clear();
            } else {
                MessageBox.Show("Informe um valor numérico válido e positivo para depósito!");
            }
        }

        private void btnSacar_Click(object sender, EventArgs e) {
            if (string.IsNullOrWhiteSpace(txtValor.Text)) {
                MessageBox.Show("Por favor, digite um valor para sacar!");
                return;
            }
            if (decimal.TryParse(txtValor.Text, out decimal valor) && valor > 0) {
                if (valor <= saldo) {
                    saldo -= valor;
                    AtualizarLabelSaldo();
                    txtValor.Clear();
                } else {
                    MessageBox.Show("Saldo insuficiente!");
                }
            } else {
                MessageBox.Show("Informe um valor numérico válido e positivo para o saque.");
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e) {
            MessageBox.Show($"Seu saldo é: R$ {saldo:N2} ");
        }

        private void btnLimpar_Click(object sender, EventArgs e) {
            txtValor.Clear();
            txtValor.Focus();
        }
        private void textBox_TextChanged(object sender, EventArgs e) {

        }

        private void label1_Click(object sender, EventArgs e) {

        }
    }
}
