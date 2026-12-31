using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.PDFTaskService
{
    public class CreatePDFHandle : Handle
    {
        #region GetInstance

        private static Lazy<CreatePDFHandle> _instance = new Lazy<CreatePDFHandle>(() => new CreatePDFHandle("CreatePDFHandle"));

        public static CreatePDFHandle GetInstance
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
        private CreatePDFHandle(string serverName)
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
            get { return ProcessCreatePDFData; }
        }

        /// <summary>
        /// 调用方法
        /// </summary>
        public void ProcessCreatePDFData()
        {
            try
            {
                CreatePDFService es = new CreatePDFService();
                es.Start().Wait();
            }
            catch (Exception ex)
            {
            }
        }
    }
}
