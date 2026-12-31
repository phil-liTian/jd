using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.BFC
{
    public class RewardInfoModel
    {
        /// <summary>
        /// /等于0请求成功  错误码
        /// </summary>
        public string errCode { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string errMsg { get; set; }
        /// <summary>
        ///数据
        /// </summary>
        public RewardInfoData data { get; set; }
    }
    /// <summary>
    /// 数据的实体类
    /// </summary>
    public class RewardInfoData {

        /// <summary>
        /// 奖励类型(1-注册奖励，2-登录奖励，3-已领奖励)
        /// </summary>
        public string rewardType { get; set; }
    }

    /// <summary>
    /// 复游会返回实体
    /// </summary>
    public class ReceiveFYHAwardModel
    {
        /// <summary>
        /// 状态
        /// </summary>
        public int errno { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string msg { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string  Data { get; set; }
    }
    /// <summary>
    /// bfc请求复游会的默认参数
    /// </summary>
    public class FYCommonOpenCardPara
    {
        /// <summary>
        /// 来源
        /// </summary>
        public string acceptSource { get; set; }
        /// <summary>
        /// 开卡原因
        /// </summary>
        public string memo { get; set; }
        /// <summary>
        /// 是否激活
        /// </summary>
        public string isFolidayMeb { get; set; }
    }
}
