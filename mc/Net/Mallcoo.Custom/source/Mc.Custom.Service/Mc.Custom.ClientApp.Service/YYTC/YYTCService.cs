using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.YYTC;
using Mc.Custom.Code;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Custom.ClientApp.Service.YYTC
{
    /// <summary>
    /// 无锡 榆樾天成
    /// </summary>
    public class YYTCService
    {
        const string ExMallConfig_YYTC_MemberConfig = "YYTC_MiddlePage_Config";
        const int YYTC_BusinessSourceID = 20011;
        const string YYTC_BusinessSourceData = "物业APP-静默注册";

        /// <summary>
        ///  根据用户手机号 获取 会员token
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMemberTokenResponse> GetMemberTokenByMobile(YYTCGetMemberTokenRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Mobile))
            {
                return new GetMemberTokenResponse
                {
                    Code = 0,
                    Message = "参数异常手机号为空"
                };
            }
            if (string.IsNullOrWhiteSpace(request.RedirectUrl))
            {
                return new GetMemberTokenResponse
                {
                    Code = 0,
                    Message = "参数异常目标链接为空"
                };
            }
            if (string.IsNullOrWhiteSpace(request.RedirectUrl))
            {
                return new GetMemberTokenResponse
                {
                    Code = 0,
                    Message = "参数异常链接超时"
                };
            }
            if (string.IsNullOrWhiteSpace(request.Sign))
            {
                return new GetMemberTokenResponse
                {
                    Code = 0,
                    Message = "参数异常签名为空"
                };
            }

            try
            {
                var configStr = await Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                {
                    MallID = request.MallID,
                    ConfigKey = ExMallConfig_YYTC_MemberConfig
                });
                if (configStr.Code != 1 || configStr.Data == null || string.IsNullOrEmpty(configStr.Data.ConfigKey))
                {
                    return new GetMemberTokenResponse
                    {
                        Code = 0,
                        Message = configStr.Message
                    };
                }

                //校验参数
                var configObj = Newtonsoft.Json.JsonConvert.DeserializeObject(configStr.Data.ConfigValue) as JObject;
                var time = configObj.Value<string>("timestamp");
                var deskey = configObj.Value<string>("deskey");

                if (!string.IsNullOrWhiteSpace(request.Timestamp) && int.Parse(time) > 0)
                {
                    string nowtime = DateTime.Now.ToMilliseconds();
                    if (long.Parse(request.Timestamp) + long.Parse(time) * 60 * 1000 < long.Parse(nowtime))
                    {
                        //链接时间，非有效期内链接
                        return new GetMemberTokenResponse
                        {
                            Code = 0,
                            Message = "链接已过期"
                        };
                    }
                }

                //各参数 MD5 ，校验
                //1、解析mobile
                var m = HttpUtility.UrlDecode(request.Mobile).DES64Decrypt(deskey);
                //2、解析redirectUrl
                var r = HttpUtility.UrlDecode(request.RedirectUrl);
                //3、md5,校验签名
                StringBuilder sb = new StringBuilder();
                sb.Append($"timestamp={request.Timestamp}&");
                sb.Append($"mobile={m}&");
                sb.Append($"redirectUrl={r}");
                string s = sb.ToString().ToMd532();
                if (request.Sign != s)
                {
                    return new GetMemberTokenResponse
                    {
                        Code = 0,
                        Message = "参数异常签名校验失败"
                    };
                }
                request.Mobile = m; // 解密后手机号 
                var userReq = new UserGetRequest() { MallID = request.MallID, Mobile = request.Mobile };
                var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(userReq);
                if (userResponse.Code == 1)
                {
                    //获取token
                    var uidRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginForThirdAsync(new LoginForThirdRequest
                    {
                        MallID = request.MallID,
                        Mobile = request.Mobile
                    });
                    if (uidRes.Code == 1 && uidRes.Data != null)
                    {
                        var data = Mc.Util.ModelConverter.ConvertObject<UserLoginCModel, GetMemberTokenModel>(uidRes.Data);
                        return new GetMemberTokenResponse
                        {
                            Code = 1,
                            Data = data
                        };
                    }
                    else
                    {
                        return new GetMemberTokenResponse
                        {
                            Code = uidRes.Code,
                            Message = uidRes.Message
                        };
                    }
                }
                else
                {
                    //非用户 注册
                    Dictionary<string, object> userinfo = new Dictionary<string, object>();
                    MallCardPostRequestV2 reqPMC = new MallCardPostRequestV2()
                    {
                        UserInfo = userinfo.ToJson(),
                        MallCardPostCModel = new MallCardPostCModel()
                        {
                            MallID = request.MallID,
                            Mobile = request.Mobile,
                            BusinessSourceData = YYTC_BusinessSourceData,
                            BusinessSourceID = YYTC_BusinessSourceID,
                            DataSource = Mall.Enum.DataSource.Web
                        }
                    };
                    var openCardResp = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(reqPMC);

                    if (openCardResp.Code != 1)
                    {
                        return new GetMemberTokenResponse
                        {
                            Code = openCardResp.Code,
                            Message = openCardResp.Message
                        };
                    }

                    var data = Mc.Util.ModelConverter.ConvertObject<UserLoginCModel, GetMemberTokenModel>(openCardResp.Data);

                    return new GetMemberTokenResponse
                    {
                        Code = 1,
                        Data = data
                    };
                }
            }
            catch(Exception ex)
            {
                return new GetMemberTokenResponse
                {
                    Code = 0,
                    Message = ex.Message
                };
            }
           

        }


    }


}
