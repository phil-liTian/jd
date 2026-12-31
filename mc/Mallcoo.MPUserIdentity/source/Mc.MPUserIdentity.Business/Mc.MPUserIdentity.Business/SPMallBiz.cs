using Mc.Mall.Entity;
using Mc.Mall.SharedRepository;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Business
{
    /// <summary>
    /// 读取库下面的数据
    /// </summary>
    public class SPMallBiz
    {
        /// <summary>
        /// 商场仓储
        /// </summary>
        MallRepo mallRep
        {
            get { return RepositoryContainer.Resolve<MallRepo>(); }
        }

        /// <summary>
        /// 商户仓储
        /// </summary>
        ShopRepo shopRep
        {
            get { return RepositoryContainer.Resolve<ShopRepo>(); }
        }

        /// <summary>
        /// 城市仓储
        /// </summary>
        RegionRepo regionRep
        {
            get { return RepositoryContainer.Resolve<RegionRepo>(); }
        }

        /// <summary>
        /// 集团仓储
        /// </summary>
        MallGroupRepo mallGroupRep
        {
            get { return RepositoryContainer.Resolve<MallGroupRepo>(); }
        }
        /// <summary>
        /// 子集团仓储
        /// </summary>
        MallSubGroupRepo mallSubGroupRep
        {
            get { return RepositoryContainer.Resolve<MallSubGroupRepo>(); }
        }


        /// <summary>
        /// 查找商场
        /// </summary>
        /// <param name="city"></param>
        /// <param name="name"></param>
        /// <param name="pageindex"></param>
        /// <param name="pagesize"></param>
        /// <returns></returns>
        public List<Mc.Mall.GeneralEntity.Mall> GetMallList(string city, string name, int pageindex = 1, int pagesize = 10)
        {
            return mallRep.GetList(city: city, name: name, pageIndex: pageindex, pageSize: pagesize);
        }
        /// <summary>
        /// 根据集团查找所有商场
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="mallIdList"></param>
        /// <returns></returns>
        public List<Mall.GeneralEntity.Mall> GetMallItem(long groupId, List<long> mallIdList = null)
        {
            return mallRep.GetMallItem(groupId, mallIdList);
        }

        /// <summary>
        /// 根据ID查询商场
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Mc.Mall.GeneralEntity.Mall GetMallByID(long id)
        {
            return mallRep.Get(id);
        }

        /// <summary>
        /// 根据ID集合查询查找商场
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public List<Mc.Mall.GeneralEntity.Mall> GetMallListByIDList(List<long> idList)
        {
            return mallRep.GetListByIds(idList);
        }

        /// <summary>
        /// 根据ID集合查询查找商场[包含冻结]
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public List<Mc.Mall.GeneralEntity.Mall> GetAllMallListByIDList(List<long> idList)
        {
            return mallRep.GetMallListByIds(idList);
        }

        /// <summary>
        /// 根据商场id查找集团
        /// </summary>
        /// <param name="mallIDList"></param>
        /// <returns></returns>
        public List<MallGroup> GetGroupListByMallIDList(List<long> mallIDList)
        {
            if (mallIDList == null || mallIDList.Count == 0)
            {
                return new List<MallGroup>();
            }
            var mallList = mallRep.GetMallListByIds(mallIDList);
            var groupIds = mallList.Where(x => x.GroupID.HasValue).Select(x => x.GroupID.Value).ToList();
            var groupList = mallGroupRep.GetListByIds(groupIds);
            return groupList;
        }

        /// <summary>
        /// 根据ID查找集团
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public List<Mc.Mall.Entity.MallGroup> GetMallGroupListByIDList(List<long> idList)
        {
            return mallGroupRep.GetListByIds(idList);
        }


        /// <summary>
        /// 根据IDList与商场名称查询
        /// </summary>
        /// <param name="idList">ID集合</param>
        /// <param name="name">商场名称</param>
        /// <param name="limit">查询记录数量</param>
        /// <returns></returns>
        public List<Mc.Mall.GeneralEntity.Mall> GetListByNameAIDList(List<long> idList, string name, int limit = 10)
        {
            return mallRep.GetListByNameAIDList(idList: idList, name: name, limit: limit);
        }

        /// <summary>
        /// 查找商户
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <param name="city"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public List<Mall.GeneralEntity.Shop> GetShopList(long mallId, string name, int limit = 10)
        {
            return shopRep.GetSuggestList(mallId: mallId, name: name, pageSize: limit);
        }

        /// <summary>
        /// 根据ID查询查询商户
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public List<Mall.GeneralEntity.Shop> GetShopListByIDList(List<long> idList)
        {
            return shopRep.GetListByIds(idList);
        }

        /// <summary>
        /// 根据ID查询商户
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Mall.GeneralEntity.Shop GetShopByID(long id)
        {
            return shopRep.Get(id);
        }

        /// <summary>
        /// 获取已开发城市
        /// </summary>
        /// <returns></returns>
        public List<Mall.GeneralEntity.Region> GetRegionList()
        {
            return regionRep.GetRegionList();
        }

        #region 集团子集团业务
        /// <summary>
        /// 查询集团
        /// </summary>
        /// <returns></returns>
        public MallGroup GetGroupByID(long groupID)
        {
            return mallGroupRep.Get(groupID);
        }
        /// <summary>
        /// 查询集团
        /// </summary>
        /// <param name="groupIDList">用户所属集团ID集合</param>
        /// <returns></returns>
        public List<Mall.Entity.MallGroup> GetGroup(List<long> groupIDList)
        {
            var list = new List<Mall.Entity.MallGroup>();
            if (groupIDList == null || groupIDList.Count == 0)
            {
                return list;
            }
            list = mallGroupRep.GetGroup(groupIDList);
            return list;
        }

        /// <summary>
        /// 查询用户管理集团列表
        /// </summary>
        /// <param name="groupIDList">用户管理集团列表</param>
        /// <returns></returns>
        public List<Mall.Entity.MallGroup> GetGroupByCmsUser(List<long> groupIDList)
        {
            return mallGroupRep.GetGroupByCmsUser(groupIDList);
        }

        /// <summary>
        /// 查询子集团
        /// </summary>
        /// <param name="subGroupIDList">子集团ID</param>
        /// <param name="groupIDList">集团ID</param>
        /// <returns></returns>
        public List<Mall.Entity.MallSubGroup> GetSubGroup(List<long> subGroupIDList = null, List<long> groupIDList = null)
        {
            var list = new List<Mall.Entity.MallSubGroup>();
            list = mallSubGroupRep.GetSubGroup(subGroupIDList, groupIDList);
            return list;
        }
        /// <summary>
        /// 查询商场
        /// </summary>
        /// <param name="mallIds">商场ID</param>  
        /// <param name="subGroupIds">子集团ID</param>
        /// <param name="groupIds">集团ID</param>
        /// <returns></returns>
        public List<Mall.GeneralEntity.Mall> GetMall(List<long> mallIds, List<long?> subGroupIds)
        {
            var list = new List<Mall.GeneralEntity.Mall>();
            list = mallRep.GetMallWithGroup(mallIds, subGroupIds);
            return list;
        }
        /// <summary>
        /// 查询用户管理商场列表
        /// </summary>
        /// <param name="mallIds">商场ID</param>  
        /// <returns></returns>
        public List<Mall.GeneralEntity.Mall> GetMallByCmsUser(List<long> mallIds)
        {
            return mallRep.GetMallByCmsUser(mallIds);
        }
        /// <summary>
        /// 根据商场ID集合查询商场集团子集团数据
        /// </summary>
        /// <param name="mallIDList"></param>
        /// <returns></returns>
        public List<MallGroupLevelModel> GetMallGroupLevel(List<long> mallIDList)
        {
            var list = new List<MallGroupLevelModel>();
            if (mallIDList == null || mallIDList.Count == 0)
            {
                return list;
            }

            var mallList = mallRep.GetMallWithGroup(mallIDList);

            if (mallList == null || mallList.Count == 0)
            {
                return list;
            }
            var groups = mallList.Select(x => new MallGroupLevelModel { ID = x.GroupID, Name = x.GroupName, PID = 0, Level = 1 }).Distinct(x => x.ID).ToList();
            if (groups != null && groups.Count > 0)
            {
                list.AddRange(groups);
            }
            var subGroups = mallList.Select(x => new MallGroupLevelModel { ID = x.SubGroupID, Name = x.SubGroupName, PID = x.GroupID, Level = 2 }).Distinct(x => x.ID).ToList();
            if (subGroups != null && subGroups.Count > 0)
            {
                list.AddRange(subGroups);
            }
            var malls = mallList.Select(x => new MallGroupLevelModel { ID = x.ID, Name = x.Name, PID = x.SubGroupID, Level = 3 }).ToList();
            if (malls != null && malls.Count > 0)
            {
                list.AddRange(malls);
            }
            return list;
        }
        #endregion

        /// <summary>
        /// 查询集团商场列表
        /// </summary>
        /// <param name="name"></param>
        /// <param name="pageindex"></param>
        /// <param name="pagesize"></param>
        /// <returns></returns>
        public List<Mc.Mall.Entity.MallGroup> GetMallGroupList(string name, int pageindex = 1, int pagesize = 10)
        {
            return mallGroupRep.GetList(name: name, pageIndex: pageindex, pageSize: pagesize);
        }
    }
}
