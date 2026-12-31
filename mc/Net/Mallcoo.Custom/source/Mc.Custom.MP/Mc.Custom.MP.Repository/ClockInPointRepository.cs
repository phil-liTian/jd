using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.YDYun;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    /// <summary>
    /// 打卡点配置仓储
    /// </summary>
    public class ClockInPointRepository : CustomBaseRepository_Mongo<ClockInPoint, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public ClockInPointRepository() : base()
        {

        }
        #endregion
    }
}

