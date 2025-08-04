using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
// Passo 1: Adicionar as diretivas using necessárias
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using Xunit; // Assumindo que você está usando xUnit, como o [Fact] sugere

namespace TestProject1
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            // arrange - Dado que um navegador está aberto

            // Passo 2: Configurar o WebDriverManager ANTES de criar o driver
            // Esta linha faz a mágica: verifica a versão do Chrome, baixa o driver compatível e o configura.
            new DriverManager().SetUpDriver(new ChromeConfig());

            // Passo 3: Instanciar o ChromeDriver SEM passar o caminho do executável
            // O WebDriverManager já cuidou de tudo.
            IWebDriver driver = new ChromeDriver();

            // O código antigo foi removido:
            // IWebDriver driver = new ChromeDriver(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location));

            try
            {
                // act - Quando navego para a URL https://caelum.com.br
                driver.Navigate().GoToUrl("https://www.caelum.com.br"); // URL corrigida para o site principal

                // assert - Então espero que a página apresentada seja da Caelum
                Assert.Contains("Caelum", driver.Title);
            }
            finally
            {
                // É uma boa prática sempre fechar o navegador no final, mesmo se o teste falhar.
                driver.Quit();
            }
        }
    }
}