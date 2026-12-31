using Mc.Mall.Enum;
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
        /// 核销方 1 商场核销 2 商户核销
        /// </summary>
        public int Verification { get; set; }

        /// <summary>
        /// 发券失败原因
        /// </summary>
        public string SendFailMsg { get; set; }

        /// <summary>
        /// 第三方子单单号
        /// </summary>
        public string ThirdItemOrderID { get; set; }

        /// <summary>
        /// 第三方核销的唯一标识，可用于撤销核销(三方码、抖音码)
        /// </summary>
        public string ThirdVerifyID { get; set; }

        /// <summary>
        /// 第三方核销 代表一张券码的标识(三方码)
        /// </summary>
        public string CertificateID { get; set; }


        /// <summary>
        /// 投放渠道 为0时表示 25 (历史数据问题)
        /// </summary>
        public long PutInChannelID { get; set; }


        /// <summary>
        /// 券类型 0 猫酷券  1 抖音码
        /// </summary>
        public int CoupoonCategory { get; set; }

        /// <summary>
        /// 可用时段 起始时间(抖音码)
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UseStartTime { get; set; }

        /// <summary>
        /// 可用时段 结束时间(抖音码)
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UseEndTime { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? VerifyTime { get; set; }

        /// <summary>
        /// 核销方式（仅抖音码,该字段为空说明是接口核销  laike : 来客核销）
        /// </summary>
        public string VerifyMode { get; set; }

        /// <summary>
        /// 核销商户ID
        /// </summary>
        public long VerifyShopID { get; set; }

        /// <summary>
        /// 核销商户
        /// </summary>
        public string VerifyShopName { get; set; }

        /// <summary>
        /// 核销人
        /// </summary>

        public string VerifyUser { get; set; }

        /// <summary>
        /// 撤销核销时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CancelTime { get; set; }


        /// <summary>
        /// 撤销状态 1 同步失败 默认0 
        /// </summary>
        public int CancelSyncStatus { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTIme { get; set; }


        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 更新者ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新者姓名
        /// </summary>
        public string Updator { get; set; }


        /// <summary>
        /// 创建时间(新用于日志)
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        public CouponOrderDetail()
        {
            CreateTIme = DateTime.Now;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
