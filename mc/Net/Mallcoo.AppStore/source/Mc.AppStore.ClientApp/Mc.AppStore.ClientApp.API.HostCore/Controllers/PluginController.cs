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
    public class PluginController : BaseApiController
    {
        #region 查询轮播图
        /// <summary>
        /// 查询轮播图
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ScrollPictureResponse> GetScrollPicture(ScrollPictureRequest request)
        {
           return await PluginService.GetScrollPictureList(request);
        }
        #endregion

        #region 查询插件列表
        [HttpPost]
        public async Task<PluginListResponse> GetPluginList(QueryPluginRequest request)
        {
            return await PluginService.GetPluginList(request);  
        }

        /// <summary>
        /// 首页 插件列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PluginListResponse> GetPluginListV2(QueryPluginRequest request)
        {
            try
            {
                return await PluginService.GetPluginListV2(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                throw;
            }
           
        }



        #endregion

        #region 查询插件详情
        [HttpPost]
        public async Task<PluginDetailResponse> GetPlugin(QueryPluginRequest request)
        {
            return await PluginService.GetPluginDetail(request);
        }

        [HttpPost]
        public async Task<PluginDetailResponse> GetPluginV2(QueryPluginRequest request)
        {
            return await PluginService.GetPluginDetailV2(request);
        }


        #endregion

        #region 单个服务商所有的插件
        [HttpPost]
        public async Task<DeveloperPluginsResponse> GetPluginListByDeveloper(QueryDeveloperRequest request)
        {
            return await PluginService.GetPluginListByDeveloper(request);
        }
        #endregion

        #region 应用申请入驻
        public async Task<ResponseModel<bool>> ApplyEnter(ApplyEnterRequest request)
        {
            return await PluginService.ApplyEnter(request);
        }

        #endregion
    }
}
