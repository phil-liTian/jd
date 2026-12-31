using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.GeneralRepository
{
    public class ExpressGeneralRepository : ShoppingMallBaseRepository_Mongo<Express, long>
    {
        public void Success(Express express)
        {
            this.UpdateOne(r => r.ID == express.ID, r => r.Set(t => t.CheckStatus, Enum.ExpressCheckStatus.Successed)
                                                       .Set(t => t.UpdateTime, DateTime.Now)
                                                       .Set(t => t.Updator, express.Updator)
                                                       .Set(t => t.UpdatorID, express.UpdatorID));
        }
    }
}
