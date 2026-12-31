using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service
{
    /// <summary>
    /// 获取用所属渠道
    /// </summary>
    public class GetChannelService : DistributeService<GetChannelModel, GetChannelRequest>
    {
        #region GetInstance

        private static Lazy<GetChannelService> _instance = new Lazy<GetChannelService>(() => new GetChannelService());
        public static GetChannelService GetInstance => _instance.Value;
        private GetChannelService()
        { }
        #endregion

        public override string ActionUrl { get => "/customer/channel"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "用户所属渠道"; set => throw new NotImplementedException(); }
    }
}
