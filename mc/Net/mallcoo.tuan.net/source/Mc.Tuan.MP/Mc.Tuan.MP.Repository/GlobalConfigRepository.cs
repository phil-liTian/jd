using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Util;

namespace Mc.Tuan.MP.Repository
{
    /// <summary>
    /// 全局设置
    /// </summary>
    [DependencyIoc(typeof(GlobalConfigRepository))]
    public class GlobalConfigRepository : BaseRepository_Mongo<GlobalConfig, long>
    {
        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<GlobalConfig> GetGlobalConfig(long mallID)
        {
            var filter = Filter.Eq(nameof(GlobalConfig.MallID), mallID);
            return (await base.GetAsync(filter: filter));
        }

        /// <summary>
        /// 修改团购头图类型
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<bool> UpdateImageShowType(long id, Enum.TuanImageShowType type)
        {
            var filter = Filter.Eq(nameof(GlobalConfig.ID), id);
            var update = Update.Set(nameof(GlobalConfig.ImageShowType), type);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }
        /// <summary>
        /// 刷推送时间
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pushMins"></param>
        /// <returns></returns>
        public async Task<bool> UpdatePushMins(long id,int pushMins)
        {
            var filter = Filter.Eq(nameof(GlobalConfig.ID), id);
            var update = Update.Set(nameof(GlobalConfig.PushMins), pushMins);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }
    }
}
