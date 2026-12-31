using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Newtonsoft.Json;
using OuterApi.Models.UnionPay;

namespace OuterApi.Controllers
{
    public class UnionPayController : BaseApiController
    {
        public async Task<PayMemberResponse> PayMember(PayMemberRequest request)
        {
            //string CABase64 = "";
            //string CAPassword = "";
            string privateKey = "";
            ////获取证书
            //System.Security.Cryptography.X509Certificates.X509Certificate2 ca = new System.Security.Cryptography.X509Certificates.X509Certificate2(Convert.FromBase64String(CABase64), CAPassword);
            //var requestSignHash = MSGHash(request);
            //var sign = SHAwithRSASign(requestSignHash, ca);


            //获取配置
            var configRes = await Mc.Custom.Client.APIClient.GetInstance.UnionPayGetPayMemberConfig(new Mc.Custom.ClientApp.Service.ContractModel.UnionPay.GetPayMemberConfigRequest()
            {
                MctCode = request.MsgBody.MctCode
            });
            if (configRes.Code != 1)
            {
                throw new NotImplementedException("配置错误");
            }
            privateKey = configRes.Data.PrivateKey;

            var signDic = request.MsgBody.GetElementDic();
            var sign = Sign(signDic, privateKey);
            if (sign != request.MsgMac.Signature)
            {
                //签名验证失败
                throw new NotImplementedException("签名验证失败");
            }

            var unionPayAddPayMemberInfoRequest = new Mc.Custom.ClientApp.Service.ContractModel.UnionPay.AddPayMemberInfoRequest()
            {
                MallID = configRes.Data.MallID,
                AuthToken = request.MsgBody.AuthToken,
                CardId = request.MsgBody.CardId,
                ChannelType = request.MsgBody.ChannelType,
                MbrSysCode = request.MsgBody.MbrSysCode,
                MctCode = request.MsgBody.MctCode,
                OpenId = request.MsgBody.OpenId,
                UseAddre = request.MsgBody.UseAddre,
                UserBirth = request.MsgBody.UserBirth,
                UserCity = request.MsgBody.UserCity,
                UserEducationBackgro = request.MsgBody.UserEducationBackgro,
                UserEmail = request.MsgBody.UserEmail,
                UserHabit = request.MsgBody.UserHabit,
                UserIdCard = request.MsgBody.UserIdCard,
                UserIncome = request.MsgBody.UserIncome,
                UserIndustry = request.MsgBody.UserIndustry,
                UserMobile = request.MsgBody.UserMobile,
                UserName = request.MsgBody.UserName,
                UserNickName = request.MsgBody.UserNickName,
                UserSex = request.MsgBody.UserSex
            };
            //保存用户信息
            await Mc.Custom.Client.APIClient.GetInstance.UnionPayAddPayMemberInfo(unionPayAddPayMemberInfoRequest);

            Mc.Mall.Enum.DataSource dataSource = request.MsgBody.ChannelType == "ALIPAY" ? Mc.Mall.Enum.DataSource.AliPay : Mc.Mall.Enum.DataSource.Weixin;

            //开卡
            var createMallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CreateMallCardForOpenAsync(new Mc.ClientUser.Service.ContractModel.CreateMallCardForOpenRequest()
            {
                DataSource = dataSource,
                Mobile = request.MsgBody.UserMobile,
                MallID = configRes.Data.MallID,
                UserInfo = JsonConvert.SerializeObject(new
                {
                    UserName = request.MsgBody.UserName,
                    GenderType = string.IsNullOrWhiteSpace(request.MsgBody.UserSex) ? 0 : request.MsgBody.UserSex == "男" ? 1 : 2,
                    Birthday = request.MsgBody.UserBirth,
                    IDNum = request.MsgBody.UserIdCard,
                    Address = request.MsgBody.UseAddre
                })
            });

            var response = new PayMemberResponse()
            {
                MsgBody = new PayMemberResponseMsgBody() { }
            };

            //已为会员
            switch (createMallCardRes.Code)
            {
                case 1:

                    break;
                case 307:
                    //debug
                    //break;
                    //获取会员信息
                    var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = configRes.Data.MallID,
                        Mobile = request.MsgBody.UserMobile
                    });
                    if (mallcardRes.Code == 1)
                    {
                        //response.MsgBody.MbrCardNo = mallcardRes.Data.CardNo;
                        //更新用户信息
                        unionPayAddPayMemberInfoRequest.UID = mallcardRes.Data.UID;
                        unionPayAddPayMemberInfoRequest.OpenDate = mallcardRes.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                        await Mc.Custom.Client.APIClient.GetInstance.UnionPayAddPayMemberInfo(unionPayAddPayMemberInfoRequest);


                        //主动激活

                        //开辟新线程 以在返回后执行激活操作
                        System.Threading.ThreadPool.QueueUserWorkItem(async (o) =>
                        {
                            await Task.Delay(1000);

                            await Mc.Custom.Client.APIClient.GetInstance.MQOpenOrBindingMallCard(new Mc.Custom.ClientApp.Service.ContractModel.MallCard.MQOpenOrBindingMallCardRequest()
                            {
                                MallType = "UnionPay",
                                Data = new Mc.Custom.ClientApp.Service.ContractModel.MallCard.MQOpenOrBindingMallCardModel()
                                {
                                    MallID = configRes.Data.MallID,
                                    DataSource = dataSource,
                                    Mobile = request.MsgBody.UserMobile,
                                    CreateTime = mallcardRes.Data.CreateTime,
                                    CardNo = mallcardRes.Data.CardNo,
                                    CardTitle = mallcardRes.Data.CardTitle,
                                    Bonus = mallcardRes.Data.Bonus
                                }
                            });
                        });

                    }
                    else
                    {
                        throw new Exception($"{mallcardRes.Code}:{ mallcardRes.Message}");
                    }
                    break;
                default:
                    //失败
                    throw new Exception($"{createMallCardRes.Code}:{ createMallCardRes.Message}");
            }


