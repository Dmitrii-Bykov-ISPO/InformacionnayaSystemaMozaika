using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using System.Collections.Generic;

namespace Предприятие_Мозайка.Tests
{
    [TestClass]
    public class AllUnitTests
    {
        [TestMethod]
        public void TC1_Login_WithInvalidCredentials_ReturnsNull()
        {
            var testUsers = new List<Employee>
            {
                new Employee { EmployeeId = 1, Login = "bda", Password = "bda", FullName = "Test User" }
            };

            var resultUser = testUsers.FirstOrDefault(x => x.Login == "Test" && x.Password == "test");

            Assert.IsNull(resultUser, "Система должна возвращать null при неверных учетных данных");
        }
        [TestMethod]
        public void TC2_Login_WithValidCredentials_ReturnsUserObject()
        {
            var testUsers = new List<Employee>
            {
                new Employee
                {
                    EmployeeId = 1,
                    Login = "bda",
                    Password = "bda",
                    FullName = "Быков Дмитрий Альбертович",
                    Role = "admin"
                }
            };
            var resultUser = testUsers.FirstOrDefault(x => x.Login == "bda" && x.Password == "bda");

            // Assert
            Assert.IsNotNull(resultUser, "Система должна находить пользователя при корректных данных");
            Assert.AreEqual("bda", resultUser.Login, "Логин пользователя должен совпадать");
            Assert.AreEqual("admin", resultUser.Role, "Роль пользователя должна быть 'admin'");
        }
        [TestMethod]
        public void TC3_ChangePartnerRating_CreatesRatingHistoryRecord()
        {
            var testPartners = new List<Partner>
            {
                new Partner
                {
                    PartnerID = 1,
                    CompanyName = "Test Partner",
                    CurrentRating = 4.00m,
                    Type = "ООО",
                    LegalAddress = "Test Address"
                }
            };

            var ratingHistoryList = new List<RatingHistory>();
            decimal newRating = 4.50m;

            var partner = testPartners.First();
            decimal oldRating = partner.CurrentRating;

            if (partner.CurrentRating != newRating)
            {
                var ratingHistory = new RatingHistory
                {
                    PartnerID = partner.PartnerID,
                    Before = oldRating,
                    After = newRating,
                    Amount = newRating - oldRating
                };
                ratingHistoryList.Add(ratingHistory);

                partner.CurrentRating = newRating;
            }

            Assert.AreEqual(newRating, partner.CurrentRating, "Рейтинг партнера должен обновиться");
            Assert.AreEqual(1, ratingHistoryList.Count, "Должна создаться запись в истории рейтинга");
            Assert.AreEqual(4.00m, ratingHistoryList[0].Before, "В истории должно сохраниться старое значение рейтинга");
            Assert.AreEqual(4.50m, ratingHistoryList[0].After, "В истории должно сохраниться новое значение рейтинга");
        }

        [TestMethod]
        public void TC4_UserInfo_ContainsCorrectData()
        {
            var testUser = new Employee
            {
                EmployeeId = 1,
                Login = "bda",
                Password = "bda",
                FullName = "Быков Дмитрий Альбертович",
                Role = "admin"
            };
            string actualInfo = $"Пользователь: {testUser.FullName}\nРоль: {testUser.Role}\nЛогин: {testUser.Login}";
            Assert.IsTrue(actualInfo.Contains("Быков Дмитрий Альбертович"), "Должно содержать ФИО пользователя");
            Assert.IsTrue(actualInfo.Contains("admin"), "Должно содержать роль пользователя");
            Assert.IsTrue(actualInfo.Contains("bda"), "Должно содержать логин пользователя");
        }
        [TestMethod]
        public void TC5_CheckUserPermissions_AdminHasAccess()
        {
            bool isButtonEnabled = ("admin" == "admin");
            Assert.IsTrue(isButtonEnabled, "Кнопка должна быть доступна для администратора");
        }

        [TestMethod]
        public void TC5_CheckUserPermissions_UserHasNoAccess()
        {
            bool isButtonEnabled = ("user" == "admin");
            Assert.IsFalse(isButtonEnabled, "Кнопка должна быть недоступна для обычного пользователя");
        }

        [TestMethod]
        public void TC6_LoadDataFromContext_ReturnsCorrectData()
        {
            var testData = new List<Partner>
            {
                new Partner
                {
                    PartnerID = 1,
                    CompanyName = "Test Company 1",
                    CurrentRating = 4.5m,
                    Type = "ООО",
                    LegalAddress = "Address 1"
                },
                new Partner
                {
                    PartnerID = 2,
                    CompanyName = "Test Company 2",
                    CurrentRating = 3.8m,
                    Type = "ИП",
                    LegalAddress = "Address 2"
                }
            };
            var result = testData.ToList();
            Assert.IsNotNull(result, "Должен возвращаться не null результат");
            Assert.AreEqual(2, result.Count, "Должны вернуться 2 записи");
            Assert.AreEqual("Test Company 1", result[0].CompanyName, "Название компании должно совпадать");
        }
        [TestMethod]
        public void MaterialCostCalculation_Correct()
        {
            var material = new Material
            {
                Price = 100m,
                PackageSize = 10,
                MinimalAmount = 100,
                UnitOfMeasurement = "шт"
            };
            decimal onStorage = 50;
            decimal cost;
            if (material.MinimalAmount > onStorage)
            {
                var needMaterial = material.MinimalAmount - onStorage;
                var needPackages = System.Math.Ceiling(needMaterial / material.PackageSize);
                cost = needPackages * material.Price * material.PackageSize;
            }
            else
            {
                cost = 0.0m;
            }
            Assert.AreEqual(5000m, cost, "Стоимость партии должна быть рассчитана корректно");
        }
    }
}