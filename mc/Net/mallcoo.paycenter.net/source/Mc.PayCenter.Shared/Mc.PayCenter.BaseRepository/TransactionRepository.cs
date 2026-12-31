using Mc.PayCenter.BaseRepository.EntityFramework;
using Mc.PayCenter.Data;

namespace Mc.PayCenter.BaseRepository
{
    public class TransactionRepository : ITransactionRepository
    {
        public async Task<bool> SaveChanges(object[] insertAry=null, object[] updateAry=null)
        {
            using (var conn = new PayCenterConnection())
            {
                var tran = conn.BeginTransaction();
                try
                {
                    
                    if (insertAry != null)
                    {
                        foreach (var item in insertAry)
                        {
                            await conn.InsertAsync(item,tran);
                        }
                    }
                    if (updateAry != null)
                    {
                        foreach (var item in updateAry)
                        {
                            await conn.UpdateAsync(item, tran);
                        }
                    }
                   tran.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    return false;
                }
                
            }
        }
    }
}
