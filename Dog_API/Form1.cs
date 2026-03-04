using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Dog_API
{
    public partial class Form1 : Form
    {
        private static readonly HttpClient client = new HttpClient();   
        public Form1()
        {
            InitializeComponent();
        }

        static void GetJsonFromApi(PictureBox pictureBox)
        {
            string url = "https://dog.ceo/api/breeds/image/random";

            HttpResponseMessage response = client.GetAsync(url).Result;

            if (response.IsSuccessStatusCode)
            {
                string responseBody = response.Content.ReadAsStringAsync().Result;

                DogResponse dog = JsonConvert.DeserializeObject<DogResponse>(responseBody);

                pictureBox.Load(dog.message); 
            }
            else
            {
                MessageBox.Show($"Hiba: {response.StatusCode}");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            GetJsonFromApi(pictureBox1);
            GetJsonFromApi(pictureBox2);
            GetJsonFromApi(pictureBox3);
            GetJsonFromApi(pictureBox4);
        }
    }
}
