using MallCoo.Framework.MongoDB;
using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity.Survey;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Repository
{
    public class SurveyRepo : ContentBaseRepository_Mongo<SurveyItem, long>
    {
        public async Task<bool> IsExist(string wenJuanID)
        {
            var count = await base.CountAsync(Filter.Where(a => a.WenJuanID == wenJuanID));
            return count >= 1;
        }

        /// <summary>
        /// 添加问卷
        /// </summary>
        /// <returns></returns>
        public async Task Add(SurveyItem survey)
        {
            await base.InsertAsync(survey);
        }

        /// <summary>
        /// 更新问卷
        /// </summary>
        /// <param name="survey"></param>
        /// <returns></returns>
        public async Task UpdateSurvey(SurveyItem survey)
        {
            await base.FindOneAndUpdateAsync(Filter.Where(s => s.WenJuanID == survey.WenJuanID), Builders<SurveyItem>.Update.Set(s => s.RespondentCount, survey.RespondentCount).Set(s => s.Status, survey.Status).Set(s => s.UpdateTime, survey.UpdateTime));
        }

        public async Task<List<SurveyItem>> GetList(long mallId, int pageIndex = 1, int pageSize = 10)
        {
            return await GetListAsync(s => s.MallID == mallId, s => new { s.ID, s.Title, s.Creator, s.CreateTime, s.RespondentCount, s.Status, s.EditUrl, s.StatisticsUrl, s.WenJuanID, s.Url }, s => s.UpdateTime, SortType.Descending, pageSize, (pageIndex - 1) * pageSize);
        }

        public async Task<long> GetCount(long mallId)
        {
            return await CountAsync(Filter.Where(a => a.MallID == mallId));
        }

        public async Task UpdateAwards(long surveyId, Voucher voucher, Lottery lottery, double bonus = 0, bool hasBonus = false, bool hasLottery = false, bool hasVoucher = false)
        {
            await base.FindOneAndUpdateAsync(Filter.Where(s => s.ID == surveyId), Builders<SurveyItem>.Update.Set(s => s.Voucher, voucher).Set(s => s.Lottery, lottery).Set(s => s.Bonus, bonus).Set(s => s.HasBonus, hasBonus).Set(s => s.HasLottery, hasLottery).Set(s => s.HasVoucher, hasVoucher));
        }

        public async Task<SurveyItem> GetSurvey(long surveyId)
        {
            return await base.GetAsync(s => s.ID == surveyId);
        }

        public async Task UpdateVoucherPutInID(long surveyId, long putInID)
        {
            await base.FindOneAndUpdateAsync(Filter.Where(s => s.ID == surveyId), Builders<SurveyItem>.Update.Set(s => s.Voucher.PutInVoucherID, putInID));
        }

        public async Task<SurveyItem> GetSurveyByWenJuanID(string wenJuanID)
        {
            return await base.GetAsync(s => s.WenJuanID == wenJuanID);
        }

        public async Task UpdateRemainCount(long surveyId, int changed)
        {
            await base.FindOneAndUpdateAsync(Filter.Where(s => s.ID == surveyId), Builders<SurveyItem>.Update.Inc(s => s.Voucher.RemainCount, changed));
        }
    }
}
