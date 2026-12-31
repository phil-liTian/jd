using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Enum;
using Mc.Custom.Extensions;
using Newtonsoft.Json;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons;
using Mc.Custom.Entity.Deposit;
using RabbitMQ.Client.Framing.Impl;

namespace Mc.Custom.ClientApp.Service.SyncToTrd
{
    /// <summary>
    /// 深圳益田假日广场
    /// </summary>
    public class SyncToTrdYitianHolidayPlazaService : SyncToTrdBaseService, ISyncToTrdConsumeBonusService, ISyncToTrdReturnConsumeBonusService, ISyncToTrdCouponUseService
    {
        const string MallExConfigKey_TrdApp = "YitianHolidayPlaza_App";
        private JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings()
        {
            //NullValueHandling = NullValueHandling.Ignore
        };
        async Task<TrdApp> GetTrdApp(long mallId)
        {
            var res = await MallExtentionConfigService.GetMallExtentionConfigValue<TrdApp>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = MallExConfigKey_TrdApp,
            });
            if (res.Item1)
            {
                return res.Item2;
            }
            return null;
            //return new TrdApp()
            //{
            //    AppId = "MIIBIjANBgkqhkiG9w0BAQEF",
            //    Key = "IGfMA0GCSqGSIb3DQEBA",
            //    MallId = "XMJLD2021070727",
            //};
        }
        string Sign<T>(T request, TrdApp trdApp) where T : GiftRequest
        {
            request.appId = trdApp.AppId;
            request.mallId = trdApp.MallId;
            request.nonceStr = Mc.Custom.Util.SignUtil.GetRandomString(16, true, true);
            Func<object, string> objectToString = (obj) =>
            {
                string value = string.Empty;
                var list = new List<KeyValuePair<string, string>>();
                Mc.Custom.Util.SignUtil.BuildSignParam(ref list, obj);
                //注意，有空格
                value = string.Join(", ", list.Select(o => $"{o.Key}={o.Value}"));
                return $"{{{value}}}";
            };
            var sign = Mc.Custom.Util.SignUtil.MD5_32_Sign(request, (paramList) =>
            {
                paramList.Add(new KeyValuePair<string, string>("key", trdApp.Key));
                //foreach (var item in paramList.Where(o => string.IsNullOrWhiteSpace(o.Value)).ToList())
                //{
                //    paramList.Remove(item);
                //}
                return string.Join("&", paramList.Select(o => $"{o.Key}={o.Value}"));
            }, notValueTypeFunc: (obj, type) =>
            {
                string value;
                if (type.IsArray || (type.IsGenericType && obj is System.Collections.IEnumerable))
                {
                    var list = new List<string>();
                    foreach (var item in (obj as System.Collections.IEnumerable))
                    {
                        list.Add(objectToString(item));
                    }
                    value = string.Join(", ", list);
                    value = $"[{value}]";
                }
                else
                {
                    value = JsonConvert.SerializeObject(obj);
                }
                return value;
            }).ToUpper();
            request.sign = sign;
            return sign;
        }

        public async Task<string> SignTest()
        {
            var trdApp = new TrdApp
            {
                AppId = "wxd930ea5d5a258f4f",
                Key = "192006250b4c09247ec02edce69f6a2d",
            };
            var request = new GiftSignTest()
            {
                appId = trdApp.AppId,
                body = "test",
                device_info = "1000",
                mch_id = "10000100",
                nonceStr = "ibuaiVcKdpRxkhJA",
            };
            var sign = Mc.Custom.Util.SignUtil.MD5_32_Sign(request, (paramList) =>
            {
                paramList.Add(new KeyValuePair<string, string>("key", trdApp.Key));
                foreach (var item in paramList.Where(o => string.IsNullOrWhiteSpace(o.Value)).ToList())
                {
                    paramList.Remove(item);
                }
                return string.Join("&", paramList.Select(o => $"{o.Key}={o.Value}"));
            }).ToUpper();
            request.sign = sign;
            return sign;
        }

        /// <summary>
        /// 消费积分
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<MQNoResultResponse> ConsumeBonusAsync(MQConsumeBonus model)
        {
            var trdApp = await GetTrdApp(model.MallID);
            if (trdApp == null)
            {
                return new MQNoResultResponse() { Code = 0, Message = "应用未配置" };
            }
            if (model.ConsumePayList == null)
            {
                model.ConsumePayList = new List<MQConsumeBonus.ConsumePay>();
            }
            if (model.ConsumePayList.Count == 0)
            {
                model.ConsumePayList.Add(new MQConsumeBonus.ConsumePay()
                {
                    PayType = model.PayType,
                    Amount = model.Amount,
                });
            }
            var errorList = new List<string>();
            foreach (var item in model.ConsumePayList)
            {
                var request = new GiftCashGiftRequest()
                {
                    mobile = model.Mobile ?? "",
                    yt = model.CommercialTypeID?.ToString(),
                    tenant = model.ShopCode ?? "",
                    payType = item.PayType.Description(),
                    payAmount = item.Amount.ToString(),
                    payDate = model.TradeTime?.ToDateTimeString(),
                    posId = model.TradeSerialNo ?? "",
                    mkId = model.TradeID ?? "",
                    cardId = model.CardNo ?? "",
                    fullName = model.UserName ?? "",
                    type = "0",
                };
                Sign(request, trdApp);
                var res = await TrdAPIAsync<GiftResponse>(model.MallID, "GiftCashGift", new List<string>() { JsonConvert.SerializeObject(request, jsonSerializerSettings) }, retryNum: 3, checkRetryFunc: (apiResult, response) =>
                {
                    if (response != null)
                    {
                        switch (response.err_code)
                        {
                            case "4010":
                                return false;
                        }
                    }
                    return true;
                });
                if (res.Item1?.IsSuccess == true)
                {
                    //resList.Add(string.Empty);
                }
                else
                {
                    errorList.Add(res.Item1?.Response);
                }
            }
            if (errorList.Count == 0)
            {
                return new MQNoResultResponse() { Code = 1 };
            }
            else
            {
                return new MQNoResultResponse()
                {
                    Code = 0,
                    Message = string.Join(",", errorList),
                };
            }
        }

        /// <summary>
        /// 退货退积分
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<MQNoResultResponse> ReturnConsumeBonusAsync(MQReturnConsumeBonusModel model)
        {
            var trdApp = await GetTrdApp(model.MallID);
            if (trdApp == null)
            {
                return new MQNoResultResponse() { Code = 0, Message = "应用未配置" };
            }
            var shopInfo = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
            {
                MallID = model.MallID,
                ShopID = model.ShopID ?? 0,
                ShopCode = model.ShopCode,
            });
            var request = new GiftCashGiftRequest()
            {
                mobile = model.Mobile ?? "",
                yt = shopInfo?.Data?.CommercialTypeID.ToString() ?? "",
                tenant = model.ShopCode ?? "",
                payType = "退货",
                payAmount = model.ReturnAmount.ToString(),
                payDate = model.TradeTime?.ToDateTimeString(),
                posId = model.TradeSerialNo ?? "",
                mkId = model.TradeID ?? "",
                cardId = model.CardNo ?? "",
                fullName = model.UserName ?? "",
                type = "1",
            };
            Sign(request, trdApp);
            var res = await TrdAPIAsync<GiftResponse>(model.MallID, "GiftCashGift", new List<string>() { JsonConvert.SerializeObject(request, jsonSerializerSettings) }, retryNum: 3, checkRetryFunc: (apiResult, response) =>
            {
                if (response != null)
                {
                    switch (response.err_code)
                    {
                        case "4010":
                            return false;
                    }
                }
                return true;
            });
            if (res.Item1?.IsSuccess == true)
            {
                return new MQNoResultResponse() { Code = 1 };
            }
            else
            {
                return new MQNoResultResponse()
                {
                    Code = 0,
                    Message = res.Item1?.Response,
                };
            }
        }
        /// <summary>
        /// 券核销
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<MQNoResultResponse> CouponUseAsync(MQCouponUseNotifyModel model)
        {
            var trdApp = await GetTrdApp(model.MallID);
            if (trdApp == null)
            {
                return new MQNoResultResponse() { Code = 0, Message = "应用未配置" };
            }
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = model.MallID,
                UID = model.UserID,
            });
            var couponRuleRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRuleDetailByIDAsync(new Coupon.API.ContractModel.DTO.V1.Rule.GetRuleDetailByIDParam()
            {
                RuleID = model.CVRID,
            });

            var request = new GiftWiteOffGiftRequest()
            {
                UseInfoList = new List<GiftWiteOffGiftRequest.UseInfoListItem>()
                {
                    new GiftWiteOffGiftRequest.UseInfoListItem{
                        CouponRuleNo = couponRuleRes?.Data?.RuleNo,
                        VCode = model.VCode,
                        Mobile = user.Data?.Mobile,
                        OperatorTime = model.OperatorTime.ToDateTimeString(),
                        Code = "1",
                        CodeMsg = "成功",
                    }
                }
            };
            Sign(request, trdApp);
            var res = await TrdAPIAsync<GiftResponse>(model.MallID, "GiftWiteOffGift", new List<string>() { JsonConvert.SerializeObject(request, jsonSerializerSettings) }, retryNum: 0, checkRetryFunc: (apiResult, response) =>
            {
                if (response != null)
                {
                    switch (response.err_code)
                    {
                        case "4010":
                            return false;
                    }
                }
                return true;
            });
            if (res.Item1?.IsSuccess == true)
            {
                return new MQNoResultResponse() { Code = 1 };
            }
            else
            {
                return new MQNoResultResponse()
                {
                    Code = 0,
                    Message = res.Item1?.Response,
                };
            }
        }

        #region 实体
        class TrdApp
        {
            public string MallId { get; set; }
            public string AppId { get; set; }
            public string Key { get; set; }
        }
        /// <summary>
        /// 礼金系统
        /// </summary>
        public class GiftRequest
        {
            /// <summary>
            /// 应⽤编号
            /// </summary>
            //[JsonProperty("appid")]
            public string appId { get; set; }
            /// <summary>
            /// 随机字符串，⻓度不能超过32位，建议数字与英⽂结合
            /// </summary>
            //[JsonProperty("nonce_str")]
            public string nonceStr { get; set; }
            /// <summary>
            /// 签名
            /// </summary>
            [Custom.Util.SignUtil.IgnoreSign]
            public string sign { get; set; }
            /// <summary>
            /// 项目id
            /// </summary>
            public string mallId { get; set; }
        }
        /// <summary>
        /// 礼金系统
        /// </summary>
        public class GiftResponse
        {
            /// <summary>
            /// 成功为SUCCESS
            /// </summary>
            public string result_code { get; set; }
            public string err_code_des { get; set; }
            public string err_code { get; set; }
        }

        public class GiftSignTest : GiftRequest
        {
            public string mch_id { get; set; }
            public string device_info { get; set; }
            public string body { get; set; }
        }
        /// <summary>
        /// 消费赠礼金
        /// </summary>
        public class GiftCashGiftRequest : GiftRequest
        {
            /// <summary>
            /// 手机号
            /// </summary>
            public string mobile { get; set; }
            /// <summary>
            /// 业态编号
            /// </summary>
            public string yt { get; set; }
            /// <summary>
            /// 商户编号
            /// </summary>
            public string tenant { get; set; }
            /// <summary>
            /// 付款方式，01微信，02支付宝，03储值卡等
            /// </summary>
            public string payType { get; set; }
            /// <summary>
            /// 消费金额
            /// </summary>
            public string payAmount { get; set; }
            /// <summary>
            /// 消费时间
            /// </summary>
            public string payDate { get; set; }
            /// <summary>
            /// pos订单编号
            /// </summary>
            public string posId { get; set; }
            /// <summary>
            /// 猫酷订单编号
            /// </summary>
            public string mkId { get; set; }
            /// <summary>
            /// 猫酷会员卡号
            /// </summary>
            public string cardId { get; set; }
            /// <summary>
            /// 猫酷会员名称
            /// </summary>
            public string fullName { get; set; }
            /// <summary>
            /// 消费积分传0 退货传1
            /// </summary>
            public string type { get; set; }
        }
        /// <summary>
        /// 优惠券核销扣库存接口
        /// </summary>
        public class GiftWiteOffGiftRequest : GiftRequest
        {
            /// <summary>
            /// 券核销结果
            /// </summary>
            //[Custom.Util.SignUtil.IgnoreSign]
            public List<UseInfoListItem> UseInfoList { get; set; }
            /// <summary>
            /// 券核销结果
            /// </summary>
            public class UseInfoListItem
            {
                /// <summary>
                /// 券模板id
                /// </summary>
                public string CouponRuleNo { get; set; }
                /// <summary>
                /// 券码
                /// </summary>
                public string VCode { get; set; }
                /// <summary>
                /// 核销时间
                /// </summary>
                public string OperatorTime { get; set; }
                /// <summary>
                /// 核销结果代码
                /// </summary>
                public string Code { get; set; }
                /// <summary>
                /// 核销结果描述
                /// </summary>
                public string CodeMsg { get; set; }
                /// <summary>
                /// 手机号
                /// </summary>
                public string Mobile { get; set; }
            }
        }
        #endregion
    }
}
