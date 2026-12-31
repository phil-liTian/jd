using EntityFramework.Repository;
using MongoDB.Driver.Builders;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 库存投放
    /// </summary>
    public class PutInProductRepository : EFRepository<PutInProduct, long>
    {
        public PutInProductRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
           : base(context, readOnlyContextList)
        { }

        /// <summary>
        /// 更新库存
        /// </summary>
        /// <param name="work"></param>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <param name="reduceStore"></param>
        /// <param name="updator"></param>
        /// <param name="updateId"></param>
        /// <returns></returns>
        public bool UpdStock(UnitOfWork work, long id, long mallID, long reduceStore,string updator,long updateId)
        {
            string sqlUpdate = "update `putinproduct` set storecount=storecount-@reduceStore, storeovercount=storeovercount-@reduceStore,updatetime = @updateTime,updator=@updator,updatorid=@updatorid " +
                "where id = @id and mallid=@mallId and storeovercount>=@reduceStore";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@id",id),
                new MySqlParameter("@mallId",mallID),
                new MySqlParameter("@reduceStore",reduceStore),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@updator",updator),
                new MySqlParameter("@updatorid",updateId)
           };
           return work.context.Database.ExecuteSqlCommand(sqlUpdate, parms)>0;
        }

        /// <summary>
        /// 重置库存
        /// </summary>
        /// <param name="work"></param>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <param name="updator"></param>
        /// <param name="updateId"></param>
        /// <returns></returns>
        public bool ResetStock(UnitOfWork work, long id, long mallID,  string updator, long updateId)
        {
            string sqlUpdate = "update `putinproduct` set storecount=storecount-storeovercount, storeovercount=0,updatetime = @updateTime,updator=@updator,updatorid=@updatorid " +
                "where id = @id and mallid=@mallId";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@id",id),
                new MySqlParameter("@mallId",mallID),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@updator",updator),
                new MySqlParameter("@updatorid",updateId)
           };
            return work.context.Database.ExecuteSqlCommand(sqlUpdate, parms) > 0;
        }
    }
}
