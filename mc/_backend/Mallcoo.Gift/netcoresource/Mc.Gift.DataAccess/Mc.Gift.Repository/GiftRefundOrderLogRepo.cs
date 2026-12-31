using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Repository
{
    public  class GiftRefundOrderLogRepo : GiftBaseRepository_Mongo<GiftRefundOrderLog, long>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public GiftRefundOrderLogRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }
        /// <summary>
        /// 添加日志
        /// </summary>
        /// <param name="order"></param>
        /// <param name="status"></param>
        /// <param name="desc"></param>
        /// <param name="thirdLog"></param>
        /// <returns></returns>
        public async Task AddLog(GiftRefundOrder refundOrder, string desc, string thirdLog = "", long? operatorId = null, string Operator="")
        {
            await InsertAsync(new GiftRefundOrderLog
            {
                CreateTime = DateTime.Now,
                GiftID = refundOrder.GiftID,
                MallID = refundOrder.MallID,
                Mobile = refundOrder.Mobile,
                RefundID = refundOrder.ID,
                RefundNo = refundOrder.OrderNo,
               // Status = status,
                UID = refundOrder.UID,
                UserName = refundOrder.UserName,
                OperationDesc = desc,
                ThirdLog = thirdLog,
                OperatorId=operatorId==null?refundOrder.UID: operatorId,
                Operator=string.IsNullOrEmpty(Operator)? refundOrder.UserName: Operator,
            });
        }

    }
}
