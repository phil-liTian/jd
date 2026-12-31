using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.InnerAuth;
using Mc.Custom.Entity.XC;
using Mc.Custom.Enum.InnerAuth;
using Mc.Custom.MP.Repository;
using Mc.Custom.MP.Repository.InnerAuth;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class XCWYBusiness : BaseBusiness
    {
        /// <summary>
        /// 新城组织关系
        /// </summary>
        private static WYOrganizationRepository wYOrganizationRepository => RepositoryContainer.Resolve<WYOrganizationRepository>();
        private static WYHomeCustomRepository _HomeCustomRepository => RepositoryContainer.Resolve<WYHomeCustomRepository>();
        private static WYHotSearchCustomRepository _HotSearchCustomRepository => RepositoryContainer.Resolve<WYHotSearchCustomRepository>();
        private static WYSelectionCustomRepository _SelectionCustomRepository => RepositoryContainer.Resolve<WYSelectionCustomRepository>();
        /// <summary>
        /// 新城岗位
        /// </summary>
        private static WYPositionRepository wYPositionRepository => RepositoryContainer.Resolve<WYPositionRepository>();
        /// <summary>
        /// 新城雇员
        /// </summary>
        private static WYEmployeeRepository wYEmployeeRepository => RepositoryContainer.Resolve<WYEmployeeRepository>();

        private static MarketingProductRelatedCouponRepository marketingProductRelatedCouponRepository => MongoDB.Repository.RepositoryContainer.Resolve<MarketingProductRelatedCouponRepository>();
        private static MLong_CustomRepostory<UserCouponSyncLog> userCouponSyncLogRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<UserCouponSyncLog>>();


        #region 组织关系
        /// <summary>
        /// 导入的组织关系
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> UpdateOrInsert(WYOrganization entity)
        {
            var isSuccess = await wYOrganizationRepository.FindOneAndUpdateAsync(x => x.OrgID == entity.OrgID, Builders<WYOrganization>.Update.Set(x => x.OrgLevel, entity.OrgLevel).Set(x => x.UpdatorID, entity.UpdatorID).Set(x => x.UpdateTime, entity.UpdateTime).Set(x => x.MallList, entity.MallList).Set(x => x.Updator, entity.Updator)) != null;
            return new Tuple<bool, string>(isSuccess, "");
        }
        /// <summary>
        /// 返回数据
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<long, List<WYOrganization>>> GetList(string OrgID, string OrgName, OrgLevel? OrgLevel, Mc.Mall.Enum.Status? Status,
            long MallID, int pageIndex = 0, int pageSize = 10, string superiorHid = "", int groupid = 625)
        {
            var filter = WYOrganizationRepository.Filter.Where(e=>e.RelatedID == groupid);
            if (!string.IsNullOrEmpty(OrgID))
            {
                filter = WYOrganizationRepository.Filter.And(filter, WYOrganizationRepository.Filter.Where(x => x.OrgID.Contains(OrgID)));
            }
            if (!string.IsNullOrEmpty(OrgName))
            {

                filter = WYOrganizationRepository.Filter.And(filter, WYOrganizationRepository.Filter.Where(x => x.OrgName.Contains(OrgName)));
            }
            if (OrgLevel.HasValue)
            {
                filter = WYOrganizationRepository.Filter.And(filter, WYOrganizationRepository.Filter.Where(x => x.OrgLevel == OrgLevel));
            }
            if (Status.HasValue)
            {
                filter = WYOrganizationRepository.Filter.And(filter, WYOrganizationRepository.Filter.Where(x => x.Status == Status));
            }
            if (MallID != 0)
            {
                filter = WYOrganizationRepository.Filter.And(filter, WYOrganizationRepository.Filter.Where(x => x.MallID == MallID));
            }
            filter = WYOrganizationRepository.Filter.And(filter, WYOrganizationRepository.Filter.Where(x => x.SuperiorHid == superiorHid));
            var sort = WYOrganizationRepository.Sort.Descending(e => e.UpdateTime);
            if (pageIndex == 0)
            {
                var allList = await wYOrganizationRepository.GetListAsync(filter, sort: sort);
                return new Tuple<long, List<WYOrganization>>((long)allList.Count, allList);
            }

            var list = await wYOrganizationRepository.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            var count = await wYOrganizationRepository.CountAsync(filter);
            return new Tuple<long, List<WYOrganization>>(count, list);
        }

        /// <summary>
        /// 获取详情
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, WYOrganization>> GetOrg(long id)
        {
            var org = await wYOrganizationRepository.GetAsync(x => x.ID == id);
            return new Tuple<bool, WYOrganization>(org != null, org);
        }
        /// <summary>
        /// 更新
        /// </summary>
        /// <returns></returns>
        public async Task<bool> Update(WYOrganization entity)
        {
            var updateEntity = await wYOrganizationRepository.FindOneAndUpdateAsync(x => x.ID == entity.ID, Builders<WYOrganization>.Update.Set(x => x.OrgLevel, entity.OrgLevel).Set(x => x.UpdatorID, entity.UpdatorID).Set(x => x.UpdateTime, entity.UpdateTime).Set(x => x.MallList, entity.MallList).Set(x => x.Updator, entity.Updator).Set(x => x.MallID, entity.MallID).Set(x => x.QueryMallIDList, entity.QueryMallIDList));
            new Task(async () =>
            {
                await UpdateParentset(updateEntity.SuperiorHid, entity);
            }).Start();
            if (entity.IsSync == 1)
            {
                var OrgIDList = (await wYOrganizationRepository.GetListAsync(Builders<WYOrganization>.Filter.Where(x => x.SuperiorHid == updateEntity.OrgID), Builders<WYOrganization>.Projection.Include(x => x.OrgID))).Select(x => x.OrgID).ToList();
                new Task(async () =>
                {
                    await UpdateSubset(OrgIDList, entity);
                }).Start();
            }
            return updateEntity != null;
        }

        public async Task<bool> DelMall(long id, long uid, string uname)
        {
            var org = await wYOrganizationRepository.GetAsync(x => x.ID == id);
            if(org == null)
            {
                return false;
            }
            org.MallList = new List<Entity.SimpleMallModel>();
            org.QueryMallIDList = org.MallList.Select(e => e.ID).ToList();
            // 清空malls
            await wYOrganizationRepository.FindOneAndUpdateAsync(x => x.ID == org.ID,
                    Builders<WYOrganization>.Update.Set(x => x.MallList, org.MallList)
                    .Set(x => x.UpdatorID, uid).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, uname)
                    .Set(x => x.QueryMallIDList, org.QueryMallIDList));
            return true;
        }

        /// <summary>
        /// 更新子集
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task UpdateSubset(List<string> orgIds, WYOrganization entity)
        {
            //更新所有组织关系
            await wYOrganizationRepository.UpdateManyAsync(x => orgIds.Contains(x.OrgID), Builders<WYOrganization>.Update.Set(x => x.OrgLevel, entity.OrgLevel).Set(x => x.MallList, entity.MallList).Set(x => x.UpdatorID, entity.UpdatorID).Set(x => x.UpdateTime, entity.UpdateTime).Set(x => x.Updator, entity.Updator).Set(x => x.MallID, entity.MallID).Set(x => x.QueryMallIDList, entity.QueryMallIDList));
            //查找所有的子集的子集
            var OrgIDList = (await wYOrganizationRepository.GetListAsync(Builders<WYOrganization>.Filter.Where(x => orgIds.Contains(x.SuperiorHid)), Builders<WYOrganization>.Projection.Include(x => x.OrgID))).Select(x => x.OrgID).ToList();
            if (OrgIDList.Count <= 0)
            {
                return;
            }
            await UpdateSubset(OrgIDList, entity);
        }
        /// <summary>
        /// 更新父级
        /// </summary>
        /// <param name="orgIds"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task UpdateParentset(string orgId, WYOrganization entity)
        {
            //父级
            var org = await wYOrganizationRepository.GetAsync(x => x.OrgID == orgId);
            if (org.QueryMallIDList == null)
            {
                org.QueryMallIDList = new List<long>();
            }
            org.QueryMallIDList.AddRange(entity.QueryMallIDList);
            await wYOrganizationRepository.FindOneAndUpdateAsync(x => x.OrgID == orgId, Builders<WYOrganization>.Update.Set(x => x.QueryMallIDList, org.QueryMallIDList.Distinct()));
            if (org.SuperiorHid == "")
            {
                return;
            }
            await UpdateParentset(org.SuperiorHid, entity);

        }

        public async Task<List<EmployeeInfoModel>> GetEmployeeListByEmployeeKey(int groupID, string employeeKey)
        {
            var retList = new List<EmployeeInfoModel>();
            var employeeList = await wYEmployeeRepository.GetListAsync(e => !e.IsDel && e.Status == Mall.Enum.Status.Normal && e.RelatedID == groupID && (e.AccountName == employeeKey || e.EmployeeCode == employeeKey || e.EmployeeName == employeeKey || e.EmployeeID == employeeKey));
            if(employeeList!=null&& employeeList.Count>0)
            {
                var orgIds = employeeList.Select(y => y.OrgID);
                var orgList = await wYOrganizationRepository.GetListAsync(e=>!e.IsDel && e.Status == Mall.Enum.Status.Normal && e.RelatedID == groupID && orgIds.Contains(e.OrgID));
                retList = employeeList.Select(e => new EmployeeInfoModel
                {
                    OrgID = e.OrgID,
                    AccountName = e.AccountName,
                    EmployeeCode=e.EmployeeCode,
                    EmployeeID=e.EmployeeID,
                    EmployeeName=e.EmployeeName,
                    OrgName= orgList.FirstOrDefault(f=>f.OrgID == e.OrgID)?.FullOrg,
                    Mobile=e.Mobile,
                    PositionName=e.PositionName
                }).ToList();
            }
            return retList;
        }

        /// <summary>
        /// 获取组织树
        /// </summary>
        /// <returns></returns>
        public async Task<object> GetOrgTree(string SuperiorHid, int groupid = 625)
        {
            var filter = WYOrganizationRepository.Filter.Where(x => x.IsDel == false && x.RelatedID == groupid && x.Status == Mc.Mall.Enum.Status.Normal && x.SuperiorHid == SuperiorHid);
            if (CurrentUser.IdentityType == 2)
            {
                filter = WYOrganizationRepository.Filter.And(filter, WYOrganizationRepository.Filter.Where(x => x.QueryMallIDList.Any(m => CurrentUser.MallIDList.Contains(m))));
            }
            var list = await wYOrganizationRepository.GetListAsync(filter, WYOrganizationRepository.Projection.Include(x => x.OrgID).Include(x => x.OrgName), WYOrganizationRepository.Sort.Ascending(x => x.DisplayNumber));
            return list.Select(item => new
            {
                id = item.OrgID,
                text = item.OrgName,
                children = true
            }).ToList();
        }

        /// <summary>
        /// 获取岗位数据
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<WYPosition>, long>> GetPositionList(string OrgID, int pageIndex = 0, int pageSize = 10, long groupid = 625)
        {
            var filter = WYPositionRepository.Filter.Where(e=>e.RelatedID == groupid);
            if (!string.IsNullOrEmpty(OrgID))
            {
                filter = WYPositionRepository.Filter.And(filter, WYPositionRepository.Filter.Where(x => x.OrgID == OrgID));
            }
            var sort = WYPositionRepository.Sort.Descending(e => e.UpdateTime);
            if (pageIndex == 0)
            {
                var allList = await wYPositionRepository.GetListAsync(filter, sort: sort);
                return new Tuple<List<WYPosition>, long>(allList, (long)allList.Count);
            }

            var list = await wYPositionRepository.TupleList(filter, sort: sort, pageIndex, pageSize);
            return list;
        }
        /// <summary>
        /// 人员数据
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<WYEmployee>, long>> GetEmployeeList(string PositionID, string OrgID, int pageIndex = 0, int pageSize = 10, long groupid = 625)
        {
            var filter = WYEmployeeRepository.Filter.Where(e=>e.RelatedID == groupid);
            if (!string.IsNullOrEmpty(PositionID))
            {
                filter = WYEmployeeRepository.Filter.And(filter, WYEmployeeRepository.Filter.Where(x => x.PositionID == PositionID));
            }
            if (!string.IsNullOrEmpty(OrgID))
            {
                filter = WYEmployeeRepository.Filter.And(filter, WYEmployeeRepository.Filter.Where(x => x.OrgID == OrgID));
            }
            var sort = WYEmployeeRepository.Sort.Descending(e => e.UpdateTime);
            if (pageIndex == 0)
            {
                var allList = await wYEmployeeRepository.GetListAsync(filter, sort: sort);
                return new Tuple<List<WYEmployee>, long>(allList, (long)allList.Count);
            }
            var list = await wYEmployeeRepository.TupleList(filter, sort: sort, pageIndex, pageSize);
            return list;
        }
        /// <summary>
        /// 获取岗位
        /// </summary>
        /// <returns></returns>
        public async Task<WYPosition> GetPosition(string positionID)
        {
            return await wYPositionRepository.GetAsync(x => x.PositionID == positionID);
        }
        /// <summary>
        /// 获取组织详情
        /// </summary>
        /// <returns></returns>
        public async Task<WYOrganization> GetOrgByOrgID(string orgID, long groupid = 625)
        {
            return await wYOrganizationRepository.GetAsync(x => x.OrgID == orgID && x.RelatedID == groupid);
        }
        /// <summary>
        /// 添加角色
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> AddRoles(string positionID, List<RoleModel> McRoleIdList, long groupid, string orgid)
        {
            var position = await wYPositionRepository.GetAsync(x => x.PositionID == positionID && x.OrgID == orgid);
            if (position == null)
            {
                return new Tuple<bool, string>(false, "该岗位不存在");
            }
            if ((position.Roles == null || position.Roles.Count <= 0) && (McRoleIdList == null || McRoleIdList.Count <= 0))
            {
                return new Tuple<bool, string>(false, "请选择角色");
            }
            //获取项目
            var configRes = await MC.MPUser.IAuth.Client.APIClient.GetInstance.GetConfigAsync(new MPUser.IAuth.API.ContractModel.DTO.API.V1.Project.Param.GetConfigParam()
            {
                GroupID = groupid
            });
            if (configRes.Code == 0)
            {
                return new Tuple<bool, string>(false, configRes.Message);
            }
            if (position.Roles != null && position.Roles.Count > 0 && (McRoleIdList == null || McRoleIdList.Count <= 0))
            //删除
            {
                //删除角色
                var addRoleRes = await MC.MPUser.IAuth.Client.APIClient.GetInstance.DeleteUserRoleAsync(new MPUser.IAuth.API.ContractModel.DTO.API.V1.UserRole.Param.DeleteUserRoleParam()
                {
                    ProjectConfigID = configRes.Data.ID,
                    ThirdRoleID = position.PositionID + "_" + position.OrgID,
                }); ;
                if (addRoleRes.Code == 0)
                {
                    return new Tuple<bool, string>(false, addRoleRes.Message);
                }
            }
            else
            {
                //更新
                var addRoleRes = await MC.MPUser.IAuth.Client.APIClient.GetInstance.InsertUserRoleAsync(new MPUser.IAuth.API.ContractModel.DTO.API.V1.UserRole.Param.InsertUserRoleParam()
                {
                    ProjectConfigID = configRes.Data.ID,
                    ThirdRoleID = position.PositionID + "_" + position.OrgID,
                    ThirdRoleName = position.PositionName,
                    McRoleIdList = McRoleIdList.Select(x => x.ID).ToList()
                }); ;
                if (addRoleRes.Code == 0)
                {
                    return new Tuple<bool, string>(false, addRoleRes.Message);
                }
            }
            await wYPositionRepository.UpdatePosition(position.ID, Builders<WYPosition>.Update.Set(x => x.Roles, McRoleIdList).Set(x => x.OperaterTime, DateTime.Now).Set(x => x.Operater, CurrentUser.UserName).Set(x => x.OperaterID, CurrentUser.UserId));
            return new Tuple<bool, string>(true, "");

        }
        /// <summary>
        /// 批量添加角色
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string, List<object>>> BatchAddRoles(List<string> positionIDs, List<RoleModel> McRoleIdList, long groupid, string orgid)
        {
            if (McRoleIdList == null || McRoleIdList.Count <= 0)
            {
                return new Tuple<bool, string, List<object>>(false, "角色必须选择", null);
            }
            //获取项目
            var configRes = await MC.MPUser.IAuth.Client.APIClient.GetInstance.GetConfigAsync(new MPUser.IAuth.API.ContractModel.DTO.API.V1.Project.Param.GetConfigParam()
            {
                GroupID = groupid
            });
            if (configRes.Code == 0)
            {
                return new Tuple<bool, string, List<object>>(false, configRes.Message, null);
            }
            int i = 0;
            List<Task<Tuple<bool, object>>> tasks = new List<Task<Tuple<bool, object>>>();
            List<object> results = new List<object>();
            int errorCount = 0;
            foreach (var id in positionIDs)
            {
                i++;
                tasks.Add(BatchAddRolesItem(id, McRoleIdList, configRes.Data.ID, orgid));
                if (tasks.Count == 5 || i == positionIDs.Count)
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
            return new Tuple<bool, string, List<object>>(errorCount <= 0, "", results);
        }
        /// <summary>
        /// 批量中，单拉出来
        /// </summary>
        /// <param name="positionID"></param>
        /// <param name="McRoleIdList"></param>
        /// <param name="ProjectConfigID"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, object>> BatchAddRolesItem(string positionID, List<RoleModel> McRoleIdList, long ProjectConfigID, string orgid)
        {
            var position = await wYPositionRepository.GetAsync(x => x.PositionID == positionID && x.OrgID == orgid);
            if (position == null)
            {
                return new Tuple<bool, object>(false, new { positionID, message = "该岗位不存在", success = false });
            }
            //更新
            var addRoleRes = await MC.MPUser.IAuth.Client.APIClient.GetInstance.InsertUserRoleAsync(new MPUser.IAuth.API.ContractModel.DTO.API.V1.UserRole.Param.InsertUserRoleParam()
            {
                ProjectConfigID = ProjectConfigID,
                ThirdRoleID = position.PositionID + "_" + position.OrgID,
                ThirdRoleName = position.PositionName,
                McRoleIdList = McRoleIdList.Select(x => x.ID).ToList()
            }); ;
            if (addRoleRes.Code == 0)
            {
                return new Tuple<bool, object>(false, new { positionID, message = addRoleRes.Message, success = false });
            }
            await wYPositionRepository.UpdatePosition(position.ID, Builders<WYPosition>.Update.Set(x => x.Roles, McRoleIdList).Set(x => x.OperaterTime, DateTime.Now).Set(x => x.Operater, CurrentUser.UserName).Set(x => x.OperaterID, CurrentUser.UserId));
            return new Tuple<bool, object>(true, new { positionID, message = "", success = true });
        }

        #endregion
        #region 新城首页及吾悦精选定制

        public async Task InsertHome(WYHomeCustom homeCustom)
        {
            await _HomeCustomRepository.InsertAsync(homeCustom);
        }
        public async Task<WYHomeCustom> GetHome(long mallId)
        {
            return await _HomeCustomRepository.GetAsync(x => x.MallID == mallId);
        }
        public async Task<List<WYHotSearchCustom>> GetHotSearchCustom(long mallId)
        {
            return await _HotSearchCustomRepository.GetListAsync(x => x.MallID == mallId);
        }
        public async Task<WYSelectionCustom> GetSelectionCustom(long mallId)
        {
            return await _SelectionCustomRepository.GetAsync(x => x.MallID == mallId);
        }
        public async Task<bool> SaveHome(WYHomeCustom entity)
        {
            return await _HomeCustomRepository.FindOneAndUpdateAsync(e => e.MallID == entity.MallID, entity, isUpsert: true) != null;
        }
        public async Task<bool> SaveHotSearch(List<WYHotSearchCustom> list, long mallid)
        {
            await _HotSearchCustomRepository.DeleteManyAsync(h => h.MallID == mallid);
            await _HotSearchCustomRepository.InsertBatchAsync(list);
            return true;
        }
        public async Task<bool> SaveSelectionCustom(WYSelectionCustom entity)
        {
            return await _SelectionCustomRepository.FindOneAndUpdateAsync(e => e.MallID == entity.MallID, entity, isUpsert: true) != null;
        }

        #endregion

        public async Task<string> SaveRelatedCoupon(MarketingProductRelatedCoupon entity)
        {
            if(entity.RuleIDList==null|| entity.RuleIDList.Count == 0)
            {
                return $"请选择关联的券";
            }
            // 判断同一个券模板是否已关联营销活动
            var existCoupons = await marketingProductRelatedCouponRepository.GetListAsync(e=>e.MallID == entity.MallID 
                && e.Status!= Mall.Enum.Status.Deleted && e.IsDel == false && e.ID!=entity.ID && entity.RuleIDList.Contains(e.RuleID));
            if(existCoupons!=null&& existCoupons.Count() > 0)
            {
                return $"券'{string.Join(",", existCoupons.Select(e => e.Coupon.Name))}'已关联营销产品";
            }
            // 查询券模板
            var CVRSearchList = entity.RuleIDList.Select(e => new Coupon.API.ContractModel.DTO.V1.QueryCVR.CVRSearch
            {
                MallID = entity.MallID,
                CVRID = e
            }).ToList();
            var ruleList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CVRByMallIDAndIDsAsync(new Coupon.API.ContractModel.DTO.V1.QueryCVR.CVRByMallIDAndIDsParam
            {
                CVRSearchList = CVRSearchList
            });

            if (entity.ID > 0)
            {
                var el = await marketingProductRelatedCouponRepository.GetAsync(e => e.ID == entity.ID);
                el.ProductID = entity.ProductID;
                el.ProductName = entity.ProductName;
                el.MallName = CurrentUser?.MallName;
                el.PrjMainID = entity.PrjMainID;
                el.Scheduling = entity.Scheduling;
                el.Period = entity.Period;
                el.SchedulingID = entity.SchedulingID;
                if(entity.PeriodList != null && entity.PeriodList.Count > 0)
                {
                    el.PeriodList = entity.PeriodList;
                }
                el.GroupOn = entity.GroupOn;
                el.IsGroupOn = entity.IsGroupOn;
                entity = el;
            }
            if(string.IsNullOrEmpty(entity.GroupID))
            {
                entity.GroupID = Guid.NewGuid().ToString().Replace("-","");
            }

            if (entity.IsGroupOn)
            {
               var tuanDetail = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetTuan(new Tuan.API.ContractModel.TuanDetail.TuanDetailRequest { 
                    MallId = entity.MallID,
                    TuanId = entity.GroupOn.GroupOnID
                });
                if(tuanDetail.Code != 1 )
                {
                    return "团购活动不存在";
                }
                var tuan = tuanDetail.Data;
                entity.GroupOn.GroupOnName = tuan.Name;
            }
            foreach (var item in ruleList.Data.CVRModelList)
            {
                entity.Coupon = new RelatedCoupon
                {
                    Name = item.Name,
                    RuleID = item.CVRID,
                    RuleNo = item.RuleNo,
                    Type = (int)item.Type,
                    TypeName = item.Type.GetDesc(),
                    Verification = ((int)item.Verification).ToString(),
                    VerificationName = item.Verification.GetDesc(),
                };
                entity.RuleNo = entity.Coupon.RuleNo;
                entity.RuleID = entity.Coupon.RuleID;
                DefaultVal<MarketingProductRelatedCoupon>(entity);
                if (entity.ID>0)
                {
                    await marketingProductRelatedCouponRepository.UpdateOneAsync(entity);
                }
                else
                {
                    await marketingProductRelatedCouponRepository.InsertAsync(entity);
                }
                entity.ID = 0;
            }
            
            // 重新绑定
            try
            {
                new Task(async ()=> {
                    //await Mc.Custom.Client.APIClient.GetInstance.RefreshMarketingProductBindCoupon(new ClientApp.Service.ContractModel.XCWY.RefreshMarketingProductBindCouponByRelatedCouponIDRequest
                    //{
                    //    MallID = entity.MallID,
                    //    RelatedCouponID = entity.ID
                    //});
                    await userCouponSyncLogRepostory.InsertAsync(new UserCouponSyncLog { 
                        MallID = entity.MallID,
                        Creator = CurrentUser.UserName,
                        CreatorID = CurrentUser.UserId,
                        CreateTime = DateTime.Now,
                        GroupID = entity.GroupID,
                        RCID = 0,
                        SyncType = 0,
                        State = ClientUser.Enum.SyncState.Processing
                    });
                }).Start();
            }
            catch { }
            return "";
        }

        public  async Task RefreshBindCoupon(MarketingProductRelatedCoupon entity)
        {
            await userCouponSyncLogRepostory.InsertAsync(new UserCouponSyncLog
            {
                MallID = entity.MallID,
                Creator = CurrentUser.UserName,
                CreatorID = CurrentUser.UserId,
                CreateTime = DateTime.Now,
                GroupID=entity.GroupID,
                RCID = entity.ID,
                SyncType = 0,
                State = ClientUser.Enum.SyncState.Processing
            });
        }

        public async Task ChangeEmployeeStatus(long id, int status = 1)
        {
            await wYEmployeeRepository.UpdateOneAsync(e => e.ID == id, Builders<WYEmployee>.Update.Set(e => e.Status, (Mall.Enum.Status)status));
        }
    }

    public class EmployeeInfoModel
    {
        /// <summary>
        /// 外部组织编号
        /// </summary>
        public string OrgID { get; set; }

        /// <summary>
        /// 部门全称
        /// </summary>
        public string OrgName { get; set; }

        /// <summary>
        /// 职位
        /// </summary>
        public string PositionName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 员工ID
        /// </summary>
        public string EmployeeID { get; set; }

        /// <summary>
        /// 员工名称
        /// </summary>
        public string EmployeeName { get; set; }

        /// <summary>
        /// 工号
        /// </summary>
        public string EmployeeCode { get; set; }

        /// <summary>
        /// 登录名
        /// </summary>
        public string AccountName { get; set; }
    }
}
