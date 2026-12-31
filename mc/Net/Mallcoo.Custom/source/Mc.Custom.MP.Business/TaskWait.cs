using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{

    public class ActionParallel
    {
        public ActionParallel(Task Exec)
        {
            this.Exec = Exec;
            status =  TaskStatus.Created;
            action = async (ac) =>
             {
                 status =  TaskStatus.Running;
                 try
                 {
                     await ac;
                     status = TaskStatus.RanToCompletion;
                     if (ExecEd != null)
                     {
                         await ExecEd;
                     }
                 }
                 catch (Exception ex)
                 {
                     status = TaskStatus.Faulted;
                 }

             };
        }
        public Action<Task> action { private set; get; }
        public Task Exec { get; set; }
        public Task ExecEd { get; set; }
        public TaskStatus status { private set; get; }
        public async void Run()
        {
            action.Invoke(Exec);
        }
    }
    /// <summary>
    /// 批量任务帮助
    /// </summary>
    public class TaskWait
    {
        public TaskWait()
        {
            AllTask = new ConcurrentBag<ActionParallel>();
            OneTime = 10;
        }
        /// <summary>
        /// 所有的Task
        /// </summary>
        private ConcurrentBag<ActionParallel> AllTask { get; set; }
        private int runend = 0;
        /// <summary>
        /// 一次同事执行几个task
        /// </summary>
        public int OneTime { get; set; }

        /// <summary>
        /// 开始执行
        /// </summary>
        public void Run()
        {
            AllTask.Take(OneTime).ToList().ForEach(t =>
            {
                t.Run();
            });
        }
        /// <summary>
        /// 添加任务
        /// </summary>
        /// <param name="task"></param>
        public void AddTask(ActionParallel task)
        {
            task.ExecEd = Task.Run(() =>
            {
                lock (this)
                {
                    runend += 1;
                    var t= AllTask.FirstOrDefault(x => x.status == TaskStatus.Created);
                    if (t != null)
                    {
                        t.Run();
                    }
                }
            });
            AllTask.Add(task);
        }
        public void Wait()
        {
            while(runend != AllTask.Count)
            {
                Thread.Sleep(500);
            }
            return;
        }
    }
}
