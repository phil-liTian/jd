using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.Entity;
using Mc.Custom.Util;
using Mc.Mall.Code;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class YouZanController : BaseApiController
    {
        static SecretRepo secretRepo = RepositoryContainer.Resolve<SecretRepo>();
        static readonly string YouZanLogInOut = System.Configuration.ConfigurationManager.AppSettings["YouZanLogInOut"];
        #region 有赞
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<LogInModel>> Login(LogInOutRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<LogInModel>();

            var secret = await secretRepo.GetAsync(m => m.MallID == request.MallID);
            if (secret == null)
            {
                res.Code = 0;
                res.Message = "未找到该商场的有赞client_id和client_secret";
                return res;
            }

            using (HttpClient client = new HttpClient())
            {
                var uri = new Uri(YouZanLogInOut + "/sso/open/login");
                var content = new FormUrlEncodedContent(new Dictionary<string, string>()
                {
                    {"client_id", secret.Client_id},
                    {"client_secret",secret.Client_secret},
                    {"open_user_id",request.UID.ToString()}
                 });
                if(!string.IsNullOrEmpty(secret.Shop_id))
                {
                    content = new FormUrlEncodedContent(new Dictionary<string, string>()
                    {
                        {"kdt_id",secret.Shop_id },
                        {"client_id", secret.Client_id},
                        {"client_secret",secret.Client_secret},
                        {"open_user_id",request.UID.ToString()}
                    });
                }

                JObject jobj = null;

                using (var response = await client.PostAsync(uri, content))
                {
                    var resStr = await response.Content.ReadAsStringAsync();
                    jobj = JsonConvert.DeserializeObject(resStr) as JObject;
                }

                if (jobj.Value<int>("code") != 0)
                {
                    res.Code = 0;
                    res.Message = jobj.Value<string>("msg");
                    return res;
                }

                var data = jobj["data"];
                res.Data = new LogInModel { access_token = data.Value<string>("access_token"), cookie_key = data.Value<string>("cookie_key"), cookie_value = data.Value<string>("cookie_value") };
                return res;
            }
        }

        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> Logout(LogInOutRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel() { Code = 1 };

            var secret = await secretRepo.GetAsync(m => m.MallID == request.MallID);
            if (secret == null)
            {
                res.Code = 0;
                res.Message = "未找到该商场的有赞client_id和client_secret";
                return res;
            }

            using (HttpClient client = new HttpClient())
            {
                var uri = new Uri(YouZanLogInOut + "/sso/open/logout");
                var content = new FormUrlEncodedContent(new Dictionary<string, string>()
                {
                    {"client_id", secret.Client_id},
                    {"client_secret",secret.Client_secret},
                    {"open_user_id",request.UID.ToString()}
                 });


                JObject jobj = null;

                using (var response = await client.PostAsync(uri, content))
                {
                    var resStr = await response.Content.ReadAsStringAsync();
                    jobj = JsonConvert.DeserializeObject(resStr) as JObject;
                }

                if (jobj.Value<int>("code") != 0)
                {
                    res.Code = 0;
                    res.Message = jobj.Value<string>("msg");
                    return res;
                }

                return res;
            }
        }

        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> AddSecret(SecretRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel() { Code = 1 };
            if (request == null)
            {
                res.Code = 0;
                res.Message = "参数错误";
                return res;
            }

            await secretRepo.InsertAsync(new Entity.YouZan.YouZanSecret { Client_id = request.Client_Id, Client_secret = request.Client_Secret, MallID = request.MallID });
            return res;
        }
        #endregion
    }
}
