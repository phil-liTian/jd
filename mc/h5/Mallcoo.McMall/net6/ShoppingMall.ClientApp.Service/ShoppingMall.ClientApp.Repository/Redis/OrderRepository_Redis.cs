using ShoppingMall.Repository.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Redis
{
    /// <summary>
    /// 订单相关redis
    /// </summary>
    public class OrderRepository_Redis : ShoppingMallBaseRepository_Redis
    {
        #region 锁定/解锁指定用户 提交订单操作
        /// <summary>
        /// 锁定/解锁 提交订单功能 主键模板
        /// </summary>
        private readonly string lockedKeyForamt = "McMall_{0}_{1}";

        /// <summary>
        /// 锁超时时间
        /// </summary>
        ///private readonly TimeSpan lockeExpire = new TimeSpan(0, 0, 20);

        /// <summary>
        /// 锁定用户提交订单的操作
        /// </summary>
        /// <param name="uid">用户UID</param>
        /// <returns></returns>
        public bool LockeTake(long uid, string prefix, int seconds = 20)
        {
            if (string.IsNullOrEmpty(prefix))
            {
                throw new Exception("请设置并发锁前缀");
            }
            string key = string.Format(lockedKeyForamt, prefix, uid);
            return base.Database.LockTake(key, uid, new TimeSpan(0, 0, seconds));
        }

        /// <summary>
        /// 解锁用户提交订单的操作
        /// </summary>
        /// <param name="uid">UID</param>
        /// <returns></returns>
        public bool LockRelease(long uid, string prefix)
        {
            if (string.IsNullOrEmpty(prefix))
            {
                throw new Exception("请设置并发锁前缀");
            }
            string key = string.Format(lockedKeyForamt, prefix, uid);
            return base.Database.LockRelease(key, uid);
        }
        #endregion

        #region 锁定/解锁指定用户 订单提交预检查操作
        /// <summary>
        /// 锁定/解锁 订单提交预检查 主键模板
        /// </summary>
        private readonly string lockedKeyForamt_preCheck = "McMall_OPC_{0}_{1}";

        /// <summary>
        /// 锁超时时间
        /// </summary>
        private readonly TimeSpan lockeExpire_preCheck = new TimeSpan(0, 0, 20);

        /// <summary>
        /// 锁定用户订单提交预检查的操作
        /// </summary>
        /// <param name="uid">用户UID</param>
        /// <returns></returns>
        public bool LockTake_PreCheck(long uid, long productId, int expire = 20)
        {
            string key = string.Format(lockedKeyForamt_preCheck, uid, productId);
            return base.Database.LockTake(key, uid, new TimeSpan(0, 0, expire));
        }

        /// <summary>
        /// 解锁用户订单提交预检查的操作
        /// </summary>
        /// <param name="uid">UID</param>
        /// <returns></returns>
        public bool LockRelease_PreCheck(long uid, long productId)
        {
            string key = string.Format(lockedKeyForamt_preCheck, uid, productId);
            return base.Database.LockRelease(key, uid);
        }
        #endregion

        #region 锁定/解锁指定用户 提交退款申请操作
        /// <summary>
        /// 锁定/解锁 提交订单功能 主键模板
        /// </summary>
        private readonly string lockedKeyForamt_ApplyReturnOrder = "McMall_ARO_{0}";

        /// <summary>
        /// 锁超时时间
        /// </summary>
        private readonly TimeSpan lockeExpire_ApplyReturnOrder = new TimeSpan(0, 0, 20);

        /// <summary>
        /// 锁定用户申请退款的操作
        /// </summary>
        /// <param name="uid">用户UID</param>
        /// <returns></returns>
        public bool LockeTake_ApplyReturnOrder(long uid)
        {
            string key = string.Format(lockedKeyForamt_ApplyReturnOrder, uid);
            return base.Database.LockTake(key, uid, lockeExpire_ApplyReturnOrder);
        }

        /// <summary>
        /// 解锁用户申请退款的操作
        /// </summary>
        /// <param name="uid">UID</param>
        /// <returns></returns>
        public bool LockRelease_ApplyReturnOrder(long uid)
        {
            string key = string.Format(lockedKeyForamt_ApplyReturnOrder, uid);
            return base.Database.LockRelease(key, uid);
        }
        #endregion

        #region 定制转赠锁

        /// <summary>
        /// 锁定/解锁 提交订单功能 主键模板
        /// </summary>
        private readonly string lockedKeyForamt_CustomGift = "McMall_CUSGIFT_{0}";

        /// <summary>
        /// 锁超时时间
        /// </summary>
        private readonly TimeSpan lockeExpire_CustomGift = new TimeSpan(0, 0, 20);

        /// <summary>
        /// 锁定
        /// </summary>
        /// <param name="uid">用户UID</param>
        /// <returns></returns>
        public bool LockeTake_CustomGift(long uid)
        {
            string key = string.Format(lockedKeyForamt_CustomGift, uid);
            return base.Database.LockTake(key, uid, lockeExpire_CustomGift);
        }

        /// <summary>
        /// 解锁
        /// </summary>
        /// <param name="uid">UID</param>
        /// <returns></returns>
        public bool LockRelease_CustomGift(long uid)
        {
            string key = string.Format(lockedKeyForamt_CustomGift, uid);
            return base.Database.LockRelease(key, uid);
        }
        #endregion


        #region 酉无忌YOS-我来组局-锁

        /// <summary>
        /// 锁定/解锁 模板
        /// </summary>
        private readonly string lockedKeyForamt_WineActivity = "McMall_WineActivity_{0}";

        /// <summary>
        /// 锁超时时间
        /// </summary>
        private readonly TimeSpan lockeExpire_WineActivity = new TimeSpan(0, 0, 50);

        /// <summary>
        /// 锁定
        /// </summary>
        /// <param name="uid">用户UID</param>
        /// <returns></returns>
        public bool LockeTake_WineActivity(long uid)
        {
            string key = string.Format(lockedKeyForamt_WineActivity, uid);
            return base.Database.LockTake(key, uid, lockeExpire_WineActivity);
        }

        /// <summary>
        /// 解锁
        /// </summary>
        /// <param name="uid">UID</param>
        /// <returns></returns>
        public bool LockRelease_WineActivity(long uid)
        {
            string key = string.Format(lockedKeyForamt_WineActivity, uid);
            return base.Database.LockRelease(key, uid);
        }
        #endregion


        #region 酉无忌YOS-点亮酒杯-锁

        /// <summary>
        /// 锁定/解锁 模板
        /// </summary>
        private readonly string lockedKeyForamt_LightenWineGlass = "McMall_LightenWineGlass_{0}";

        /// <summary>
        /// 锁超时时间
        /// </summary>
        private readonly TimeSpan lockeExpire_LightenWineGlass = new TimeSpan(0, 0, 5);

        /// <summary>
        /// 锁定
        /// </summary>
        /// <param name="uid">用户UID</param>
        /// <returns></returns>
        public bool LockeTake_LightenWineGlass(long uid)
        {
            string key = string.Format(lockedKeyForamt_LightenWineGlass, uid);
            return base.Database.LockTake(key, uid, lockeExpire_LightenWineGlass);
        }
        #endregion

        #region 敬酒送祝福 锁
        /// <summary>
        /// 锁定/解锁 模板
        /// </summary>
        private readonly string lockedKeyForamt_SendBless = "McMall_WineBless_SendBless_{0}";
        private readonly string lockedKeyForamt_AcceptdBless = "McMall_WineBless_AcceptdBless_{0}";
        /// <summary>
        /// 送祝福锁
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public bool LockeTake_SendBless(long uid)
        {
            string key = string.Format(lockedKeyForamt_SendBless, uid);
            return base.Database.LockTake(key, uid, new TimeSpan(0, 0, 5));
        }

        /// <summary>
        /// 收祝福锁
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public bool LockeTake_AcceptdBless(string blessCode)
        {
            string key = string.Format(lockedKeyForamt_AcceptdBless, blessCode);
            return base.Database.LockTake(key, blessCode, new TimeSpan(0, 0, 5));
        }
        #endregion


        #region 用户修改物流信息 锁
        /// <summary>
        /// 锁定/解锁 模板
        /// </summary>
        private readonly string lockedKeyForamt_UpdateReceiveAddress = "McMall_UpdateReceiveAddress_{0}";
        /// <summary>
        /// 用户修改物流信息加锁
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public bool LockeTake_UpdateReceiveAddress(long uid)
        {
            string key = string.Format(lockedKeyForamt_UpdateReceiveAddress, uid);
            return base.Database.LockTake(key, uid, new TimeSpan(0, 0, 5));
        }

        /// <summary>
        /// 用户修改物流信息解锁
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public bool LockRelease_UpdateReceiveAddress(long uid)
        {
            string key = string.Format(lockedKeyForamt_UpdateReceiveAddress, uid);
            return base.Database.LockRelease(key, uid);
        }
        #endregion

        #region 用户修改定制信息 锁
        /// <summary>
        /// 锁定/解锁 模板
        /// </summary>
        private readonly string lockedKeyForamt_UpdateCustomizeInfo = "McMall_UpdateCustomizeInfo_{0}";
        /// <summary>
        /// 用户修改定制信息加锁
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public bool LockeTake_UpdateCustomizeInfo(long uid)
        {
            string key = string.Format(lockedKeyForamt_UpdateCustomizeInfo, uid);
            return base.Database.LockTake(key, uid, new TimeSpan(0, 0, 5));
        }

        /// <summary>
        /// 用户修改定制信息解锁
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public bool LockRelease_UpdateCustomizeInfo(long uid)
        {
            string key = string.Format(lockedKeyForamt_UpdateCustomizeInfo, uid);
            return base.Database.LockRelease(key, uid);
        }
        #endregion





        /// <summary>
        /// 接口限流
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="limit"></param>
        /// <param name="period"></param>
        /// <returns></returns>
        public async Task<bool> IsRequestAllowedAsync(string mallId, int limit, TimeSpan period)
        {
            var key = $"rate_limit:mallId-{mallId}";
            var currentCount = await this.Database.StringIncrementAsync(key);

            if (currentCount == 1)
            {
                await this.Database.KeyExpireAsync(key, period);
            }

            return currentCount <= limit;
        }

        /// <summary>
        /// 接口限流
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="limit"></param>
        /// <param name="period"></param>
        /// <returns></returns>
        public bool IsRequestAllowed(string mallId, int limit, TimeSpan period)
        {
            var key = $"rate_limit:mallId-{mallId}";
            var currentCount = this.Database.StringIncrement(key);

            if (currentCount == 1)
            {
                this.Database.KeyExpire(key, period);
            }

            return currentCount <= limit;
        }
    }
}
