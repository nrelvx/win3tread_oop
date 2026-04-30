using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace win3tread_Sokolova
{
    public partial class Form1 : Form
    {
        // Потоки
        private Thread threadRect;
        private Thread threadEllipse;
        private Thread threadSymbols;

        // Флаг зупинки
        private bool isRunning = false;

        // Для генераторів
        private Random rand = new Random();

        public Form1()
        {
            InitializeComponent();

            richTextBox1.ReadOnly = true;
            richTextBox1.Font = new Font("Consolas", 10);
        }

        // ЗАПУСК
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (isRunning) return;

            isRunning = true;

            threadRect = new Thread(DrawRectangles);
            threadEllipse = new Thread(DrawEllipses);
            threadSymbols = new Thread(GenerateSymbols);

            threadRect.IsBackground = true;
            threadEllipse.IsBackground = true;
            threadSymbols.IsBackground = true;

            threadRect.Start();
            threadEllipse.Start();
            threadSymbols.Start();

            btnStart.Enabled = false;
            btnStop.Enabled = true;
        }

        // ЗУПИНКА
        private void btnStop_Click(object sender, EventArgs e)
        {
            isRunning = false;

            threadRect?.Join(200);
            threadEllipse?.Join(200);
            threadSymbols?.Join(200);

            btnStart.Enabled = true;
            btnStop.Enabled = false;
        }

        // МЕТОД 1: ПРЯМОКУТНИКИ
        private void DrawRectangles()
        {
            Random r = new Random();
            while (isRunning)
            {
                Bitmap bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White);
                    int x = r.Next(0, pictureBox1.Width - 50);
                    int y = r.Next(0, pictureBox1.Height - 50);
                    int w = r.Next(20, 80);
                    int h = r.Next(20, 80);
                    Color color = Color.FromArgb(r.Next(256), r.Next(256), r.Next(256));
                    using (Pen pen = new Pen(color, 3))
                    {
                        g.DrawRectangle(pen, x, y, w, h);
                    }
                }
                UpdatePictureBox(pictureBox1, bmp);
                Thread.Sleep(100);
            }
        }

        // МЕТОД 2: ЕЛІПСИ
        private void DrawEllipses()
        {
            Random r = new Random();
            while (isRunning)
            {
                Bitmap bmp = new Bitmap(pictureBox2.Width, pictureBox2.Height);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White);
                    int x = r.Next(0, pictureBox2.Width - 50);
                    int y = r.Next(0, pictureBox2.Height - 50);
                    int w = r.Next(20, 80);
                    int h = r.Next(20, 80);
                    Color color = Color.FromArgb(r.Next(256), r.Next(256), r.Next(256));
                    using (Pen pen = new Pen(color, 3))
                    {
                        g.DrawEllipse(pen, x, y, w, h);
                    }
                }
                UpdatePictureBox(pictureBox2, bmp);
                Thread.Sleep(100);
            }
        }

        // МЕТОД 3: SAFER + MD-2 + ГЕНЕРАТОР ПЛЕСА
        private void GenerateSymbols()
        {
            int step = 0;
            while (isRunning)
            {
                string output = "";
                int N = 8;

                switch (step % 3)
                {
                    case 0:
                        output = $"[SAFER]     {SAFER_Generate(N)}";
                        break;
                    case 1:
                        output = $"[MD-2]      {MD2_Generate(N)}";
                        break;
                    case 2:
                        output = $"[Плес]      {PlesGenerator(N)}";
                        break;
                }

                AppendTextToRichTextBox(output + Environment.NewLine);
                step++;
                Thread.Sleep(600);
            }
        }

        // SAFER 
        private string SAFER_Generate(int length)
        {
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            char[] result = new char[length];
            for (int i = 0; i < length; i++)
            {
                int sbox = SAFER_SBox(rand.Next(256));
                result[i] = chars[sbox % chars.Length];
            }
            return new string(result);
        }

        private int SAFER_SBox(int input)
        {
            
            return (input * 45 + 127) % 256;
        }

        // MD-2
        private string MD2_Generate(int length)
        {
            byte[] hash = new byte[16];
            rand.NextBytes(hash);
            string hex = BitConverter.ToString(hash).Replace("-", "").Substring(0, length);
            return hex.ToUpper();
        }

        // Генератор Плеса
        private uint pleasX = 12345;
        private string PlesGenerator(int length)
        {
            string result = "";
            for (int i = 0; i < length; i++)
            {
                pleasX = 1664525 * pleasX + 1013904223;
                char ch = (char)('A' + (pleasX % 26));
                result += ch;
            }
            return result;
        }

        // ОНОВЛЕННЯ UI
        private void UpdatePictureBox(PictureBox pb, Bitmap bmp)
        {
            if (pb.InvokeRequired)
            {
                pb.Invoke(new Action(() => { pb.Image?.Dispose(); pb.Image = bmp; }));
            }
            else
            {
                pb.Image?.Dispose();
                pb.Image = bmp;
            }
        }

        private void AppendTextToRichTextBox(string text)
        {
            if (richTextBox1.InvokeRequired)
            {
                richTextBox1.Invoke(new Action(() => richTextBox1.AppendText(text)));
            }
            else
            {
                richTextBox1.AppendText(text);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            isRunning = false;
            threadRect?.Join(200);
            threadEllipse?.Join(200);
            threadSymbols?.Join(200);
        }
    }
}