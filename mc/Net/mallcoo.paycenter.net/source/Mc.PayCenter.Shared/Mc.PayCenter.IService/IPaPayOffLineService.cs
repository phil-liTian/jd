using System.Threading.Tasks;
using Mc.PayCenter.Entity.TaskModel;

namespace Mc.PayCenter.IService
{
    public interface IPaPayOffLineService
    {
        Task<bool> GetConsumeBonus(ConsumeBonusTask task);
    }
}
