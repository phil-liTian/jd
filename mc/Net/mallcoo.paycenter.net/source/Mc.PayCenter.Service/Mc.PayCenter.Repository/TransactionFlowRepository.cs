using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Mc.PayCenter.BaseRepository.EntityFramework;
using Mc.PayCenter.Data.MySqlRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(ITransactionFlowRepository))]
    public class TransactionFlowRepository: ITransactionFlowRepository
    {
        public async Task<List<InOutTradeFlow>> GetListAsync(long mallId,int payTarget,
            TradeType tradeType,string channel,DateTime startTime,DateTime endTime)
        {
            var whereSql = new StringBuilder(" where 1=1  ");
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
FROM `tradeflow`  WHERE mallid=@MallId  And TradeTime Between @StartTime And @EndTime
UNION
 SELECT `refundflow`.`TransactionId` AS `TransactionId`,CAST(`refundflow`.`PayChannel` AS CHAR CHARSET utf8) AS `PayChannel`,
 `refundflow`.`RefundOrderId` AS `OrderNo`,`refundflow`.`PayTarget` AS `PayTarget`,`refundflow`.`Buyer` AS `SellerId`,`refundflow`.`SellerId` AS `Buyer`,
 `refundflow`.`RefundTime` AS `TradeTime`,2 AS `TradeType`,`refundflow`.`ReplyAmount` AS `Amount`,`refundflow`.`MallId` AS `MallId`
FROM `refundflow`  WHERE mallid=@MallId  And RefundTime Between @StartTime And @EndTime
 UNION 
 SELECT `manualrefundflow`.`RefundTransactionId` AS `TransactionId`,`manualrefundflow`.`Channel` AS `PayChannel`,`manualrefundflow`.`Id` AS `OrderNo`,
 `manualrefundflow`.`AppId` AS `PayTarget`,`manualrefundflow`.`RefundSeller` AS `SellerId`,`manualrefundflow`.`Buyer` AS `Buyer`,`manualrefundflow`.`RefundTime` AS `TradeTime`,
 2 AS `TradeType`,`manualrefundflow`.`RefundAmount` AS `Amount`,`manualrefundflow`.`MallId` AS `MallId`
FROM `manualrefundflow`  WHERE mallid=@MallId  And RefundTime Between @StartTime And @EndTime ) as t ";
            paramers.Add("@StartTime", startTime);
            paramers.Add("@EndTime", endTime);

            var orderBySql = " ORDER BY `TradeTime` DESC ";

            var sql = "select  * from " + table + whereSql + orderBySql;
            //var whereSql = new StringBuilder(" where MallId=@MallId");
            //var paramers = new DynamicParameters();
            //paramers.Add("@MallId",mallId);
            //if (payTarget != 0)
            //{
            //    whereSql.Append(" And PayTarget=@PayTarget ") ;
            //    paramers.Add("@PayTarget",payTarget);
            //}
            //if (tradeType != TradeType.All)
            //{
            //    whereSql.Append(" And TradeType=@TradeType ");
            //    paramers.Add("@TradeType", (int)tradeType);
            //}
            //if (channel!="-1")
            //{
            //    whereSql.Append(" And int PayChannel  ");
            //    whereSql.Append(channel);
            //}
            //whereSql.Append(" And TradeTime Between @StartTime And @EndTime ");
            //paramers.Add("@StartTime", startTime);
            //paramers.Add("@EndTime", endTime);
            //var sql = "select  * from InOutTradeFlow"+whereSql;

            using (var context = new PayCenterConnection())
            {
                //列表
                return await context.Query<InOutTradeFlow>(sql,paramers);
            }
        }

        class MallAmount
        {
            public decimal SumAmount { get; set; }
            public TradeType TradeType { get; set; }
        }
    }
}
