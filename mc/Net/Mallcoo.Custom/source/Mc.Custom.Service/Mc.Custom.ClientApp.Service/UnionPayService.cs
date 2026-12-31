using Mc.Custom.ClientApp.Repository.UnionPay;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.Entity.UnionPay;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Mc.MallCardHelper;
using Mc.Custom.ClientApp.Service.ContractModel.UnionPay;
using Newtonsoft.Json;
using Mc.Custom.ClientApp.Service.ContractModel;

namespace Mc.Custom.ClientApp.Service
{
    public class UnionPayService
    {
        private static UnionPayPayMemberInfoRepo unionPayPayMemberInfoRepo => RepositoryContainer.Resolve<UnionPayPayMemberInfoRepo>();
        private static UnionPayPayMemberConfigRepo unionPayPayMemberConfigRepo => RepositoryContainer.Resolve<UnionPayPayMemberConfigRepo>();

        #region 领卡通知测试
        public static async Task<PayMemberResponse> PayMember(PayMemberRequest request)
        {
            //if (request.MsgBody.UserMobile == "13120788136")
            //{
            //    var res = new
            //    {
            //        MsgBody = new
            //        {
            //            RetCode = "0000",
            //            //MbrCardNo = ""
            //        },
            //        MsgMac = new
            //        {
            //            Signature = "b7dab787d19c0ab3f487216d35cb58f0a4ff55b9b9995c1ef48edc6b7092b8bc"
            //        }
            //    };
            //    return Json(res);
            //    return Json("{\"MsgBody\":{\"RetCode\": \"0000\",\"MbrCardNo\": null},\"MsgMac\":{\"Signature\": \"b7dab787d19c0ab3f487216d35cb58f0a4ff55b9b9995c1ef48edc6b7092b8bc\"}}");
            //}
            //return Json("");


            string privateKey = "";
            ////获取证书
            //System.Security.Cryptography.X509Certificates.X509Certificate2 ca = new System.Security.Cryptography.X509Certificates.X509Certificate2(Convert.FromBase64String(CABase64), CAPassword);
            //var requestSignHash = MSGHash(request);
            //var sign = SHAwithRSASign(requestSignHash, ca);


            //获取配置
            var configRes = await UnionPayService.GetPayMemberConfig(new GetPayMemberConfigRequest()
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
            await AddPayMemberInfo(unionPayAddPayMemberInfoRequest);

            //开卡
            var createMallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CreateMallCardForOpenAsync(new Mc.ClientUser.Service.ContractModel.CreateMallCardForOpenRequest()
            {
                DataSource = request.MsgBody.ChannelType == "ALIPAY" ? Mc.Mall.Enum.DataSource.AliPay : Mc.Mall.Enum.DataSource.Weixin,
                Mobile = request.MsgBody.UserMobile,
                MallID = configRes.Data.MallID,
                UserInfo = JsonConvert.SerializeObject(new
                {
                    UserName = request.MsgBody.UserName,
                    GenderType = string.IsNullOrWhiteSpace(request.MsgBody.UserSex) ? 0 : request.MsgBody.UserSex == "男" ? 1 : 2,
                    Birthday = request.MsgBody.UserBirth,
                    IDNum = request.MsgBody.UserIdCard,
                    Address = request.MsgBody.UseAddre
                }),
                BusinessSourceID = request.BusinessSourceID,
                BusinessSourceData = request.BusinessSourceData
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
                    ////debug
                    //break;
                    //获取会员信息
                    var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = configRes.Data.MallID,
                        Mobile = request.MsgBody.UserMobile
                    });
                    if (mallcardRes.Code == 1)
                    {
                        //更新用户信息
                        unionPayAddPayMemberInfoRequest.UID = mallcardRes.Data.UID;
                        unionPayAddPayMemberInfoRequest.OpenDate = mallcardRes.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                        await AddPayMemberInfo(unionPayAddPayMemberInfoRequest);
                        //主动激活

                        //开辟新线程 以在返回后执行激活操作
                        System.Threading.ThreadPool.QueueUserWorkItem(async (o) =>
                        {
                            await Task.Delay(1000);
                            var data = o as Tuple<UnionPayPayMemberInfo, UnionPayPayMemberConfig, MQOpenOrBindingMallCardModel>;
                            await PayMemberActive(data.Item1, data.Item2, data.Item3);
                        }, new Tuple<UnionPayPayMemberInfo, UnionPayPayMemberConfig, MQOpenOrBindingMallCardModel>(
                            new UnionPayPayMemberInfo()
                            {
                                ChannelType = unionPayAddPayMemberInfoRequest.ChannelType,
                                OpenId = unionPayAddPayMemberInfoRequest.OpenId,
                                CardId = unionPayAddPayMemberInfoRequest.CardId,
                                AuthToken = unionPayAddPayMemberInfoRequest.AuthToken
                            },
                            new UnionPayPayMemberConfig()
                            {
                                AppId = configRes.Data.AppId,
                                AppKey = configRes.Data.AppKey
                            },
                            new MQOpenOrBindingMallCardModel()
                            {
                                MallID = mallcardRes.Data.MallID,
                                CreateTime = mallcardRes.Data.CreateTime,
                                CardNo = mallcardRes.Data.CardNo,
                                CardTitle = mallcardRes.Data.CardTitle,
                                Bonus = mallcardRes.Data.Bonus
                            }
                        ));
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

        private static string Sign(SortedDictionary<string, string> elements, string key)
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
            return SHA256Encrypt(signStr, Encoding.UTF8).ToLower();
        }
        #endregion


        public static async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            string channelType;
            switch (request.Data.DataSource)
            {
                case Mall.Enum.DataSource.AliPay:
                    channelType = "ALIPAY";
                    break;
                default:
                    channelType = "WECHAT";
                    break;
            }
            //读取银联通知内容
            var entity = await unionPayPayMemberInfoRepo.GetAsync(channelType, request.Data.Mobile);
            if (entity == null)
            {
                //无银联支付即会员信息
                return new MQOpenOrBindingMallCardResponse() { Code = 0, Message = "无银联支付即会员信息" };
            }

            //更新写入会员信息
            entity.UID = request.Data.UID;
            entity.OpenDate = request.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
            await unionPayPayMemberInfoRepo.UpdateOneAsync(o => o.MallID == request.Data.MallID && o.ChannelType == channelType && o.UserMobile == request.Data.Mobile, entity);

            //获取配置
            UnionPayPayMemberConfig config = await unionPayPayMemberConfigRepo.GetAsync(o => o.MallID == request.Data.MallID);

            //激活银联会员卡
            var trdres = await PayMemberActive(entity, config, request.Data);
            if (trdres.Code == 1)
            {
                if (trdres.Data != null)
                {
                    if (!trdres.Data.IsSuccess)
                    {
                        return new MQOpenOrBindingMallCardResponse()
                        {
                            Code = 0,
                            Message = trdres.Data.ExceptionMessage
                        };
                    }
                }
            }
            return new MQOpenOrBindingMallCardResponse()
            {
                Code = trdres.Code,
                Message = trdres.Message
            };
        }

        public static async Task AddPayMemberInfo(AddPayMemberInfoRequest request)
        {
            await unionPayPayMemberInfoRepo.UpdateOneAsync(o => o.MallID == request.MallID && o.UserMobile == request.UserMobile && o.ChannelType == request.ChannelType, new UnionPayPayMemberInfo()
            {
                MallID = request.MallID,
                UID = request.UID,
                AuthToken = request.AuthToken,
                CardId = request.CardId,
                ChannelType = request.ChannelType,
                MbrSysCode = request.MbrSysCode,
                MctCode = request.MctCode,
                OpenId = request.OpenId,
                UseAddre = request.UseAddre,
                UserBirth = request.UserBirth,
                UserCity = request.UserCity,
                UserEducationBackgro = request.UserEducationBackgro,
                UserEmail = request.UserEmail,
                UserHabit = request.UserHabit,
                UserIdCard = request.UserIdCard,
                UserIncome = request.UserIncome,
                UserIndustry = request.UserIndustry,
                UserMobile = request.UserMobile,
                UserName = request.UserName,
                UserNickName = request.UserNickName,
                UserSex = request.UserSex
            }, true);
        }

        public static async Task<GetPayMemberConfigResponse> GetPayMemberConfig(GetPayMemberConfigRequest request)
        {
            UnionPayPayMemberConfig config;
            if (request.MallID.HasValue)
            {
                config = await unionPayPayMemberConfigRepo.GetAsync(o => o.MallID == request.MallID.Value);
            }
            else
            {
                config = await unionPayPayMemberConfigRepo.GetAsync(o => o.MctCode == request.MctCode);
            }
            if (config == null)
            {
                return new GetPayMemberConfigResponse() { Code = 0 };
            }
            return new GetPayMemberConfigResponse()
            {
                Data = new ConfigModel
                {
                    MallID = config.MallID,
                    MctCode = config.MctCode,
                    AppId = config.AppId,
                    AppKey = config.AppKey,
                    //CA = config.CA,
                    //CAPassword = config.CAPassword
                    PrivateKey = config.PrivateKey
                }
            };
        }

        public static async Task<MQNoResultResponse> MQGradeChange(MQGradeChangeRequest request)
        {

            var config = await unionPayPayMemberConfigRepo.GetAsync(o => o.MallID == request.Data.MallID);
            var unionPayPayMemberInfo = await unionPayPayMemberInfoRepo.GetAsync(o => o.MallID == request.Data.MallID && o.UID == request.Data.UserID);

            await PayMemberModify(unionPayPayMemberInfo, config, new PayMemberModifyModel()
            {
                Level = request.Data.TitleAfter,
                MbrCardNo = request.Data.CardNo
            });
            return new MQNoResultResponse();
        }

        public static async Task<MQNoResultResponse> MQBonusChange(MQBonusChangeRequest request)
        {
            var config = await unionPayPayMemberConfigRepo.GetAsync(o => o.MallID == request.Data.MallID);
            var unionPayPayMemberInfo = await unionPayPayMemberInfoRepo.GetAsync(o => o.MallID == request.Data.MallID && o.UID == request.Data.UserID);

            await PayMemberModify(unionPayPayMemberInfo, config, new PayMemberModifyModel()
            {
                Bonus = Math.Floor(request.Data.AfterBonus) + "",
                MbrCardNo = request.Data.CardNo
            });
            return new MQNoResultResponse();
        }

        /// <summary>
        /// 激活
        /// </summary>
        /// <param name="unionPayPayMemberInfo">使用 ChannelType，OpenId，CardId，AuthToken</param>
        /// <param name="config">使用 AppId，AppKey</param>
        /// <param name="mallCardModel">使用 MallID，CreateTime，CardNo，CardTitle，Bonus</param>
        /// <returns></returns>
        private static async Task<MVip.Contract.Model.ApiResult<MallCardHelper.Entity.HttpReturn>> PayMemberActive(UnionPayPayMemberInfo unionPayPayMemberInfo, UnionPayPayMemberConfig config, MQOpenOrBindingMallCardModel mallCardModel)
        {
            string openDate = mallCardModel.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
            string signJson = $"{{\"ChannelType\":\"{unionPayPayMemberInfo.ChannelType}\",\"OpenId\":\"{unionPayPayMemberInfo.OpenId}\",\"CardId\":\"{unionPayPayMemberInfo.CardId}\",\"MbrCardNo\":\"{mallCardModel.CardNo}\",\"OpenDate\":\"{openDate}\",\"AuthToken\":\"{unionPayPayMemberInfo.AuthToken}\",\"Level\":\"{mallCardModel.CardTitle}\",\"Point\":\"{mallCardModel.Bonus}\"}}";

            string authorization = OpenBodySig(signJson, config.AppId, config.AppKey);
            //3rd调用银联接口
            var res = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam()
            {
                MallID = mallCardModel.MallID,
                Method = "UnionPayMemberActive",
                Args = new List<string>
                {
                    authorization,
                    signJson
                }
            })).ConfigureAwait(false);
            return res;
        }

