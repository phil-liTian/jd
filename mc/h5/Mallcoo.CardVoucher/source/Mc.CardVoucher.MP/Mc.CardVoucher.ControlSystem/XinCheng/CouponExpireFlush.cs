using Mc.CardVoucher.ControlSystem.Repository;
using Mc.CardVoucher.ControlSystem.Util;
using Mc.CardVoucher.Entity;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem.XinCheng
{
    /// <summary>
    /// 将新城所有未使用切过期时间在1月9号零点的券码，变更有效期
    /// ，不区分付费还是免费，也不区分券种类，直接刷新城全量券数据
    /// </summary>
    public class CouponExpireFlush
    {
        #region GetInstance
        private static Lazy<CouponExpireFlush> _lazy = new Lazy<CouponExpireFlush>(() => { return new CouponExpireFlush(); });
        public static CouponExpireFlush GetInstance => _lazy.Value;
        private CouponExpireFlush() { }
        #endregion

        #region Init
        /// <summary>
        /// 卡券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync CouponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 卡券过期任务表 - 异步仓储
        /// </summary>
        private CouponExpireTaskRepository CouponExpireTaskRepAsync => RepositoryContainer.Resolve<CouponExpireTaskRepository>();

        /// <summary>
        /// 投放渠道表异步仓储
        /// </summary>
        private PutInChannelRepositoryAsync picRepo = RepositoryContainer.Resolve<PutInChannelRepositoryAsync>();
        #endregion

        /// <summary>
        /// 每批次获取的数据量
        /// </summary>
        private const int LIMIT = 2000;

        /// <summary>
        /// 券过期时间点
        /// </summary>
        private readonly DateTime overdueTime = new DateTime(2024, 1, 9, 0, 0, 0);

        /// <summary>
        /// 新的券过期时间点
        /// </summary>
        private readonly DateTime newOverdueTime = new DateTime(2024, 1, 8, 21, 0, 0);

        /// <summary>
        /// 新城商场ID
        /// </summary>
        private readonly List<long> xincheng_MallIDList = new List<long>() { 12617, 12613, 12603, 12605, 12592, 12564, 12556, 12518, 12509, 12448, 12442, 12422, 12429, 12430, 12404, 12395, 12378, 12352, 12338, 12331, 12323, 12324, 12325, 12322, 12302, 12303, 12296, 12297, 12298, 12299, 12300, 12301, 12258, 10809, 12112, 12085, 12079, 12067, 12061, 12024, 11915, 11869, 11742, 11741, 11740, 11739, 11738, 11737, 11736, 11735, 11734, 11733, 11732, 11731, 11730, 11729, 11728, 11727, 11726, 11725, 11724, 11723, 11661, 11656, 11588, 11469, 11381, 11379, 11377, 11375, 11372, 11369, 11367, 11365, 11362, 11361, 11359, 11357, 11355, 11353, 11351, 11349, 11347, 11345, 11343, 11341, 11339, 11337, 11335, 11333, 11330, 11329, 11327, 11325, 11323, 11321, 11319, 11317, 11315, 11313, 11311, 11003, 11000, 10997, 10995, 10993, 10991, 10989, 10987, 10985, 10983, 10981, 10979, 10977, 10975, 10973, 10971, 10969, 10967, 10965, 10963, 10961, 10866, 10817, 10815, 10813, 10807, 10805, 10803, 10801, 10799, 10797, 10741, 10739, 10737, 10735, 10733, 10760, 10754, 10752, 10710, 10708, 10706, 10704, 10702, 10700, 10698, 10696, 10694, 10692, 10690, 10687, 10685, 10683, 10681, 10679, 10675, 10673, 10658, 10656, 10654, 10653 };


        /// <summary>
        /// 刷数据
        /// </summary>
        /// <returns></returns>
        public async Task Flush()
        {
            ConsoleHelper.Log("开始处理数据，如果数据有问题会记录在当前目录的log日志文件中，执行完成可进去查看");
            string tempPath = AppDomain.CurrentDomain.BaseDirectory + "Export/";
            DataTable table = CouponExport.GetInstance.CreateTable();
            List<PutInChannel> picList = await picRepo.GetAllList();

            var watch = Stopwatch.StartNew();
            int sumCount = 0;

            for (int i = 0; i < 10000; i++)
            {
                ConsoleHelper.Log("开始处理第 {0} 页数据", i + 1);

                //获取一批可能要过期的券过期任务数据
                List<CouponExpireTask> couponExpireTaskList = await CouponExpireTaskRepAsync.GetPending(overdueTime, xincheng_MallIDList, LIMIT);
                if (couponExpireTaskList.Count == 0)
                {
                    ConsoleHelper.Log("未获取到任何需处理的券过期任务数据，结束刷数据逻辑");
                    break;
                }

                //处理一批对应数据
                List<CardVoucherInfo> couponList = await OneExpire(couponExpireTaskList);
                if (couponList != null && couponList.Count > 0)
                {
                    sumCount += couponList.Count;
                    //将变更的券明细数据导出
                    await CouponExport.GetInstance.HandleCouponList(couponList, picList, table);
                }

                //Table导出
                table = CouponExport.GetInstance.TableExport(table, tempPath, 50000);
            }

            //Table导出
            table = CouponExport.GetInstance.TableExport(table, tempPath, 0);

            ConsoleHelper.Log("处理的券数据导出excel就存放在 {0} 中", tempPath);
            ConsoleHelper.Log("数据处理完成，本次实际共处理 {0} 张券数据，共耗时 {1} 秒", sumCount, watch.Elapsed.TotalSeconds);
        }


        /// <summary>
        /// 单次过期处理
        /// </summary>
        /// <returns></returns>
        private async Task<List<CardVoucherInfo>> OneExpire(List<CouponExpireTask> couponExpireTaskList)
        {
            //获取其对应的需要处理的券明细数据
            IEnumerable<long> couponIDs = couponExpireTaskList.Select(x => x.CVIID);
            List<CardVoucherInfo> couponList = await CouponRepAsync.XinCheng_GetListByIdsAndNormal(couponIDs, xincheng_MallIDList);
            ConsoleHelper.Log("本次共获取到 {0} 条券数据", couponList.Count);

            //变更过期任务中的过期时间
            IEnumerable<long> taskIds = couponExpireTaskList.Select(x => x.ID);
            await CouponExpireTaskRepAsync.BatchUpdateExpireTime(taskIds, newOverdueTime);

            //变更券明细的过期时间
            if (couponList.Count > 0)
            {
                IEnumerable<long> expireCouponIds = couponList.Select(x => x.ID);
                await CouponRepAsync.XinCheng_BatchUpdateExpire(expireCouponIds, xincheng_MallIDList, newOverdueTime);
            }

            return couponList;
        }
    }
}
