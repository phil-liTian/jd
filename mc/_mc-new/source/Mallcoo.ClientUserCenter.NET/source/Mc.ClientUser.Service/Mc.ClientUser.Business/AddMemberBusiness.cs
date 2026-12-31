using Mc.ClientUser.Entity.CRMSync;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.Lottery.Enum;

namespace Mc.ClientUser.Business
{
    public class AddMemberBusiness
    {
        private static AddMemberRepo addMemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AddMemberRepo>();
            }
        }
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        public static async Task<AddMember> GetAddMember(long mallID, long uid, string mobile)
        {
            AddMember addmember = null;

            if (mallID != 0 && uid != 0)
            {
                //var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID));
                var mallobj = await mallRepo.GetAsync(g => g.ID == mallID && g.Status == Mall.Enum.Status.Normal);
                if (mallobj != null)
                {
                    var malllist = await mallRepo.GetListAsync(g => g.SubGroupID == mallobj.SubGroupID && g.Status == Mall.Enum.Status.Normal, includeFieldExp: p => new { p.ID });
                  
                    //if (projectconfig != null && projectconfig.IsGroupMember)
                    if (malllist.Count > 1)
                    {
                        List<long> listMallIdList = malllist.Select(s => s.ID).ToList();
                        //addmember = await addMemberRepo.GetAsync(t => (t.UID == uid) && t.ProjectType == projectconfig.ID && t.MallCardID == 0 && t.Status == Mall.Enum.Status.Normal);
                        addmember = await addMemberRepo.GetAsync(t => (t.UID == uid) && listMallIdList.Contains(t.MallID) && t.MallCardID == 0 && t.Status == Mall.Enum.Status.Normal);
                    }
                    else
                    {
                        addmember = await addMemberRepo.GetAsync(t => (t.UID == uid) && t.MallCardID == mallID && t.MallCardID == 0 && t.Status == Mall.Enum.Status.Normal);
                    }
                }
               

                
            }
            else if (mallID != 0 && string.IsNullOrEmpty(mobile))
            {
                //var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID));
                var mallobj = await mallRepo.GetAsync(g => g.ID == mallID && g.Status == Mall.Enum.Status.Normal);
                if (mallobj != null)
                {
                    var malllist = await mallRepo.GetListAsync(g => g.SubGroupID == mallobj.SubGroupID && g.Status == Mall.Enum.Status.Normal, includeFieldExp: p => new { p.ID });
                    
                    // if (projectconfig != null && projectconfig.IsGroupMember)
                    if (malllist.Count > 1)
                    {
                        List<long> listMallIdList = malllist.Select(s => s.ID).ToList();
                        //addmember = await addMemberRepo.GetAsync(t => (t.Mobile == mobile) && t.ProjectType == projectconfig.ID && t.MallCardID == 0 && t.Status == Mall.Enum.Status.Normal);
                        addmember = await addMemberRepo.GetAsync(t => (t.Mobile == mobile) && listMallIdList.Contains(t.MallID) && t.MallCardID == 0 && t.Status == Mall.Enum.Status.Normal);
                    }
                    else
                    {
                        addmember = await addMemberRepo.GetAsync(t => (t.Mobile == mobile) && t.MallID == mallID && t.MallCardID == 0 && t.Status == Mall.Enum.Status.Normal);
                    }
                }

                
            }
            return addmember;
        }
        public static async Task AddMember(AddMember addmember)
        {
            if (addmember != null)
            {
                await addMemberRepo.InsertAsync(addmember, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
            }
        }

        public static async Task<AddMember> GetAddMemberForReCreateCard(long mallID, long uid)
        {
            AddMember addmember = null;

            if (mallID != 0 && uid != 0)
            {
                //var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID));

                var mallobj = await mallRepo.GetAsync(g => g.ID == mallID && g.Status == Mall.Enum.Status.Normal);
                if (mallobj != null)
                {
                    var malllist = await mallRepo.GetListAsync(g => g.SubGroupID == mallobj.SubGroupID && g.Status == Mall.Enum.Status.Normal, includeFieldExp: p => new {p.ID});
                   
                    //if (projectconfig != null && projectconfig.IsGroupMember)
                    if(malllist.Count>1)
                    {
                        List<long> listMallIdList = malllist.Select(s => s.ID).ToList();
                        //addmember = await addMemberRepo.GetAsync(t => t.ProjectType == projectconfig.ID && t.UID == uid && t.Status == Mall.Enum.Status.Normal && t.SyncState == SyncState.Fail && t.LockSate == 1);
                        addmember = await addMemberRepo.GetAsync(t => listMallIdList.Contains(t.MallID) && t.UID == uid && t.Status == Mall.Enum.Status.Normal && t.SyncState == SyncState.Fail && t.LockSate == 1);
                    }
                    else
                    {
                        addmember = await addMemberRepo.GetAsync(t => t.MallID == mallID && t.UID == uid && t.Status == Mall.Enum.Status.Normal && t.SyncState == SyncState.Fail && t.LockSate == 1);
                    }
                }
            }

            return addmember;
        }
        public static async Task GetAddMemberForReCreateCardUpdate(long mallID, long uid, AddMember addmember)
        {
            if (mallID != 0 && uid != 0)
            {
                //var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID));
                var mallobj = await mallRepo.GetAsync(g => g.ID == mallID && g.Status == Mall.Enum.Status.Normal);
                if (mallobj != null)
                {
                    var malllist = await mallRepo.GetListAsync(g => g.SubGroupID == mallobj.SubGroupID && g.Status == Mall.Enum.Status.Normal, includeFieldExp: p => new { p.ID });
                 
                    //if (projectconfig != null && projectconfig.IsGroupMember)
                    if (malllist.Count > 1)
                    {
                        List<long> listMallIdList = malllist.Select(s => s.ID).ToList();
                        //await addMemberRepo.FindOneAndUpdateAsync(t => t.ProjectType == projectconfig.ID && t.UID == uid && t.Status == Mall.Enum.Status.Normal && t.SyncState == SyncState.Fail && t.LockSate == 1, addmember);
                        await addMemberRepo.FindOneAndUpdateAsync(t => listMallIdList.Contains(t.MallID) && t.UID == uid && t.Status == Mall.Enum.Status.Normal && t.SyncState == SyncState.Fail && t.LockSate == 1, addmember);
                    }
                    else
                    {
                        await addMemberRepo.FindOneAndUpdateAsync(t => t.MallID == mallID && t.UID == uid && t.Status == Mall.Enum.Status.Normal && t.SyncState == SyncState.Fail && t.LockSate == 1, addmember);
                    }
                }

                
            }
        }
        public static async Task<AddMember> GetAddMemberForReCreateCardUpdate(long mallID, long uid, UpdateDefinition<AddMember> update)
        {
            AddMember addmember = null;
            if (mallID != 0 && uid != 0)
            {
                // var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID));

                var mallobj = await mallRepo.GetAsync(g => g.ID == mallID && g.Status == Mall.Enum.Status.Normal);
                if (mallobj != null)
                {
                    var malllist = await mallRepo.GetListAsync(g => g.SubGroupID == mallobj.SubGroupID && g.Status == Mall.Enum.Status.Normal, includeFieldExp: p => new {p.ID});
                    //if (projectconfig != null && projectconfig.IsGroupMember)
                    if (malllist.Count > 1)
                    {
                        List<long> listMallIdList = malllist.Select(s => s.ID).ToList();
                        //addmember = await addMemberRepo.FindOneAndUpdateAsync(t => t.ProjectType == projectconfig.ID && t.UID == uid && t.Status == Mall.Enum.Status.Normal && t.SyncState == SyncState.Fail && t.LockSate == 1, update: update, isUpsert: false);
                        addmember = await addMemberRepo.FindOneAndUpdateAsync(t => listMallIdList.Contains(t.MallID) && t.UID == uid && t.Status == Mall.Enum.Status.Normal && t.SyncState == SyncState.Fail && t.LockSate == 1, update: update, isUpsert: false);
                    }
                    else
                    {
                        addmember = await addMemberRepo.FindOneAndUpdateAsync(t => t.MallID == mallID && t.UID == uid && t.Status == Mall.Enum.Status.Normal && t.SyncState == SyncState.Fail && t.LockSate == 1, update: update, isUpsert: false);
                    }
                }
            }
            return addmember;
        }
    }
}
