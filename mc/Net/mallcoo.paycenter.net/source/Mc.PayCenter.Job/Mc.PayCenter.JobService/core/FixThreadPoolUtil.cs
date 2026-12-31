namespace Mc.PayCenter.JobService.core
{
    public class FixThreadPoolUtil
    {
        List<Task> _taskList = new List<Task>();
        int taskCapcity;
        ReaderWriterLock _rwlock = new ReaderWriterLock();
        int lockTimeout = 1000;

        public FixThreadPoolUtil(int _taskCapcity, int _lockTimeout)
        {
            taskCapcity = _taskCapcity;
            lockTimeout = _lockTimeout;
        }

        public void AddQueue(Action action)
        {
            var task = Task.Run(action);
            _rwlock.AcquireWriterLock(lockTimeout);
            try
            {
                _taskList.Add(task);
            }
            finally
            {
                _rwlock.ReleaseWriterLock();
            }
            if (GetTaskCount() > taskCapcity)
            {
                //阻塞等待任何一个或多个任务完成
                Task.WaitAny(GetTaskArray());
                //从列表中移除完成的任务
                RemoveCompleteTask();
            }
        }
        /// <summary>
        /// 移除已经完成的任务
        /// </summary>
        private void RemoveCompleteTask()
        {
            _rwlock.AcquireWriterLock(lockTimeout);
            try
            {
                _taskList.RemoveAll(t => t.Status == TaskStatus.RanToCompletion);
            }
            finally
            {
                _rwlock.ReleaseWriterLock();
            }
        }

        private int GetTaskCount()
        {
            _rwlock.AcquireReaderLock(lockTimeout);
            try
            {
                return _taskList.Count;
            }
            finally
            {
                _rwlock.ReleaseReaderLock();
            }
        }

        private Task[] GetTaskArray()
        {
            _rwlock.AcquireReaderLock(lockTimeout);
            try
            {
                return _taskList.ToArray();
            }
            finally
            {
                _rwlock.ReleaseReaderLock();
            }
        }
    }
}
