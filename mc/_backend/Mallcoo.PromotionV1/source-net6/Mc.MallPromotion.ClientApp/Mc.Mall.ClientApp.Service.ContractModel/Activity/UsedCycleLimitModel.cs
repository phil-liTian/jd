using Mc.Mall.Entity.Activity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mall.ClientApp.Service.ContractModel.Activity
{
    /// <summary>
    /// 使用的报名次数限制-周期限制
    /// </summary>
    public class UsedCycleLimitModel
    {
        /// <summary>
        /// 是否成功使用
        /// </summary>
        public bool IsUseSuccess { get; set; }
        /// <summary>
        /// 使用数据
        /// </summary>
        public List<UsedCycleLimit> UsedCycleLimits { get; set; }
        /// <summary>
        /// 失败错误描述
        /// </summary>
        public string Mess { get; set; }
    }

    /// <summary>
    /// 使用明细
    /// </summary>
    public class UsedCycleLimit
    {
        /// <summary>
        /// 限制类型【1、每日；2、每周、3、每月】
        /// </summary>
        public int LimitType { get; set; }
        /// <summary>
        /// 是否场次限制
        /// </summary>
        public bool IsSession { get; set; }
        /// <summary>
        /// 限制ID
        /// </summary>
        public long LimitID { get; set; }
        /// <summary>
        /// 使用数量
        /// </summary>
        public int UseCount { get; set; }
        /// <summary>
        /// 场次限制-去重
        /// </summary>
        public List<long> UseSessionIdList { get; set; }
        /// <summary>
        /// 场次数据
        /// </summary>
        public List<SessionLimitItemModel> SessionLimitItems { get; set; }
    }

}
