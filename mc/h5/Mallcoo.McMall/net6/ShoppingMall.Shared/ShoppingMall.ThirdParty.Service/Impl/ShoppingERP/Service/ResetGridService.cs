using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Service
{
    /// <summary>
    /// 网格占用释放
    /// </summary>
    public class ResetGridService : ERPService<object, UseGridRequest>
    {
        #region GetInstance

        private static Lazy<ResetGridService> _instance = new Lazy<ResetGridService>(() => new ResetGridService());
        public static ResetGridService GetInstance => _instance.Value;
        private ResetGridService()
        { }
        #endregion

        private string _ActionUrl = "/Grid/ResetGrid";
        private string _ApiName = "释放网格";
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
