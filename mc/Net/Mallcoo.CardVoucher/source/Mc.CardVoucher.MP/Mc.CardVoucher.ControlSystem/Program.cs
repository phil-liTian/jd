using Mallcoo.Extensions.Hosting;
using Mc.CardVoucher.ControlSystem.Flush;
using Mc.CardVoucher.ControlSystem.Statistics;
using Mc.CardVoucher.ControlSystem.XinCheng;
using Mc.CardVoucher.TaskService;
using Mc.CardVoucher.TaskService.Statistics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MongoDB.Repository;
using Microsoft.AspNetCore.Hosting;
using System;
using Microsoft.AspNetCore.Builder;

namespace Mc.CardVoucher.ControlSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            IHost host = Host.CreateDefaultBuilder(args)
            .ConfigureMallcooHosting(options =>
            {
                options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
            })
            .ConfigureServices(services =>
            {
                //初始化相关配置及启动项
                StartInit();
                services.AddRepositoryContainer("Mc.CardVoucher.ControlSystem");
                services.AddRepositoryContainer("Mc.CardVoucher.MP.Repository");
            })
            .ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.Configure(app =>
                {
                    app.UseMallcooHandler(options =>
                    {
                    });
                    app.UseRouting();
                });
            })
            .Build();



            Flush();
        }

        /// <summary>
        /// 刷数据
        /// </summary>
        private static void Flush()
        {
            //用户操作提示
            int optInt = GetUserOpt();

            //用户输入操作调用
            SwitchOpt(optInt);

            Console.WriteLine("三次回车后将重新开始下次操作");
            Console.ReadLine();
            Console.ReadLine();
            Console.ReadLine();

            Flush();
        }

        #region 获取用户输入
        /// <summary>
        /// 获取用户输入
        /// </summary>
        /// <returns></returns>
        private static int GetUserOpt()
        {
            //展示操作给用户
            ShowTips();

            var opt = Console.ReadLine();
            int optInt = 0;
            if (!int.TryParse(opt, out optInt))
            {
                Console.WriteLine("请输入有效数字");
                return 0;
            }

            return optInt;
        }
        #endregion

        #region 展示用户输入提示
        /// <summary>
        /// 展示用户输入提示
        /// </summary>
        private static void ShowTips()
        {
            Console.WriteLine("欢迎使用卡券项目控制系统，请仔细阅读相关提示并按照其要求使用功能，谢谢！");
            Console.WriteLine("请选择您要使用的功能：（输入功能前面的数字并按回车键确认）");
            Console.WriteLine();
            /*Console.WriteLine("......................................");
            Console.WriteLine("1. 券2.0核销统计刷数据");
            Console.WriteLine("......................................");
            Console.WriteLine("2. 刷开放平台核销券核销对象数据");
            Console.WriteLine("......................................");
            Console.WriteLine("3. 刷2.0统计的重复数据（Only字段）");
            Console.WriteLine("......................................");
            Console.WriteLine("4. 将每日和每人统计数量小于0的全部刷新成0");
            Console.WriteLine("......................................");
            Console.WriteLine("5. 每人领取数量去重（UserGetCouponRecord表）");
            Console.WriteLine("......................................");
            Console.WriteLine("6. 将所有未过期的卡券刷入 待过期卡券任务表 中");
            Console.WriteLine("......................................");
            Console.WriteLine("7. 将所有待补全用户信息的卡券刷入 待补全用户信息任务表 中");
            Console.WriteLine("......................................");
            Console.WriteLine("8. 每人每日领取数量去重（UserEDGetCouponRecord表）");
            Console.WriteLine("......................................");
            Console.WriteLine("9. 刷新已领取但没有领取时间的数据");
            Console.WriteLine("......................................");
            Console.WriteLine("10. 刷新已核销但被自动过期掉的卡券数据");
            Console.WriteLine("......................................");
            Console.WriteLine("11. 刷新有效期有问题的券数据");
            Console.WriteLine("......................................");
            Console.WriteLine("12. 给没有 商场Logo 的券模板 刷上其对应商场的Logo ");
            Console.WriteLine("......................................");
            Console.WriteLine("13. 表格中指定用户合并 ");
            Console.WriteLine("......................................");
            Console.WriteLine("14. 券 新增“更新时间”字段 刷新 ");
            Console.WriteLine("......................................");
            Console.WriteLine("15. 券反合并（之前用户那边合并错用户了） ");
            Console.WriteLine("......................................");
            Console.WriteLine("16. 根据Excel中券码作废指定券");
            Console.WriteLine("......................................");
            Console.WriteLine("17. 更新后台发券表MPCouponRule表中PICMList的CardVoucherID");
            Console.WriteLine("......................................");
            Console.WriteLine("18. 删除券过期任务中对应不上券的过期任务");
            Console.WriteLine("......................................");
            Console.WriteLine("19. 刷新微信券的领取时间");
            Console.WriteLine("......................................");
            Console.WriteLine("20. 将所有没有激活状态的券模板置为已激活");
            Console.WriteLine("......................................");
            Console.WriteLine("21. 将excel中的云闪付券状态刷到数据库中");
            Console.WriteLine("......................................");
            Console.WriteLine("22. 将指定用户合并excel中的用户的会员卡号补全");
            Console.WriteLine("......................................");
            Console.WriteLine("23. 导出新城券明细数据");
            Console.WriteLine("......................................");
            Console.WriteLine("24. 刷新新城券明细过期时间");
            Console.WriteLine("......................................");
            Console.WriteLine("25. P1岭南站停车场券数据核销处理");
            Console.WriteLine("......................................");
            Console.WriteLine("26. 从excel中比对发布系统项目和tracing站点");
            Console.WriteLine("......................................");
            Console.WriteLine("27. 将指定时间内核销又撤销核销过的券明细数据导出到excel表格");*/
            Console.WriteLine("......................................");
            Console.WriteLine("28. 从excel中获取所有的已作废的券并将其变更为删除");

            Console.WriteLine();
            Console.WriteLine("请选择您要进行的操作！");
        }
        #endregion

        #region 选择对应处理程序
        /// <summary>
        /// 选择对应处理程序
        /// </summary>
        /// <param name="optInt">用户操作</param>
        private static void SwitchOpt(int optInt)
        {
            switch (optInt)
            {
                case 1:
                    Console.WriteLine("抱歉，该功能已下线");
                    //VerifyStatisticsService.GetInstance.ComplementV2VerifyStatistics().Wait();
                    break;
                case 2:
                    Console.WriteLine("抱歉，该功能已下线");
                    //OpenVerfyService.GetInstance.OperatData().Wait();
                    break;
                case 3:
                    Console.WriteLine("抱歉，该功能已下线");
                    //FlushRepeatService.GetInstance.FlushStatisticsRepeat().Wait();
                    break;
                case 4:
                    Console.WriteLine("抱歉，该功能已下线");
                    //GetCouponRecordService.GetInstance.FlushCount().Wait();
                    break;
                case 5:
                    Console.WriteLine("抱歉，该功能已下线");
                    //UserGetCouponRecordService.GetInstance.Distinct().Wait();
                    break;
                case 6:
                    Console.WriteLine("抱歉，该功能已下线");
                    //CouponExpireFlush.GetInstance.FlushExpire().Wait();
                    break;
                case 7:
                    Console.WriteLine("抱歉，该功能已下线");
                    //CouponUserComplementFlush.GetInstance.FlushUserComplement().Wait();
                    break;
                case 8:
                    Console.WriteLine("抱歉，该功能已下线");
                    //UserEDGetCouponRecordService.GetInstance.Distinct().Wait();
                    break;
                case 9:
                    Console.WriteLine("抱歉，该功能已下线");
                    //CouponReceiveTimeFlush.GetInstance.Flush().Wait();
                    break;
                case 10:
                    Console.WriteLine("抱歉，该功能已下线");
                    //CouponExpireStateFlush.GetInstance.Flush().Wait();
                    break;
                case 11:
                    Console.WriteLine("抱歉，该功能已下线");
                    //CouponOverTimeFlush.GetInstance.FlushOverTime().Wait();
                    break;
                case 12:
                    Console.WriteLine("抱歉，该功能已下线");
                    //CouponRuleLogoFlush.GetInstance.FlushLogo().Wait();
                    break;
                case 13:
                    Console.WriteLine("抱歉，该功能已下线");
                    //CouponMergeFlush.GetInstance.Flush().Wait();
                    break;
                case 14:
                    Console.WriteLine("抱歉，该功能已下线");
                    //CouponInfoUpdateTimeFlush.GetInstance.FlushUpdateTime().Wait();
                    break;
                case 15:
                    Console.WriteLine("抱歉，该功能已下线");
                    //CouponMergeReverseFlush.GetInstance.MergeRevrseFlush().Wait();
                    break;
                case 16:
                    Console.WriteLine("抱歉，该功能已下线");
                    //CouponAbolishFlush.GetInstance.Flush().Wait();
                    break;
                case 17:
                    Console.WriteLine("抱歉，该功能已下线");
                    //MPCouponRulePICMListFlush.GetInstance.FlushPICMList().Wait();
                    break;
                case 18:
                    Console.WriteLine("抱歉，该功能已下线");
                    //CouponExpireInexistenceFlush.GetInstance.FlushInexistence().Wait();
                    break;
                case 19:
                    Console.WriteLine("抱歉，该功能已下线");
                    //CouponWxReceiveTimeFlush.GetInstance.Flush().Wait();
                    break;
                case 20:
                    Console.WriteLine("抱歉，该功能已下线");
                    //RuleActiveStatusFlush.GetInstance.Flush().Wait();
                    break;
                case 21:
                    Console.WriteLine("抱歉，该功能已下线");
                    //YunShanFuCouponUseFlush.GetInstance.Flush().Wait();
                    break;
                case 22:
                    Console.WriteLine("抱歉，该功能已下线");
                    //CouponMergeUserComplementFlush.GetInstance.Flush().Wait();
                    break;
                case 23:
                    Console.WriteLine("抱歉，该功能已下线");
                    //CouponExport.GetInstance.Export().Wait();
                    break;
                case 24:
                    Console.WriteLine("抱歉，该功能已下线");
                    //CouponExpireFlush.GetInstance.Flush().Wait();
                    break;
                case 25:
                    Console.WriteLine("抱歉，该功能已下线");
                    //CouponUseForExcelFlush.GetInstance.Flush().Wait();
                    break;
                case 26:
                    Console.WriteLine("抱歉，该功能已下线");
                    //TracingSystemContainer.GetInstance.Flush().Wait();
                    break;
                case 27:
                    Console.WriteLine("抱歉，该功能已下线");
                    //CouponUseFouCancelUseExportExcel.GetInstance.Export().Wait();
                    break;
                case 28:
                    CouponDeleteByInvalidExcelFlush.GetInstance.Flush().Wait();
                    break;
                default:
                    Console.WriteLine("未找到对应的操作（输入操作前面的数字，并按回车键确认就行）");
                    break;
            }
        }
        #endregion



        //程序启动 初始化
        private static void StartInit()
        {
            //初始化[Log4本地日志记录工具]
            Mallcoo.Extensions.NLogFactory.Init();

            //初始化用户中心接口
            var userRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(System.Configuration.ConfigurationManager.AppSettings["Service_User"]);
            Mc.ClientUser.Service.Client.APIClient.Init(userRpc);
        }
    }
}
