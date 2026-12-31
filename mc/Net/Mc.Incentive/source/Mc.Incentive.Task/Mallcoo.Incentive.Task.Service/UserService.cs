using Mc.ClientUser.Service.ContractModel;
using Mc.HF.ContractModels;
using Mc.Incentive.Entity;
using Mc.Incentive.Task.Repository;
using Mc.Incentive.Task.Repository.Record;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Service
{
    /// <summary>
    /// 用户相关
    /// </summary>
    public class UserService
    {
        #region GetInstance
        private static Lazy<UserService> _lazy = new Lazy<UserService>(() => { return new UserService(); });
        public static UserService GetInstance => _lazy.Value;
        private UserService() { }
        #endregion

        #region Init

        /// <summary>
        /// 用户额外参与机会表 异步仓储实例
        /// </summary>
        private ExtraChanceInfoRepositoryAsync ExtraChanceInfoRepAsync => RepositoryContainer.Resolve<ExtraChanceInfoRepositoryAsync>();

        /// <summary>
        /// redis缓存
        /// </summary>
        private Incentive_Redis redisRep => RepositoryContainer.Resolve<Incentive_Redis>();
        #endregion

        private const int LIMIT = 100;

        /// <summary>
        /// 当前最大用户额外使用机会ID
        /// </summary>
        private static long EciMaxID = 0;


        /// <summary>
        /// redis 锁值
        /// </summary>
        private readonly string LOCKKEY = "Completion";

        /// <summary>
        /// redis 前缀
        /// </summary>
        private readonly string LOCKKEY_PREFIX = "User";

        /// <summary>
        /// EciMaxID redis key
        /// </summary>
        private readonly string EciMaxIDKey = "Incentive_EciMaxID";

        /// <summary>
        /// 补全相关表的用户信息
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> Completion()
        {
            var result = new JobResponse();
            bool isLocked = redisRep.LockeTake(LOCKKEY, LOCKKEY_PREFIX, 50);
            if (!isLocked)
            {
                result.Message = "正在执行中...";
                Loger.GetInstance.LogInfo($"补全用户信息任务[UserCompletion]:redis锁中");
                return result;
            }
            string tracId = Loger.GetInstance.GetTraceId();
            long.TryParse(redisRep.GetVal(EciMaxIDKey), out long _EciMaxID);
            EciMaxID = _EciMaxID;
            Loger.GetInstance.LogInfo($"补全用户信息任务[UserCompletion]:获取EciMaxID值-{EciMaxID}", tracId);

            //用户额外参与机会表 中的用户信息补全
            result = await ECICompletion(tracId);
            if (EciMaxID != _EciMaxID)
            {
                redisRep.SetVal(EciMaxIDKey, EciMaxID);
                Loger.GetInstance.LogInfo($"补全用户信息任务[UserCompletion]:执行成功并设置EciMaxID值-{EciMaxID}", tracId);
            }
            redisRep.LockRelease(LOCKKEY, LOCKKEY_PREFIX);

            return result;

            //TODO：订单表用户信息补全
        }

        #region 用户额外参与机会表 中的用户信息补全
        /// <summary>
        /// 用户额外参与机会表 中的用户信息补全
        /// </summary>
        /// <returns></returns>
        private async Task<JobResponse> ECICompletion(string tracId)
        {
            JobResponse result = new JobResponse();
            #region 获取本批次需要处理的数据
            List<ExtraChanceInfo> eciList = await ExtraChanceInfoRepAsync.GetListByUserCompletion(EciMaxID, LIMIT);
            if (eciList == null || eciList.Count == 0)
            {
                Loger.GetInstance.LogInfo($"补全用户信息任务[UserCompletion]:未获取到本批次需要处理的数据", tracId);
                return result;
            }
            //获取当前批次的最大ID
            EciMaxID = eciList.Max(x => x.ID);
            eciList = eciList.Where(x => string.IsNullOrWhiteSpace(x.Mobile)).ToList();
            if (eciList == null || eciList.Count == 0)
            {
                Loger.GetInstance.LogInfo($"补全用户信息任务[UserCompletion]:本批次需要处理的数据无需要调整数据—{JsonConvert.SerializeObject(eciList ?? new List<ExtraChanceInfo>())}", tracId);
                return result;
            }
            #endregion

            #region 获取其对应的用户信息
            var eciuserTupList = eciList.Select(x => new Tuple<string, long, long>(x.ID.ToString(), x.UserID, x.MallID));
            Dictionary<string, UserBatchCModel> userDic = await GetUserBatch(eciuserTupList);
            if (userDic == null || userDic.Count == 0)
            {
                Loger.GetInstance.LogInfo($"补全用户信息任务[UserCompletion]:未获取到用户信息—{JsonConvert.SerializeObject(userDic ?? new Dictionary<string, UserBatchCModel>())}", tracId);
                return result;
            }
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

            return result;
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
