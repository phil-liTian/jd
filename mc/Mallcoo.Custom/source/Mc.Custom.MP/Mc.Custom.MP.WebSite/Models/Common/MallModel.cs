using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.Common
{
    /// <summary>
    /// 商场
    /// </summary>
    public class MallModel
    {
        /// <summary>
        /// 分组ID
        /// </summary>
        public long SubGroupID { get; set; }
        /// <summary>
        /// 分组名称
        /// </summary>
        public string SubGroupName { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long  ID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string Name { get; set; }
    }

    public class GroupModel {
        /// <summary>
        ///分组ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        ///分组名称
        /// </summary>
        public string Name { get; set; }

    }

    public class ItemModel
    {
        /// <summary>
        ///ID
        /// </summary>
        public string id { get; set; }
        /// <summary>
        ///名称
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 其他
        /// </summary>
        public List<string> periodList { get; set; }
    }
}