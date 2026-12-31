using Mc.Mall.Entity;
using Newtonsoft.Json.Linq;

namespace Mc.ClientUser.Util.Tests
{
    public class HttpRequestHelperTest
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void GetResponse_SetEmptyUrl_ShouldThrowException(string url)
        {
            User user = new User();
            // Arrange
            var parameters = new Dictionary<string, string> { };

            // Act
            var action = () => HttpRequestHelper.GetResponse(url, parameters);

            // Assert
            var result = Should.Throw<ArgumentNullException>(action);
            result.ParamName.ShouldBe("urlPath");
        }

        [Fact]
        public void GetResponse_SetMPAuthApiMenuUrl_ShouldExcepted()
        {
            // Arrange
            var mpSessionExpireTime = new DateTime(2023, 11, 23, 06, 27, 44);
            var mpSessionValue = "5D4B5087C372D3AE4FD4CDD53B21FB05A1CDCC132151A7750F93762EE1830FCA5357998C6363358E9E4FD570E3B67C47A4544F4343341F31";
            if (mpSessionExpireTime < DateTime.Now)
            {
                throw new Exception("mp_session 已过期，请重新设置：mpSessionValue 和 mpSessionExpireTime");
            }

            var mpSessionKey = "mp_session";
            var mpSessionPath = "/";
            var mpSessionDomain = "mp-t.mallcoo.cn";
            var url = "https://config.mp-t.mallcoo.cn/API/Menu/";
            var parameters = new Dictionary<string, string> { };
            var mallId = 10008;
            var siteId = 2;
            var appId = 5;
            var crmMenuVersion = 101;
            parameters.Add("mallID", mallId.ToString());
            parameters.Add("shopID", "0");
            parameters.Add("siteID", siteId.ToString());
            parameters.Add("currentPagesUrl", "Home/Config");
            parameters.Add("appID", appId.ToString());
            parameters.Add("groupID", appId.ToString());
            parameters.Add("resetSiteID", "0");
            parameters.Add("resetHost", "");
            parameters.Add("version", crmMenuVersion.ToString());
            var cookies = new System.Net.CookieCollection
            {
                new System.Net.Cookie(mpSessionKey, mpSessionValue, mpSessionPath, mpSessionDomain)
            };

            // Act
            var result = HttpRequestHelper.GetResponse(url, parameters, cookies: cookies);

            // Assert
            result.ShouldNotBeNullOrWhiteSpace();
            var jObject = JObject.Parse(result);
            jObject.ShouldNotBeNull();
            jObject["Code"].ToString().ShouldBe("1");
            jObject["Data"].ToString().ShouldNotBeNull();
        }
    }
}