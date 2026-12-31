using Mc.DiscountCore.BaseRepository.Mongo;
using Mc.Park.Entity.QualificationDiscount;
using Mc.Park.Enum.QualificationDiscount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.DiscountCore.Repository.Qualification
{
    /// <summary>
    /// 基础配置信息
    /// </summary>
    public class BaseConfigInfoRepo : DiscountCoreBaseRepository_Mongo<BaseConfigInfo, string>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<BaseConfigInfo> GetModelByID(string ID)
        {
            var model = await GetAsync(x => x.ID == ID && !x.IsDel);
            return model;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="BusinessID"></param>
        /// <param name="BusiType"></param>
        /// <param name="MallID"></param>
        /// <returns></returns>
        public async Task<BaseConfigInfo> GetModel(string BusinessID, BusiType BusiType, long MallID)
        {
            var model = await GetAsync(x => x.BusinessID == BusinessID && x.BusiType == BusiType && x.MallID == MallID && !x.IsDel);
            return model;
        }
    }
}
