namespace UldashevaForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x, y, z;
            bool rez1 = double.TryParse(textBox1.Text, out x);
            bool rez2 = double.TryParse(textBox2.Text, out y);

            if (rez1 == false || rez2 == false)
            {
                MessageBox.Show("¬ведите число");
                return;
            }

            z = Math.Round((3 * x + 6 * y) / 2.0, 3);
            label4.Text = z.ToString();
        }
    }
}
