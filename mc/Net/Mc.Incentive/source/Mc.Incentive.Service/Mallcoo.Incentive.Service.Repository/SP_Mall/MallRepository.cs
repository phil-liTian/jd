using System.Threading.Tasks;
using Mc.Incentive.Repository.Mongo;
using MongoDB.Driver;

namespace Mc.Incentive.Service.Repository.SP_Mall
{
    public class MallRepository : MallSPBaseRepository_Mongo<Mc.Mall.Entity.Mall, long>
    {
    }
}