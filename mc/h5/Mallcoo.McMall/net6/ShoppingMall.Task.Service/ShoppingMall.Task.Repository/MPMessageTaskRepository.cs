using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity.Task;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.Task.Repository
{
    public class MPMessageTaskRepository : ShoppingMallBaseRepository_Mongo<MPMessageTask, string>
    {
        public void TaskFinish(string id,string msg,List<long> userIds) {
            UpdateOne(o => o.ID == id, o => o.Set(t => t.Msg, msg).Set(t=>t.UserIDs, userIds).Set(t => t.Status, Status.Deleted).Set(t=>t.UpdateTime,DateTime.Now));
        }
    }
}
