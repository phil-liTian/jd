using System.Threading.Tasks;

namespace Mc.PayCenter.Data
{
    public interface ITransactionRepository
    {
        Task<bool> SaveChanges(object[] insertAry, object[] updateAry);

    }
}
