using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.CMS.Business
{
    public class ProductTypeBasicBusiness
    {
        #region GetInstance

        private static Lazy<ProductTypeBasicBusiness> _instance = new Lazy<ProductTypeBasicBusiness>(() => new ProductTypeBasicBusiness());
        public static ProductTypeBasicBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private ProductTypeBasicBusiness()
        {

        }

        ProductTypeBasicRepository ProductTypeBasicRepositoryRep
        {
            get { return RepositoryContainer.Resolve<ProductTypeBasicRepository>(); }
        }

        ProductTypePropertyBasicRepository ProductPropertyBasicRepositoryRep
        {
            get { return RepositoryContainer.Resolve<ProductTypePropertyBasicRepository>(); }
        }


        ProductTypePropertyValueBasicRepository ProductPropertyValueBasicRepositoryRep
        {
            get { return RepositoryContainer.Resolve<ProductTypePropertyValueBasicRepository>(); }
        }

        ProductTypeRepository ProductTypeRepositoryRep
        {
            get { return RepositoryContainer.Resolve<ProductTypeRepository>(); }
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result AddProductTypes(string ids, long mallId)
        {
            var result = new Result();
            try
            {



                var adds = new List<ProductTypeBasic>();
                var arr = ids.Split(',').Select(r => Convert.ToInt64(r)).ToList();
                var roots = this.ProductTypeBasicRepositoryRep.GetList(r => arr.Contains(r.ID)).ToList();
                var parentAdds = new List<ProductTypeBasic>();
                foreach (var item in roots)
                {
                    var p = item;
                    while (p.ParentID != 0)
                    {
                        var parent = this.ProductTypeBasicRepositoryRep.Get(r => r.ID == p.ParentID);
                        parentAdds.Add(parent);
                        p = parent;
                    }
                }
                adds.AddRange(roots);
                adds.AddRange(parentAdds);
                var t = this.ProductTypeBasicRepositoryRep.GetList(r => arr.Contains(r.ParentID)).ToList();
                adds.AddRange(t.Where(r => r.IsParent == false));
                t = t.Where(r => r.IsParent == true).ToList();
                while (t.Count > 0)
                {
                    arr = t.Select(r => r.ID).ToList();
                    var ret = this.ProductTypeBasicRepositoryRep.GetList(r => arr.Contains(r.ParentID)).ToList();
                    adds.AddRange(ret.Where(r => r.IsParent == false));
                    adds.AddRange(t);
                    t.Clear();
                    t = ret.Where(r => r.IsParent == true).ToList();
                }
                var addItems = adds.Select(r => new ProductType()
                                {
                                    IsParent = r.IsParent,
                                    MallID = mallId,
                                    Name = r.Name,
                                    PositionTypeBasicID = r.ID,
                                    ParentPositionTypeBasicID = r.ParentID,
                                    Status = r.Status
                                }).ToList();
                var addItemIds = addItems.Select(r => r.ParentPositionTypeBasicID).ToList();
                var existItems = this.ProductTypeRepositoryRep.GetList(r => r.MallID == mallId && addItemIds.Contains(r.ParentPositionTypeBasicID)).ToList();
                var existItemsIds = existItems.Select(r => r.PositionTypeBasicID).ToList();
                var notExistItems = addItems.Where(r => !existItemsIds.Contains(r.PositionTypeBasicID)).ToList();
                var count = notExistItems.Count / 100;
                if (count * 100 < notExistItems.Count)
                {
                    count = count + 1;
                }
                for (int i = 1; i <= count; i++)
                {
                    var skip = (i - 1) * 100;
                    var items = notExistItems.Skip(skip).Take(100).ToList();
                    this.ProductTypeRepositoryRep.InsertBatch(items);
                }
                addItems.RemoveAll(r => existItemsIds.Contains(r.PositionTypeBasicID));
                var updateItems = existItems.Where(r => r.Status != Mallcoo.Lib.Enum.Status.Normal);
                foreach (var updateItem in updateItems)
                {
                    this.ProductTypeRepositoryRep.UpdateOne(x => x.ID == updateItem.ID, u => u.Set(x => x.Status, Mallcoo.Lib.Enum.Status.Normal));
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        public Result<List<ProductType>> ProductType(long mallId, long productTypeId)
        {
            var result = new Result<List<ProductType>>();
            try
            {
                result.Data = this.ProductTypeRepositoryRep.GetList(r => r.MallID == mallId && r.ParentPositionTypeBasicID == productTypeId && r.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 根据商场以及商品品类或淘宝类型查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productTypeID"></param>
        /// <param name="positionTypeBasicID"></param>
        /// <returns></returns>
        public Result<ProductType> GetEntityByIDOrBaseID(long mallID, long? productTypeID, long? positionTypeBasicID)
        {
            var result = new Result<ProductType>();
            try
            {
                //根据typeid查询
                if (productTypeID.HasValue && productTypeID.Value > 0)
                {
                    result.Data = this.ProductTypeRepositoryRep.Get(x => x.ID == productTypeID.Value && x.MallID == mallID);
                }
                else//根据positionTypeBasicID查询
                {
                    result.Data = this.ProductTypeRepositoryRep.Get(x => x.PositionTypeBasicID == positionTypeBasicID.Value && x.MallID == mallID);
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }

            return result;
        }

        /// <summary>
        /// 查询类型(如果productTypeId=0则查询两级数据)
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productTypeId"></param>
        /// <returns></returns>
        public Result<List<ProductType>> GetTwoStageProductType(long mallId, long productTypeId)
        {
            var result = new Result<List<ProductType>>();

            List<ProductType> ptypelist = new List<ProductType>();
            try
            {
                List<ProductType> list = this.ProductTypeRepositoryRep.GetList(r => r.MallID == mallId && r.ParentPositionTypeBasicID == productTypeId && r.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
                if (productTypeId == 0)
                {
                    foreach (var item in list)
                    {
                        var typelist = this.ProductTypeRepositoryRep.GetList(r => r.MallID == mallId && r.ParentPositionTypeBasicID == item.PositionTypeBasicID && r.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
                        if (typelist.Count > 0)
                        {
                            ptypelist.AddRange(typelist);
                        }
                    }
                    if (list.Count > 0)
                    {
                        ptypelist.AddRange(list);
                    }
                    result.Data = ptypelist;
                }
                else
                {
                    result.Data = list;
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        public Result DeleteProductType(long mallId, long productTypeId)
        {
            var result = new Result();
            try
            {
                var all = GetAllByProductTypeId(mallId, productTypeId);
                foreach (var item in all)
                {
                    this.ProductTypeRepositoryRep.UpdateOne(x => x.ID == item.ID, u => u.Set(x => x.Status, Mallcoo.Lib.Enum.Status.Deleted));
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }


        private List<ProductType> GetAllByProductTypeId(long mallId, long productTypeId)
        {
            var list = new List<ProductType>();
            var roots = this.ProductTypeRepositoryRep.GetList(r => r.MallID == mallId && r.PositionTypeBasicID == productTypeId).ToList();
            var t = roots.Where(r => r.IsParent == true).ToList();
            list.AddRange(roots);
            while (t.Count > 0)
            {
                var item = t.FirstOrDefault();
                list.AddRange(this.ProductTypeRepositoryRep.GetList(r => r.MallID == mallId && r.ParentPositionTypeBasicID == item.PositionTypeBasicID));
                t.Remove(item);
            }
            return list;
        }



        /// <summary>
        /// 获取子集目录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result<List<ProductTypeBasic>> GetSubs(int id)
        {
            var result = new Result<List<ProductTypeBasic>>();
            try
            {
                result.Data = this.ProductTypeBasicRepositoryRep.GetList(r => r.ParentID == id).ToList();
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }
    }
}
