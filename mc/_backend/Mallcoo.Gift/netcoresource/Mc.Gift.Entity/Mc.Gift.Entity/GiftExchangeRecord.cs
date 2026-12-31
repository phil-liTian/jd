using Mc.Gift.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Entity
{
    /// <summary>
    /// 礼品兑换记录(已废弃)
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class GiftExchangeRecord : IAutoIncr<long>
    {
        #region 兑换记录基础信息
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 业务ID
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        ///兑换状态 1:成功 -1：失败  2：库存退还
        /// </summary>
        public OrderRecordStatus Status { get; set; }

        /// <summary>
        /// 兑换途径
        /// </summary>
        public ExchangeSource ExchangeSource { get; set; } = ExchangeSource.UserClient;

        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource DataSource { get; set; }

        /// <summary>
        /// 支付密码(暂未使用)
        /// </summary>
        public string Password { get; set; }


        /// <summary>
        /// 猫酷生成的券码
        /// </summary>
        public string MallCooVCode { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }


        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorMsg { get; set; }

        /// <summary>
        /// 兑换时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 生成的券的过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpiredTime { get; set; }
        #endregion


        /// <summary>
        /// IP
        /// </summary>
        public string IP { get; set; }
        /// <summary>
        /// IMEI
        /// </summary>
        public string IMEI { get; set; }

        /// <summary>
        /// crm生成的券码
        /// </summary>
        public string ThirdVCode { get; set; }

        /// <summary>
        /// 礼品ID
        /// </summary>
        public long GiftID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户卡id
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 用户卡号
        /// </summary>
        public string CardNo { get; set; }

       

        /// <summary>
        /// 是否是猫酷商场礼品
        /// </summary>
        public GiftType GiftType { get; set; }

        /// <summary>
        /// 礼品编号
        /// </summary>
        public string ItemNo { get; set; }

        /// <summary>
        /// 礼品名称
        /// </summary>
        public string GiftName { get; set; }

        /// <summary>
        /// 兑换数量
        /// </summary>
        public int Count { get; set; } = 1;

        /// <summary>
        /// 消耗积分
        /// </summary>
        public double Bonus { get; set; }


        #region 礼品兑换单信息
        /// <summary>
        /// 礼品兑换单单据号
        /// </summary>
        public string OrderNo { get; set; }
        #endregion


        /// <summary>
        /// 库存退还次数
        /// </summary>
        public int RefundTimes { get; set; }

        /// <summary>
        /// 券列表
        /// </summary>
        public List<CouponItem> CouponList { get; set; }

        public GiftExchangeRecord()
        {
            Status = OrderRecordStatus.ExchangeSuccess;
            DataSource = DataSource.Web;
            ExchangeSource = ExchangeSource.UserClient;
        }
    }

    

}
