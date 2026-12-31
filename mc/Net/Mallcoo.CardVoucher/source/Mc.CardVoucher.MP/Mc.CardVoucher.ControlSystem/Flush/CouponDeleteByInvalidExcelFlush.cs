using Mc.CardVoucher.ControlSystem.Repository;
using Mc.CardVoucher.ControlSystem.Util;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem.Flush
{
    /// <summary>
    /// 从excel中获取所有的已作废的券并将其变更为删除
    /// 逻辑删除，跟以前券包中提供的用户删除的接口能力一致
    /// </summary>
    public class CouponDeleteByInvalidExcelFlush
    {
        #region GetInstance
        private static Lazy<CouponDeleteByInvalidExcelFlush> lazy = new Lazy<CouponDeleteByInvalidExcelFlush>(() => { return new CouponDeleteByInvalidExcelFlush(); });
        private CouponDeleteByInvalidExcelFlush() { }

        public static CouponDeleteByInvalidExcelFlush GetInstance => lazy.Value;
        #endregion

        #region Init

        /// <summary>
        /// 券明细表仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync couponRep => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        #endregion

        /// <summary>
        /// 半岛酒店
        /// </summary>
        private const long mallId = 13093;

        private Stopwatch sw = new Stopwatch();

        public async Task Flush()
        {
            DateTime nowTime = DateTime.Now;
            Console.WriteLine("开始处理，预计耗时 10 分钟");
            try
            {
                #region 读取 excel 内容到 DataTable 中
                DataTable table = ExcelHelper.ReadBatchExcel();
                sw.Restart();
                if (table == null || table.Rows.Count == 0)
                {
                    Console.WriteLine("指定excel中未获取到内容，请检查后重试");
                    return;
                }
                List<CouponVCodeModel> vcodeModelList = Mc.CardVoucher.Entity.ModelConvertHelper<CouponVCodeModel>.ConvertToModel(table);
                #endregion

                Console.WriteLine("本次共从excel中获取到 {0} 条数据，开始做数据处理", vcodeModelList.Count);
                if (vcodeModelList.Count == 0)
                {
                    Console.WriteLine("从excel中未获取到任何内容，无需处理后续刷数据逻辑");
                    return;
                }

                long totalUpdateCount = 0;

                //分页进行处理（每页 1000 条）
                int pageSize = 1000;
                int pageNumber = 1;
                foreach (var chunk in vcodeModelList.ChunkBy(pageSize))
                {
                    Console.WriteLine($"正在处理第 {pageNumber} 页，共 {chunk.Count} 条数据");

                    //将这批券变更为逻辑删除
                    IEnumerable<string> vcodes = chunk.Select(x => x.券码);
                    long updateCount = await couponRep.BatchDeleteByVCodesAndInvalid(mallId, vcodes);
                    totalUpdateCount += updateCount;

                    Console.WriteLine($"本页实际删除券数量：{updateCount}");

                    pageNumber++;
                }

                sw.Stop();
                Console.WriteLine($"恭喜，全部处理完成，共耗时 {sw.Elapsed.Seconds} 秒，本次共从excel中获取到了 {vcodeModelList.Count} 条数据,共删除了 {totalUpdateCount} 张券");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }
    }


    public class CouponVCodeModel
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string 券码 { get; set; }
    }
}
