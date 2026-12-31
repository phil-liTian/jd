using EntityFramework.Repository;
using Mallcoo.Lib.Enum;
using MySql.Data.MySqlClient;
using Repository.IEntity;
using ShoppingMall.Entity;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.EF
{
    /// <summary>
    /// 分类
    /// </summary>
    public class CategoryRepository : EFRepository<Category, long>
    {
        public CategoryRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
           : base(context, readOnlyContextList)
        {

        }

        /// <summary>
        /// 分类查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="name"></param>
        /// <param name="desc"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public IQueryable<Category> GetList(long mallID, long shopID, string name, string desc, Mallcoo.Lib.Enum.Status? status)
        {
            var query = this.GetList(x => x.MallID == mallID && x.ShopID == shopID && !x.IsDeleted && x.Status != Mallcoo.Lib.Enum.Status.Deleted);
            if (!string.IsNullOrWhiteSpace(name)) {
                query = query.Where(x => x.Name.Contains(name));
            }
            if (!string.IsNullOrWhiteSpace(desc))
            {
                query = query.Where(x => x.Desc.Contains(desc));
            }
            if (status.HasValue) {
                query = query.Where(x => x.Status == status.Value);
            }
            return query;
        }

        /// <summary>
        /// 分类更新
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool UpdateOne(Category entity)
        {
            string sql = "  update `category` set " +
              "name = @name,sort = @sort," +
              "`desc` = @desc," +
              "updator_id = @updatorId,updator = @updator,update_time = @updateTime " +
              "where id = @id and mall_id=@mallId and shop_id=@shopId";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@id",entity.ID),
                new MySqlParameter("@name",entity.Name),
                new MySqlParameter("@mallId",entity.MallID),
                new MySqlParameter("@shopId",entity.ShopID),
                new MySqlParameter("@sort",entity.Sort),
                new MySqlParameter("@desc",entity.Desc),
                new MySqlParameter("@updator",entity.Updator),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@updatorId",entity.UpdatorID),
           };
            return context.Database.ExecuteSqlCommand(sql, parms) >= 1;
        }

        /// <summary>
        /// 更新数据状态
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public bool UpdateStatus(long mallID, long shopID, long id, Status status, long userId, string userName)
        {
            string sql = "  update `category` set " +
              "biz_status = @status," +
              "updator_id = @updatorId,updator = @updator,update_time = @updateTime " +
              "where id = @id and mall_id=@mallId and shop_id=@shopId";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@id",id),
                new MySqlParameter("@mallId",mallID),
                new MySqlParameter("@shopId",shopID),
                new MySqlParameter("@status",(int)status),
                new MySqlParameter("@updator",userName),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@updatorId",userId),
           };
            return context.Database.ExecuteSqlCommand(sql, parms) >= 1;
        }
    }
}
