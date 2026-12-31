using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mallcoo.LiteApp.Service.ContractModel.DTO.WxMiniApp.Model;
using Mallcoo.LiteApp.Service.ContractModel.DTO.WxMiniApp.Request;
using Mallcoo.LiteApp.Service.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.API.Service
{
    /// <summary>
    /// 微信小程序的service
    /// </summary>
    [DependencyIoc(typeof(WxMiniAppService))]
    public class WxMiniAppService
    {
        /// <summary>
        /// 小程序的仓储
        /// </summary>
        private WxMiniAppRepository wxMiniAppRepository = null;
        private WxMiniAppAuthRepository wxMiniAppAuthRepository = null;
        private BusinessMiniAppRepository businessMiniAppRepository = null;
        private HistoryRepository historyRepository = null;
        public WxMiniAppService()
        {
            wxMiniAppRepository = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppRepository>();
            wxMiniAppAuthRepository = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppAuthRepository>();
            businessMiniAppRepository = GlobalAppContext.ServiceProvider.GetRequiredService<BusinessMiniAppRepository>();
            historyRepository = GlobalAppContext.ServiceProvider.GetRequiredService<HistoryRepository>();
        }

        /// <summary>
        /// 查询已经发布的小程序项目列表(后期将废弃根据Version判断是否发布)
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<WxMiniAppModel>>> GetWxMiniAppList(long mallId, bool isPublish = false, List<long> mallIdList = null)
        {
            APIResponse<List<WxMiniAppModel>> response = new APIResponse<List<WxMiniAppModel>>();
            response.Data = new List<WxMiniAppModel>();
            var result = await wxMiniAppRepository.GetWxMiniAppList(mallId, isPublish, mallIdList);
            if (isPublish)
            {
                result = result.Where(it => it.Version != "系统中暂无此版本").ToList();
            }
            if (result != null && result.Count > 0)
            {
                result.ForEach(x =>
                {
                    WxMiniAppModel appInfo = new WxMiniAppModel();
                    appInfo.MiniId = x.ID;
                    appInfo.Name = x.Name;
                    appInfo.AppID = x.AppID;
                    appInfo.Version = string.IsNullOrEmpty(x.Version) ? "" : x.Version;
                    appInfo.IsCanJump = x.IsCanJump == true ? true : false;
                    appInfo.LiteAppType = 1;
                    response.Data.Add(appInfo);
                });
            }
            return response;
        }

        /// <summary>
        /// 获取所有的小程序列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<WxMiniApp>> GetAllWxMiniAppList()
        {
            var wxMiniApppList = await wxMiniAppRepository.GetAllWxMiniAppList();
            return wxMiniApppList;
        }

        /// <summary>
        /// 查询当前小程序的基本信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetBasicAppMessageModel>> GetBasicAppMessage(GetBasicAppMessageRequest request)
        {
            //基础参数验证
            if (request == null)
            {
                throw new McException(Code.ApiReponseCode.ParameterError);
            }

            if (string.IsNullOrEmpty(request.AppId) && request.MallId < 1)
            {
                throw new McException(Code.ApiReponseCode.ParameterError);
            }

            string appId = request.AppId;
            //如果appid是空的，通过mallid+业务来获取appid
            if (string.IsNullOrEmpty(request.AppId))
            {
                BusinessMiniApp miniappConfig = await businessMiniAppRepository.GetDefaultConfig(request.MallId, request.CommonCodeBussiness);
                WxMiniApp miniapp = null;
                if (miniappConfig != null)
                {
                    miniapp = await wxMiniAppRepository.GetAsync(miniappConfig.MiniId);
                }
                if (miniapp == null)
                {
                    //开始取第一条
                    var miniapps = await wxMiniAppRepository.GetWxMiniAppList(request.MallId, true);
                    if (miniapps == null || miniapps.Count < 1)
                    {
                        throw new McException(Code.ApiReponseCode.WxMiniAppGetWxaCodeNoBind, Code.ApiReponseCode.WxMiniAppGetWxaCodeNoBind.GetDesc());
                    }
                    miniapp = miniapps.First();
                }
                appId = miniapp.AppID;
            }

            //获取小程序信息
            var authMessage = await wxMiniAppAuthRepository.GetOpAppAuthMessage(appId);
            if (authMessage == null || authMessage.AuthorizerInfo == null)
            {
                throw new McException(Code.ApiReponseCode.DataIsNull);
            }

            return APIResponse<GetBasicAppMessageModel>.Success(new GetBasicAppMessageModel()
            {
                AppId = appId,
                HeadImg = authMessage.AuthorizerInfo.head_img,
                NickName = authMessage.AuthorizerInfo.nick_name,
                Signature = authMessage.AuthorizerInfo.signature,
                UserName = authMessage.AuthorizerInfo.user_name
            });
        }


        public async Task<APIResponse<List<MallWxMiniAppVersionModel>>> GetMallWxMiniAppVersionList(GetMallWxMiniAppVersionListRequest request)
        {
            var wxMiniApppList = await wxMiniAppRepository.GetWxMiniAppListByLastUpdateTime(true, request.StartTime, request.EndTime);
            var result =new  List<MallWxMiniAppVersionModel>();
            foreach (var item in wxMiniApppList)
            {
                var history =await historyRepository.GetLastVersionType(item.ID,Enum.MiniAppType.WxMini);
                if (history!=null) {
                    if ((request.StartTime != null && request.EndTime != null& (history.CreateTime< request.StartTime || history.CreateTime> request.EndTime))||history.AfterVersion!= item.Version)
                    {
                        continue;
                    }
                    else 
                    {
                        if (item.Malls != null && item.Malls.Count > 0)
                        {
                            result.AddRange(item.Malls.Select(mall => new MallWxMiniAppVersionModel()
                            {
                                MallID = mall.MallId,
                                Version = item.Version,
                                ReleaseTime = history.CreateTime,
                                ReleaseType = (int)history.EventType,
                                MiniAppId= item.ID,
                                AppID=item.AppID
                            }));
                        }
                        else if(item.MallID!=0)
                        {

                            result.AddRange(item.Malls.Select(mall => new MallWxMiniAppVersionModel()
                            {
                                MallID = item.MallID,
                                Version = item.Version,
                                ReleaseTime = history.CreateTime,
                                ReleaseType = (int)history.EventType,
                                MiniAppId = item.ID,
                                AppID = item.AppID
                            }));
                        }
                        
                    }
                }
            }
            return APIResponse<List<MallWxMiniAppVersionModel>>.Success(result);
        }



    }
}
