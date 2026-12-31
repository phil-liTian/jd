using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.SendCouponNotice
{
    /// <summary>
    /// 券成功领取 通知推送
    /// </summary>
    public class SendSuccessHandle : Handle
    {
        #region GetInstance

        private static readonly Lazy<SendSuccessHandle> _instance = new Lazy<SendSuccessHandle>(() => new SendSuccessHandle("【券成功领取 消息推送】"));
        public static SendSuccessHandle GetInstance
        {
            get { return _instance.Value; }
        }
        /// <summary>
        /// 私有构造函数
        /// </summary>
        /// <param name="serverName"></param>
        private SendSuccessHandle(string serverName) : base(serverName)
        {
            base.isFirst = false;
        }

        #endregion

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromMilliseconds(ConfigHelper.SendCouponNoticeTime);
        }

        /// <summary>
        /// 执行方法
        /// </summary>
        protected override Action ProcessWorkAction
        {
            get
            {
                return SendSuccessWrok;
            }
        }

        /// <summary>
        /// 券成功领取 消息推送
        /// </summary>
        private void SendSuccessWrok()
        {
            try
            {
                Mallcoo.Extensions.NLogFactory.Instance.Info("SendSuccessHandle Job Start");
                SendSuccessService.GetInstance.Send().Wait();
            }
            catch (Exception ex)
            {
                Mallcoo.Extensions.NLogFactory.Instance.Info("SendSuccessHandle Error，Message：{0}", ex.ToString());
            }
        }
    }
}
