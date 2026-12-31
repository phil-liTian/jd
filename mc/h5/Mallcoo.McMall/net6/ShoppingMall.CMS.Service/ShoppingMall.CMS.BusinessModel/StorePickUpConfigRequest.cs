using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class StorePickUpConfigRequest
    {
        public long ID { get; set; }

        public long GroupID { get; set; }
        

        public long MallID { get; set; }

        public long ShopID { get; set; }

        /// <summary>
        /// 省ID
        /// </summary>
        public long PID { get; set; }

        /// <summary>
        /// 市ID
        /// </summary>
        public long CID { get; set; }

        /// <summary>
        /// 区ID
        /// </summary>
        public long AID { get; set; }

        public string Address { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperateID { get; set; }
        /// <summary>
        /// 操作人姓名
        /// </summary>
        public string Operator { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        public double Longitude { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        public double Latitude { get; set; }
    }
}
