using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model.PubModel
{
    /// <summary>
    /// LightUserMerge
    /// </summary>
    public class MQLightUserMerge
    {
        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource AppType { get; set; }
        /// <summary>
        /// APP唯一码
        /// </summary>
        public string APPUUID { get; set; }
        /// <summary>
        ///轻UID
        /// </summary>
        public string LightUID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
    }
}
