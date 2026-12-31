using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.WineBlessAct.Response
{
    public class AcceptdBlessSModel
    {
        /// <summary>
        /// 是否达到券上限
        /// </summary>
        public bool IsLimit { get; set; }

        /// <summary>
        /// 祝福是否已被自己领取。仅当接口Code == 9306 时有用
        /// </summary>
        public bool IsMyselfAceepted { get; set; }
    }
}
