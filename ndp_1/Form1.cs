/****************************************************************************
**					SAKARYA ÜNÝVERSÝTESÝ
**				BÝLGÝSAYAR VE BÝLÝÞÝM BÝLÝMLERÝ FAKÜLTESÝ
**				    BÝLGÝSAYAR MÜHENDÝSLÝÐÝ BÖLÜMÜ
**				   NESNEYE DAYALI PROGRAMLAMA DERSÝ
**					2023-2024 BAHAR DÖNEMÝ
**	
**				ÖDEV NUMARASI..........:1
**				ÖÐRENCÝ ADI............:YUNUS EMRE YILDIZ
**				ÖÐRENCÝ NUMARASI.......:B231210378
**                         DERSÝN ALINDIÐI GRUP...:A GRUBU
****************************************************************************/


using System.Windows.Forms;

namespace deneme3
{
    public partial class Form1 : Form
    {
        private bool dosyaDegisti = true;
        string dosyaYolu = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void tümünüSeçToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectAll();
        }

        private void kesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Cut();
        }

        private void kopyalaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Copy();
        }

        private void yapýþtýrToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }
        private void ChangeSelectedTextColor(Color newColor)
        {
            int selectionStart = richTextBox1.SelectionStart;
            int selectionLength = richTextBox1.SelectionLength;
            richTextBox1.SelectionColor = newColor;
            richTextBox1.Select(selectionStart, selectionLength);
        }

        private void yazýRengiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK) // seçilen rengi kullanarak yazý rengini deðiþtir.
            {
                ChangeSelectedTextColor(colorDialog1.Color);
            }
        }
        private void HighlightSelectedText(Color highlightColor)
        {
            // Seçili metin aralýðýný al
            int selectionStart = richTextBox1.SelectionStart;
            int selectionLength = richTextBox1.SelectionLength;

            // Seçili metnin arka plan rengini deðiþtir
            richTextBox1.SelectionBackColor = highlightColor;

            // Orijinal metin aralýðýný geri yükle
            richTextBox1.Select(selectionStart, selectionLength);
        }

        private void zeminRengiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                // Seçilen rengi kullanarak metnin arka plan rengini deðiþtir
                HighlightSelectedText(colorDialog1.Color);
            }
        }
        private void ChangeSelectedTextFont(Font newFont)
        {
            int selectionStart = richTextBox1.SelectionStart;
            int selectionLength = richTextBox1.SelectionLength;
            richTextBox1.SelectionFont = newFont;
            richTextBox1.Select(selectionStart, selectionLength);
        }

        private void yazýÇeþitiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK) // seçilen fontu kullanarak yazý fontunu deðiþtir.
            {
                ChangeSelectedTextFont(fontDialog1.Font);
            }
        }

        private bool DosyaKaydedilmediMi()
        {
            // Eðer dosyanýn içeriði deðiþtirilmiþse veya dosya yolu belirtilmemiþse
            if (dosyaDegisti == true) // RÝCH TEXT BOX  ta deðþiklik yapýldýysa
            {
                // Kullanýcýya dosyayý kaydetmek isteyip istemediðini sor
                DialogResult result = MessageBox.Show("Dosyayý kaydetmek istiyor musunuz?", "Uyarý", MessageBoxButtons.YesNoCancel);

                // Kullanýcý evet derse dosyayý kaydet
                if (result == DialogResult.Yes)
                {
                    dosyaKaydetToolStripMenuItem_Click(this, EventArgs.Empty);
                }
                // Kullanýcý hayýr derse dosyayý kaydetme
                else if (result == DialogResult.No)
                {
                    return false;
                }
                // Kullanýcý iptal derse iþlemi iptal et
                else if (result == DialogResult.Cancel)
                {
                    return true;
                }
            }
            return false;
        }

        private void dosyaKaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "Rich Text Format|*.rtf|All Files|*.*";
            saveFileDialog1.Title = "DOYSA KAYDETME";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)// dosya kaydedilmemiþse dosya kaydetme iþlemini yapar.
            {
                // Dosyayý seçilen yola ve isme RTF formatýnda kaydet
                string filePath = saveFileDialog1.FileName;
                richTextBox1.SaveFile(filePath, RichTextBoxStreamType.RichText);
            }
            dosyaYolu = "";
            dosyaDegisti = false;

        }

        private void dosyaAçToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DosyaKaydedilmediMi())// dosya kaydedilmemiþse dosya kaydetme iþlemini yapar.
            {
                // Dosya açma iþlemini iptal et
                return;
            }
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "Rich Text Format|*.rtf|All Files|*.*";
            openFileDialog1.Title = "DOSYA AÇMA";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Dosyayý seçilen yoldan yükle
                string filePath = openFileDialog1.FileName;
                richTextBox1.LoadFile(filePath, RichTextBoxStreamType.RichText);
            }

        }

        private void yeniToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DosyaKaydedilmediMi())// dosya kaydedilmemiþse dosya kaydetme iþlemini yapar.
            {
                // Dosya açma iþlemini iptal et
                return;
            }
            richTextBox1.Clear();

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {

            if (DosyaKaydedilmediMi()) // dosya kaydedilmemiþse dosya kaydetme iþlemini yapar.
            {
                // Formun kapanmasýný iptal et
                e.Cancel = true;
            }

        }

        private void çýkýþToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DosyaKaydedilmediMi()) // dosya kadedilmemiþse dosya kaydetme iþlemini yapar.
            {
                // Dosya açma iþlemini iptal et
                return;
            }
            Application.Exit();

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            richTextBox1.Cut();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            richTextBox1.Copy();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK) //kullanýcý bir font seçtikten sonra tamama basarsa
            {
                ChangeSelectedTextFont(fontDialog1.Font); //seçilen fontu kullanrak fontu deðiþtirir.
            }
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK) //kullanýcý bir renk seçtikten sonra tamama basarsa
            {
                ChangeSelectedTextColor(colorDialog1.Color);  // seçilen rengi kullanarak yazý rengini deðiþtir.
            }
        }

        private void toolStripButton6_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)//kullanýcý bir renk seçtikten sonra tamama basarsa
            {
                // Seçilen rengi kullanarak metnin arka plan rengini deðiþtir
                HighlightSelectedText(colorDialog1.Color);
            }
        }

        private void cToolStripMenuItem2_Click(object sender, EventArgs e) //c
        {
            richTextBox1.Text = " #include <stdio.h>\r\n\r\nint main() {\r\n    // Kodunuzu bu alana giriniz. \r\n    return 0;\r\n}";
        }

        private void cToolStripMenuItem_Click(object sender, EventArgs e) //c#
        {
            richTextBox1.Text = "using System;\r\n\r\nclass Program\r\n{\r\n    static void Main(string[] args)\r\n    {\r\n        // Kodunuzu buraya giriniz. \r\n    }\r\n}\r\n";
        }

        private void cToolStripMenuItem1_Click(object sender, EventArgs e) //c++
        {
            richTextBox1.Text = "#include <iostream>\r\n\r\nint main() {\r\n    // Kodunuzu buraya giriniz. \r\n    return 0;\r\n}\r\n";
        }
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            // TextBox içeriði deðiþtiðinde çalýþacak olay
            dosyaDegisti = true;
        }

        private void arkaPlanRengiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK) //kullanýcý bir renk seçtikten sonra tamama basarsa
            {
                richTextBox1.BackColor = colorDialog1.Color;
            }
        }
        //CONTEXT

        private void kesToolStripMenuItem1_Click(object sender, EventArgs e) //kes context
        {
            richTextBox1.Cut();
        }

        private void kopyalaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            richTextBox1.Copy();
        }

        private void yapýþtýrToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }

        private void yazýRengiToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK) // seçilen rengi kullanarak yazý rengini deðiþtir.
            {
                ChangeSelectedTextColor(colorDialog1.Color);
            }
        }

        private void zeminRengihighlighterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                // Seçilen rengi kullanarak metnin arka plan rengini deðiþtir
                HighlightSelectedText(colorDialog1.Color);
            }
        }

        private void arkaPlanRengiToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK) //kullanýcý bir renk seçtikten sonra tamama basarsa
            {
                richTextBox1.BackColor = colorDialog1.Color;
            }
        }

        private void yazýÇeþitiToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK) //kullanýcý bir font seçtikten sonra tamama basarsa
            {
                ChangeSelectedTextFont(fontDialog1.Font); //seçilen fontu kullanrak fontu deðiþtirir.
            }
        }
    }
}
