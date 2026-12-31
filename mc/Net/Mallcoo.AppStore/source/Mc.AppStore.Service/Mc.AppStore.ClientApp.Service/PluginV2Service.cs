using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.AppStore.MP.Repository;
using Mc.AppStore.ClientApp.Service.ContractModel;
using Mc.AppStore.Code;
using Mc.Mall.Code;
using Mc.Util;
using Mc.AppStore.Entity;

namespace Mc.AppStore.ClientApp.Service
{
    public class PluginV2Service
    {


        private static PlugInRepository pluginRespository =    MongoDB.Repository.RepositoryContainer.Resolve<PlugInRepository>();
        private static BasicConfigRepository basicConfigRepository = MongoDB.Repository.RepositoryContainer.Resolve<BasicConfigRepository>();
        private static ApplyInfoRepository applyInfoRepository = MongoDB.Repository.RepositoryContainer.Resolve<ApplyInfoRepository>();

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static async Task<BasicConfigResponse> GetBasicConfig()
        {
            var response = new BasicConfigResponse { Code = 1 };

            var list = await basicConfigRepository.GetList();
            if (list == null && list.Count <= 0)
            {
                return response;
            }
            var responseModel= Util.ModelConverter.ConvertObject<BasicConfig, BasicConfigModel>(list.FirstOrDefault());
            response.Data = responseModel;

            return response;
        }

        /// <summary>
        /// 获取插件列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<PluginListModelResponse> GetPluginV2List(PluginListModelRequest request)
        {
            var response = new PluginListModelResponse { Code = 1 };
            var configList = await basicConfigRepository.GetListAsync();

            // 全局配置
            var config = configList.FirstOrDefault();
            if (config == null || config.PluginTypeList == null || config.PluginTypeList.Count == 0)
            {
                response.Code = 0;
                response.Message = "未配置应用分类";
                return response;
            }
            List<long> ids = new List<long>();
            if (request.IsHotPlugin && config.HotPluginList != null && config.HotPluginList.Count > 0)
            {
                foreach (var item in config.HotPluginList)
                {
                    ids.Add(item.PluginID);
                }

            }

            var list = await pluginRespository.GetPluginList(request.pluginName,request.pluginTypeID, request.SubPluginTypeID, request.IsHotPlugin,ids, request.pageIndex, request.pageSize);
            var model = Util.ModelConverter.ConvertObject<List<Plugin>, List<PluginResponseModel>>(list.Item2);
            if (request.IsHotPlugin && config.HotPluginList != null && config.HotPluginList.Count > 0) {
                foreach (var item in model)
                {
                    item.Sort = config.HotPluginList.Find(t => t.PluginID == item.ID).Sort;
                }
                model = model.OrderBy(x => x.Sort).ToList();
            }
              
            response.Data = new GetPluginModel()
            {
                Count = list.Item1,
                PluginList = model
            };
            return response;
        }

    }
}
