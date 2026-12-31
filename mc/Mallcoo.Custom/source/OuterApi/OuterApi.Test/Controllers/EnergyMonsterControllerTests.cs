using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using OuterApi.Controllers;
using OuterApi.Models.EnergyMonster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OuterApi.Controllers.EnergyMonsterController;

namespace OuterApi.Controllers.Tests
{
    [TestClass()]
    public class EnergyMonsterControllerTests
    {
        const long MallId = 10228;
        App app = new App()
        {
            AppId = "testsm7iqfhkx4580tgo",
            AESIV = "W5d0JGCcHOZkyuQA",
            AESKey = "k8n72i1csbxrt5uh4ozy3af0e6lj9mpd",
            Secret = "q2nfMS1Q4Icadr9WUw5xAkDJKZoRhjgP",
        };
        [TestMethod()]
        public void GetUserAdvancedInfoByMobile()
        {
            var data = new GetUserByMobileRequest()
            {
                Mobile = "13100010001",
                Method = "GetUserAdvancedInfoByMobile",
            };
            Post(data);
        }

        [TestMethod()]
        public void OpenUserMallcardByMobile()
        {
            var data = new OpenUserMallcardByMobileRequest()
            {
                Mobile = "13100010001",
                Method = "OpenUserMallcardByMobile",
                DataSource = 4,
            };
            Post(data);
        }

        [TestMethod()]
        public void UserScorePlusByMobile()
        {
            var data = new UserScorePlusByMobileRequest()
            {
                Mobile = "13100010001",
                Method = "UserScorePlusByMobile",
                Reason =   "测试",
                Score = 1,
                ScoreEvent = 2000,
                TransID = Guid.NewGuid().ToString(),
            };
            Post(data);
        }

        [TestMethod()]
        public void UserScoreSubtractByMobile()
        {
            var data = new UserScoreSubtractByMobileRequest()
            {
                Mobile = "13100010001",
                Method = "UserScoreSubtractByMobile",
                Reason = "测试",
                Score = 1,
                ScoreEvent = 2000,
                TransID = Guid.NewGuid().ToString(),
            };
            Post(data);
        }

        private string Post<T>(T param) where T : BaseRequest
        {
            param.AppID = app.AppId;
            param.Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
            param.Sign = param.Signature(app.Secret);
            var paramJson = JsonConvert.SerializeObject(param);
            var aesData = Util.EncryptHelper.AES_CBC_Encrypt(paramJson, app.AESIV, app.AESKey);
            var request = new BasicRequest()
            {
                AppId = app.AppId,
                Data = aesData,
            };
            var method = $"energymonster/api/{MallId}/";
            var response = Test.Util.OuterApiClient.Post<BaseResponse>(method, request);
            Assert.AreEqual(response.Code, 1);
            var res = Util.EncryptHelper.AES_CBC_Decrypt(response.Data, app.AESIV, app.AESKey);
            return res;
        }

    }
}