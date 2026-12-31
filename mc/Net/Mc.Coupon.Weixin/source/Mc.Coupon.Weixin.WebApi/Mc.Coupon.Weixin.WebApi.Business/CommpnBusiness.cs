using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.Weixin.Api.Service.V1;
using Mc.Coupon.Weixin.ContractModel.V1;
using Mc.Coupon.Weixin.Util;
using Mc.Coupon.Weixin.WebApi.Code;
using Mc.Coupon.Weixin.WebApi.ContractModel;
using Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.WebApi.Business
{
    public class CommpnBusiness
    {
        /// <summary>
        /// 服务商商户号（专指猫酷商户号）
        /// </summary>
        public static string ServerMchid = ConfigurationManager.AppSettings[nameof(ServerMchid)];
        /// <summary>
        /// 服务商apiv3密钥（猫酷的微信商户apiv3密钥）
        /// </summary>
        public static string ServerAPIV3 = ConfigurationManager.AppSettings[nameof(ServerAPIV3)];
        /// <summary>
        /// 服务商证书配置挂靠商场
        /// </summary>
        public static string ServerDefaultMallID = ConfigurationManager.AppSettings[nameof(ServerDefaultMallID)];

        /// <summary>
        /// 文件上传地址
        /// </summary>
        private static readonly string UploadUrl = ConfigurationManager.AppSettings["Upload_Url"];
        /// <summary>
        /// 调用用户中心获取微信openid(发券)
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userIds"></param>
        /// <returns></returns>
        public static async Task<APIResponse> GetUserOpenIdsAsync(SendCouponParam request)
        {
            var result = new APIResponse();

            var userIds = request.UserList.Select(x => x.UserID).Distinct();

            #region 用户中心请求参数
            var param_API_User = new GetUserBatchRequest
            {
                GetList = new List<GetUserBatchModel>()
            };

            foreach (var userid in userIds)
            {
                param_API_User.GetList.Add(new GetUserBatchModel()
                {
                    MallID = request.MallID,
                    ParaType = 1,
                    ParaValue = userid.ToString(),
                    RefID = userid.ToString()
                });
            }

            if (param_API_User.GetList.Count == 0)
            {
                return new APIResponse
                {
                    Code = APIClientCode.ClientUserError,
                    Message = "请求用户数为空"
                };
            }
            #endregion

            var geuUsers = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(param_API_User);

            if (geuUsers.Code != 1)
            {
                return new APIResponse
                {
                    Code = APIClientCode.ClientUserError,
                    Message = geuUsers.Message
                };
            }
            if (geuUsers.Data == null || geuUsers.Data.UserBatchDic == null)
            {
                return new APIResponse
                {
                    Code = APIClientCode.ClientUserError,
                    Message = "查询用户结果为空"
                };
            }
            foreach (var user in request.UserList)
            {
                var key = user.UserID.ToString();
                if (geuUsers.Data.UserBatchDic.ContainsKey(key) && geuUsers.Data.UserBatchDic[key] != null)
                {
                    user.UserRefID = geuUsers.Data.UserBatchDic[key].WXOauthID;
                    user.NickName = geuUsers.Data.UserBatchDic[key].NickName;
                }
            }
            return new APIResponse
            {
                Code = APIClientCode.Success
            };
        }
        /// <summary>
        /// 调用用户中心获取微信openid
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userIds"></param>
        /// <returns></returns>
        public static async Task<APIResponse<Dictionary<long, string>>> GetUserOpenIdsAsync(long mallId, List<long> userIds)
        {
            var result = new APIResponse<Dictionary<long, string>>();
            var param_API_User = new GetUserBatchRequest();
            param_API_User.GetList = new List<GetUserBatchModel>();

            foreach (var userid in userIds)
            {
                param_API_User.GetList.Add(new GetUserBatchModel()
                {
                    MallID = mallId,
                    ParaType = 1,
                    ParaValue = userid.ToString(),
                    RefID = userid.ToString()
                });
            }

            if (param_API_User.GetList.Count == 0)
            {
                result.Code = Code.APIClientCode.ClientUserError;
                result.Message = "用户数据为0";
                return result;
            }
            var geuUsers = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(param_API_User);

            if (geuUsers.Code != 1)
            {
                result.Code = Code.APIClientCode.ClientUserError;
                result.Message = geuUsers.Message;
                return result;
            }
            if (geuUsers.Data == null || geuUsers.Data.UserBatchDic == null)
            {
                result.Code = Code.APIClientCode.ClientUserError;
                result.Message = Code.APIClientCode.ClientUserError.Description();
                return result;
            }

            result.Data = new Dictionary<long, string>();
            foreach (var id in userIds)
            {
                if (geuUsers.Data.UserBatchDic.ContainsKey(id.ToString()) && geuUsers.Data.UserBatchDic[id.ToString()] != null)
                {
                    result.Data.Add(id, geuUsers.Data.UserBatchDic[id.ToString()].WXOauthID);
                }
                else
                {
                    result.Data.Add(id, string.Empty);
                }
            }
            result.Code = Code.APIClientCode.Success;
            return result;
        }
        /// <summary>
        /// 获取商场配置的微信参数(默认商场为服务商商场，也就是指猫酷)
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static async Task<APIResponse<WxCertConfig>> GetCertConfig(long mallId = 0)
        {
            if (mallId == 0)
            {
                //没有商场默认使用服务商配置的商场
                mallId = Convert.ToInt64(ServerDefaultMallID);
            }
            //读取商场微信api配置
            var apiConfig = await WxApiConfigService.GetConfig(mallId);
            if (apiConfig == null)
            {
                return new APIResponse<WxCertConfig>
                {
                    Code = Code.APIClientCode.CertError,
                    Message = "无法读取商场配置"
                };
            }
            //验证证书合法性
            var x509 = new X509Certificate2(Convert.FromBase64String(apiConfig.Cert), apiConfig.CertKey, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet | X509KeyStorageFlags.Exportable);
            if (x509 == null || x509.PrivateKey == null)
            {
                return new APIResponse<WxCertConfig>
                {
                    Code = Code.APIClientCode.CertError,
                    Message = Code.APIClientCode.CertError.Description()
                };
            }
            var data = new WxCertConfig
            {
                MallID = apiConfig.MallID,
                MallName = apiConfig.MallName,
                AppId = apiConfig.AppId,
                MchId = apiConfig.MchId,
                ServerMchId = ServerMchid,
                X509 = x509
            };

            return new APIResponse<WxCertConfig>
            {
                Code = Code.APIClientCode.Success,
                Data = data
            };
        }
        /// <summary>
        /// 获取支付签名
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static async Task<APIResponse<string>> GetPaySign(long mallId)
        {
            var config = await WxApiConfigService.GetConfig(mallId);
            if (config == null)
            {
                return new APIResponse<string>
                {
                    Code = APIClientCode.Failure,
                    Message = "无法获取商场支付配置"
                };
            }
            var sortDic = new SortedDictionary<string, string>();
            sortDic.Add("appId", config.AppId);
            sortDic.Add("timeStamp", DateTimeOffset.Now.ToUnixTimeSeconds().ToString());
            sortDic.Add("nonceStr", Path.GetRandomFileName());
            sortDic.Add("signType", "MD5");
            sortDic.Add("package", $"mch_id={config.MchId}");

            var sb = new StringBuilder();
            foreach (var item in sortDic)
            {
                sb.Append($"{item.Key}={item.Value}&");
            }
            sb.Append($"key={config.PayKey}");
            //MD5加密
            var md5 = MD5.Create();
            var bs = md5.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString()));
            sb = new StringBuilder();
            foreach (byte b in bs)
            {
                sb.Append(b.ToString("x2"));
            }
            //所有字符转为大写
            var str = sb.ToString().ToUpper();

            return new APIResponse<string>
            {
                Code = APIClientCode.Success,
                Data = str
            };
        }
        /// <summary>
        /// 文件上传到OSS 已更改Upload3上传------2021/05/24
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static APIResponse<string> UpLoadFilesToOSS(string filePath)
        {
            var fileKey = "WxCoupon";
            try
            {
                var uploadResult = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(uploadUrl: UploadUrl, folder: fileKey, filePath: filePath,authType:MultiMedia.Upload.Client.FW.Enum.AuthType.Secret);
                if (uploadResult == null)
                {
                    return new APIResponse<string>
                    {
                        Code = APIClientCode.Failure,
                        Message = "文件上传失败"
                    };
                }
                if (string.IsNullOrWhiteSpace(uploadResult.Item2))
                {
                    return new APIResponse<string>
                    {
                        Code = APIClientCode.Failure,
                        Message = uploadResult.Item1
                    };
                }
                return new APIResponse<string>
                {
                    Code = APIClientCode.Success,
                    Data = uploadResult.Item2
                };
            }
            catch (Exception ex)
            {
                return new APIResponse<string>
                {
                    Code = APIClientCode.Failure,
                    Data = ex.Message
                };
            }

        }
    }
}