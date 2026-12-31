using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.AppStore.ClientApp.Service.ContractModel;
using Mc.AppStore.ClientApp.Service;
using System.Web.Http;

namespace Mc.AppStore.ClientApp.API.HostCore.Controllers
{
    public class MallPluginController : BaseApiController
    {

        #region 商场购买的插件是否可以使用
        /// <summary>
        /// 商场购买的插件是否可以使用
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallPluginIsGrantedResponse> IsMallPluginGranted(MallPluginIsGrantedRequest request)
        {
            return await MallPluginService.IsGranted(request);
        }
        #endregion

        #region 商场购买的插件是否可以使用【多商场】
        /// <summary>
        /// 判断商场插件是否授权使用
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallListPluginIsGrantedResponse> IsMallListPluginGranted(MallListPluginIsGrantedRequest request)
        {
            if (request == null)
            {
                return new MallListPluginIsGrantedResponse() { Code = 0, Message = "参数不能为空" };
            }
            return await MallPluginService.GrantedMallList(request);
        }

        #endregion

        #region 我的应用
        /// <summary>
        /// 我的应用
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MyPluginListResponse> GetMyPluginList(QueryMyPluginRequest request)
        {
            return await MallPluginService.GetMyPluginList(request);
        }
        #endregion

        #region 我的订单
        [HttpPost]
        public async Task<MyOrderListResponse> GetMyPluginOrderList(QueryMyPluginRequest request)
        {
            return await MallPluginService.GetMyPluginOrderList(request);
        }
        #endregion

        #region 插件详情列表(该插件被商场订购的列表)
        /// <summary>
        /// 插件详情列表(该插件被商场订购的列表)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallPluginListResponse> GetMallPluginListByID(MallPluginListRequest request)
        {
            return await MallPluginService.GetMallPluginListByID(request);
        }
        #endregion

        #region 根据商场ID与插件ID集合查询商场购买过的插件列表
        /// <summary>
        /// 根据商场ID与插件编号集合查询商场购买过的插件列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="pSerialNos">插件编号集合</param>
        /// <returns>购买过的插件集合</returns>
        [HttpPost]
        public async Task<MallPluginPurchaseResponse> GetMallPluginListByPids(MallPluginPurchaseRequest request)
        {
            return await MallPluginService.GetMallPluginListByPids(request: request);
        }
        #endregion

        #region 根据商场ID、应用ID查询详情
        /// <summary>
        /// 获取商场插件详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallPluginDetailResponse> GetMallPluginDetail(MallPluginDetailRequest request)
        {
            return await MallPluginService.GetMallPluginDetail(request: request);
        }
        #endregion
    }
}
