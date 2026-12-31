using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General.GeneralRepository.Custom;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.Custom
{
    /// <summary>
    /// 酒窖单过期提醒
    /// </summary>
    public class CellarNotifyTaskService
    {
        #region GetInstance

        private static Lazy<CellarNotifyTaskService> _instance = new Lazy<CellarNotifyTaskService>(() => new CellarNotifyTaskService());
        public static CellarNotifyTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        /// <summary>
        /// 添加酒窖单过期消息提醒
        /// </summary>
        CellarNotifyTaskGeneralRepository cellarNotifyTaskRep => RepositoryContainer.Resolve<CellarNotifyTaskGeneralRepository>();
        #endregion


        /// <summary>
        /// 保存酒窖单过期任务
        /// </summary>
        /// <param name="newCellar"></param>
        public void SaveCellarExpireTask(long mallId, long cellarID, DateTime? expireTime)
        {
            if (!expireTime.HasValue) { return; }
            try
            {
                Tuple<CellarNotifyNodeEnum, DateTime> tup = GetCellarNotifyNode(expireTime.Value);
                var entity = cellarNotifyTaskRep.Get(x => x.CellarID == cellarID, readPreference: ReadPreference.PrimaryPreferred);
                if (entity != null)
                {
                    cellarNotifyTaskRep.UpdateOne(x => x.ID == entity.ID, x => x.Set(t => t.NotifyNode, tup.Item1)
                    .Set(t => t.ExecuteTime, tup.Item2).Set(t => t.ExecuteStatus, ExecuteStatusEnum.WaitExecute));
                    return;
                }
                var task = new WineCellarNotifyTask(mallId, cellarID, tup.Item1, tup.Item2);
                cellarNotifyTaskRep.Insert(task);
            }
            catch (Exception ex)
            {

            }
        }

        /// <summary>
        /// 获取提醒的时间
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public Tuple<CellarNotifyNodeEnum, DateTime> GetCellarNotifyNode(DateTime time)
        {
            var now = DateTime.Now;
            if (now < time.AddDays(-(int)CellarNotifyNodeEnum.ThirtyDaysAgo))
            {
                return new Tuple<CellarNotifyNodeEnum, DateTime>(CellarNotifyNodeEnum.ThirtyDaysAgo, time.AddDays(-(int)CellarNotifyNodeEnum.ThirtyDaysAgo));
            }
            if (now < time.AddDays(-(int)CellarNotifyNodeEnum.SevenDaysAgo))
            {
                return new Tuple<CellarNotifyNodeEnum, DateTime>(CellarNotifyNodeEnum.SevenDaysAgo, time.AddDays(-(int)CellarNotifyNodeEnum.SevenDaysAgo));
            }
            if (now < time.AddDays(-(int)CellarNotifyNodeEnum.OneDayAgo))
            {
                return new Tuple<CellarNotifyNodeEnum, DateTime>(CellarNotifyNodeEnum.OneDayAgo, time.AddDays(-(int)CellarNotifyNodeEnum.OneDayAgo));
            }
            return new Tuple<CellarNotifyNodeEnum, DateTime>(CellarNotifyNodeEnum.OneDayAgo, now);
        }


    }
}
