using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.AppStore.MP.Repository;
using Mc.AppStore.ClientApp.Service.ContractModel;
using Mc.AppStore.Code;
using Mc.Mall.Code;
using Mc.AppStore.Entity;

namespace Mc.AppStore.ClientApp.Service
{
    public class MallPluginService
    {
        private static MallPluginRespository mallPluginRespository = MongoDB.Repository.RepositoryContainer.Resolve<MallPluginRespository>();

        private static PluginOrderRepository pluginOrderRepository = MongoDB.Repository.RepositoryContainer.Resolve<PluginOrderRepository>();

        private static PlugInRepository plugInRepository= MongoDB.Repository.RepositoryContainer.Resolve<PlugInRepository>();
        /// <summary>
        /// 判断商场插件是否授权使用
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MallPluginIsGrantedResponse> IsGranted(MallPluginIsGrantedRequest request)
        {
            var mallPlugin = await mallPluginRespository.GrantedMallPlugin(request.MallPluginID,request.SerialNo, request.MallID);
            if (mallPlugin != null)
            {
                var status = mallPlugin.Status;
                if(mallPlugin.Status != MallPlugInStatus.Freezed)
                {
                    // 判断插件状态
                    if (mallPlugin.StartTime > DateTime.Now)
                    {
                        status = MallPlugInStatus.NotStarted;
                    }
                    else if (mallPlugin.EndTime < DateTime.Now)
                    {
                        status = MallPlugInStatus.Expired;
                    }
                    // 更新插件状态
                    await mallPluginRespository.UpdateMallPlugInStatus(mallPlugin.ID, status);
                }
               

                return new MallPluginIsGrantedResponse
                {
                    Code = 1,
                    Data = new GrantedResponse
                    {
                        IsGranted = status == MallPlugInStatus.Normal,
                        Status = (int)status,
                        StatusDesc = status.GetDesc()
                    },
                    Message = ""
                };
            }
            return new MallPluginIsGrantedResponse
            {
                Code = 0,
                Message = "该商场未购买该插件"
            };
        }

        /// <summary>
        /// 我的插件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MyPluginListResponse> GetMyPluginList(QueryMyPluginRequest request)
        {
            var response = new MyPluginListResponse { Code = 1 };
            if (request.MallIDList == null|| request.MallIDList.Count == 0)
            {
                response.Code = 0;
                response.Message = "账户信息异常!";
                return response;
            }

            var mallPluginList = await mallPluginRespository.GetListAsync(MallPluginRespository.Filter.Where( e => e.Status != MallPlugInStatus.Delete && e.Status != MallPlugInStatus.Canceled && request.MallIDList.Contains(e.MallID)),sort
                : MallPluginRespository.Sort.Descending(e=>e.Status));
            response.Data = Util.ModelConverter.ConvertObject<List<MallPlugin>, List<MyPluginModel>>(mallPluginList);
            return response;
        }

