/*
 * Temat projektu:   Wyostrzanie obrazu
 * Opis:             graficzny interfejs aplikacji. Obsługuje interakcję z użytkownikiem,
 *                   wybór trybu ASM lub C# oraz liczby wątków wczytywanie/zapisywanie 
 *                   plików oraz wizualizację wyników.
 *                   
 * Autor:            Konrad Salej
 * Semestr/Rok:      Semestr 5, Rok akademicki 2025/2026
 */

using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Diagnostics;

namespace JaProj
{
    public partial class Form1 : Form
    {
        // UI Controls
        private Button btnLoad;
        private Button btnProcess;
        private Button btnSave; 
        private PictureBox pbOriginal;
        private PictureBox pbResult;
        private NumericUpDown numThreads;
        private CheckBox cbUseAsm;
        private Label lblTime;

        // Przechowywanie obrazu
        private Bitmap originalBitmap;

        // Instancja logiki (bez zmian)
        private ImageSharpening sharpening = new ImageSharpening();

        public Form1()
        {
            this.Text = "Projekt JA - Wyostrzanie Obrazu";
            this.Size = new Size(1200, 700);
            InitializeCustomInterface();
        }

        private void InitializeCustomInterface()
        {
            // Przycisk WCZYTAJ
            btnLoad = new Button();
            btnLoad.Text = "Wczytaj Obraz";
            btnLoad.Location = new Point(12, 12);
            btnLoad.Size = new Size(120, 40);
            btnLoad.Click += new EventHandler(this.btnLoad_Click);
            this.Controls.Add(btnLoad);

            // Przycisk URUCHOM
            btnProcess = new Button();
            btnProcess.Text = "Uruchom";
            btnProcess.Location = new Point(140, 12);
            btnProcess.Size = new Size(120, 40);
            btnProcess.Click += new EventHandler(this.btnProcess_Click);
            this.Controls.Add(btnProcess);

            // Przycisk ZAPISZ 
            btnSave = new Button();
            btnSave.Text = "Zapisz Wynik";
            btnSave.Location = new Point(268, 12); 
            btnSave.Size = new Size(120, 40);
            btnSave.Click += new EventHandler(this.btnSave_Click);
            this.Controls.Add(btnSave);

           

            // Etykieta wątków
            Label lblThreads = new Label();
            lblThreads.Text = "Wątki:";
            lblThreads.Location = new Point(410, 25); 
            lblThreads.AutoSize = true;
            this.Controls.Add(lblThreads);

            // Wybór liczby wątków
            numThreads = new NumericUpDown();
            numThreads.Minimum = 1;
            numThreads.Maximum = 64;
            numThreads.Value = Environment.ProcessorCount;
            numThreads.Location = new Point(460, 22); 
            numThreads.Size = new Size(50, 25);
            this.Controls.Add(numThreads);

            // Checkbox ASM
            cbUseAsm = new CheckBox();
            cbUseAsm.Text = "Użyj Biblioteki ASM";
            cbUseAsm.Location = new Point(530, 22);
            cbUseAsm.AutoSize = true;
            cbUseAsm.Checked = true;
            this.Controls.Add(cbUseAsm);

            // Czas wykonania
            lblTime = new Label();
            lblTime.Text = "Czas: ---";
            lblTime.Location = new Point(680, 25); 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Arial", 10, FontStyle.Bold);
            this.Controls.Add(lblTime);

            // Obraz oryginalny
            pbOriginal = new PictureBox();
            pbOriginal.Location = new Point(12, 70);
            pbOriginal.Size = new Size(570, 550);
            pbOriginal.BorderStyle = BorderStyle.FixedSingle;
            pbOriginal.SizeMode = PictureBoxSizeMode.Zoom;
            this.Controls.Add(pbOriginal);

            // Obraz wynikowy
            pbResult = new PictureBox();
            pbResult.Location = new Point(600, 70);
            pbResult.Size = new Size(570, 550);
            pbResult.BorderStyle = BorderStyle.FixedSingle;
            pbResult.SizeMode = PictureBoxSizeMode.Zoom;
            this.Controls.Add(pbResult);
        }

        // --- OBSŁUGA ZDARZEŃ ---

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Obrazy|*.jpg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Bitmap temp = new Bitmap(ofd.FileName);
                    originalBitmap = new Bitmap(temp.Width, temp.Height, PixelFormat.Format24bppRgb);
                    using (Graphics g = Graphics.FromImage(originalBitmap))
                    {
                        g.DrawImage(temp, 0, 0, temp.Width, temp.Height);
                    }
                    pbOriginal.Image = originalBitmap;
                    pbResult.Image = null; // Czyścimy stary wynik
                    lblTime.Text = "Czas: ---";
                }
            }
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (originalBitmap == null)
            {
                MessageBox.Show("Najpierw wczytaj obraz!");
                return;
            }

            int w = originalBitmap.Width;
            int h = originalBitmap.Height;

            Bitmap resultBitmap = new Bitmap(originalBitmap);

            BitmapData srcData = originalBitmap.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = resultBitmap.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);

            int stride = srcData.Stride;
            int widthBytes = w * 3;
            IntPtr ptrSrc = srcData.Scan0;
            IntPtr ptrDst = dstData.Scan0;

            int threadsCount = (int)numThreads.Value;
            bool useAsm = cbUseAsm.Checked;

            Stopwatch sw = Stopwatch.StartNew();

            sharpening.ProcessImage(ptrSrc, ptrDst, stride, h, widthBytes, threadsCount, useAsm);

            sw.Stop();

            originalBitmap.UnlockBits(srcData);
            resultBitmap.UnlockBits(dstData);

            pbResult.Image = resultBitmap;
            lblTime.Text = $"Czas: {sw.Elapsed.TotalMilliseconds:F4} ms | Tryb: {(useAsm ? "ASM" : "C#")}";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (pbResult.Image == null)
            {
                MessageBox.Show("Najpierw przetwórz obraz, aby go zapisać!");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Obraz JPEG|*.jpg|Obraz PNG|*.png|Obraz BMP|*.bmp";
                sfd.Title = "Zapisz wynik jako...";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // Określenie formatu na podstawie rozszerzenia
                    ImageFormat format = ImageFormat.Jpeg;
                    string ext = System.IO.Path.GetExtension(sfd.FileName).ToLower();

                    if (ext == ".png") format = ImageFormat.Png;
                    else if (ext == ".bmp") format = ImageFormat.Bmp;

                    // Zapis
                    pbResult.Image.Save(sfd.FileName, format);
                    MessageBox.Show("Obraz został zapisany pomyślnie!");
                }
            }
        }
    }
}