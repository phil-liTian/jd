using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.BaseRepository
{
    /// <summary>
    /// 每天统计订单
    /// </summary>
    public class ParkFeeDaySeqRepo : BaseRepository<ParkFeeDaySeq, string>
    {
        public ParkFeeDaySeqRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// 获取序列
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public async Task<Entity.ParkFeeDaySeq> GetSeq(DateTime date, long mallID = 55)
        {
            var seq = await base.FindOneAndUpdateAsync(
                filterExp: x => x.Date == date && x.MallID == mallID,
                updateExp: x => x.Inc(c => c.Inc, 1),
                writeConcern: MongoDB.Driver.WriteConcern.Acknowledged
            );

            if (seq == null)
            {
                seq = new Entity.ParkFeeDaySeq();
                seq.MallID = mallID;
                seq.CreateTime = DateTime.Now;
                seq.Date = DateTime.Now.Date;
                seq.Days = (seq.Date - new DateTime(2014, 1, 1)).Days;
                seq.Inc = 1;
                await base.InsertAsync(seq, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
            }

            return seq;
        }
    }
}