        /// <summary>
        /// 我的订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MyOrderListResponse> GetMyPluginOrderList(QueryMyPluginRequest request)
        {
            var response = new MyOrderListResponse { Code = 1 };
            if (request.MallIDList == null || request.MallIDList.Count == 0)
            {
                response.Code = 0;
                response.Message = "账户信息异常!";
                return response;
            }

            response.Count = await pluginOrderRepository.CountAsync(e => request.MallIDList.Contains(e.MallID));
            var pluginOrderList = await pluginOrderRepository.GetListAsync(PluginOrderRepository.Filter.Where(e => request.MallIDList.Contains(e.MallID)), sort: PluginOrderRepository.Sort.Descending(e => e.CreateTime),
                limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            response.Data = Util.ModelConverter.ConvertObject<List<PluginOrder>, List<PluginOrderModel>>(pluginOrderList);
            return response;
        }


        #region 多商场
        /// <summary>
        /// 判断商场插件是否授权使用
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public static async Task<MallListPluginIsGrantedResponse> GrantedMallList(MallListPluginIsGrantedRequest request)
        {
            var result = new MallListPluginIsGrantedResponse();

            var returnList = new List<MallGrantedResponse>();

            #region 参数判断

            if (request.IsGroupMall==1 && request.GroupID>0)
            {
                var groupParam = new Mall.Service.ContractModel.GetGroupMallRequest();
                groupParam.GroupID = request.GroupID;
                var groupMallResult = await Mc.Mall.Client.APIClient.GetInstance.GetGroupMallList(groupParam);
                if (groupMallResult.Code == 1)
                {
                    if(groupMallResult.Data!=null && groupMallResult.Data.List!=null && groupMallResult.Data.List.Count>0)
                    {
                        request.MallIDList = groupMallResult.Data.List.Select(o => o.MallID).ToList();
                    }
                    else
                    {
                        result.Code = 0;
                        result.Message = "集团商场ID错误";
                        return result;
                    }
                }
                else
                {
                    result.Code = 0;
                    result.Message = "查询集团商场的";
                    return result;
                }
            }            

            #endregion

            var mallPluginList = await mallPluginRespository.GrantedMallListPlugin(pid: request.MallPluginID,
                                                                          serialNo: request.SerialNo,
                                                                        mallIDList: request.MallIDList);
            if(mallPluginList!=null && mallPluginList.Count > 0)
            {
                #region 循环拼接返回参数
                MallGrantedResponse mallGrantedResponse = null;
                foreach (var mallPlugin in mallPluginList)
                {
                    #region 修改插件状态
                    var status = mallPlugin.Status;
                    if (mallPlugin.Status != MallPlugInStatus.Freezed)
                    {
                        // 判断插件状态
                        if (mallPlugin.StartTime > DateTime.Now)
                        {
                            status = MallPlugInStatus.NotStarted;
                        }
                        else if (mallPlugin.EndTime < DateTime.Now)
                        {
                            status = MallPlugInStatus.Expired;
                        }
                        // 更新插件状态
                        await mallPluginRespository.UpdateMallPlugInStatus(mallPlugin.ID, status);
                    }
                    #endregion

                    #region 拼接参数
                    mallGrantedResponse = new MallGrantedResponse();
                    mallGrantedResponse.IsGranted = status == MallPlugInStatus.Normal;
                    mallGrantedResponse.MallID = mallPlugin.MallID;
                    mallGrantedResponse.Status = (int)status;
                    mallGrantedResponse.StatusDesc = status.GetDesc();
                    returnList.Add(mallGrantedResponse);
                    #endregion
                }
                #endregion

                result.Code = 1;
                result.Data = returnList;
                result.Message = "";

                return result;
            }
            else
            {
                #region 若找不到数据 则说明未购买插件
                result.Code = 0;
                result.Message = "传入的商场都未购买该插件";
                return result;
                #endregion
            }


        }

        #endregion

        public static async Task<MallPluginListResponse> GetMallPluginListByID(MallPluginListRequest request)
        {
            var mallPluginList = await mallPluginRespository.GetMallPluginListByID(request.PID, request.SerialNo);
            if (mallPluginList != null && mallPluginList.Count>0)
            {
				foreach (var mallPlugin in mallPluginList)
				{
                    var status = mallPlugin.Status;
                    if (mallPlugin.Status != MallPlugInStatus.Freezed)
                    {
                        // 判断插件状态
                        if (mallPlugin.StartTime > DateTime.Now)
                        {
                            status = MallPlugInStatus.NotStarted;
                            // 更新插件状态
                            await mallPluginRespository.UpdateMallPlugInStatus(mallPlugin.ID, status);
                        }
                        else if (mallPlugin.EndTime < DateTime.Now)
                        {
                            status = MallPlugInStatus.Expired;
                            // 更新插件状态
                            await mallPluginRespository.UpdateMallPlugInStatus(mallPlugin.ID, status);
                        }
                        
                    }

                }
                var mallPluginListModel = Util.ModelConverter.ConvertObject<List<MallPlugin>, List<MallPluginModel>>(mallPluginList);

                return new MallPluginListResponse
                {
                    Code = 1,
                    Data = mallPluginListModel,
                    Message = ""
                };
            }
            return new MallPluginListResponse
            {
                Code = 0,
                Message = "该插件暂无商场购买"
            };
        }

        #region 根据商场ID与插件编号集合查询商场购买过的插件列表
        /// <summary>
        /// 根据商场ID与插件编号集合查询商场购买过的插件列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="pSerialNos">插件编号集合</param>
        /// <returns></returns>
        public static async Task<MallPluginPurchaseResponse> GetMallPluginListByPids(MallPluginPurchaseRequest request)
        {
            var list = new List<MallPluginPurchaseModel>();
            var pluginList = await mallPluginRespository.GetMallPluginListByPids(mallID: request.MallID, pIDList: request.PIDList);
            if(pluginList!=null && pluginList.Count>0)
            {
                // 查询插件最新名称  可能出现慢查询 使用了ID字段的in查询
                var pluginNameList = await plugInRepository.GetListByIDList(pidList: pluginList.Select(o => o.PID).ToList());
                foreach (var item in pluginList)
                {
                    var pName = "";
                    if(pluginNameList!=null && pluginNameList.Count>0)
                    {
                        var pluginNameEn = pluginNameList.Find(o => o.ID == item.PID);
                        if(pluginNameEn!=null)
                        {
                            pName = pluginNameEn.Name;
                        }
                    }
                    list.Add(new MallPluginPurchaseModel()
                    {
                        PID = item.PID,
                        PName = string.IsNullOrEmpty(pName) ? item.PName : pName,
                        PSerialNo = item.PSerialNo,
                        Status = (int)item.Status
                    });
                }
            }
            return new MallPluginPurchaseResponse
            {
                Code=1,
                Data= list,
                Message= list.Count<1?"商场暂未购买查询插件":""
            };
        }
        #endregion

        #region 获取商场插件详情
        /// <summary>
        /// 获取商场插件详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MallPluginDetailResponse> GetMallPluginDetail(MallPluginDetailRequest request) 
        {
            var res = new MallPluginDetailResponse();
            if (request.MallID<=0 ||(!request.PID.HasValue && string.IsNullOrEmpty(request.PSerialNo))) {
                res.Code = 0;
                res.Message = "参数异常";
                return res;
            }
            
            var mallPlugin = await mallPluginRespository.GetMallPluginDetail(request.MallID, request.PID, request.PSerialNo);
            if (mallPlugin != null && mallPlugin.ID > 0)
            {
                var pluginModel = Util.ModelConverter.ConvertObject<MallPlugin, MallPluginModel>(mallPlugin);

                res.Data = pluginModel;
            }

            return res;
        }
        #endregion

    }
}
