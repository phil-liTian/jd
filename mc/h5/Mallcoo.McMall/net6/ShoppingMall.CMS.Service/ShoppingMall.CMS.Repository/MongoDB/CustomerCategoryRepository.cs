using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    public class CustomerCategoryRepository : ShoppingMallBaseRepository_Mongo<CustomerCategory, long>
    {
        /// <summary>
        /// 根据ID集合获取对应的商品分类集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public List<CustomerCategory> GetListByIDs(long mallID, IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => x.MallID == mallID && ids.Contains(x.ID));

            return base.GetList(filter: filter);
        }


        /// <summary>
        /// 查询 所有公共层 的商品分类
        /// </summary>
        /// <returns></returns>
        public List<CustomerCategory> GetPublic()
        {
            var filter = Filter.Where(x => x.MallID == 0 && x.ProductSource == Enum.ProductSource.PublicProduct);

            return base.GetList(filter);
        }

        /// <summary>
        /// 获取某个公共库中的商品分类在此商场下对应的分类
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="linkedID"></param>
        /// <returns></returns>
        public CustomerCategory GetByLinkID(long mallID, long linkedID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ProductSource == Enum.ProductSource.SelfCreated && x.LinkedID == linkedID);

            return base.Get(filter);
        }

        /// <summary>
        /// 获取某个公共库中的商品分类列表在此商场下对应的分类列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="linkedIDs"></param>
        /// <returns></returns>
        public List<CustomerCategory> GetListByLinkIDs(long mallID, IEnumerable<long> linkedIDs,Enum.ProductSource source= Enum.ProductSource.SelfCreated)
        {
            var filter = Filter.Where(x => linkedIDs.Contains(x.LinkedID) && x.MallID == mallID && x.ProductSource == source);

            return GetList(filter, readPreference: ReadPreference.PrimaryPreferred);
        }

        #region 清除精选分类数据
        /// <summary>
        /// 清除公共库中指定精选分类数据
        /// </summary>
        /// <param name="id">精选分类ID</param>
        public void ChosenClearPublic(long id)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == 0 && x.ProductSource == Enum.ProductSource.PublicProduct);
            var update = Update.Set(x => x.IsChosen, false);

            UpdateMany(filter: filter, update: update);
        }

        /// <summary>
        /// 清除指定某个商场的所有精选分类数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="id">精选分类ID</param>
        public void ChosenClearSelf(long mallID, long id)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mallID && x.ProductSource == Enum.ProductSource.SelfCreated);
            var update = Update.Set(x => x.IsChosen, false);

            UpdateMany(filter: filter, update: update);
        }
        #endregion

        #region 标记精选分类数据
        /// <summary>
        /// 标记选中 精选分类数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="chosenCategoryID">商品分类ID</param>
        /// <param name="isChosen">是否为精选商品分类</param>
        /// <param name="chosenRank">精选分类的排序</param>
        /// <param name="productSource">来源</param>
        public void ChosenByID(long mallID, long chosenCategoryID, bool isChosen, int chosenRank, Enum.ProductSource productSource)
        {
            var filter = Filter.Where(x => x.ID == chosenCategoryID && x.MallID == mallID && x.ProductSource == productSource);
            var update = Update.Set(x => x.IsChosen, isChosen).Set(x => x.ChosenRank, chosenRank);

            UpdateOne(filter: filter, update: update);
        }

        /// <summary>
        /// 根据关联ID标记 商场层 精选分类数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="chosenCategoryID">商品分类ID</param>
        /// <param name="isChosen">是否为精选商品分类</param>
        /// <param name="chosenRank">精选分类的排序</param>
        /// <param name="isAddOrUpdate">True表示新增，False表示删除</param>
        public void ChosenSelfByLinkedID(long mallID, long chosenCategoryID, bool isChosen, bool isAddOrUpdate = true)
        {
            var filter = Filter.Where(x => x.LinkedID == chosenCategoryID && x.MallID == mallID && x.ProductSource == Enum.ProductSource.SelfCreated);
            var update = Update.Set(x => x.IsChosen, isChosen);

            //新增时，重新计算其ChosenRank值
            if (isAddOrUpdate)
            {
                var allChosenCategories = this.GetList(x => x.MallID == mallID && x.ProductSource == Enum.ProductSource.SelfCreated && x.IsChosen == true);
                int maxRank = 0;
                if (allChosenCategories != null && allChosenCategories.Count > 0)
                {
                    maxRank = allChosenCategories.Max(x => x.ChosenRank);
                }

                update = update.Set(x => x.ChosenRank, maxRank + 1);
            }
            UpdateOne(filter: filter, update: update);


        }
        #endregion


        /// <summary>
        /// 查询 所有公共层 的商品分类
        /// </summary>
        /// <returns></returns>
        public List<CustomerCategory> GetGroupPublic(long groupID)
        {
            var filter = Filter.Where(x => x.GroupID == groupID && x.ProductSource == Enum.ProductSource.GroupPublicProduct);

            return base.GetList(filter);
        }

    }
}
