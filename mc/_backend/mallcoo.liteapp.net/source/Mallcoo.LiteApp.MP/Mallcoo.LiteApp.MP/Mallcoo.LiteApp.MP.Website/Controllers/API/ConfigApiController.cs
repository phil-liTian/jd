using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.MP.Models;
using Mallcoo.LiteApp.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers
{
    public class ConfigApiController : BasicApiController
    {
        private static ConfigService configService = new ConfigService();

        /// <summary>
        /// 添加或修改配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<UpdateConfigResponse> AddOrUpdateConfig(UpdateConfigRequest request)
        {
            UpdateConfigResponse response = new UpdateConfigResponse();
            var config = await configService.AddOrUpdateConfig(request.ID, request.Desc, request.ExtJson, request.Params);
            response.Code = config != null ? 1 : 0;

            return response;
        }

        /// <summary>
        /// 删除配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<DeleteConfigResponse> DeleteConfig(DeleteConfigRequest request)
        {
            DeleteConfigResponse response = new DeleteConfigResponse();

            var config = await configService.DeleteConfig(request.ID, Identity.CMSUser.Name, Identity.CMSUser.ID);
            response.Code = config.IsDel ? 1 : 0;

            return response;
        }

        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<GetConfigResponse> GetConfig(GetConfigRequest request)
        {
            GetConfigResponse response = new GetConfigResponse();

            var config = await configService.GetConfig(request.ID);
            response.Data = Mc.Util.ModelConverter.ConvertObject<Config, ConfigModel>(config);

            return response;
        }

        /// <summary>
        /// 获取配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<GetConfigListResponse> GetConfigList(GetConfigListRequest request)
        {
            GetConfigListResponse response = new GetConfigListResponse();

            var configTuple = await configService.GetConfigList(request.Desc, request.PageIndex, request.PageSize);
            response.Data = Mc.Util.ModelConverter.ConvertObject<List<Config>, List<ConfigModel>>(configTuple.Item1);
            response.Count = configTuple.Item2;

            return response;
        }

        /// <summary>
        /// 解析配置文件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<AnalysisConfigModel>> AnalysisConfig(AnalysisConfigRequest request)
        {
            ResponseModel<AnalysisConfigModel> result = new ResponseModel<AnalysisConfigModel>()
            {
                Code = 1,
                Data = new AnalysisConfigModel() { Params = new List<AnalysisConfigEnity>()}
            };
            var config = await configService.GetConfig(request.ConfigID);
            if (config == null || string.IsNullOrEmpty(config.ExtJson))
            {
                //这边以后用其他的异常去做
                throw new Exception("配置文件异常！");

                //参数错误
                throw new McException(Code.ApiReponseCode.GetConfigError, "");
            }

            List<Tuple<string, string, int>> analysisResult = MiniAppBuilder.AnalysisConfig(config.ExtJson);
            foreach (var item in analysisResult)
            {
                result.Data.Params.Add(new AnalysisConfigEnity()
                {
                    TextField = item.Item1,
                    DescField = item.Item2,
                    TypeFiled = item.Item3
                });
            }
            return result;
        }
    }
}
