using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.GeneralRepository
{
    public class CustomerCategoryGeneralRepository : ShoppingMallBaseRepository_Mongo<CustomerCategory, long>
    {

        /// <summary>
        /// 获取某个公共库中的商品分类列表在此商场下对应的分类列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="linkedIDs"></param>
        /// <returns></returns>
        public List<CustomerCategory> GetListByLinkIDs(long mallID, IEnumerable<long> linkedIDs, Enum.ProductSource source = Enum.ProductSource.SelfCreated)
        {
            var filter = Filter.Where(x => linkedIDs.Contains(x.LinkedID) && x.MallID == mallID && x.ProductSource == source);

            return GetList(filter, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 查询 所有公共层 的商品分类
        /// </summary>
        /// <returns></returns>
        public List<CustomerCategory> GetGroupPublic(long groupID)
        {
            var filter = Filter.Where(x => x.GroupID == groupID && x.ProductSource == Enum.ProductSource.GroupPublicProduct);

            return base.GetList(filter);
        }

        internal CustomerCategory GetByLinkID(long mallID, long iD)
        {
            throw new NotImplementedException();
        }
    }
}
