using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Job.Repository;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Job.Service
{
    [DependencyIoc(typeof(WxMiniAppService))]
    public class WxMiniAppService
    {
        private PluginService pluginService = new PluginService();
        private WxMiniAppRepository wxMiniAppRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppRepository>();
        private SourceCodeUtil sourceUtil = new SourceCodeUtil(new LiteLogService());

        public async Task<List<WxMiniApp>> GetWxMiniApps(int pageIndex, int pageSize)
        {
            return await wxMiniAppRep.GetWxMiniApps(pageIndex, pageSize);
        }

        private async Task<List<PluginData>> GetAppPluginList(string appId)
        {
            var request = new WxaPluginRequest()
            {
                access_token = await TokenUtils.GetMiniToken(appId),
                action = "list"
            };
            var response = await sourceUtil.WxaPlugin(request);
            if (response.errcode != 0) return null;
            return response.plugin_list;

            //var appPluginList = new List<PluginData>()
            //{
            //    new PluginData{appid ="wx1fdc8c9f3a3a05e4", headimgurl = "http://wx.qlogo.cn/mmhead/Q3auHgzwzM6kRWp6Jq8KH4aPvGtVL5eSFwNYTYh3QicNZJQ0cnsykicg/0", status = 2, nickname = "客服聊天助手"},
            //    new PluginData{ appid ="wx2b03c6e691cd7370", headimgurl = "http://wx.qlogo.cn/mmhead/Q3auHgzwzM4aKMKicpWPwZDJzeq7zktj6kNarkO3hwu5rCqzEMW82Qw/0", status = 2, nickname = "小程序直播组件"},
            //    new PluginData{appid ="wxfab2bf944bfc4da6", headimgurl = "http://wx.qlogo.cn/mmhead/Q3auHgzwzM5YGHx6bsjPCE0Wm9B6Gy9OyGvs2pM1yygNDoln4aluCg/0", status = 2, nickname = "商圈快速积分"}
            //};
            //return appPluginList;
        }

        /// <summary>
        /// 通过AppId获取小程序
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<WxMiniApp> GetWxMiniAppByAppId(string appId)
        {
            return await wxMiniAppRep.GetWxMiniApp(appId);
        }

        /// <summary>
        /// 从接口获取申请通过的插件，并要存在于支持插件列表里,通过appid从支持插件里找到每条数据的具体内容
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<Dictionary<string, PluginExtJsonData>> GetAppliedPluginList(WxMiniApp miniApp)
        {
            Dictionary<string, PluginExtJsonData> pluginDic = new Dictionary<string, PluginExtJsonData>();
            //获取系统支持的插件的列表
            var pluginList = await pluginService.GetAllPlugines();
            //获取小程序已经申请的插件列表
            var appPluginList = await GetAppPluginList(miniApp.AppID);
            if (appPluginList == null || appPluginList.Count == 0) return pluginDic;
            appPluginList = appPluginList.Where(x => x.status == (int)PluginApplyState.ApplyPass).ToList();
            if (appPluginList == null || appPluginList.Count == 0) return pluginDic;
            foreach (var appPlugin in appPluginList)
            {
                var plugin = pluginList.FirstOrDefault(x => x.PluginAppId == appPlugin.appid);
                if (plugin == null) continue;
                //这边过滤所有需要过滤的插件
                if (miniApp.ExceptPluginList != null && miniApp.ExceptPluginList.Contains(appPlugin.appid))
                {
                    continue;
                }
                pluginDic.Add(plugin.Tag, new PluginExtJsonData() { version = plugin.Version, provider = plugin.PluginAppId });
            }
            return pluginDic;
        }

    }
}
