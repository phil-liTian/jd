using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.ContractModel.Activity
{
    /// <summary>
    /// 活动优惠详细
    /// </summary>
    public class InformationRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// (活动、优惠)ID
        /// </summary>
        public List<long> PromotionIDList { get; set; }
    }

    public class InformationResponse : ResponseModel<List<InformationModel>> { }
    /// <summary>
    /// 详细
    /// </summary>
    public class InformationModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 总参与名额
        /// </summary>
        public long TotalCount { get; set; }
        /// <summary>
        /// 参与名额
        /// </summary>
        public long JoinCount { get; set; }
        /// <summary>
        /// 有效剩余名额
        /// </summary>
        public long EffectCount { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public PromotionUsedForType UsedForType { get; set; }
        /// <summary>
        /// 活动是否需要报名
        /// </summary>
        public bool IsNeedSign { get; set; }
        /// <summary>
        /// 活动需支付金额
        /// </summary>
        public double PayAmount;
        /// <summary>
        /// 需支付积分
        /// </summary>
        public double DeductionBonus { get; set; }
    }

}
