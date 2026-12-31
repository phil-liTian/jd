using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.UpdateJoin
{
    /// <summary>
    /// 券模板变更适用商场任务
    /// </summary>
    public class RuleEditJoinPartHandle : Handle
    {
        #region GetInstance

        private static Lazy<RuleEditJoinPartHandle> _instance = new Lazy<RuleEditJoinPartHandle>(() => new RuleEditJoinPartHandle("【券模板变更适用商场任务】"));

        public static RuleEditJoinPartHandle GetInstance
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
        private RuleEditJoinPartHandle(string serverName)
            : base(serverName)
        {

        }

        /// <summary>
        /// 获取执行间隔
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromMilliseconds(ConfigHelper.RuleEditJoinPartTaskTime);
        }

        protected override Action ProcessWorkAction
        {
            get { return Process; }
        }

        /// <summary>
        /// 调用方法
        /// </summary>
        public void Process()
        {
            RuleEditJoinPartService.GetInstance.Start().Wait();
        }
    }
}
