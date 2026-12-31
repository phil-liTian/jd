using Mc.Mall.Entity;
using Mc.Promotion.MPAPI.ContractModel;
using Mc.Promotion.MPAPI.ContractModel.Response_Model.Model;
using Mc.Promotion.MPAPI.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.Service
{
    /// <summary>
    /// 场次信息
    /// </summary>
    public class ActivitySessionService
    {
        #region 仓储
        private readonly ActivitySessionRepo activitySessionRepo;
        public ActivitySessionService(ActivitySessionRepo activitySessionRepo)
        {
            this.activitySessionRepo = activitySessionRepo;
        }
        #endregion

        #region 查询活动下场次数据
        /// <summary>
        /// 查询活动下场次数据
        /// </summary>
        /// <param name="actID">活动ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<MPResponse<List<GetSessionsModel>>> GetSessions(long actID,long mallID)
        {
            var result = new MPResponse<List<GetSessionsModel>>();
            var sessionList = new List<GetSessionsModel>();
            var list = await activitySessionRepo.GetActivitySessionList(actID, mallID);
            if(list != null && list.Count > 0)
            {
                foreach(var session in list)
                {
                    sessionList.Add(new GetSessionsModel()
                    {
                        ID = session.ID,
                        MallID = session.MallID,
                        ActivityID = session.PromotionID,
                        SessionStartDate = session.SessionStartDate,
                        SessionEndDate = session.SessionEndDate,
                        SessionStartTime = session.SessionStartTime,
                        SessionEndTime = session.SessionEndTime,
                        EnterStartTime = session.EnterStartTime,
                        EnterEndTime = session.EnterEndTime,
                        TotalCount = session.TotalCount,
                        RemainCount = session.RemainCount,
                        IsMultiSession = session.IsMultiSession,
                        SessionType = session.SessionType

                    });
                }
            }
            result.Data = sessionList;
            return result;
        }
        #endregion

    }
}
