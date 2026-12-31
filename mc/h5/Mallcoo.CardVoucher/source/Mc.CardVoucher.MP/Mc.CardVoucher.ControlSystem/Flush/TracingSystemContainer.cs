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
    /// 从excel中比对发布系统项目和tracing站点 工具
    /// </summary>
    public class TracingSystemContainer
    {
        #region GetInstance
        private static Lazy<TracingSystemContainer> lazy = new Lazy<TracingSystemContainer>(() => { return new TracingSystemContainer(); });
        private TracingSystemContainer() { }

        public static TracingSystemContainer GetInstance => lazy.Value;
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
                Console.WriteLine("请输入发布系统文件");
                DataTable table = ExcelHelper.ReadExcel();
                if (table == null || table.Rows.Count == 0)
                {
                    ConsoleHelper.Log("指定excel中未获取到内容，请检查后重试");
                    return;
                }
                List<PubSystem> pubSystemList = Mc.CardVoucher.Entity.ModelConvertHelper<PubSystem>.ConvertToModel(table);

                Console.WriteLine("请输入Tracing系统文件");
                DataTable table2 = ExcelHelper.ReadExcel();
                sw.Restart();
                if (table2 == null || table2.Rows.Count == 0)
                {
                    ConsoleHelper.Log("指定excel中未获取到内容，请检查后重试");
                    return;
                }
                List<TracingSystem> tracingSystemList = Mc.CardVoucher.Entity.ModelConvertHelper<TracingSystem>.ConvertToModel(table2);
                #endregion

                ConsoleHelper.Log($"本次共从 excel 中获取到 {pubSystemList.Count} 条发布系统项目数据， {tracingSystemList.Count} 条Tracing系统项目数据");
                if (pubSystemList == null || pubSystemList.Count == 0 || tracingSystemList == null || tracingSystemList.Count == 0)
                {
                    return;
                }

                //分割字符串
                foreach (var tracingSystem in tracingSystemList)
                {
                    tracingSystem.DomainList = SplitVcode(tracingSystem.Domain);
                    tracingSystem.DomainList.RemoveAll(x => x == "mp.mallcoo.cn" || x == "m.mallcoo.cn");
                }

                //数据匹配
                foreach (var pubSystem in pubSystemList)
                {
                    foreach (var tracingSystem in tracingSystemList)
                    {
                        if (pubSystem.ProjectName.Equals(tracingSystem.SystemID, StringComparison.OrdinalIgnoreCase)
                            || pubSystem.ProjectCode.Equals(tracingSystem.SystemID, StringComparison.OrdinalIgnoreCase)
                            || pubSystem.ProductUrl.Equals(tracingSystem.SystemID, StringComparison.OrdinalIgnoreCase))
                        {
                            pubSystem.TracingSystemID = tracingSystem.SystemID;
                            pubSystem.TracingSystemName = tracingSystem.SystemName;
                            break;
                        }

                        if (tracingSystem.DomainList.Contains(pubSystem.ProjectName)
                            || tracingSystem.DomainList.Contains(pubSystem.ProjectCode)
                            || tracingSystem.DomainList.Contains(pubSystem.ProductUrl))
                        {
                            pubSystem.TracingSystemID = tracingSystem.SystemID;
                            pubSystem.TracingSystemName = tracingSystem.SystemName;
                            break;
                        }
                    }
                }

                //将处理结果导出到Excel中
                ConsoleHelper.Log("开始已处理的券数据导出到excel");
                Mc.CardVoucher.Entity.Util.ExportExcel(pubSystemList, AppContext.BaseDirectory, "PubSystemList.xls");
                ConsoleHelper.Log("Excel导出完成，就在当前目录中（文件名：PubSystemList.xlsx），快去查看吧");

            }
            catch (Exception ex)
            {
                ConsoleHelper.Log(ex.ToString());
            }
        }

        /// <summary>
        /// 字符串分割成集合
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        private List<string> SplitVcode(string str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return new List<string>();
            }

            return str.Split(";").ToList();
        }
    }


    /// <summary>
    /// 发布系统项目
    /// </summary>
    public class PubSystem
    {
        public long _id { get; set; }

        public string ProjectName { get; set; }

        public string ProjectCode { get; set; }

        public string VSVersion { get; set; }

        public string ProductUrl { get; set; }

        public string IsK8s { get; set; }

        public string IsDel { get; set; }

        public string IsDirectoryAgent { get; set; }

        public string UrlPath { get; set; }

        public string TracingSystemID { get; set; }

        public string TracingSystemName { get; set; }
    }

    /// <summary>
    /// Tracing系统项目
    /// </summary>
    public class TracingSystem
    {
        public string _id { get; set; }

        public string SystemID { get; set; }

        public string SystemName { get; set; }

        public string Person { get; set; }

        /// <summary>
        /// 多个用“;”分割
        /// </summary>
        public string Domain { get; set; }

        /// <summary>
        /// 分割后的域名
        /// </summary>
        public List<string> DomainList { get; set; }
    }
}
