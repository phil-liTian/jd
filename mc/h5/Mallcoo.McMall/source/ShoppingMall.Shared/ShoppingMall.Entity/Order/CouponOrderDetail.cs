using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 猫酷订单券码明细关联表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponOrderDetail : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 猫酷订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 猫酷订单明细ID
        /// </summary>
        public long OrderDetailID { get; set; }
        
        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutInID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 过期自动退
        /// </summary>
        public bool ExpireAutoRefund { get; set; }

        /// <summary>
        /// 随意退
        /// </summary>
        public bool AnyRefund { get; set; }

        /// <summary>
        /// 事务ID
        /// </summary>
        public string BusinessID { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 追踪ID【必填】【不可重复】
        /// </summary>
        public string TraceID { get; set; }
        
        /// <summary>
        /// 用户ID【必填】
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户姓名【选填】
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 昵称【选填】
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 会员卡号【选填】
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号码【选填】
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 券订单明细状态 （1|发放成功 2|发放失败 3|已退款）
        /// </summary>
        public CODetailStatus CODetailStatus { get; set; }

        /// <summary>
        /// 发券失败原因
        /// </summary>
        public string SendFailMsg { get; set; }

        /// <summary>
        /// 第三方子单单号
        /// </summary>
        public string ThirdItemOrderID { get; set; }

        /// <summary>
        /// 第三方核销的唯一标识，可用于撤销核销
        /// </summary>
        public string ThirdVerifyID { get; set; }

        /// <summary>
        /// 第三方核销 代表一张券码的标识
        /// </summary>
        public string CertificateID { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTIme { get; set; }

        public CouponOrderDetail()
        {
            CreateTIme = DateTime.Now;
        }
    }
}
