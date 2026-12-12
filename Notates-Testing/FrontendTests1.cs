using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;


namespace Notates_Testing
{
    [TestCaseOrderer("Notates_Testing.PriorityOrderer", "Notates-Testing")]
    [assembly: CollectionBehaviour(DisableTestParallelization = true)]
    public class FrontendTests1
    {
        public static string ThisRunGuid { get; set; }
        public string[] DataOfPost1 { get; set; } = { "", "SeleniumDescription", "11111111", Guid.NewGuid().ToString(), "http://google.com" };
        public string[] DataOfPost2 { get; set; } = { "", "NewDescription", "22222222", Guid.NewGuid().ToString(), "http://neti.ee" };

        [Fact] //siin on test
        [Order(1)] //järjekorranumber
        public void Should_NavigateToCreate_AddPost_WithCorrectData()
        {
            //Ülesseade
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "http://localhost:5173";
            Thread.Sleep(200);

            IWebElement navigateToPosts = driver.FindElement(By.Id("RL_Posts"));
            navigateToPosts.Click();
            Thread.Sleep(200);
            IWebElement navigateToCreatePost = driver.FindElement(By.Id("CreatePost"));
            navigateToCreatePost.Click();
            //tegevus
            InputPostData(driver, DataOfPost1);
            ThisRunGuid = DataOfPost1[3];

            IWebElement saveButton = driver.FindElement(By.Id("savePost"));
            saveButton.Click();

            Thread.Sleep(250);

            //kontroll
            IWebElement thisPostButton = driver.FindElement(By.XPath($"//button[text()='{ThisRunGuid}']"));
            thisPostButton.Click();

            string postTitleDetail = driver.FindElement(By.Id("postTitleDetail")).Text;
            string postDescriptionDetail = driver.FindElement(By.Id("postDescriptionDetail")).Text;
            string postContentDetail = driver.FindElement(By.Id("postContentDetail")).Text;

            driver.Quit();

            //Assert.Equal(DataOfPost1[0], postTitleDetail);
            Assert.Equal(DataOfPost1[1], postDescriptionDetail);
            Assert.Equal(DataOfPost1[4], postContentDetail);
        }
        [Fact]
        [Order(2)]
        public void Should_NavigateToDetailsOfPost_WithPreviouslyCorrectData()
        {
            //Ülesseade
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "http://localhost:5173";
            Thread.Sleep(2000);

            string idToFind = ThisRunGuid;

            IWebElement navigateToPosts = driver.FindElement(By.Id("RL_Posts"));
            navigateToPosts.Click();
            Thread.Sleep(200);
            //tegevus
            IWebElement thisPost = driver.FindElement(By.XPath($"//button[text()='{ThisRunGuid}']"));
            thisPost.Click();
            Thread.Sleep(1000);
            //kontroll
            string postTitleDetail = driver.FindElement(By.Id("postTitleDetail")).Text;
            string postDescriptionDetail = driver.FindElement(By.Id("postDescriptionDetail")).Text;
            string postContentDetail = driver.FindElement(By.Id("postContentDetail")).Text;

            driver.Quit();

            Assert.Equal(ThisRunGuid, postTitleDetail);
            Assert.Equal(DataOfPost1[1], postDescriptionDetail);
            Assert.Equal(DataOfPost1[4], postContentDetail);
        }
        [Fact]
        [Order(3)]
        public void Should_UpdatePreviouslyCreatedPost_WithNewCorrectData()
        {
            //Ülesseade
            FirefoxOptions privateOptions = new FirefoxOptions();
            privateOptions.AddArgument("--private");
            privateOptions.SetPreference("browser.privatebrowsing.autostart", true);

            IWebDriver driver = new FirefoxDriver(privateOptions);

            driver.Url = "http://localhost:5173";
            Thread.Sleep(2000);

            string idToFind = ThisRunGuid;

            IWebElement navigateToPosts = driver.FindElement(By.Id("RL_Posts"));
            navigateToPosts.Click();
            Thread.Sleep(200);
            //tegevus
            IWebElement thisPost = driver.FindElement(By.XPath($"//button[text()='{ThisRunGuid}']"));
            thisPost.Click();
            IWebElement thisEdit = driver.FindElement(By.Id("EditPost"));
            thisEdit.Click();
            ClearPostData(driver);
            Thread.Sleep(1000);
            InputPostData(driver, DataOfPost2);
            Thread.Sleep(10000);
            IWebElement thisSave = driver.FindElement(By.Id("savePost"));
            thisSave.Click();
            ThisRunGuid = DataOfPost2[3];
            Thread.Sleep(1000);
            //kontroll
            string postTitleDetail = driver.FindElement(By.Id("postTitleDetail")).Text;
            string postDescriptionDetail = driver.FindElement(By.Id("postDescriptionDetail")).Text;
            string postContentDetail = driver.FindElement(By.Id("postContentDetail")).Text;

            driver.Quit();

            Assert.Equal(ThisRunGuid, postTitleDetail);
            Assert.Equal(DataOfPost2[1], postDescriptionDetail);
            Assert.Equal(DataOfPost2[4], postContentDetail);

        }
        [Fact]
        [Order(4)]
        public void Should_DeletePreviouslyCreatedPost_WhenPostFound()
        {
            bool canAssert = false;
            //Ülesseade
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "http://localhost:5173";
            Thread.Sleep(2000);

            string idToFind = ThisRunGuid;

            IWebElement navigateToPosts = driver.FindElement(By.Id("RL_Posts"));
            navigateToPosts.Click();
            Thread.Sleep(200);
            //tegevus
            IWebElement thisPost = driver.FindElement(By.XPath($"//button[text()='{ThisRunGuid}']"));
            thisPost.Click();
            Thread.Sleep(1000);
            //kontroll
            string postTitleDetail = driver.FindElement(By.Id("postTitleDetail")).Text;
            string postDescriptionDetail = driver.FindElement(By.Id("postDescriptionDetail")).Text;
            string postContentDetail = driver.FindElement(By.Id("postContentDetail")).Text;
            bool isFound = false;
            if (postTitleDetail == ThisRunGuid && postDescriptionDetail == DataOfPost2[1] && postContentDetail == DataOfPost2[4])
            {
                canAssert = true;

                IWebElement DeleteThis = driver.FindElement(By.Id("DeletePost"));
                DeleteThis.Click();
                //Thread.Sleep(1000);
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(1));
                IAlert alert = wait.Until(d => d.SwitchTo().Alert());
                Thread.Sleep(2000);
                alert.Accept();
                Thread.Sleep(1000);
                var elementes = driver.FindElements(By.TagName("button"));
                foreach (IWebElement driveritem in elementes)
                {
                    if(driveritem.Text == DataOfPost2[1])
                    {
                        isFound = true;
                        break;
                    }
                }
            }

