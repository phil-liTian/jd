using Mc.MPUserIdentity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Core
{
    /// <summary>
    /// 字典
    /// </summary>
    public static class DataDict
    {
        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<Status, string> StatusDict = new Dictionary<Status, string>()
        {
            {Status.Normal, "正常"},
            {Status.Freezed,"冻结"},
            //{Status.Expired,"过期"},
            {Status.Deleted,"删除"}
        };
    }
}