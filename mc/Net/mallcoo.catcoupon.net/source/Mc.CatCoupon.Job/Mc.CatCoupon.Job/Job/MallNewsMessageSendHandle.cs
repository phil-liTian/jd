using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Mc.CatCoupon.Job
{
    public class MallNewsMessageSendHandle : Handle
    {
        #region GetInstance

        private static Lazy<MallNewsMessageSendHandle> _instance =
            new Lazy<MallNewsMessageSendHandle>(() => new MallNewsMessageSendHandle("【券过期消息推送服务】"));

        public static MallNewsMessageSendHandle GetInstance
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
        private MallNewsMessageSendHandle(string serverName)
            : base(serverName)
        {

        }

        /// <summary>
        /// 获取执行间隔
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromMilliseconds(ConfigHelper.MallNewsMessageSendTaskTime);

        }

        protected override Action ProcessWorkAction
        {
            get { return MallNewsMessageSend; }

        }

        /// <summary>
        /// 调用方法
        /// </summary>
        public void MallNewsMessageSend()
        {
            try
            {
                MallNewsMessageSendService.GetInstance.SendMessage().Wait();
            }
            catch (Exception ex)
            {
                Util.Log.Info("MallNewsMessageSendHandle Error，Message：{0}", ex.ToString());
            }

        }
    }
}
