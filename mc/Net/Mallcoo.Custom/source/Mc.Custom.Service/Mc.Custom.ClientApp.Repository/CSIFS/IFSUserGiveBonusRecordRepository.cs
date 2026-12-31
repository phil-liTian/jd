using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ChangShaIFS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.CSIFS
{
    public class IFSUserGiveBonusRecordRepository : CustomBaseRepository_Mongo<IFSUserGiveBonusRecord, long>
    {
        public async Task CreateIFSUserGiveBonusRecord(IFSUserGiveBonusRecord record)
        {
            record.TradeDate = new DateTime(record.TradeTime.Value.Year, record.TradeTime.Value.Month, record.TradeTime.Value.Day);
            var time = DateTime.Now;
            record.CreateTime = time;
            record.UpdateTime = time;
            await base.InsertAsync(record);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="cardNo"></param>
        /// <param name="shopID"></param>
        /// <param name="time">精确到天 yyyy-MM-dd</param>
        /// <returns></returns>
        public async Task<List<IFSUserGiveBonusRecord>> GetIFSUserGiveBonusRecords(long mallID, long userID, DateTime? time, long ruleId)
        {
            var tradeTime = new DateTime(time.Value.Year, time.Value.Month, time.Value.Day);
            return await base.GetListAsync(s => s.MallID == mallID && s.UserID == userID && s.TradeDate == tradeTime && s.RuleID == ruleId);
        }
    }
}
