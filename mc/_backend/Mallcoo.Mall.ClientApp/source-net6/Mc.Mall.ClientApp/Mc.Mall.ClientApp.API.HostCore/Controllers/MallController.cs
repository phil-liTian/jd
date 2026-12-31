using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using System.Threading.Tasks;
using Mc.Mall.ClientApp.API.HostCore.Util;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 商场
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class MallController : BaseApiController
    {
        private readonly MallService mallService;
        private readonly MallConfigService mcService;
        private readonly ProjectConfigService pcService;
        private readonly AppInfoService aiService;
        private readonly ProjectAppService paService;
        private readonly WeixinShareAppService wxShareAppService;

        public MallController(MallService mallService, MallConfigService mcService, ProjectConfigService pcService, AppInfoService aiService, ProjectAppService paService, WeixinShareAppService wxShareAppService)
        {
            this.mallService = mallService;
            this.mcService = mcService;
            this.pcService = pcService;
            this.aiService = aiService;
            this.paService = paService;
            this.wxShareAppService = wxShareAppService;
        }

        #region 商场详情
        /// <summary>
        /// 商场详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMallResponse> Get(GetMallRequest request)
        {
            var path = Request.Path;
            GetMallResponse result = new GetMallResponse();
            //result.Data = new MallModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await mallService.Get(request.ID);
            return result;
        }
        #endregion

        #region 根据Mid获取商场名称
        /// <summary>
        /// 根据Mid获取商场名称
        /// </summary>
        /// <param name="request">Mid</param>
        /// <returns>商场名称</returns>
        [HttpPost]
        public async Task<GetMallNameResponse> GetMallNameByMid(GetMallRequest request)
        {
            GetMallNameResponse result = new GetMallNameResponse();
            result.Data = new MallNameModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var resMall = await mallService.Get(request.ID);
            if (resMall.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMall.Code;
                result.Message = resMall.Message;
                return result;
            }
            result.Data.MallName = resMall.Data.Name;
            return result;
        }
        #endregion

        #region 商场列表
        /// <summary>
        /// 根据MallID获取商场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.GetMallListResponse> GetListByMallID(Service.ContractModel.GetMallListRequest request)
        {
            Service.ContractModel.GetMallListResponse result = new Service.ContractModel.GetMallListResponse();
            result.Data = new Service.ContractModel.GetMallListModel();
            List<long> MIDList = new List<long>();
            long projectConfigID = 0;
            if (request.ProjectAPPID > 0)
            {
                //根据projectappID获取projectapp
                var resPA = await paService.GetByID(request.ProjectAPPID);
                if (resPA.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resPA.Code;
                    result.Message = resPA.Message;
                    return result;
                }
                MIDList = resPA.Data.MallIDList;
                projectConfigID = resPA.Data.ProjectConfigID;
            }
            else
            {
                //根据mid获取projecttype
                var resPC = await pcService.GetByMallID(request.MallID);
                if (resPC.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resPC.Code;
                    result.Message = resPC.Message;
                    return result;
                }

                MIDList = resPC.Data.MallIDList;
                projectConfigID = resPC.Data.ProjectConfigID;
            }

            //是否公用同一个APPID
            if (request.IsSameAPPID == 1)
            {
                var resWXMidList = await wxShareAppService.GetByMallIDList(MIDList);
                if (resWXMidList.Code == CodeEnum.Success.GetValue())
                {
                    MIDList = new List<long>();
                    if (resWXMidList.Data != null && resWXMidList.Data.Count > 0)
                    {
                        foreach (var item in resWXMidList.Data)
                        {
                            if (item != null)
                            {
                                MIDList.Add(item.MallID);
                            }
                        }
                    }
                }
            }

            //获取商场列表
            result = await mallService.GetListByMidList(MIDList);

            result.Data.ProjectConfigID = projectConfigID;

            return result;
        }

        /// <summary>
        /// 根据ProjectAPPID获取商场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.GetMallListResponse> GetListByProjectAPPID(Service.ContractModel.GetMallListRequest request)
        {
            Service.ContractModel.GetMallListResponse result = new Service.ContractModel.GetMallListResponse();
            result.Data = new Service.ContractModel.GetMallListModel();
            //根据mid获取projectAPP
            GetProjectAppRequest reqPA = new GetProjectAppRequest()
            {
                ProjectAppID = request.ProjectAPPID
            };
            var resPC = await paService.GetByID(request.ProjectAPPID);
            if (resPC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resPC.Code;
                result.Message = resPC.Message;
                return result;
            }

            //获取商场列表
            result = await mallService.GetListByMidList(resPC.Data.MallIDList);

            return result;
        }
        #endregion

        #region 获取商场是否开启口令核销功能
        /// <summary>
        /// 获取商场是否开启口令核销功能
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ClientApp.Service.ContractModel.ResponseModel<bool>> GetHasPasswordForVerify(long mallID)
        {
            var result = new ClientApp.Service.ContractModel.ResponseModel<bool>();
            result.Code = CodeEnum.Success.GetValue();
            result.Message = CodeEnum.Success.GetDesc();
            if (mallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var mallConfig = await mcService.Get(mallID);
            if (mallConfig != null)
            {
                result.Data = mallConfig.HasPasswordForVerify;
            }
            else
            {
                result.Data = false;
            }

            return result;
        }
        #endregion

        #region 根据mallid 获取appsetting（标准版和项目版）
        /// <summary>
        /// 根据商场ID获取ProjectConfigID及MallIDList
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetProjectConfigResponse> GetProjectConfig(GetProjectConfigRequest request)
        {
            GetProjectConfigResponse result = new GetProjectConfigResponse();
            if (request == null || request.MallID == 0)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = CodeEnum.Fail.GetDesc();
                return result;
            }
            result = await pcService.GetByMallID(request.MallID);
            //result = Mc.Mall.Client.APIClient.GetInstance.GetProjectConfig(request);
            return result;
        }

        /// <summary>
        /// 根据mallid 获取appsettingID（先取cache，取不到cache取库，然后存cache）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<long>> GetProjectConfigIDStandard(GetProjectConfigRequest request)
        {
            ResponseModel<long> result = new ResponseModel<long>();
            if (request == null || request.MallID == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //读取cache
            var cache = await Mc.Common.Cache.CommonCache.Instance.GetAsync(request.MallID, Common.Cache.CommonCache.CommonCacheEnum.ProjectID);
            if (cache != null)
            {
                result.Data = int.Parse(cache);
            }
            else
            {
                var res = await pcService.GetByMallID(request.MallID);
                if (res.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = res.Code;
                    result.Message = res.Message;
                    return result;
                }
                result.Data = res.Data.ProjectConfigID;
                //写入cache
                await Mc.Common.Cache.CommonCache.Instance.SetAsync(request.MallID, Common.Cache.CommonCache.CommonCacheEnum.ProjectID, result.Data.ToString());
            }

            return result;
        }

        [HttpPost]
        public string GetProjectConfigIDProject(GetProjectConfigRequest request)
        {
            string url = string.Format("Mall/GetAppType?mid={0}", request.MallID);
            return ApiClient.Invoke(url);
        }
        #endregion

        #region APP 信息
        /// <summary>
        /// 获取app信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetAppInfoResponse> GetAppInfoList(GetAppInfoRequest request)
        {
            return aiService.GetAppInfoList(request.ProjectAppID);
        }
        #endregion

        #region APP 分享
        /// <summary>
        /// APP 分享
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetProjectAppResponse> GetAppShare(GetProjectAppRequest request)
        {
            GetProjectAppResponse result = new GetProjectAppResponse();
            result = await paService.GetByID(request.ProjectAppID);
            result.Data.ShareUrl = WebConfig.Site_MP_Home + request.MallID + "/Mall/AppDown?appid=" + request.ProjectAppID;
            return result;
        }
        #endregion

        #region 获取全局配置
        /// <summary>
        /// 获取全局配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetGlobalJsonResponse> GetGlobalJson(GetGlobalJsonRequest request)
        {
            GetGlobalJsonResponse res = new GetGlobalJsonResponse();
            if (request == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var getPageJsonRequest = new Mall.Service.ContractModel.GetPageJsonRequest()
            {
                MallID = request.MallID,
                PageID = request.PageID,
                Platform = request.Platform,
                PageType = request.PageType,
                AppId = request.AppId,
                IsReturnDefault = request.IsReturnDefault
            };

            var response = await Mc.Mall.Client.APIClient.GetInstance.GetGlobalJsonAsync(getPageJsonRequest);
            if (response != null && response.Code == Code.CodeEnum.Success.GetValue())
            {
                res.Data = response.Data;
            }
            return res;
        }
        #endregion
    }
}
