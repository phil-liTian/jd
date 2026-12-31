using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Config
{
    public class UpdateMallBrokerageScaleModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

         /// <summary>
        /// 商场统一抽佣比例
        /// </summary>
        public double MallBrokerageScale { get; set; }

        #region Other
        /// <summary>
        /// 修改者
        /// </summary>
        public string Updater { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long UpdaterID { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime UpdaterTime { get; set; }
        #endregion
    }
}
