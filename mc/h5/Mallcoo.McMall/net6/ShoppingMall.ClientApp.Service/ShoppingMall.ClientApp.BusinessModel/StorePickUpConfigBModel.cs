using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    public class StorePickUpConfigBModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 省ID
        /// </summary>
        public long PID { get; set; }

        public string PText { get; set; }
        /// <summary>
        /// 市ID
        /// </summary>
        public long CID { get; set; }

        public string CText { get; set; }
        /// <summary>
        /// 区ID
        /// </summary>
        public long AID { get; set; }

        public string AText { get; set; }

        public string Address { get; set; }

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
