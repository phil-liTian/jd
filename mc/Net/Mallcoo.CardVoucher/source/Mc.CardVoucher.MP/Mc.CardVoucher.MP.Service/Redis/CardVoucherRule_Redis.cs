using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.Redis
{
    /// <summary>
    /// 券模板Redis
    /// </summary>
    public class CardVoucherRule_Redis : CardVoucherBase_Redis
    {
        #region GetInstance
        private static Lazy<CardVoucherRule_Redis> lazy = new Lazy<CardVoucherRule_Redis>(() => { return new CardVoucherRule_Redis(); });
        public static CardVoucherRule_Redis GetInstance => lazy.Value;
        private CardVoucherRule_Redis() { }
        #endregion

        #region 锁定/解锁 指定主体在创建券模板时的券模板编号生成操作
        /// <summary>
        /// 主键模板（{0}：GroupID/MallID/ShopID）
        /// </summary>
        private const string LOCKED_KEY_FORMAT = "Rule_No_{0}";

        /// <summary>
        /// 主键过期时间
        /// </summary>
        private readonly TimeSpan expire = new TimeSpan(0, 0, 10);

        /// <summary>
        /// 锁定 指定主体在创建券模板时的券模板编号生成操作
        /// </summary>
        /// <param name="mainBodyID">主体ID（GroupID/MallID/ShopID）</param>
        /// <returns></returns>
        public async Task<bool> LockeTake(long mainBodyID)
        {
            return await Database.LockTakeAsync(GetLockKey(mainBodyID), mainBodyID, expire);
        }

        /// <summary>
        /// 解锁 指定主体在创建券模板时的券模板编号生成操作
        /// </summary>
        /// <param name="mainBodyID">主体ID（GroupID/MallID/ShopID）</param>
        /// <returns></returns>
        public async Task<bool> LockRelease(long mainBodyID)
        {
            return await Database.LockReleaseAsync(GetLockKey(mainBodyID), mainBodyID);
        }

        #region 获取锁主键
        /// <summary>
        /// 获取锁主键
        /// </summary>
        /// <param name="mainBodyID">主体ID（GroupID/MallID/ShopID）</param>
        /// <returns></returns>
        private string GetLockKey(long mainBodyID)
        {
            return string.Format(LOCKED_KEY_FORMAT, mainBodyID);
        }
        #endregion

        #endregion
    }
}
