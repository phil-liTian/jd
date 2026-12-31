using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity.Store;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 商户地址
    /// </summary>
    public class ShopAddressBusiness
    {
        #region GetInstance

        private static Lazy<ShopAddressBusiness> _instance = new Lazy<ShopAddressBusiness>(() => new ShopAddressBusiness());
        public static ShopAddressBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        /// <summary>
        /// 商户地址管理  仓储
        /// </summary>
        ShopAddressRepository shopAddressRep => RepositoryContainer.Resolve<ShopAddressRepository>();

        /// <summary>
        /// 地址库 仓储
        /// </summary>
        RegionRepository regionRep => RepositoryContainer.Resolve<RegionRepository>();
        #endregion

        /// <summary>
        /// 查询商户地址库列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result<ShopAddressDomain> Search(ShopAddressSearch search)
        {
            var result = new Result<ShopAddressDomain>() { Data = new ShopAddressDomain() };
            try
            {
                var filterList = new List<FilterDefinition<ShopAddress>>();
                filterList.Add(ShopAddressRepository.Filter.Where(r => r.Status == Mc.Mall.Enum.Status.Normal));
                if (search.GroupID > 0)
                {
                    filterList.Add(ShopAddressRepository.Filter.Where(r => r.GroupID == search.GroupID));
                }
                if (search.MallID > 0)
                {
                    filterList.Add(ShopAddressRepository.Filter.Where(r => r.MallID == search.MallID));
                }
                if (search.ShopID > 0)
                {
                    filterList.Add(ShopAddressRepository.Filter.Where(r => r.ShopID == search.ShopID));
                }

                var filter = ShopAddressRepository.Filter.And(filterList);
                var sortBy = ShopAddressRepository.Sort.Descending(r => r.UpdateTime);
                int limit = search.PageSize;
                int skip = (search.PageIndex - 1) * search.PageSize;

                result.Data.ShopAddressList = this.shopAddressRep.GetList(filter, null, sortBy, limit, skip);
                result.Data.Count = this.shopAddressRep.GetList(filter).Count;

                var countTest = this.shopAddressRep.Count(filter);//TODO,测试
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 获取一个商户地址
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result<ShopAddress> Get(long id, long mallID)
        {
            var result = new Result<ShopAddress>();
            try
            {
                result.Data = this.shopAddressRep.Get(x => x.ID == id && x.MallID == mallID);
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        #region 保存数据

        /// <summary>
        /// 保存或更新商户地址
        /// </summary>
        /// <param name="request"></param>
        public Result<long> Save(ShopAddress entity, OperatorUser user)
        {
            var result = new Result<long>();
            try
            {
                if (string.IsNullOrEmpty(entity.Contact))
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "请输入联系人";
                    return result;
                }
                if (string.IsNullOrEmpty(entity.Mobile) && string.IsNullOrEmpty(entity.Phone))
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "请输入联系人手机号或座机";
                    return result;
                }
                //校验省市区信息
                var checkRegionDataRes = CheckRegionData(entity);
                if (checkRegionDataRes.Code != CodeEnum.Success)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = checkRegionDataRes.Message;
                    return result;
                }

                if (entity.ID > 0)
                {
                    this.shopAddressRep.UpdateOne(r => r.ID == entity.ID, r => r
                                                                                 .Set(t => t.Contact, entity.Contact)
                                                                                 .Set(t => t.Mobile, entity.Mobile)
                                                                                 .Set(t => t.Phone, entity.Phone)
                                                                                 .Set(t => t.City, entity.City)
                                                                                 .Set(t => t.CityID, entity.CityID)
                                                                                 .Set(t => t.DistrictID, entity.DistrictID)
                                                                                 .Set(t => t.District, entity.District)
                                                                                 .Set(t => t.Province, entity.Province)
                                                                                 .Set(t => t.ProvinceID, entity.ProvinceID)
                                                                                 .Set(t => t.Town, entity.Town)
                                                                                 .Set(t => t.TownID, entity.TownID)
                                                                                 .Set(t => t.Address, entity.Address)
                                                                                 .Set(t => t.Status, entity.Status)
                                                                                 .Set(t => t.UpdateTime, DateTime.Now)
                                                                                 .Set(t => t.Updator, user.Name)
                                                                                 .Set(t => t.UpdatorID, user.UID));


                }
                else
                {
                    entity.CreateTime = DateTime.Now;
                    entity.Creator = user.Name;
                    entity.CreatorID = user.UID;
                    this.shopAddressRep.Insert(entity);
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = ex.Message.ToString();
                return result;
            }

            result.Data = entity.ID;//返回实体ID
            return result;

        }

        /// <summary>
        /// 校验和补充地址库信息
        /// </summary>
        /// <param name="entity"></param>
        private Result CheckRegionData(ShopAddress entity)
        {
            var result = new Result();

            try
            {

                var list = new List<int>();
                list.Add(entity.ProvinceID);
                if (entity.CityID != 0)
                {
                    list.Add(entity.CityID);
                }
                if (entity.DistrictID != 0)
                {
                    list.Add(entity.DistrictID);
                }
                if (entity.TownID != 0)
                {
                    list.Add(entity.TownID);
                }
                list = list.Distinct().ToList();
                var regions = this.regionRep.GetList(r => list.Contains(r.ID)).ToList();
                if (entity.ProvinceID != 0)
                {
                    var shen = regions.FirstOrDefault(r => r.ID == entity.ProvinceID);
                    if (shen != null)
                    {
                        entity.Province = shen.Name;
                    }
                    else
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "省的数据不存在";
                        return result;
                    }
                }
                if (entity.CityID != 0)
                {
                    var shi = regions.FirstOrDefault(r => r.ID == entity.CityID);
                    if (shi != null)
                    {
                        entity.City = shi.Name;
                    }
                    else
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "市的数据不存在";
                        return result;
                    }
                }
                if (entity.DistrictID != 0)
                {
                    var qu = regions.FirstOrDefault(r => r.ID == entity.DistrictID);
                    if (qu != null)
                    {
                        entity.District = qu.Name;
                    }
                    else
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "区的数据不存在";
                        return result;
                    }
                }

                if (entity.TownID != 0)
                {
                    var zhen = regions.FirstOrDefault(r => r.ID == entity.TownID);
                    if (zhen != null)
                    {
                        entity.Town = zhen.Name;
                    }
                }

            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error;
                result.Message = ex.Message.ToString();
                return result;
            }

            return result;

        }


        #endregion

        public Result<ShopAddress> GetByGroupID(long id, long groupId)
        {
            var result = new Result<ShopAddress>();
            try
            {
                result.Data = this.shopAddressRep.Get(x => x.ID == id && x.GroupID == groupId);
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }
    }
}
