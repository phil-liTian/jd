using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.WineAct.Request
{
    /// <summary>
    /// 点亮酒杯 接口入参
    /// </summary>
    public class LightenWineGlassRequest : RequestModel
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 酒局活动ID
        /// </summary>
        public long WaID { get; set; }

        /// <summary>
        /// 组局人昵称
        /// </summary>
        public string NickName { get; set; }
    }
}
