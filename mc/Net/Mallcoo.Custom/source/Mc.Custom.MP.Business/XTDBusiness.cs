using Mc.Custom.Entity;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.XTD;
using Mc.Custom.Enum.XTD;
using Mc.Custom.MP.Repository;
using Mc.Custom.MP.Repository.XTD;
using Mc.Mall.Service.ContractModel;
using MongoDB.Driver;
using MongoDB.Driver.Core.Connections;
using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Mc.MallCardHelper;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 新天地定制
    /// </summary>
    public class XTDBusiness : BaseBusiness
    {

        private static XTDComponentsRepository xtdComponentsRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<XTDComponentsRepository>(); }
        }

        private static XTDGrouponConfigRepository xtdGrouponConfigRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<XTDGrouponConfigRepository>(); }
        }

        private static XTDMemberDayRepository xtdMemberDayRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<XTDMemberDayRepository>(); }
        }

        private static XTDAncillaryInfoSettingRepository xtdAncillaryInfoSettingRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<XTDAncillaryInfoSettingRepository>(); }
        }

        private static XTDShopSyncRecordRepository xtdShopSyncRecordRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<XTDShopSyncRecordRepository>(); }
        }

        private static XTDParkExtendRepository xtdParkExtendRepository => RepositoryContainer.Resolve<XTDParkExtendRepository>();

        private static MallRelationShipRepository mallRelationShipRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MallRelationShipRepository>(); }
        }

        private static XTDGiftConfigRepository xtdGiftConfigRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<XTDGiftConfigRepository>(); }
        }

        private static MLong_CustomRepostory<XTDBankMember> xtdBankMemberRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MLong_CustomRepostory<XTDBankMember>>(); }
        }

        private static MLong_CustomRepostory<XTDAncillaryInfo> xtdAncillaryInfoRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MLong_CustomRepostory<XTDAncillaryInfo>>(); }
        }

        private static MLong_CustomRepostory<XTDVIPParkingArea> xtdVIPParkingAreaRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MLong_CustomRepostory<XTDVIPParkingArea>>(); }
        }

        private static MLong_CustomRepostory<XTDParkingReservationOrder> xtdParkingReservationOrderRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MLong_CustomRepostory<XTDParkingReservationOrder>>(); }
        }

        private static XTDGreenPolymerizationRepository xtdGreenPolymerizationRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<XTDGreenPolymerizationRepository>(); }
        }
        /// <summary>
        /// 根据code获取组件内容
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static async Task<XTDComponents> GetAsync(long mallId, string code)
        {
            return await xtdComponentsRepository.GetAsync(e => e.MallID == mallId && e.ComponentCode == code && e.IsDel == false);
        }
        /// <summary>
        /// 获取当前商场配置的组件code
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static async Task<List<string>> GetComponentCodes(long mallId)
        {
            var Components = await xtdComponentsRepository.GetListAsync(e => e.MallID == mallId && e.IsDel == false);
            return Components == null ? new List<string>() : Components.Select(x => x.ComponentCode).ToList();
        }
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task Insert(XTDComponents model)
        {
            await xtdComponentsRepository.InsertAsync(model);
        }
        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task Update(XTDComponents model)
        {
            await xtdComponentsRepository.UpdateComponentAsync(model.ID, model);
        }
        /// <summary>
        /// 获取列表分页数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<XTDGrouponConfig>, long>> GetXTDTuanConfigList(long mallID, int pageIndex, int pageSize, string name)
        {
            return await xtdGrouponConfigRepository.GetXTDTuanConfigList(mallID, pageIndex, pageSize, name);
        }
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task Insert(XTDGrouponConfig model)
        {
            if (model.Status == PublishStatus.Publish)
            {
                await xtdGrouponConfigRepository.UpdateManyAsync(x => x.MallID == model.MallID && x.Status == PublishStatus.Publish, Builders<XTDGrouponConfig>.Update.Set(x => x.Status, PublishStatus.Draft));
            }
            await xtdGrouponConfigRepository.InsertAsync(model);
        }
        /// <summary>
        /// 编辑
        /// </summary>
        /// <returns></returns>
        public static async Task Update(XTDGrouponConfig model)
        {
            if (model.Status == PublishStatus.Publish)
            {
                await xtdGrouponConfigRepository.UpdateManyAsync(x => x.MallID == model.MallID && x.Status == PublishStatus.Publish, Builders<XTDGrouponConfig>.Update.Set(x => x.Status, PublishStatus.Draft));
            }
            await xtdGrouponConfigRepository.UpdateAsync(model.ID, model);

        }
        /// <summary>
        /// 根据ID获取配置
        /// </summary>
        /// <returns></returns>
        public static async Task<XTDGrouponConfig> GetConfigById(long mallid, long id)
        {
            return await xtdGrouponConfigRepository.GetAsync(x => x.ID == id && x.MallID == mallid);
        }
        /// <summary>
        /// 获取列表分页数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<XTDMemberDay>, long>> GetVIPDataConfigList(long mallID, int pageIndex, int pageSize, string name)
        {
            return await xtdMemberDayRepository.GetVIPConfigList(mallID, pageIndex, pageSize, name);
        }
        public static async Task<XTDMemberDay> GetVipConfigById(long mallid, long id)
        {
            return await xtdMemberDayRepository.GetAsync(x => x.ID == id && x.MallID == mallid);
        }

        public static async Task updateVipConfig(XTDMemberDay model)
        {

            if (model.Status == PublishStatus.Publish)
            {
                await xtdMemberDayRepository.UpdateManyAsync(x => x.MallID == model.MallID && x.Status == PublishStatus.Publish, Builders<XTDMemberDay>.Update.Set(x => x.Status, PublishStatus.Draft));
            }
            await xtdMemberDayRepository.UpdateAsync(model.ID, model);
        }
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task insertVipConfig(XTDMemberDay model)
        {
            if (model.Status == PublishStatus.Publish)
            {
                await xtdMemberDayRepository.UpdateManyAsync(x => x.MallID == model.MallID && x.Status == PublishStatus.Publish, Builders<XTDMemberDay>.Update.Set(x => x.Status, PublishStatus.Draft));
            }
            await xtdMemberDayRepository.InsertAsync(model);
        }
        #region 收集信息
        /// <summary>
        /// 获取收集信息配置
        /// </summary>
        /// <returns></returns>
        public static async Task<XTDAncillaryInfoSetting> GetInfoSetting(long mallid, long id)
        {
            return await xtdAncillaryInfoSettingRepository.GetAsync(x => x.ID == id && x.MallID == mallid);
        }
        /// <summary>
        /// 更新
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> EditInfoSetting(XTDAncillaryInfoSetting setting)
        {
            if (setting.Type== AncillaryInfoType.Pets) 
            {
                if (await xtdAncillaryInfoSettingRepository.ExistsAsync(x => x.Type == AncillaryInfoType.Pets && x.PetType == setting.PetType&&x.ID!=setting.ID))
                {
                    return new Tuple<bool, string>(false,"该宠物类型已经存在");
                }
            }
            if (setting.ID > 0)
            {
                await xtdAncillaryInfoSettingRepository.UpdateSettingAsync(setting.ID, setting);
            }
            else
            {

                await xtdAncillaryInfoSettingRepository.InsertAsync(setting);
            }
            return new Tuple<bool, string>(true,"");
        }
        /// <summary>
        /// 获取配置列表
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<List<XTDAncillaryInfoSetting>, long>> GetAncillaryInfoSettingList(long mallID, int pageIndex, int pageSize, string title)
        {

            return await xtdAncillaryInfoSettingRepository.GetInfoSettingList(mallID, pageIndex, pageSize, title);
        }
        /// <summary>
        /// 获取收集数据列表
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<List<XTDAncillaryInfo>, long>> GetAncillaryInfoList(long mallID,long sID, int pageIndex, int pageSize,long? UID,string Mobile, DateTime? StartTime, DateTime? EndTime) 
        {
            var filter = Builders<XTDAncillaryInfo>.Filter.Where(x => x.MallID == mallID && x.IsDel == false && x.SettingID == sID);
            if (UID.HasValue&&UID!=0)
            {
                filter = Builders<XTDAncillaryInfo>.Filter.And(filter, Builders<XTDAncillaryInfo>.Filter.Where(x => x.UID==UID));
            }
            if (!string.IsNullOrEmpty(Mobile)) 
            {
                filter = Builders<XTDAncillaryInfo>.Filter.And(filter, Builders<XTDAncillaryInfo>.Filter.Where(x => x.Mobile == Mobile));
            }
            if (StartTime.HasValue)
            {
                filter = Builders<XTDAncillaryInfo>.Filter.And(filter, Builders<XTDAncillaryInfo>.Filter.Where(x => x.CreateTime >= StartTime.Value));
            }
            if(EndTime.HasValue)
            {
                filter = Builders<XTDAncillaryInfo>.Filter.And(filter, Builders<XTDAncillaryInfo>.Filter.Where(x => x.CreateTime <= EndTime.Value));
            }
            var sort = Builders<XTDAncillaryInfo>.Sort.Descending(x => x.CreateTime);
            return await xtdAncillaryInfoRepository.TupleList(filter, sort, pageIndex, pageSize);
        }
        /// <summary>
        /// 不分页获取收集数据列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="sID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="UID"></param>
        /// <param name="Mobile"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <returns></returns>
        public static async Task<List<XTDAncillaryInfo>> GetAncillaryInfoList(long mallID, long sID, long? UID, string Mobile, DateTime? StartTime, DateTime? EndTime)
        {
            var filter = Builders<XTDAncillaryInfo>.Filter.Where(x => x.MallID == mallID && x.IsDel == false && x.SettingID == sID);
            if (UID.HasValue && UID != 0)
            {
                filter = Builders<XTDAncillaryInfo>.Filter.And(filter, Builders<XTDAncillaryInfo>.Filter.Where(x => x.UID == UID));
            }
            if (!string.IsNullOrEmpty(Mobile))
            {
                filter = Builders<XTDAncillaryInfo>.Filter.And(filter, Builders<XTDAncillaryInfo>.Filter.Where(x => x.Mobile == Mobile));
            }
            if (StartTime.HasValue)
            {
                filter = Builders<XTDAncillaryInfo>.Filter.And(filter, Builders<XTDAncillaryInfo>.Filter.Where(x => x.CreateTime >= StartTime.Value));
            }
            if (EndTime.HasValue)
            {
                filter = Builders<XTDAncillaryInfo>.Filter.And(filter, Builders<XTDAncillaryInfo>.Filter.Where(x => x.CreateTime <= EndTime.Value));
            }
            var sort = Builders<XTDAncillaryInfo>.Sort.Descending(x => x.CreateTime);
            return await xtdAncillaryInfoRepository.GetListAsync(filter, null,sort);
        }
        #endregion
        #region 商户同步
        public static async Task<Tuple<List<XTDShopSyncRecord>, long>> GetShopSyncRecordList(long mallid, string shopName, string shopCode, ShopSyncApprovalStatus status, string mallCode, int? commercialTypeID, int? subCommercialTypeID, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Builders<XTDShopSyncRecord>.Filter.Where(x => x.MallID == mallid && x.IsDel == false && x.ApprovalStatus == status);
            if (!string.IsNullOrEmpty(shopName))
            {

                filter = Builders<XTDShopSyncRecord>.Filter.And(filter, Builders<XTDShopSyncRecord>.Filter.Where(x => x.CrmShopInfo.ShopName.Contains(shopName)));
            }
            if (!string.IsNullOrEmpty(shopCode))
            {
                filter = Builders<XTDShopSyncRecord>.Filter.And(filter, Builders<XTDShopSyncRecord>.Filter.Where(x => x.CrmShopInfo.ShopCode.Contains(shopCode)));
            }
            if (!string.IsNullOrEmpty(mallCode))
            {
                filter = Builders<XTDShopSyncRecord>.Filter.And(filter, Builders<XTDShopSyncRecord>.Filter.Where(x => x.CrmShopInfo.MallCode == mallCode));
            }
            if (commercialTypeID.HasValue)
            {
                filter = Builders<XTDShopSyncRecord>.Filter.And(filter, Builders<XTDShopSyncRecord>.Filter.Where(x => x.CrmShopInfo.CommercialTypeID == commercialTypeID));
            }
            if (subCommercialTypeID.HasValue)
            {
                filter = Builders<XTDShopSyncRecord>.Filter.And(filter, Builders<XTDShopSyncRecord>.Filter.Where(x => x.CrmShopInfo.SubCommercialTypeID == subCommercialTypeID));
            }
            var sort = Builders<XTDShopSyncRecord>.Sort.Descending(x => x.UpdateTime);
            return await xtdShopSyncRecordRepository.TupleList(filter, sort, pageIndex, pageSize);
        }
        /// <summary>
        /// 获取第三方平台信息
        /// </summary>
        /// <returns></returns>
        public static async Task<OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty.ThirdPartyInfoModel> GetThirdPartyInfoList(long mallid)
        {
            var infoRes = await Mc.OpenPlatform.Service.Client.APIClient.GetInstance.GetThirdPartyInfoListAsync(new OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty.GetThirdPartyInfoListParam()
            {
                MallID = mallid
            });
            if (infoRes.Code == 1)
            {
                return infoRes.Data;
            }
            return new OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty.ThirdPartyInfoModel();
        }
        /// <summary>
        /// 通过3rd调用第三方平台信息
        /// </summary>
        /// <returns></returns>
        public static async Task<OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty.ThirdPartyInfoModel> GetThirdPartyInfoListV2(long mallid)
        {
            var anyRes = await Mc.MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = 777,
                Method = "GetThirdPartyInfoList",
                Args = new List<string>() {
                  mallid.ToString()
                }
            });
            if (anyRes.Code == 1)
            {
                var infoRes = Newtonsoft.Json.JsonConvert.DeserializeObject<OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty.GetThirdPartyInfoListModelResponse>(anyRes.Data.Response);
                if (infoRes.Code == 1)
                {
                    return infoRes.Data;
                }
                else
                {
                    return new OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty.ThirdPartyInfoModel();
                }
            }
            return new OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty.ThirdPartyInfoModel();
        }

        /// <summary>
        /// 审核
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> XTDShopAuditPass(long mallid, long id, string shopName, int commercialTypeID, int subCommercialTypeID, string commercialTypeName, string subCommercialTypeName, string thirdPartyType, string thirdPartyID, long userId, string username)
        {
            var record = await xtdShopSyncRecordRepository.GetAsync(x => x.MallID == mallid && x.ID == id && x.IsDel == false);
            if (record == null)
            {
                return new Tuple<bool, string>(false, "该单据不存在");
            }
            if (record.ApprovalStatus == ShopSyncApprovalStatus.Approved)
            {
                return new Tuple<bool, string>(false, "该单据已经审核通过，不能重复提交审核");
            }
            #region 判断商户名称，业态是否变更
            UpdateDefinition<XTDShopSyncRecord> update = null;
            if (record.CrmShopInfo.ShopName != shopName)
            {
                update = Builders<XTDShopSyncRecord>.Update.Set(x => x.CrmShopInfo.ShopName, shopName);
            }
            if (record.CrmShopInfo.CommercialTypeID != commercialTypeID)
            {
                if (update == null)
                {
                    update = Builders<XTDShopSyncRecord>.Update.Set(x => x.CrmShopInfo.CommercialTypeID, commercialTypeID).Set(x => x.CrmShopInfo.CommercialTypeName, commercialTypeName);
                }
                else
                {
                    update = update.Set(x => x.CrmShopInfo.CommercialTypeID, commercialTypeID).Set(x => x.CrmShopInfo.CommercialTypeName, commercialTypeName);
                }
            }
            if (record.CrmShopInfo.SubCommercialTypeID != subCommercialTypeID)
            {
                if (update == null)
                {
                    update = Builders<XTDShopSyncRecord>.Update.Set(x => x.CrmShopInfo.SubCommercialTypeID, subCommercialTypeID).Set(x => x.CrmShopInfo.SubCommercialTypeName, subCommercialTypeName);
                }
                else
                {
                    update = update.Set(x => x.CrmShopInfo.SubCommercialTypeID, subCommercialTypeID).Set(x => x.CrmShopInfo.SubCommercialTypeName, subCommercialTypeName);
                }
            }
            if (update != null)
            {
                await xtdShopSyncRecordRepository.UpdateRecord(id, update.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, username).Set(x => x.UpdatorID, userId));
            }
            #endregion
            var auditRes = await Mc.Custom.Client.APIClient.GetInstance.XTDShopAuditPass(new ClientApp.Service.ContractModel.XTD.ShopAuditPassRequest()
            {
                ID = record.ID,
                Mallid = mallid,
                Updator = username,
                UpdatorID = userId,
            });
            if (auditRes.Code == 1)
            {
                if (!string.IsNullOrEmpty(thirdPartyID) && !record.IsBindThirdParty)
                {
                    var result = await BindThirdParty(mallid, id, thirdPartyType, thirdPartyID, userId, username);
                    return new Tuple<bool, string>(result.Item1, result.Item2);
                }
                return new Tuple<bool, string>(true, "");
            }
            else
            {
                return new Tuple<bool, string>(false, auditRes.Message);
            }

        }
        /// <summary>
        /// 驳回
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> XTDShopReject(long mallid, long id, long userId, string username, string remarks)
        {
            var record = await xtdShopSyncRecordRepository.GetAsync(x => x.MallID == mallid && x.ID == id && x.IsDel == false);
            if (record == null)
            {
                return new Tuple<bool, string>(false, "该单据不存在");
            }
            if (record.ApprovalStatus != ShopSyncApprovalStatus.WaitApprove)
            {
                return new Tuple<bool, string>(false, "该单据不是待审核，不能进行驳回操作");
            }
            await xtdShopSyncRecordRepository.UpdateRecord(id, Builders<XTDShopSyncRecord>.Update.Set(x => x.ApprovalStatus, ShopSyncApprovalStatus.Reject).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, username).Set(x => x.UpdatorID, userId).Set(x => x.Approver, username).Set(x => x.ApproverID, userId).Set(x => x.ApproverTime, DateTime.Now).Set(x => x.ApproverRemarks, remarks));
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 绑定第三方
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> BindThirdParty(long mallid, long id, string thirdPartyType, string thirdPartyID, long userId, string username)
        {
            var record = await xtdShopSyncRecordRepository.GetAsync(x => x.MallID == mallid && x.ID == id && x.IsDel == false);
            if (record == null)
            {
                return new Tuple<bool, string>(false, "该单据不存在");
            }
            if (record.ApprovalStatus != ShopSyncApprovalStatus.Approved)
            {
                return new Tuple<bool, string>(false, "该单据未审核通过，不能进行该操作");
            }
            var addRes = await Mc.OpenPlatform.Service.Client.APIClient.GetInstance.AddThirdPartyShopCodeAsync(new OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty.AddThirdPartyShopCodeParam()
            {
                MallID = mallid,
                ShopID = record.McShopInfo.ShopID,
                ThirdPartyType = thirdPartyType,
                ThirdPartyID = thirdPartyID,
                ThirdPartyCode = record.CrmShopInfo.ShopCode
            });
            if (addRes.Code == 1)
            {
                //成功的情况下，存储第三方信息
                await xtdShopSyncRecordRepository.UpdateRecord(id, Builders<XTDShopSyncRecord>.Update.Set(x => x.IsBindThirdParty, true).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, username).Set(x => x.UpdatorID, userId).Set(x => x.ThirdPartyInfo, new ThirdPartyInfo() { Type = thirdPartyType, ID = thirdPartyID }));
                return new Tuple<bool, string>(true, "");
            }
            else
            {
                return new Tuple<bool, string>(false, addRes.Message);
            }
        }
        /// <summary>
        /// 获取商户业态
        /// </summary>
        public static async Task<List<MallCategoryV2Model>> GetMallCategoryList(long mallid)
        {
            var result = await Mc.Mall.Client.APIClient.GetInstance.GetMallCategoryListV2Async(new Mall.Service.ContractModel.GetMallCateListV2Request() { MallID = mallid, PageSize = 1000 });
            if (result.Code == 1)
            {

                return result.Data;
            }
            return new List<MallCategoryV2Model>();
        }
        /// <summary>
        /// 变更业态
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="commercialTypeID"></param>
        /// <param name="subCommercialTypeID"></param>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> ChangeShopCategory(long mallid, long id, int commercialTypeID, int subCommercialTypeID, long userID, string userName, string commercialTypeName, string subCommercialTypeName)
        {
            var record = await xtdShopSyncRecordRepository.GetAsync(x => x.MallID == mallid && x.ID == id && x.IsDel == false);
            if (record == null)
            {
                return new Tuple<bool, string>(false, "该单据不存在");
            }
            if (record.ApprovalStatus != ShopSyncApprovalStatus.Approved)
            {
                return new Tuple<bool, string>(false, "该单据未审核通过，不能变更商户业态");
            }
            if (record.McShopInfo == null && record.McShopInfo.ShopID == 0)
            {
                return new Tuple<bool, string>(false, "该单据不存在商户");
            }
            var updateRes = await Mc.Mall.Client.APIClient.GetInstance.UpdateShopFieldV2(new UpdateShopFieldRequest()
            {
                MallID = mallid,
                ShopID = record.McShopInfo.ShopID,
                CommercialTypeID = commercialTypeID,
                SubCommercialTypeID = subCommercialTypeID,
                UpdatorID = userID,
                Updator = userName,
            });
            if (updateRes.Code == 1)
            {
                //更新单据
                await xtdShopSyncRecordRepository.UpdateRecord(id, Builders<XTDShopSyncRecord>.Update.Set(x => x.McShopInfo.CommercialTypeID, commercialTypeID).Set(x => x.McShopInfo.SubCommercialTypeID, subCommercialTypeID).Set(x => x.CrmShopInfo.CommercialTypeID, commercialTypeID).Set(x => x.CrmShopInfo.SubCommercialTypeID, subCommercialTypeID).Set(x => x.CrmShopInfo.CommercialTypeName, commercialTypeName).Set(x => x.CrmShopInfo.SubCommercialTypeName, subCommercialTypeName).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, userName).Set(x => x.UpdatorID, userID));
                return new Tuple<bool, string>(true, "");
            }
            return new Tuple<bool, string>(false, updateRes.Message);
        }
        /// <summary>
        ///批量审核通过
        /// </summary>
        public static async Task<Tuple<bool, List<object>>> XTDBatchShopAuditPass(long mallid, List<long> ids, long userId, string username, int threads = 4)
        {
            int i = 0;
            List<Task<Tuple<bool, object>>> tasks = new List<Task<Tuple<bool, object>>>();
            List<object> results = new List<object>();
            int errorCount = 0;
            foreach (var id in ids)
            {
                i++;
                tasks.Add(XTDBatchShopAuditPassItem(mallid, id, userId, username));
                if (tasks.Count == threads || i == ids.Count)
                {
                    await Task.WhenAll(tasks);
                    foreach (var task in tasks)
                    {
                        results.Add(task.Result.Item2);
                        if (!task.Result.Item1)
                        {
                            errorCount++;
                        }
                    }
                    tasks.Clear();
                }
            }
            return new Tuple<bool, List<object>>(errorCount <= 0, results);
        }
        /// <summary>
        /// 审核
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<bool, object>> XTDBatchShopAuditPassItem(long mallid, long id, long userId, string username)
        {
            var record = await xtdShopSyncRecordRepository.GetAsync(x => x.MallID == mallid && x.ID == id && x.IsDel == false);
            if (record == null)
            {
                return new Tuple<bool, object>(false, new { id = id, message = "该单据不存在", success = false });
            }
            if (record.ApprovalStatus == ShopSyncApprovalStatus.Approved)
            {
                return new Tuple<bool, object>(false, new { id = id, shopCode = record.CrmShopInfo?.ShopCode ?? "", message = "该单据已经审核通过，不能重复提交审核", success = false });
            }
            var auditRes = await Mc.Custom.Client.APIClient.GetInstance.XTDShopAuditPass(new ClientApp.Service.ContractModel.XTD.ShopAuditPassRequest()
            {
                ID = record.ID,
                Mallid = mallid,
                Updator = username,
                UpdatorID = userId
            });
            return new Tuple<bool, object>(auditRes.Code == 1 ? true : false, new { id = id, shopCode = record.CrmShopInfo?.ShopCode ?? "", message = auditRes.Message, success = auditRes.Code == 1 ? true : false });
        }
        /// <summary>
        /// 批量驳回
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="ids"></param>
        /// <param name="userId"></param>
        /// <param name="username"></param>
        /// <param name="threads"></param>
        /// <returns></returns>
        public static async Task<Tuple<bool, List<object>>> XTDBatchShopReject(long mallid, List<long> ids, long userId, string username, string remarks, int threads = 4)
        {

            int i = 0;
            List<Task<Tuple<bool, object>>> tasks = new List<Task<Tuple<bool, object>>>();
            List<object> results = new List<object>();
            int errorCount = 0;
            foreach (var id in ids)
            {
                i++;
                tasks.Add(XTDBatchShopRejectItem(mallid, id, userId, username, remarks));
                if (tasks.Count == threads || i == ids.Count)
                {
                    await Task.WhenAll(tasks);
                    foreach (var task in tasks)
                    {
                        results.Add(task.Result.Item2);
                        if (!task.Result.Item1)
                        {
                            errorCount++;
                        }
                    }
                    tasks.Clear();
                }
            }
            return new Tuple<bool, List<object>>(errorCount <= 0, results);
        }
        /// <summary>
        /// 驳回单个操作
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        public static async Task<Tuple<bool, object>> XTDBatchShopRejectItem(long mallid, long id, long userId, string username, string remarks)
        {
            var record = await xtdShopSyncRecordRepository.GetAsync(x => x.MallID == mallid && x.ID == id && x.IsDel == false);
            if (record == null)
            {
                return new Tuple<bool, object>(false, new { id, message = "该单据不存在", success = false });
            }
            if (record.ApprovalStatus != ShopSyncApprovalStatus.WaitApprove)
            {
                return new Tuple<bool, object>(false, new { id, message = "该单据不是待审核，不能进行驳回操作", success = false, shopCode = record.CrmShopInfo?.ShopCode ?? "" });
            }
            await xtdShopSyncRecordRepository.UpdateRecord(id, Builders<XTDShopSyncRecord>.Update.Set(x => x.ApprovalStatus, ShopSyncApprovalStatus.Reject).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, username).Set(x => x.UpdatorID, userId).Set(x => x.Approver, username).Set(x => x.ApproverID, userId).Set(x => x.ApproverTime, DateTime.Now).Set(x => x.ApproverRemarks, remarks));
            return new Tuple<bool, object>(true, new { id = id, shopCode = record.CrmShopInfo?.ShopCode ?? "", success = true });
        }
        /// <summary>
        /// 获取街区
        /// </summary>
        /// <returns></returns>
        public static async Task<List<BlockRelationShip>> GetBlockRelationShip(long mallid)
        {
            var ship = await mallRelationShipRepository.GetAsync(x => !x.IsDel && x.MallID == mallid);
            if (ship == null || ship.BlockRelationShips == null)
            {
                return new List<BlockRelationShip>();
            }
            return ship.BlockRelationShips;
        }
        #endregion

        #region 车场定制
        /// <summary>
        /// 获取车场列表
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<List<XTDParkExtend>, long>> GetParkList(long mallid, string parkName, Status? status, int pageIndex = 1, int pageSize = 10)
        {
            return await xtdParkExtendRepository.GetParkList(mallid, parkName, status, pageIndex, pageSize);
        }
        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        public static async Task InsertParkExtend(XTDParkExtend extend)
        {

            await xtdParkExtendRepository.InsertAsync(extend);
        }
        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="extend"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateParkExtend(XTDParkExtend extend)
        {
            return await xtdParkExtendRepository.UpdateExtend(extend.ID, extend);
        }
        /// <summary>
        /// 获取详情
        /// </summary>
        /// <returns></returns>
        public static async Task<XTDParkExtend> GetParkExtend(long mallid, long id)
        {
            return await xtdParkExtendRepository.GetAsync(x => x.ID == id && x.MallID == mallid);
        }
        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateParkExtendStatus(long mallid, long id, Status status, long userid, string userName)
        {
            if (status == Status.Deleted)
            {
                return await xtdParkExtendRepository.UpdateParkExtendStatus(id, mallid, Builders<XTDParkExtend>.Update.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, userName).Set(x => x.UpdatorID, userid).Set(x => x.Status, status).Set(x => x.IsDel, true));
            }
            return await xtdParkExtendRepository.UpdateParkExtendStatus(id, mallid, Builders<XTDParkExtend>.Update.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, userName).Set(x => x.UpdatorID, userid).Set(x => x.Status, status));
        }
        #endregion

        #region 积分换礼配置
        /// <summary>
        /// 获取礼品配置
        /// </summary>
        /// <returns></returns>
        public static async Task<XTDGiftConfig> GetGiftConfig(long mallid)
        {
            var config = await xtdGiftConfigRepository.GetAsync(x => x.MallID == mallid && !x.IsDel);
            if (config == null)
            {

                return new XTDGiftConfig();
            }
            return config;

        }
        /// <summary>
        /// 编辑或者添加礼品配置
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> UpdateOrUpdateGiftConfig(XTDGiftConfig model, string SiteDomain_CustomM)
        {
            //if ((model.IconList.Count < 3 || model.IconList.Count > 8)&& model.IconList.Count!=0)
            //{
            //    return new Tuple<bool, string>(false, "功能入口只支持3-8个按钮");
            //}
            //if (model.FocusPhotoList.Count > 5)
            //{
            //    return new Tuple<bool, string>(false, "banner营销位最多配置5张");
            //}
            if (model.IconList != null)
            {
                foreach (var item in model.IconList)
                {
                    if (string.IsNullOrEmpty(item.ID))
                    {
                        item.ID = Guid.NewGuid().ToString("N");
                    }
                    if (item.Type == GiftIconType.Gift)
                    {
                        item.Url = $"{SiteDomain_CustomM}{model.MallID}/xtd/giftgrouplist?groupid={item.ID}&title={item.Title}";
                    }
                }
            }
            var config = await xtdGiftConfigRepository.GetAsync(x => x.MallID == model.MallID && !x.IsDel);
            if (config == null) //没有
            {
                await xtdGiftConfigRepository.InsertAsync(model);
            }
            else
            {
                await xtdGiftConfigRepository.UpdateConfig(config.ID, Builders<XTDGiftConfig>.Update.Set(x => x.IconList, model.IconList).Set(x => x.FocusPhotoList, model.FocusPhotoList).Set(x => x.UpdateTime, model.UpdateTime).Set(x => x.Updator, model.Updator).Set(x => x.UpdatorID, model.UpdatorID));
            }
            return new Tuple<bool, string>(true, "");
        }
        #endregion

        #region  绑定建行廿享卡会员记录
        /// <summary>
        /// 绑定建行廿享卡会员记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="openid"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<XTDBankMember>, long>> GetJHBankMemberList(long mallID, string openid, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Builders<XTDBankMember>.Filter.Where(x => x.MallID == mallID);
            if (!string.IsNullOrEmpty(openid))
            {
                filter = Builders<XTDBankMember>.Filter.And(filter, Builders<XTDBankMember>.Filter.Where(x => x.Mobile == openid || x.MiniOpenID.Contains(openid)));
            }
            var sort = Builders<XTDBankMember>.Sort.Descending(x => x.CreateTime);
            var xtdBankMember = await xtdBankMemberRepository.TupleList(filter, sort, pageIndex, pageSize);

            return xtdBankMember;

        }
        #endregion

        #region 岭南天地
        /// <summary>
        /// 绑定建行廿享卡会员记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="openid"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<XTDVIPParkingArea>, long>> GetVIPParkingAreaList(long mallID, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Builders<XTDVIPParkingArea>.Filter.Where(x => x.MallID == mallID && !x.IsDel);
            var sort = Builders<XTDVIPParkingArea>.Sort.Descending(x => x.CreateTime);
            var dataRes = await xtdVIPParkingAreaRepository.TupleList(filter, sort, pageIndex, pageSize);
            return dataRes;
        }
        /// <summary>
        /// 查询车位详情
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public static async Task<XTDVIPParkingArea> GetXTDVIPParkingArea(long id,long mallid) 
        {
            var area = await xtdVIPParkingAreaRepository.GetAsync(x => x.ID == id);
            if (area==null) 
            {
                return new XTDVIPParkingArea()
                {
                    MallID=mallid
                }
                ;
            }
            return area;

        }
        /// <summary>
        /// 编辑车位
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> UpdateVIPParkingArea(XTDVIPParkingArea area)
        {
            if (area.ID > 0)
            {
                var oldArea = await xtdVIPParkingAreaRepository.GetAsync(x => x.ID == area.ID);
                if (oldArea == null)
                {
                    return new Tuple<bool, string>(false, "该数据不存在");
                }
                area.UpdateInventoryCount = area.InventoryCount - oldArea.InventoryCount;
                    var info = await xtdVIPParkingAreaRepository.FindOneAndUpdateAsync(x => x.ID == area.ID,
                    Builders<XTDVIPParkingArea>.Update.Set(x => x.ParkID, area.ParkID)
                    .Set(x => x.ParkAreaCode, area.ParkAreaCode).
                    Set(x => x.ReservedDuration, area.ReservedDuration).
                    Set(x => x.ReservationBonus, area.ReservationBonus).Set(x => x.ReservationRule, area.ReservationRule)
                    .Set(x => x.MallCardTypes, area.MallCardTypes).Inc(x => x.InventoryCount, area.UpdateInventoryCount)
                    .Inc(x => x.Inventory, area.UpdateInventoryCount).Set(x => x.ReservationLimit, area.ReservationLimit)
                    .Set(x => x.UpdateTime, area.UpdateTime).Set(x => x.Updator, area.Updator).Set(x => x.UpdatorID, area.UpdatorID)
                    );
                if (info == null)
                {
                    return new Tuple<bool, string>(false, "该数据不存在");
                }
            }
            else
            {
                area.Inventory = area.InventoryCount;
                await xtdVIPParkingAreaRepository.InsertAsync(area);
            }
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 删除车位
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> DeleteVIPParkingArea(long id)
        {
            var area = await xtdVIPParkingAreaRepository.FindOneAndUpdateAsync(x => x.ID == id && !x.IsDel,
                Builders<XTDVIPParkingArea>.Update.Set(x => x.IsDel, true));
            if (area == null)
            {
                return new Tuple<bool, string>(false, "删除失败");
            }
            return new Tuple<bool, string>(true, "");
        }

        /// <summary>
        /// 绑定建行廿享卡会员记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="openid"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<XTDParkingReservationOrder>, long>> GetReservationOrderList(long mallID, string plateNo, string userName, string mobile, XTDParkingReservationOrderStatus? status, DateTime? startTime, DateTime? endTime, long? UserId, int pageIndex = 1, int pageSize = 0)
        {
            var filter = Builders<XTDParkingReservationOrder>.Filter.Where(x => x.MallID == mallID && x.Status != XTDParkingReservationOrderStatus.None);
            if (!string.IsNullOrEmpty(plateNo))
            {
                filter = Builders<XTDParkingReservationOrder>.Filter.And(filter, Builders<XTDParkingReservationOrder>.Filter.Where(x => x.PlateNo == plateNo));
            }
            if (!string.IsNullOrEmpty(userName))
            {
                filter = Builders<XTDParkingReservationOrder>.Filter.And(filter, Builders<XTDParkingReservationOrder>.Filter.Where(x => x.UserName == userName));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = Builders<XTDParkingReservationOrder>.Filter.And(filter, Builders<XTDParkingReservationOrder>.Filter.Where(x => x.Mobile == mobile));
            }
            if (status.HasValue)
            {
                filter = Builders<XTDParkingReservationOrder>.Filter.And(filter, Builders<XTDParkingReservationOrder>.Filter.Where(x => x.Status == status));
            }
            if (UserId.HasValue)
            {
                filter = Builders<XTDParkingReservationOrder>.Filter.And(filter, Builders<XTDParkingReservationOrder>.Filter.Where(x => x.UserId == UserId));
            }
            if (startTime.HasValue)
            {
                filter = Builders<XTDParkingReservationOrder>.Filter.And(filter, Builders<XTDParkingReservationOrder>.Filter.Where(x => x.ReservationTime >= startTime));
            }
            if (endTime.HasValue)
            {
                filter = Builders<XTDParkingReservationOrder>.Filter.And(filter, Builders<XTDParkingReservationOrder>.Filter.Where(x => x.ReservationTime < endTime));
            }
            var sort = Builders<XTDParkingReservationOrder>.Sort.Descending(x => x.ReservationTime);
            if (pageSize == 0)
            { //表示查询全部
                var list = await xtdParkingReservationOrderRepository.GetListAsync(filter, null, sort);
                return new Tuple<List<XTDParkingReservationOrder>, long>(list, list.Count);
            }
            var listRes = await xtdParkingReservationOrderRepository.TupleList(filter, sort, pageIndex, pageSize);
            return new Tuple<List<XTDParkingReservationOrder>, long>(listRes.Item1, listRes.Item2);
        }
        /// <summary>
        /// 取消预约
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> CancelReservation(long mallID, long orderId, string cancelReason,string operatorName,long operatorID)
        {

            var order = await xtdParkingReservationOrderRepository.GetAsync(x => x.ID == orderId);
            if (order == null || string.IsNullOrEmpty(order.ThirdOrderNo))
            {
                return new Tuple<bool, string>(false, "参数异常");
            }
            if (order.Status == XTDParkingReservationOrderStatus.AdminCancel || order.Status == XTDParkingReservationOrderStatus.Cancel)
            {
                return new Tuple<bool, string>(false, "该预约已取消，请勿重复操作");
            }
            if (order.Status != XTDParkingReservationOrderStatus.Reservation)
            {
                return new Tuple<bool, string>(false, "该预约无法执行取消预约操作");
            }
            #region 调用第三方接口取消预约
            var res = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {
                Method = "CancelParkingReserve",
                MallID = mallID == 10232 ? 10764 : mallID,
                Args = new List<string>() {
                   order.ThirdOrderNo,
                   order.ParkID
                },
            });
            if (res.Code != 1)
            {
                await xtdParkingReservationOrderRepository.FindOneAndUpdateAsync(
                     Builders<XTDParkingReservationOrder>.Filter.Where(x => x.ID == order.ID),
                     Builders<XTDParkingReservationOrder>.Update.Push(x => x.Log, new XTDParkingReservationOrderLog()
                     {
                         Operation = "调用第三方取消预约接口失败" + res.Message,
                         UpdateTime = DateTime.Now,
                         Updator = "",
                         Remarks = "第三方返回值：" + res.Data
                     }));
                return new Tuple<bool, string>(false, "取消车位预约失败");
            }
            else
            {
                var resCode = res.Data.GetJsonString("resCode");
                var resMsg = res.Data.GetJsonString("resMsg");
                if (resCode != "0")
                {
                    await xtdParkingReservationOrderRepository.FindOneAndUpdateAsync(
                    Builders<XTDParkingReservationOrder>.Filter.Where(x => x.ID == order.ID),
                    Builders<XTDParkingReservationOrder>.Update.Push(x => x.Log, new XTDParkingReservationOrderLog()
                    {
                        Operation = "调用第三方取消预约接口失败" + resMsg,
                        UpdateTime = DateTime.Now,
                        Updator = "",
                        Remarks = "第三方返回值：" + res.Data
                    }));
                    return new Tuple<bool, string>(false, "车位预约失败");
                }
                await xtdParkingReservationOrderRepository.FindOneAndUpdateAsync(
                   Builders<XTDParkingReservationOrder>.Filter.Where(x => x.ID == order.ID),
                   Builders<XTDParkingReservationOrder>.Update.Push(x => x.Log, new XTDParkingReservationOrderLog()
                   {
                       Operation = "调用第三方取消预约接口成功",
                       UpdateTime = DateTime.Now,
                       Updator = "",
                       Remarks = "第三方返回值：" + res.Data
                   }).Set(x => x.Status, XTDParkingReservationOrderStatus.AdminCancel)
                   .Set(x => x.AdminCancelReason, cancelReason).Set(x=>x.AdminOperation,new AdminOperation() {
                   Operator=operatorName,
                   OperatorID=operatorID,
                   OperatorTime=DateTime.Now
                   }));
                #region 归还车位
                await xtdVIPParkingAreaRepository.FindOneAndUpdateAsync(Builders<XTDVIPParkingArea>.Filter.Where(x => x.ID == order.AreaID),
                 Builders<XTDVIPParkingArea>.Update.Inc(x => x.Inventory, 1).Inc(x => x.ReservationCount, -1));
                #endregion
                await ReservationParkingPlaceReturnBonus(order, "VIP取消车位预约退还积分", "cancel");
            }
            #endregion
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 退积分
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private static async Task ReservationParkingPlaceReturnBonus(XTDParkingReservationOrder order, string Reason, string refRemarks)
        {
            if (order.ReservationBonus > 0)
            {
                var modifyBonusRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest()
                {
                    Bonus = order.ReservationBonus,
                    BonusAction = ClientUser.Enum.BonusAction.Others,
                    BonusTime = DateTime.Now,
                    CreatorID = order.UserId,
                    Creator = order.UserName,
                    MallID = order.MallID,
                    Reason = Reason,
                    UserID = order.UserId,
                    Cost = 0,
                    Pwd = "",
                    RefID = refRemarks + order.OrderNo,
                });
                if (modifyBonusRes.Code == 1)
                {
                    await xtdParkingReservationOrderRepository.FindOneAndUpdateAsync(
                        Builders<XTDParkingReservationOrder>.Filter.Where(x => x.ID == order.ID),
                        Builders<XTDParkingReservationOrder>.Update.Push(x => x.Log, new XTDParkingReservationOrderLog()
                        {
                            Operation = "退还积分成功",
                            UpdateTime = DateTime.Now,
                            Updator = ""
                        }).Set(x=>x.ReduceFeeStatus, ReduceFeeStatus.Returned));
                }
                else
                {
                    await xtdParkingReservationOrderRepository.FindOneAndUpdateAsync(
                        Builders<XTDParkingReservationOrder>.Filter.Where(x => x.ID == order.ID),
                        Builders<XTDParkingReservationOrder>.Update.Push(x => x.Log, new XTDParkingReservationOrderLog()
                        {
                            Operation = "退还积分失败" + modifyBonusRes.Message,
                            UpdateTime = DateTime.Now,
                            Updator = ""
                        }).Set(x => x.ReduceFeeStatus, ReduceFeeStatus.ReturnedFail));
                }

            }
        }
        /// <summary>
        /// 获取日志
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public static async Task<List<XTDParkingReservationOrderLog>> GetReservationOrderLog(long mallId,long orderId) 
        {
            var order = await xtdParkingReservationOrderRepository.GetAsync(x => x.ID == orderId);
            if (order.Log != null)
            {
                return order.Log;
            }
            else {
                return new List<XTDParkingReservationOrderLog>();
            }
        }
        /// <summary>
        /// 获取预约规则
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<Tuple<bool, XTDVIPParkingArea,string>> GetReservationRule(long mallID) 
        {
            #region 车位区域查找
            var filter = Builders<XTDVIPParkingArea>.Filter.Where(x => x.MallID == mallID);
          
            var areas = await xtdVIPParkingAreaRepository.GetListAsync(filter, null, Builders<XTDVIPParkingArea>.Sort.Descending(x => x.CreateTime));
            if (areas == null || areas.Count <= 0)
            {
                return new Tuple<bool, XTDVIPParkingArea, string>(false,null, "没有可预约的车位区域");
            }
            var area = areas.FirstOrDefault();
            return new Tuple<bool, XTDVIPParkingArea, string>(true, area,null);
            #endregion
        }
        /// <summary>
        /// 更新预约规则
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="reservationRule"></param>
        /// <param name="operatorName"></param>
        /// <param name="operatorID"></param>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> UpdateReservationRule(XTDVIPParkingArea newArea, string operatorName, long operatorID,bool hasSeniorPermission)
        {
            var filter = Builders<XTDVIPParkingArea>.Filter.Where(x => x.MallID == newArea.MallID);

            var areas = await xtdVIPParkingAreaRepository.GetListAsync(filter, null, Builders<XTDVIPParkingArea>.Sort.Descending(x => x.CreateTime));
            if (areas == null || areas.Count <= 0)
            {
                return new Tuple<bool, string>(false, "没有可预约的车位区域");
            }
            var area = areas.FirstOrDefault();
            if (area.Inventory+ newArea.UpdateInventoryCount<0) {
                return new Tuple<bool, string>(false, $"最多只能减少{area.Inventory}个车位!!");
            }
            var updateFilter = Builders<XTDVIPParkingArea>.Filter.Where(x=>x.ID == area.ID);
            if (newArea.UpdateInventoryCount<0) {
                updateFilter = Builders<XTDVIPParkingArea>.Filter.And(updateFilter, Builders<XTDVIPParkingArea>.Filter.Where(x => x.Inventory>= Math.Abs(newArea.UpdateInventoryCount)));
            }
            var update = Builders<XTDVIPParkingArea>.Update.Set(x => x.ReservationRule, newArea.ReservationRule).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, operatorName).Set(x => x.UpdatorID, operatorID).Inc(x => x.Inventory, newArea.UpdateInventoryCount).Inc(x => x.InventoryCount, newArea.UpdateInventoryCount)
                      .Set(x => x.IsOpenReservation, newArea.IsOpenReservation);
            if (hasSeniorPermission) {
                if (newArea.StartTime.HasValue&&newArea.EndTime.HasValue&& newArea.EndTime.Value<=newArea.StartTime.Value) {
                    return new Tuple<bool, string>(false, "生效结束时间要大于生效开始时间");
                }
                var message = "";
                if (newArea.TimePeriods != null&& newArea.TimePeriods.Count>0) {
                    foreach (var  item in newArea.TimePeriods)
                    {
                        if (item.EndTime<=item.StartTime) {
                            message = "每日可用时间段，结束时间要大于开始时间";
                            break;
                        }
                    };
                }
                if (!string.IsNullOrEmpty(message)) {
                    return new Tuple<bool, string>(false, message);
                }
                update = update.Set(x => x.MallCardTypes, newArea.MallCardTypes).Set(x => x.StartTime, newArea.StartTime).Set(x => x.EndTime, newArea.EndTime).Set(x => x.TimePeriods, newArea.TimePeriods);
            }
            area =await xtdVIPParkingAreaRepository.FindOneAndUpdateAsync(updateFilter, update);
            if (area==null) {
                return new Tuple<bool, string>(false, "更新失败");
            }
            return new Tuple<bool, string>(true,"");
        }
        /// <summary>
        /// 人工结单
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> ManualEndParkingReservationOrder(long mallId, long orderId, string operatorName, long operatorId) 
        {
            var order = await xtdParkingReservationOrderRepository.GetAsync(x => x.ID == orderId);
            if (order==null) {
                return new Tuple<bool, string>(false,"订单不存在");
            }
            if (order.Status!= XTDParkingReservationOrderStatus.Overtime&& order.Status != XTDParkingReservationOrderStatus.Enter)
            {
                return new Tuple<bool, string>(false, "无法人工处理该订单");
            }
            order = await xtdParkingReservationOrderRepository.FindOneAndUpdateAsync(x => x.ID == orderId,Builders<XTDParkingReservationOrder>.Update.Set(x=>x.AdminOperation,new AdminOperation() {
               Operator= operatorName,
               OperatorID= operatorId,
               OperatorTime=DateTime.Now

            }).Push(x => x.Log, new XTDParkingReservationOrderLog()
            {
                Operation = "发起人工结单",
                UpdateTime = DateTime.Now,
                Updator = $"{operatorName}【{operatorId}】"
            }));
            try
            {
                var result = await Mc.Custom.Client.APIClient.GetInstance.ManualEndParkingReservationOrder(new ClientApp.Service.ContractModel.XTD.ManualEndRequest()
                {
                    Mallid=order.MallID,
                    OrderId = orderId,
                    Operator = order.AdminOperation.Operator,
                    OperatorID = order.AdminOperation.OperatorID,
                    OperatorTime = order.AdminOperation.OperatorTime
                });
                if (result.Code == 1)
                { //表示成功

                    return new Tuple<bool, string>(true, "");
                }
                else
                {
                    order = await xtdParkingReservationOrderRepository.FindOneAndUpdateAsync(x => x.ID == orderId, Builders<XTDParkingReservationOrder>.Update.Push(x => x.Log, new XTDParkingReservationOrderLog()
                    {
                        Operation = "人工结单失败:"+result.Message,
                        UpdateTime = DateTime.Now,
                        Updator = $"{operatorName}【{operatorId}】"
                    }));
                    return new Tuple<bool, string>(false, result.Message);
                }
            }
            catch (Exception ex)
            {
                order = await xtdParkingReservationOrderRepository.FindOneAndUpdateAsync(x => x.ID == orderId, Builders<XTDParkingReservationOrder>.Update.Push(x => x.Log, new XTDParkingReservationOrderLog()
                {
                    Operation = "人工结单失败:" + ex.Message,
                    UpdateTime = DateTime.Now,
                    Updator = $"{operatorName}【{operatorId}】"
                }));
                return new Tuple<bool, string>(false, ex.Message);
            }
           
            
        }
        #endregion

        #region 绿色聚合页
        public static async Task<XTDGreenPolymerization> GetXTDGreenPolymerizationByMallID(long mallid) {
            var oldInfo = await xtdGreenPolymerizationRepository.GetAsync(x => x.MallID == mallid);
            return oldInfo;

        }
        /// <summary>
        /// 查询车位详情
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public static async Task<XTDGreenPolymerization> GetXTDGreenPolymerization(long id, long mallid)
        {
            var xtdGreenPolymerization = await xtdGreenPolymerizationRepository.GetXTDGreenPolymerization(id, mallid);
            if (xtdGreenPolymerization == null)
            {
                xtdGreenPolymerization = new XTDGreenPolymerization()
                {
                    MallID = mallid
                };
            }
            return xtdGreenPolymerization;
        }

        public static async Task<Tuple<bool,string>> UpdateXTDGreenPolymerization(XTDGreenPolymerization xtdGreenPolymerization) 
        {
            var oldInfo = await xtdGreenPolymerizationRepository.GetAsync(x=>x.MallID== xtdGreenPolymerization.MallID);
            if (oldInfo==null&& xtdGreenPolymerization.ID>0)
            {
                return new Tuple<bool, string>(false,"参数异常");
            }
            else if(oldInfo != null&&oldInfo.ID!= xtdGreenPolymerization.ID)
            {
                return new Tuple<bool, string>(false, "参数异常");
            }
            if (xtdGreenPolymerization.ID > 0) //编辑
            {
                var update = Builders<XTDGreenPolymerization>.Update.Set(x => x.Banner, xtdGreenPolymerization.Banner)
                    .Set(x => x.RewardLink, xtdGreenPolymerization.RewardLink).Set(x => x.Coupons, xtdGreenPolymerization.Coupons)
                    .Set(x => x.DoubleGraphicTemplates, xtdGreenPolymerization.DoubleGraphicTemplates)
                    .Set(x => x.SingleGraphicTemplates, xtdGreenPolymerization.SingleGraphicTemplates)
                    .Set(x => x.UpdateTime, xtdGreenPolymerization.UpdateTime)
                      .Set(x => x.Updator, xtdGreenPolymerization.Updator)
                       .Set(x => x.UpdatorID, xtdGreenPolymerization.UpdatorID);
                await xtdGreenPolymerizationRepository.UpdateXTDGreenPolymerization(xtdGreenPolymerization.ID, update);
            }
            else { //新增

                await xtdGreenPolymerizationRepository.InsertAsync(xtdGreenPolymerization);
            }
            return new Tuple<bool, string>(true,"");
        }
        #endregion
    }
}
