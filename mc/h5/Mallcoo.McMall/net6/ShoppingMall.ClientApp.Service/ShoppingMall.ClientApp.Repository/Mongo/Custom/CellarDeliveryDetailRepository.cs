using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 酒窖发货明细
    /// </summary>
    public class CellarDeliveryDetailRepository : ShoppingMallCustomBaseRep_Mongo<CellarDeliveryDetail, long>
    {
        /// <summary>
        /// 新增一条发货明细
        /// </summary>
        /// <param name="entity"></param>
        public void Add(CellarDeliveryDetail entity)
        {
            Insert(entity);
        }

        public void UpdateAddress(long id, long mallID, string receiver, string receiverPhone, int provinceID, string province, int cityID
            , string city, int districtID, string district, int townID, string town, string receiveAddress, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mallID);
            var update = Update.Set(x => x.Receiver, receiver).Set(x => x.ReceiverPhone, receiverPhone).Set(x => x.ProvinceID, provinceID).Set(x => x.Province, province)
                .Set(x => x.CityID, cityID).Set(x => x.City, city).Set(x => x.DistrictID, districtID).Set(x => x.District, district)
                .Set(x => x.TownID, townID).Set(x => x.Town, town).Set(x => x.ReceiveAddress, receiveAddress)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);
            UpdateOne(filter, update);
        }
    }
}
