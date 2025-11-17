using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestPlatform.Common.Telemetry;
using NUnit.Framework.Internal;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.DevTools.V127.Input;
using OpenQA.Selenium.Support.UI;
using TechTalk.SpecFlow;

namespace AutomationAM.StepDefinitions
{

    [Binding]
    internal class StepDefinition
    {
        IWebDriver webdriver;
        String color;
        public void closeNavigator()
        {
            Thread.Sleep(5000);
            this.webdriver.Close();
        }

        [Given(@"user navigates to url ""(.*)""")]
        public void GivenUserNavigatesToUrl(string url)
        {
            webdriver = new ChromeDriver();
            webdriver.Manage().Window.Maximize();
            webdriver.Navigate().GoToUrl(url);  
        }
        [When(@"fill ""(.*)""")]
        public void preencherDados(string email)
        {
            IWebElement webElement = webdriver.FindElement(By.XPath("//*[@id=\"usernameOrEmail\"]"));
            webElement.SendKeys(email);
            Thread.Sleep(2000);


        }
        [When (@"fill (.*), (.*) e (.*)")]
        public void preencherDados(string nome, string sobrenome, string telefone)
        {
            IWebElement webElement = webdriver.FindElement(By.XPath("//*[@id=\"nome\"]"));
            webElement.SendKeys(nome);
            webElement = webdriver.FindElement(By.XPath("//*[@id=\"sobrenome\"]"));
            webElement.SendKeys(sobrenome);
            webElement = webdriver.FindElement(By.XPath("//*[@id=\"telefone\"]"));
            webElement.SendKeys(telefone);
            Thread.Sleep(2000);


        }
        [Then (@"clicks in send button")]
        public void click()
        {
            IWebElement webElement = webdriver.FindElement(By.XPath("//*[@id=\"enviar\"]"));
            Assert.IsTrue(webElement.Displayed);
            webElement.Click();


            Thread.Sleep(2000);
            webElement = webdriver.FindElement(By.XPath("//*[@id=\"modal\"]/div/span"));
            webElement.Click();

            closeNavigator();
        }

        [Then(@"clicks in continue button")]
        public void click_continue()
        {
            IWebElement webElement = webdriver.FindElement(By.XPath("//*[@id=\"primary\"]/div/main/div[2]/div/form/div[1]/div[2]/button"));
            Assert.IsTrue(webElement.Displayed);
            webElement.Click();

        }

        [Then(@"validate if user not exists")]
        public void validate_user()
        {
            IWebElement webElement = webdriver.FindElement(By.XPath("//*[@id=\"primary\"]/div/main/div[2]/div/form/div[1]/div[1]/div[1]/span"));
            Assert.IsTrue(webElement.Displayed);
            String elemento = webElement.Text;
            Assert.True(elemento.Contains("User does not exist"));



        }

        [When (@"selects (.*)")]
        public void select(string cor)
        {
            color = cor;
            IWebElement combo = webdriver.FindElement(By.XPath("//*[@id=\"cor\"]"));
            SelectElement selectElement = new SelectElement(combo);
            selectElement.SelectByText(cor);

            Thread.Sleep(2000);
        }
        [Then (@"validates if color was selected")]
        public void validates()
        {
            String fundo = webdriver.FindElement(By.XPath("/html/body/div/div[2]")).GetCssValue("background-color");


            if (String.Equals(color, "Azul"))
            {
                Assert.True(fundo.Contains("rgba(173, 216, 230, 1)"));


            }
            else if (String.Equals(color, "Amarelo"))
            {
                Assert.True(fundo.Contains("rgba(247, 220, 111, 1)"));

            }
            else if (String.Equals(color, "Vermelho"))
            {
                Assert.True(fundo.Contains("rgba(255, 0, 0, 1)"));
            }
            closeNavigator();

        }
        [When(@"clicks in hour button")]
        public void click_hour()
        {
            IWebElement webElement = webdriver.FindElement(By.XPath("//*[@id=\"horario\"]"));
            webElement.Click();

        }
        [Then (@"checks if greeting is right")]
        public void check_greeting()
        {
            String saudacao = webdriver.FindElement(By.XPath("//*[@id=\"mensagem\"]")).Text;


            String horario = DateTime.Now.ToString("HH");

            int h;
            if (int.TryParse(horario, out h))
            {
                if (h >= 0 && h < 12)
                {
                    Assert.True(saudacao.Contains("Bom dia"));
                }
                else if (h > 12 && h < 18)
                {
                    Assert.True(saudacao.Contains("Boa tarde"));

                }
                else if (h > 18 && h <= 23)
                {
                    Assert.True(saudacao.Contains("Boa noite"));
                }
            }
            closeNavigator();

        }
    }
}
