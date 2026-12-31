using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Entity.MallExtentionConfig;
using Mc.Mall.Enum;


namespace Mc.Custom.ClientApp.Repository
{
    /// <summary>
    /// 商场扩展信息配置仓储
    /// </summary>
    public class MallExtentionConfigRepo : ConfigBaseRepository_Mongo<MallExtentionConfig, string>
    {
        #region 构造函数
        ///// <summary>
        ///// 构造函数 使用标准版 Config库
        ///// </summary>
        //public MallExtentionConfigRepo() : base("Config")
        //{

        //}
        #endregion

        /// <summary>
        /// 根据商场获取扩展信息配置列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<MallExtentionConfig>> GetListByMallID(long mallID)
        {
            var filter = Filter.Where(x => x.Status == Status.Normal && x.MallID == mallID);
            var sort = Sort.Descending(x => x.CreateTime);
            return await base.GetListAsync(filter, null, sort);
        }

        /// <summary>
        /// 根据商场及配置KEY获取扩展信息配置列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<MallExtentionConfig> GetConfigByMallIDAndKey(long mallID,string key)
        {
            var filter = Filter.Where(x => x.Status == Status.Normal && x.ConfigKey == key.Trim() && x.MallID == mallID);
            return await base.GetAsync(filter);
        }

        /// <summary>
        /// 根据KEY获取扩展信息配置列表
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<MallExtentionConfig> GetConfigByKey(string key)
        {
            var filter = Filter.Where(x => x.Status == Status.Normal && x.ConfigKey == key.Trim());
            return await base.GetAsync(filter);
        }

        public async Task<List<MallExtentionConfig>> GetConfigListByKey(string configKey)
        {
            var filter = Filter.Where(x => x.Status == Status.Normal && x.ConfigKey == configKey.Trim());
            return await base.GetListAsync(filter);
        }
    }
}
