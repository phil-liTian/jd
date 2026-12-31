using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mallcoo.LiteApp.Service.Repository;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.API.Service
{
    [DependencyIoc(typeof(PublishService))]
    public class PublishService : BaseService
    {
        private TemplateRepository templateRepo;
        private PluginRepository pluginRepository;
        public PublishService()
        {
            templateRepo = GlobalAppContext.ServiceProvider.GetRequiredService<TemplateRepository>();
            pluginRepository = GlobalAppContext.ServiceProvider.GetRequiredService<PluginRepository>();
        }
        private SourceCodeUtil sourceUtil = new SourceCodeUtil(new LiteLogService());
        private TemplateUtil templateUtil = new TemplateUtil(new LiteLogService());

        /// <summary>
        /// 查询模板列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<LiteApp.Service.ContractModel.DTO.GetTemplateListResponse> GetTemplateList(LiteApp.Service.ContractModel.DTO.GetTemplateListRequest request)
        {
            LiteApp.Service.ContractModel.DTO.GetTemplateListResponse result = new LiteApp.Service.ContractModel.DTO.GetTemplateListResponse();
            var templateList = await templateRepo.GetTemplateList(request.PageIndex, request.Version, request.PageSize, request.Desc, request.IsStanded, request.IsStabiity, request.MiniAppType);
            result.Count = templateList.Item2;
            result.Templates = Mc.Util.ModelConverter.ConvertObject<List<Template>, List<TemplateModel>>(templateList.Item1);
            foreach (var item in result.Templates)
            {
                if (!string.IsNullOrEmpty(item.Version) && System.Text.RegularExpressions.Regex.IsMatch(item.Version, "[a-zA-Z]"))
                {
                    item.IsStanded = false;
                }
                else
                {
                    item.IsStanded = true;
                }
                if (item.IsStabiity.HasValue && item.IsStabiity.Value == true)
                {
                    item.IsStabilityText = "稳定版";
                }
                else
                {
                    item.IsStabilityText = "非稳定版";
                }
            }
            return result;
        }

        /// <summary>
        /// 获取插件列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PluginListModel> PluginList(PluginListRequest request)
        {
            PluginListModel result = new PluginListModel() { List = new List<PluginListEntity>() };
            //获取系统支持的插件的列表
            var pluginList = await pluginRepository.GetAllPlugines();
            //获取小程序已经申请的插件列表
            var appPluginList = await this.GetPluginList(request.AppId);
            Func<string, List<PluginData>, PluginApplyState> funcGetPluginApplyState = (appId, appPlugines) =>
            {
                if (appPlugines == null || appPlugines.Count == 0) return PluginApplyState.NotApply;
                var appPlugin = appPlugines.FirstOrDefault(x => x.appid == appId);
                if (appPlugin == null) return PluginApplyState.NotApply;
                return (PluginApplyState)System.Enum.Parse(typeof(PluginState), appPlugin.status.ToString());
            };
            //先构建系统支持的插件的列表，并计算每个插件的申请状态
            foreach (var plugin in pluginList)
            {
                var pluginApplyState = funcGetPluginApplyState(plugin.PluginAppId, appPluginList);
                var pluginEntity = new PluginListEntity()
                {
                    PluginName = plugin.PluginName,
                    Tag = plugin.Tag,
                    PluginAppId = plugin.PluginAppId,
                    Version = plugin.Version,
                    PluginApplyState = (int)pluginApplyState,
                    IsInternal = plugin.IsInternal,
                    CanUpgrade = pluginApplyState == PluginApplyState.ApplyPass,//申请通过才可以升级
                    CurrentVersion = appPluginList.FirstOrDefault(l => l.appid == plugin.PluginAppId)?.version,//当前版本
                    Reason = appPluginList.FirstOrDefault(l => l.appid == plugin.PluginAppId)?.reason,
                    PluginApplyStateText = pluginApplyState.GetDesc()
                };
                result.List.Add(pluginEntity);
            }

            //如果已经申请的插件不在支持列表里也要添加进返回列表
            if (appPluginList != null)
            {
                Func<string, PluginApplyState> funcGetEnum = stateValue =>
                {
                    return (PluginApplyState)System.Enum.Parse(typeof(PluginState), stateValue);
                };
                var appIds = pluginList.Select(x => x.PluginAppId).ToList();
                var additionalPluginList = appPluginList.Where(x => !appIds.Contains(x.appid)).ToList();
                if (additionalPluginList != null && additionalPluginList.Count > 0)
                {
                    result.List.AddRange(additionalPluginList.Select(x => new PluginListEntity()
                    {
                        PluginName = x.nickname,
                        PluginAppId = x.appid,
                        Version = "",
                        Tag = "",
                        IsInternal = false,
                        CanUpgrade = false,//不在插件列表里的都不能升级
                        PluginApplyState = (int)funcGetEnum(x.status.ToString()),
                        PluginApplyStateText = funcGetEnum(x.status.ToString()).GetDesc()
                    }).ToList());
                }
            }
            return result;
        }

        /// <summary>
        /// 获取草稿列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetDraftListResponse> GetDraftList(GetDraftListRequest request)
        {
            GetDraftListResponse result = new GetDraftListResponse() { List = new List<GetDraftListEntity>() };
            //这边预留异常 todo
            var templateRes = await templateUtil.GetTempleTemplate(new TemplateManagerRequest() { access_token = await GetOpenToken() });
            var draftList = new List<TemplateManager>();
            if (templateRes.errcode == 0)
            {
                draftList = templateRes.draft_list.OrderByDescending(x => x.create_time).ToList();
            }
            result.List = Mc.Util.ModelConverter.ConvertObject<List<TemplateManager>, List<GetDraftListEntity>>(draftList);
            foreach (var dataItem in result.List)
            {
                dataItem.CreateTime = Mallcoo.LiteApp.Business.Util.UnixtimeStampToDateTime(dataItem.create_time.ToString());
            }
            return result;
        }

        /// <summary>
        /// 将草稿箱的草稿选为小程序代码模版
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AddDraftTemplateModel> AddDraftToTemplate(AddDraftTemplateRequest request)
        {
            AddTemplateRequest addTemplateRequest = new AddTemplateRequest()
            {
                access_token = await GetOpenToken(),
                draft_id = request.DraftId,
            };
            var response = await templateUtil.AddTemplate(addTemplateRequest);
            if (response.errcode != 0)
            {
                if (response.errcode == 85064)
                {
                    throw new McException(Code.ApiReponseCode.AddDraftToTemplateFail, "找不到草稿");
                }
                else if (response.errcode == 85065)
                {
                    throw new McException(Code.ApiReponseCode.AddDraftToTemplateFail, "模板库已满");
                }
                else
                {
                    throw new McException(Code.ApiReponseCode.AddDraftToTemplateFail, response.errmsg);
                }
            }
            return new AddDraftTemplateModel(); ;
        }

        #region private

        /// <summary>
        /// 获取插件列表
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        private async Task<List<PluginData>> GetPluginList(string appId)
        {
            var request = new WxaPluginRequest()
            {
                access_token = await this.GetMiniToken(appId),
                action = "list"
            };
            var response = await sourceUtil.WxaPlugin(request);
            if (response.errcode != 0) return null;
            return response.plugin_list;
        }

        #endregion
    }
}
