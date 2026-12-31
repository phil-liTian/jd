using Mc.Custom.Entity.Point;
using Mc.Custom.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 积分相关定制
    /// 
    /// </summary>
    public class PointBusiness
    {
        private static HLPointSettingRepository hlPointSettingRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<HLPointSettingRepository>(); }
        }


        public static async Task UpdateHLSetting(HLPointSetting customMemberRights)
        {
            await hlPointSettingRepository.UpdateOneAsync(e => e.ID == customMemberRights.ID, customMemberRights);
        }

        public static async Task InsertHLSetting(HLPointSetting model)
        {
            await hlPointSettingRepository.InsertAsync(model);
        }


        /// <summary>
        /// 查询 商场 自助积分配置信息
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public static async Task<HLPointSetting> GetHLSetting(long mallid)
        {
            var filter = HLPointSettingRepository.Filter.Where(e => e.MallID == mallid);
            var sort = HLPointSettingRepository.Sort.Descending(x => x.ID);
            return await hlPointSettingRepository.GetAsync(filter, null, sort);

        }


    }
}
