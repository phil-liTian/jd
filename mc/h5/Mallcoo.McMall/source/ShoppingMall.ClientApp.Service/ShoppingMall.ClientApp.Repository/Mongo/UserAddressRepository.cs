using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.Repository;
using Mallcoo.Lib.Enum;
using MongoDB.Driver;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 用户收货地址
    /// </summary>
    public class UserAddressRepository : ShoppingMallBaseRepository_Mongo<UserAddress, long>
    {
        #region 获取用户收货地址
        /// <summary>
        /// 获取用户收货地址列表
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public IEnumerable<UserAddress> GetListByUID(long uid)
        {
            return GetList(x => x.UID == uid && x.Status == Status.Normal);
        }
        #endregion

        #region 添加/修改用户收货地址
        /// <summary>
        /// 添加用户收货地址
        /// </summary>
        /// <param name="entity"></param>
        public string AddOrUpdateUserAddress(UserAddress entity)
        {
            string err = "";

            if (entity.IsFrequent)
            {
                try
                {
                    //Update(x => x.UID == entity.UID, u => u.Set(x => x.IsFrequent, false), MongoDB.Driver.UpdateFlags.Multi);
                    base.UpdateMany(x => x.UID == entity.UID, u => u.Set(x => x.IsFrequent, false));
                }
                catch (Exception e)
                {
                    err = e.ToString();
                }
            }

            if (entity.ID > 0)
            {
                try
                {
                    //Update(x => x.ID == entity.ID, u => u.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.IsFrequent, true));

                    base.UpdateOne(x => x.ID == entity.ID, u => u.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.IsFrequent, true));
                }
                catch (Exception e)
                {
                    err = e.ToString();
                }
            }
            else
            {
                try
                {
                    entity.Status = Status.Normal;
                    Insert(entity);
                }
                catch (Exception e)
                {
                    err = e.ToString();
                }
            }
            return err;
        }
        #endregion

        /// <summary>
        /// 根据用户id和主键id获取其对应的用户收货地址实体
        /// </summary>
        /// <param name="uid">用户id</param>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public UserAddress GetByUidAndId(long uid, long id)
        {
            return base.Get(x => x.UID == uid && x.ID == id && x.Status == Status.Normal);
        }

        /// <summary>
        /// 删除一条收货地址
        /// </summary>
        /// <param name="uid">用户UID</param>
        /// <param name="id">收货地址主键</param>
        public void DeleteById(long uid, long id)
        {
            //base.Update(x => x.UID == uid && x.ID == id, u => u.Set(x => x.Status, Status.Deleted), MongoDB.Driver.UpdateFlags.Multi);

            base.UpdateMany(x => x.UID == uid && x.ID == id, u => u.Set(x => x.Status, Status.Deleted));
        }

        /// <summary>
        /// 编辑收货地址
        /// </summary>
        /// <param name="uid">用户UID</param>
        /// <param name="uName">用户姓名</param>
        /// <param name="userAddress">收货地址实体</param>
        public void UpdateById(long uid, string uName, UserAddress userAddress)
        {
            UpdateDefinition<UserAddress> funcUpdate = Update.Set(u => u.Address, userAddress.Address).Set(u => u.City, userAddress.City).
                Set(u => u.CityID, userAddress.CityID).Set(u => u.District, userAddress.District).Set(u => u.DistrictID, userAddress.DistrictID).
                Set(u => u.Town, userAddress.Town).Set(u => u.TownID, userAddress.TownID).
                Set(u => u.IsFrequent, userAddress.IsFrequent).Set(u => u.IsValid, true).Set(u => u.Mobile, userAddress.Mobile).Set(u => u.Province, userAddress.Province).Set(u => u.ProvinceID, userAddress.ProvinceID).
                Set(u => u.UpdateTime, DateTime.Now).Set(u => u.Updator, uName).Set(u => u.UpdatorID, uid).Set(u => u.UserName, userAddress.UserName).
                Set(u => u.ZipCode, userAddress.ZipCode);

            //Func<MongoDB.Driver.Builders.UpdateBuilder<UserAddress>, MongoDB.Driver.IMongoUpdate> funcUpdate = x => x.Set(u => u.Address, userAddress.Address).Set(u => u.City, userAddress.City).
            //    Set(u => u.CityID, userAddress.CityID).Set(u => u.District, userAddress.District).Set(u => u.DistrictID, userAddress.DistrictID).
            //    Set(u => u.IsFrequent, userAddress.IsFrequent).Set(u => u.Mobile, userAddress.Mobile).Set(u => u.Province, userAddress.Province).Set(u => u.ProvinceID, userAddress.ProvinceID).
            //    Set(u => u.UpdateTime, DateTime.Now).Set(u => u.Updator, uName).Set(u => u.UpdatorID, uid).Set(u => u.UserName, userAddress.UserName).
            //    Set(u => u.ZipCode, userAddress.ZipCode);

            //如果修改的当前收货地址被设置为默认收货地址，则先将所有当前用户的收货地址的默认收货地址都去掉
            if (userAddress.IsFrequent)
            {
                //base.Update(x => x.UID == uid, u => u.Set(x => x.IsFrequent, false), MongoDB.Driver.UpdateFlags.Multi);

                base.UpdateMany(x => x.UID == uid, u => u.Set(x => x.IsFrequent, false));
            }

            //base.Update(x => x.UID == uid && x.ID == userAddress.ID, funcUpdate);
            base.UpdateOne(x => x.UID == uid && x.ID == userAddress.ID, update: funcUpdate);
        }

        /// <summary>
        /// 设置默认收货地址
        /// </summary>
        /// <param name="addrId">收货地址主键</param>
        /// <param name="uid">用户UID</param>
        public void SetDefault(long addrId, long uid)
        {
            //将当前用户的所有收货地址全部设置为非默认
            //base.Update(x => x.UID == uid, u => u.Set(x => x.IsFrequent, false), MongoDB.Driver.UpdateFlags.Multi);
            base.UpdateMany(x => x.UID == uid, u => u.Set(x => x.IsFrequent, false));

            //将当前用户选中的收货地址设置为默认
            //base.Update(x => x.UID == uid && x.ID == addrId, u => u.Set(x => x.IsFrequent, true));
            base.UpdateMany(x => x.UID == uid && x.ID == addrId, u => u.Set(x => x.IsFrequent, true));
        }
    }
}
