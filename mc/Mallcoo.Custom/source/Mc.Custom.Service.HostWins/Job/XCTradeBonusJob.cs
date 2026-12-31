using Mc.Custom.Entity;
using Mc.Custom.Enum.XC;
using Mc.Custom.MP.Repository;
using Mc.MallCardHelper;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using Quartz;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins.Job
{
    public class XCTradeBonusJob : IJob
    {

        private TradeRecordRepository tradeRecordRepository => RepositoryContainer.Resolve<TradeRecordRepository>();

        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                try
                {
                    await ExecuteAsync(context);
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
                }
            };
            ac.Invoke();
        }

        private async Task ExecuteAsync(IJobExecutionContext context)
        {
            
            // 超过3天的直接设置成失败
            await tradeRecordRepository.UpdateManyAsync(Builders<TradeRecord>.Filter.Where(e => e.Status == Enum.XC.TradeRecordStatus.Doing && e.CreateTime < DateTime.Now.AddDays(-3)),
                Builders<TradeRecord>.Update.Set(e => e.Status, TradeRecordStatus.Fail).Set(e => e.UpdateTime, DateTime.Now));
            // 待处理的交易
            var recordList = await tradeRecordRepository.GetListAsync(Builders<TradeRecord>.Filter.Where(e => e.Status == Enum.XC.TradeRecordStatus.Doing 
                && e.CreateTime < DateTime.Now && e.CreateTime > DateTime.Now.AddDays(-3)),
                sort: Builders<TradeRecord>.Sort.Ascending(e => e.Count), limit: 50);
            Mc.Util.LocalLog.GetInstance.LogInfo("XCTradeBonusJob 执行"+DateTime.Now.ToString()+" 处理数量:"+recordList.Count);
            if(recordList == null || recordList.Count == 0)
            {
                return;
            }
            
            foreach (var record in recordList)
            {
                try
                {
                    var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = record.MallID,
                        Method = (record.BillType.ToLower() == "hd" ? "GetHDMemberTrade" : "GetGAGMemberTrade"),
                        Args = new List<string> { record.TradeNo }
                    })).ConfigureAwait(false);
                    record.Remark = result.Message;
                    if (result.Code != 1)
                    {
                        // 接口调用失败 继续轮询
                        await UpdateCycleCount(record);
                        continue;
                        //// 超时特殊处理
                        //if (result.Message.Contains("第三方接口超时"))
                        //{
                        //    continue;
                        //}
                        //// 失败
                        //record.Status = Enum.XC.TradeRecordStatus.Fail;
                    }

                    if (record.BillType.ToLower() == "hd")
                    {
                        var resObj = JsonConvert.DeserializeObject<HDTradeRes>(result.Data);
                        if (resObj.retCode == -1 || resObj.retCode == -2 || resObj.retCode == -3
                            || resObj.retCode == -4 || resObj.retCode == -3001)
                        {
                            // 失败
                            record.Status = Enum.XC.TradeRecordStatus.Fail;
                        }
                        else if (resObj.retCode == 0)
                        {
                            var trade = resObj.data;
                            trade.shopCode = trade.thirdSysShopCode;
                            record.Amount = trade.tradeAmount;
                            record.ShopCode = trade.shopCode;
                            record.ShopName = trade.shopName;
                            record.TicketNumber = trade.ticketNumber;
                            record.TradeTime = trade.tradeTime;
                            record.PosID = trade.collectionTerminalNo;
                            record.Status = Enum.XC.TradeRecordStatus.Doing;
                        }
                        else
                        {
                            await UpdateCycleCount(record);
                            continue;
                        }
                    }
                    else
                    {
                        // 购阿购
                        var resObj = JsonConvert.DeserializeObject<GAGTradeRes>(result.Data);
                        if (resObj.rescode == "OPEN_SUCCESS")
                        {
                            var tradeTime = DateTime.Now;
                            DateTime.TryParseExact(resObj.saleTime, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out tradeTime);
                            record.Amount = Convert.ToDouble(resObj.amount);
                            record.ShopCode = resObj.merchantCode;
                            record.ShopName = resObj.merchantName;
                            record.TicketNumber = resObj.billserialnumber;
                            record.TradeTime = tradeTime;
                            record.PosID = resObj.deskno;
                            record.Status = Enum.XC.TradeRecordStatus.Doing;
                        }
                        else
                        {
                            record.Status = Enum.XC.TradeRecordStatus.Fail;
                        }
                    }
                    record.UpdateTime = DateTime.Now;
                    if (record.Status == TradeRecordStatus.Doing)
                    {
                        // 扫码积分（走用户中心）
                        var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new Consume.Service.ContractModel.ConsumeRequest
                        {
                            Amount = record.Amount,
                            MallID = record.MallID,
                            OpreateUserID = record.UID,
                            UserID = record.UID,
                            TradeTime = record.TradeTime,
                            TradeSerialNo = record.TicketNumber,
                            TradeNO = record.TradeNo,
                            ShopCode = record.ShopCode,
                            Channel = 4,
                            BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos
                        });
                        record.Remark = bonusRel.Message;
                        record.Status = Enum.XC.TradeRecordStatus.Success;
                        if (bonusRel.Code == 3 || bonusRel.Code == 8)
                        {
                            record.Status = TradeRecordStatus.Fail;
                            record.Remark = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                        }
                        else if (bonusRel.Code == 7)
                        {
                            record.Status = Enum.XC.TradeRecordStatus.Timeout;
                        }
                        else if (bonusRel.Code != 1)
                        {
                            record.Status = Enum.XC.TradeRecordStatus.Fail;
                            record.Remark = bonusRel.Message;
                        }
                        else
                        {
                            record.Bonus = bonusRel.Data.Bonus;
                        }
                    }

                    var AutoConsume = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
                    {
                        MallID = record.MallID,
                        ShopCode = record.ShopCode
                    });
                    if (AutoConsume.Code == 1 && AutoConsume.Data != null)
                    {
                        if (!AutoConsume.Data.IsBonusShop)
                        {
                            record.Remark = "亲，该商户已开通自动积分功能，不支持扫码积分，若您未积分成功请持小票至客服台处理";
                            record.Status = TradeRecordStatus.Fail;
                        }
                    }
                    else
                    {
                        record.Remark = $"获取商户是否自动积分异常：{AutoConsume.Message}";
                        record.Status = TradeRecordStatus.Fail;
                    }
                    await tradeRecordRepository.UpdateOneAsync(e => e.ID == record.ID, record);
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError("执行异常", ex);
                }
            }
        }

        public async Task<TradeRecord> UpdateCycleCount(TradeRecord trade) {
            return await tradeRecordRepository.FindOneAndUpdateAsync(e => e.ID == trade.ID, TradeRecordRepository.Update.Set(e=>e.UpdateTime,DateTime.Now)
                .Inc(e => e.Count, 1).Set(e => e.Remark, trade.Remark));
        }
    }



    #region 新城接口返回的数据实体模型

    public class HDTradeRes
    {
        public int retCode { get; set; }

        public string retMsg { get; set; }

        public HDTradeInfo data { get; set; }
    }


    public class HDTradeInfo
    {
        public string thirdSysShopCode { get; set; }
        /// <summary>
        /// 商铺代码
        /// </summary>
        public string shopCode { get; set; }
        /// <summary>
        /// 商铺名称
        /// </summary>
        public string shopName { get; set; }

        /// <summary>
        /// 小票流水号
        /// </summary>
        public string ticketNumber { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime tradeTime { get; set; }
        /// <summary>
        /// 交易金额
        /// </summary>
        public double tradeAmount { get; set; }
        /// <summary>
        /// 优惠额
        /// </summary>
        public double discountAmount { get; set; }

        /// <summary>
        /// pos
        /// </summary>
        public string collectionTerminalNo { get; set; }
    }



    public class GAGTradeRes
    {
        public string rescode { get; set; }
        public string resmsg { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public string amount { get; set; }
        /// <summary>
        /// posNo
        /// </summary>
        public string deskno { get; set; }
        /// <summary>
        /// 小票流水号
        /// </summary>
        public string billserialnumber { get; set; }
        /// <summary>
        /// shopcode
        /// </summary>
        public string merchantCode { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string merchantName { get; set; }
        /// <summary>
        /// 销售日期
        /// </summary>
        public string saleTime { get; set; }
    }

    #endregion 
}