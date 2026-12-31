using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShoppingMall.ClientApp.Business;
using System.Collections.Generic;
using ShoppingMall.Web.Util;

namespace ShoppingMall.ClientApp.Service.Test
{
    [TestClass]
    public class BusinessModelHelperTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            User user = new User()
            {
                ID = 1,
                Name = "a",
                Class = new List<int>() { 1, 3, 5, 6 },
                Age = 20
            };

            UserModel userModel = new UserModel()
            {
                ID = 2,
                Name = "b",
                Class = new List<int>() { 4, 33, 23, 56 },
                Time = DateTime.Now
            };

            var a = ModelConverter.ConvertObject<User, UserModel>(user);
            Assert.AreEqual(a.ID, user.ID);
            Assert.AreEqual(a.Name, user.Name);
            Assert.AreEqual(a.Class, user.Class);

            var b = ModelConverter.ConvertObject<UserModel, User>(userModel);
            Assert.AreEqual(b.ID, userModel.ID);
            Assert.AreEqual(b.Name, userModel.Name);
            Assert.AreEqual(b.Class, userModel.Class);
        }
    }

    public class User
    {
        public long ID { get; set; }

        public string Name { get; set; }

        public int Age { get; set; }

        public List<int> Class { get; set; }
    }


    public class UserModel
    {
        public string Name { get; set; }

        public long ID { get; set; }

        public DateTime Time { get; set; }

        public List<int> Class { get; set; }
    }
}
