using Mc.Coupon.API.HostCore.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Raven.Rpc.Tracing.WebHost;

namespace Mc.Coupon.API.UnitTest
{
    [TestClass]
    public class Startup
    {
        /// <summary>
        /// 程序集加载时，统一初始化
        /// 注：如果使用 OrderTest则不会调用此方法（不知原因），所以改为InitForClass
        /// </summary>
        [AssemblyInitialize]
        public static void InitForAssembly(TestContext context)
        {
            Init();
        }

        ///// <summary>
        ///// 仅执行一次
        ///// </summary>
        //private static bool IsInit = false;
        //public static void InitForClass()
        //{
        //    if (IsInit) { return; }

        //    Init();

        //    IsInit = true;
        //}



        private static void Init()
        {

            TracingConfig.UseTracingContext(new Raven.Rpc.Tracing.Record.TracingRecordKafka(WebConfig.TracingLogKafkaBroker),
                WebConfig.SystemID,
                WebConfig.SystemName,
                WebConfig.EnvironmentType.ToString()
                );

            // TODO: 增加服务注册
            //builder.Services.AddStagingService(builder.Configuration);
            //builder.Services.AddRepositoryContainer();

            //初始化接口客户端
            ServiceCoreConfig.InitShardServiceClient();

        }
    }
}
