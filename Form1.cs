namespace InformationSecurityTool
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void btnAes_Click_Click(object sender, EventArgs e)
        {
            AesTestUI aesForm = new AesTestUI();
            aesForm.Show();
        }

        private void btnDes3Des_Click_Click(object sender, EventArgs e)
        {
            DesTripleDesForm desForm = new DesTripleDesForm();
            desForm.Show();
        }

        private void btnRsa_Click_Click(object sender, EventArgs e)
        {
            RsaForm rsaForm = new RsaForm();
            rsaForm.Show();
        }
    }
}
