using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;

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
