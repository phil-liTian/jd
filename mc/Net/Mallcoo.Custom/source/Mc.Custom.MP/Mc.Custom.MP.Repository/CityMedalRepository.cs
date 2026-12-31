using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.CityMembership;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    /// <summary>
    /// 七宝 城市勋章
    /// </summary>
    public class CityMedalRepository : CustomBaseRepository_Mongo<CityMedal, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public CityMedalRepository() : base()
        {

        }
        #endregion
    }
 
}
