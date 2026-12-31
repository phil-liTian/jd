using Mc.CardVoucher.ControlSystem.Repository.YunShanFu;
using Mc.CardVoucher.ControlSystem.Util;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YsfEntity = Mc.CardVoucher.ControlSystem.Entity.YunShanFu;

namespace Mc.CardVoucher.ControlSystem.Flush
{
    /// <summary>
    /// 云闪付券状态处理
    /// </summary>
    public class YunShanFuCouponUseFlush
    {
        #region GetInstance
        private static Lazy<YunShanFuCouponUseFlush> _lazy = new Lazy<YunShanFuCouponUseFlush>(() => { return new YunShanFuCouponUseFlush(); });
        public static YunShanFuCouponUseFlush GetInstance => _lazy.Value;
        private YunShanFuCouponUseFlush() { }
        #endregion

        #region Init
        /// <summary>
        /// 卡券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync CouponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 云闪付-卡券信息-异步仓储
        /// </summary>
        private YsfCardVoucherInfoRepository YsfCouponRepAsync => RepositoryContainer.Resolve<YsfCardVoucherInfoRepository>();
        #endregion


        /// <summary>
        /// 每批次处理数量
        /// </summary>
        private const int BATCH_COUNT = 1000;

        private Stopwatch sw = new Stopwatch();

        /// <summary>
        /// 刷数据
        /// </summary>
        /// <returns></returns>
        public async Task Flush()
        {
            DataTable table = ExcelHelper.ReadExcel();

            Console.WriteLine("开始处理，预计耗时 5 分钟");

            if (table == null || table.Rows.Count == 0)
            {
                Console.WriteLine("指定excel中未获取到内容，请检查后重试");
                return;
            }
            sw.Restart();
            List<CouponStateModel> couponStateList = Mc.CardVoucher.Entity.ModelConvertHelper<CouponStateModel>.ConvertToModel(table);

            //每批次的excel数据
            List<CouponStateModel> batchCouponStateList = new List<CouponStateModel>(BATCH_COUNT);
            //excel中未匹配的总数据
            List<CouponStateModel> allNotFoundList = new List<CouponStateModel>();
            for (int i = 0; i < couponStateList.Count; i++)
            {
                batchCouponStateList.Add(couponStateList[i]);
                if (batchCouponStateList.Count >= BATCH_COUNT || i == (couponStateList.Count - 1))
                {
                    List<CouponStateModel> notFoundList = await BatchHandle(batchCouponStateList);
                    allNotFoundList.AddRange(notFoundList);

                    Console.WriteLine($"共处理 {i + 1} 条数据，本批次共有 {notFoundList.Count} 条数据未找到");

                    batchCouponStateList.Clear();
                }
            }

            Console.WriteLine("恭喜，数据全部处理完成");
            Console.WriteLine($"开始导出未匹配的数据，一共有 {allNotFoundList.Count} 个");
            if (allNotFoundList.Count > 0)
            {
                Mc.CardVoucher.Entity.Util.ExportExcel(allNotFoundList, "ysfResult", "allnotfound.xls");
            }
            else
            {
                Console.WriteLine("全部数据都已匹配上，并无未匹配数据需要导出");
            }
            sw.Stop();
            Console.WriteLine($"全部操作完成，共耗时 {sw.ElapsedMilliseconds / 1000} 秒，重复数据就在当前文件夹下的 ysfResultallnotfound.xlsx 文件中，快去看吧");
        }

        /// <summary>
        /// 分批处理excel数据
        /// </summary>
        /// <param name="couponStateList"></param>
        /// <returns></returns>
        private async Task<List<CouponStateModel>> BatchHandle(List<CouponStateModel> couponStateList)
        {
            IEnumerable<string> vcodes = couponStateList.Select(x => x.TransSeqID);
            List<YsfEntity.CardVoucherInfo> ysfCouponList = await YsfCouponRepAsync.GetListByVCodes(vcodes);

            //未在猫酷系统中找到的券
            List<CouponStateModel> notFoundList = new List<CouponStateModel>();
            foreach (CouponStateModel couponStateModel in couponStateList)
            {
                YsfEntity.CardVoucherInfo ysfCoupon = ysfCouponList.FirstOrDefault(x => x.VCode == couponStateModel.TransSeqID);
                if (ysfCoupon == null)
                {
                    notFoundList.Add(couponStateModel);
                    continue;
                }

                //获取券使用状态
                UseCouponState useState = ConvertToUseState(couponStateModel.CouponState);
                //仅处理已使用的情况
                if (useState != UseCouponState.Used || ysfCoupon.UseState == UseCouponState.Used)
                {
                    continue;
                }

                //云闪付内部券码赋值、以及更新券状态
                await YsfCouponRepAsync.UpdateCouponCdAndUseState(couponStateModel.TransSeqID, couponStateModel.CouponCd, useState);

                //券中心状态变更
                await CouponRepAsync.UseByConsole(ysfCoupon.MallID, ysfCoupon.MallName, ysfCoupon.VCode);
            }

            return notFoundList;
        }

        #region 将云闪付的券状态，转换为猫酷券状态
        /// <summary>
        /// 将云闪付的券状态，转换为猫酷券状态
        /// </summary>
        /// <param name="couponState">云闪付券状态</param>
        /// <returns></returns>
        private UseCouponState ConvertToUseState(int couponState)
        {
            UseCouponState useState = UseCouponState.None;
            switch (couponState)
            {
                case 1: //正常（使用）
                    useState = UseCouponState.Normal;
                    break;
                case 5: //未使用已过期
                    useState = UseCouponState.Expire;
                    break;
                case 6: //已使用
                    useState = UseCouponState.Used;
                    break;
            }

            return useState;
        }
        #endregion
    }

    #region excel券信息model
    /// <summary>
    /// excel券信息model
    /// </summary>
    public class CouponStateModel
    {
        public string CouponCd { get; set; }

        public int CouponState { get; set; }

        public string TransSeqID { get; set; }
    }
    #endregion
}
