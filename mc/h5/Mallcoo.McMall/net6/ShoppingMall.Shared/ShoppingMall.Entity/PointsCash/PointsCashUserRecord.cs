using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.PointsCash
{
    /// <summary>
    /// 积分抵现活动用户记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PointsCashUserRecord : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {

        public PointsCashUserRecord()
        {
            Status = Status.Normal;
        }

        public PointsCashUserRecord(long mallID, long userID, long pointsCashActID, string dateStr, string orderTradeNo, List<string> orderNoList, decimal usePoints, decimal useDiscount,bool openBudget)
            :this()
        {
            MallID = mallID;
            UserID = userID;
            PointsCashActID = pointsCashActID;
            DateStr = dateStr;
            OrderTradeNo = orderTradeNo;
            OrderNoList = orderNoList;
            UsePoints = usePoints;
            UseDiscount = useDiscount;
            RemainDiscount = Convert.ToInt64(useDiscount*100);
            OpenBudget = openBudget;
        }



        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 积分抵现活动ID
        /// </summary>
        public long PointsCashActID { get; set; }

        /// <summary>
        /// 时间 年月日yyyyMMdd
        /// </summary>
        public string DateStr { get; set; }

        /// <summary>
        /// 关联交易单ID
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 关联订单ID集合
        /// </summary>
        public List<string> OrderNoList { get; set; }

        /// <summary>
        /// 当前交易积分抵现 积分
        /// </summary>
        public decimal UsePoints { get; set; }

        /// <summary>
        /// 当前交易积分抵现优惠金额
        /// </summary>
        public decimal UseDiscount { get; set; }

        /// <summary>
        /// 当前交易积分抵现优惠金额-已退优惠
        /// </summary>
        public long RemainDiscount { get; set; }

        /// <summary>
        /// 是否开启预算
        /// </summary>
        public bool OpenBudget { get;set; }


        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

      
    }
}
