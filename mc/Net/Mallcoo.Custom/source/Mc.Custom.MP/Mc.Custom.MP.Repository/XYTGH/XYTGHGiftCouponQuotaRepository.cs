using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BirthdayGift;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class XYTGHGiftCouponQuotaRepository : CustomBaseRepository_Mongo<BirthdayGiftCoupon, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public XYTGHGiftCouponQuotaRepository() : base()
        {

        }
        #endregion


    }
}