        private static async Task PayMemberModify(UnionPayPayMemberInfo unionPayPayMemberInfo, UnionPayPayMemberConfig config, PayMemberModifyModel payMemberModifyModel)
        {
            payMemberModifyModel.ChannelType = unionPayPayMemberInfo.ChannelType;
            payMemberModifyModel.OpenId = unionPayPayMemberInfo.OpenId;
            payMemberModifyModel.MctCode = unionPayPayMemberInfo.MctCode;
            payMemberModifyModel.MbrSysCode = unionPayPayMemberInfo.MbrSysCode;
            payMemberModifyModel.OpenDate = unionPayPayMemberInfo.OpenDate;
            string signJson = JsonConvert.SerializeObject(payMemberModifyModel, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });

            string authorization = OpenBodySig(signJson, config.AppId, config.AppKey);
            //3rd调用银联接口
            var res = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam()
            {
                MallID = config.MallID,
                Method = "UnionPayMemberModify",
                Args = new List<string>
                {
                    authorization,
                    signJson
                }
            })).ConfigureAwait(false);
        }

        public static string OpenBodySig(string s, string appId, string appKey)
        {
            string B = SHA256Encrypt(s, Encoding.UTF8).ToLower();
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string nonce = Guid.NewGuid().ToString("N");
            string C = appId + timestamp + nonce + B;
            string D = appKey;
            string F = HMACSHA256Encrypt(C, D, Encoding.UTF8, true);
            return $"OPEN-BODY-SIG AppId=\"{appId}\",Timestamp=\"{timestamp}\",Nonce=\"{nonce}\",Signature=\"{F}\"";
        }

        /// <summary>
        /// 哈希加密算法
        /// </summary>
        /// <param name="hashAlgorithm"> 所有加密哈希算法实现均必须从中派生的基类 </param>
        /// <param name="input"> 待加密的字符串 </param>
        /// <param name="encoding"> 字符编码 </param>
        /// <returns></returns>
        private static string HashEncrypt(HashAlgorithm hashAlgorithm, string input, Encoding encoding, bool Base64 = false)
        {
            var data = hashAlgorithm.ComputeHash(encoding.GetBytes(input));
            if (Base64 == true)
            {
                return Convert.ToBase64String(data);
            }
            return BitConverter.ToString(data).Replace("-", "");
        }
        public static string HMACSHA256Encrypt(string input, string key, Encoding encoding, bool isBase64 = false)
        {
            return HashEncrypt(new HMACSHA256(encoding.GetBytes(key)), input, encoding, isBase64);
        }

        public static string SHA256Encrypt(string input, Encoding encoding, bool isBase64 = false)
        {
            return HashEncrypt(SHA256.Create(), input, encoding, isBase64);
        }
    }
}
