using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo.Custom
{
    /// <summary>
    /// 定制单
    /// </summary>
    public class CustomOrderRepository : ShoppingMallCustomBaseRep_Mongo<CustomOrder, long>
    {
        public void Cancel(long orderTradeId, long updateId, string updator)
        {
            var filter = Filter.Where(x => x.OrderTradeID == orderTradeId);
            var update = Update.Set(x => x.COrderStatus, Enum.Custom.COrderStatus.UserClose)
                .Set(x => x.UpdatorID, updateId).Set(x => x.Updator, updator).Set(x => x.UpdateTime, DateTime.Now);

            UpdateMany(filter, update);
        }

        public CustomOrder GetByID(long id, long mallID)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mallID && x.Status == Status.Normal);
            return Get(filter);
        }

        /// <summary>
        /// 修改订单物流信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <param name="receiver"></param>
        /// <param name="receiverPhone"></param>
        /// <param name="provinceID"></param>
        /// <param name="province"></param>
        /// <param name="cityID"></param>
        /// <param name="city"></param>
        /// <param name="districtID"></param>
        /// <param name="district"></param>
        /// <param name="townID"></param>
        /// <param name="town"></param>
        /// <param name="receiveAddress"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        public void UpdateAddress(long id, long mallID, string receiver, string receiverPhone, int provinceID, string province, int cityID, string city
            , int districtID, string district, int townID, string town, string receiveAddress, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mallID);
            var update = Update.Set(x => x.Receiver, receiver).Set(x => x.ReceiverPhone, receiverPhone).Set(x => x.ProvinceID, provinceID).Set(x => x.Province, province)
                .Set(x => x.CityID, cityID).Set(x => x.City, city).Set(x => x.DistrictID, districtID).Set(x => x.District, district)
                .Set(x => x.TownID, townID).Set(x => x.Town, town).Set(x => x.ReceiveAddress, receiveAddress)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }

        /// <summary>
        /// 根据用户ID 与时间范围查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public List<CustomOrder> GetListByUId(long mallID, long userID, DateTime startTime, DateTime endTime) {
            var filter = Filter.Where(x => x.UID == userID && x.MallID == mallID
            && x.CreateTime>=startTime &&x.CreateTime<=endTime
            && x.Status == Status.Normal);
            var prject = Projection.Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID);
            return GetList(filter:filter,projection: prject);
        }
    }
}
