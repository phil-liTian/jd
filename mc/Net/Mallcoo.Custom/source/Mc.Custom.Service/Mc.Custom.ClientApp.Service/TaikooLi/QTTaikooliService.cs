using Mc.ClientUser.Service.ContractModel;
using Mc.Consume.Service.ContractModel;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.HDModel;
using Mc.Custom.Code;
using Mc.Custom.Entity;
using Mc.MallCardHelper;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Services.Protocols;

namespace Mc.Custom.ClientApp.Service.TaikooLi
{
    public class QTTaikooliService
    {
        public static TradeRecordRepo tradeRecordRepo => RepositoryContainer.Resolve<TradeRecordRepo>();

        public async Task<(QueryTradeResponse queryTradeRes, TradeRecord tradeRecord)> GetPosTradeInfo(QueryTradeRequest request, long uID)
        {
            var response = new QueryTradeResponse();
            // 校验
            var existTrade = await tradeRecordRepo.GetAsync(e => e.MallID == request.MallID && e.TradeNo == request.TradeNo
                && e.Status != Enum.XC.TradeRecordStatus.Fail && e.Status != Enum.XC.TradeRecordStatus.Timeout);
            if (existTrade != null)
            {
                if (existTrade.Status == Enum.XC.TradeRecordStatus.Doing && existTrade.UID == uID)
                {
                    response.Code = -1;
                    response.Message = "积分中，我们将在3个工作日内帮您完成积分";
                    return (response, null);
                }
                else if (existTrade.Status == Enum.XC.TradeRecordStatus.Doing && existTrade.UID != uID)
                {
                    response.Code = -1;
                    response.Message = "该小票已被他人扫过";
                    return (response, null);
                }
                response.Code = -1;
                response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                return (response, null);
            }

            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetPosTrade",
                Args = new List<string> { request.TradeNo }
            })).ConfigureAwait(false);
            if (result.Code == -1 || result.Data?.IsSuccess == false)
            {
                // 失败
                response.Code = -2;
                response.Message = "获取消费信息超时，请稍后扫码重试";
                return (response, null);
            }
            if (result.Code != 1)
            {
                // 失败
                response.Code = -2;
                response.Message = "二维码有误，请到服务台进行人工积分";
                return (response, null);
            }

            TradeRecord tradeRecord = null;

            var resObj = JsonConvert.DeserializeObject<QTPosTradeEntity>(result.Data.Response);

            if (resObj.retCode == 0)
            {
                var trade = resObj.data;

                tradeRecord = new TradeRecord
                {
                    Amount = decimal.ToDouble(trade.tradeAmount),
                    ReceivableAmount = decimal.ToDouble(trade.tradeAmount),
                    BillType = request.BillType,
                    MallID = request.MallID,
                    ShopCode = trade.pointShopId,
                    ShopName = trade.shopName,
                    TradeNo = request.TradeNo,
                    TicketNumber = trade.flowNo,
                    TradeTime = trade.tradeTime.StrToDateTime("yyyy-MM-dd HH:mm:ss"),
                    UID = uID,
                    PosID = trade.posNo,
                    Status = Enum.XC.TradeRecordStatus.Doing,
                    CreateTime = DateTime.Now
                };
                //判断有效期
                var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
                {
                    MallID = request.MallID
                });
                if (consumeConfig.Code == 1)
                {
                    //判断是否在有效期内
                    var day = consumeConfig.Data.ConsumeDay;
                    var currdays = DateTime.Now.Subtract(tradeRecord.TradeTime).TotalDays;
                    if (day > 0 && currdays > day)
                    {
                        response.Code = 0;
                        response.Message = $"该笔消费已超{day}天，无法积分。";
                        return (response, tradeRecord);
                    }
                }


                var mallResponse = await Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest() { MallID = request.MallID, ShopCode = tradeRecord.ShopCode });
                if (mallResponse.Code == 1 && mallResponse.Data != null && !mallResponse.Data.IsBonusShop)
                {
                    response.Code = -1;
                    response.Message = "亲，该商户已开通自动积分功能，不支持扫码积分，若您未积分成功请持小票至客服台处理!";
                    return (response, tradeRecord);
                }

                if (trade.articleItems != null && trade.articleItems.Any())
                {
                    List<Consume.Service.ContractModel.ConsumeSku> consumeSkus = new List<Consume.Service.ContractModel.ConsumeSku>();
                    consumeSkus.AddRange(trade.articleItems.Select(r => new Consume.Service.ContractModel.ConsumeSku()
                    {
                        ShopName = r.name,
                        ShopUnitCost = decimal.ToDouble(r.price),
                        DealWithAmount = decimal.ToDouble(r.amount),
                        ShopNumber = decimal.ToDouble(r.qty),
                    }));
                    tradeRecord.ConsumeSkuList = consumeSkus;
                }
                //if (trade.paymentItems != null && trade.paymentItems.Any())
                //{
                //    List<Consume.Service.ContractModel.ConsumePay> consumePays = new List<Consume.Service.ContractModel.ConsumePay>();
                //    consumePays.AddRange(trade.paymentItems.Select(r => new Consume.Service.ContractModel.ConsumePay()
                //    {
                //        Amount = decimal.ToDouble(r.amount),
                //        PayType = 
                //    }));
                //    tradeRecord.ConsumePayList = consumePays;
                //}

                //积分预计算
                var bonusCheckRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ConsumeBonusCheckAsync(new ConsumeBonusCheckResquest()
                {
                    MallID = request.MallID,
                    Amount = tradeRecord.ReceivableAmount,
                    ConsBonusOrigin = ClientUser.Enum.ConsBonusOrigin.BigPos,
                    UserID = uID,
                    TradeSerialNo = tradeRecord.TicketNumber,
                    ShopCode = tradeRecord.ShopCode,
                    TradeTime = tradeRecord.TradeTime,
                });
                if (bonusCheckRes.Code == 1)
                {
                    tradeRecord.Bonus = bonusCheckRes.Data.Bonus;
                }

                response.Data = new QueryTradeModel
                {
                    ID = tradeRecord.ID,
                    Amount = tradeRecord.Amount,
                    Bonus = tradeRecord.Bonus,
                    ShopCode = tradeRecord.ShopCode,
                    ShopName = tradeRecord.ShopName,
                    TicketNumber = tradeRecord.TicketNumber,
                    TradeTime = tradeRecord.TradeTime,
                    CreateTime = tradeRecord.CreateTime,
                    Status = (int)tradeRecord.Status
                };
                return (response, tradeRecord);
            }
            else if (resObj.retCode == 9999)
            {
                // 失败
                response.Code = -2;
                response.Message = "二维码有误，请到服务台进行人工积分";
                response.ExceptTraceCode = "QT-POS-" + resObj.retCode;
                return (response, null);
            }
            else
            {
                // 失败
                response.Code = -2;
                response.Message = resObj.retMsg;
                response.ExceptTraceCode = "QT-POS-" + resObj.retCode;
                return (response, null);
            }
        }

        public async Task<QueryTradeResponse> DoPosTradePoint(QueryTradeRequest request, long uID)
        {
            var response = new QueryTradeResponse();
            var tradeInfoRes = await GetPosTradeInfo(request, uID);
            if (tradeInfoRes.queryTradeRes.Code != 1)
            {
                return tradeInfoRes.queryTradeRes;
            }
            // 会员信息
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = uID
            });
            if (mallcardRes.Code != 1)
            {
                response.Code = 0;
                response.Message = mallcardRes.Message;
                return response;
            }

            TradeRecord tradeRecord = null;

            //trade.tradeTime = trade.tradeTime.AddHours(8);
            tradeRecord = tradeInfoRes.tradeRecord;

            var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(new ConsumeRequestV2
            {
                TotalAmount = tradeRecord.Amount,
                PayAmount = tradeRecord.ReceivableAmount,
                PromotionAmount = tradeRecord.PromotionAmount,
                ConsumeSkuList = tradeRecord.ConsumeSkuList,
                ConsumePromotionList = null,
                ConsumePayList = null,
                MallID = tradeRecord.MallID,
                OpreateUserID = tradeRecord.UID,
                UserID = tradeRecord.UID,
                TradeTime = tradeRecord.TradeTime,
                TradeSerialNo = tradeRecord.TicketNumber,
                //TradeNO = tradeRecord.TradeNo,
                ShopCode = tradeRecord.ShopCode,
                Channel = 4,
                BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos,
                //Other = tradeimgurl//存储小票地址
            });
            tradeRecord.Status = Enum.XC.TradeRecordStatus.Success;
            tradeRecord.CreateTime = DateTime.Now;
            if (bonusRel.Code == 3 || bonusRel.Code == 8)
            {
                response.Code = -1;
                response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                return response;
            }
            else if (bonusRel.Code != 1)
            {
                tradeRecord.Status = Enum.XC.TradeRecordStatus.Fail;
                await tradeRecordRepo.FindOneAndUpdateAsync(Builders<TradeRecord>.Filter.Where(e => e.TicketNumber == tradeRecord.TicketNumber), tradeRecord, true);
                response.Code = 0;
                response.Message = bonusRel.Message;
                return response;
            }
            else if (bonusRel.Code == 7)
            {
                tradeRecord.Status = Enum.XC.TradeRecordStatus.Timeout;
                await tradeRecordRepo.FindOneAndUpdateAsync(Builders<TradeRecord>.Filter.Where(e => e.TicketNumber == tradeRecord.TicketNumber), tradeRecord, true);
                response.Code = 0;
                response.Message = bonusRel.Message;
                return response;
            }

            tradeRecord.Bonus = bonusRel.Data.Bonus;
            tradeRecord = await tradeRecordRepo.FindOneAndUpdateAsync(Builders<TradeRecord>.Filter.Where(e => e.TicketNumber == tradeRecord.TicketNumber), tradeRecord, true);
            response.Data = new QueryTradeModel
            {
                ID = tradeRecord.ID,
                Amount = tradeRecord.Amount,
                Bonus = tradeRecord.Bonus,
                ShopCode = tradeRecord.ShopCode,
                ShopName = tradeRecord.ShopName,
                TicketNumber = tradeRecord.TicketNumber,
                TradeTime = tradeRecord.TradeTime,
                CreateTime = tradeRecord.CreateTime,
                Status = (int)tradeRecord.Status
            };
            return response;

        }

        public class QTPosTradeEntity
        {
            public int retCode { get; set; }
            public string retMsg { get; set; }
            public QTPosTradeDataModel data { get; set; }

        }
        public class QTPosTradeDataModel
        {
            /// <summary>
            /// pos机号
            /// </summary>
            public string posNo { get; set; }
            /// <summary>
            /// 交易流水号	
            /// </summary>
            public string flowNo { get; set; }
            public string shopUuid { get; set; }
            /// <summary>
            /// 商铺代码
            /// </summary>
            public string shopCode { get; set; }
            public string shopName { get; set; }
            public string tradeNumber { get; set; }
            public string ticketNumber { get; set; }

            /// <summary>
            /// 交易时间	
            /// </summary>
            public string tradeTime { get; set; }
            public string tradeType { get; set; }
            /// <summary>
            /// 订单金额	
            /// </summary>
            public decimal tradeAmount { get; set; }
            /// <summary>
            /// 商品数量	
            /// </summary>
            public decimal qty { get; set; }
            public bool member { get; set; }
            public string shopField1 { get; set; }
            /// <summary>
            /// 积分系统项目ID	
            /// </summary>
            public string pointStoreId { get; set; }
            /// <summary>
            /// 积分系统门店ID	
            /// </summary>
            public string pointShopId { get; set; }
            /// <summary>
            /// 积分系统扩展字段1	
            /// </summary>
            public string pointExtend1 { get; set; }
            /// <summary>
            /// 交易商品信息	
            /// </summary>
            public List<ArticleItemModel> articleItems { get; set; }
            /// <summary>
            /// 交易付款方式明细	
            /// </summary>
            public List<PaymentItemModel> paymentItems { get; set; }
        }

        public class ArticleItemModel
        {
            /// <summary>
            /// 行号
            /// </summary>
            public int lineNo { get; set; }
            /// <summary>
            /// 商品名称
            /// </summary>
            public string name { get; set; }
            /// <summary>
            /// 数量
            /// </summary>
            public decimal qty { get; set; }
            /// <summary>
            /// 单价
            /// </summary>
            public decimal price { get; set; }
            /// <summary>
            /// 金额
            /// </summary>
            public decimal amount { get; set; }
        }
        public class PaymentItemModel
        {
            /// <summary>
            /// 行号
            /// </summary>
            public int lineNo { get; set; }
            /// <summary>
            /// 付款方式名称
            /// </summary>
            public string payTypeName { get; set; }
            public string ticketPayTypeName { get; set; }
            /// <summary>
            /// 金额
            /// </summary>
            public decimal amount { get; set; }
        }
    }
}
