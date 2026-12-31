using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    public class DeliveryCouponRepository : ShoppingMallBaseRepository_Mongo<DeliveryCoupon, long>
    {
        public DeliveryCouponRepository(WriteConcern writeConcern)
               : base(writeConcern: writeConcern)
        {

        }

        public DeliveryCouponRepository()
            : base()
        {
        }

        /// <summary>
        /// 修改提货券的VCode
        /// </summary>
        /// <param name="id"></param>
        /// <param name="vcode"></param>
        public void UpdateVCode(long id, string vcode)
        {
            base.UpdateOne(x => x.ID == id, c => c.Set(x => x.VCode, vcode));
        }
    }
}
