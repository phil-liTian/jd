using System;

namespace Mc.CardVoucher.TaskService
{
    /// <summary>
    /// 生成微信临时带参二维码服务
    /// </summary>
    public class GenerateQrCodeHandle : Handle
    {
        #region GetInstance

        private static Lazy<GenerateQrCodeHandle> _instance = new Lazy<GenerateQrCodeHandle>(() => new GenerateQrCodeHandle("【生成微信临时带参二维码服务】"));

        public static GenerateQrCodeHandle GetInstance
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
        private GenerateQrCodeHandle(string serverName)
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
            get { return ProcessGenerateQrCodeData; }
        }

        /// <summary>
        /// 调用方法
        /// </summary>
        public void ProcessGenerateQrCodeData()
        {
            try
            {
                //Log4Helper.GetInstance.Info("生成微信临时带参二维码任务开始执行");
                GenerateQRCodeService es = new GenerateQRCodeService();
                es.Invok();
            }
            catch { }
        }
    }
}
