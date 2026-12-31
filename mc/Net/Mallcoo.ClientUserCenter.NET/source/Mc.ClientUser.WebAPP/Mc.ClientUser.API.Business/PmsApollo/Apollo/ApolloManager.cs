using Com.Ctrip.Framework.Apollo;
using Com.Ctrip.Framework.Apollo.Internals;
using Com.Ctrip.Framework.Apollo.Model;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Liteapp.Intercept.Filter.Apollo
{
    /// <summary>
    /// apollo配置管理
    /// </summary>
    internal class ApolloManager
    {
        private ApolloAppConfig _appConfig;

        private readonly IConfigManager _configManager;

        public ApolloManager(IConfigManager configManager)
        {
            _configManager = configManager;
        }

        private async Task<IConfig> GetConfigAsync(string apolloNamespace)
            => await _configManager.GetConfig(apolloNamespace).ConfigureAwait(false);

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="apolloNamespaces"></param>
        /// <returns></returns>
        private async Task InitAsync(params string[] apolloNamespaces)
        {
            foreach (var apolloNamespace in apolloNamespaces)
            {
                var config = await GetConfigAsync(apolloNamespace).ConfigureAwait(false);
                config.ConfigChanged += ConfigChanged;
                var appConfig = config.ToApolloAppConfig();
                
                //配置不存在不能报错
                //if (appConfig == null || appConfig.IsInvalid())
                //{
                //    throw new Exception(apolloNamespace + " apollo配置不存在");
                //}

                _appConfig = appConfig;
            }
        }

        public async Task<ApolloAppConfig> GetAsync(string apolloNamespace)
        {
            if (_appConfig != null && _appConfig.IsValid()) { return _appConfig; }

            await InitAsync(apolloNamespace).ConfigureAwait(false);

            return _appConfig;
        }

        /// <summary>
        /// 配置更改事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void ConfigChanged(IConfig sender, ConfigChangeEventArgs args)
        {
            var appConfig = sender.ToApolloAppConfig();
            if (appConfig == null || !appConfig.IsValid()) return;

            _appConfig = appConfig;
        }
    }
}
