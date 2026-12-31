using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

using ShoppingMall.Repository;
using ShoppingMall.Entity;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Enum;
using Mallcoo.Lib.Enum;
using ShoppingMall.CMS.Repository.MongoDB;
using Mc.MPUserIdentity.ContractModel;
//using CMS.Auth.ServiceModel;

namespace ShoppingMall.CMS.Business
{
    public class PCLBusiness
    {
        #region GetInstance

        private static Lazy<PCLBusiness> _instance = new Lazy<PCLBusiness>(() => new PCLBusiness());
        public static PCLBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private PCLBusiness()
        { }
        PhotoRepository photoRep
        {
            get { return RepositoryContainer.Resolve<PhotoRepository>(); }
        }
        ProductChosenRepository ProductChosenRep
        {
            get { return RepositoryContainer.Resolve<ProductChosenRepository>(); }
        }
        MallConfigRepository MallConfigRepositoryRep
        {
            get { return RepositoryContainer.Resolve<MallConfigRepository>(); }
        }

        private static ProductExpandRepository productExpandRep => RepositoryContainer.Resolve<ProductExpandRepository>();

        /// <summary>
        /// 查询商品
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result<ProductDomain> Search(ProductSearch search)
        {
            var result = new Result<ProductDomain>() { Data = new ProductDomain() };
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    search.sd = "asc"; search.sf = "OnSaleStatus";
                    var query = MallProductBusiness.GetInstance.GetSearchQuery(work, search);

                    var skip = (search.PageIndex - 1) * search.PageSize;
                    var entitys = query.Skip(skip).Take(search.PageSize).ToList();
                    result.Data.Products = entitys;
                    result.Data.ProductCount = query.Select(x => x.ID).Count();

                    var productIds = entitys.Select(r => r.ID).Distinct().ToList();
                    var predicate1 = PredicateBuilder.True<ProductSpec>();
                    predicate1 = predicate1.And(r => productIds.Contains(r.ProductID) && r.Status == Status.Normal);
                    var productSpecs = work.Set<ProductSpec>().AsNoTracking().AsExpandable().Where(predicate1).ToList();
                    foreach (var productSpec in productSpecs)
                    {
                        if (productSpec.Status == Status.Normal)
                        {
                            result.Data.ProductSaleDescs.Add(new ProductSaleDesc()
                            {
                                ID = productSpec.ID,
                                ProductID = productSpec.ProductID,
                                PropertyValueNames = productSpec.PropertyValueNames,
                                SaleCount = productSpecs.Where(r => r.PropertyValueIds == productSpec.PropertyValueIds && r.ProductID == productSpec.ProductID).Sum(r => r.SaleCount),//productSpec.SaleCount,
                                StoreCount = productSpec.StoreCount,
                                SkuCode = productSpec.Code,
                                Status = productSpec.Status,
                                IsDefault = productSpec.IsDefault
                            });
                        }
                    }
                    #region sku
                    result.Data.ProductSpecExpenses = new List<ProductSpecExpenses>();
                    //var pse_Predicate = PredicateBuilder.True<ProductSpecExpenses>();
                    foreach (var product in entitys)
                    {
                        //var pse_Predicate = PredicateBuilder.True<ProductSpecExpenses>();
                        //pse_Predicate = pse_Predicate.And(x => x.MallID == product.MallID && x.ProductID == product.ID);
                        //result.Data.ProductSpecExpenses.AddRange(work.Set<ProductSpecExpenses>().AsNoTracking().AsExpandable().Where(pse_Predicate));

                        result.Data.ProductSpecExpenses.AddRange(work.ProductSpecExpenses.GetList(x => x.MallID == product.MallID && x.ProductID == product.ID && x.Status == Status.Normal));
                    }
                    //result.Data.ProductSpecExpenses = work.Set<ProductSpecExpenses>().AsNoTracking().AsExpandable().Where(pse_Predicate).ToList();
                    #endregion


                    #region 公共商品库渠道与商品对应表

                    foreach (var product in entitys)
                    {
                        var productChannel = work.Set<ProductChannel>().AsNoTracking().AsExpandable()
                            .Where(r => r.ID == product.ChannelID).FirstOrDefault();
                        result.Data.ProductChannelMapList.Add(new ProductChannelMapDomain()
                        {
                            ProductID = product.ID,
                            ProductChannel = productChannel
                        });
                    }

                    #endregion

                }
                if (result.Data.Products.Count > 0)
                {
                    var ids = result.Data.Products.Select(r => r.ID).ToList();
                    result.Data.PhotoUrls = this.photoRep.GetList(r => ids.Contains(r.RID) && r.Type == PhotoType.ProductPhoto && r.IsDefault == true).ToList();
                    result.Data.ProductExpands = productExpandRep.GetList(x => ids.Contains(x.ProductId));
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 修改上架、下架状态,修改商品启用，禁用，删除状态
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Result<Product> UpdateOnSaleStatus(Product entity)
        {
            var result = new Result<Product>();
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var model = work.ProductRep.Get(x => x.ID == entity.ID);
                    result.Data = model;
                    if (model != null)
                    {
                        model.OnSaleStatus = entity.OnSaleStatus;
                        model.Status = entity.Status;

                        model.OnSaleTime = entity.OnSaleTime;
                        model.UpdateTime = entity.UpdateTime;
                        model.Updator = entity.Updator;
                        model.UpdatorID = entity.UpdatorID;

                        work.ProductRep.Update(model);
                        work.Save();

                    }
                    else
                    {
                        result.Message = "参数错误";
                        result.Code = CodeEnum.Error;
                    }
                }


            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }

    }
}