            //ässört
            Assert.True(canAssert);
            Assert.False(isFound);
            driver.Quit();
        }
        private void ClearPostData(IWebDriver driver)
        {
            IWebElement inputName = driver.FindElement(By.Id("PostTitle"));
            inputName.Clear();

            IWebElement inputDescription = driver.FindElement(By.Id("PostDescription"));
            inputDescription.Clear();

            IWebElement releaseDate = driver.FindElement(By.Id("ReleaseDate"));
            releaseDate.Click();
            releaseDate.Clear();


            IWebElement imageUrl = driver.FindElement(By.Id("ContentLink"));
            imageUrl.Clear();
            Thread.Sleep(500);

            inputDescription.SendKeys(Keys.Control + "a");
            inputDescription.SendKeys(Keys.Backspace);
            Thread.Sleep(500);

            imageUrl.SendKeys(Keys.Control + "a");
            imageUrl.SendKeys(Keys.Backspace);
            Thread.Sleep(500);
        }

        private static void InputPostData(IWebDriver driver, string[] dataOfPost)
        {
            IWebElement inputName = driver.FindElement(By.Id("PostTitle"));
            inputName.Clear();
            inputName.Click();
            inputName.SendKeys(dataOfPost[3]);

            IWebElement inputDescription = driver.FindElement(By.Id("PostDescription"));
            inputDescription.Clear();
            inputDescription.Click();
            inputDescription.SendKeys(dataOfPost[1]);

            IWebElement releaseDate = driver.FindElement(By.Id("ReleaseDate"));
            releaseDate.Clear();
            releaseDate.Click();
            releaseDate.SendKeys(dataOfPost[2]);

            IWebElement imageUrl = driver.FindElement(By.Id("ContentLink"));
            imageUrl.Clear();
            imageUrl.Click();
            imageUrl.SendKeys(dataOfPost[4]);
        }
    }

}
