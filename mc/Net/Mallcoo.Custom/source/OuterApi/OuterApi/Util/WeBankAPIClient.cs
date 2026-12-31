using Newtonsoft.Json;
using OuterApi.Models.WeBank;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace OuterApi.Util
{
    public class WeBankAPIClient
    {
        #region 基础参数
        private const string APPID = "W9881642";
        public const string TICKET = "kiV6QB4lTvFM44kxWt2GO50oqk5Ws18sIp6WNUfk1coI4jdSE5hUgyrD7Tfxu4I5";
        private const string CERTPATH = "/Util/Certs/W9881642.p12";
        private const string CERTPASSWORD = "Abcd1234";
        private const string VERSION = "1.0.0";
        private const string APPSECRET = "PLZyC6xV276EPRvSBxinQC5QepychVPwPSVXh5LPYLkvvmmhQdgF1IVCL54GjgAA";
        private const string REDIS_KEY_ACCESTOCKEN = "WeBank:API_AccesTocken";
        private const string REDIS_KEY_TICKET = "WeBank:API_Ticket";
        #endregion

        #region 接口列表
        public static async Task<Tuple<AccesTockenReponse,bool>> GetAccesTocken()
        {
            var keyRes = await Mc.Custom.Client.APIClient.GetInstance.GetRedisData(new Mc.Custom.ClientApp.Service.ContractModel.RedisRequest
            {
                Key = REDIS_KEY_ACCESTOCKEN
            });
            if (string.IsNullOrEmpty(keyRes.Data))
            {
                var url = $"{Config.WeBank_API}/api/oauth2/access_token?app_id={APPID}&secret={APPSECRET}&grant_type=client_credential&version={VERSION}";
                var value = await Invoke<AccesTockenReponse>(url, "GET");
                if (value.Code != 0)
                {
                    return new Tuple<AccesTockenReponse, bool>(value,false);
                }
                await Mc.Custom.Client.APIClient.GetInstance.SetRedisData(new Mc.Custom.ClientApp.Service.ContractModel.RedisRequest
                {
                    Key = REDIS_KEY_ACCESTOCKEN,
                    Minutes = 60,
                    Value = value.AccessToken
                });
                return new Tuple<AccesTockenReponse, bool>(value, true);
            }
            return new Tuple<AccesTockenReponse, bool>(new AccesTockenReponse
            {
                AccessToken = keyRes.Data
            }, false);
        }

        public static async Task<SignTicketReponse> GetSignTicket(string user_id)
        {
            var access_token = await GetAccesTocken();
            if (access_token.Item1.Code != 0)
            {
                return new SignTicketReponse
                {
                    Code = 1,
                    Message = "无效的Token"
                };
            }
            var new_ticket_key = REDIS_KEY_TICKET;
            var keyRes = await Mc.Custom.Client.APIClient.GetInstance.GetRedisData(new Mc.Custom.ClientApp.Service.ContractModel.RedisRequest
            {
                Key = new_ticket_key
            });
            if (access_token.Item2 || string.IsNullOrEmpty(keyRes.Data))
            {
                var url = $"{Config.WeBank_API}/api/oauth2/api_ticket?app_id={APPID}&access_token={access_token.Item1.AccessToken}&type=SIGN&version={VERSION}&user_id={user_id}";
                var signRes = await Invoke<SignTicketReponse>(url, "GET");
                if (signRes.Code != 0)
                {
                    return signRes;
                }
                await Mc.Custom.Client.APIClient.GetInstance.SetRedisData(new Mc.Custom.ClientApp.Service.ContractModel.RedisRequest
                {
                    Key = new_ticket_key,
                    Minutes = 50,
                    Value = signRes.TempTicket
                });
                signRes.Ticket = signRes.TempTicket;
                return signRes;
            }
            return new SignTicketReponse
            {
                Ticket = keyRes.Data
            };
        }

        public static async Task<SyncUserReponse> SyncAccount(WeBankSyncUserRequest request)
        {
            var ticketRes = await GetSignTicket(request.UserID);
            if (ticketRes.Code != 0)
            {
                return new SyncUserReponse
                {
                    Code = 1,
                    Message = ticketRes.Message
                };
            }
            var nonce = Guid.NewGuid().ToString().Replace("-", "");
            var timestamp = Tool.Timestamp(DateTime.Now).ToString();
            var body = JsonConvert.SerializeObject(new { appId = APPID, userId = request.UserID, phoneNo = "", city = "" });
            var paramList = new List<string> { APPID, VERSION, ticketRes.Ticket, nonce, timestamp, body };
            paramList = paramList.OrderBy(o => o, StringComparer.Ordinal).ToList();
            string paramString = string.Join("", paramList);
            var sign = EncryptHelper.HMAC_SHA1(paramString);
            var url = $"{Config.WeBank_API}/dbs-front/user/openAccount?appId={APPID}&sign={sign}&nonce={nonce}&version={VERSION}&timestamp={timestamp}&ticketId={ticketRes.Ticket}";
            return await Invoke<SyncUserReponse>(url, body: body);
        }
        #endregion

        #region http invoke

        public static async Task<T> Invoke<T>(string url, string method = "POST", string body = "") where T : WeBankBaseResponse, new()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11
                | SecurityProtocolType.Tls12 | (SecurityProtocolType)3072 | SecurityProtocolType.Ssl3;
            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(ValidateServerCertificate);
            var request = (HttpWebRequest)WebRequest.Create(url);
            try
            {
                request.Timeout = 5000;
                request.Method = method;
                ServicePointManager.DefaultConnectionLimit = 512;
                request.KeepAlive = false;
                request.UserAgent = "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/534.30 (KHTML, like Gecko) Chrome/12.0.742.100 Safari/534.30";
                // 添加证书
                AddCert(request);

                if (request.Method != "GET")
                {
                    request.ContentType = "application/json";
                    var bodyByte = Encoding.UTF8.GetBytes(body);
                    request.ContentLength = bodyByte.Length;
                    using (var stream = request.GetRequestStream())
                    {
                        stream.Write(bodyByte, 0, bodyByte.Length);
                    }
                }
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var stream = response.GetResponseStream())
                using (var streamReader = new StreamReader(stream, Encoding.UTF8))
                {
                    var reponseStr = await streamReader.ReadToEndAsync();
                    return JsonConvert.DeserializeObject<T>(reponseStr);
                }
            }
            catch (Exception ex)
            {
                await Mc.Custom.Client.APIClient.GetInstance.AddExceptionLog(new Mc.Custom.ClientApp.Service.ContractModel.Logs.ExceptionLogRequest
                {
                    Exception = ex.ToString(),
                    Type = 3,
                    TypeName = "OuterAPI异常"
                });
            }
            finally
            {
                request.Abort();
            }
            return new T
            {
                Code = 1,
                Message = "请求失败,请重试"
            };
        }

        #region 证书
        public static void AddCert(HttpWebRequest request)
        {
            X509Certificate2 cert = new X509Certificate2(System.Web.HttpContext.Current.Server.MapPath(CERTPATH), CERTPASSWORD);
            request.ClientCertificates.Add(cert);
        }


        public static bool ValidateServerCertificate(object sender, X509Certificate certificate,
                X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            //if (sslPolicyErrors == SslPolicyErrors.None)
            //    return true;
            //return false;
            return true;
        }
        #endregion
        #endregion
    }
}