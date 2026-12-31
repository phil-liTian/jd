using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ShoppingMall.Repository;
using ShoppingMall.Entity;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Enum;
using Mc.Mall.Enum;
using ShoppingMall.CMS.Repository.MongoDB;
using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.BusinessModel.Api.Response;
using ShoppingMall.CMS.BusinessModel.Api.Request;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using Newtonsoft.Json;
using ShoppingMall.Entity.Other;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Service;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.Entity.Fulu;
using ShoppingMall.ThirdParty.Service.Impl.Settlement;
using System.Linq.Expressions;
using ShoppingMall.CMS.Business.ThirdPlatform;
//using CMS.Auth.ServiceModel;

namespace ShoppingMall.CMS.Business
{
    public class ProductChannelBusiness
    {
        #region GetInstance

        private static Lazy<ProductChannelBusiness> _instance = new Lazy<ProductChannelBusiness>(() => new ProductChannelBusiness());
        public static ProductChannelBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private ProductChannelBusiness()
        { }

        #region Repository Init
        /// <summary>
        /// 物流模板 仓储
        /// </summary>
        DeliverTemplateRepository DeliverRep
        {
            get { return RepositoryContainer.Resolve<DeliverTemplateRepository>(); }
        }

        /// <summary>
        /// 平台佣金配置 仓储
        /// </summary>
        private PlatformBrokerageConfigRepository platformBrokerageConfigRep => RepositoryContainer.Resolve<PlatformBrokerageConfigRepository>();

        /// <summary>
        /// 福禄账号配置
        /// </summary>
        FuluAccountConfigRepository fuluAccountConfigRepo => RepositoryContainer.Resolve<FuluAccountConfigRepository>();
        #endregion

        #region  [Chongfei Wang]当渠道删除时，是否自动删除所关联公共商品库？

        //ProductRepository photoRep
        //{
        //    get { return RepositoryContainer.Resolve<PhotoRepository>(); }
        //}

        #endregion

