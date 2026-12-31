using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.HL;
using Mc.MallCardHelper;
using Mc.OpenPlatform.ClientApp.Code;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OuterApi.Common;
using OuterApi.Controllers.Interface;
using OuterApi.Filters;
using OuterApi.Models.JinMao;
using OuterApi.Models.JoyCity;
using OuterApi.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace OuterApi.Controllers
{
    public class JoyCityController : BaseApiController, IBaseSignApiController
    {
        const long ExConfigMallID = 10024L;
        const string ExConfigKey_APIConfigDic = "JoyCityYueYunAPIConfig";
        const string ExConfigKey_APIEnableDic = "JoyCityYueYunAPIEnable";
        const string ExConfigKey_ScoreChangeInformBiz = "JoyCityYueYun_ScoreChangeInformBiz";
        const string ExConfigKey_ConsumeChangeInformBiz = "JoyCityYueYun_ConsumeChangeInformBiz";
        const string ExConfigKey_ConsumeChangeInformTrdCRMBonusSync = "JoyCityYueYun_ConsumeChangeInformTrdCRMBonusSync";
        private const string ExConfigKey_ExCludePayCode = "OuterAPI_JoyCity_ExcludePayCode";

        /// <summary>
        /// api配置字典
        /// </summary>
        private Dictionary<string, JoyCityYueYunAPIConfig> apiConfigDic = new Dictionary<string, JoyCityYueYunAPIConfig>();
        /// <summary>
        /// api启用字典
        /// </summary>
        private Dictionary<string, HashSet<long>> apiEnableDic = new Dictionary<string, HashSet<long>>();

        internal override async Task Init()
        {
            var tasks = new List<Task>();
            tasks.Add(InitAPIConfig());
            tasks.Add(InitAPIEnable());
            await Task.WhenAll(tasks);
        }
        private async Task InitAPIConfig()
        {
            var configRes = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = ExConfigMallID,
                ConfigKey = ExConfigKey_APIConfigDic,
            });
            if (configRes.Code == 1)
            {
                apiConfigDic = JsonConvert.DeserializeObject<Dictionary<string, JoyCityYueYunAPIConfig>>(configRes.Data.ConfigValue);
            }
            else
            {
                apiConfigDic = new Dictionary<string, JoyCityYueYunAPIConfig>()
                {
                    {"000001",new JoyCityYueYunAPIConfig(){MallID = 10024L,JoyCityMallID = "000001",AppSecret = "SKylGLgCtFgznbhqspiccoMBomXB8eni" } },
                    {"000005",new JoyCityYueYunAPIConfig(){MallID = 10025L,JoyCityMallID = "000005",AppSecret = "fKwHo7EcGxRuaEr8VuH0Sn5ByGR5FmpV" } },
                    {"000010",new JoyCityYueYunAPIConfig(){MallID = 10064L,JoyCityMallID = "000010",AppSecret = "0l0UyUxWOzaklcsycu3IoqOia2E6povz" } },
                    {"000011",new JoyCityYueYunAPIConfig(){MallID = 10201L,JoyCityMallID = "000011",AppSecret = "bkw53nMqPHVEFnjirkR681A5uiP4rFNb" } },
                };
            }
        }

        private async Task InitAPIEnable()
        {
            var configRes = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = ExConfigMallID,
                ConfigKey = ExConfigKey_APIEnableDic,
            });
            if (configRes.Code == 1)
            {
                apiEnableDic = JsonConvert.DeserializeObject<Dictionary<string, HashSet<long>>>(configRes.Data.ConfigValue);
            }
            else
            {
                apiEnableDic = new Dictionary<string, HashSet<long>>()
                {
                    {nameof(this.CYDYCScoreChangePush),new HashSet<long>(){ 10008, 10025, 10064, 10296 } },
                    {nameof(this.ScoreChangeInform),new HashSet<long>(){ 10008, 10024, 10201 } },
                };
            }
        }

        private long ConvertMallID(string mall_id)
        {
            long mallId = 0;
            if (apiConfigDic.ContainsKey(mall_id))
            {
                mallId = apiConfigDic[mall_id].MallID;
            }
            //switch (mall_id)
            //{
            //    case "000001":
            //        mallId = 10024;
            //        break;
            //    case "000005":
            //        mallId = 10025;
            //        break;
            //    case "000011":
            //        mallId = 10201;
            //        break;
            //}
            /////测试环境
            //if (Util.Config.EnvironmentType == "0")
            //{
            //    mallId = long.Parse(mall_id);
            //}
            return mallId;
        }

        internal string GetMd5Key(string mall_id)
        {
            string key = "";
            if (apiConfigDic.ContainsKey(mall_id))
            {
                key = apiConfigDic[mall_id].AppSecret;
            }
            //switch (mall_id)
            //{
            //    case "000001":
            //        key = "SKylGLgCtFgznbhqspiccoMBomXB8eni";
            //        break;
            //    case "000005":
            //        key = "fKwHo7EcGxRuaEr8VuH0Sn5ByGR5FmpV";
            //        break;
            //    case "000011":
            //        key = "bkw53nMqPHVEFnjirkR681A5uiP4rFNb";
            //        break;
            //}
            return key;
        }

        bool ScoreChangeInformNoTransID(string mall_id)
        {
            if (apiConfigDic.ContainsKey(mall_id))
            {
                return apiConfigDic[mall_id].ScoreChangeInformNoTransID;
            }
            return false;
        }

        bool ScoreChangeInformCancelCoupon(string mall_id)
        {
            //if (Config.EnvironmentType == "1")
            //{
            //    if (mall_id == "000010")
            //    {
            //        return true;
            //    }
            //}
            if (apiConfigDic.ContainsKey(mall_id))
            {
                return apiConfigDic[mall_id].ScoreChangeInformCancelCoupon;
            }
            return false;
        }

        [HttpPost]
        public async Task<CYDYCScoreChangePushResponse> CYDYCScoreChangePush(CYDYCScoreChangePushRequest request)
        {
            //long[] MallIDs = new long[] { 10008, 10025, 10296 };
            var MallIDs = apiEnableDic[nameof(this.CYDYCScoreChangePush)];
            var response = new CYDYCScoreChangePushResponse();
            var customRequest = new Mc.Custom.ClientApp.Service.ContractModel.CYDYC.SendBonusChangeWeChatTemplateMessageRequest()
            {
                MallID = ConvertMallID(request.mall_id),
                CardNo = request.cardNo,
                Remark = request.remark,
                ShopNo = request.shopNo,
                ShopName = request.shopName,
                Score = request.score,
                BalanceScore = request.balanceScore,
                Date = request.date,
            };

            if (!MallIDs.Contains(customRequest.MallID))
            {
                //response.result_code = 0;
                response.result_msg = "未开通此功能";
                response.Signature(GetMd5Key(request.mall_id));
                response.Code = -1;
                return response;
            }

            if (string.IsNullOrWhiteSpace(request.score) || request.score == "0")
            {
                response.result_msg = "积分变动值为0，不推送消息";
                response.Signature(GetMd5Key(request.mall_id));
                response.Code = 2;
                return response;
            }

            switch (request.biz)
            {
                case "1":
                    customRequest.Biz = "消费";
                    break;
                case "2":
                    customRequest.Biz = "补录";
                    break;
                case "3":
                    customRequest.Biz = "调整";
                    break;
                case "4":
                    customRequest.Biz = "抵现";
                    break;
                case "5":
                    customRequest.Biz = "礼品兑换";
                    break;
                case "6":
                    customRequest.Biz = "礼品退还";
                    break;
                case "7":
                    customRequest.Biz = "参加活动";
                    break;
                case "8":
                    customRequest.Biz = "退货";
                    break;
                case "9":
                    customRequest.Biz = "退抵现";
                    break;
                case "10":
                    customRequest.Biz = "过期";
                    break;
                case "11":
                    customRequest.Biz = "注册赠送";
                    break;
                case "12":
                    customRequest.Biz = "签到赠送";
                    break;
                case "13":
                    customRequest.Biz = "活动赠送";
                    break;
                default:
                    response.result_code = -2;
                    response.result_msg = "业务类型不支持";
                    response.Code = -2;
                    response.Signature(GetMd5Key(request.mall_id));
                    return response;
            }

            //foreach (var item in request.openid)
            //{
            //    if (item.type == "4")
            //    {
            //        customRequest.WXOpenID = item.id;
            //        break;
            //    }
            //}
            var customRes = await Mc.Custom.Client.APIClient.GetInstance.OuterAPICYDYCSendBonusChangeWeChatTemplateMessage(customRequest);
            if (customRes.Code != 1)
            {
                response.result_code = -1;
                response.result_msg = customRes.Message;
            }
            response.Signature(GetMd5Key(request.mall_id));
            response.Code = 1;
            return response;
        }

        [ParamValider]
        [HttpPost]
        public async Task<ScoreChangeInformResponse> ScoreChangeInform(ScoreChangeInformRequest request)
        {
            //long[] MallIDs = new long[] { 10008, 10024, 10201 };
            //var noTransIDMallIds = new long[] { 11703 };
            var MallIDs = apiEnableDic[nameof(this.ScoreChangeInform)];
            var result = new ScoreChangeInformResponse() { };
            var mallId = ConvertMallID(request.mall_id);

            if (!MallIDs.Contains(mallId))
            {
                //response.result_code = 0;
                result.result_msg = "未开通此功能";
                result.Signature(GetMd5Key(request.mall_id));
                return result;
            }
            #region 校验bizType
            string[] bizType;
            var bizTypeRes = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = ExConfigKey_ScoreChangeInformBiz,
            });
            if (bizTypeRes.Code == 1)
            {
                bizType = JsonConvert.DeserializeObject<string[]>(bizTypeRes.Data.ConfigValue);
            }
            else
            {
                bizType = new string[] { "1", "2" };
            }
            if (!bizType.Contains(request.biz))
            {
                result.result_msg = "不支持此交易方式";
                result.Signature(GetMd5Key(request.mall_id));
                return result;
            }
            #endregion

            //获取开放平台配置
            var openapiConfigRes = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = "OuterAPI_ScoreChangeInformV2",
            });
            if (openapiConfigRes.Code != 1)
            {
                result.result_code = -1;
                result.result_msg = "接口配置错误";
                result.Signature(GetMd5Key(request.mall_id));
                return result;
            }
            var tempConfigs = openapiConfigRes.Data.ConfigValue.Split('#');
            if (tempConfigs.Length != 3)
            {
                result.result_code = -1;
                result.result_msg = "接口配置错误";
                result.Signature(GetMd5Key(request.mall_id));
                return result;
            }
            //同步处理，防止并发推送导致重复记录
            //延迟0.5秒处理推送数据，防止多渠道并发重复处理
            await Task.Delay(500);

            var openapiRequest = new Models.OpenAPI.V2.Score.ScoreChangeInformParam()
            {
                TransID = request.orderNo,
                TradeSerialNo = request.orderNo,
                ThirdPartyCardID = request.cardNo,
                TotalAmount = request.orderAmount.ToDouble(),
                PayAmount = request.payAmount.ToDouble(),
                CrmShopID = request.tradeTenantNo,
                TradeTime = request.tradeTime.StrToDateTime("yyyy-MM-dd HH:mm:ss"),
                //固定积分0
                Score = 0,
            };
            if (ScoreChangeInformNoTransID(request.mall_id))
            {
                openapiRequest.TransID = null;
            }

            switch (request.biz)
            {
                case "1":
                case "2":
                case "4"://抵现
                    openapiRequest.ScoreEvent = 1;
                    break;
                case "3"://调整
                         //订单金额小于0则使用退货退积分
                    openapiRequest.ScoreEvent = openapiRequest.TotalAmount < 0 ? 2101 : 1;
                    break;
                case "5"://退货
                case "6"://退抵现
                    openapiRequest.ScoreEvent = 2101;
                    break;
            }
            //退货退积分处理，金额变正值
            if (openapiRequest.ScoreEvent == 2101)
            {
                openapiRequest.TradeSerialNo = request.refundOrderNo;
                openapiRequest.TotalAmount = Math.Abs(openapiRequest.TotalAmount);
                openapiRequest.ReturnTime = openapiRequest.TradeTime;
                openapiRequest.PayAmount = Math.Abs(openapiRequest.PayAmount);
                //openapiRequest.ReturnAmount = Math.Abs(openapiRequest.PayAmount);
            }

            #region 实付金额处理
            if (!string.IsNullOrWhiteSpace(request.payment))
            {
                try
                {
                    var paymentJson = JsonConvert.DeserializeObject<JToken>(request.payment);
                    //获取开放平台配置
                    var excludePayCodeRes = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                    {
                        MallID = mallId,
                        ConfigKey = ExConfigKey_ExCludePayCode,
                    });
                    if (excludePayCodeRes.Code == 1)
                    {
                        var excludePayAmounts = excludePayCodeRes.Data.ConfigValue.Split(',');
                        foreach (var payInfo in paymentJson.Children().ToList())
                        {
                            var code = payInfo.Value<string>("code");
                            if (excludePayAmounts.Contains(code))
                            {
                                var amount = payInfo.Value<double>("totalFee");
                                openapiRequest.PayAmount -= Math.Abs(amount);
                            }
                        }
                    }
                }
                catch (JsonException ex)
                {
                    if (result.Extension == null)
                    {
                        result.Extension = new List<Raven.Rpc.IContractModel.KeyValue<string, string>>();
                    }
                    result.Extension.Add(new Raven.Rpc.IContractModel.KeyValue<string, string>("Json处理错误", ex.Message));
                }
                catch (Exception ex)
                {
                    if (result.Extension == null)
                    {
                        result.Extension = new List<Raven.Rpc.IContractModel.KeyValue<string, string>>();
                    }
                    result.Extension.Add(new Raven.Rpc.IContractModel.KeyValue<string, string>("支付明细处理错误", ex.Message));
                }
            }
            //退货退积分处理，金额变正值
            if (openapiRequest.ScoreEvent == 2101)
            {
                openapiRequest.ReturnAmount = Math.Abs(openapiRequest.PayAmount);
            }

            #endregion
            //计算优惠金额
            openapiRequest.PromotionAmount = openapiRequest.TotalAmount - openapiRequest.PayAmount;
            #region
            //if (!string.IsNullOrWhiteSpace(request.payment))
            //{
            //    var payment = JsonConvert.DeserializeObject<ScoreChangeInformPaymentItemModel>(request.payment);
            //    if (payment != null)
            //    {
            //        var payItem = new Mc.ClientUser.Service.ContractModel.ConsumePay() { Amount = payment.settle_fee };
            //        openapiRequest.ConsumePayList = new List<Mc.ClientUser.Service.ContractModel.ConsumePay>()
            //        {
            //            payItem
            //        };
            //        switch (payment.type)
            //        {
            //            case 35:
            //                payItem.PayType = Mc.ClientUser.Enum.PayType.AliPay;
            //                break;
            //            case 30:
            //                payItem.PayType = Mc.ClientUser.Enum.PayType.WeiXin;
            //                break;
            //            default:
            //                payItem.PayType = Mc.ClientUser.Enum.PayType.Other;
            //                break;
            //        }
            //        if (payment.coupon_fee > 0)
            //        {
            //            var promotionItem = new Mc.ClientUser.Service.ContractModel.ConsumePromotion()
            //            {
            //                Amount = payment.coupon_fee,
            //                PromotionType = Mc.ClientUser.Enum.PromotionType.Other,
            //            };
            //            openapiRequest.ConsumePromotionList = new List<Mc.ClientUser.Service.ContractModel.ConsumePromotion>()
            //            {
            //                promotionItem
            //            };
            //        }
            //    }
            //}
            #endregion
            //不使用明细-直接转换为单条支付明细和优惠明细
            if (openapiRequest.PayAmount > 0)
            {
                var payItem = new Mc.ClientUser.Service.ContractModel.ConsumePay()
                {
                    Amount = openapiRequest.PayAmount,
                    //固定为其他类型
                    PayType = Mc.ClientUser.Enum.PayType.Other
                };
                openapiRequest.ConsumePayList = new List<Mc.ClientUser.Service.ContractModel.ConsumePay>()
                  {
                    payItem
                  };
            }
            if (openapiRequest.PromotionAmount > 0)
            {
                var promotionItem = new Mc.ClientUser.Service.ContractModel.ConsumePromotion()
                {
                    Amount = openapiRequest.PromotionAmount,
                    PromotionType = Mc.ClientUser.Enum.PromotionType.Other,
                };
                openapiRequest.ConsumePromotionList = new List<Mc.ClientUser.Service.ContractModel.ConsumePromotion>()
                      {
                        promotionItem
                      };
            }


            var openapiConfig = new Models.OpenAPI.OpenAPIAppConfig()
            {
                AppID = tempConfigs[0],
                PublicKey = tempConfigs[1],
                PrivateKey = tempConfigs[2],
            };
            bool canrequest = true;

            var AddMallcardMallids = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = "ScoreChangeInform_Neet_AddMallcard",
            });

            //是否为西安大悦城类型
            var trdCRMBonusSync = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = ExConfigKey_ConsumeChangeInformTrdCRMBonusSync,
            });
            if (trdCRMBonusSync.Code == 1 && trdCRMBonusSync.Data?.ConfigValue.ToLower() == "true")
            {
                #region 西安大悦城特殊处理
                //获取第三方会员信息
                var crmuser = await MallCardOutSideHelper.QueryUserAsync(new Mc.MVip.Contract.Param.QueryMemberParam()
                {
                    MallID = mallId,
                    QueryType = Mc.MVip.Code.Enum.QueryType.CardNo,
                    QueryMode = new Mc.MVip.Contract.Param.QueryMode()
                    {
                        CardNo = request.cardNo
                    },
                    Query = request.cardNo
                });
                if (crmuser.Code == 1 && !string.IsNullOrWhiteSpace(crmuser.Data?.Mobile))
                {
                    //获取Mallcoo会员
                    var mallcard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = mallId,
                        Mobile = crmuser.Data.Mobile,

                    });
                    if (mallcard.Code != 1)
                    {
                        canrequest = false;
                        //开卡操作
                        if (AddMallcardMallids.Code == 1 && AddMallcardMallids.Data != null)
                        {
                            var tempNeedAddMallcardMallIds = Newtonsoft.Json.JsonConvert.DeserializeObject<List<long>>(AddMallcardMallids.Data.ConfigValue);
                            if (tempNeedAddMallcardMallIds.Contains(mallId))
                            {
                                await Mc.ClientUser.Service.Client.APIClient.GetInstance.CreateMallCardForOpenAsync(new Mc.ClientUser.Service.ContractModel.CreateMallCardForOpenRequest()
                                {
                                    MallID = mallId,
                                    Mobile = crmuser.Data.Mobile,
                                    BusinessSourceData = $"定制消费接口【{mallId}】",
                                    DataSource = Mc.Mall.Enum.DataSource.Web
                                });
                                canrequest = true;
                                //至多轮询三次会员状态，间隔1秒
                                for (int i = 0; i < 3; i++)
                                {
                                    await Task.Delay(1000);
                                    var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
                                    {
                                        MallID = mallId,
                                        //CardNO = request.cardNo,
                                        Mobile = crmuser.Data.Mobile,
                                    });
                                    if (mallcardRes.Code == 1)
                                    {
                                        mallcard = mallcardRes;
                                        break;
                                    }
                                }

                                var sleepTimeConfig = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                                {
                                    MallID = mallId,
                                    ConfigKey = "ScoreChangeInform_sleepTimeConfig",
                                });
                                if (sleepTimeConfig.Code == 1 && sleepTimeConfig.Data != null)
                                {
                                    await Task.Delay(Convert.ToInt32(sleepTimeConfig.Data.ConfigValue));
                                }
                            }
                        }
                    }
                    if (mallcard.Code == 1)
                    {
                        canrequest = true;
                        openapiRequest.ThirdPartyCardID = mallcard.Data.RefID;
                        //同步会员积分信息
                        await Util.McOpenAPI.GetInstance.UserAdvancedInfoUpdateByThirdPartyCardID(new Models.OpenAPI.V1.User.AdvancedInfo.UpdateByThirdPartyCardIDRequest()
                        {
                            ThirdPartyCardID = mallcard.Data.RefID,
                            UpdateDic = new Dictionary<string, string>()
                            {
                                {"VipGrade",crmuser.Data.VipGrade},
                                {"Bonus",crmuser.Data.Bonus.ToString()}
                            },
                        }, openapiConfig);
                    }
                }
                #endregion
            }
            else
            {
                #region 普通处理
                //自动开卡
                if (AddMallcardMallids.Code == 1 && AddMallcardMallids.Data != null)
                {
                    var tempNeedAddMallcardMallIds = Newtonsoft.Json.JsonConvert.DeserializeObject<List<long>>(AddMallcardMallids.Data.ConfigValue);
                    if (tempNeedAddMallcardMallIds.Contains(mallId))
                    {
                        var mallcard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
                        {
                            MallID = mallId,
                            CardNO = request.cardNo
                        });
                        if (mallcard.Code != 1)
                        {
                            canrequest = false;
                            var crmuser = await MallCardOutSideHelper.QueryUserAsync(new Mc.MVip.Contract.Param.QueryMemberParam()
                            {
                                MallID = mallId,
                                QueryType = Mc.MVip.Code.Enum.QueryType.CardNo,
                                QueryMode = new Mc.MVip.Contract.Param.QueryMode()
                                {
                                    CardNo = request.cardNo
                                },
                                Query = request.cardNo
                            });
                            if (crmuser.Code == 1)
                            {
                                await Mc.ClientUser.Service.Client.APIClient.GetInstance.CreateMallCardForOpenAsync(new Mc.ClientUser.Service.ContractModel.CreateMallCardForOpenRequest()
                                {
                                    MallID = mallId,
                                    Mobile = crmuser.Data.Mobile,
                                    BusinessSourceData = $"定制消费接口【{mallId}】",
                                    DataSource = Mc.Mall.Enum.DataSource.Web
                                });
                                canrequest = true;

                                //至多轮询三次会员状态，间隔1秒
                                for (int i = 0; i < 3; i++)
                                {
                                    await Task.Delay(1000);
                                    var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
                                    {
                                        MallID = mallId,
                                        //CardNO = request.cardNo,
                                        Mobile = crmuser.Data.Mobile,
                                    });
                                    if (mallcardRes.Code == 1)
                                    {
                                        break;
                                    }
                                }

                                var sleepTimeConfig = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                                {
                                    MallID = mallId,
                                    ConfigKey = "ScoreChangeInform_sleepTimeConfig",
                                });
                                if (sleepTimeConfig.Code == 1 && sleepTimeConfig.Data != null)
                                {
                                    await Task.Delay(Convert.ToInt32(sleepTimeConfig.Data.ConfigValue));
                                }
                            }
                        }
                    }
                }
                #endregion
            }
            if (canrequest)
            {
                result.Code = 1;
                //更新会员积分信息

                //推送消费数据
                var openapiRes = await Util.McOpenAPI.GetInstance.ScoreServiceChangeInformV2(openapiRequest, openapiConfig);

                //退货退券
                if (request.biz == "5" && ScoreChangeInformCancelCoupon(request.mall_id))
                {
                    //查消费信息
                    var consumeRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CheckIsConsBonusOrFullGiftAsync(
                    new Mc.ClientUser.Service.ContractModel.ConsBonusFullGiftRequest
                    {
                        SerialNumberWeak = new Mc.ClientUser.Service.ContractModel.SerialNumberWeak
                        {
                            MallID = mallId,
                            ShopCode = openapiRequest.CrmShopID,
                            Amount = openapiRequest.PayAmount,
                            TradeTime = openapiRequest.TradeTime,
                            DeviceID = openapiRequest.PosID,
                            TradeSerialNo = openapiRequest.TradeSerialNo,
                        },
                        //SerialNumberStrong = new Mc.ClientUser.Service.ContractModel.SerialNumberStrong
                        //{
                        //    MallID = mallId,
                        //    ShopCode = openapiRequest.CrmShopID,
                        //    TradeNo = openapiRequest.TradeSerialNo,
                        //}
                    });
                    if (consumeRes.Code == (int)ClientCode.Success && !string.IsNullOrWhiteSpace(consumeRes.Data.ConsumeBonus.TradeID))
                    {
                        var imsRes = Mc.IMS.Client.ServiceClient.GetInstance.GetConsumeRecordsNoUserID(new Mc.IMS.Service.ContractModel.GetConsumeRecordsRequest
                        {
                            MallId = mallId,
                            TradeID = consumeRes.Data.ConsumeBonus.TradeID,
                            MemberCard = request.cardNo,
                        });
                        //满赠追溯
                        //var imsRes = await Mc.DataAccess.Client.ApiClient.GetInstance.GetConsumeRecordsAsync(new Mc.DataAccess.Model.ConsumeRecord.ConsumeRecordsRequest
                        //{
                        //    TradeID = consumeRes.Data.ConsumeBonus.TradeID,
                        //    MallId = mallId
                        //});
                        if (imsRes.Code == 1 && imsRes.list != null)
                        {
                            var bussinessIds = new HashSet<string>();
                            //退券
                            foreach (var item in imsRes.list)
                            {
                                if (item.Coupons != null)
                                {
                                    foreach (var coupon in item.Coupons)
                                    {
                                        bussinessIds.Add(coupon.BatchID);
                                    }
                                }
                            }
                            if (bussinessIds.Count > 0)
                            {
                                foreach (var bussinessId in bussinessIds)
                                {

                                    var cancelRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByBusinessID(
                                        new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByBusinessIDParam
                                        {
                                            BussinessID = bussinessId,
                                            MallID = mallId,
                                            ChangePeopleID = 0,
                                            ChangePeople = "悦云",
                                            ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.OpenPlatform,
                                            ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Other,
                                            IsAllSuccess = false,
                                        });
                                }
                            }
                        }
                    }
                }

                //根据推送消费数据结果返回
                if (openapiRes.Code != 1)
                {
                    result.Code = (int)ResponseCode.Fail;
                    result.Message = openapiRes.Message;
                }
            }
            else
            {
                result.Code = 0;
            }

            //result.Code = 1;
            result.Signature(GetMd5Key(request.mall_id));
            return result;
        }

        #region 无效接口
        /// <summary>
        /// 未完成，不开放
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [ParamValider]
        [HttpPost]
        private async Task<ScoreChangeInformResponse> ConsumeChangeInform(ScoreChangeInformRequest request)
        {
            //long[] MallIDs = new long[] { 10008, 10024, 10201 };
            var MallIDs = apiEnableDic[nameof(this.ConsumeChangeInform)];
            var result = new ScoreChangeInformResponse() { };
            var mallId = ConvertMallID(request.mall_id);

            if (!MallIDs.Contains(mallId))
            {
                //response.result_code = 0;
                result.result_msg = "未开通此功能";
                result.Signature(GetMd5Key(request.mall_id));
                return result;
            }
            #region 校验bizType
            string[] bizType;
            var bizTypeRes = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = ExConfigKey_ScoreChangeInformBiz,
            });
            if (bizTypeRes.Code == 1)
            {
                bizType = JsonConvert.DeserializeObject<string[]>(bizTypeRes.Data.ConfigValue);
            }
            else
            {
                bizType = new string[] { "1", "2" };
            }
            if (!bizType.Contains(request.biz))
            {
                result.result_msg = "不支持此交易方式";
                result.Signature(GetMd5Key(request.mall_id));
                return result;
            }
            #endregion

            //获取开放平台配置
            var openapiConfigRes = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = "OuterAPI_ConsumeChangeInformV2",
            });
            if (openapiConfigRes.Code != 1)
            {
                result.result_code = -1;
                result.result_msg = "接口配置错误";
                result.Signature(GetMd5Key(request.mall_id));
                return result;
            }
            var tempConfigs = openapiConfigRes.Data.ConfigValue.Split('#');
            if (tempConfigs.Length != 3)
            {
                result.result_code = -1;
                result.result_msg = "接口配置错误";
                result.Signature(GetMd5Key(request.mall_id));
                return result;
            }
            //获取用户信息
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = mallId,
                CardNO = request.cardNo,
            });
            if (mallcardRes.Code != 1)
            {
                result.Code = mallcardRes.Code;
                result.result_msg = mallcardRes.Message;
                return result;
            }
            double payAmount = request.payAmount.ToDouble();
            double totalAmount = request.orderAmount.ToDouble();
            double poromotion = totalAmount - payAmount;
            //异步处理不等待
            _ = Task.Run(async () =>
            {


                int eventCode = 0;

                switch (request.biz)
                {
                    case "1":
                    case "2":
                    case "4"://抵现
                        eventCode = 1;
                        break;
                    case "3"://调整
                             //订单金额小于0则使用退货退积分
                        eventCode = request.orderAmount.ToDouble() < 0 ? 2101 : 1;
                        break;
                    case "5"://退货
                    case "6"://退抵现
                        eventCode = 2101;
                        break;
                }

                switch (eventCode)
                {
                    case 1:
                        var consumeRequest = new Mc.Consume.Service.ContractModel.ConsumeRequest()
                        {
                            MallID = mallId,
                            UserID = mallcardRes.Data.UID,
                            BonusChannel = Mc.ClientUser.Enum.ConsBonusOrigin.CRM,
                            PayType = Mc.ClientUser.Enum.PayType.Other,
                            BusinessSourceData = "悦云",
                            Channel = 6,
                            TradeSerialNo = request.orderNo,
                            ShopCode = request.tradeTenantNo,
                            TotalAmount = request.orderAmount.ToDouble(),
                            Amount = request.payAmount.ToDouble(),
                            TradeTime = request.tradeTime.StrToDateTime("yyyy-MM-dd HH:mm:ss"),
                        };
                        consumeRequest.PromotionAmount = consumeRequest.TotalAmount - consumeRequest.Amount;
                        await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(consumeRequest);
                        break;
                    case 2100:
                        await Mc.ClientUser.Service.Client.APIClient.GetInstance.ReturnConsumeForOpenAsync(new Mc.ClientUser.Service.ContractModel.ReturnConsumeForOpenRequest()
                        {
                            SerialNumberStrong = new Mc.ClientUser.Service.ContractModel.SerialNumberStrong()
                            {
                                MallID = mallId,
                                ShopCode = request.tradeTenantNo,
                                TradeNo = request.refundOrderNo,
                            },
                            Channel = Mc.ClientUser.Enum.ReturnChannelType.OpenInterface,
                            ReturnAmount = payAmount,
                            ReturnDateTime = request.tradeTime.StrToDateTime("yyyy-MM-dd HH:mm:ss"),
                            UID = mallcardRes.Data.UID,
                            ReturnSerialNo = request.orderNo,

                        });
                        var returnRequest = new Models.OpenAPI.V1.Return.ReturnExecuteParam()
                        {
                            ReturnTradeID = request.orderNo,
                            TradeSerialNo = request.refundOrderNo,
                            ReturnAmount = request.payAmount.ToDouble(),
                            Amount = request.payAmount.ToDouble(),
                            CrmShopID = request.tradeTenantNo,
                            TradeTime = request.tradeTime.StrToDateTime("yyyy-MM-dd HH:mm:ss"),
                        };
                        break;
                }
                ////退货退积分处理，金额变正值
                //if (openapiRequest.ScoreEvent == 2101)
                //{
                //    openapiRequest.TradeSerialNo = request.refundOrderNo;
                //    openapiRequest.TotalAmount = Math.Abs(openapiRequest.TotalAmount);
                //    openapiRequest.ReturnTime = openapiRequest.TradeTime;
                //    openapiRequest.PayAmount = Math.Abs(openapiRequest.PayAmount);
                //    openapiRequest.ReturnAmount = Math.Abs(openapiRequest.PayAmount);
                //}
                //openapiRequest.PromotionAmount = openapiRequest.TotalAmount - openapiRequest.PayAmount;

                ////不使用明细-直接转换为单条支付明细和优惠明细
                //var payItem = new Mc.ClientUser.Service.ContractModel.ConsumePay()
                //{
                //    Amount = openapiRequest.TotalAmount,
                //    //固定为其他类型
                //    PayType = Mc.ClientUser.Enum.PayType.Other
                //};
                //openapiRequest.ConsumePayList = new List<Mc.ClientUser.Service.ContractModel.ConsumePay>()
                //  {
                //    payItem
                //  };
                //if (openapiRequest.PromotionAmount > 0)
                //{
                //    var promotionItem = new Mc.ClientUser.Service.ContractModel.ConsumePromotion()
                //    {
                //        Amount = openapiRequest.PromotionAmount,
                //        PromotionType = Mc.ClientUser.Enum.PromotionType.Other,
                //    };
                //    openapiRequest.ConsumePromotionList = new List<Mc.ClientUser.Service.ContractModel.ConsumePromotion>()
                //      {
                //        promotionItem
                //      };
                //}


                //var openapiConfig = new Models.OpenAPI.OpenAPIAppConfig()
                //{
                //    AppID = tempConfigs[0],
                //    PublicKey = tempConfigs[1],
                //    PrivateKey = tempConfigs[2],
                //};
                //bool canrequest = true;



                //if (canrequest)
                //{
                //    var openapiRes = await Util.McOpenAPI.GetInstance.ConsumeDataInformV2(openapiRequest, openapiConfig);
                //}
            });
            result.Code = 1;
            result.Signature(GetMd5Key(request.mall_id));
            return result;
        }

        #endregion
        #region
        public override object ParamError()
        {
            return new JoyCityBaseResponseWithMsg()
            {
                Code = -1,
                result_code = 0,
                result_msg = "参数异常",
            };
        }

        public object SignAuthError()
        {
            return null;
        }
        #endregion
    }
}