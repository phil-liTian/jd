using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.AppStore.MP.WebSite.Util.Model
{
    public class PluginModel
    {

        /// <summary>
        ///开始日期
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        ///结束日期
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 合同编号
        /// </summary>
        public string ContractNo { get; set; }

        /// <summary>
        /// 是否试用
        /// </summary>
        public bool IsFree { get; set; }
        
        /// <summary>
        /// 是否系统应用
        /// </summary>
        public bool IsSys { get; set; }

        /// <summary>
        /// 订单备注
        /// </summary>
        public string Remark { get; set; }
    }
}