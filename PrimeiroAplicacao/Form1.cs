namespace PrimeiroAplicacao
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonShowName_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text;

            using (StreamWriter streamWriter = new StreamWriter("d:\\meusdados.txt", true))
            {
                streamWriter.WriteLine(name);
            }

            MessageBox.Show(name);
        }

        private void buttonloadfile_Click(object sender, EventArgs e)
        {
            using (StreamReader sr = new StreamReader("d:\\meusdados.txt"))
            {
               textBoxFile.Text = sr.ReadToEnd();
            }
        }
    }
}
