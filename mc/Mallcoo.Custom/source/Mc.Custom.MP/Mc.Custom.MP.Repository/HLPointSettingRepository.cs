using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Point;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    /// <summary>
    /// 恒隆 自助积分配置
    /// </summary>
    public class HLPointSettingRepository : CustomBaseRepository_Mongo<HLPointSetting, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public HLPointSettingRepository() : base()
        {

        }
        #endregion
    }
}
