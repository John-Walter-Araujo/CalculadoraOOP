namespace CalculadoraOOP
{
    public partial class Form1 : Form
    {
        // Aqui vou instanciar a classe Calculadora
        private Calculadora _calculadora;
        private bool _digitandoNovoNumero;

        public Form1()
        {
            InitializeComponent();
            _calculadora = new Calculadora();
            _digitandoNovoNumero = true;

        }

        private void txtVisor_TextChanged(object sender, EventArgs e)
        {

        }

        // Método que vai atender a todos os botoes de uma so vez de 0 a 9
        private void BotoesNumeros_Click(object sender, EventArgs e)
        {
            // Descobre qual botao exatamente foi clicado
            Button botaoClicado = (Button)sender;

            if (_digitandoNovoNumero)
            {
                txtVisor.Text = botaoClicado.Text;
                _digitandoNovoNumero = false;
            }
            else
            {
                txtVisor.Text += botaoClicado.Text;
            }
        }

        // Evento que vai atender a todas as operacoes ( +, /, *, -) 
        private void BotoesOperacao_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;
            string operacao = botaoClicado.Text;

            // Converte o texto do visor para decimal
            if (decimal.TryParse(txtVisor.Text, out decimal valorAtual))
            {
                _calculadora.ArmazenarOperacao(valorAtual, operacao);
                txtVisor.Text = valorAtual + " " + operacao; 
                _digitandoNovoNumero = true; // Prepara o visor para o proximo número
            }
        }


        // Evento botao "C"
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            _calculadora.Limpar();
            txtVisor.Text = "0";
            _digitandoNovoNumero = true;
        }

        // Evento do botao "="
        private void btnIgual_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtVisor.Text, out decimal valorAtual))
            {
                try
                {
                    // Usa o encapsulamento da classe para calcular
                    decimal resultado = _calculadora.Calcular(valorAtual);
                    txtVisor.Text = resultado.ToString();
                    _digitandoNovoNumero = true;
                } catch (DivideByZeroException ex)
                {
                    // Captura o erro gerado na classe e mostra pro usuario
                    MessageBox.Show(ex.Message, "Erro Matemático", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtVisor.Text = "0";
                    _digitandoNovoNumero = true;
                }
            } 
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
