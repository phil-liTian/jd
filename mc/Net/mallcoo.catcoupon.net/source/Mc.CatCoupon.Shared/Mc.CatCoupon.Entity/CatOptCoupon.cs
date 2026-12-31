using Mc.CatCoupon.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.CatCoupon.Entity
{
    /// <summary>
    /// 选择券数据（前端选择的券）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CatOptCoupon : IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// Guid
        /// </summary>
        public string Guid { get; set; }

        /// <summary>
        /// 商场ID(冗余)
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 选择的券集合
        /// </summary>
        public List<OptCoupon> OptCouponList { get; set; }

        /// <summary>
        /// 选择的券总数量
        /// </summary>
        public int OptCouponTotal { get; set; }

        /// <summary>
        /// 微信带参二维码唯一ID
        /// </summary>
        public string QrID { get; set; }

        /// <summary>
        /// 是否长效二维码
        /// </summary>
        public bool IsLongQRCode { get; set; }

        /// <summary>
        /// 是否是商场用户:默认是
        /// </summary>
        public bool IsSPMallUser { get; set; }

        /// <summary>
        /// 商家名称(商家用户时传递)
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商家ID(商家用户时传递)
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 微信带参二维码内容
        /// </summary>
        public string QrString { get; set; }

        /// <summary>
        /// 有效结束时间
        /// </summary>
        public DateTime EffectiveEndTime { get; set; }

        /// <summary>
        /// 券冻结状态
        /// </summary>
        public GrantStatus Status { get; set; }

        /// <summary>
        /// 是否已经发放(成功或失败都算已经发放)
        /// </summary>
        public bool IsSend { get; set; }

        /// <summary>
        /// 是否全部发放成功（true：全部成功）
        /// </summary>
        public bool? IsAllSuccess { get; set; }

        /// <summary>
        /// 使用指定用户发券
        /// </summary>
        public bool SendWithUser { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OperatTime { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string OperatName { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long Operator { get; set; }

        /// <summary>
        /// 发放备注
        /// </summary>
        public string SendRemark { get; set; }


        /// <summary>
        /// 构造函数
        /// </summary>
        public CatOptCoupon()
        {
            OptCouponList = new List<OptCoupon>();
            IsSend = false;
            SendWithUser = false;
        }

    }

    /// <summary>
    /// 选择券
    /// </summary>
    public class OptCoupon
    {
        /// <summary>
        /// 后台创建发券规则ID
        /// </summary>
        public long CatSendID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 卡券规则ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 卡券规则名称
        /// </summary>
        //public string CVRName { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        //public CardVoucherType Type { get; set; }

        /// <summary>
        /// 选择的券数量
        /// </summary>
        public int OptCount { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutID { get; set; }

        /// <summary>
        /// 有效期描述
        /// </summary>
        //public string VoucherDesc { get; set; }

    }

}
