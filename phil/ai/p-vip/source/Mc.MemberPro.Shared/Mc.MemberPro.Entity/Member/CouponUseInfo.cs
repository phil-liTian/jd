using Mc.MemberPro.Enum.Member;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 券使用记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponUseInfo : BaseMallEntity
    {
        /// <summary>
        /// UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 券信息
        /// </summary>
        public List<CouponInfo> CouponList { get; set; }

        /// <summary>
        /// 优惠项标识 （叠加券11，非叠加券12）
        /// </summary>
        public string OrderRecord { get; set; }


        /// <summary>
        /// 无参构造
        /// </summary>
        public CouponUseInfo()
        {
            CreateTime = DateTime.Now;
        }
        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="couponCode"></param>
        public CouponUseInfo(long mallID, long uid,string orderNo, string orderRecord, List<CouponInfo> couponList)
        {
            MallID = mallID;
            UID = uid;
            OrderNo = orderNo;
            CreateTime = DateTime.Now;
            CouponList = couponList;
            OrderRecord = orderRecord;
        }
    }

    /// <summary>
    /// 券信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponInfo
    {
        /// <summary>
        /// 券编号=卡券模板编号RuleNo (如果是集团券 那么就是集团券模板编号)
        /// </summary>
        public string CouponCode { get; set; }

        //
        // 摘要:
        //     券投放ID
        public long PICMID { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        public long ShopID { get; set; }

        ///// <summary>
        ///// 券抵扣金额（分）
        ///// </summary>
        //public double CouponFreeAmount { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 实际使用的券模板编号
        /// </summary>
        public string UseCouponCode { get; set; }
    }

}
