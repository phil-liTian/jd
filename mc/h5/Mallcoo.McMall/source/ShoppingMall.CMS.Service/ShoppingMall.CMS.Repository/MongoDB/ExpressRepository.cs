using Mall.Entity;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.CMS.Repository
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
            this.UpdateOne(r => r.ID == express.ID, r => r.Set(t => t.CheckStatus, Enum.ExpressCheckStatus.Successed)
                                                       .Set(t => t.UpdateTime, DateTime.Now)
                                                       .Set(t => t.Updator, express.Updator)
                                                       .Set(t => t.UpdatorID, express.UpdatorID));
        }
    }
}
