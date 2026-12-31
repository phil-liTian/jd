using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity.Task;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.Task.Repository
{
    public class ClientMessageTaskRepository : ShoppingMallBaseRepository_Mongo<ClientMessageTask, string>
    {
        public void TaskFinish(string taskID, string msg)
        {
            var update = Update.Inc(x => x.Count, 1).Set(t => t.Msg, msg).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Status, Status.Deleted);
            UpdateOne(x => x.ID == taskID, update);
        }
    }
}
