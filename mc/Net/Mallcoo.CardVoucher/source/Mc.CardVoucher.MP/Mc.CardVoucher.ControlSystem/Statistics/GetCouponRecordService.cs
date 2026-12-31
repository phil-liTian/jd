using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem
{
    /// <summary>
    /// 每日和每人领取限制数据刷新
    /// </summary>
    public class GetCouponRecordService
    {
        Stopwatch sw = new Stopwatch();

        #region 卡券信息-异步仓储

        /// <summary>
        /// 每日领取限制-异步仓储
        /// </summary>
        private EDGetCouponRecordRepositoryAsync edGetRep = RepositoryContainer.Resolve<EDGetCouponRecordRepositoryAsync>();

        /// <summary>
        /// 每人领取限制-异步仓储
        /// </summary>
        private UserGetCouponRecordRepositoryAsync ugGetRep = RepositoryContainer.Resolve<UserGetCouponRecordRepositoryAsync>();

        #endregion

        #region GetInstance
        private static readonly Lazy<GetCouponRecordService> _lazy = new Lazy<GetCouponRecordService>(() => { return new GetCouponRecordService(); });
        public static GetCouponRecordService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private GetCouponRecordService() { }
        #endregion

        /// <summary>
        /// 刷新每日和每人表的为负数的Count
        /// </summary>
        /// <returns></returns>
        public async Task FlushCount()
        {
            sw.Start();

            #region EDGetCouponRecord表
            Console.WriteLine("开始刷新EDGetCouponRecord数据（每日领取限制表）");
            var edFilter = EDGetCouponRecordRepositoryAsync.Filter.Where(x => x.Count < 0);
            var edCount = await edGetRep.CountAsync(filter: edFilter);
            if (edCount > 0)
            {
                Console.WriteLine("本次共有“{0}”条数据需要处理", edCount);
                Console.WriteLine("开始处理数据");
                var edUpdate = EDGetCouponRecordRepositoryAsync.Update.Set(x => x.Count, 0);
                await edGetRep.UpdateManyAsync(filter: edFilter, update: edUpdate);
                Console.WriteLine("EDGetCouponRecord处理完成");
            }
            else
            {
                Console.WriteLine("EDGetCouponRecord没有数据需要处理");
            }
            #endregion

            #region UserGetCouponRecord表
            Console.WriteLine("开始刷新UserGetCouponRecord数据（每人领取限制表）");
            var ugFilter = UserGetCouponRecordRepositoryAsync.Filter.Where(x => x.Count < 0);
            var ugCount = await ugGetRep.CountAsync(filter: ugFilter);
            if (ugCount > 0)
            {
                Console.WriteLine("本次共有“{0}”条数据需要处理", ugCount);
                Console.WriteLine("开始处理数据");
                var ugUpdate = UserGetCouponRecordRepositoryAsync.Update.Set(x => x.Count, 0);
                await ugGetRep.UpdateManyAsync(filter: ugFilter, update: ugUpdate);
                Console.WriteLine("UserGetCouponRecord处理完成");
            }
            else
            {
                Console.WriteLine("UserGetCouponRecord没有数据需要处理");
            }
            #endregion

            sw.Stop();
            Console.WriteLine("全部执行完成，共耗时“{0}”毫秒",sw.ElapsedMilliseconds);

        }
    }
}
