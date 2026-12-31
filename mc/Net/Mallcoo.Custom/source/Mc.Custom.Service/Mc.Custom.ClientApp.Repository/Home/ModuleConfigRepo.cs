using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.DYC;
using Mc.Custom.Enum.DYC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Home
{
    public class ModuleConfigRepo : CustomBaseRepository_Mongo<ModuleConfig, long>
    {
        /// <summary>
        ///根据mallID获取所有模块
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<long>> GetModuleConfigIDListByMallID(long mallID)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.Status == Enum.DYC.Status.Normal);
            var list = await base.GetListAsync(filter);
            return list?.Select(x=>x.ID).ToList()??new List<long>();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ModuleConfig> GetModuleConfigByMode(long mallID, DisplayMode mode)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.DisplayMode == mode&&o.Status== Status.Normal);
            var model = await base.GetAsync(filter);
            return model;
        }
    }

}
