using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class ImsPickUpMessageTaskRepository : ShoppingMallBaseRepository_Mongo<ImsPickUpMessageTask, string>
    {
        public void TaskFinish(string taskID)
        {
            var update = Update.Inc(x => x.Count, 1).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted);
            UpdateOne(x => x.ID == taskID, update);
        }

        public void TaskUpdate(string taskID,string msg)
        {
            var update = Update.Inc(x => x.Count, 1).Set(x=>x.Msg, msg).Set(t => t.UpdateTime, DateTime.Now);
            UpdateOne(x => x.ID == taskID, update);
        }

        public void UpdateTime(string taskID, string msg) {
            var update = Update.Set(x => x.Msg, msg).Set(t => t.UpdateTime, DateTime.Now);
            UpdateOne(x => x.ID == taskID, update);
        }
    }
}
