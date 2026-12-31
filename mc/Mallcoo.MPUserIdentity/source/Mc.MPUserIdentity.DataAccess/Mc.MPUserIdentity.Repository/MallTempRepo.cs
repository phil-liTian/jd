using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.Mall.SharedRepository;

namespace Mc.MPUserIdentity.Repository
{
    /// <summary>
    /// 临时商场仓储
    /// </summary>
    public class MallTempRepo : BaseRepository_Mongo<MallTemp, string>
    {
        #region  仓储
        /// <summary>
        /// 商场仓储
        /// </summary>
        MallRepo mallRep = new MallRepo();
        #endregion

        #region 获取临时表下所有数据
        /// <summary>
        /// 获取临时表下所有数据
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="pageIndex">页数</param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        /// <returns></returns>
        public Tuple<List<MallTemp>, long> GetList(int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Empty;
            //if (ids!=null) {
            //    filter = Filter.Where(x => ids.Contains(x.MallID));
            //}
            //查询当前条件下数据的数量
            long count = base.Count(filter: filter);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;
            var dataList = base.GetList(filter: filter, limit: pageSize, sort: Sort.Ascending(p => p.ID), skip: skip);
            return new Tuple<List<MallTemp>, long>(dataList, count);
        }
        #endregion       

        #region 通过malliDlist查询重复数据
        /// <summary>
        /// 通过malliDlist查询重复数据
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        /// <returns></returns>
        public List<long> GetListByIds(IEnumerable<long> ids = null)
        {
            var filter = Filter.Empty;
            if (ids != null)
            {
                filter = Filter.Where(x => ids.Contains(x.MallID));
            }
            var dataList = base.GetList(filter: filter);
            var idList = dataList.Select(o => o.MallID).ToList();
            return new List<long>(idList);
        }
        #endregion       

        #region 菜单新增、删除

        /// <summary>
        /// 商场新增(单个)
        /// </summary>
        /// <param name="entity">菜单实体</param>
        /// <returns>结果</returns>
        public bool MallTempAdd(MallTemp entity)
        {
           base.Insert(entity);
           if (!string.IsNullOrEmpty(entity.ID))
               return true;
           else
               return false;
        }


        /// <summary>
        /// 商场新增(批量)
        /// </summary>
        /// <param name="entitys">菜单实体</param>
        /// <returns>结果</returns>
        public bool MallTempListAdd(List<MallTemp> entitys)
        {
            
            try
            {
                #region 新增 如果跳转到Catch说明有存在有MallID在数据库中已存在
                base.InsertBatch(entitys);
                return true;
                #endregion
            }
            catch (Exception e) {
                return false;
            }
        }



        /// <summary>
        /// 商场单个删除
        /// </summary>
        /// <param name="id">菜单ID</param>
        /// <returns>返回结果</returns>
        public bool DelMallTemp(string id)
        {
            try
            {
                base.DeleteOne(x => x.ID == id);
                return true;
            }
            catch (Exception e) {
                return false;
            }
            
        }

        /// <summary>
        /// 商场多条删除
        /// </summary>
        /// <returns>返回结果</returns>
        public bool DelAllMallTemp()
        {
            try
            {
                base.DeleteMany(x => x.ID != null);
                return true;
            }
            catch (Exception  e) {
                return false;
            }
        }


        #endregion

        #region 查询所有商场
        /// <summary>
        /// 查询所有商场
        /// </summary>
        /// <returns></returns>
        public List<Mc.Mall.GeneralEntity.Mall> GetAllMallList()
        {
            return mallRep.GetAllMallList();
        }
        #endregion



    }
}
