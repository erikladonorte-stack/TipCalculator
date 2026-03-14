namespace TipCalculator
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void Calcular_ClickedButton(object sender, EventArgs e)
        {
            double refeicao = Double.Parse(RefeicaoEntry.Text);
            double porcentagem = Double.Parse(PorcentagemEntry.Text);
            int qtdPessoas = Int32.Parse(QtdPessoasEntry.Text);

            double gorjeta = refeicao * (porcentagem / 100);
            double valorTotal = refeicao + gorjeta;
            double valorPorPessoa = valorTotal / qtdPessoas;
            GorjetaEntry.Text = gorjeta.ToString();
            ValorPorPessoaEntry.Text = valorPorPessoa.ToString();
            ValorTotalEntry.Text = valorTotal.ToString();

        }
    }  
}
