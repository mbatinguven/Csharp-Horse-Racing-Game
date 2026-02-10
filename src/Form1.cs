using System.Linq.Expressions;

namespace BilgiYarışmasıC_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int soruno = 0;
        int dogrular = 0;
        int yanlislar = 0;
        int süre = 20;
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            soruno++;
            label1.Text = soruno.ToString();
            if (soruno == 1)
            {

                button1.Enabled = true;
                button2.Enabled = true;
                button3.Enabled = true;
                button4.Enabled = true;
                richTextBox1.Text = "Mustafa Kemal kaç yaşında doğmuştur?";
                button1.Text = "1981";
                button2.Text = "1938";
                button3.Text = "1881";
                button4.Text = "1919";
                label7.Text = "1881";

            }
            if (soruno == 2)
            {
                button1.Enabled = true;
                button2.Enabled = true;
                button3.Enabled = true;
                button4.Enabled = true;
                label5.Visible = false;
                label7.Visible = false;
                richTextBox1.Text = "İstanbul kaç yılında feth edilmiştir?";
                button1.Text = "1453";
                button2.Text = "1171";
                button3.Text = "1454";
                button4.Text = "1923";
                label7.Text = "1453";
            }
            if (soruno == 3)
            {
                button1.Enabled = true;
                button2.Enabled = true;
                button3.Enabled = true;
                button4.Enabled = true;
                label5.Visible = false;
                label7.Visible = false;
                richTextBox1.Text = "İlk kez türk kelimesinin geçtiği en eski yapıt?";
                button1.Text = "Orhun Yazıtları";
                button2.Text = "Yenisey Yazıtları";
                button3.Text = "Kültigin Yazıtı";
                button4.Text = "Bugut Yazıtı";
                label7.Text = "Bugut Yazıtı";
            }
            if (soruno == 4)
            {
                button1.Enabled = true;
                button2.Enabled = true;
                button3.Enabled = true;
                button4.Enabled = true;
                label5.Visible = false;
                label7.Visible = false;
                richTextBox1.Text = "Türkçenin bilinen en eski sözlüğü hangi eserdir?";
                button1.Text = "Kutadgu Bilig";
                button2.Text = " Atabetü’l Hakayık";
                button3.Text = "Divan-ı Lügati’t-Türk";
                button4.Text = " Muhakemetü’l Lügateyn";
                label7.Text = "Atabetü’l Hakayık";
            }
            if (soruno == 5)
            {
                button1.Enabled = true;
                button2.Enabled = true;
                button3.Enabled = true;
                button4.Enabled = true;
                label5.Visible = false;
                label7.Visible = false;
                richTextBox1.Text = "İlk bağımsız Türk devleti hangisidir?";
                button1.Text = "Göktürk Kağanlığı";
                button2.Text = "  Uygur Kağanlığı";
                button3.Text = "Hun İmparatorluğu";
                button4.Text = "Selçuklu Devleti";
                label7.Text = "Hun İmparatorluğu";
            }

            if (soruno == 6)
            {
                label1.Visible = false;
                MessageBox.Show("Testi tamamladınız doğru ve yanlış cevaplarınızı kontrol ediniz");
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            label5.Visible = true;
            label7.Visible = true;
            label5.Text = button1.Text;
            if (label5.Text == label7.Text)
            {

                dogrular++;
                label10.Text = dogrular.ToString();
            }
            else
            {

                yanlislar++;
                label8.Text = yanlislar.ToString();

            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            label5.Visible = true;
            label7.Visible = true;
            label5.Text = button2.Text;
            if (label5.Text == label7.Text)
            {

                dogrular++;
                label10.Text = dogrular.ToString();
            }
            else
            {

                yanlislar++;
                label8.Text = yanlislar.ToString();

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;

            label7.Visible = true;
            label5.Visible = true;
            label5.Text = button3.Text;
            if (label5.Text == label7.Text)
            {

                dogrular++;
                label10.Text = dogrular.ToString();
            }
            else
            {

                yanlislar++;
                label8.Text = yanlislar.ToString();

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;

            label7.Visible = true;
            label5.Visible = true;
            label5.Text = button4.Text;
            if (label5.Text == label7.Text)
            {
                dogrular++;
                label10.Text = dogrular.ToString();
            }
            else
            {
                yanlislar++;
                label8.Text = yanlislar.ToString();

            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            süre = Convert.ToInt32(label13.Text);
            süre--;
            label13.Text = süre.ToString();
            if (süre == 0)
            {
                yanlislar++;
                label8.Text = yanlislar.ToString();
                timer1.Enabled = false;
                MessageBox.Show("Süreniz bitti!Yanıtlarınızı kontrol ediniz.");
            }
        }
    }
}