            var responseSignDic = response.MsgBody.GetElementDic();
            var responseSign = Sign(responseSignDic, privateKey);
            response.MsgMac = new MsgMac
            {
                Signature = responseSign
            };
            return response;
        }

        private string Sign(SortedDictionary<string, string> elements, string key)
        {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (var item in elements)
            {
                stringBuilder.Append("&");
                stringBuilder.Append(item.Key);
                stringBuilder.Append("=");
                stringBuilder.Append(item.Value);
            }
            stringBuilder.Remove(0, 1);
            stringBuilder.Append(key);
            var signStr = stringBuilder.ToString();
            return Util.Tool.SHA256Encrypt(signStr, Encoding.UTF8).ToLower();
        }

        private string MSGHash(UnionPayMemberNotice data)
        {
            //string signJsonStr = $"{{\"MsgHead\":\"{data.GetMsgHeadJsonString()}\",\"MsgBody\":\"{data.GetMsgBodyJsonString()}\"}}";
            //var msgHash = BitConverter.ToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(signJsonStr))).Replace("-", "");
            return "";
        }

        private string SHAwithRSASign(string data, System.Security.Cryptography.X509Certificates.X509Certificate2 X509Cert, string hashType = "SHA1")
        {
            //RSACryptoServiceProvider rsa = (RSACryptoServiceProvider)X509Cert.PrivateKey;
            var rsaSign = new RSACryptoServiceProvider();
            rsaSign.FromXmlString(X509Cert.PrivateKey.ToXmlString(true));
            var datas = Encoding.UTF8.GetBytes(data);
            var signResult = rsaSign.SignData(datas, CryptoConfig.MapNameToOID(hashType));
            return Convert.ToBase64String(signResult);
        }

    }
}
