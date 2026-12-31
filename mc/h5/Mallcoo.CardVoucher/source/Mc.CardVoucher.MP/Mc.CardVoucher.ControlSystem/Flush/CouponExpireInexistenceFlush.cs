using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem.Flush
{
    /// <summary>
    /// 将未过期任务表中没有对应上券的数据都删除
    /// </summary>
    public class CouponExpireInexistenceFlush
    {
        #region GetInstance
        private static Lazy<CouponExpireInexistenceFlush> _lazy = new Lazy<CouponExpireInexistenceFlush>(() => { return new CouponExpireInexistenceFlush(); });
        public static CouponExpireInexistenceFlush GetInstance
        {
            get { return _lazy.Value; }
        }
        private CouponExpireInexistenceFlush() { }
        #endregion

        #region Init
        /// <summary>
        /// 卡券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync CouponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 卡券过期任务表，将到了过期时间的卡券全部过期掉 - 异步仓储
        /// </summary>
        private static CouponExpireTaskRepository CouponExpireTaskRepAsync => RepositoryContainer.Resolve<CouponExpireTaskRepository>();
        #endregion

        Stopwatch sw = new Stopwatch();

        private const int LIMIT = 10000;

        private readonly DateTime overdueTime = Convert.ToDateTime("2019-11-18 23:59:59");
        private const long mallID = 10008;

        private string taskIDFilePath = AppDomain.CurrentDomain.BaseDirectory + "CouponExpireInexistenceFlush" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".txt";

        /// <summary>
        /// 刷新不存在的数据（做删除操作）
        /// </summary>
        /// <returns></returns>
        public async Task FlushInexistence()
        {
            List<CouponExpireTask> taskList = await CouponExpireTaskRepAsync.GetListAsync(x => x.OverdueTime <= overdueTime && x.MallID == mallID, p => new { p.ID, p.MallID, p.CVIID });
            if (taskList.Count == 0)
            {
                Console.WriteLine("未找到任务处理，处理结束");
                return;
            }

            try
            {
                //获取过期任务对应的卡券数据
                List<long> couponIDList = taskList.Select(x => x.CVIID).ToList();
                List<CardVoucherInfo> couponList = await CouponRepAsync.GetListAsync(x => couponIDList.Contains(x.ID), p => new { p.ID });
                Dictionary<long, CardVoucherInfo> couponDic = couponList.ToDictionary(x => x.ID);
                //需要删除的过期任务ID集合（未找到对应卡券信息）
                List<long> taskIDList = new List<long>();
                foreach (var task in taskList)
                {
                    if (couponDic.ContainsKey(task.CVIID)) { continue; }

                    taskIDList.Add(task.ID);
                }

                var stringTaskIDList = taskIDList.Select(x => x.ToString());
                System.IO.File.AppendAllLines(taskIDFilePath, stringTaskIDList);

                //删除所有不存在对应券的task
                await CouponExpireTaskRepAsync.DeleteManyAsync(x => taskIDList.Contains(x.ID));
                Console.WriteLine("恭喜，处理完成， 共删除“{0}”条数据", taskIDList.Count);
            }
            catch (Exception ex)
            {
                Console.WriteLine("报错了，错误信息：{0}", ex.ToString());
            }
        }
    }
}
