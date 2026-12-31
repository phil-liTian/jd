using System;
using Mc.PayCenter.SDK.PaPay.Models;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IPafOffLineOrderRepository:IMongoRepository<PafOffLineOrder,String>
    {
    }
}
