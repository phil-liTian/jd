using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using System;

namespace Mc.Mall.Mp.Console
{
    /// <summary>
    /// 活动场次数据同步 IsmultiSession =》 SessionType
    /// </summary>
    public class ActivitySessionTypeSyncService
    {
        /*
         1.同步活动实体
         2.同步场次实体
         3.同步报名实体
         */

        #region 仓储
        private PromotionRepo promotionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PromotionRepo>();
            }
        }
        private PromotionSessionRepo promotionSessionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PromotionSessionRepo>();
            }
        }
        private PromotionSignRepo promotionSignRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PromotionSignRepo>();
            }
        }


        #endregion

        #region 实例
        private static readonly Lazy<ActivitySessionTypeSyncService> _lazy = new Lazy<ActivitySessionTypeSyncService>(() => { return new ActivitySessionTypeSyncService(); });
        public static ActivitySessionTypeSyncService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private ActivitySessionTypeSyncService() { }
        #endregion

        public void SyncPromotion()
        {
            System.Console.WriteLine("正在同步活动。。。");
            var a = promotionRepo.UpdateManyAsync(
                x => x.UsedForType == PromotionUsedForType.Activity && x.Version == 2 && x.IsNeedSign == true && x.IsMultiSession == true,
                x => x.Set(y => y.SessionType, PromotionSessionType.Multi));
            var b = promotionRepo.UpdateManyAsync(
                x => x.UsedForType == PromotionUsedForType.Activity && x.Version == 2 && x.IsNeedSign == true && x.IsMultiSession == false,
                x => x.Set(y => y.SessionType, PromotionSessionType.Single));
            System.Console.WriteLine("活动同步结束！");
        }
        public void SyncPromotionSession()
        {
            System.Console.WriteLine("正在同步场次。。。");
            promotionSessionRepo.UpdateManyAsync(
                x => x.IsMultiSession == true,
                x => x.Set(y => y.SessionType, PromotionSessionType.Multi));
            promotionSessionRepo.UpdateManyAsync(
                x => x.IsMultiSession == false,
                x => x.Set(y => y.SessionType, PromotionSessionType.Single));
            System.Console.WriteLine("场次同步结束！");
        }

        public void SyncPromotionSign()
        {
            System.Console.WriteLine("正在同步报名信息。。。");
            promotionSignRepo.UpdateManyAsync(
                x => x.IsMultiSession == true && x.Version == 2,
                x => x.Set(y => y.SessionType, PromotionSessionType.Multi));
            promotionSignRepo.UpdateManyAsync(
                x => x.IsMultiSession == false && x.Version == 2,
                x => x.Set(y => y.SessionType, PromotionSessionType.Single));
            System.Console.WriteLine("报名信息同步结束！");
        }
    }
}