using Quartz;
using Quartz.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskWorkerService.QuartzJobs
{
    public class TriggerFactory
    {
        private readonly ILogger<QuartzService> _logger;
        public TriggerFactory(ILogger<QuartzService> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 获取对应实体的触发器设置
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        /*public TriggerSettings GetTriggerSettings(object entity)
        {
            TriggerSettings ts = new TriggerSettings();
            if (entity is string)
            {
                if (entity.ToString() == "ActivityTaskService-trigger")
                {
                    ts = GetTSActivityTaskService();
                }else if (entity.ToString() == "ActivitySendCouponService-trigger")
                {
                    ts = GetTSActivitySendCouponService();
                }
            }

            return ts;
        }*/

        #region 定时任务配置
/*
        #region 退货退积分
        /// <summary>
        /// 退货退积分
        /// </summary>
        /// <returns></returns>
        private TriggerSettings GetTSActivityTaskService()
        {
            TriggerSettings ts = new TriggerSettings();

            ts.TriggerName = $"T.ActivityTaskService.Name";
            ts.TriggerGroup = $"T.ActivityTaskService.Group";
            ts.JobName = $"J.ActivityTaskService.Name";
            ts.JobGroup = $"J.ActivityTaskService.Group";
            ts.Description = "退货退积分";

            ts.JobBuilder = JobBuilder.Create<ActivityTaskServiceJob>();
            string expression = "0/2 * * * * ? ";

            ts.SetTriggerBuilder = (tb) =>
            {
                //.withRepeatCount(10) //次数为10次
                tb = tb.WithCronSchedule(expression, x => x.WithMisfireHandlingInstructionDoNothing());
                return tb;
            };

            return ts;
        }
        #endregion

        #region 发券
        /// <summary>
        /// 发券
        /// </summary>
        /// <returns></returns>
        private TriggerSettings GetTSActivitySendCouponService()
        {
            TriggerSettings ts = new TriggerSettings();

            ts.TriggerName = $"T.ActivitySendCouponService.Name";
            ts.TriggerGroup = $"T.ActivitySendCouponService.Group";
            ts.JobName = $"J.ActivitySendCouponService.Name";
            ts.JobGroup = $"J.ActivitySendCouponService.Group";
            ts.Description = "发券";

            ts.JobBuilder = JobBuilder.Create<ActivitySendCouponServiceJob>();
            string expression = "0/2 * * * * ? ";

            ts.SetTriggerBuilder = (tb) =>
            {
                tb = tb.WithCronSchedule(expression, x => x.WithMisfireHandlingInstructionDoNothing());
                return tb;
            };

            return ts;
        }
        #endregion*/


        #endregion

    }


   /* public class ConsoleLogProvider : ILogProvider
    {
        private readonly ILogger<Worker> _logger;

        public ConsoleLogProvider(ILogger<Worker> logger)
        {
            _logger = logger;
        }

        public Logger GetLogger(string name)
        {
            return (level, func, exception, parameters) =>
            {
                //_logger.LogInformation($"LogProvider:{level}|{name}");
                if (level >= Quartz.Logging.LogLevel.Info && func != null)
                {
                    //Console.WriteLine("[" + DateTime.Now.ToLongTimeString() + "] [" + level + "] " + func(), parameters);

                    _logger.LogInformation($"LogProvider:{level}|{name}|{func()}|{exception?.Message}+{exception?.StackTrace}", parameters);
                }
                return true;
            };
        }

        public IDisposable OpenNestedContext(string message)
        {
            _logger.LogInformation($"LogProvider OpenNestedContext:{message}");
            throw new NotImplementedException();
        }

        //public IDisposable OpenMappedContext(string key, object value, bool destructure = false)
        //{
        //    _logger.LogInformation($"LogProvider OpenMappedContext:{key} {value} {destructure}");
        //    throw new NotImplementedException();
        //}

        public IDisposable OpenMappedContext(string key, string value)
        {
            throw new NotImplementedException();
        }
    }*/
}
