//using CMS.Auth.ServiceModel;
using Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class DeliverTemplateBusiness
    {
        #region GetInstance

        private static Lazy<DeliverTemplateBusiness> _instance = new Lazy<DeliverTemplateBusiness>(() => new DeliverTemplateBusiness());
        public static DeliverTemplateBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion


        DeliverTemplateRepository DeliverTemplateRep
        {
            get { return RepositoryContainer.Resolve<DeliverTemplateRepository>(); }
        }

        RegionRepository RegionRep
        {
            get { return RepositoryContainer.Resolve<RegionRepository>(); }
        }


        private DeliverTemplateBusiness()
        { }

        /// <summary>
        /// 已关联渠道的运费模板不支持冻结和删除
        /// </summary>
        /// <param name="entity"></param>
        private bool ChangeStatusCheck(long deliverTemplateID, Status status)
        {
            bool res = true;

            if (deliverTemplateID <= 0 || status == Status.Normal)
            {
                return true;
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                var channelList = work.ProductChannelRep.GetList(A => A.DeliverTemplateID == deliverTemplateID).ToList();

                if (channelList.Count > 0)
                {
                    res = false;
                }
            }

            return res;
        }

        private void GetRegion(DeliverTemplate entity)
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
            entity.DetailList.ForEach(r => list.AddRange(r.AreaIds));
            list = list.Distinct().ToList();
            var regions = this.RegionRep.GetList(r => list.Contains(r.ID)).ToList();
            if (entity.ProvinceID != 0)
            {
                var shen = regions.FirstOrDefault(r => r.ID == entity.ProvinceID);
                if (shen != null)
                {
                    entity.Province = shen.Name;
                }
                else
                {
                    throw new Exception("省的数据不存在");
                }
            }
            if (entity.CityID != 0)
            {
                var shi = regions.FirstOrDefault(r => r.ID == entity.CityID);
                if (shi != null)
                {
                    entity.City = shi.Name;
                }
            }
            if (entity.DistrictID != 0)
            {
                var qu = regions.FirstOrDefault(r => r.ID == entity.DistrictID);
                if (qu != null)
                {
                    entity.District = qu.Name;
                }
            }
            foreach (var detail in entity.DetailList)
            {
                if (detail.AreaIds.Count > 0)
                {
                    var areaNames = string.Join(",", regions.Where(r => detail.AreaIds.Contains(r.ID)).ToList().Select(r => r.Name).ToList());
                    detail.AreaNames = areaNames;
                }
            }
        }

        public Result AddUpdate(DeliverTemplate entity)
        {
            var result = new Result();
            try
            {
                if (entity.ID > 0)
                {
                    int same = 0;
                    if (entity.TierType == Enum.TierType.Group)
                    {
                        same = this.DeliverTemplateRep.GetList(r => r.Name == entity.Name && r.GroupID == entity.GroupID && r.ID != entity.ID).Count();
                    }
                    else
                    {
                        same = this.DeliverTemplateRep.GetList(r => r.Name == entity.Name && r.MallID == entity.MallID && r.ShopID == entity.ShopID && r.ID != entity.ID).Count();
                    }

                    if (same > 0)
                    {
                        throw new Exception("存在同名的运费模板");
                    }

                    if (!ChangeStatusCheck(entity.ID, entity.Status))
                    {
                        throw new Exception("已关联渠道的运费模板不支持冻结和删除");
                    }

                    var oldEntity = this.DeliverTemplateRep.Get(entity.ID);

                    if (oldEntity.TransportFormTypeList.Contains(Enum.TransportFormType.JDProduct))
                    {
                        if (entity.TransportFormTypeList.Contains(Enum.TransportFormType.JDProduct) == false)
                        {
                            throw new Exception("京东自营的运费模板，不支持变更为其它运费模板");
                        }
                    }


                    GetRegion(entity);

                    this.DeliverTemplateRep.UpdateOne(r => r.ID == entity.ID, r => r.Set(t => t.City, entity.City)
                                                                                 .Set(t => t.CityID, entity.CityID)
                                                                                 .Set(t => t.DistrictID, entity.DistrictID)
                                                                                 .Set(t => t.District, entity.District)
                                                                                 .Set(t => t.Description, entity.Description)
                                                                                 .Set(t => t.DetailList, entity.DetailList)
                                                                                 .Set(t => t.Name, entity.Name)
                                                                                 .Set(t => t.Province, entity.Province)
                                                                                 .Set(t => t.ProvinceID, entity.ProvinceID)
                                                                                 .Set(t => t.SendTime, entity.SendTime)
                                                                                 .Set(t => t.ShoulderFreightType, entity.ShoulderFreightType)
                                                                                 .Set(t => t.SatisfyPinkageType, entity.SatisfyPinkageType)
                                                                                 .Set(t => t.Status, entity.Status)
                                                                                 .Set(t => t.TransportFormTypeList, entity.TransportFormTypeList)
                                                                                 .Set(t => t.UpdateTime, entity.UpdateTime)
                                                                                 .Set(t => t.Updator, entity.Updator)
                                                                                 .Set(t => t.UpdatorID, entity.UpdatorID));


                }
                else
                {
                    var same = this.DeliverTemplateRep.GetList(r => r.Name == entity.Name && r.MallID == entity.MallID && r.ShopID == entity.ShopID).Count();
                    if (same == 0)
                    {
                        GetRegion(entity);
                        this.DeliverTemplateRep.Insert(entity);
                    }
                    else
                    {
                        throw new Exception("存在同名的运费模板");
                    }
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }


        public Result<DeliverTemplateDomain> Search(DeliverTemplateSearch search)
        {
            var result = new Result<DeliverTemplateDomain>()
            {
                Data = new DeliverTemplateDomain()
            };
            try
            {
                var filterList = new List<FilterDefinition<DeliverTemplate>>();
                filterList.Add(DeliverTemplateRepository.Filter.Where(r => r.ShopID == search.ShopId && r.TierType == search.TierType));
                if (search.Status != -99)
                {
                    var status = (Status)search.Status;
                    filterList.Add(DeliverTemplateRepository.Filter.Where(r => r.Status == status));
                }
                if (!string.IsNullOrWhiteSpace(search.Name))
                {
                    filterList.Add(DeliverTemplateRepository.Filter.Where(r => r.Name == search.Name));
                }
                if (search.SendTime > 0)
                {
                    filterList.Add(DeliverTemplateRepository.Filter.Where(r => r.SendTime == search.SendTime));
                }
                if (search.Shen > 0)
                {
                    filterList.Add(DeliverTemplateRepository.Filter.Where(r => r.ProvinceID == search.Shen));
                }
                if (search.Shi > 0)
                {
                    filterList.Add(DeliverTemplateRepository.Filter.Where(r => r.CityID == search.Shi));
                }
                if (search.Qu > 0)
                {
                    filterList.Add(DeliverTemplateRepository.Filter.Where(r => r.DistrictID == search.Qu));
                }
                if (search.BaoYou > 0)
                {
                    if (search.BaoYou == 1)
                    {
                        filterList.Add(DeliverTemplateRepository.Filter.Where(r => r.ShoulderFreightType == Enum.ShoulderFreightType.CustomFreight));
                    }
                    else
                    {
                        filterList.Add(DeliverTemplateRepository.Filter.Where(r => r.ShoulderFreightType == Enum.ShoulderFreightType.SellersShoulderFreight));
                    }
                }
                if (!string.IsNullOrWhiteSpace(search.KeyWords))
                {
                    filterList.Add(DeliverTemplateRepository.Filter.Where(r => r.Name.Contains(search.KeyWords) || r.Province.Contains(search.KeyWords) || r.City.Contains(search.KeyWords) || r.District.Contains(search.KeyWords)));
                }
                if (search.GroupID > 0)
                {
                    filterList.Add(DeliverTemplateRepository.Filter.Where(r => r.GroupID == search.GroupID));
                }
                var filter = DeliverTemplateRepository.Filter.And(filterList);

                result.Data.DeliverTemplates = this.DeliverTemplateRep.GetPageList(filter, search.PageIndex, search.PageSize).ToList();
                result.Data.Count = this.DeliverTemplateRep.GetList(filter).Count;
                result.Data.ShopId = search.ShopId;
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }
        /// <summary>
        /// 根据shopid查询运费模版
        /// </summary>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public Result<List<DeliverTemplate>> GetListByShopID(long shopID)
        {
            var result = new Result<List<DeliverTemplate>>();
            try
            {
                result.Data = this.DeliverTemplateRep.GetList(x => x.ShopID == shopID && x.Status == Status.Normal).ToList();
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error;
                result.Exception = ex;
            }
            return result;
        }

        public Result<DeliverTemplate> Get(int id, long mallId)
        {
            var result = new Result<DeliverTemplate>();
            try
            {
                result.Data = this.DeliverTemplateRep.Get(x => x.MallID == mallId && x.ID == id);
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        public Result<DeliverTemplate> GetForGroup(int id, long groupId)
        {
            var result = new Result<DeliverTemplate>();
            try
            {
                result.Data = this.DeliverTemplateRep.Get(x => x.GroupID == groupId && x.ID == id);
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        #region 获取公共商品层创建的所有可用运费模板基本信息列表
        /// <summary>
        /// 获取公共商品层创建的所有可用运费模板基本信息列表
        /// </summary>
        /// <returns></returns>
        public Result<List<DeliverTemplateByTierTypeModel>> GetListByTierType(long groupId = 0)
        {
            Result<List<DeliverTemplateByTierTypeModel>> result = new Result<List<DeliverTemplateByTierTypeModel>>();
            List<DeliverTemplate> list = DeliverTemplateRep.GetListByTierType(groupId);

            if (list != null && list.Count > 0)
            {
                result.Data = list.Select(x => Web.Util.ModelConverter.ConvertObject<DeliverTemplate, DeliverTemplateByTierTypeModel>(x)).ToList();
            }

            return result;
        }
        #endregion
    }
}
