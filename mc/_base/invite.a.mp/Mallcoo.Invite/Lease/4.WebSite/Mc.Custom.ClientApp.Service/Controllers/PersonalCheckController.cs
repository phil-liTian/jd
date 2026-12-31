using System.Text;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Response;
using Mc.Custom.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.Custom.ClientApp.Service.Controllers
{
    /// <summary>
    /// 用户身份校验中转
    /// </summary>
    [Route("[controller]/[action]")]
    [ApiController]
    public class PersonalCheckController : ControllerBase
    {

        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public PersonalCheckController(IHttpClientFactory httpClientFactory,IConfiguration configuration)
        {
            _httpClient = httpClientFactory.CreateClient();
            _configuration = configuration;
        }

        /// <summary>
        /// 用户身份认证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseOpenResponse<string>> Check(PersonalCheckRequest request)
        {
            // 通过猫酷开放平台查询
            var appId = _configuration["McPersonalCheckAppSetting:AppId"];
            var publicKey = _configuration["McPersonalCheckAppSetting:PublicKey"];
            var privateKey = _configuration["McPersonalCheckAppSetting:PrivateKey"];
            var serviceUrl = _configuration["McPersonalCheckAppSetting:ServiceUrl"];
            var jsonData = JsonConvert.SerializeObject(new { UserName = request.UserName, IdCard = request.IdCard, AppId = appId });

            try
            {
                string text = DateTime.Now.ToString("yyyyMMddHHmmss");
                string value = EncryptHelper.MD5EncryptTo16("{publicKey:" + publicKey + ",timeStamp:" + text + ",data:" + jsonData + ",privateKey:" + privateKey + "}");

                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                _httpClient.DefaultRequestHeaders.Add("AppID", appId);
                _httpClient.DefaultRequestHeaders.Add("TimeStamp", text);
                _httpClient.DefaultRequestHeaders.Add("PublicKey", publicKey);
                _httpClient.DefaultRequestHeaders.Add("Sign", value);
                HttpResponseMessage result = _httpClient.PostAsync(serviceUrl + "Main/custom/V1/Service/PersonalCheck", content).Result;
                result.EnsureSuccessStatusCode();
                var ret = await result.Content.ReadAsStringAsync();
                var retObj = JsonConvert.DeserializeObject<BaseOpenResponse<string>>(ret);
                retObj.Code = retObj.Code == 1 ? 0 : retObj.Code;
                return retObj;
            }
            catch (Exception ex)
            {
                return new BaseOpenResponse<string>{ 
                    Code = 9999,
                    Message = ex.Message
                };
            }
        }
    }
}
