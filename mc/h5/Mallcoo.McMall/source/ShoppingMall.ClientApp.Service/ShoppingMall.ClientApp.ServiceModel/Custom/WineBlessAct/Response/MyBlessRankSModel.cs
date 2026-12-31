using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.WineBlessAct.Response
{
    public class MyBlessRankSModel : BlessRankSModel
    {
        /// <summary>
        ///是否分享官
        /// </summary>
        public bool IsDistributor { get; set; }
    }
}
