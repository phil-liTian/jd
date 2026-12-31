using Mc.Promotion.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Core.Test
{
    /// <summary>
    /// 测试定时任务
    /// </summary>
    public class TestService
    {
        #region 初始化

        private static Service.TestService testService = new Service.TestService();

        #endregion

        #region 启动

        public async System.Threading.Tasks.Task Start()
        {
            var r = await testService.GetTest(new TestRequest() { ID = 1 });
            //Mc.Log.Log4Helper.GetInstance.Info("Test消息测试，当前时间是：{0}", DateTime.Now);
        }

        #endregion
    }
}
