using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.Client
{
    /// <summary>
    /// 接口路径
    /// </summary>
    internal class APIUrl
    {
        /// <summary>
        /// 领取单份积分
        /// </summary>
        internal const string GetScoreOne = "Order/GetScoreOne";

        /// <summary>
        /// 领取单条抽奖机会
        /// </summary>
        internal const string GetLotteryOne = "Order/GetLotteryOne";

        /// <summary>
        /// 领取单张券
        /// </summary>
        internal const string GetCouponOne = "Order/GetCouponOne";

        /// <summary>
        /// 全部领取（一键补领/后台服务发送全部）
        /// </summary>
        internal const string GetAllBySend = "Order/GetAllBySend";

        /// <summary>
        /// 上传消费单及对应关系保存（表示已参与满赠）
        /// </summary>
        internal const string SaveForRelation = "Consume/SaveForRelation";

        /// <summary>
        /// 查询消费单是否在线上、线下已参与满赠
        /// </summary>
        internal const string GetForRelation = "Consume/GetForRelation";

        /// <summary>
        /// 获取满赠规则列表，支持分页
        /// </summary>
        internal const string GetRuleInfoList = "IncentiveRule/V1/GetRuleInfoList";

        /// <summary>
        /// 单次发放用户额外参与机会
        /// </summary>
        internal const string SendChance = "ExtraChance/V1/SendChance";

        /// <summary>
        /// 批量发放用户额外参与机会
        /// </summary>
        internal const string SendChanceBatch = "ExtraChance/V1/SendChanceBatch";

        /// <summary>
        /// 获取满赠活动列表，支持分页
        /// </summary>
        internal const string GetIncentiveInfoList = "IncentiveInfo/V1/GetList";

        /// <summary>
        /// 根据ID满赠基本信息展示
        /// </summary>
        internal const string GetIncentiveBaseInfoByID = "IncentiveInfo/V1/GetIncentiveBaseInfoByID";
        
        /// <summary>
        /// 获取满足满赠活动条件的消费数据（聚合计算值）
        /// </summary>
        internal const string GetMeetConditionByIBRID = "IncentiveInfo/V1/GetMeetConditionByIBRID";
        
        /// <summary>
        /// 获取该满赠对应的活动规则列表（分页展示）
        /// </summary>
        internal const string GetIARListByIBRID = "IncentiveInfo/V1/GetIARListByIBRID";
        
        /// <summary>
        /// 满赠详情页-立即参与的要求验证
        /// </summary>
        internal const string ConfirmCheck = "Order/ConfirmCheck";
        
        /// <summary>
        /// 满赠详细规则信息（包括具体奖品信息）（满赠确定领取页面）
        /// </summary>
        internal const string GetIARInfoByID = "Order/GetIARInfoByID";
        
        /// <summary>
        /// 满赠领取页的小票列表（分页）
        /// </summary>
        internal const string GetCBHByPage = "Order/GetCBHByPage";
        
        /// <summary>
        /// 满赠提交订单
        /// </summary>
        internal const string SubmitOrder = "Order/SubmitOrder";
    }
}
