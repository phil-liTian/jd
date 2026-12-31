using System;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.SDK.PaPay.Models;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IPafOffLineOrderRepository))]
    public class PafOffLineOrderRepository:PayCenterBaseRepository<PafOffLineOrder,String>,IPafOffLineOrderRepository
    {
    }
}
