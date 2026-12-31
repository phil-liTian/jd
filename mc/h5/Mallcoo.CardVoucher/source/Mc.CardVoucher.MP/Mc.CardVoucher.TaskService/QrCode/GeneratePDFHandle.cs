using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService
{
    public class GeneratePDFHandle : Handle
    {
        #region GetInstance

        private static Lazy<GeneratePDFHandle> _instance = new Lazy<GeneratePDFHandle>(() => new GeneratePDFHandle("GeneratePDF"));

        public static GeneratePDFHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 调用时间点
        /// </summary>
        public TimeSpan[] TaskTimes { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="serverName"></param>
        private GeneratePDFHandle(string serverName)
            : base(serverName)
        {
        }

        /// <summary>
        /// 获取执行间隔
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromMilliseconds(ConfigHelper.GenerateCodePDFTime);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessResetAwardData; }
        }

        /// <summary>
        /// 调用方法
        /// </summary>
        public void ProcessResetAwardData()
        {
            GeneratePDFService es = new GeneratePDFService();
            es.Start().Wait();
        }
    }
}
