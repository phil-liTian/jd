using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class Op_LiteAppListModel
    {
        public List<Op_LiteAppModel> Op_LiteAppList { get; set; }
        public long TotalCount { get; set; }

    }

    public class Op_LiteAppModel
    {
        public long ID { get; set; }
        /// <summary>
        /// 绑定的商场
        /// </summary>
        public List<long> MallIDs { get; set; }

        /// <summary>
        /// 授权方appid
        /// </summary>
        public string Authorizer_Appid { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
    }
}