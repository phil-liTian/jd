using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.API.Service
{
    /// <summary>
    /// 业务和小程序的关系
    /// </summary>
    [DependencyIoc(typeof(BusinessMiniAppService))]
    public class BusinessMiniAppService
    {
        private BusinessMiniAppRepository businessMiniAppRepository;
        private WxMiniAppRepository wxMiniAppRepository;

        public BusinessMiniAppService()
        {
            businessMiniAppRepository = GlobalAppContext.ServiceProvider.GetRequiredService<BusinessMiniAppRepository>();
            wxMiniAppRepository = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppRepository>();
        }


        /// <summary>
        /// 更新业务和小程序的默认关系
        /// </summary>
        /// <param name="businessMiniApp"></param>
        public async Task<APIResponse<SetBusinessDefaultAppModel>> SetBusinessDefaultApp(SetBusinessDefaultAppRequest request)
        {
            APIResponse<SetBusinessDefaultAppModel> result = new APIResponse<SetBusinessDefaultAppModel>()
            {
                Code = Code.ApiReponseCode.Success,
                Data = new SetBusinessDefaultAppModel()
            };

            if (request.MallId < 1 || (request.UseEnvironmentType == Enum.UseEnvironmentType.MiniApp && request.MiniId < 1))
            {
                result.Code = Code.ApiReponseCode.ParameterError;
                return result;
            }

            BusinessMiniApp miniapp = new BusinessMiniApp()
            {
                MiniId = request.MiniId,
                CommonCodeBussiness = request.CommonCodeBussiness,
                UseEnvironmentType = request.UseEnvironmentType,
                MallId = request.MallId,
                Updator = request.Updator
            };
            await businessMiniAppRepository.SetBusinessDefaultApp(miniapp);
            return result;
        }

        /// <summary>
        /// 更新业务和小程序的默认关系
        /// </summary>
        /// <param name="businessMiniApp"></param>
        public async Task<APIResponse<GetBusinessDefaultAppModel>> GetBusinessDefaultApp(GetBusinessDefaultAppRequest request)
        {
            APIResponse<GetBusinessDefaultAppModel> result = new APIResponse<GetBusinessDefaultAppModel>()
            {
                Code = Code.ApiReponseCode.Success,
                Data = new GetBusinessDefaultAppModel()
            };

            if (request.MallId < 1 || request.CommonCodeBussiness == Enum.CommonCodeBussiness.None)
            {
                result.Code = Code.ApiReponseCode.ParameterError;
                return result;
            }

            BusinessMiniApp miniappConfig = await businessMiniAppRepository.GetDefaultConfig(request.MallId, request.CommonCodeBussiness);
            if (miniappConfig == null)
            {
                throw new McException(ApiReponseCode.BusinessAppNotSet);
            }

            if (miniappConfig.UseEnvironmentType == Enum.UseEnvironmentType.MiniApp)
            {
                WxMiniApp miniapp = await wxMiniAppRepository.GetAsync(miniappConfig.MiniId);
                //如果没有小程序，这边也报错，不在默认取值了
                if (miniappConfig == null)
                {
                    throw new McException(ApiReponseCode.GetLiteAppFail);
                }
                result.Data.AppId = miniapp.AppID;
                result.Data.MiniId = miniapp.ID;
                result.Data.Name = miniapp.Name;
            }
            result.Data.UseEnvironmentType = miniappConfig.UseEnvironmentType;
            return result;
        }

        /// <summary>
        /// 得到平台通用码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetCommonCodeModel>> GetCommonCode(GetCommonCodeRequest request)
        {
            APIResponse<GetCommonCodeModel> result = new APIResponse<GetCommonCodeModel>()
            {
                Code = Code.ApiReponseCode.Success,
                Data = new GetCommonCodeModel()
                {
                    GetCommonCodeUrlResponseModels = new List<GetCommonCodeUrlResponseModel>()
                }
            };

            if (request.MallId < 1 || request.CommonCodeBussiness == Enum.CommonCodeBussiness.None || request.GetCommonCodeUrlEntities == null)
            {
                result.Code = Code.ApiReponseCode.ParameterError;
                return result;
            }
            var config = await businessMiniAppRepository.GetDefaultConfig(request.MallId, request.CommonCodeBussiness);

            //拿标记ID
            long signId;
            if (config == null)
            {
                throw new McException(ApiReponseCode.BusinessAppNotSet);
            }

            if (config.UseEnvironmentType == Enum.UseEnvironmentType.MiniApp)
            {
                signId = config.MiniId;
                //生成Url规则 m.mallcoo.cn/a/code/108/tuan/10008/tuan/detail?tid=1111989
                foreach (var item in request.GetCommonCodeUrlEntities)
                {
                    string commonUrl = item.Url?.Replace($"{GlobalConfigContainerUtil.Instance().FirstDomain}/a/", $"{GlobalConfigContainerUtil.Instance().FirstDomain}/a/code/" + signId + "/");
                    commonUrl = commonUrl?.Replace($"{GlobalConfigContainerUtil.Instance().FirstDomain}/v/", $"{GlobalConfigContainerUtil.Instance().FirstDomain}/a/code/" + signId + "/");//支持新版的链接/v
                    result.Data.GetCommonCodeUrlResponseModels.Add(new GetCommonCodeUrlResponseModel() { Key = item.Key, Url = commonUrl });
                }
            }
            else
            {
                foreach (var item in request.GetCommonCodeUrlEntities)
                {
                    string commonUrl = item.Url;
                    commonUrl = commonUrl?.Replace("/a/mallcoopay/", "/v/mallcoopay/");
                    commonUrl = commonUrl?.Replace("/a/general/", "/v/general/");
                    result.Data.GetCommonCodeUrlResponseModels.Add(new GetCommonCodeUrlResponseModel() { Key = item.Key, Url = commonUrl });
                }
            }
            return result;
        }

        /// <summary>
        /// 获取默认通用码地址
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetDefaultCommonCodeModel>> GetDefaultCommonCode(GetDefaultCommonCodeRequest request)
        {
            if (request == null || request.MallId < 1 || string.IsNullOrEmpty(request.Url))
            {
                throw new McException(Code.ApiReponseCode.ParameterError);
            }

            if (!request.Url.Contains($"{GlobalConfigContainerUtil.Instance().FirstDomain}"))
            {
                throw new McException(Code.ApiReponseCode.ParameterError);
            }

            var miniApps = await wxMiniAppRepository.GetWxMiniAppList(request.MallId);
            if (miniApps == null || miniApps.Count < 1)
            {
                throw new McException(ApiReponseCode.WxMiniAppGetWxaCodeNoBind);
            }

            var signId = miniApps.Last().ID;
            string commonUrl = request.Url.Replace($"{GlobalConfigContainerUtil.Instance().FirstDomain}/a/", $"{GlobalConfigContainerUtil.Instance().FirstDomain}/a/code/" + signId + "/");
            commonUrl = commonUrl.Replace($"{GlobalConfigContainerUtil.Instance().FirstDomain}/v/", $"{GlobalConfigContainerUtil.Instance().FirstDomain}/a/code/" + signId + "/");//支持新版的链接/v

            return APIResponse<GetDefaultCommonCodeModel>.Success(new GetDefaultCommonCodeModel()
            {
                CommonUrl = commonUrl
            });
        }
    }
}
