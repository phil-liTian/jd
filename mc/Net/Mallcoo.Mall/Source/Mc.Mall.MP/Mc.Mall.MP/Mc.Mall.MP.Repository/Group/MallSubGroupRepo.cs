using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.Mall.MP.Repository.Group
{
    public class MallSubGroupRepo : MallBase_OPLog_Repository_Mongo<Mc.Mall.Entity.MallSubGroup, long>
    {
        private MallRepo mallRepo => RepositoryContainer.Resolve<MallRepo>();
        private ProjectConfigRepo projectConfigRepo => RepositoryContainer.Resolve<ProjectConfigRepo>();
        private MallConfigRepo mallConfigRepo => RepositoryContainer.Resolve<MallConfigRepo>();
        private MallCardSettingRepo mallCardSettingRepo => RepositoryContainer.Resolve<MallCardSettingRepo>();


        public async Task InsertUpdateAsync(MallSubGroup objMallSubGroup, List<long> mallIDs)
        {
            var objprojectConfig = await projectConfigRepo.GetAsync(g => g.ID == objMallSubGroup.ProjectConfigID && g.Status != Status.Deleted);

            if (objMallSubGroup.ID != 0)
            {
                List<Entity.Mall> updateBeforeMalls = await mallRepo.GetListAsync(s => s.SubGroupID == objMallSubGroup.ID && s.Status != Status.Deleted);
                List<long> listRemoveMallid = new List<long>();
                if (updateBeforeMalls?.Count > 0)
                {
                    List<long> updateBeforeIdList = updateBeforeMalls.Select(s => s.ID).ToList();
                    listRemoveMallid = updateBeforeIdList.Where(w => !mallIDs.Contains(w)).ToList();
                }

                if (listRemoveMallid.Count > 0)
                {

                    //List<long> projectConfigMallIDs = objprojectConfig.IDList.Where(w => !listRemoveMallid.Contains(w)).ToList();

                    //List<long> projectConfigMallIDsSave = projectConfigMallIDs.Union(mallIDs).ToList();

                    //objprojectConfig.IDList = projectConfigMallIDsSave;

                    //await projectConfigRepo.UpdateOneAsync(u => u.ID == objprojectConfig.ID, objprojectConfig);

                    await mallRepo.UpdateManyAsync(u => listRemoveMallid.Contains(u.ID),
                        MallRepo.Update.Set("GroupID", 0).Set("GroupName", "")
                            .Set("SubGroupID", 0).Set("SubGroupName", "")
                            .Set("UpdateTime", DateTime.Now)
                            .Set("Updator", objMallSubGroup.Updator)
                            .Set("UpdatorID", objMallSubGroup.UpdatorID)
                    );
                }

                await mallRepo.UpdateManyAsync(u => mallIDs.Contains(u.ID),
                    MallRepo.Update.Set("GroupID", objMallSubGroup.GroupID).Set("GroupName", objMallSubGroup.GroupName)
                        .Set("SubGroupID", objMallSubGroup.ID).Set("SubGroupName", objMallSubGroup.Name)
                        .Set("UpdateTime", DateTime.Now)
                        .Set("Updator", objMallSubGroup.Updator)
                        .Set("UpdatorID", objMallSubGroup.UpdatorID));

                await this.UpdateOneAsync(u => u.ID == objMallSubGroup.ID, objMallSubGroup);
                List<Entity.Mall> listModefiyProjectConfig = await mallRepo.GetListAsync(s => s.GroupID == objMallSubGroup.GroupID && s.Status != Status.Deleted,
                    includeFieldExp: p => new { p.ID, p.SubGroupID });
                long subGourpCount = await this.CountAsync(s => s.GroupID == objMallSubGroup.GroupID && s.Status != Status.Deleted);
                if (subGourpCount == 1)
                {
                    objprojectConfig.IsGroupMember = true;
                }
                else
                {
                    objprojectConfig.IsGroupMember = false;
                }

                objprojectConfig.IDList = listModefiyProjectConfig == null ? new List<long>() : listModefiyProjectConfig.Select(s => s.ID).ToList();
                await projectConfigRepo.UpdateOneAsync(u => u.ID == objprojectConfig.ID, objprojectConfig);

                await OtherUpdate(objprojectConfig.IDList, listRemoveMallid, objprojectConfig);
            }
            else
            {
                await this.InsertAsync(objMallSubGroup);
                //List<long> projectConfigMallIDsSave = objprojectConfig.IDList.Union(mallIDs).ToList();
                //objprojectConfig.IDList = projectConfigMallIDsSave;

                //await projectConfigRepo.UpdateOneAsync(u => u.ID == objprojectConfig.ID, objprojectConfig);

                await mallRepo.UpdateManyAsync(u => mallIDs.Contains(u.ID),
                    MallRepo.Update.Set("GroupID", objMallSubGroup.GroupID).Set("GroupName", objMallSubGroup.GroupName)
                        .Set("SubGroupID", objMallSubGroup.ID).Set("SubGroupName", objMallSubGroup.Name)
                        .Set("UpdateTime", DateTime.Now)
                        .Set("Updator", objMallSubGroup.Updator)
                        .Set("UpdatorID", objMallSubGroup.UpdatorID));

                await this.UpdateOneAsync(u => u.ID == objMallSubGroup.ID, objMallSubGroup);
                List<Entity.Mall> listModefiyProjectConfig = await mallRepo.GetListAsync(s => s.GroupID == objMallSubGroup.GroupID && s.Status != Status.Deleted,
                    includeFieldExp: p => new { p.ID, p.SubGroupID });
                long subGourpCount = await this.CountAsync(s => s.GroupID == objMallSubGroup.GroupID && s.Status != Status.Deleted);
                if (subGourpCount == 1)
                {
                    objprojectConfig.IsGroupMember = true;
                }
                else
                {
                    objprojectConfig.IsGroupMember = false;
                }
                objprojectConfig.IDList = listModefiyProjectConfig == null ? new List<long>() : listModefiyProjectConfig.Select(s => s.ID).ToList();
                await projectConfigRepo.UpdateOneAsync(u => u.ID == objprojectConfig.ID, objprojectConfig);


                await OtherUpdate(objprojectConfig.IDList, new List<long>(), objprojectConfig);
            }
        }

        public async Task LogDelete(long mallSubGroupId, string Updator, long UpdatorID)
        {
            var obj = await this.GetAsync(g => g.ID == mallSubGroupId);
            if (obj != null)
            {
                List<Entity.Mall> updateBeforeMalls = await mallRepo.GetListAsync(s => s.SubGroupID == mallSubGroupId && s.Status != Status.Deleted);
                List<long> mallIDs = updateBeforeMalls?.Select(s => s.ID).ToList();
                if (mallIDs?.Count > 0)
                {
                    await mallRepo.UpdateManyAsync(u => mallIDs.Contains(u.ID),
                        MallRepo.Update.Set("GroupID", 0).Set("GroupName", "")
                            .Set("SubGroupID", 0).Set("SubGroupName", "")
                            .Set("UpdateTime", DateTime.Now)
                            .Set("Updator", obj.Updator)
                            .Set("UpdatorID", obj.UpdatorID));


                    //List<long> listNoDeleteMallID = objprojectConfig.IDList.Where(w => !mallIDs.Contains(w)).ToList();
                    //objprojectConfig.IDList = listNoDeleteMallID;
                    //await projectConfigRepo.UpdateOneAsync(u => u.ID == objprojectConfig.ID, objprojectConfig);
                }

                obj.UpdateTime = DateTime.Now;
                obj.Updator = Updator;
                obj.UpdatorID = UpdatorID;
                obj.Status = Status.Deleted;

                await this.UpdateOneAsync(u => u.ID == obj.ID, obj);

                var objprojectConfig = await projectConfigRepo.GetAsync(g => g.ID == obj.ProjectConfigID && g.Status != Status.Deleted);
                if (objprojectConfig != null)
                {
                    List<Entity.Mall> listModefiyProjectConfig = await mallRepo.GetListAsync(s => s.GroupID == obj.GroupID && s.Status != Status.Deleted,
                        includeFieldExp: p => new { p.ID, p.SubGroupID });
                    long subGourpCount = await this.CountAsync(s => s.GroupID == obj.GroupID && s.Status != Status.Deleted);
                    if (subGourpCount == 1)
                    {
                        objprojectConfig.IsGroupMember = true;
                    }
                    else
                    {
                        objprojectConfig.IsGroupMember = false;
                    }
                    objprojectConfig.IDList = listModefiyProjectConfig == null ? new List<long>() : listModefiyProjectConfig.Select(s => s.ID).ToList();
                    await projectConfigRepo.UpdateOneAsync(u => u.ID == objprojectConfig.ID, objprojectConfig);

                    await OtherUpdate(objprojectConfig.IDList, mallIDs, objprojectConfig);
                }
            }

        }

        private async Task OtherUpdate(List<long> dlist, List<long> removeMallList, ProjectConfig objProjectConfig)
        {
            if (dlist.Count > 1)//集团商场
            {
                await mallConfigRepo.UpdateManyAsync(x => dlist.Contains(x.MallID), t => t.Set(x => x.IsGroup, true));
                await mallCardSettingRepo.UpdateManyAsync(x => dlist.Contains(x.MallID), t => t.Set(x => x.IsWXCreatUser, false));

                if (removeMallList?.Count > 0)
                {
                    await mallConfigRepo.UpdateManyAsync(x => removeMallList.Contains(x.MallID), t => t.Set(x => x.IsGroup, false));
                    //await mallCardSettingRepo.UpdateManyAsync(x => unrepeatlist.Contains(x.MallID), t => t.Set(x => x.IsWXCreatUser, true));
                    for (int i = 0; i < removeMallList.Count; i++) //删除移除的mallid的projectid
                    {
                        long mid = removeMallList[i];
                        await Mc.Common.Cache.CommonCache.Instance.DeleteAsync(mid, Common.Cache.CommonCache.CommonCacheEnum.ProjectID);
                    }

                }

                for (int i = 0; i < dlist.Count; i++)
                {
                    long mid = dlist[i];
                    //缓存配置到cache
                    List<StackExchange.Redis.HashEntry> hashFields = new List<StackExchange.Redis.HashEntry>();
                    hashFields.Add(new StackExchange.Redis.HashEntry(nameof(CacheEntity.UserCenterConfig_CE.IsWXCreatUser), false));
                    await Mc.ClientUser.Cache.UserCenterConfigCache.Instance.SetUserCenterConfig(mid, hashFields);

                    await Mc.Common.Cache.CommonCache.Instance.SetAsync(mid, Common.Cache.CommonCache.CommonCacheEnum.ProjectID, objProjectConfig.ID.ToString());

                }
            }
            else//非集团商场
            {
                List<long> templist = new List<long>();
                if (removeMallList?.Count > 0)
                {
                    templist.AddRange(removeMallList);
                    for (int i = 0; i < removeMallList.Count; i++)
                    {
                        long mid = removeMallList[i];
                        await Mc.Common.Cache.CommonCache.Instance.DeleteAsync(mid, Common.Cache.CommonCache.CommonCacheEnum.ProjectID);
                    }
                }
                if (dlist != null && dlist.Count == 1)
                {
                    templist.Add(dlist[0]);
                    await Mc.Common.Cache.CommonCache.Instance.SetAsync(dlist[0], Common.Cache.CommonCache.CommonCacheEnum.ProjectID, objProjectConfig.ID.ToString());
                }
                templist = templist.Distinct().ToList();
                await mallConfigRepo.UpdateManyAsync(x => templist.Contains(x.MallID), t => t.Set(x => x.IsGroup, false));
            }

            var cacheStr = string.Join(",", objProjectConfig.IDList);
            await Mc.Common.Cache.CommonCache.Instance.SetAsync(objProjectConfig.ID, Common.Cache.CommonCache.CommonCacheEnum.GetMidListByProjectConfig, cacheStr);

        }

        public async Task<List<MallSubGroup>> GetListByGroupAsync(long groupId, List<long> subgroupIds)
        {
            var filter = Filter.Eq(x => x.GroupID, groupId);
            filter = filter & Filter.Eq(x => x.Status, Status.Normal);
            if (subgroupIds != null && subgroupIds.Count > 0)
            {
                filter = filter & Filter.In(x => x.ID, subgroupIds);
            }
            return await GetListAsync(filter);
        }
    }
}