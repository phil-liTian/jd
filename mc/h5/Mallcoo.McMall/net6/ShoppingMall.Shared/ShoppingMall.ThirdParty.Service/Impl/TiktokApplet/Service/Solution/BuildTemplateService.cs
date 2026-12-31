using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request.Solution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service.Solution
{
    /// <summary>
    /// 构建开放能力
    /// </summary>
    public class BuildTemplateService : TiktokAppletService<TiktokAppletBaseModel, BuildTemplateRequest>
    {
        #region GetInstance

        private static Lazy<BuildTemplateService> _instance = new Lazy<BuildTemplateService>(() => new BuildTemplateService());
        public static BuildTemplateService GetInstance => _instance.Value;
        private BuildTemplateService()
        { }
        #endregion
        public override string ActionUrl { get => "api/industry/v1/solution/build_template"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "构建开放能力"; set => throw new NotImplementedException(); }
    }
}
