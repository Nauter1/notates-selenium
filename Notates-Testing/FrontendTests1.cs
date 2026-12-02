using System;
using System.Collections.Generic;
using System.Text;

namespace Notates_Testing
{
     [TestCaseOrderer("Notates_Testing.PriorityOrderer", "Notates_Testing")]
    internal class FrontendTests1
    {
        public string[] DataOfPost1 { get; set; } = { Guid.NewGuid().ToString(), "SeleniumDescription", "11111111", "01a1eefd-fc43-7002-9f0d-32a441940735" };
        public string[] DataOfPost2 { get; set; } = { "", "NewDescription", "22222222", "01a1eefd-fc43-7002-9f0d-32a441940735" };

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

            IWebElement saveButton = driver.FindElement(By.Id("savePost"));
            saveButton.Click();

            Thread.Sleep(250);

            //kontroll
            IWebElement thisPostButton = driver.FindElement(By.XPath($"//button[text()='{DataOfPost1[0]}']"));
            thisPostButton.Click();

            string postNameDetail = driver.FindElement(By.Id("postNameDetail")).Text;
            string postDescriptionDetail = driver.FindElement(By.Id("postDescriptionDetail")).Text;
            string postCategoryDetail = driver.FindElement(By.Id("postCategoryDetail")).Text;

            driver.Quit();

            Assert.Equal(DataOfPost1[0], postNameDetail);
            Assert.Equal(DataOfPost1[1], postDescriptionDetail);
            Assert.Equal(DataOfPost1[3], postCategoryDetail);
        }
        [Fact]
        [Order(2)]
        public void Should_NavigateToDetailsOfPost_WithPreviouslyCorrectData()
        {
            //Ülesseade
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "http://localhost:5173";
            Thread.Sleep(200);

            IWebElement navigateToPosts = driver.FindElement(By.Id("RL_Posts"));
            navigateToPosts.Click();
            Thread.Sleep(200);
            //tegevus
            IWebElement thisPost = driver.FindElement(By.XPath($"//button[text()='{DataOfPost1[0]}']"));
            thisPost.Click();
            //kontroll
            string postNameDetail = driver.FindElement(By.Id("postNameDetail")).Text;
            string postDescriptionDetail = driver.FindElement(By.Id("postDescriptionDetail")).Text;
            string postCategoryDetail = driver.FindElement(By.Id("postCategoryDetail")).Text;

            driver.Quit();

            Assert.Equal(DataOfPost1[0], postNameDetail);
            Assert.Equal(DataOfPost1[1], postDescriptionDetail);
            Assert.Equal(DataOfPost1[3], postCategoryDetail);
        }

        private static void InputPostData(IWebDriver driver, string[] dataOfPost)
        {
            IWebElement inputName = driver.FindElement(By.Id("PostTitle"));
            inputName.SendKeys(dataOfPost[0]);

            IWebElement inputDescription = driver.FindElement(By.Id("PostDescription"));
            inputDescription.SendKeys(dataOfPost[1]);

            IWebElement releaseDate = driver.FindElement(By.Id("ReleaseDate"));
            releaseDate.Click();
            releaseDate.SendKeys(dataOfPost[2]);

            IWebElement categoryId = driver.FindElement(By.Id("ContentLink"));
            categoryId.SendKeys(dataOfPost[3]);
        }
    }
}
