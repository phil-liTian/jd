using Mc.Custom.Entity.MemberQuest;
using Mc.Custom.Entity.MemberQuest.ContractModel;
using Mc.Custom.Enum.MemberQuest;
using Mc.Custom.MP.Repository;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class MemberQuestBusiness
    {
        private static MemberQuestConfigRepository memberQuestConfigRepo = MongoDB.Repository.RepositoryContainer.Resolve<MemberQuestConfigRepository>();
        private static MemberQuestHistoryRepository memberQuestHistoryRepo = MongoDB.Repository.RepositoryContainer.Resolve<MemberQuestHistoryRepository>();
        public static async Task<Tuple<List<MemberQuestConfig>, long>> GetConfigList(long mallID, int pageSize, int pageIndex, string questName = "", Status? status = null, MemberQuestType? questType = null)
        {
            return await memberQuestConfigRepo.GetList(mallID, pageSize, pageIndex, questName, status, questType, sort: MemberQuestConfigRepository.Sort.Descending(o => o.Status).Descending(o => o.Rank));
        }

        public static async Task AddConfig(MemberQuestConfig configModel)
        {
            await memberQuestConfigRepo.InsertAsync(configModel);
        }
        public static async Task UpdateConfig(long mallID, MemberQuestConfig configModel)
        {
            await memberQuestConfigRepo.UpdateOne(mallID, configModel);
        }
        public static async Task<MemberQuestConfig> Find(long mallID, long id)
        {
            return await memberQuestConfigRepo.GetAsync(mallID, id);
        }
        public static async Task<bool> ChangeConfigStatus(MemberQuestConfigChangeStatusRequest request, string updator, long updatorID)
        {
            return await memberQuestConfigRepo.ChangeStatus(request.MallID, request.ID, request.Status, request.IsShow, updator, updatorID);
        }
        public static async Task<bool> CheckRuleID(long mallID, long id)
        {
            return await memberQuestConfigRepo.CheckRuleID(mallID, id);
        }

        public static async Task<Tuple<List<MemberQuestHistory>, long>> GetUserHistoryList(long mallID, int pageSize, int pageIndex, long? questID, string keyWord, MemberQuestType? questType = null)
        {
            return await memberQuestHistoryRepo.GetList(mallID, questID, keyWord, questType, pageSize, pageIndex);
        }
    }
}
