using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService
{
    public class CallBackQrCodeHandle:Handle
    {
        #region GetInstance

        private static Lazy<CallBackQrCodeHandle> _instance = new Lazy<CallBackQrCodeHandle>(() => new CallBackQrCodeHandle("【回调临时带参二维码服务】"));

        public static CallBackQrCodeHandle GetInstance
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
        private CallBackQrCodeHandle(string serverName)
            : base(serverName)
        {
        }

        /// <summary>
        /// 获取执行间隔
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromMilliseconds(ConfigHelper.CallGenerateCodeTime);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessGenerateQrCodeData; }
        }

        /// <summary>
        /// 调用方法
        /// </summary>
        public void ProcessGenerateQrCodeData()
        {
            try
            {
                CallBackQRCodeService es = new CallBackQRCodeService();
                es.Invok();
            }
            catch { }
        }
    }
}
