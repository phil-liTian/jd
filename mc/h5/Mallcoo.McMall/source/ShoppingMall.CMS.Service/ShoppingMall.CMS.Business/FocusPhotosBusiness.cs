using Mallcoo.Lib.Enum;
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
    public class FocusPhotosBusiness
    {
        #region GetInstance

        private static Lazy<FocusPhotosBusiness> _instance = new Lazy<FocusPhotosBusiness>(() => new FocusPhotosBusiness());
        public static FocusPhotosBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private FocusPhotosBusiness()
        { }

        #region

        FocusPhotosRepository FocusPhotosRep
        {
            get { return RepositoryContainer.Resolve<FocusPhotosRepository>(); }
        }
        CustomerCategoryRepository CustomerCategoryRepositoryRep
        {
            get { return RepositoryContainer.Resolve<CustomerCategoryRepository>(); }
        }


        #endregion


        public Result<FocusPhotosCategory> Search(FocusPhotosSearch search)
        {
            var result = new Result<FocusPhotosCategory>() { Data = new FocusPhotosCategory() };
            try
            {
                if (search.MallID > 0)
                {
                    var query = FocusPhotosRepository.Filter.Where(r => r.MallID == search.MallID && r.Status == Status.Normal);
                    if (search.FocusPhotosType == Enum.FocusPhotosType.Search)
                    {
                        query &= FocusPhotosRepository.Filter.Where(r => r.FocusPhotosType == search.FocusPhotosType);
                    }
                    else
                    {
                        query &= FocusPhotosRepository.Filter.Where(r => r.FocusPhotosType == Enum.FocusPhotosType.None || r.FocusPhotosType == Enum.FocusPhotosType.Index);
                    }
                    result.Data.FocusPhotoEntity = FocusPhotosRep.Get(query);
                    var query1 = CustomerCategoryRepository.Filter.Where(x => x.MallID == search.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                    result.Data.CustomerCategoryList = CustomerCategoryRepositoryRep.GetList(query1).ToList();
                }
                else
                {
                    var query = FocusPhotosRepository.Filter.Where(r => r.ShopID == search.ShopID && r.Status == Status.Normal && r.FocusPhotosType == search.FocusPhotosType);
                    if (search.FocusPhotosType == Enum.FocusPhotosType.Search)
                    {
                        query &= FocusPhotosRepository.Filter.Where(r => r.FocusPhotosType == search.FocusPhotosType);
                    }
                    else
                    {
                        query &= FocusPhotosRepository.Filter.Where(r => r.FocusPhotosType == Enum.FocusPhotosType.None || r.FocusPhotosType == Enum.FocusPhotosType.Index);
                    }
                    result.Data.FocusPhotoEntity = FocusPhotosRep.Get(query);
                    var query1 = CustomerCategoryRepository.Filter.Where(x => x.ShopID == search.ShopID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                    result.Data.CustomerCategoryList = CustomerCategoryRepositoryRep.GetList(query1).ToList();
                }
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }

            return result;
        }

        /// <summary>
        /// 根据ID查询数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result<FocusPhotos> GetByID(long id)
        {
            var result = new Result<FocusPhotos>();
            try
            {
                result.Data = FocusPhotosRep.Get(id);
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }


        public Result<bool> FocusAdd(FocusPhotos entity)
        {
            var result = new Result<bool>();

            try
            {
                //if (entity.ShopID.HasValue && entity.ShopID > 0)
                //{
                //    entity.ShopName = MallShopBusiness.GetInstance.GetShopCompact(entity.ShopID.Value).Data.Name;
                //}
                if (entity.MallID > 0)
                {
                    entity.MallName = MallShopBusiness.GetInstance.GetMallCompact(entity.MallID).Data.Name;
                }
                FocusPhotosRep.Insert(entity);
                result.Data = true;
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }

            return result;
        }

        /// <summary>
        /// 修改APP首页滚动屏
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Result<bool> FocusUpdate(FocusPhotos entity)
        {
            var result = new Result<bool>();
            try
            {
                //if (entity.ShopID.HasValue && entity.ShopID > 0)
                //{
                //    entity.ShopName = MallShopBusiness.GetInstance.GetShopCompact(entity.ShopID.Value).Data.Name;
                //}
                if (entity.MallID > 0)
                {
                    entity.MallName = MallShopBusiness.GetInstance.GetMallCompact(entity.MallID).Data.Name;
                }
                this.FocusPhotosRep.UpdateOne(x => x.ID == entity.ID,
                      u => u.Set(x => x.PhotoInfoList, entity.PhotoInfoList)
                     .Set(x => x.MallName, entity.MallName)
                     .Set(x => x.ShopName, entity.ShopName)
                     .Set(x => x.UpdateTime, entity.UpdateTime)
                     .Set(x => x.Updator, entity.Updator)
                     .Set(x => x.UpdatorID, entity.UpdatorID)
                );
                result.Data = true;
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
