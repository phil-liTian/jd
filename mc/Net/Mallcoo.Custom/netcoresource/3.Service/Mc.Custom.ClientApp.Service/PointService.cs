using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.DYC;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.Util;
using Mc.MallCardHelper;
using Mc.MVip.Contract.Model;
using Newtonsoft.Json;

namespace Mc.Custom.API.Service
{
    public class PointService
    {
        #region 悦云扫码积分
        /// <summary>
        /// 悦云扫码积分
        /// 昆明大悦城[10911]
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallCard"></param>
        /// <returns></returns>
        public async static Task<ClientApp.Service.ContractModel.ResponseModel<PointResponseModel>> YYPosBonus(PointRequest request, MallCardCModel mallCard)
        {
            var response = new ClientApp.Service.ContractModel.ResponseModel<PointResponseModel>();
            try
            {
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "GetYYMemberTrade",
                    Args = new List<string> { request.FN }
                })).ConfigureAwait(false);
                if (result.Code == -1)
                {
                    // 失败
                    response.Code = 0;
                    response.Message = result.Message;
                    return response;
                }
                if (result.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                var resObj = JsonConvert.DeserializeObject<YYTradeModel>(result.Data);
                if (resObj == null)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                var amt = resObj.settle_fee;
                List<string> codes = new List<string>() { "KMYHQ" };
                var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
                {
                    MallID = request.MallID,
                    ConfigKey = "ScanCodeBonusExtention"
                });
                if (mallExtentionConfig.Code == 1 && mallExtentionConfig.Data != null)
                {
                    codes = mallExtentionConfig.Data.ConfigValue.ToJsonObject<List<string>>();
                }
                if (resObj.payment.Any())
                {
                    var coupon_feesum = resObj.payment.Where(s => codes.Contains(s.code)).Sum(s => s.settle_fee);
                    amt -= coupon_feesum;
                }
                var tradeTime = resObj.order_time;
                // 扫码积分（走用户中心）
                var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new Consume.Service.ContractModel.ConsumeRequest
                {
                    Amount = amt.ToDouble(),
                    MallID = request.MallID,
                    OpreateUserID = mallCard.UID,
                    UserID = mallCard.UID,
                    TradeTime = tradeTime,
                    TradeSerialNo = resObj.order_no,
                    //TradeNO = resObj.order_no,
                    ShopCode = resObj.store_id,
                    Channel = 4,
                    DeviceID = resObj.device_id,
                    BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos
                });
                if (bonusRel.Code == 1)
                {
                    response.Data = new PointResponseModel
                    {
                        Bonus = bonusRel.Data.Bonus,
                        CurrentBonus = bonusRel.Data.CurBonus
                    };
                }
                else if (bonusRel.Code == 3 || bonusRel.Code == 8)
                {
                    response.Code = -1;
                    response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                }
                else if (bonusRel.Code == 7)
                {
                    response.Code = 0;
                    response.Message = bonusRel.Message;
                }
                else
                {
                    response.Code = 0;
                    response.Message = bonusRel.Message;
                }

            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            // 查询回调地址
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigList(new MallExtentionConfigRequest
            {
                MallID = request.MallID
            });
            if (configRes.Code == 1)
            {
                var callback = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Success_Callback")?.ConfigValue ?? "";
                var errMsg = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Fail_Message")?.ConfigValue ?? response.Message;
                if (response.Code != 1)
                {
                    response.Message = errMsg;
                }
                else
                {
                    response.Data.CallBack = callback;
                }
            }
            return response;
        }
        #endregion


        #region 成都大悦城扫码积分
        /// <summary>
        /// 成都大悦城扫码积分
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        public async static Task<ClientApp.Service.ContractModel.ResponseModel<PointResponseModel>> CdDycPosBonus(PointRequest request, MallCardCModel cardInfo)
        {
            //request.FN = System.Web.HttpUtility.UrlDecode(request.FN, System.Text.Encoding.UTF8);
            //request.FN = request.FN.Replace(" ", "+");
            var dedata = Des64Decrypt(request.FN, "20160410");
            if (string.IsNullOrEmpty(dedata))
            {
                request.FN = System.Web.HttpUtility.UrlDecode(request.FN, System.Text.Encoding.UTF8);
                request.FN = request.FN.Replace(" ", "+");
                dedata = Des64Decrypt(request.FN, "20160410");
            }
            if (string.IsNullOrEmpty(dedata) || !dedata.StartsWith("kc"))
            {
                return new ClientApp.Service.ContractModel.ResponseModel<PointResponseModel>
                {
                    Code = 0,
                    Message = "二维码格式不正确"
                };
            }
            string[] deDatas = dedata.Split(',');
            //消费日期
            string txDate = DateTime.ParseExact(deDatas[3].Substring(0, 8), "yyyyMMdd", System.Globalization.CultureInfo.CurrentCulture).ToString("yyyy-MM-dd");
            //消费时间
            DateTime txTime = DateTime.ParseExact(deDatas[3], "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture);
            //店铺编号
            string storeCode = deDatas[1];
            //pos机号
            string posNo = "";
            //票据流水号
            string serialNo = deDatas[4];
            //消费金额
            double amount = double.Parse(deDatas[2]) / 100;
            var response = new ClientApp.Service.ContractModel.ResponseModel<PointResponseModel>();
            // 扫码积分（走用户中心）
            try
            {
                var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new Consume.Service.ContractModel.ConsumeRequest
                {
                    Amount = amount,
                    MallID = request.MallID,
                    OpreateUserID = cardInfo.UID,
                    UserID = cardInfo.UID,
                    TradeTime = txTime,
                    TradeSerialNo = serialNo,
                    //TradeNO = serialNo,
                    ShopCode = storeCode,
                    DeviceID = posNo,
                    //ShopID = shopID,
                    Channel = 4,
                    BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos
                });
                if (bonusRel.Code == 1)
                {
                    response.Data = new PointResponseModel
                    {
                        Bonus = bonusRel.Data.Bonus,
                        CurrentBonus = bonusRel.Data.CurBonus
                    };
                }
                else if (bonusRel.Code == 3 || bonusRel.Code == 8)
                {
                    response.Code = -1;
                    response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                }
                else
                {
                    response.Code = 0;
                    response.Message = bonusRel.Message;
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            return response;
        }

        /// <summary>
        /// des64解密
        /// </summary>
        /// <param name="message">密文</param>
        /// <param name="key">密钥(8位长度的字符串)</param>
        /// <returns>明文</returns>
        public static string  Des64Decrypt(string message, string key, PaddingMode paddingMode = PaddingMode.Zeros)
        {
            try
            {
                byte[] data = Convert.FromBase64String(message);
                byte[] bKey = Encoding.Default.GetBytes(key.Substring(0, 8));
                byte[] bIV = bKey;
                DESCryptoServiceProvider desc = new DESCryptoServiceProvider();
                desc.Mode = CipherMode.ECB;//兼容其他语言的Des加密算法,这两行很重要,不加则会解密出错
                desc.Padding = paddingMode;//自动补0  
                MemoryStream mStream = new MemoryStream();
                CryptoStream cStream = new CryptoStream(mStream, desc.CreateDecryptor(bKey, bIV), CryptoStreamMode.Write);
                cStream.Write(data, 0, data.Length);
                cStream.FlushFinalBlock();
                byte[] result = mStream.ToArray();
                return Encoding.Default.GetString(result, 0, result.Length);
            }
            catch (Exception)
            {
                return "";
            }
        }
        #endregion

        #region 零售数达
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        public async static Task<ClientApp.Service.ContractModel.ResponseModel<PointResponseModel>> NumberUpConsumeBonus(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ClientApp.Service.ContractModel.ResponseModel<PointResponseModel>();
            try
            {
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "GetConsumeTradeInfo",
                    Args = new List<string> { request.FN }
                })).ConfigureAwait(false);
                if (result.Code == -1)
                {
                    // 失败
                    response.Code = 0;
                    response.Message = result.Message;
                    return response;
                }
                if (result.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                var resObj = JsonConvert.DeserializeObject<YSTradeModel>(result.Data);
                if (resObj == null)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                else if (resObj.errno != 0)
                {
                    // 失败
                    response.Code = -2;
                    if (resObj.errno == 1)
                        response.Message = "无效小票，请向商户索取有效积分小票（结账单、销售单、财务联）";
                    else if (resObj.errno == 2)
                        response.Message = "网络延时，扫码不成功，请您10分钟后重新扫码获取积分";
                    else
                        response.Message = "未知错误，请联系商场工作人员";
                    return response;
                }

                var amt = resObj.totalprice.Value;
                var tradeTime = resObj.ordertime.Value;
                if (amt == 0)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "您的消费金额小于1元，不满足积分条件";
                    return response;
                }
                // 校验消费时间的有效期
                var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
                {
                    MallID = request.MallID
                });
                if (consumeConfig.Code == 1)
                {
                    //判断是否在有效期内
                    var day = consumeConfig.Data.ConsumeDay;
                    if (tradeTime.AddDays(day) < DateTime.Now)
                    {
                        response.Code = 0;
                        response.Message = "该小票已超过可积分时间了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                        return response;
                    }
                }

                var apiResult = await MallCardOutSideHelper.QRCodeBonusAsync(new MVip.Contract.Param.QrCodeBonusParam
                {
                    MallID = request.MallID,
                    TranslateTime = tradeTime,
                    QueryType = MVip.Code.Enum.QueryType.CardNo,
                    SerialNo = resObj.transaction_id,
                    Type = MVip.Code.Enum.QrBonusType.Photo,
                    Query = cardInfo.RefID,
                    Amount = amt,
                    ShopCode = resObj.shop_uid,
                    QueryMode = new MVip.Contract.Param.QueryMode()
                    {
                        Mobile = cardInfo.Mobile,
                        CardNo = cardInfo.RefID
                    }
                });
                if (apiResult.Code == 1)
                {
                    response.Data = new PointResponseModel
                    {
                        Bonus = apiResult.Data.Bonus,
                        CurrentBonus = apiResult.Data.CurrentBonus
                    };
                }
                else
                {
                    response.Code = 0;
                    response.Message = apiResult.Message;
                }

            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            // 查询回调地址
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigList(new MallExtentionConfigRequest
            {
                MallID = request.MallID
            });
            if (configRes.Code == 1)
            {
                var callback = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Success_Callback")?.ConfigValue ?? "";
                var errMsg = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Fail_Message")?.ConfigValue ?? response.Message;
                if (response.Code != 1)
                {
                    response.Message = errMsg;
                }
                else
                {
                    response.Data.CallBack = callback;
                }
            }
            return response;
        }

        public static async Task<ClientApp.Service.ContractModel.ResponseModel<PointResponseModel>> DycCustmPosBonus(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ClientApp.Service.ContractModel.ResponseModel<PointResponseModel>();
            MallExtentionConfigResponse extentionConfig = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = "Dyc_ConsumeBonusExtention"
            });
            var KC_PointKey = "";
            if (extentionConfig.Code == 1 && extentionConfig.Data != null)
            {
                KC_PointKey = extentionConfig.Data.ConfigValue;
            }

            var extention = KC_PointKey.ToJsonObject<DycConsumeBonusExtention>();
            if (extention != null && extention.IsEncrypt)
            {
                var fn = System.Web.HttpUtility.UrlDecode(request.FN).Replace("%", "");
                fn = fn.DES64DecryptUtil(extention.EncryptSecret, PaddingMode.PKCS7);
                if (fn.IsNullOrWhiteSpace())
                {
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                var consume_params = fn.Split('|');
                if (consume_params.Length < 4)
                {
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                // HDYJ2020ZS0901-1|0100300054240322030001|10.80|HB
                // 扫码积分（走用户中心）
                var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new Consume.Service.ContractModel.ConsumeRequest
                {
                    Amount = double.Parse(consume_params[2]),
                    MallID = request.MallID,
                    OpreateUserID = cardInfo.UID,
                    UserID = cardInfo.UID,
                    TradeTime = DateTime.Now,
                    TradeNO = consume_params[1],
                    ShopCode = consume_params[0],
                    ShopID = 0,
                    Channel = 4,
                    IsComplate = true,
                    DeviceID = consume_params[3],
                    BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos
                });
                if (bonusRel.Code == 1)
                {
                    response.Data = new PointResponseModel
                    {
                        Bonus = bonusRel.Data.Bonus,
                        CurrentBonus = bonusRel.Data.CurBonus
                    };
                }
                else if (bonusRel.Code == 3 || bonusRel.Code == 8)
                {
                    response.Code = -1;
                    response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                }
                else if (bonusRel.Code == 7)
                {
                    response.Code = 0;
                    response.Message = bonusRel.Message;
                }
                else
                {
                    response.Code = 0;
                    response.Message = bonusRel.Message;
                }

            }
            response.Code = -2;
            response.Message = "二维码有误，请到服务台进行人工积分";
            return response;
        }
        #endregion
    }


    /// <summary>
    /// 悦商消费Model
    /// </summary>
    public class YSTradeModel
    {
        public bool success { get; set; }
        public string shop_uid { get; set; }
        public string orderno { get; set; }
        public string transaction_id { get; set; }
        public string id { get; set; }
        public DateTime? ordertime { get; set; }
        public double? totalprice { get; set; }
        public string err { get; set; }
        /// <summary>
        /// 错误码
        /// </summary>
        public int errno { get; set; } = 0;
    }


    #region 
    /// <summary>
    /// 悦云消费Model
    /// </summary>
    public class YYTradeModel
    {
        public string store_id { get; set; }
        public string order_no { get; set; }
        public string device_id { get; set; }
        public int order_count { get; set; }
        public string casher_id { get; set; }
        public DateTime order_time { get; set; }
        public decimal settle_fee { get; set; }
        public List<PaymentModel> payment { get; set; }
        public YYTradeModel()
        {
            payment = new List<PaymentModel>();
        }
    }
    public class PaymentModel
    {
        /// <summary>
        /// 结算金额 退款时为负
        /// </summary>
        public decimal settle_fee { get; set; }
        /// <summary>
        /// 支付代码
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 优惠金额，退款时为0
        /// </summary>
        public string coupon_fee { get; set; }
        /// <summary>
        /// 支付金额退款时为负
        /// </summary>
        public decimal total_fee { get; set; }
        public string count { get; set; }
        public string channel { get; set; }
        public string trade_no { get; set; }
        public string terminal { get; set; }
        public string type { get; set; }
        public string buyer { get; set; }
    }
    #endregion
}
