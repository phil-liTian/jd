using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Group
{
    public class GroupImportProductRecordRequest : PageBase
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        public long ChannelID { get; set; }

        /// <summary>
        /// 导入状态
        /// </summary>
        public int ImportStatus { get; set; }

        public DateTime ImportTimeStart { get; set; }


        public DateTime ImportTimeEnd { get; set; }

    }
}
