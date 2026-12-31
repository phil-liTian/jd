using Mc.ClientUser.Service.ContractModel;
using Mc.Incentive.Entity;
using Mc.Incentive.Task.Repository.Record;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Core.UserInfo
{
    /// <summary>
    /// 所有表的用户信息补全Task
    /// </summary>
    public class UserCompletionTask
    {
        #region GetInstance
        private static Lazy<UserCompletionTask> _lazy = new Lazy<UserCompletionTask>(() => { return new UserCompletionTask(); });
        public static UserCompletionTask GetInstance => _lazy.Value;
        private UserCompletionTask() { }
        #endregion

        #region Init

        /// <summary>
        /// 用户额外参与机会表 异步仓储实例
        /// </summary>
        private ExtraChanceInfoRepositoryAsync ExtraChanceInfoRepAsync => RepositoryContainer.Resolve<ExtraChanceInfoRepositoryAsync>();
        #endregion

        private const int LIMIT = 5000;

        /// <summary>
        /// 当前最大用户额外使用机会ID
        /// </summary>
        private static long EciMaxID = 0;

        /// <summary>
        /// 补全相关表的用户信息
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Completion()
        {
            //用户额外参与机会表 中的用户信息补全
            await ECICompletion();

            //TODO：订单表用户信息补全
        }

        #region 用户额外参与机会表 中的用户信息补全
        /// <summary>
        /// 用户额外参与机会表 中的用户信息补全
        /// </summary>
        /// <returns></returns>
        private async System.Threading.Tasks.Task ECICompletion()
        {
            #region 获取本批次需要处理的数据
            List<ExtraChanceInfo> eciList = await ExtraChanceInfoRepAsync.GetListByUserCompletion(EciMaxID, LIMIT);
            if (eciList == null || eciList.Count == 0) { return; }
            //获取当前批次的最大ID
            EciMaxID = eciList.Max(x => x.ID);
            eciList = eciList.Where(x => string.IsNullOrWhiteSpace(x.Mobile)).ToList();
            if (eciList == null || eciList.Count == 0) { return; }
            #endregion

            #region 获取其对应的用户信息
            var eciuserTupList = eciList.Select(x => new Tuple<string, long, long>(x.ID.ToString(), x.UserID, x.MallID));
            Dictionary<string, UserBatchCModel> userDic = await GetUserBatch(eciuserTupList);
            if (userDic == null || userDic.Count == 0) { return; }
            #endregion

            #region 更新额外参与记录表中的用户信息
            foreach (var eci in eciList)
            {
                if (!userDic.ContainsKey(eci.ID.ToString())) { continue; }

                var user = userDic[eci.ID.ToString()];
                if (user == null) { continue; }

                await ExtraChanceInfoRepAsync.UpdateUserInfo(eci.ID, user.Mobile);
            }
            #endregion
        }
        #endregion

        #region 订单中的用户基本信息补全（TODO，应该要把下单时获取用户信息逻辑去掉，改为在此处补全）

        #endregion

        #region 批量获取用户信息
        /// <summary>
        /// 批量获取用户信息
        /// </summary>
        /// <param name="userTupList">用户相关信息：Item1：数据标识，Item2：UserID，Item3：MallID</param>
        /// <returns></returns>
        private async Task<Dictionary<string, UserBatchCModel>> GetUserBatch(IEnumerable<Tuple<string, long, long>> userTupList)
        {
            GetUserBatchRequest userBatchRequest = new GetUserBatchRequest() { GetList = new List<GetUserBatchModel>() };
            foreach (var userTup in userTupList)
            {
                userBatchRequest.GetList.Add(new GetUserBatchModel()
                {
                    MallID = userTup.Item3,
                    ParaType = 1,//1：userid
                    ParaValue = userTup.Item2.ToString(),
                    RefID = userTup.Item1
                });
            }
            var useBatch = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(userBatchRequest);
            if (useBatch.Code != 1 || useBatch.Data == null)
            {
                return null;
            }

            return useBatch.Data.UserBatchDic;
        }
        #endregion
    }
}
