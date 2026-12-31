using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.InnerAuth;
using Mc.Custom.Entity.TGL;
using Mc.Custom.Entity.TGL.SportData;
using Mc.Custom.Entity.XC;
using Mc.Custom.Enum;
using Mc.Custom.Enum.InnerAuth;
using Mc.Custom.MP.Repository;
using Mc.Custom.MP.Repository.DYC;
using Mc.Custom.MP.Repository.InnerAuth;
using Mc.Custom.MP.Repository.TGL;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class TGLBusiness : BaseBusiness
    {
        //private static WYOrganizationRepository wYOrganizationRepository => RepositoryContainer.Resolve<WYOrganizationRepository>();
        //private static WYHotSearchCustomRepository _HotSearchCustomRepository => RepositoryContainer.Resolve<WYHotSearchCustomRepository>();
        //private static WYSelectionCustomRepository _SelectionCustomRepository => RepositoryContainer.Resolve<WYSelectionCustomRepository>();
        private static AutoIncrementedRepository autoIncrementedRepository => RepositoryContainer.Resolve<AutoIncrementedRepository>();

        private static TGLHomeCustomRepository _HomeCustomRepository => RepositoryContainer.Resolve<TGLHomeCustomRepository>();

 		private static MLong_CustomRepostory<DollMachineConfig> DollMachineConfigRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<DollMachineConfig>>();
        private static MLong_CustomRepostory<DollMachineRecord> DollMachineRecordRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<DollMachineRecord>>();

        private static TGLComponentsCustomRepository _ComponentsRepository => RepositoryContainer.Resolve<TGLComponentsCustomRepository>();

        private static MLong_CustomRepostory<ADConfig> ADConfigRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<ADConfig>>();

        private static MLong_CustomRepostory<TGLSportConfig> sportConfigRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<TGLSportConfig>>();
        private static MLong_CustomRepostory<TGLSportsRewardLog> sportRewardRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<TGLSportsRewardLog>>();
        private static MString_CustomRepostory<TGLSportsRecordData> SportsRecordDataRepository => RepositoryContainer.Resolve<MString_CustomRepostory<TGLSportsRecordData>>();
        
        private static MLong_CustomRepostory<TGLBonusConfig> tglBonusRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<TGLBonusConfig>>();
        private static MLong_CustomRepostory<TGLTagContent> tagContentRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<TGLTagContent>>();
        /// <summary>
        /// 跑道协议
        /// </summary>
        private static RunwayAgreementConfigRepository runwayAgreementConfigRepository => RepositoryContainer.Resolve<RunwayAgreementConfigRepository>();


        #region 新城首页及吾悦精选定制

        public async Task InsertHome(TGLHomeConfig homeCustom)
        {
            await _HomeCustomRepository.InsertAsync(homeCustom);
        }
        public async Task<TGLHomeConfig> GetHome(long mallId)
        {
            return await _HomeCustomRepository.GetAsync(x => x.MallID == mallId);
        }
        public async Task<bool> SaveHome(TGLHomeConfig entity)
        {
            return await _HomeCustomRepository.FindOneAndUpdateAsync(e => e.MallID == entity.MallID, entity, isUpsert: true) != null;
        }
        public async Task<bool> UpdateHome(TGLHomeConfig entity)
        {
            return await _HomeCustomRepository.UpdateHomeConfigAsync(entity.ID, entity);
        }
        //public async Task<List<WYHotSearchCustom>> GetHotSearchCustom(long mallId)
        //{
        //    return await _HotSearchCustomRepository.GetListAsync(x => x.MallID == mallId);
        //}
        //public async Task<WYSelectionCustom> GetSelectionCustom(long mallId)
        //{
        //    return await _SelectionCustomRepository.GetAsync(x => x.MallID == mallId);
        //}
        //public async Task<bool> SaveHome(WYHomeCustom entity)
        //{
        //    return await _HomeCustomRepository.FindOneAndUpdateAsync(e => e.MallID == entity.MallID, entity, isUpsert: true) != null;
        //}
        //public async Task<bool> SaveHotSearch(List<WYHotSearchCustom> list, long mallid)
        //{
        //    await _HotSearchCustomRepository.DeleteManyAsync(h => h.MallID == mallid);
        //    await _HotSearchCustomRepository.InsertBatchAsync(list);
        //    return true;
        //}
        //public async Task<bool> SaveSelectionCustom(WYSelectionCustom entity)
        //{
        //    return await _SelectionCustomRepository.FindOneAndUpdateAsync(e => e.MallID == entity.MallID, entity, isUpsert: true) != null;
        //}

        #endregion


        /// <summary>
        /// 娃娃机规则配置
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<DollMachineConfig> DollMachineConfigList(long mallid)
        {
            var config = await DollMachineConfigRepostory.GetAsync(x => x.MallID == mallid);
            var cardsResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallid
            });
            if (config == null)
            {
                config = new DollMachineConfig()
                {
                    MallID = mallid,
                    IsDel = false,
                    Rules = new List<CardDollMachineRule>(),
                };
            }
            if (cardsResult.Code == 1)
            {
                cardsResult.Data.ForEach(item =>
                {
                    var r = config.Rules.FirstOrDefault(x => x.CardTypeId == item.ID);
                    if (r == null)
                    {
                       var  subitem= config.Rules.FirstOrDefault(x => x.CardLevel == (int)item.CardLevel&&x.CardTypeId==0);
                        if (subitem !=null)
                        {
                            config.Rules.Remove(subitem);
                            config.Rules.Add(new CardDollMachineRule()
                            {
                                CardLevel = (int)item.CardLevel,
                                CardTypeId = item.ID,
                                CardTitle = item.Title,
                                LimitOfDay = subitem.LimitOfDay,
                                Points = subitem.Points,
                                Status = subitem.Status
                            });
                        }
                        else
                        {
                            config.Rules.Add(new CardDollMachineRule()
                            {
                                CardLevel = (int)item.CardLevel,
                                CardTypeId = item.ID,
                                CardTitle = item.Title,
                                LimitOfDay = 0,
                                Points = 0,
                                Status = 0
                            });
                        }
                    }
                });
            }
            return config;
        }

        /// <summary>
        /// 娃娃机保存
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.TGL.DollMachineConfig")]
        public async Task<(bool,string)> SaveDollMachineConfig(long id,DollMachineConfig entity)
        {
            try
            {
                entity = DefaultVal<DollMachineConfig>(entity);
                await DollMachineConfigRepostory.FindOneAndUpdateAsync(x => x.MallID == entity.MallID, entity,true);
                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        /// <summary>
        /// 娃娃机积分扣除记录
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="UserName"></param>
        /// <param name="Mobile"></param>
        /// <param name="CardNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<DollMachineRecord>, long>> SearchDollMachineRecord(long mallid, string UserName, string Mobile,string CardNo,int? CardLevel, DateTime? OperationTimebegin, DateTime? OperationTimeend, int? pageIndex = null, int? pageSize = null)
        {
            Expression<Func<DollMachineRecord, bool>> filter = x => x.MallID == mallid;
            if (!string.IsNullOrEmpty(UserName))
            {
                filter = filter.And(x => x.UserName.Contains(UserName));
            }
            if (!string.IsNullOrEmpty(Mobile))
            {
                filter = filter.And(x => x.Mobile == Mobile);
            }
            if (!string.IsNullOrEmpty(CardNo))
            {
                filter = filter.And(x => x.CardNo.Contains(CardNo));
            }
            if (CardLevel.HasValue)
            {
                filter = filter.And(x => x.CardLevel == CardLevel.Value);
            }
            if(OperationTimebegin.HasValue&& OperationTimeend.HasValue)
            {
                filter = filter.And(x => x.OperationTime>= OperationTimebegin.Value&& x.OperationTime < OperationTimeend.Value.AddDays(1));
            }
            return await DollMachineRecordRepostory.TupleList(filter, null, x => x.ID, SortType.Descending, null, null, pageIndex, pageSize);
        }

        #region 前滩太古里 定制组件配置
        public async Task<TGLComponentsConfig> GetComponentsConfig(long mallId)
        {
            return await _ComponentsRepository.GetAsync(x => x.MallID == mallId);
        }

        public async Task<Tuple<bool, string>> SaveComponentConfig(TGLComponentsConfig entity)
        {
            try
            {
                entity = DefaultVal<TGLComponentsConfig>(entity);
                if (entity.ID > 0)
                {
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdatorID = CurrentUser.UserId;
                    entity.Updator = CurrentUser.UserName;
                    await _ComponentsRepository.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    entity.CreateTime = DateTime.Now;
                    entity.CreatorID = CurrentUser.UserId;
                    entity.Creator = CurrentUser.UserName;
                    await _ComponentsRepository.InsertAsync(entity);
                }
                return new Tuple<bool, string>(true, string.Empty);
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }

        #endregion



        #region 定制 广告配置
        public async Task<Tuple<List<ADConfig>, long>> GetADConfigList(long mallid, string title, int? status, int? pageIndex = null, int? pageSize = null)
        {
            Expression<Func<ADConfig, bool>> filter = x => x.MallID == mallid && !x.IsDel;
            if (!string.IsNullOrEmpty(title))
            {
                filter = filter.And(x => x.Title.Contains(title));
            }
            if (status.HasValue)
            {
                filter = filter.And(x => x.Status == (Mall.Enum.Status)status.Value);
            }
            return await ADConfigRepository.TupleList(filter, null, x => x.Rank, SortType.Descending, null, null, pageIndex, pageSize);
        }

        public async Task<ADConfig> GetADConfig(long id)
        {
            return await ADConfigRepository.GetAsync(x => x.ID == id);
        }

        public async Task UpdateADConfig(ADConfig focusPhoto)
        {
            await ADConfigRepository.UpdateOneAsync(e => e.ID == focusPhoto.ID, focusPhoto);
        }

        public async Task InsertADConfig(ADConfig model)
        {
            await ADConfigRepository.InsertAsync(model);
        }


        /// <summary>
        /// 更改状态
        /// </summary>
        /// <param name="photo"></param>
        /// <returns></returns>
        public async Task<bool> UpdateFocusPhotoStatus(ADConfig photo)
        {
            var filter = MLong_CustomRepostory<ADConfig>.Filter.Where(e => e.ID == photo.ID);
            var updator = Builders<ADConfig>.Update.Set(e => e.Status, photo.Status)
                .Set(e => e.IsDel, photo.IsDel).Set(e => e.UpdateTime, photo.UpdateTime)
                .Set(e => e.UpdatorID, photo.UpdatorID).Set(e => e.Updator, photo.Updator);
            return await ADConfigRepository.FindOneAndUpdateAsync(filter, update: updator) != null;
        }

        #endregion


        #region 智能跑道 跑步奖励配置

        /// <summary>
        /// 生成跑步奖励规则编码
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<string> GenerateSportRewardRuleNo(long mallID)
        {
            return await autoIncrementedRepository.GetSerialNumberWidthMallID("TGLSportConfig", "SportRewardRuleNo", mallID);
        }


        public async Task<TGLSportConfig> GetSportConfigByMallID(long mallID)
        {
            return await sportConfigRepository.GetAsync(x => x.MallID == mallID);
        }
        public async Task<TGLSportConfig> GetSportConfigByID(long id)
        {
            return await sportConfigRepository.GetAsync(x => x.ID == id);
        }

        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.TGL.SportData.TGLSportConfig")]
        public async Task SaveSportConfig(TGLSportConfig sportConfig)
        {
            try
            {
                sportConfig = DefaultVal<TGLSportConfig>(sportConfig);
                await sportConfigRepository.FindOneAndUpdateAsync(x => x.MallID == sportConfig.MallID, sportConfig, true);
            }
            catch (Exception ex)
            {
            }
        }

        public async Task<TGLSportsRewardLog> GetSportRewardRecordByID(long id)
        {
            return await sportRewardRepository.GetAsync(e => e.ID == id);
        }

        /// <summary>
        /// 获取奖励领取记录，时间入参为日期，包含上下界
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <param name="status"></param>
        /// <param name="iuid"></param>
        /// <param name="imobile"></param>
        /// <param name="iid"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<long, List<TGLSportsRewardLog>>> GetSportRewardList(long mallId, RewardStatus? status, long? iuid, string imobile, DateTime? startDate = null, DateTime? endDate = null, int pageIndex = 0, int pageSize = 10)
        {
            var filter = MLong_CustomRepostory<TGLSportsRewardLog>.Filter.Where(e => e.MallID == mallId);
            if (iuid.HasValue && iuid.Value > 0)
            {
                filter = MLong_CustomRepostory<TGLSportsRewardLog>.Filter.And(filter, MLong_CustomRepostory<TGLSportsRewardLog>.Filter.Where(e => e.UID == iuid));
            }
            if (status.HasValue)
            {
                filter = MLong_CustomRepostory<TGLSportsRewardLog>.Filter.And(filter, MLong_CustomRepostory<TGLSportsRewardLog>.Filter.Where(e => e.RewardStatus == status));
            }
            if (!string.IsNullOrEmpty(imobile))
            {
                filter = MLong_CustomRepostory<TGLSportsRewardLog>.Filter.And(filter, MLong_CustomRepostory<TGLSportsRewardLog>.Filter.Where(e => e.Mobile.Contains(imobile)));
            }
            if (startDate.HasValue)
            {
                filter = MLong_CustomRepostory<TGLSportsRewardLog>.Filter.And(filter, MLong_CustomRepostory<TGLSportsRewardLog>.Filter.Where(e => e.UpdateTime >= startDate.Value.Date));
            }
            if (endDate.HasValue)
            {
                filter = MLong_CustomRepostory<TGLSportsRewardLog>.Filter.And(filter, MLong_CustomRepostory<TGLSportsRewardLog>.Filter.Where(e => e.UpdateTime < endDate.Value.Date.AddDays(1)));
            }
            if (pageIndex == 0)
            {
                var allList = await sportRewardRepository.GetListAsync(filter, sort: MLong_CustomRepostory<TGLSportsRewardLog>.Sort.Descending(e => e.ID));
                return new Tuple<long, List<TGLSportsRewardLog>>(0, allList);
            }
            var count = await sportRewardRepository.CountAsync(filter);
            var list = await sportRewardRepository.GetListAsync(filter, sort: MLong_CustomRepostory<TGLSportsRewardLog>.Sort.Descending(e => e.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<TGLSportsRewardLog>>(count, list);
        }


        public async Task<Tuple<List<TGLSportsRecord>, long>> GetTGLSportsRecordDataList(long mallId, string Mobile = null, int? Distancebegin = null, int? Distanceend = null, int? TotalDistancebegin = null, int? TotalDistanceend = null, double? Energybegin = null, double? Energyend = null, double? TotalEnergybegin = null, double? TotalEnergyend = null, DateTime? SportsDatebegin = null, DateTime? SportsDateend = null, int? pageIndex = null, int? pageSize = null)
        {
            Expression<Func<TGLSportsRecordData, bool>> filter = x => x.MallID == mallId;
            if (!string.IsNullOrEmpty(Mobile))
            {
                filter = filter.And(x => x.Mobile.Contains(Mobile));
            }
            if (Distancebegin.HasValue)
            {
                filter = filter.And(x => x.Distance >= Distancebegin.Value);
            }
            if (Distanceend.HasValue)
            {
                filter = filter.And(x => x.Distance <= Distanceend.Value);
            }
            if (TotalDistancebegin.HasValue)
            {
                filter = filter.And(x => x.TotalDistance >= TotalDistancebegin.Value);
            }
            if (TotalDistanceend.HasValue)
            {
                filter = filter.And(x => x.TotalDistance <= TotalDistanceend.Value);
            }
            if (Energybegin.HasValue)
            {
                filter = filter.And(x => x.Energy >= Energybegin.Value);
            }
            if (Energyend.HasValue)
            {
                filter = filter.And(x => x.Energy <= Energyend.Value);
            }
            if (TotalEnergybegin.HasValue)
            {
                filter = filter.And(x => x.TotalEnergy >= TotalEnergybegin.Value);
            }
            if (TotalEnergyend.HasValue)
            {
                filter = filter.And(x => x.TotalEnergy <= TotalEnergyend.Value);
            }
            if (SportsDatebegin.HasValue)
            {
                filter = filter.And(x => x.SportsDate >= SportsDatebegin.Value);
            }
            if (SportsDateend.HasValue)
            {
                filter = filter.And(x => x.SportsDate <= SportsDateend.Value);
            }
            var data = await SportsRecordDataRepository.TupleList(filter, null, x => x.SportsDate, SortType.Descending, null, null, pageIndex, pageSize);
            var mobileRequest = data.Item1.Select(x => x.Mobile).Distinct().Select(x => new ClientUser.Service.ContractModel.GetUserBatchModel() { MallID = mallId, RefID = x, ParaValue = x, ParaType = 2 }).ToList();
            var users = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(new ClientUser.Service.ContractModel.GetUserBatchRequest()
            {
                GetList = mobileRequest
            });
            if (users.Code != 1)
            {
                users.Data = new ClientUser.Service.ContractModel.UserBatchDicCModel()
                {
                    UserBatchDic = new Dictionary<string, ClientUser.Service.ContractModel.UserBatchCModel>()
                };
            }
            var mallcards = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallId
            });
            if (mallcards.Code != 1)
            {
                mallcards.Data = new List<ClientUser.Service.ContractModel.MemberCardConfigModel>();
            }
            return new Tuple<List<TGLSportsRecord>, long>(data.Item1.Select(x => {
                var tempuser = new ClientUser.Service.ContractModel.UserBatchCModel();
                users.Data.UserBatchDic.TryGetValue(x.Mobile, out tempuser);
                var temp = new TGLSportsRecord()
                {
                    AveragePace = x.AveragePace,
                    Distance = x.Distance,
                    Energy = x.Energy,
                    ID = x.ID,
                    MallID = x.MallID,
                    MallName = x.MallName,
                    Mobile = x.Mobile,
                    MotionLabel = x.MotionLabel,
                    SportsDate = x.SportsDate,
                    SportTime = x.SportTime,
                    TotalDistance = x.TotalDistance,
                    TotalEnergy = x.TotalEnergy,
                    UpdateTime = x.UpdateTime,
                    WeekDay = x.WeekDay,
                    WeekOfYear = x.WeekOfYear,
                    CardLevelId = tempuser == null ? 0 : tempuser.CardTypeID.Value,
                    CardLevelName = tempuser == null ? "" : mallcards.Data.FirstOrDefault(k => k.ID == tempuser.CardTypeID).Title,
                    NickName = tempuser == null ? "" : tempuser.NickName
                };
                return temp;
                }).ToList(), data.Item2);
        }


        #endregion 智能跑道 跑步奖励配置


        #region 积分配置
        public async Task<TGLBonusConfig> GetBonusConfig(long mid)
        {
            return await tglBonusRepository.GetAsync(x => x.MallID == mid);
        }

        public async Task UpdateBonusConfig(TGLBonusConfig focusPhoto)
        {
            await tglBonusRepository.UpdateOneAsync(e => e.ID == focusPhoto.ID, focusPhoto);
        }

        public async Task InsertBonusConfig(TGLBonusConfig model)
        {
            await tglBonusRepository.InsertAsync(model);
        }
        #endregion

        #region 标签配置
        /// <summary>
        /// 获取详情
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<TGLTagContent> GetTagContentByID(long ID)
        {
            return await tagContentRepository.GetAsync(x => x.ID == ID && !x.IsDel);
        }


        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Tuple<List<TGLTagContent>, long>> GetTagContentList(long mallID, int pageIndex, int pageSize, string title)
        {
            Expression<Func<TGLTagContent, bool>> filter = x => x.MallID == mallID && !x.IsDel;
            if (!string.IsNullOrEmpty(title))
            {
                filter = filter.And(x => x.Title.Contains(title));
            }
            return await tagContentRepository.TupleList(filter, null, x => x.Rank, SortType.Descending, null, null, pageIndex, pageSize);

        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateContent(TGLTagContent model)
        {
            var filter = MLong_CustomRepostory<TGLTagContent>.Filter.Where(e => e.ID == model.ID);
            var updator = Builders<TGLTagContent>.Update.Set(e => e.Title, model.Title)
                .Set(x => x.TagList, model.TagList).Set(x => x.Picture, model.Picture)
                .Set(x =>x.Rank, model.Rank)
                .Set(e => e.UpdateTime, model.UpdateTime)
                .Set(e => e.UpdatorID, model.UpdatorID).Set(e => e.Updator, model.Updator);
            await tagContentRepository.FindOneAndUpdateAsync(filter, update: updator);
        }

        /// <summary>
        /// 插入信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task InsertContent(TGLTagContent model)
        {
            await tagContentRepository.InsertAsync(model);
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateStatus(TGLTagContent model)
        {
            var filter = MLong_CustomRepostory<TGLTagContent>.Filter.Where(e => e.ID == model.ID);
            var updator = Builders<TGLTagContent>.Update.Set(e => e.IsDel, model.IsDel)
                 .Set(e => e.UpdateTime, model.UpdateTime)
                 .Set(e => e.UpdatorID, model.UpdatorID).Set(e => e.Updator, model.Updator);
            await tagContentRepository.FindOneAndUpdateAsync(filter, update: updator);

        }

        #endregion 标签配置

        #region 跑道协议
        /// <summary>
        /// 获取跑道协议列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<RunwayAgreementConfig>, long>> GetRunwayAgreementList(long mallID, int pageIndex, int pageSize)
        {
            return await runwayAgreementConfigRepository.GetTupleList(mallID, pageIndex, pageSize);
        }
        /// <summary>
        /// 获取协议
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool,RunwayAgreementConfig>> GetRunwayAgreement(long mallID,long Id) 
        {
            var agreement=await runwayAgreementConfigRepository.GetAsync(x=>x.MallID==mallID&&x.ID==Id);
            if (agreement == null)
            {

                return new Tuple<bool, RunwayAgreementConfig>(false, null);
            }
            else 
            {
                return new Tuple<bool, RunwayAgreementConfig>(true, agreement);
            }
        }
        /// <summary>
        /// 更新跑道协议
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> UpdateRunwayAgreement(RunwayAgreementConfig runwayAgreementConfig)
        {
            if (runwayAgreementConfig.ID <= 0)
            { //表示新增
                runwayAgreementConfig = DefaultVal<RunwayAgreementConfig>(runwayAgreementConfig);
                if (await runwayAgreementConfigRepository.ExistsAsync(x=>x.AgreementVersionName== runwayAgreementConfig.AgreementVersionName&&x.MallID== runwayAgreementConfig.MallID)) {
                    return new Tuple<bool, string>(false, "协议版本名称已存在");
                }
                runwayAgreementConfig.AgreementNo = Guid.NewGuid().ToString("N");
                foreach (var item in runwayAgreementConfig.Agreements)
                {
                    item.ID = Guid.NewGuid().ToString("N");
                }
                await runwayAgreementConfigRepository.InsertAsync(runwayAgreementConfig);
            }
            else //编辑
            {
                 var agreement = await runwayAgreementConfigRepository.GetAsync(x => x.MallID == runwayAgreementConfig.MallID && x.ID == runwayAgreementConfig.ID && !x.IsDel);
                if (agreement==null)
                {
                    return new Tuple<bool, string>(false, "数据不存在");
                }
                if (await runwayAgreementConfigRepository.ExistsAsync(x => x.AgreementVersionName == runwayAgreementConfig.AgreementVersionName && x.MallID == runwayAgreementConfig.MallID&&x.ID!= agreement.ID))
                {
                    return new Tuple<bool, string>(false, "协议版本名称已存在");
                }
                var update = Builders<RunwayAgreementConfig>.Update.Set(x => x.AgreementVersionName, runwayAgreementConfig.AgreementVersionName)
                   .Set(x => x.IsRealTimeAuth, runwayAgreementConfig.IsRealTimeAuth)
                   .Set(x => x.RunwayDesc, runwayAgreementConfig.RunwayDesc)
                    .Set(x => x.RunwayDescV2, runwayAgreementConfig.RunwayDescV2)
                   .Set(x=>x.RunwayPicture, runwayAgreementConfig.RunwayPicture).Set(x=>x.UpdateTime,DateTime.Now).Set(x=>x.Updator,CurrentUser.UserName).Set(x => x.UpdatorID, CurrentUser.UserId);
                foreach (var item in runwayAgreementConfig.Agreements)
                {
                    if (string.IsNullOrEmpty(item.ID))
                    {
                        item.ID = Guid.NewGuid().ToString("N");
                        update = update.Set(x => x.AgreementNo, Guid.NewGuid().ToString("N"));
                        break;
                    }
                    else
                    {
                       var oldAgreement= runwayAgreementConfig.Agreements.FirstOrDefault(x => x.ID == item.ID);
                        if (oldAgreement==null) 
                        {
                            return new Tuple<bool, string>(false, "参数异常");
                        }

                        if (oldAgreement.Name != item.Name)
                        {
                            update = update.Set(x => x.AgreementNo, Guid.NewGuid().ToString("N"));
                            break;
                        }
                        else if(oldAgreement.Content != item.Content)
                        {
                            update = update.Set(x => x.AgreementNo, Guid.NewGuid().ToString("N"));
                            break;
                        }
                    }
                }
                update = update.Set(x => x.Agreements, runwayAgreementConfig.Agreements);
                var  updateagreement = await runwayAgreementConfigRepository.UpdateAgreement(runwayAgreementConfig.ID, update);
                if (!updateagreement) {
                    return new Tuple<bool, string>(false, "更新失败");
                }
            }
            return new Tuple<bool, string>(true, "");
        }

        public async Task<Tuple<bool, string>> UpdateAgreementStatus(long mallid, long id, BasicStatus status) 
        {
            var agreement = await runwayAgreementConfigRepository.GetAsync(x => x.MallID == mallid && x.ID == id&&!x.IsDel);
            if (agreement == null)
            {
                return new Tuple<bool, string>(false, "数据不存在");
            }
            if (status == BasicStatus.Active) 
            {
                await runwayAgreementConfigRepository.UpdateManyAsync(Builders<RunwayAgreementConfig> .Filter.Where(x => x.Status == BasicStatus.Active && x.MallID == mallid), Builders<RunwayAgreementConfig>.Update.Set(x => x.Status, BasicStatus.Disabled));
            }
            var updateagreement = await runwayAgreementConfigRepository.UpdateAgreement(id, Builders<RunwayAgreementConfig>.Update.Set(x=>x.Status, status));
            return new Tuple<bool, string>(true, "");
        }
        #endregion

        #region 冰激凌博物馆
        /// <summary>
        /// 跑道协议
        /// </summary>
        private static TGLIceCreamMuseumConfigRepository tglIceCreamMuseumConfigRepository => RepositoryContainer.Resolve<TGLIceCreamMuseumConfigRepository>();
        /// <summary>
        /// 获取配置详情
        /// </summary>
        public async Task<TGLIceCreamMuseumConfig> GetTGLIceCreamMuseumConfig(long mallID)
        {
            var config = await tglIceCreamMuseumConfigRepository.GetAsync(x => x.MallID == mallID);
            if (config==null) {
                config = new TGLIceCreamMuseumConfig()
                {
                    MallID = mallID
                };
            }
            return config;
        }
        /// <summary>
        /// 修改or添加配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> UpdateIceCreamMuseumConfig(TGLIceCreamMuseumConfig config)
        {
            var oldInfo = await tglIceCreamMuseumConfigRepository.GetAsync(x => x.MallID == config.MallID);
            if (oldInfo == null && config.ID > 0)
            {
                return new Tuple<bool, string>(false, "参数异常");
            }
            else if (oldInfo != null && oldInfo.ID != config.ID)
            {
                return new Tuple<bool, string>(false, "参数异常");
            }
            if (config.ID > 0) //编辑
            {
                var update = Builders<TGLIceCreamMuseumConfig>.Update.Set(x => x.HomePageButton, config.HomePageButton)
                    .Set(x => x.HomePagePicture, config.HomePagePicture).Set(x => x.BriefIntroduction, config.BriefIntroduction)
                    .Set(x => x.ActivityCategoryID, config.ActivityCategoryID)
                    .Set(x => x.ActivityCategoryName, config.ActivityCategoryName)
                    .Set(x => x.UpdateTime, DateTime.Now)
                      .Set(x => x.Updator, CurrentUser.UserName)
                       .Set(x => x.UpdatorID, CurrentUser.UserId).Set(x=>x.BannerLink,config.BannerLink).Set(x=>x.BannerPicture,config.BannerPicture).Set(x => x.Introduce, config.Introduce);
                await tglIceCreamMuseumConfigRepository.UpdateConfig(config.ID, update);
            }
            else
            { //新增
                 config = DefaultVal<TGLIceCreamMuseumConfig>(config);
                 await tglIceCreamMuseumConfigRepository.InsertAsync(config);
            }
            return new Tuple<bool, string>(true, "");
        }
        #endregion
    }
}
