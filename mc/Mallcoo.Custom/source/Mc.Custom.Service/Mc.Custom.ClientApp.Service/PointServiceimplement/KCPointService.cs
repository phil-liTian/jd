using Mc.ClientUser.Service.ContractModel;
using Mc.Consume.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.OpenPlatform_Ext;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.CYDYC;
using Mc.Custom.ClientApp.Service.ContractModel.HDModel;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.Sm;
using Mc.Custom.Entity;
using Mc.Custom.Extensions;
using Mc.MallCardHelper;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.PointServiceimplement
{
    public class KCPointService : ABSPointService
    {
        protected override async Task<IntendParametersReturn> intendParameters(PointRequest request)
        {
            string KC_PointKey = await key(request.MallID, "KC_PointKey", "SZHF0001");
            request.FN = request.FN.DES64DecryptUtil(KC_PointKey);
            var consume_params = request.FN.Split(',');
            if (consume_params.Length != 8)
            {
                throw new PointException("二维码有误");
            }
            DateTime TradeTime = CreateTradeTime(consume_params[4] + consume_params[5]);
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "CheckSalesExist",
                Args = new List<string> { consume_params[2], consume_params[6], consume_params[7], consume_params[3], TradeTime.ToString("yyyy-MM-dd HH:mm:ss") }
            })).ConfigureAwait(false);
            if (result.Code != 1)
            {
                throw new PointException(result.Message);
            }
            return new IntendParametersReturn()
            {
                amt = double.Parse(consume_params[7]),
                pos_id = consume_params[3],
                shopId = Convert.ToInt64(consume_params[0]),
                tradeTime = TradeTime,
                transaction_id = consume_params[6]
            };
        }

        public override DateTime CreateTradeTime(string timeStr)
        {
            var date = timeStr.Substring(0, 10);
            var h = timeStr.Substring(10, 2);
            var m = timeStr.Substring(12, 2);
            var s = timeStr.Substring(14, 2);
            return DateTime.Parse($"{date} {h}:{m}:{s}");
        }
    }


    /// <summary>
    /// 科传新版本
    /// </summary>
    public class KCPointNewService : ABSPointService
    {
        private static ThirdPartyShopCodeRepo thirdPartyShopCodeRepo => RepositoryContainer.Resolve<ThirdPartyShopCodeRepo>();
        protected override async Task<IntendParametersReturn> intendParameters(PointRequest request)
        {
            var fns = request.FN.Split('|');
            if (fns.Length != 2)
            {
                throw new PointException("二维码有误");
            }
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetConsumeTradeInfo",
                Args = new List<string> { fns[0], fns[1] }
            })).ConfigureAwait(false);
            if (result.Code != 1)
            {
                throw new PointException(result.Message);
            }
            var resObj = JsonConvert.DeserializeObject<KcNewMemberTrade>(result.Data);
            if(resObj == null)
            {
                throw new PointException("无效的消费单");
            }
            if (resObj.tradeType == "SR")
            {
                throw new PointException("已退单，无法进行积分");
            }
            // 查询商户ID
            var shopId = await thirdPartyShopCodeRepo.GetShopIDByThirdPartyCode(request.MallID, resObj.shopCode);
            return new IntendParametersReturn()
            {
                amt = resObj.tradeAmount,
                // pos_id = resObj.tradeSourceNumber,
                // shopCode = resObj.shopCode,
                tradeTime = resObj.tradeTime,
                shopId = shopId,
                transaction_id = resObj.tradeNumber
            };
        }
    }

    /// <summary>
    /// 科传非加密版(逗号分隔)
    /// </summary>
    public class KCPlainPointService : ABSPointService
    {
        protected override async Task<IntendParametersReturn> intendParameters(PointRequest request)
        {
            var fixedSale = System.Web.HttpUtility.UrlDecode(request.FN);
            var sign = ("ttinvoice20250507" + fixedSale).MD5String(false);
            if(string.IsNullOrEmpty(request.Other) || request.Other != sign)
            {
                throw new PointException("二维码无效");
            }
            var fns = System.Web.HttpUtility.UrlDecode(request.FN).Split(',');
            if (fns.Length < 6)
            {
                throw new PointException("二维码有误");
            }

            return new IntendParametersReturn()
            {
                amt = fns[1].ToDouble(),
                pos_id = fns[5],
                shopCode = fns[3],
                tradeTime = fns[0].StrToDateTime("yyyyMMddHHmmss"),
                transaction_id = fns[4]
            };
        }
    }


    /// <summary>
    /// 大悦城，使用猫酷crm，定制渠道
    /// </summary>
    public class DYCPointService : ABSPointService
    {
        protected override async Task<IntendParametersReturn> intendParameters(PointRequest request)
        {
            string KC_PointKey = await key(request.MallID, "Dyc_ConsumeBonusExtention", "");

            var extention = KC_PointKey.ToJsonObject<DycConsumeBonusExtention>();
            if (extention != null && extention.IsEncrypt)
            {
                var fn = System.Web.HttpUtility.UrlDecode(request.FN).Replace("%", "");
                fn = fn.DES64DecryptUtil(extention.EncryptSecret, PaddingMode.PKCS7);
                if (fn.IsNullOrWhiteSpace())
                {
                    throw new PointException("小票解密失败");
                }
                var consume_params = fn.Split('|');
                if (consume_params.Length < 4)
                {
                    throw new PointException("小票有误");
                }
                // HDYJ2020ZS0901-1|0100300054240322030001|10.80|HB
                return new IntendParametersReturn()
                {
                    amt = double.Parse(consume_params[2]),
                    pos_id = consume_params[3],
                    shopCode = consume_params[0],
                    tradeTime = DateTime.Now,
                    transaction_id = consume_params[1]
                };
            }
            throw new PointException("未配置解密密钥");
        }


        public override async Task<ContractModel.ResponseModel<PointResponseModel>> PosBonus(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            IntendParametersReturn intendParametersReturn;
            try
            {
                intendParametersReturn = await intendParameters(request);
            }
            catch (PointException ex)
            {
                response.Code = 0;
                response.Message = ex.Message;
                return response;
            }

            // 扫码积分（走用户中心）
            var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new Consume.Service.ContractModel.ConsumeRequest
            {
                Amount = intendParametersReturn.amt,
                MallID = request.MallID,
                OpreateUserID = cardInfo.UID,
                UserID = cardInfo.UID,
                TradeTime = intendParametersReturn.tradeTime,
                TradeNO = intendParametersReturn.transaction_id,
                ShopCode = intendParametersReturn.shopCode,
                ShopID = intendParametersReturn.shopId,
                Channel = 4,
                IsComplate = true,
                DeviceID = intendParametersReturn.pos_id,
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
            return response;
        }
    }

    /// <summary>
    /// 华发海鼎消费积分
    /// </summary>
    public class HDHFPointService : ABSPointService
    {
        protected override async Task<IntendParametersReturn> intendParameters(PointRequest request)
        {
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,//
                Method = "GetHDHFMemberTrade",
                Args = new List<string> { request.FN }
            })).ConfigureAwait(false);
            if (result.Code != 1)
            {
                throw new PointException("二维码有误，请到服务台进行人工积分");
            }
            var resObj = JsonConvert.DeserializeObject<HDHFMemberTrade>(result.Data);
            if (resObj == null)
            {
                throw new PointException("二维码有误，请到服务台进行人工积分");
            }
            if (resObj.tradeType == "REFUND" && resObj.tradeAmount > 0)
            {
                resObj.tradeAmount = -resObj.tradeAmount;
                // 退货流程
                // throw new PointException("退货订单，不支持积分");
            }
            var customCnf = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = request.MallID,
                ConfigKey = "HD_QrCode_Desc"
            });

            var other = "";
            if (resObj.paymentItems != null && resObj.paymentItems.Count > 0)
            {
                other = resObj.paymentItems.FirstOrDefault().payTypeName;
            }

            return new IntendParametersReturn()
            {
                amt = resObj.tradeAmount,
                pos_id = resObj.posNo,
                shopCode = resObj.shopCode,
                tradeTime = resObj.tradeTime,
                transaction_id = $"{resObj.shopCode}{resObj.tradeTime.ToString("yyyyMMddHHmmss")}{resObj.tradeAmount * 100:F0}",
                scan_remark = customCnf?.Data?.ConfigValue ?? "",
                other = other
            };
        }
    }

    /// <summary>
    /// 海鼎新版本扫码积分
    /// </summary>
    public class HDNewPointService : ABSPointService
    {
        private static ThirdPartyShopCodeRepo thirdPartyShopCodeRepo => RepositoryContainer.Resolve<ThirdPartyShopCodeRepo>();

        protected override async Task<IntendParametersReturn> intendParameters(PointRequest request)
        {
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,//
                Method = "GetHDMemberTrade",
                Args = new List<string> { request.FN }
            })).ConfigureAwait(false);
            if (result.Code != 1)
            {
                throw new PointException("二维码有误，请到服务台进行人工积分");
            }
            var resObj = JsonConvert.DeserializeObject<HDTradeEntity>(result.Data);
            if (resObj.retCode != 0)
            {
                // 失败
                throw new PointException("二维码有误，请到服务台进行人工积分");
            }
            else
            {
                var shopId = 0L;
                var trade = resObj.data;
                var shop_cnf = await MallExtentionConfigService.GetMallExtentionConfigList(new MallExtentionConfigRequest { MallID = request.MallID });
                if (shop_cnf.Code != 0 && shop_cnf.Data != null)
                {
                    if (shop_cnf.Data.Any(e => e.ConfigKey == "UseThirdShopCode"))
                    {
                        trade.shopCode = trade.thirdSysShopCode;
                    }
                    if (shop_cnf.Data.Any(e => e.ConfigKey == "UseDevShopID"))
                    {
                        shopId = await thirdPartyShopCodeRepo.GetShopIDByThirdPartyCode(request.MallID, trade.shopCode);
                    }
                }

                var intend = new IntendParametersReturn()
                {
                    amt = trade.tradeAmount.StringToDouble(),
                    PromotionAmount = trade.discountAmount.StringToDouble(),
                    ReceivableAmount = trade.tradeAmount.StringToDouble(),
                    pos_id = trade.collectionTerminalNo,
                    shopCode = trade.shopCode,
                    shopId = shopId,
                    tradeTime = trade.tradeTime.StrToDateTime("yyyy-MM-dd HH:mm:ss"),
                    transaction_id = trade.ticketNumber,
                    scan_remark = "",
                    other = ""
                };

                if (trade.articleItems != null && trade.articleItems.Any())
                {
                    List<Consume.Service.ContractModel.ConsumeSku> consumeSkus = new List<Consume.Service.ContractModel.ConsumeSku>();
                    consumeSkus.AddRange(trade.articleItems.Select(r => new Consume.Service.ContractModel.ConsumeSku()
                    {
                        ShopName = r.name,
                        ShopUnitCost = r.price.ToDouble(),
                        DealWithAmount = r.amount.ToDouble(),
                        ShopNumber = r.qty.ToDouble(),
                        ShopType = r.businessCategoryName
                    }));
                    intend.ConsumeSkuList = consumeSkus;
                }
                if (trade.discountItems != null && trade.discountItems.Any())
                {
                    List<Consume.Service.ContractModel.ConsumePromotion> consumePromotions = new List<Consume.Service.ContractModel.ConsumePromotion>();
                    consumePromotions.AddRange(trade.discountItems.Select(r => new Consume.Service.ContractModel.ConsumePromotion()
                    {
                        Amount = r.amount.ToDouble(),
                        Desc = r.name
                    }));
                    intend.ConsumePromotionList = consumePromotions;
                }

                return intend;
            }
        }


        public override async Task<ContractModel.ResponseModel<PointResponseModel>> PosBonus(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            IntendParametersReturn intendParametersReturn;
            try
            {
                intendParametersReturn = await intendParameters(request);
            }
            catch (PointException ex)
            {
                response.Code = 0;
                response.Message = ex.Message;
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
                if (intendParametersReturn.tradeTime.AddDays(day) < DateTime.Now)
                {
                    response.Code = 0;
                    response.Message = "该小票已超过可积分时间了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                    return response;
                }
            }
            request.UID = cardInfo.UID;
            var consumeRequest = new ConsumeRequestV2
            {
                TotalAmount = intendParametersReturn.amt,
                PayAmount = intendParametersReturn.ReceivableAmount,
                PromotionAmount = intendParametersReturn.PromotionAmount,
                ConsumeSkuList = intendParametersReturn.ConsumeSkuList,
                ConsumePromotionList = null,
                ConsumePayList = null,
                MallID = request.MallID,
                OpreateUserID = request.UID,
                UserID = request.UID,
                TradeTime = intendParametersReturn.tradeTime,
                TradeSerialNo = intendParametersReturn.transaction_id,
                Channel = 4,
                BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos,
            };
            if (intendParametersReturn.shopId > 0)
                consumeRequest.ShopID = intendParametersReturn.shopId;
            else
                consumeRequest.ShopCode = intendParametersReturn.shopCode;
            var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(consumeRequest);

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
            return response;
        }
    }


    public class KKMPointService : ABSPointService
    {
        private ThirdPartyShopCodeRepo thirdPartyShopCodeRepo => RepositoryContainer.Resolve<ThirdPartyShopCodeRepo>();
        protected override async Task<IntendParametersReturn> intendParameters(PointRequest request)
        {
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetKKMConsumeTradeInfo",
                Args = new List<string> { request.FN,request.card?.Mobile }
            })).ConfigureAwait(false);
            if (result.Code != 1)
            {
                throw new PointException(result.Message.NullDefVal("二维码有误，请到服务台进行人工积分"));
            }
            var resObj = result.Data.Split(',');
            //0|ShopCode 1|金额 2|交易日期 3|流水号 4|POS
            if (resObj != null && resObj.Any() && resObj.Length >= 5)
            {
                var mallExtention = await MallExtentionConfigService.GetMallExtentionConfigHasCache(new MallExtentionConfigRequest()
                {
                    MallID = request.MallID,
                    ConfigKey = "smScanCode_Extention"
                });
                bool isDevShopID = false;
                var scan_remark = "";
                if (mallExtention.Code == 1 && mallExtention.Data != null)
                {
                    var smScanCode = mallExtention.Data.ConfigValue.ToJsonObject<SmScanCodeExtention>();
                    isDevShopID = smScanCode.isDevShopID;
                    scan_remark = smScanCode.customTypeName;
                }
                // 交易时间
                var tradeTime = resObj[2].StrToDateTime("yyyy-MM-dd HH:mm:ss");
                var parameter = new IntendParametersReturn()
                {
                    amt = resObj[1].ToDouble() / 100,
                    pos_id = resObj[4],
                    tradeTime = tradeTime,
                    transaction_id = resObj[3],
                    scan_remark = scan_remark
                };
                if (isDevShopID)
                {
                    // 查询Dev shopID
                    var shopID = await thirdPartyShopCodeRepo.GetShopIDByThirdPartyCode(request.MallID, resObj[0]);
                    if (shopID > 0)
                    {
                        parameter.shopId = shopID;
                    }
                }
                else
                {
                    parameter.shopCode = resObj[0];
                }
                return parameter;
            }
            throw new PointException("二维码有误，请到服务台进行人工积分");
        }
    }

    public class HDHFMemberTrade
    {
        /// <summary>
        /// pos机号
        /// </summary>
        public string posNo { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string flowNo { get; set; }
        /// <summary>
        /// 商户编号
        /// </summary>
        public string shopCode { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string shopName { get; set; }

        /// <summary>
        /// 小票流水号
        /// </summary>
        public string ticketNumber { get; set; }

        /// <summary>
        /// SALE：销售,REFUND：退货
        /// </summary>
        public string tradeType { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime tradeTime { get; set; }
        /// <summary>
        /// 交易金额
        /// </summary>
        public double tradeAmount { get; set; }
        /// <summary>
        /// 签约编号
        /// </summary>
        public string pointShopId { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public List<PaymentItemModel> paymentItems { get; set; }
    }

    public class PaymentItemModel
    {
        /// <summary>
        /// 支付方式名称 例如:现金
        /// </summary>
        public string payTypeName { get; set; }
        public string ticketPayTypeName { get; set; }
    }


    public class KcNewMemberTrade
    {
        /// <summary>
        /// 商铺代码
        /// </summary>
        public string shopCode { get; set; }

        /// <summary>
        /// 商铺uuid
        /// </summary>
        public string shopUuid { get; set; }
        /// <summary>
        /// 商铺名称
        /// </summary>
        public string shopName { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string tradeNumber { get; set; }
        /// <summary>
        /// 小票流水号
        /// </summary>
        public string ticketNumber { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime tradeTime { get; set; }

        /// <summary>
        /// 交易类型
        /// </summary>
        public string tradeType { get; set; }
        /// <summary>
        /// 交易额
        /// </summary>
        public double tradeAmount { get; set; }
        /// <summary>
        /// 优惠额
        /// </summary>
        public double discountAmount { get; set; }

        /// <summary>
        /// 交易来源
        /// </summary>
        public string tradeSource { get; set; }

        /// <summary>
        /// 交易来源编号
        /// </summary>
        public string tradeSourceNumber { get; set; }
    }
}
