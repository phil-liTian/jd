using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class MoneyOffModel
    {
    }

    public class MoneyOffRequestModel
    {
        /// <summary>
        ///     满减类别，1|满额立减，2|满件立减
        /// </summary>
        public MoneyOffType MoneyOffType { get; set; }

        public long MallID { get; set; }
        
        /// <summary>
        ///     活动名称。
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///     是否上线： true|已上线，false|已下线
        /// </summary>
        public bool? IsOnline { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        public MoneyOffRequestModel()
        {
            PageIndex = 1;
            PageSize = 10;
        }
    }

    public class MoneyOffGetDetailRequest
    {
        public long MallID { get; set; }
        public long ID { get; set; }
    }

    public class MoneyOffOnlineRequest
    {
        public long MallID { get; set; }
        public long ID { get; set; }
    }

    public class MoneyOffOfflineRequest
    {
        public long MallID { get; set; }
        public long ID { get; set; }
    }

    public class MoneyOffDeleteRequest
    {
        public long MallID { get; set; }
        public long ID { get; set; }
    }
}
