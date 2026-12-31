using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Service
{
    /// <summary>
    /// 确认使用预定的网格
    /// </summary>
    public class UseGridService: ERPService<object, UseGridRequest>
    {
        #region GetInstance

        private static Lazy<UseGridService> _instance = new Lazy<UseGridService>(() => new UseGridService());
        public static UseGridService GetInstance => _instance.Value;
        private UseGridService()
        { }
        #endregion

        private string _ActionUrl = "/Grid/UseGrid";
        private string _ApiName = "确认使用预定的网格";
        public override string ActionUrl
        {
            get => _ActionUrl;
            set => _ActionUrl = value;
        }
        public override string ApiName
        {
            get => _ApiName;
            set => _ApiName = value;
        }
    }
}
