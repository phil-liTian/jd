using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service
{
    /// <summary>
    /// 获取会话密钥
    /// </summary>
    public class Jscode2sessionService : TiktokAppletService<Jscode2sessionModel, Jscode2sessionRequest>
    {
        #region GetInstance

        private static Lazy<Jscode2sessionService> _instance = new Lazy<Jscode2sessionService>(() => new Jscode2sessionService());
        public static Jscode2sessionService GetInstance => _instance.Value;
        private Jscode2sessionService()
        {
            BaseUrl = "https://developer.toutiao.com/";
        }
        #endregion
        public override string ActionUrl { get => "api/apps/v2/jscode2session"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "获取会话密钥"; set => throw new NotImplementedException(); }
    }
}
