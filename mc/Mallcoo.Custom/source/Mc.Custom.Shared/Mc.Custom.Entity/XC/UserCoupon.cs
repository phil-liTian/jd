using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XC
{
    /// <summary>
    /// 用户券
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserCoupon : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 项目主数据编号
        /// </summary>
        public string MainPrjID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UserId { get; set; }
        
        /// <summary>
        /// 会员卡编号
        /// </summary>
        public string CardNo { get; set; }
        
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 营销关联券ID
        /// </summary>
        public long RelatedCouponID { get; set; }

        /// <summary>
        /// 营销产品ID
        /// </summary>
        public string MarketingProductID { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }
        
        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券模板编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 券属性 1:猫酷券
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public int Verification { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperatorTime { get; set; }

        /// <summary>
        /// 核销商户名称
        /// </summary>
        public string OperatorShopName { get; set; }

        /// <summary>
        /// 核销商户ID
        /// </summary>
        public long OperatorShopID { get; set; }

        /// <summary>
        /// 商户主数据ID
        /// </summary>
        public string OperatorMainShopID { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 券状态  1已使用  5已撤销
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 发券时间 
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SendTime { get; set; }

        /// <summary>
        /// 核销人名称
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 核销商场
        /// </summary>
        public long OperatorMallID { get; set; }

        /// <summary>
        /// 核销商场
        /// </summary>
        public string OperatorMallName { get; set; }

        /// <summary>
        /// 1：已领取  2：未领取
        /// </summary>
        public int ReceiveState { get; set; }

        /// <summary>
        /// 核销业务 1:猫管家 2：后台 3：口令核销 4 系统
        /// </summary>
        public int VerificationSource { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }


        /// <summary>
        /// 撤销核销时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UseCancelTime { get; set; }

        /// <summary>
        /// 撤销核销原因描述
        /// </summary>
        public string CancelDesc { get; set; }

        /// <summary>
        ///  撤销核销人名称
        /// </summary>
        public string CancelOperatorName { get; set; }

        /// <summary>
        /// 是否已删除
        /// </summary>
        public bool IsDel { get; set; } = false;

        /// <summary>
        /// 发券业务ID
        /// </summary>
        public string ThirdPartyID { get; set; }
        /// <summary>
        /// 发券业务名称
        /// </summary>
        public string ThirdPartyName { get; set; }
        /// <summary>
        /// 发券渠道
        /// </summary>
        public int SendChannel { get; set; }
        /// <summary>
        /// 发券渠道名称
        /// </summary>
        public string SendChannelName { get; set; }
    }
}
