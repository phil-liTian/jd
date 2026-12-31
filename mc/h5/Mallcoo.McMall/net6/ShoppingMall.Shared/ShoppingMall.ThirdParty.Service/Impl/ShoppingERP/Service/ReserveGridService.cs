using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Service
{
    public class ReserveGridService: ERPService<ReserveGridModel, ReserveGridRequest>
    {
        #region GetInstance

        private static Lazy<ReserveGridService> _instance = new Lazy<ReserveGridService>(() => new ReserveGridService());
        public static ReserveGridService GetInstance => _instance.Value;
        private ReserveGridService()
        { }
        #endregion

        private string _ActionUrl = "/Grid/ReserveGrid";
        private string _ApiName = "预定网格";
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
