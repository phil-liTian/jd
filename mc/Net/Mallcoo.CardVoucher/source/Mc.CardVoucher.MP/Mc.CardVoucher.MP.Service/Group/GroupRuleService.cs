using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.GroupRule;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using Mc.Coupon.API.ClientCode;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.Group
{
    /// <summary>
    /// 集团券模板Service
    /// </summary>
    public class GroupRuleService
    {
        #region GetInstance
        private static Lazy<GroupRuleService> _lazy = new Lazy<GroupRuleService>(() => { return new GroupRuleService(); });
        public static GroupRuleService GetInstance => _lazy.Value;
        private GroupRuleService() { }
        #endregion

        #region Init
        /// <summary>
        /// 卡券模板信息-异步仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync cvrRepAsync
        {
            get { return RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>(); }
        }

        /// <summary>
        /// 券信息 - 异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync cviRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 券模板变更适用商场任务 - 异步仓储
        /// </summary>
        private RuleEditJoinPartTaskRepositoryAsync rejrTaskRepAsync = RepositoryContainer.Resolve<RuleEditJoinPartTaskRepositoryAsync>();
        #endregion

        #region 判断指定集团券已发券数量是否超过限制
        /// <summary>
        /// 判断指定集团券已发券数量是否超过限制
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="maxJoinMallLimitCount">最大已发券数量限制</param>
        /// <returns>true：可以变更适用商场，false：不能变更</returns>
        public async Task<Result<IsJoinMallCanUpdateModel>> IsJoinMallCanUpdate(long groupID, long cvrID, int maxJoinMallLimitCount)
        {
            Result<IsJoinMallCanUpdateModel> result = new Result<IsJoinMallCanUpdateModel>() { Data = new IsJoinMallCanUpdateModel() };

            #region 基础参数校验
            if (groupID <= 0 || cvrID <= 0)
            {
                result.Code = Enum.Code.ParameterError;
                result.Message = result.Code.GetDesc();
                return result;
            }
            #endregion

            result.Data.CVRIDList = new List<long>() { cvrID };
            #region 获取其分配出去的所有券模板的ID
            List<CardVoucherRule> distribRuleList = await cvrRepAsync.GetAllDistribIDByGroupRuleID(groupID, cvrID);
            if (distribRuleList.Any())
            {
                result.Data.CVRIDList.AddRange(distribRuleList.Select(x => x.ID));
            }
            #endregion

            //获取其发出去的所有券的数量（包含所有分配的券模板发放的数量）
            result.Data.SendCount = await cviRepAsync.GetCountByCVRID(result.Data.CVRIDList);
            //比对，看是否能做修改
            result.Data.IsCanUpdate = result.Data.SendCount <= maxJoinMallLimitCount;
            return result;
        }
        #endregion

        #region 券模板适用商场变更任务保存
        /// <summary>
        /// 券模板适用商场变更任务保存
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="cvrID">当前券模板ID</param>
        /// <param name="updateCVRIDList">要修改的券模板ID集合</param>
        /// <returns></returns>
        public async Task AddJoinUpdateTask(long groupID, long cvrID, List<long> updateCVRIDList)
        {
            #region 有则不用新增
            var taskIsExists = await rejrTaskRepAsync.IsExists(groupID, cvrID);
            if (taskIsExists) { return; }
            #endregion

            #region 新增一条修改任务
            RuleEditJoinPartTask entity = new RuleEditJoinPartTask()
            {
                GroupID = groupID,
                CVRID = cvrID,
                UpdateCVRIDList = updateCVRIDList,
                CreateTime = DateTime.Now
            };
            await rejrTaskRepAsync.Add(entity);
            #endregion
        }
        #endregion
    }
}
