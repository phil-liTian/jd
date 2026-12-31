using MongoDB.Bson.Serialization.Attributes;
using System.Collections;
using System.Text;

namespace Mc.Tuan.TaskLib
{
    public class TaskRunInfo
    {
        /// <summary>
        /// 标识
        /// </summary>
        public string RunId { get; set; }
        /// <summary>
        /// 标识
        /// </summary>
        public string InfoId { get; set; }
        /// <summary>
        /// 关键字
        /// </summary>
        public string Key { get; set; }
        /// <summary>
        /// 上下文
        /// </summary>
        public Hashtable Context { get; set; }
        /// <summary>
        /// 运行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RunTime { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 过期时间
        /// </summary>
        public int Expire { get; set; }
        /// <summary>
        /// 重试间隔，单位秒
        /// </summary>
        public int RetryInterval { get; set; }
        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount { get; set; }
        /// <summary>
        /// 是否过期
        /// </summary>
        public bool Expired { get; set; }
        public List<string> Errors { get; set; }

        public bool Locked { get; set; }
        public DateTime? LockTime { get; set; }

        /// <summary>
        /// 延迟时间毫秒数(降低task执行频率)
        /// </summary>
        public int DelayMills { get; set; }

        public void Populate(TaskInfo info, TaskTimerConfig timerConfig)
        {
            if (info.IsNeedGuid)
            {
                RunId = CreateGuidTaskId(info.Key);
            }
            else
            {
                RunId = CreateTaskId(info.Key, info.Id);
            }

            InfoId = info.Id;
            Key = info.Key;
            RetryInterval = timerConfig.RetryInterval;
            CreateTime = DateTime.Now;
            Context = info.Context;
            Expire = timerConfig.Expire;
            DelayMills = info.DelayMills>0?info.DelayMills:0;
            if (timerConfig.Delay > 0)
            {
                RunTime = CreateTime.AddSeconds(timerConfig.Delay);
            }
            else
            {
                if (info.CustomRunTime.HasValue&& info.CustomRunTime> DateTime.MinValue)
                {
                   RunTime = Convert.ToDateTime(info.CustomRunTime);
                }
                else
                {
                    RunTime = CreateTime;
                }           
            }
        }

        public static string CreateTaskId(string key, string infoId)
        {
            return string.Format("{0}_{1}", key, infoId);
        }

        public static string CreateGuidTaskId(string key)
        {
            return string.Format("{0}_{1}", key, Guid.NewGuid().ToString("N"));
        }


        public DateTime? GetExpireTime()
        {
            if (Expire > 0)
                return CreateTime.AddSeconds(Expire);
            return null;
        }
        /// <summary>
        /// 重试10次后失败
        /// </summary>
        /// <returns></returns>
        public bool IsExpire()
        {
            return RetryCount > 10;
            //DateTime? t = GetExpireTime();
            //if (t == null)
            //    return false;
            //if (t.Value.ToLocalTime() < DateTime.Now)
            //    return true;
            //return false;
        }

        public override string ToString()
        {
            StringBuilder contextStringBuilder = null;
            if (Context != null && Context.Keys != null)
            {
                contextStringBuilder = new StringBuilder();
                foreach (var key in Context.Keys)
                {
                    contextStringBuilder.AppendFormat("[{0},{1}],", key, Context[key]);
                }
            }
            string contextString = contextStringBuilder == null ? null : contextStringBuilder.ToString();
            return $"RunId:{RunId},InfoId:{InfoId},Key:{Key},RunTime:{RunTime},CreateTime:{CreateTime},Expire:{Expire},RetryInterval:{RetryInterval},Context:{contextString}";
        }
    }
}
