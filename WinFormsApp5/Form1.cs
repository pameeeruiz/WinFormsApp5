

namespace WinFormsApp5
{
    using System.Net.Http;
    using System.Text;
    using System.Text.Json;
    public partial class Form1 : Form
    {
        HttpClient client = new HttpClient();
        LoginResponseDTO loginResponse = new LoginResponseDTO();

        public Form1()
        {
            InitializeComponent();
        }


        private async Task<string> Login()
        {
            LoginDTO objLogin = new LoginDTO
            {
                Usuario = "admin",
                Password = "1234"
            };

            string json = JsonSerializer.Serialize(objLogin);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage respuesta = client.PostAsync("https://localhost:7071/api/Auth/login", content).Result;

            if (!respuesta.IsSuccessStatusCode)
            {
                MessageBox.Show("Error en la solicitud");
            }
            else
            {
                string respuestaJson = respuesta.Content.ReadAsStringAsync().Result;
                loginResponse = JsonSerializer.Deserialize<LoginResponseDTO>(respuestaJson);
                MessageBox.Show($"Token: {loginResponse.token}");
            }

            return loginResponse.token;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            await Login();
        }

        private void btnDatos_Click(object sender, EventArgs e)
        {
            HttpClient cliente = new HttpClient();

            cliente.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", loginResponse.token);

            var datos = cliente.GetAsync("https://localhost:7071/api/Productos/regresarTodaLista").Result;
            string Json = datos.Content.ReadAsStringAsync().Result;

            List<Producto> listaProductos = JsonSerializer.Deserialize<List<Producto>>(Json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        }
    }
}
