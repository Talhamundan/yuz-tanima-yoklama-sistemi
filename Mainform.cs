using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace WindowsFormsApp56
{
    public partial class Mainform : Form
    {
        public Mainform()
        {
            Control.CheckForIllegalCrossThreadCalls = false;
            InitializeComponent();
        }

        BusinessRecognition recognition = new BusinessRecognition("D:\\", "Faces", "yuz.xml");
        Classifier_Train train = new Classifier_Train("D:\\", "Faces", "yuz.xml");
        private void Mainform_Load(object sender, EventArgs e)
        {
            Capture capture = new Capture();
            capture.Start();
            capture.ImageGrabbed += (a, b) =>
            {
                var image = capture.RetrieveBgrFrame();
                var grayimage = image.Convert<Gray, byte>();
                HaarCascade haaryuz = new HaarCascade("haarcascade_frontalface_alt2.xml");
                MCvAvgComp[][] Yuzler = grayimage.DetectHaarCascade(haaryuz, 1.2, 5, HAAR_DETECTION_TYPE.DO_CANNY_PRUNING, new Size(15, 15));
                MCvFont font = new MCvFont(FONT.CV_FONT_HERSHEY_COMPLEX, 0.5, 0.5);
                foreach (MCvAvgComp yuz in Yuzler[0])
                {
                    var sadeyuz = grayimage.Copy(yuz.rect).Convert<Gray, byte>().Resize(100, 100, INTER.CV_INTER_CUBIC);
                    //Resimler aynı boyutta olmalıdır. O yüzden Resize ile yeniden boyutlandırma yapılmıştır. Aksi taktirde Classifier_Train sınıfının 245. satırında hata alınacaktır.
                    pictureBox2.Image = sadeyuz.ToBitmap();
                    if (train != null)
                        if (train.IsTrained)
                        {
                            string name = train.Recognise(sadeyuz);
                            int match_value = (int)train.Get_Eigen_Distance;
                            image.Draw(name + " ", ref font, new Point(yuz.rect.X - 2, yuz.rect.Y - 2), new Bgr(Color.LightGreen));
                            txtFaceName.Text = name;                            
                        }
                    image.Draw(yuz.rect, new Bgr(Color.Red), 2);
                }
                pictureBox1.Image = image.ToBitmap();
            };
        }

        SqlConnection baglanti = new SqlConnection("server=.;Initial Catalog=OgrenciYoklama;Integrated Security=true");

        private void add_click(object sender, EventArgs e)
        {
            while (true)
            {
                try
                {
                    DateTime suan = DateTime.Now;
                    label4.Text = suan.ToString();
                    //string ogradsoyad;

                    baglanti.Open();

                    //SqlCommand cmd = new SqlCommand("SELECT ogradsoyad FROM ogrenci WHERE numara = @p1", baglanti);
                    //cmd.Parameters.AddWithValue("@p1", txtFaceName);
                    //ogradsoyad = cmd.ExecuteScalar()?.ToString();

                    SqlCommand komut = new SqlCommand("insert into durum(numara, ders, tarih) values(@p1, @p2, @p3)", baglanti);
                    komut.Parameters.AddWithValue("@p1", txtFaceName.Text);
                    //komut.Parameters.AddWithValue("@p2", ogradsoyad);
                    komut.Parameters.AddWithValue("@p2", ders.Text);
                    komut.Parameters.AddWithValue("@p3", suan);

                    komut.ExecuteNonQuery();
                    baglanti.Close();

                    txtFaceName.Text = "";

                    MessageBox.Show("Yoklama Başarıyla Alındı", "Bilgilendirme Penceresi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break; // Başarılı olduğu için döngüden çık
                }
                catch (Exception ex)
                {
                    baglanti.Close(); // Hata durumunda bağlantıyı kapat
                    DialogResult secenek = MessageBox.Show($"Yoklama Alınamadı, Devam etmek istiyor musunuz? Hata: {ex.Message}", "Bilgilendirme Penceresi", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                    if (secenek == DialogResult.No)
                    {
                        break; // Kullanıcı devam etmek istemiyorsa döngüden çık
                    }
                }
            }
            /*Etiket:
            try
            {
                DateTime suan = DateTime.Now;
                label4.Text = suan.ToString();

                baglanti.Open();
                SqlCommand komut = new SqlCommand("insert into durum(numara, ders, tarih) values(@p1, @p2,@p3)", baglanti);
                komut.Parameters.AddWithValue("@p1", txtFaceName.Text);
                komut.Parameters.AddWithValue("@p2", ders.Text);
                komut.Parameters.AddWithValue("@p3", label4.Text);


                komut.ExecuteNonQuery();
                baglanti.Close();

                txtFaceName.Text = "";

                DialogResult secenek = MessageBox.Show("Yoklama Başarıyla Alındı", "Bilgilendirme Penceresi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (secenek == DialogResult.OK)
                {
                    goto Etiket;
                }
            }
            catch (Exception)
            {
                DialogResult secenekk = MessageBox.Show("Yoklama Alınamadı, Devam etmek istiyor musunuz?", "Bilgilendirme Penceresi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (secenekk == DialogResult.Yes)
                {
                    goto Etiket;
                }                
            }       */
        }

        private void ogrkyt_Click(object sender, EventArgs e)
        {
            trainingformpass f1 = new trainingformpass();
            this.Hide();
            f1.Show();
        }
    }
}