        #region 查询
        public Result<ProductChannelDomain> GetList(ProductChannelSearch search)
        {
            var result = new Result<ProductChannelDomain>() { Data = new ProductChannelDomain() };

            IEnumerable<long> groupChannelIds = null;

            if (search.IncludeGroup && search.MallID > 0)
            {
                var mallconfig = MallConfigBusiness.GetInstance.Get(search.MallID)?.Data ?? new MallConfig();
                if (mallconfig.IsUseGroup)
                {
                    groupChannelIds = platformBrokerageConfigRep.GetListByMallID(mallconfig.GroupID, search.MallID).Select(x => x.ProductChannelID);
                }
            }

            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    Expression<Func<ProductChannel, bool>> predicate = GetPredicate(search, groupChannelIds);

                    var query = work.Set<ProductChannel>().AsNoTracking().AsExpandable().Where(predicate).OrderByDescending(r => r.CreateTime);
                    var skip = (search.PageIndex - 1) * search.PageSize;
                    var entitys = query.Skip(skip).Take(search.PageSize).ToList();

                    if (entitys != null && entitys.Count > 0)
                    {
                        result.Data.ProductChannels = entitys.Select(x => Web.Util.ModelConverter.ConvertObject<ProductChannel, ProductChannelModel>(x)).ToList();

                        #region 获取其对应的运费模板的名称 并拼接在结果集上
                        IEnumerable<long> deliverIDList = result.Data.ProductChannels.Select(x => x.DeliverTemplateID);
                        List<DeliverTemplate> deliverList = DeliverRep.GetListNameByIDs(deliverIDList);
                        if (deliverList != null && deliverList.Count > 0)
                        {
                            foreach (var productChannelModel in result.Data.ProductChannels)
                            {
                                DeliverTemplate deliver = deliverList.FirstOrDefault(x => x.ID == productChannelModel.DeliverTemplateID);
                                productChannelModel.DeliverTemplateName = deliver?.Name;
                            }
                        }
                        #endregion
                    }

                    result.Data.ProductChannelCount = work.Set<ProductChannel>().AsNoTracking().AsExpandable().Where(predicate).Count();
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        private static Expression<Func<ProductChannel, bool>> GetPredicate(ProductChannelSearch search, IEnumerable<long> groupChannelIds)
        {
            var predicate = PredicateBuilder.True<ProductChannel>();
            if (groupChannelIds?.Count() > 0)
            {
                predicate = predicate.And(r => (r.MallID == 0 && r.GroupID == search.GroupID) || groupChannelIds.Contains(r.ID));
            }
            else
            {
                predicate = predicate.And(r => r.MallID == 0 && r.GroupID == search.GroupID);
            }
            if (search.Id > 0)
            {
                predicate = predicate.And(r => r.ID == search.Id);
            }

            if (!string.IsNullOrEmpty(search.Name))
            {
                predicate = predicate.And(r => r.Name.Contains(search.Name) || r.Comment.Contains(search.Name));
            }

            if (search.CreatedOn_Start.HasValue)
            {
                predicate = predicate.And(r => r.CreateTime >= search.CreatedOn_Start.Value);
            }
            if (search.CreatedOn_End.HasValue)
            {
                var time = search.CreatedOn_End.Value.AddDays(1).AddSeconds(-1);
                predicate = predicate.And(r => r.CreateTime <= time);
            }
            if (search.SourceType.HasValue)
            {
                if (search.SourceType.Value == -2)
                {
                    //表示所有第三方供货商渠道，已通过API接入的方式
                    predicate = predicate.And(r => r.SourceType != ProductSource3TP.None && r.SourceType != ProductSource3TP.MallCoo);
                }
                else
                {
                    predicate = predicate.And(r => r.SourceType == (ProductSource3TP)search.SourceType.Value);
                }
            }

            return predicate;
        }

        /// <summary>
        /// 查询渠道
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result<ProductChannelDomain> GetChannels(long id = 0, long groupId = 0)
        {
            var result = new Result<ProductChannelDomain>() { Data = new ProductChannelDomain() };

            try
            {
                var entities = new List<ProductChannel>();
                using (UnitOfWork work = new UnitOfWork())
                {
                    var predicate = PredicateBuilder.True<ProductChannel>();
                    if (id > 0)
                    {
                        predicate = predicate.And(r => r.ID == id);
                    }
                    predicate = predicate.And(x => x.GroupID == groupId);
                    entities = work.Set<ProductChannel>().AsNoTracking().AsExpandable().Where(predicate).ToList();
                }
                if (entities.Count > 0)
                {
                    result.Data.ProductChannels = entities.Select(x => Web.Util.ModelConverter.ConvertObject<ProductChannel, ProductChannelModel>(x)).ToList();
                    result.Data.ProductChannelCount = entities.Count();
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 查询平台分账商场配置需要的渠道
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result<ProductChannelDomain> GetChannelsBySourceType(ProductChannelSourceTypeSearch search)
        {
            var result = new Result<ProductChannelDomain>() { Data = new ProductChannelDomain() };

            try
            {
                var entities = new List<ProductChannel>();
                using (UnitOfWork work = new UnitOfWork())
                {
                    var predicate = PredicateBuilder.True<ProductChannel>();
                    if (search != null)
                    {
                        if (search.SourceTypes != null && search.SourceTypes.Count > 0)
                        {
                            predicate = predicate.And(r => search.SourceTypes.Contains(r.SourceType));
                        }
                    }
                    predicate = predicate.And(r => r.GroupID == search.GroupID);

                    entities = work.Set<ProductChannel>().AsNoTracking().AsExpandable().Where(predicate).ToList();
                }
                if (entities.Count > 0)
                {
                    result.Data.ProductChannels = entities.Select(x => Web.Util.ModelConverter.ConvertObject<ProductChannel, ProductChannelModel>(x)).ToList();
                    result.Data.ProductChannelCount = entities.Count();
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }
        #endregion

        #region 渠道增加，修改

        /// <summary>
        /// 增加，修改
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result AddUpdateEntity(ProductChannel entity, OperatorUser user)
        {
            var result = new Result();
            try
            {
                if (entity.ID > 0)
                {
                    ProductChannel productChannel = null;
                    using (UnitOfWork work = new UnitOfWork())
                    {
                        productChannel = work.ProductChannelRep.Get(entity.ID);
                        if (productChannel == null)
                        {
                            throw new Exception("渠道不存在");
                        }
                        if (productChannel.UpdateTime.ToString("yyyy-mm-dd hh:mm:ss") != entity.UpdateTime.ToString("yyyy-mm-dd hh:mm:ss"))
                        {
                            throw new Exception("渠道已经编辑过,请刷新页面在修改");
                        }
                        var same = work.ProductChannelRep.Get(r => r.Name == entity.Name && r.ID != entity.ID);//有必要优化，减少一次查询
                        if (same != null)
                        {
                            throw new Exception("渠道名称重复");
                        }
                        long last_DeliverID = productChannel.DeliverTemplateID;

                        if (productChannel.SourceType == ProductSource3TP.JD && last_DeliverID != entity.DeliverTemplateID)
                        {
                            var deliverTemplate = DeliverRep.Get(entity.DeliverTemplateID);

                            if (deliverTemplate.TransportFormTypeList.Contains(TransportFormType.JDProduct) == false)
                            {
                                throw new Exception("京东自营渠道的运费模板，不支持变更非京东自营运送方式的运费模板");
                            }
                        }

                        productChannel.UpdateTime = DateTime.Now;
                        productChannel.UpdatorID = user.UID;
                        productChannel.Updator = user.Name;
                        productChannel.Name = entity.Name;
                        productChannel.GroupID = entity.GroupID;
                        productChannel.Comment = entity.Comment;
                        productChannel.DeliverTemplateID = entity.DeliverTemplateID;
                        //productChannel.SourceType = entity.SourceType;//已经创建的运费模板，不再支持修改来源类型，否则会导致京东商品订单运费错乱
                        productChannel.IsCrossBorderTran = entity.IsCrossBorderTran;
                        productChannel.PlatformCustomsRecordNo = entity.PlatformCustomsRecordNo;
                        productChannel.PlatformCustomsRecordName = entity.PlatformCustomsRecordName;

                        work.ProductChannelRep.Update(productChannel);
                        work.Save();

                        #region 如果变更运费模板，则将其下所有商品的运费模板全部变更
                        if (last_DeliverID > 0 && last_DeliverID != productChannel.DeliverTemplateID)
                        {
                            work.ProductRep.BatchUpdateDeliverIDByChannel(productChannel.ID, productChannel.DeliverTemplateID);
                        }
                        #endregion
                    }
                }
                else
                {
                    using (UnitOfWork work = new UnitOfWork())
                    {
                        if (string.IsNullOrEmpty(entity.Name))
                        {
                            throw new Exception("渠道名称不可为空");
                        }

                        var same = work.ProductChannelRep.Get(r => r.Name == entity.Name);
                        if (same != null)
                        {
                            throw new Exception("渠道名称重复");
                        }
                        if (entity.PlatformCustomsRecordName == null)
                        {
                            entity.PlatformCustomsRecordName = "";
                        }
                        if (entity.PlatformCustomsRecordNo == null)
                        {
                            entity.PlatformCustomsRecordNo = "";
                        }

                        entity.CreatorID = user.UID;
                        entity.Creator = user.Name;
                        entity.UpdatorID = user.UID;
                        entity.Updator = user.Name;
                        entity = work.ProductChannelRep.Insert(entity);
                        work.Save();

                        //新增渠道时，如果某商场有‘全部’类型的批量改价记录，则需要新增一条该渠道的批量改价记录
                        //MallID={mallid}+ ChannelID={-2} 获取‘全部’类型的批量改价记录，取最新的一条
                        //按照记录上的Scale，生成一条PriceScaleRecord记录
                        PCLSyncBusiness.GetInstance.ConductChannelPriceScale(entity);
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                result.SetException(ex);
                return result;
            }
        }
        #endregion

        #region 接口
        /// <summary>
        /// 获取商品库列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public List<ProductChannelResponse> GetList(ProductChannelRequest request)
        {
            var result = new List<ProductChannelResponse>();

            using (UnitOfWork work = new UnitOfWork())
            {
                var predicate = PredicateBuilder.True<ProductChannel>();
                if (!string.IsNullOrEmpty(request.Name))
                {
                    predicate = predicate.And(r => r.Name.Contains(request.Name));
                }
                predicate = predicate.And(r => r.Status == Status.Normal);
                var query = work.Set<ProductChannel>().AsNoTracking().AsExpandable().Where(predicate).OrderByDescending(r => r.UpdateTime);

                if (query != null && query.Count() > 0)
                {
                    result = query.Select(o => new ProductChannelResponse { ID = o.ID, Name = o.Name }).ToList(); ;
                }

            }

            return result;
        }

        #endregion


        /// <summary>
        /// 通过Id 集合获取渠道信息
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<ProductChannelModel> GetListByIds(List<long> ids)
        {
            var result = new List<ProductChannelModel>();
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var predicate = PredicateBuilder.True<ProductChannel>();
                    if (ids != null && ids.Count > 0)
                    {
                        predicate = predicate.And(r => ids.Contains(r.ID));
                    }

                    var query = work.Set<ProductChannel>().AsNoTracking().AsExpandable().Where(predicate).OrderByDescending(r => r.UpdateTime);
                    var entitys = query.ToList();

                    if (entitys != null && entitys.Count > 0)
                    {
                        result = entitys.Select(x => Web.Util.ModelConverter.ConvertObject<ProductChannel, ProductChannelModel>(x)).ToList();
                    }

                }
            }
            catch (Exception ex)
            {

            }
            return result;
        }


        /// <summary>
        /// 查询jdvop 账户余额
        /// </summary>
        /// <returns></returns>
        public async Task<Result<string>> GetAccountBalance(ProductSource3TP type)
        {
            return await ThirdPlatformFactory.GetInstance.GetAccountBalance(type);
        }


        /// <summary>
        /// 获取指定渠道的清结算中心资金池余额集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Result<List<SettlementBalanceModel>>> GetSettlementBalanceList(GetSettlementBalanceListRequest request)
        {
            //入参校验
            if (request == null || request.ChannelID <= 0)
            {
                return Result<List<SettlementBalanceModel>>.Error(CodeEnum.ParamError, "入参有误");
            }

            //获取渠道对应的平台配置集合
            List<PlatformBrokerageConfig> pbConfigList = platformBrokerageConfigRep.GetListByChannel(request.ChannelID);
            //必须要是打开了预算控制开关的配置
            pbConfigList = pbConfigList.Where(x => x.OpenBudgetControl).ToList();
            if (pbConfigList.Count == 0)
            {
                return Result<List<SettlementBalanceModel>>.Success(null);
            }

            #region 调用清结算中心查询余额接口
            FuluAccountConfig fuluConfig = fuluAccountConfigRepo.GetByMallId(0);
            string ispNo = fuluConfig != null ? fuluConfig.AppID : "";
            var getCashPoolListRequest = new ThirdParty.Service.Impl.Settlement.Request.GetCashPoolMoneyListRequest()
            {
                ISPNO = ispNo,
                MallIDList = pbConfigList.Select(x => x.MallID).ToList(),
                CashPlatformID = SettlementConfig.CashPlatformID
            };
            var getCashPoolListResponse = await GetCashPoolMoneyListService.GetInstance.Execute(getCashPoolListRequest, 0, ispNo);
            if (getCashPoolListResponse.Code != (int)CodeEnum.Success)
            {
                return Result<List<SettlementBalanceModel>>.Error((CodeEnum)getCashPoolListResponse.Code, getCashPoolListResponse.Msg);
            }
            if (getCashPoolListResponse.Data == null || getCashPoolListResponse.Data.Count == 0)
            {
                return Result<List<SettlementBalanceModel>>.Success(null);
            }
            #endregion

            #region 拼接结果集
            List<SettlementBalanceModel> modelList = new List<SettlementBalanceModel>();
            foreach (var cashPoolInfo in getCashPoolListResponse.Data)
            {
                PlatformBrokerageConfig pbConfig = pbConfigList.FirstOrDefault(x => x.MallID == cashPoolInfo.MallID);
                if (pbConfig == null)
                {
                    continue;
                }

                modelList.Add(new SettlementBalanceModel()
                {
                    MallID = cashPoolInfo.MallID,
                    MallName = pbConfig.MallName,
                    Balance = cashPoolInfo.AvailableMoney
                });
            }
            #endregion

            return Result<List<SettlementBalanceModel>>.Success(modelList);
        }
    }
}
