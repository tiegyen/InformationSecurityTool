namespace InformationSecurityTool
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Cho phép nhấn vào toàn bộ thẻ để mở chức năng
            PanelContent1.Click += (s, e) => OpenAesDes();
            PanelContent2.Click += (s, e) => OpenRsa();
            PanelContent3.Click += (s, e) => OpenTripleDes();
            PanelContent4.Click += (s, e) => OpenBitcoin();

            // Cho phép nhấn trực tiếp vào tiêu đề thẻ
            lblRSA.Click += (s, e) => OpenRsa();
            lblBitcoin.Click += (s, e) => OpenBitcoin();
        }

        private void OpenAesDes()
        {
            using AesForm form = new AesForm();
            form.ShowDialog();
        }

        private void OpenRsa()
        {
            using Form3 form = new Form3();
            form.ShowDialog();
        }

        private void OpenTripleDes()
        {
            using Form4 form = new Form4();
            form.ShowDialog();
        }

        private void OpenBitcoin()
        {
            using Bitcoin form = new Bitcoin();
            form.ShowDialog();
        }


        private void lblAppName_Click(object sender, EventArgs e)
        {

        }

        private void lblAES_Click(object sender, EventArgs e)
        {
            OpenAesDes();
        }

        private void lblDES_Click(object sender, EventArgs e)
        {
            OpenTripleDes();
        }

        private void PanelContent1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
