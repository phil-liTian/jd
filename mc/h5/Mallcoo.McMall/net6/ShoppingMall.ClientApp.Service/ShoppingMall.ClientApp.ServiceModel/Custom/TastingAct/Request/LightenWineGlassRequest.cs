using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.TastingAct.Request
{
    /// <summary>
    /// 点亮酒杯 接口入参
    /// </summary>
    public class LightenWineGlassRequest : RequestModel
    {
        /// <summary>
        /// 品鉴会活动ID
        /// </summary>
        public string TacID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 酒局ID
        /// </summary>
        public long TaID { get; set; }

        /// <summary>
        /// 组局人昵称
        /// </summary>
        public string NickName { get; set; }
    }
}
