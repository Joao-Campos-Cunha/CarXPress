
using Microsoft.VisualStudio.Web.CodeGeneration.Design;
using Microsoft.VisualStudio.TestPlatform.TestHost;

using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using Microsoft.AspNetCore.Mvc.Testing;


namespace CarXpressTesteIntegracao
{
    [TestClass]
    public sealed class TestAtualizarCliente
    {[TestMethod]
        public async Task Test_AtualizarPerfilCliente_ComDadosValidos_DeveRetornarNoContent()
        {
            // Arrange
            var factory = new WebApplicationFactory<Program>();
            var client = factory.CreateClient();

            var tokenJwt = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1bmlxdWVfbmFtZSI6ImEyMzUxOUBhbHVub3MuaXBjYS5wdCIsIm5hbWVpZCI6IjQiLCJyb2xlIjoiY2xpZW50ZSIsInJvbGVJZCI6IjEiLCJuYmYiOjE3NDczMTcyMjMsImV4cCI6MTc0NzMyMDgyMywiaWF0IjoxNzQ3MzE3MjIzfQ.9JP_haQRyqWtqT1i-rroR9D-FMNk661YMWEGD0NL81U"; // Token de teste
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenJwt);

            var form = new MultipartFormDataContent();
            form.Add(new StringContent("Joao Cunha"), "NomeCliente");
            form.Add(new StringContent("2004-10-17T00:00:00"), "DataNascCliente");
            form.Add(new StringContent("Rua Dr.Raul Faria"), "RuaCliente");
            form.Add(new StringContent("925178984"), "ContactoC1");
            form.Add(new StringContent("987654321"), "ContactoC2");
            form.Add(new StringContent("4740639"), "CodigoPostal");
            form.Add(new StringContent("p"), "Localidade");

            // Se quiseres testar com imagem (opcional)
            // var imagePath = "/caminho/para/imagem.jpg";
            // var imageBytes = File.ReadAllBytes(imagePath);
            // var fileContent = new ByteArrayContent(imageBytes);
            // fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
            // form.Add(fileContent, "ImagemCliente", "imagem.jpg");

            // Act
            var response = await client.PutAsync("api/clientes/me", form);
            var responseBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine(responseBody);

            // Assert
            Assert.AreEqual(HttpStatusCode.NoContent, response.StatusCode);
        }
    }
}
