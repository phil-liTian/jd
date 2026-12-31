using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Core.Order.UserExportTask
{
    public class JoinRecordListHandle : Handle
    {
        #region GetInstance

        private static Lazy<JoinRecordListHandle> _instance = new Lazy<JoinRecordListHandle>(() => new JoinRecordListHandle("用户导出参与记录任务"));

        public static JoinRecordListHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private JoinRecordListHandle(string serverName)
            : base(serverName, 10000)
        { }

        protected override Action ProcessWorkAction
        {
            get
            {
                return ProcessWork;
            }
        }

        private new void ProcessWork()
        {
            JoinRecordListTask.GetInstance.ExportJoinRecordList().Wait();
        }

        protected override Action StopCheckAction
        {
            get
            {
                return null;
            }
        }

    }
}
