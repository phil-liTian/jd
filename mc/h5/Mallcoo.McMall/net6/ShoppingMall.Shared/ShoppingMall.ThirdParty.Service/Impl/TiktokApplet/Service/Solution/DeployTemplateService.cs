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
    /// 部署开放能力
    /// </summary>
    public class DeployTemplateService : TiktokAppletService<TiktokAppletBaseModel, DeployTemplateRequest>
    {
        #region GetInstance

        private static Lazy<DeployTemplateService> _instance = new Lazy<DeployTemplateService>(() => new DeployTemplateService());
        public static DeployTemplateService GetInstance => _instance.Value;
        private DeployTemplateService()
        { }
        #endregion

        public override string ActionUrl { get => "api/industry/v1/solution/deploy_template"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "部署开放能力"; set => throw new NotImplementedException(); }
    }
}
