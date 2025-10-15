namespace Classroom_reservation_system
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        int classA, classB, classC, classD;

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || maskedTextBox1.Text == "")
            {
                MessageBox.Show("Xahiş edirik bütün xanaları doldurun!", "Xəbərdarlıq", MessageBoxButtons.OK);
                return;
            }
            classA = int.Parse(maskedTextBox1.Text);
            textBox2.Text = classA.ToString();
            button1.Enabled = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox4.Text == "" || maskedTextBox2.Text == "")
            {
                MessageBox.Show("Xahiş edirik bütün xanaları doldurun!", "Xəbərdarlıq", MessageBoxButtons.OK);
                return;
            }
            classB = int.Parse(maskedTextBox2.Text);
            textBox3.Text = classB.ToString();
            button2.Enabled = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox6.Text == "" || maskedTextBox3.Text == "")
            {
                MessageBox.Show("Xahiş edirik bütün xanaları doldurun!", "Xəbərdarlıq", MessageBoxButtons.OK);
                return;
            }
            classC = int.Parse(maskedTextBox3.Text);
            textBox5.Text = classC.ToString();
            button3.Enabled = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if(textBox8.Text == "" || maskedTextBox4.Text == "")
            {
                MessageBox.Show("Xahiş edirik bütün xanaları doldurun!", "Xəbərdarlıq", MessageBoxButtons.OK);
                return;
            }
            classD = int.Parse(maskedTextBox4.Text);
            textBox7.Text = classD.ToString();
            button4.Enabled = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (classA > 0)
            {
                classA--;
                textBox2.Text = classA.ToString();
            }
            else
            {
                button1.Enabled = true;
            }

            if (classB > 0)
            {
                classB--;
                textBox3.Text = classB.ToString();
            }
            else
            {
                button2.Enabled = true;
            }

            if (classC > 0)
            {
                classC--;
                textBox5.Text = classC.ToString();
            }
            else
            {
                button3.Enabled = true;
            }

            if (classD > 0)
            {
                classD--;
                textBox7.Text = classD.ToString();
            }
            else
            {
                button4.Enabled = true;
            }
        }
    }
}
