using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using ShoppingMall.Enum.Custom;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 品鉴会活动配置仓储
    /// </summary>
    public class TastingActConfigRepository : ShoppingMallCustomBaseRep_Mongo<TastingActConfig, string>
    {
        #region 分页
        /// <summary>
        /// 获取分页
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="organizerName"></param>
        /// <param name="mobile"></param>
        /// <param name="organizerType"></param>
        /// <param name="configStatus"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<TastingActConfig> GetPage(long mallID, string id, string organizerName, string mobile, TastingActOrganizerType organizerType, TastingActConfigStatus configStatus
            , int pageIndex, int pageSize)
        {
            var filter = GetSearchFilter(mallID, id, organizerName, mobile, organizerType, configStatus);
            var sort = Sort.Descending(x => x.CreateTime);
            int skipCount = (pageIndex - 1) * pageSize;


            return GetList(filter, sort: sort, limit: pageSize, skip: skipCount);
        }

        /// <summary>
        /// 获取分页总数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="organizerName"></param>
        /// <param name="mobile"></param>
        /// <param name="organizerType"></param>
        /// <param name="configStatus"></param>
        /// <returns></returns>
        public long GetPageTotalCount(long mallID, string id, string organizerName, string mobile, TastingActOrganizerType organizerType, TastingActConfigStatus configStatus)
        {
            var filter = GetSearchFilter(mallID, id, organizerName, mobile, organizerType, configStatus);

            return Count(filter);
        }

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="organizerName"></param>
        /// <param name="mobile"></param>
        /// <param name="organizerType"></param>
        /// <param name="configStatus"></param>
        /// <returns></returns>
        private FilterDefinition<TastingActConfig> GetSearchFilter(long mallID, string id, string organizerName, string mobile
            , TastingActOrganizerType organizerType, TastingActConfigStatus configStatus)
        {
            var filter = Filter.Where(x => x.MallID == mallID);

            if (!string.IsNullOrWhiteSpace(id))
            {
                filter &= Filter.Where(x => x.ID == id);
            }
            if (!string.IsNullOrWhiteSpace(organizerName))
            {
                filter &= Filter.Where(x => x.OrganizerName.Contains(organizerName));
            }
            if (!string.IsNullOrWhiteSpace(mobile))
            {
                filter &= Filter.Where(x => x.Mobile.Contains(mobile));
            }
            if (organizerType > 0)
            {
                filter &= Filter.Where(x => x.OrganizerType == organizerType);
            }
            if (configStatus > 0)
            {
                switch (configStatus)
                {
                    case TastingActConfigStatus.UnStarted:
                        filter &= Filter.Where(x => x.ActStartTime > DateTime.Now);
                        break;
                    case TastingActConfigStatus.Started:
                        filter &= Filter.Where(x => x.ActStartTime <= DateTime.Now && x.ActEndTime > DateTime.Now);
                        break;
                    case TastingActConfigStatus.Finished:
                        filter &= Filter.Where(x => x.ActEndTime <= DateTime.Now);
                        break;
                    default:
                        break;
                }
            }

            return filter;
        }
        #endregion

        /// <summary>
        /// 获取指定ID对应的活动配置
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public TastingActConfig GetByID(string id, long mallID)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mallID);

            return Get(filter);
        }


        /// <summary>
        /// 新增一条配置数据
        /// </summary>
        /// <param name="entity"></param>
        public void Add(TastingActConfig entity)
        {
            Insert(entity);
        }

        /// <summary>
        /// 变更指定配置信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="storeCount"></param>
        /// <param name="deductStore"></param>
        /// <param name="userLimitCount"></param>
        /// <param name="actStartTime"></param>
        /// <param name="actEndTime"></param>
        /// <param name="mobile"></param>
        /// <param name="organizerName"></param>
        /// <param name="organizerUserID"></param>
        /// <param name="enChatCodeID"></param>
        /// <param name="isUniqueCode"></param>
        /// <param name="updateId"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public TastingActConfig UpdateConfig(string id, int storeCount, int deductStore, int userLimitCount, DateTime actStartTime, DateTime actEndTime
        , string organizerName, string mobile, long organizerUserID, string enChatCodeID, bool isUniqueCode, long updateId, string updator)
        {
            var filter = Filter.Where(x => x.ID == id);
            if (deductStore < 0)
            {
                filter &= Filter.Where(x => x.StoreOverCount >= Math.Abs(deductStore));
            }
            var update = Update.Inc(x => x.StoreOverCount, deductStore).Set(x => x.StoreCount, storeCount)
                .Set(x => x.UserLimitCount, userLimitCount).Set(x => x.ActStartTime, actStartTime).Set(x => x.ActEndTime, actEndTime)
                .Set(x => x.OrganizerName, organizerName).Set(x => x.Mobile, mobile).Set(x => x.OrganizerUserID, organizerUserID)
                .Set(x => x.EnChatCodeID, enChatCodeID).Set(x => x.IsUniqueCode, isUniqueCode)
                .Set(x => x.UpdatorID, updateId).Set(x => x.Updator, updator).Set(x => x.UpdateTime, DateTime.Now);

            return FindOneAndUpdate(filter, update);
        }

        /// <summary>
        /// 上下线
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <param name="onLineState"></param>
        /// <param name="updateId"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public TastingActConfig OnOffLine(string id, long mallID, TastingActOnlineState onLineState, long updateId, string updator)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mallID);
            if (onLineState == TastingActOnlineState.Online)
            {
                filter &= Filter.Where(x => x.OnlineState == TastingActOnlineState.Offline);
            }
            else if (onLineState == TastingActOnlineState.Offline)
            {
                filter &= Filter.Where(x => x.OnlineState == TastingActOnlineState.Online);
            }
            var update = Update.Set(x => x.OnlineState, onLineState)
                .Set(x => x.UpdatorID, updateId).Set(x => x.Updator, updator).Set(x => x.UpdateTime, DateTime.Now);

            return FindOneAndUpdate(filter, update);
        }

        /// <summary>
        /// 获取一条跟当前新增数据有重叠的活动
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <param name="organizerType"></param>
        /// <param name="actStartTime"></param>
        /// <param name="actEndTime"></param>
        /// <returns></returns>
        public TastingActConfig GetOverlap(string id, long mallID, string mobile, TastingActOrganizerType organizerType, DateTime actStartTime, DateTime actEndTime)
        {
            var baseFilter = Filter.Where(x => x.MallID == mallID && x.OrganizerType == organizerType);
            if (organizerType == TastingActOrganizerType.Agency)
            {
                baseFilter &= Filter.Where(x => x.Mobile == mobile);
            }
            var timeFilter = Filter.Where(x => (x.ActStartTime >= actStartTime && x.ActStartTime <= actEndTime) || (x.ActEndTime >= actStartTime && x.ActEndTime <= actEndTime));
            var filter = baseFilter & timeFilter;

            if (!string.IsNullOrWhiteSpace(id))
            {
                filter &= Filter.Where(x => x.ID != id);
            }

            return Get(filter);
        }
    }
}
