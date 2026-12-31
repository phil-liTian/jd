using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Discount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    /// <summary>
    /// 会员卡等级折扣率配置仓储
    /// </summary>
    public class DiscountConfigRepository : CustomBaseRepository_Mongo<DiscountConfig, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public DiscountConfigRepository() : base()
        {

        }
        #endregion
    }
}
