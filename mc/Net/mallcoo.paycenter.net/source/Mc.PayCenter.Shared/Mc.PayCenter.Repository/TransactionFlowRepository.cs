using Dapper;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using System.Text;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(TransactionFlowRepository))]
    public class TransactionFlowRepository
    {
        public async Task<Tuple<List<InOutTradeFlow>, long, decimal, decimal>> GetListAsync(long mallId, int payTarget,
            TradeType tradeType, string channel, DateTime startTime, DateTime endTime, int pageIndex, int pageSize, bool queryAmount)
        {
            var whereSql = new StringBuilder(" where  1=1 ");
            var paramers = new DynamicParameters();
            paramers.Add("@MallId", mallId);
            if (payTarget != 0)
            {
                whereSql.Append(" And PayTarget=@PayTarget ");
                paramers.Add("@PayTarget", payTarget);
            }
            if (tradeType != TradeType.All)
            {
                whereSql.Append(" And TradeType=@TradeType ");
                paramers.Add("@TradeType", (int)tradeType);
            }
            if (!string.IsNullOrEmpty(channel) && channel != "0")
            {
                whereSql.Append(" And  FIND_IN_SET(PayChannel,@Channel) ");
                paramers.Add("@Channel", channel);
            }
            var table = @"(SELECT `tradeflow`.`TransactionId` AS `TransactionId`,
CAST(`tradeflow`.`PayChannel` AS CHAR CHARSET utf8) AS `PayChannel`,`tradeflow`.`PayOrderId` AS `OrderNo`,
`tradeflow`.`PayTarget` AS `PayTarget`,`tradeflow`.`SellerId` AS `SellerId`,`tradeflow`.`Buyer` AS `Buyer`,`tradeflow`.`TradeTime` AS `TradeTime`,
1 AS `TradeType`,
`tradeflow`.`Amount` AS `Amount`,`tradeflow`.`MallId` AS `MallId`
FROM `tradeflow`  WHERE mallid=@MallId And TradeTime Between @StartTime And @EndTime 
UNION 
 SELECT `refundflow`.`TransactionId` AS `TransactionId`,CAST(`refundflow`.`PayChannel` AS CHAR CHARSET utf8) AS `PayChannel`,
 `refundflow`.`RefundOrderId` AS `OrderNo`,`refundflow`.`PayTarget` AS `PayTarget`,`refundflow`.`Buyer` AS `SellerId`,`refundflow`.`SellerId` AS `Buyer`,
 `refundflow`.`RefundTime` AS `TradeTime`,2 AS `TradeType`,`refundflow`.`ReplyAmount` AS `Amount`,`refundflow`.`MallId` AS `MallId` FROM `refundflow`  
  WHERE mallid=@MallId  And RefundTime Between @StartTime And @EndTime
 UNION
 SELECT `manualrefundflow`.`RefundTransactionId` AS `TransactionId`,`manualrefundflow`.`Channel` AS `PayChannel`,`manualrefundflow`.`Id` AS `OrderNo`,
 `manualrefundflow`.`AppId` AS `PayTarget`,`manualrefundflow`.`RefundSeller` AS `SellerId`,`manualrefundflow`.`Buyer` AS `Buyer`,`manualrefundflow`.`RefundTime` AS `TradeTime`,
 2 AS `TradeType`,`manualrefundflow`.`RefundAmount` AS `Amount`,`manualrefundflow`.`MallId` AS `MallId`
 FROM `manualrefundflow`  WHERE mallid=@MallId And RefundTime Between @StartTime And @EndTime    ) as t  ";
            //whereSql.Append(" And TradeTime Between @StartTime And @EndTime ");
            var orderBySql = " ORDER BY `TradeTime` DESC ";
            paramers.Add("@StartTime", startTime);
            paramers.Add("@EndTime", endTime);
            paramers.Add("@PageSize", pageSize);
            paramers.Add("@LimitCount", (pageIndex - 1) * pageSize);
            var sql = "select  * from " + table + whereSql + orderBySql + " limit @LimitCount,@PageSize";
            var countSql = "select Count(*) from " + table + whereSql;



            using (var context = new BaseRepository.EntityFramework.PayCenterConnection())
            {
                //列表
                var list = await context.Query<InOutTradeFlow>(sql, paramers);

                //总条数
                var totalCount = (await context.Query<long>(countSql, paramers)).ToList().FirstOrDefault();
                decimal incomeAmount = 0;
                decimal paymentAmount = 0;
                ////只有点击查询或页面载入时需要计算金额
                if (queryAmount)
                {
                    var sumString = "select sum(Amount) SumAmount , TradeType from  " + table + whereSql +
                                    " group by TradeType";
                    var mallAmounts = await context.Query<MallAmount>(sumString, paramers);
                    //收入金额
                    incomeAmount = (mallAmounts.FirstOrDefault(a => a.TradeType == TradeType.Income)?.SumAmount).GetValueOrDefault();
                    //支出金额
                    paymentAmount = (mallAmounts.FirstOrDefault(a => a.TradeType == TradeType.Payment)?.SumAmount).GetValueOrDefault();
                }
                var res = new Tuple<List<InOutTradeFlow>, long, decimal, decimal>(list, totalCount, incomeAmount, paymentAmount);
                return res;
            }
        }

        class MallAmount
        {
            public decimal SumAmount { get; set; }
            public TradeType TradeType { get; set; }
        }
    }
}
