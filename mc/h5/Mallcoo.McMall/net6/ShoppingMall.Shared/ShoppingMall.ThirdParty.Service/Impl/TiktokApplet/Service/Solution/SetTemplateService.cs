using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request.Solution;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service.Solution
{
    /// <summary>
    /// 配置开放能力
    /// </summary>
    public class SetTemplateService : TiktokAppletService<TiktokAppletBaseModel, SetTemplateRequest>
    {
        #region GetInstance

        private static Lazy<SetTemplateService> _instance = new Lazy<SetTemplateService>(() => new SetTemplateService());
        public static SetTemplateService GetInstance => _instance.Value;
        private SetTemplateService()
        { }
        #endregion

        public override string ActionUrl { get => "api/industry/v1/solution/set_template"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "配置开放能力"; set => throw new NotImplementedException(); }
    }
}
