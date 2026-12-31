using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 物流仓储
    /// </summary>
    public class ExpressRepository : ShoppingMallBaseRepository_Mongo<Express, long>
    {
        public List<Express> GetSubscribes()
        {
            return this.GetList(r => r.CheckStatus != Enum.ExpressCheckStatus.Successed && r.ErrorNumber >= 0 && r.ErrorNumber < 4).ToList();
        }

        public void Success(Express express)
        {
            base.UpdateMany(r => r.ID == express.ID, u => u.Set(t => t.CheckStatus, Enum.ExpressCheckStatus.Successed)
                                                        .Set(t => t.UpdateTime, DateTime.Now)
                                                        .Set(t => t.Updator, "检测快递服务系统"));
        }

        public void Fail(Express express, ExpressCheckStatus status)
        {
            this.UpdateMany(r => r.ID == express.ID, r => r.Set(t => t.CheckStatus, status)
                                                       .Set(t => t.UpdateTime, DateTime.Now)
                                                       .Inc(t => t.ErrorNumber, 1)
                                                       .Set(t => t.Updator, "检测快递服务系统"));
        }

        public void Fail(Express express)
        {
            this.UpdateMany(r => r.ID == express.ID, r => r.Set(t => t.CheckStatus, Enum.ExpressCheckStatus.ErrorSubscribeData)
                                                       .Set(t => t.UpdateTime, DateTime.Now)
                                                       .Inc(t => t.ErrorNumber, 1)
                                                       .Set(t => t.Updator, "检测快递服务系统"));
        }

        public void SuccessOne(Express express)
        {
            this.UpdateOne(r => r.ID == express.ID, r => r.Set(t => t.CheckStatus, Enum.ExpressCheckStatus.Successed)
                                                       .Set(t => t.UpdateTime, DateTime.Now)
                                                       .Set(t => t.Updator, express.Updator)
                                                       .Set(t => t.UpdatorID, express.UpdatorID));
        }
    }
}
