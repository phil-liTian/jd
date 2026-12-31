using Mc.CardVoucher.ControlSystem.Repository;
using Mc.CardVoucher.ControlSystem.Util;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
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
    /// 新城券明细导出
    /// </summary>
    public class CouponExport
    {
        #region GetInstance
        private static Lazy<CouponExport> _lazy = new Lazy<CouponExport>(() => { return new CouponExport(); });
        public static CouponExport GetInstance => _lazy.Value;
        private CouponExport() { }
        #endregion

        #region Init
        /// <summary>
        /// 券明细异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync couponRepo = RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 猫酷券模板异步仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync couponRuleRepo = RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();

        /// <summary>
        /// 投放渠道表异步仓储
        /// </summary>
        private PutInChannelRepositoryAsync picRepo = RepositoryContainer.Resolve<PutInChannelRepositoryAsync>();
        #endregion


        /// <summary>
        /// 每批次获取的券数量
        /// </summary>
        private int COUPON_LIMIT = 1000;

        public async Task Export()
        {
            ConsoleHelper.Log("开始导出数据，如果数据有问题会记录在当前目录的log日志文件中，执行完成可进去查看");
            string tempPath = AppDomain.CurrentDomain.BaseDirectory + "Export/";
            DataTable table = CreateTable();
            List<PutInChannel> picList = await picRepo.GetAllList();

            var watch = Stopwatch.StartNew();
            int sumCount = 0;
            //当前批次最大ID（分页）
            long maxId = 0;
            ConsoleHelper.Log("开始查询并处理数据");
            for (int i = 0; i < 10000; i++)
            {
                ConsoleHelper.Log("开始处理 第 {0} 页数据", i + 1);
                DateTime couponStartTime = DateTime.Now;
                List<CardVoucherInfo> couponList = await couponRepo.XinCheng_GetListByUnExpire(maxId, COUPON_LIMIT);
                ConsoleHelper.Log("本次获取 couponList 共获取到 {0} 条数据，共耗时 {1} 秒", couponList.Count, (DateTime.Now - couponStartTime).TotalSeconds);
                if (couponList.Count == 0)
                {
                    break;
                }
                maxId = couponList.Max(x => x.ID);

                //处理当前批次数据
                await HandleCouponList(couponList, picList, table);

                //Table导出
                table = TableExport(table, tempPath, 50000);

                sumCount += couponList.Count;
            }
            ConsoleHelper.Log("数据查询并处理完成，本次共查询到 {0} 条数据", sumCount);
            //Table导出
            table = TableExport(table, tempPath, 0);

            watch.Stop();
            ConsoleHelper.Log("恭喜，全部导出完成，导出文件就存放在当前目录的“{0}”中，共耗时 {1} 秒", tempPath, watch.Elapsed.TotalSeconds);
        }

        /// <summary>
        /// 导出到excel中
        /// </summary>
        /// <param name="tempPath"></param>
        /// <param name="table"></param>
        /// <returns></returns>
        internal void ExportExcel(string tempPath, DataTable table)
        {
            //Excel文件名称
            string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
            try
            {
                //导出Excel
                Mc.CardVoucher.Entity.Util.ExportExcel(table, tempPath, fileName);
            }
            catch (Exception ex)
            {
                ConsoleHelper.Log("导出Excel报错，错误信息：{0}", ex.ToString());
            }
        }

        /// <summary>
        /// Table导出
        /// </summary>
        /// <param name="table"></param>
        /// <param name="tempPath"></param>
        /// <param name="maxCount"></param>
        /// <returns></returns>
        internal DataTable TableExport(DataTable table, string tempPath, int maxCount)
        {
            if (table.Rows.Count == 0 || table.Rows.Count < maxCount)
            {
                return table;
            }

            //导出excel
            ExportExcel(tempPath, table);
            //导出后重置table
            return CreateTable();
        }

        /// <summary>
        /// 处理本批次券数据
        /// </summary>
        /// <param name="couponList"></param>
        /// <param name="picList"></param>
        /// <param name="table"></param>
        /// <returns></returns>
        internal async Task HandleCouponList(List<CardVoucherInfo> couponList, List<PutInChannel> picList, DataTable table)
        {
            IEnumerable<long> ruleIDs = couponList.Select(x => x.CardVoucherRuleID);
            DateTime ruleStartTime = DateTime.Now;
            List<CardVoucherRule> ruleList = await couponRuleRepo.GetListByIds(ruleIDs);
            ConsoleHelper.Log("本次获取 ruleList 共获取到 {0} 条数据，共耗时 {1} 秒", ruleList.Count, (DateTime.Now - ruleStartTime).TotalSeconds);

            //生成DataTable
            foreach (CardVoucherInfo coupon in couponList)
            {
                CardVoucherRule rule = ruleList.FirstOrDefault(x => x.ID == coupon.CardVoucherRuleID);
                PutInChannel pic = picList.FirstOrDefault(x => x.ID == coupon.PutInChannelID);
                if (rule == null || pic == null)
                {
                    ConsoleHelper.Log("未获取到券对应的券模板或者渠道，券ID：{0}，券码：{1}", coupon.ID, coupon.VCode);
                    continue;
                }

                DataRow row = table.NewRow();
                row["广场 id"] = coupon.MallID;
                row["广场名称"] = coupon.MallName;
                row["券码"] = coupon.VCode;
                row["商场券模板编号"] = rule.RuleNo;
                row["券名称"] = coupon.Name;
                row["券类型"] = coupon.Type.Description();
                row["有效期类型"] = rule.IndateType.Description();
                row["有效期开始时间"] = coupon.EnableTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["有效期结束时间"] = coupon.OverdueTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["会员手机号"] = coupon.Mobile;
                row["发券时间"] = coupon.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["发券业务ID"] = coupon.ThirdPartyID;
                row["发券业务名称"] = coupon.ThirdPartyName;

                row["获取方式（免费领取/付费购买/积分兑换）"] = "";
                /*row["购买的实付金额"] = "";
                row["兑换的积分值"] = "";*/

                row["二级渠道ID"] = coupon.ThirdPartyItemID;
                row["三级渠道ID"] = coupon.BussinessID;
                row["发券业务类型"] = pic.Name;

                row["PICID"] = coupon.PutInChannelID;
                row["Type"] = coupon.Type;

                table.Rows.Add(row);
            }
        }

        /// <summary>
        /// 创建一个DataTable
        /// </summary>
        /// <returns></returns>
        internal DataTable CreateTable()
        {
            DataTable table = new DataTable();

            table.Columns.Add("广场 id", typeof(long));
            table.Columns.Add("广场名称", typeof(string));
            table.Columns.Add("券码", typeof(string));
            table.Columns.Add("商场券模板编号", typeof(string));
            table.Columns.Add("券名称", typeof(string));
            table.Columns.Add("券类型", typeof(string));
            table.Columns.Add("有效期类型", typeof(string));
            table.Columns.Add("有效期开始时间", typeof(string));
            table.Columns.Add("有效期结束时间", typeof(string));
            table.Columns.Add("会员手机号", typeof(string));
            table.Columns.Add("发券时间", typeof(string));
            table.Columns.Add("发券业务ID", typeof(string));
            table.Columns.Add("发券业务名称", typeof(string));

            table.Columns.Add("获取方式（免费领取/付费购买/积分兑换）", typeof(string));
            table.Columns.Add("购买的实付金额", typeof(double));
            table.Columns.Add("兑换的积分值", typeof(double));

            table.Columns.Add("二级渠道ID", typeof(string));
            table.Columns.Add("三级渠道ID", typeof(string));
            table.Columns.Add("发券业务类型", typeof(string));

            table.Columns.Add("PICID", typeof(int));
            table.Columns.Add("Type", typeof(int));

            return table;
        }
    }
}
