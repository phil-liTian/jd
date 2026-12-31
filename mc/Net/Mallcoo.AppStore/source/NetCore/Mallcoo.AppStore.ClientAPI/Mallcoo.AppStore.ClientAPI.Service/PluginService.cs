using System;
using System.Collections.Generic;
using System.Text;
using Mallcoo.AppStore.ClientAPI.Repository;
using Mallcoo.AppStore.ClientAPI.ContractModel.DTO.API.V1.Param;
using System.Threading.Tasks;
using Mallcoo.AppStore.ClientAPI.ContractModel;
using Mallcoo.AppStore.ClientAPI.ContractModel.DTO.API.V1.Model;
using Mallcoo.AppStore.ClientAPI.Code;
using Mallcoo.AppStore.ClientAPI.Util;
using Mallcoo.AppStore.Entity;
using System.Linq;
using System.Web;

namespace Mallcoo.AppStore.ClientAPI.Service
{
	/// <summary>
	/// 插件
	/// </summary>
	public class PluginService
	{
		private readonly BasicConfigRepository _basicConfigRepository;
        private readonly PluginRepository _pluginRepository;

        public PluginService(BasicConfigRepository basicConfigRepository, PluginRepository pluginRepository) {
			_basicConfigRepository = basicConfigRepository;
            _pluginRepository = pluginRepository;


        }

        /// <summary>
        /// 获取轮播图列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public  async Task<APIResponse<List<ScrollPictureModel>>> GetScrollPictureList()
        {
            var configList = await _basicConfigRepository.GetListAsync();
            // 全局配置
            var config = configList.FirstOrDefault();
            if (config == null || config.ScrollPictureList == null || config.ScrollPictureList.Count == 0)
            {
                return ResponseBuilder.Create<List<ScrollPictureModel>>(ClientCode.DataIsNull, ClientCode.DataIsNull.Description());
            }
            var model = EmitMapperHelpper.ConvertObject< List<ScrollPicture>, List<ScrollPictureModel>>(config.ScrollPictureList);
            return ResponseBuilder.Success(model);
        }

        /// <summary>
        /// 获取一级、二级分类列表
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<List<PluginTypeModel>>> GetPluginTypeList()
        {
            var configList = await _basicConfigRepository.GetListAsync();
            // 全局配置
            var config = configList.FirstOrDefault();
            if (config == null || config.PluginTypeList == null || config.PluginTypeList.Count == 0)
            {
                return ResponseBuilder.Create<List<PluginTypeModel>>(ClientCode.DataIsNull, ClientCode.DataIsNull.Description());
            }
            var model = EmitMapperHelpper.ConvertObject<List<PluginType>, List<PluginTypeModel>>(config.PluginTypeList);
            return ResponseBuilder.Success(model);
        }

        /// <summary>
        /// 获取插件列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public  async Task<APIResponse<List<PluginModel>>> GetPluginList(PluginListModelParam request)
        {
            var configList = await _basicConfigRepository.GetListAsync();
            // 全局配置
            var config = configList.FirstOrDefault();
            List<long> ids =new List<long>();
            if (request.IsHotPlugin && config.HotPluginList != null && config.HotPluginList.Count>0) {

                foreach (var item in config.HotPluginList)
                {
                    ids.Add(item.PluginID);
                }
          
            }
            var list = await _pluginRepository.GetPluginList(request.pluginTypeID, request.SubPluginTypeID, request.IsHotPlugin, ids, request.pageIndex, request.pageSize);
            var model = EmitMapperHelpper.ConvertObject<List<Plugin>, List<PluginModel>>(list);
            if (request.IsHotPlugin && config.HotPluginList != null && config.HotPluginList.Count > 0) 
            {
                foreach (var item in model)
                {
                    item.Sort = config.HotPluginList.Find(t=>t.PluginID == item.ID).Sort;
                }
                model = model.OrderBy(x => x.Sort).ToList();
            }

            //猫酷小程序需要包一层中间页地址
            foreach (var item in model) 
            {
                if (item.AppletType == AppletType.MallCooApplet && !string.IsNullOrEmpty(item.AppletsUrl))
                {
                    item.AppletsUrl = "pages/index/index?q=" + HttpUtility.UrlEncode(item.AppletsUrl);
                }
            }

            return ResponseBuilder.Success(model);

        }

        /// <summary>
        /// 获取插件详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<PluginModel>> GetPluginDetial(PluginDetailParam request)
        {

            var plugin = await _pluginRepository.GetPluginInfo(request.ID, request.SerialNo);
            if (plugin == null) {
                return ResponseBuilder.Create<PluginModel>(ClientCode.DataIsNull, "查询的插件不存在或已删除");
            }

            var model = EmitMapperHelpper.ConvertObject<Plugin, PluginModel>(plugin);
            if (model.AppletType == AppletType.MallCooApplet && !string.IsNullOrEmpty(model.AppletsUrl)) 
            {
                model.AppletsUrl = "pages/index/index?q=" + HttpUtility.UrlEncode(model.AppletsUrl);
            }

            return ResponseBuilder.Success(model);

        }



    }
}
