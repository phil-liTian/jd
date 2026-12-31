using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.Mall.MP.Repository.Group
{
    public class MallGroupRepo : MallBase_OPLog_Repository_Mongo<MallGroup, long>
    {
        private MallRepo mallRepo => RepositoryContainer.Resolve<MallRepo>();
        private ProjectConfigRepo projectConfigRepo => RepositoryContainer.Resolve<ProjectConfigRepo>();

        private MallSubGroupRepo mallSubGroupRepo => RepositoryContainer.Resolve<MallSubGroupRepo>();

        public async Task<MallGroup> GetMallGroup(Mc.Mall.Entity.ProjectConfig objProjectConfig)
        {
            if (objProjectConfig == null || objProjectConfig.ID == 0) return null;
            var objGroup = await this.GetAsync(s => s.ProjectConfigID == objProjectConfig.ID && s.Status != Status.Deleted);
            if (objGroup == null)
            {
                DateTime dt = DateTime.Now;
                objGroup = new MallGroup
                {
                    ProjectConfigID = objProjectConfig.ID,
                    Name = objProjectConfig.Name,
                    Status = Status.Normal,
                    ProjectType = 1,
                    CreateTime = dt,
                    UpdateTime = dt,
                    UpdatorID = objProjectConfig.CreatorID,
                    CreatorID = objProjectConfig.CreatorID,
                    Creator = objProjectConfig.Creator,
                    Updator = objProjectConfig.Updator,
                };
                await this.InsertAsync(objGroup);


                if (objProjectConfig.IsGroupMember)
                {
                    MallSubGroup objMallSubGroup = new MallSubGroup
                    {
                        CreateTime = dt,
                        UpdateTime = dt,
                        CreatorID = objProjectConfig.CreatorID,
                        Creator = objProjectConfig.Creator,
                        Updator = objProjectConfig.Updator,
                        UpdatorID = objProjectConfig.UpdatorID,
                        GroupName = objProjectConfig.Name,
                        Name = objProjectConfig.Name,
                        GroupID = objGroup.ID,
                        Status = Status.Normal,
                        ProjectConfigID = objProjectConfig.ID
                    };
                    await mallSubGroupRepo.InsertAsync(objMallSubGroup);

                    if (objProjectConfig.IDList?.Count > 0)
                    {
                        await mallRepo.UpdateManyAsync(u => objProjectConfig.IDList.Contains(u.ID),
                            MallRepo.Update.Set("GroupID", objGroup.ID)
                                .Set("GroupName", objGroup.Name)
                                .Set("SubGroupID", objMallSubGroup.ID)
                                .Set("SubGroupName", objMallSubGroup.Name)
                                .Set("UpdateTime", DateTime.Now));
                    }
                }
                else
                {
                    if (objProjectConfig.IDList?.Count > 0)
                    {
                        var malllist = await mallRepo.GetListAsync(s => objProjectConfig.IDList.Contains(s.ID));
                        foreach (Entity.Mall objMall in malllist)
                        {
                            MallSubGroup objMallSubGroup = new MallSubGroup
                            {
                                CreateTime = dt,
                                UpdateTime = dt,
                                CreatorID = objProjectConfig.CreatorID,
                                Creator = objProjectConfig.Creator,
                                Updator = objProjectConfig.Updator,
                                UpdatorID = objProjectConfig.UpdatorID,
                                GroupName = objProjectConfig.Name,
                                Name = objMall.Name,
                                GroupID = objGroup.ID,
                                Status = Status.Normal,
                                ProjectConfigID = objProjectConfig.ID
                            };
                            await mallSubGroupRepo.InsertAsync(objMallSubGroup);

                            await mallRepo.UpdateManyAsync(u => u.ID == objMall.ID,
                                MallRepo.Update.Set("GroupID", objGroup.ID)
                                    .Set("GroupName", objGroup.Name)
                                    .Set("SubGroupID", objMallSubGroup.ID)
                                    .Set("SubGroupName", objMallSubGroup.Name)
                                    .Set("UpdateTime", DateTime.Now));
                        }
                    }
                    else
                    {
                        MallSubGroup objMallSubGroup = new MallSubGroup
                        {
                            CreateTime = dt,
                            UpdateTime = dt,
                            CreatorID = objProjectConfig.CreatorID,
                            Creator = objProjectConfig.Creator,
                            Updator = objProjectConfig.Updator,
                            UpdatorID = objProjectConfig.UpdatorID,
                            GroupName = objProjectConfig.Name,
                            Name = objProjectConfig.Name,
                            GroupID = objGroup.ID,
                            Status = Status.Normal,
                            ProjectConfigID = objProjectConfig.ID
                        };
                        await mallSubGroupRepo.InsertAsync(objMallSubGroup);
                    }
                }
            }

            return objGroup;
        }

        public async Task<MallGroup> InitMallGroup(Mc.Mall.Entity.ProjectConfig objProjectConfig,string groupName,int projectType, GroupBonusType groupBonusType,long? privateCRMGroupID, CRMType groupCRMType,string desc)
        {
            if (objProjectConfig == null || objProjectConfig.ID == 0) return null;
            var objGroup = await this.GetAsync(s => s.ProjectConfigID == objProjectConfig.ID && s.Status != Status.Deleted);
            if (objGroup == null)
            {
                DateTime dt = DateTime.Now;
                objGroup = new MallGroup
                {
                    ProjectConfigID = objProjectConfig.ID,
                    Name = groupName,
                    Status = Status.Normal,
                    ProjectType = projectType,
                    GroupBonusType = groupBonusType,
                    CRMType = groupCRMType,
                    PrivateCRMGroupID = privateCRMGroupID.HasValue? privateCRMGroupID.Value:0,
                    Desc = desc,
                    CreateTime = dt,
                    UpdateTime = dt,
                    UpdatorID = objProjectConfig.CreatorID,
                    CreatorID = objProjectConfig.CreatorID,
                    Creator = objProjectConfig.Creator,
                    Updator = objProjectConfig.Updator,
                };
                await this.InsertAsync(objGroup);


                if (objProjectConfig.IsGroupMember)
                {
                    MallSubGroup objMallSubGroup = new MallSubGroup
                    {
                        CreateTime = dt,
                        UpdateTime = dt,
                        CreatorID = objProjectConfig.CreatorID,
                        Creator = objProjectConfig.Creator,
                        Updator = objProjectConfig.Updator,
                        UpdatorID = objProjectConfig.UpdatorID,
                        GroupName = groupName,
                        Name = groupName,
                        Desc = desc,
                        GroupID = objGroup.ID,
                        Status = Status.Normal,
                        ProjectConfigID = objProjectConfig.ID
                    };
                    await mallSubGroupRepo.InsertAsync(objMallSubGroup);

                    if (objProjectConfig.IDList?.Count > 0)
                    {
                        await mallRepo.UpdateManyAsync(u => objProjectConfig.IDList.Contains(u.ID),
                            MallRepo.Update.Set("GroupID", objGroup.ID)
                                .Set("GroupName", objGroup.Name)
                                .Set("SubGroupID", objMallSubGroup.ID)
                                .Set("SubGroupName", objMallSubGroup.Name)
                                .Set("UpdateTime", DateTime.Now));
                    }
                }
                else
                {
                    if (objProjectConfig.IDList?.Count > 0)
                    {
                        var malllist = await mallRepo.GetListAsync(s => objProjectConfig.IDList.Contains(s.ID));
                        foreach (Entity.Mall objMall in malllist)
                        {
                            MallSubGroup objMallSubGroup = new MallSubGroup
                            {
                                CreateTime = dt,
                                UpdateTime = dt,
                                CreatorID = objProjectConfig.CreatorID,
                                Creator = objProjectConfig.Creator,
                                Updator = objProjectConfig.Updator,
                                UpdatorID = objProjectConfig.UpdatorID,
                                GroupName = objProjectConfig.Name,
                                Name = objMall.Name,
                                GroupID = objGroup.ID,
                                Status = Status.Normal,
                                ProjectConfigID = objProjectConfig.ID
                            };
                            await mallSubGroupRepo.InsertAsync(objMallSubGroup);

                            await mallRepo.UpdateManyAsync(u => u.ID == objMall.ID,
                                MallRepo.Update.Set("GroupID", objGroup.ID)
                                    .Set("GroupName", objGroup.Name)
                                    .Set("SubGroupID", objMallSubGroup.ID)
                                    .Set("SubGroupName", objMallSubGroup.Name)
                                    .Set("UpdateTime", DateTime.Now));
                        }
                    }
                    else
                    {
                        MallSubGroup objMallSubGroup = new MallSubGroup
                        {
                            CreateTime = dt,
                            UpdateTime = dt,
                            CreatorID = objProjectConfig.CreatorID,
                            Creator = objProjectConfig.Creator,
                            Updator = objProjectConfig.Updator,
                            UpdatorID = objProjectConfig.UpdatorID,
                            GroupName = groupName,
                            Name = groupName,
                            GroupID = objGroup.ID,
                            Status = Status.Normal,
                            ProjectConfigID = objProjectConfig.ID
                        };
                        await mallSubGroupRepo.InsertAsync(objMallSubGroup);
                    }
                }
            }

            return objGroup;
        }

        public async Task RunMallGroup()
        {
            List<Mc.Mall.Entity.ProjectConfig> list = await projectConfigRepo.GetListAsync(g => g.Status != Status.Deleted);
            foreach (var obj in list)
            {
                await this.GetMallGroup(obj);
            }
        }

        public async Task<List<MallGroup>> GetPageList(List<long> groupIdList, long? groupId, int pageIndex, int pageSize)
        {
            var filter = GetPageFilter(groupIdList, groupId);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            return list;
        }

        public async Task<long> GetPageCount(List<long> groupIdList, long? groupId)
        {
            var filter = GetPageFilter(groupIdList, groupId);
            var count = await CountAsync(filter);
            return count;
        }

        private FilterDefinition<MallGroup> GetPageFilter(List<long> groupIdList, long? groupId)
        {
            var filter = Filter.Eq(x => x.Status, Status.Normal);
            if (groupId.HasValue)
            {
                filter = filter & Filter.Eq(x => x.ID, groupId.Value);
            }
            else if (groupIdList != null && groupIdList.Count > 0)
            {
                filter = filter & Filter.In(x => x.ID, groupIdList);
            }
            return filter;
        }


        public async Task<List<MallGroup>> GetSearchGroup(List<long> groupIdList)
        {
            var filter = Filter.Eq(x => x.Status, Status.Normal);
            if (groupIdList != null && groupIdList.Count > 0)
            {
                filter = filter & Filter.In(x => x.ID, groupIdList);
            }
            return await GetListAsync(filter);
        }
    }
}