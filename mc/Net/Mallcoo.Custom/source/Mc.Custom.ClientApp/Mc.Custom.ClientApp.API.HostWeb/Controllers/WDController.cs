using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.WanDa;
using Mc.Custom.ClientApp.Service.ContractModel.XH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class WDController : BaseController<WanDaService>
    {
        /// <summary>
        /// 电子价签商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<QueryGoodsResponse> QueryGoods(QueryGoodsRequest request)
        {
            return await WanDaService.QueryGoods(request);
        }

        /// <summary>
        /// 商户端查询当前商户的会员列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PageResponseModel<List<QueryShopMenber_UResponse>>> QueryUserByShop(QueryShopMenber_U request)
        {
            return await GetResult(baseBusiness.QueryUserByShop, request);
        }
        /// <summary>
        /// 根据会员卡号，绑定该用户成功本店会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<bool>> BindShopMenber(BindShopMenberRequest request)
        {
            return await GetResult2(baseBusiness.BindShopMenber, request);
        }
        /// <summary>
        /// 根据用户卡号，获取当前用户已授权商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<List<QueryShopMenber_SResponse>>> QueryShopByUser(BaseMallIdUIDRequest request)
        {
            return await GetResult2(baseBusiness.QueryShopByUser, request);
        }
        /// <summary>
        /// 获取当前商场配置的协议信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<WDAgreementResponse>> GetWDAgreement(BaseMallIdRequest request)
        {
            return await GetResult2(baseBusiness.GetWDAgreement, request);
        }
    }
}
