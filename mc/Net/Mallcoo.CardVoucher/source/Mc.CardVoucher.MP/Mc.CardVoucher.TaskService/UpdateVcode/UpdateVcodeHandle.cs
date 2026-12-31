using System;

namespace Mc.CardVoucher.TaskService
{
    /// <summary>
    /// 生成券VCode服务
    /// </summary>
    public class UpdateVcodeHandle : Handle
    {
        #region GetInstance

        private static Lazy<UpdateVcodeHandle> _instance = new Lazy<UpdateVcodeHandle>(() => new UpdateVcodeHandle("【生成券VCode服务】"));

        public static UpdateVcodeHandle GetInstance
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
        private UpdateVcodeHandle(string serverName)
            : base(serverName)
        {
        }

        /// <summary>
        /// 获取执行间隔
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromMilliseconds(ConfigHelper.UpdateVcodeTime);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessUpdateVcode; }
        }

        /// <summary>
        /// 调用方法
        /// </summary>
        public void ProcessUpdateVcode()
        {
            //Log4Helper.GetInstance.Info("生成券VCode任务开始执行");
            UpdateVcodeService ucsService = new UpdateVcodeService();
            ucsService.Start().Wait();
        }
    }
}
