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
    public class PluginService
    {


        private static PlugInRepository pluginRespository =    MongoDB.Repository.RepositoryContainer.Resolve<PlugInRepository>();
        private static BasicConfigRepository basicConfigRepository = MongoDB.Repository.RepositoryContainer.Resolve<BasicConfigRepository>();
        private static ApplyInfoRepository applyInfoRepository = MongoDB.Repository.RepositoryContainer.Resolve<ApplyInfoRepository>();
   

        /// <summary>
        /// 获取滚屏图片
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ScrollPictureResponse> GetScrollPictureList(ScrollPictureRequest request)
        {
            var response = new ScrollPictureResponse() {
                Code = 1
            };
            var configList = await basicConfigRepository.GetListAsync();
            // 全局配置
            var config = configList.FirstOrDefault();
            if(config == null|| config.ScrollPictureList == null || config.ScrollPictureList.Count == 0)
            {
                response.Code = 0;
                response.Message = "未配置滚屏图片";
                return response;
            }
            response.Data = Util.ModelConverter.ConvertObject<List<ScrollPicture>,List<ScrollPictureModel>>(config.ScrollPictureList);
            return response;
        }


        /// <summary>
        /// 查询插件列表(基于插件类型分组)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<PluginListResponse> GetPluginList(QueryPluginRequest request)
        {
            var response = new PluginListResponse { Code = 1};
            if(!string.IsNullOrEmpty(request.PluginTypeID))
            {
                response.Data = await GetPluginListByPluginType(request.PluginTypeID);
                return response;
            }
            var configList = await basicConfigRepository.GetListAsync();

            // 全局配置
            var config = configList.FirstOrDefault();
            if (config == null || config.PluginTypeList == null || config.PluginTypeList.Count == 0)
            {
                response.Code = 0;
                response.Message = "未配置应用分类";
                return response;
            }
            var pluginTypeList = config.PluginTypeList.Select(e => e.ID).ToList() ;
            var pluginList = await pluginRespository.GetListAsync(e=>e.Status == PlugInStatus.Normal && pluginTypeList.Contains(e.PluginTypeID));

            var responseModels = new List<PluginTypeModel>();
            foreach(var pluginType in config.PluginTypeList.OrderBy(e=>e.Sort))
            {
                var responseModel = new PluginTypeModel
                {
                    PluginTypeID = pluginType.ID,
                    PluginTypeName = pluginType.Name,
                };

                // 查询应用
                var pluginList_type = pluginList.Where(e => e.PluginTypeID == pluginType.ID).OrderByDescending(e => e.Rank).Take(8).ToList();
                if (pluginList_type!=null&& pluginList_type.Count >0)
                {
                    responseModel.PluginList = Util.ModelConverter.ConvertObject<List<Plugin>, List<PluginShowModel>>(pluginList_type);
                }
                responseModels.Add(responseModel);
            }
            response.Data = responseModels;
            return response;
        }

        /// <summary>
        /// 首页分类插件----》二级分类页面
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<PluginListResponse> GetPluginListV2(QueryPluginRequest request)
        {
            var response = new PluginListResponse { Code = 1 };
            var configList = await basicConfigRepository.GetListAsync();

            // 全局配置
            var config = configList.FirstOrDefault();
            if (config == null || config.PluginTypeList == null || config.PluginTypeList.Count == 0)
            {
                response.Code = 0;
                response.Message = "未配置应用分类";
                return response;
            }
            if (string.IsNullOrEmpty(request.PluginTypeID))
            {
                #region MyRegion
                //取出一级分类
                var pluginTypeList = config.PluginTypeList.Where(x => x.ParentID == null || x.ParentID == "").OrderBy(x=>x.Sort).ToList();
                var ids = pluginTypeList.Select(x => x.ID).ToList();
                var pluginList = await pluginRespository.GetListAsync(e => e.Status == PlugInStatus.Normal && ids.Contains(e.PluginTypeID));
                response.Data = PluginAssemble(pluginTypeList, pluginList,1);
                return response;
                #endregion
            }
            else
            {
                var responseModels = new List<PluginTypeModel>();
                var  pluginTypeList = config.PluginTypeList.Where(x => x.ParentID==request.PluginTypeID).OrderBy(x => x.Sort).ToList();
                //二级分类数据
                var ids = pluginTypeList.Select(x => x.ID).ToList();
                var pluginList = await pluginRespository.GetListAsync(e => e.Status == PlugInStatus.Normal && ids.Contains(e.SubPluginTypeID));
                responseModels.AddRange(PluginAssemble(pluginTypeList, pluginList,2));
                // 一级的数据
                var pluginList2 = await pluginRespository.GetListAsync(e => e.Status == PlugInStatus.Normal && e.PluginTypeID==request.PluginTypeID && (e.SubPluginTypeID==""|| e.SubPluginTypeID==null));
                if (pluginList2 != null && pluginList2.Count > 0)
                {
                    List<PluginType> tylist = new List<PluginType>();
                    tylist.Add(new PluginType() { ID = pluginList2.FirstOrDefault().PluginTypeID, Name = pluginList2.FirstOrDefault().PluginTypeName });
                    responseModels.AddRange(PluginAssemble(tylist, pluginList2, 1));
                }
             
             
                response.Data = responseModels;
                return response;
            }
        }

        private static List<PluginTypeModel> PluginAssemble(List<PluginType> pluginTypeList,List<Plugin> pluginList,int type=1)
        {
            var responseModels = new List<PluginTypeModel>();
            foreach (var pluginType in pluginTypeList)
            {
                var responseModel = new PluginTypeModel
                {
                    PluginTypeID = pluginType.ID,
                    PluginTypeName = pluginType.Name,
                };
                List<Plugin> pluginList_type = null;

                // 查询应用
                if (type == 1)
                {
                    pluginList_type = pluginList.Where(e => e.PluginTypeID == pluginType.ID).OrderByDescending(e => e.Rank).ToList();
                }
                else
                {
                    pluginList_type = pluginList.Where(e => e.SubPluginTypeID == pluginType.ID).OrderByDescending(e => e.Rank).ToList();
                }
             
                if (pluginList_type != null && pluginList_type.Count > 0)
                {
                    responseModel.PluginList = Util.ModelConverter.ConvertObject<List<Plugin>, List<PluginShowModel>>(pluginList_type);
                       responseModels.Add(responseModel);
                }
             
            }
            return responseModels;
        }


        /// <summary>
        /// 插叙对应分类的插件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<List<PluginTypeModel>> GetPluginListByPluginType(string pluginTypeID)
        {

            var pluginList = await pluginRespository.GetListAsync(e => e.Status == PlugInStatus.Normal && pluginTypeID == e.PluginTypeID);

            var responseModels = new List<PluginTypeModel>();

            if (pluginList != null && pluginList.Count > 0)
            {
                responseModels = new List<PluginTypeModel> {
                    new PluginTypeModel {
                        PluginTypeID = pluginList.FirstOrDefault().PluginTypeID,
                        PluginTypeName = pluginList.FirstOrDefault().PluginTypeName,
                        PluginList = Util.ModelConverter.ConvertObject<List<Plugin>, List<PluginShowModel>>(pluginList)
            }
                };
            }
            return responseModels;
        }

    
        public static async Task<List<PluginTypeModel>> GetPluginListByPluginTypeV2(string pluginTypeID)
        {

            var pluginList = await pluginRespository.GetListAsync(e => e.Status == PlugInStatus.Normal && pluginTypeID == e.PluginTypeID);

            var responseModels = new List<PluginTypeModel>();

            if (pluginList != null && pluginList.Count > 0)
            {
                responseModels = new List<PluginTypeModel> {
                    new PluginTypeModel {
                        PluginTypeID = pluginList.FirstOrDefault().PluginTypeID,
                        PluginTypeName = pluginList.FirstOrDefault().PluginTypeName,
                        PluginList = Util.ModelConverter.ConvertObject<List<Plugin>, List<PluginShowModel>>(pluginList)
                      }
                };
            }
            return responseModels;
        }


        /// <summary>
        /// 查询插件详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<PluginDetailResponse> GetPluginDetail(QueryPluginRequest request)
        {
            var response = new PluginDetailResponse {
                Code =1
            };

            var plugin = await pluginRespository.GetPluginInfo(request.ID,request.SerialNo);
            if(plugin == null)
            {
                response.Code = 0;
                response.Message = "查询的插件不存在或已删除";
                return response;
            }
            response.Data = Util.ModelConverter.ConvertObject<Plugin, PluginModel>(plugin);
            return response;
        }

        /// <summary>
        /// 查询插件详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns> 
        public static async Task<PluginDetailResponse> GetPluginDetailV2(QueryPluginRequest request)
        {
            var response = new PluginDetailResponse
            {
                Code = 1
            };

            var plugin = await pluginRespository.GetPluginInfo(request.ID, request.SerialNo);
            if (plugin == null)
            {
                response.Code = 0;
                response.Message = "查询的插件不存在或已删除";
                return response;
            }
            response.Data = Util.ModelConverter.ConvertObject<Plugin, PluginModel>(plugin);
            return response;
        }



        /// <summary>
        /// 查询服务商所提供的插件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<DeveloperPluginsResponse> GetPluginListByDeveloper(QueryDeveloperRequest request)
        {
            var response = new DeveloperPluginsResponse { Code = 1 };
            if (request.PID.HasValue && request.PID.Value > 0)
            {
                var plugin = await pluginRespository.GetAsync(e => e.ID == request.PID);
                if(plugin == null)
                {
                    response.Code = 0;
                    response.Message = "参数有误";
                    return response;
                }
                request.ID = plugin.PluginDeveloper.ID;
            }

            if(request.ID.HasValue&&request.ID.Value>0)
            {
                var pluginList = await pluginRespository.GetListAsync(e=>e.Status == PlugInStatus.Normal&&e.PluginDeveloper.ID == request.ID);
                if(pluginList.Any())
                {
                    var plugin = pluginList.FirstOrDefault();
                    response.Data = new DeveloperPlugin
                    {
                        ID = plugin.PluginDeveloper.ID,
                        Email = plugin.PluginDeveloper.Email,
                        Name = plugin.PluginDeveloper.Name,
                        Phone = plugin.PluginDeveloper.Phone,
                        RealName = plugin.PluginDeveloper.RealName,
                        PluginList = Util.ModelConverter.ConvertObject<List<Plugin>, List<PluginShowModel>>(pluginList)
                    };
                }
            }

            return response;
        }

        /// <summary>
        /// 申请入驻
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<bool>> ApplyEnter(ApplyEnterRequest request)
        {
            var response = new ResponseModel<bool>
            {
                Code = 1,
                Data = true
            };
            var applyInfo = Util.ModelConverter.ConvertObject<ApplyEnterRequest, ApplyInfo>(request);
            applyInfo.ApplyTime = DateTime.Now;
            await applyInfoRepository.InsertAsync(applyInfo);
            return response;
        }
    }
}
