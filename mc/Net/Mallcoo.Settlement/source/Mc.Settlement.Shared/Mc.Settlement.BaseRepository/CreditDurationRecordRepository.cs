using Mc.Settlement.Entity;
using Mc.Settlement.Repository.Base;
using Mc.Settlement.Repository.Model;

namespace Mc.Settlement.Repository
{
    /// <summary>
    /// 信用时长记录仓储
    /// </summary>
    public class CreditDurationRecordRepository : BaseRepository<CreditDurationRecord, long>
    {
        public CreditDurationRecordRepository(IRepositoryModel rModel) : base(rModel)
        {
        }
    }
}
