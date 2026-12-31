using Mallcoo.Extensions;
using Mc.CardVoucher.ControlSystem.Repository;
using Mc.CardVoucher.ControlSystem.Util;
using Mc.CardVoucher.Entity;
using MongoDB.Repository;
using NLog;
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
    /// 从excel中将指定的券刷成已核销工具
    /// </summary>
    public class CouponUseForExcelFlush
    {
        #region GetInstance
        private static Lazy<CouponUseForExcelFlush> lazy = new Lazy<CouponUseForExcelFlush>(() => { return new CouponUseForExcelFlush(); });
        private CouponUseForExcelFlush() { }

        public static CouponUseForExcelFlush GetInstance => lazy.Value;
        #endregion

        #region Init
        /// <summary>
        /// 卡券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync CouponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();
        #endregion


        /// <summary>
        /// 耗时统计
        /// </summary>
        private Stopwatch sw = new Stopwatch();

        /// <summary>
        /// 刷数据
        /// </summary>
        /// <returns></returns>
        public async Task Flush()
        {
            ConsoleHelper.Log("开始处理，预计耗时 1 分钟");

            await HandleFlush();

            sw.Stop();
            ConsoleHelper.Log($"全部处理完成，总共耗时 {sw.Elapsed.TotalSeconds} 秒");
        }

        /// <summary>
        /// 刷数据处理
        /// </summary>
        /// <returns></returns>
        public async Task HandleFlush()
        {
            try
            {
                #region 读取 excel 内容到 DataTable 中
                DataTable table = ExcelHelper.ReadExcel();
                sw.Restart();
                if (table == null || table.Rows.Count == 0)
                {
                    ConsoleHelper.Log("指定excel中未获取到内容，请检查后重试");
                    return;
                }
                List<CouponUseModel> couponUseList = Mc.CardVoucher.Entity.ModelConvertHelper<CouponUseModel>.ConvertToModel(table);
                #endregion

                ConsoleHelper.Log($"本次共从 excel 中获取到 {couponUseList.Count} 条数据");
                if (couponUseList == null || couponUseList.Count == 0)
                {
                    return;
                }

                //数据剔除（排序是因为有的人用过一次后又用过了，同一个券码以第二次使用的时间为准）
                couponUseList = couponUseList.Where(x => x.ParkOrderStatus == 3).OrderBy(x => x._id).ToList();
                ConsoleHelper.Log($"经过剔除后，实际还剩下 {couponUseList.Count} 条数据");
                if (couponUseList.Count == 0)
                {
                    return;
                }

                //券核销处理
                ConsoleHelper.Log("开始处理券核销数据");
                List<CardVoucherInfo> couponList = await HandleCouponUse(couponUseList);
                ConsoleHelper.Log($"券核销处理完成，本次实际共处理 {couponList.Count} 张券");
                if (couponList.Count == 0)
                {
                    return;
                }

                //将处理结果导出到Excel中
                ConsoleHelper.Log("开始已处理的券数据导出到excel");
                Mc.CardVoucher.Entity.Util.ExportExcel(couponList, AppContext.BaseDirectory, "CouponList.xls");
                ConsoleHelper.Log("Excel导出完成，就在当前目录中（文件名：CouponList.xlsx），快去查看吧");

            }
            catch (Exception ex)
            {
                ConsoleHelper.Log(ex.ToString());
            }
        }

        /// <summary>
        /// 处理券核销
        /// </summary>
        /// <param name="couponUseList"></param>
        /// <returns></returns>
        private async Task<List<CardVoucherInfo>> HandleCouponUse(List<CouponUseModel> couponUseList)
        {
            int sumCount = 0;

            List<CardVoucherInfo> couponList = new List<CardVoucherInfo>(couponUseList.Count);

            foreach (CouponUseModel useModel in couponUseList)
            {
                sumCount++;
                if (sumCount % 1000 == 0)
                {
                    ConsoleHelper.Log($"已经处理完成 {sumCount} 条数据");
                }

                List<string> vcodeList = SplitVcode(useModel.CustomFeeIDs11);

                DateTime useTime = GetUseTime(useModel);
                foreach (string vcode in vcodeList)
                {
                    CardVoucherInfo coupon = await CouponRepAsync.UpdateUseStateByVCode(useModel.UID, vcode, useTime, useModel._id.ToString());
                    if (coupon != null)
                    {
                        couponList.Add(coupon);
                    }
                }
            }

            return couponList;
        }

        /// <summary>
        /// 券码分割成集合
        /// </summary>
        /// <param name="customFeeIDs"></param>
        /// <returns></returns>
        private List<string> SplitVcode(string customFeeIDs)
        {
            if (string.IsNullOrWhiteSpace(customFeeIDs))
            {
                return new List<string>();
            }

            return customFeeIDs.Split(",").ToList();
        }


        /// <summary>
        /// 获取核销时间
        /// </summary>
        /// <param name="useModel"></param>
        /// <returns></returns>
        private DateTime GetUseTime(CouponUseModel useModel)
        {
            if (!string.IsNullOrWhiteSpace(useModel.PayTime))
            {
                return ConvertToDateTime(useModel.PayTime);
            }

            return ConvertToDateTime(useModel.CreateTime);
        }

        /// <summary>
        /// 将字符串转换为DateTime
        /// </summary>
        /// <param name="timeStr"></param>
        /// <returns></returns>
        private DateTime ConvertToDateTime(string timeStr)
        {
            timeStr = timeStr.Replace("\"", "");
            return DateTime.Parse(timeStr);
        }
    }


    /// <summary>
    /// 券核销实体
    /// </summary>
    public class CouponUseModel
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public long _id { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 券码，多个用,分割
        /// </summary>
        public string CustomFeeIDs11 { get; set; }

        /// <summary>
        /// 3处理，其它不管
        /// </summary>
        public int ParkOrderStatus { get; set; }

        /// <summary>
        /// 订单支付时间，没有用创建时间（格式问题，不能用DateTime接收）
        /// </summary>
        public string PayTime { get; set; }

        /// <summary>
        /// 订单创建时间（格式问题，不能用DateTime接收）
        /// </summary>
        public string CreateTime { get; set; }
    }
}
