using Mc.Incentive.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.Order
{
    /// <summary>
    /// 一键补领传出实体
    /// </summary>
    public class GetAllBySendModel
    {
        /// <summary>
        /// 卡券赠品结果集合
        /// </summary>
        public List<GetAllBySendCouponModel> GetAllBySendCouponList { get; set; }

        /// <summary>
        /// 积分赠品结果集合
        /// </summary>
        public List<GetAllBySendScoreModel> GetAllBySendScoreList { get; set; }

        /// <summary>
        /// 抽奖机会赠品结果集合
        /// </summary>
        public List<GetAllBySendLotteryModel> GetAllBySendLotteryList { get; set; }
    }
    /// <summary>
    /// 卡券赠品
    /// </summary>
    public class GetAllBySendCouponModel
    {
        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 发券记录ID
        /// </summary>
        public string SendID { get; set; }

        /// <summary>
        /// 券ID(Coupon_Ext.CardVoucherInfo._id)（发券成功时赋值）
        /// </summary>
        public long CVIID { get; set; }

        /// <summary>
        /// 发放状态
        /// </summary>
        public SendStateType SendState { get; set; }

        /// <summary>
        /// 发放描述
        /// </summary>
        public string SendMsg { get; set; }
    }

    /// <summary>
    /// 积分赠品
    /// </summary>
    public class GetAllBySendScoreModel
    {
        /// <summary>
        /// 赠品ID
        /// </summary>
        public string SendID { get; set; }

        /// <summary>
        /// 发放积分状态
        /// </summary>
        public SendStateType SendState { get; set; }

        /// <summary>
        /// 发放积分描述
        /// </summary>
        public string SendMsg { get; set; }
    }

    /// <summary>
    /// 抽奖赠品
    /// </summary>
    public class GetAllBySendLotteryModel
    {
        /// <summary>
        /// 抽奖名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 赠品ID
        /// </summary>
        public string SendID { get; set; }

        /// <summary>
        /// 发放状态
        /// </summary>
        public SendStateType SendState { get; set; }

        /// <summary>
        /// 发放描述
        /// </summary>
        public string SendMsg { get; set; }
    }

    public class GetAllBySendResponse : ResponseModel<GetAllBySendModel> { }
}
