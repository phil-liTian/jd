using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using Mc.OpenPlatform.MP.Code;
using Mc.OpenPlatform.MP.ContractModel;
using Mc.OpenPlatform.MP.ContractModel.DTO.Basic;
using Mc.OpenPlatform.MP.Repository;
using Mc.OpenPlatform.MP.Repository.Basic;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Service.Basic
{
    /// <summary>
    /// 角色操作
    /// </summary>
    public class OpenRoleService
    {
        #region 初始化

        /// <summary>
        /// 角色表--异步仓储
        /// </summary>
        private OpenRoleRepositoryAsync opRoleAsync
        {
            get { return RepositoryContainer.Resolve<OpenRoleRepositoryAsync>(); }
        }

        /// <summary>
        /// 角色权限对应关系表--异步仓储
        /// </summary>
        private RoleRightRelationRepositoryAsync roleRightAsync
        {
            get { return RepositoryContainer.Resolve<RoleRightRelationRepositoryAsync>(); }
        }

        /// <summary>
        /// 基础角色权限对应关系表--异步仓储
        /// </summary>
        private BaseAppTypeOpenRoleRepositoryAsync baseApptypeAsync
        {
            get { return RepositoryContainer.Resolve<BaseAppTypeOpenRoleRepositoryAsync>(); }
        }


        /// <summary>
        /// 权限表--异步仓储
        /// </summary>
        private AuthorityRepositoryAsync aRepAsync
        {
            get { return RepositoryContainer.Resolve<AuthorityRepositoryAsync>(); }
        }

        /// <summary>
        /// 权限分类--异步仓储
        /// </summary>
        private AuthorityClassifyRepositoryAsync acRepAsync
        {
            get { return RepositoryContainer.Resolve<AuthorityClassifyRepositoryAsync>(); }
        }

        /// <summary>
        /// 开发者与角色对应关系
        /// </summary>
        private DeveloperRoleRepositoryAsync devRoleRepAsync
        {
            get { return RepositoryContainer.Resolve<DeveloperRoleRepositoryAsync>(); }
        }

        /// <summary>
        /// 后台日志记录-异步仓储
        /// </summary>
        private MPOperatingLogRepositoryAsync mplogRepAsync
        {
            get { return RepositoryContainer.Resolve<MPOperatingLogRepositoryAsync>(); }
        }

        #endregion

        #region 新增角色
        /// <summary>
        /// 新增角色
        /// </summary>
        /// <param name="entity">角色实体</param>
        /// <returns></returns>
        public async Task<MPResponse<bool>> OPRoleAdd(AddRoleParam param)
        {
            var result = new MPResponse<bool>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();

            #region 数据判断
            if (string.IsNullOrEmpty(param.RoleName))
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }
            if (param.AuthorityIDList == null || param.AuthorityIDList.Count <= 0)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }
            #endregion

            #region 判断名称是否重复
            var isExists = await opRoleAsync.IsExists(id: 0,roleName:param.RoleName);
            if (isExists)
            {
                result.Code = MPCode.RoleNameExist;
                result.Message = result.Code.Description();
                return result;
            }
            #endregion

            #region 数据处理
            OpenRole entity = new OpenRole();
            entity.RoleName = param.RoleName;
            entity.RoleDesc = param.RoleDesc;
            //entity.AuthorityIDList = param.AuthorityIDList;
            entity.CreateID = param.CreateID;
            entity.CreateName = param.CreateName;
            entity.CreateTime = param.CreateTime;
            entity.LastUpdateTime = param.CreateTime;
            entity.LastUpdator = param.CreateName;
            entity.LastUpdatorID = param.CreateID;

            #endregion
            await opRoleAsync.OPRoleInsert(entity: entity);

            List<OpenRoleAuthority> relationList = new List<OpenRoleAuthority>();

            foreach (var item in param.AuthorityIDList)
            {
                OpenRoleAuthority relationModel = new OpenRoleAuthority();
                relationModel.AuthorityID = item;
                relationModel.RoleID = entity.ID;
                relationList.Add(relationModel);
            }

            if (relationList.Count > 0)
            {
                //新增对应关系
                await roleRightAsync.AddList(relationList);
            }

            if (entity.ID <= 0)
            {
                result.Data = false;
            }
            else
            {
                result.Data = true;
            }
            return result;
        }
        #endregion

        #region 修改角色
        /// <summary>
        /// 修改角色
        /// </summary>
        /// <param name="entity">角色实体</param>
        /// <returns></returns>
        public async Task<MPResponse<bool>> UpdateOpenRole(UpdateRoleParam param)
        {
            var result = new MPResponse<bool>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();

            #region 数据判断
            if (param.ID <= 0)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }
            if (string.IsNullOrEmpty(param.RoleName))
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }
            if (param.AuthorityIDList == null || param.AuthorityIDList.Count <= 0)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }
            #endregion

            #region 判断名称是否重复
            var isExists = await opRoleAsync.IsExists(id: param.ID, roleName: param.RoleName);
            if (isExists)
            {
                result.Code = MPCode.RoleNameExist;
                result.Message = result.Code.Description();
                return result;
            }
            #endregion

            var flag = await opRoleAsync.UpdateOpenRole(Id: param.ID, RoleName: param.RoleName, RoleDesc: param.RoleDesc, updateId: param.LastUpdatorID, updator: param.LastUpdator);

            #region 角色关联权限点
            List<OpenRoleAuthority> relationList = new List<OpenRoleAuthority>();
            foreach (var item in param.AuthorityIDList)
            {
                OpenRoleAuthority relationModel = new OpenRoleAuthority();
                relationModel.AuthorityID = item;
                relationModel.RoleID = param.ID;
                relationList.Add(relationModel);
            }

            //查询现有对应关系
            var contentBefore = await roleRightAsync.GetAllByRoleID(param.ID);
            //删除现有
            if (contentBefore != null && contentBefore.Count > 0)
            {
                await roleRightAsync.DeleteAll(RoleID: param.ID);
            }
            if (relationList.Count > 0)
            {
                //新增对应关系
                await roleRightAsync.AddList(relationList);
            }

            #region 增加日志
            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentBefore = contentBefore,
                ContentAfter = relationList,
                MallID = 0,
                OperatingID = param.LastUpdatorID,
                OperatingName = param.LastUpdator,
                OperatingTime = DateTime.Now,
                TableName = nameof(OpenRoleAuthority),
                Type = MPLogType.Update
            });
            #endregion 

            #endregion


            result.Data = flag;

            return result;
        }
        #endregion

        #region 查询角色

        /// <summary>
        /// 判断角色是否已经存在
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="roleName">角色名称</param>
        /// <returns></returns>
        public async Task<MPResponse<bool>> IsExists(long? id, string roleName)
        {
            var result = new MPResponse<bool>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();
            var isEx = await opRoleAsync.IsExists(id: id, roleName: roleName);
            if (isEx)
            {
                result.Code = MPCode.Error;
                result.Message = "角色名称已存在";
            }
            result.Data = isEx;
            return result;
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns></returns>
        public async Task<MPResponse<GetRoleModel>> GetByID(long id)
        {
            var result = new MPResponse<GetRoleModel>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();
            var roleModel = await opRoleAsync.GetByID(id: id);

            var rolerightReList = await roleRightAsync.GetAllByRoleID(RoleID: id);
            List<long> authoridList = new List<long>();
            if (rolerightReList != null && rolerightReList.Count > 0)
            {
                authoridList = rolerightReList.Select(o => o.AuthorityID).ToList();
            }

            #region 拼接返回值
            GetRoleModel returnModel = new GetRoleModel();
            if (roleModel != null)
            {
                returnModel.ID = id;
                returnModel.AuthorityIDList = authoridList;// roleModel.AuthorityIDList;
                returnModel.RoleDesc = roleModel.RoleDesc;
                returnModel.RoleName = roleModel.RoleName;
            }
            #endregion
            result.Data = returnModel;

            return result;
        }

        /// <summary>
        /// 通过ID删除
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="status">状态</param>
        /// <returns></returns>
        public async Task<MPResponse<bool>> FreezeById(long id, Mall.Enum.Status status)
        {
            var result = new MPResponse<bool>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();
            //查询在开发者与应用类型中是否存在该角色
            var devRoleList = await devRoleRepAsync.GetAllByRoleID(RoleID: id);
            //查询在基础类型管理中是否存在选择该角色
            var isExists = await baseApptypeAsync.GetByRoleId(roleId: id);
            if (devRoleList != null && devRoleList.Count > 0)
            {
                result.Code = MPCode.Fail;
                result.Message = "开发者已关联该角色,请先删除关联关系";
            }
            else if (isExists)
            {
                result.Code = MPCode.Fail;
                result.Message = "基础应用类型中已关联该角色,请先删除关联关系";
            }
            else
            {
                result.Data = await opRoleAsync.FreezeById(id: id, status: status);
            }
            return result;
        }

        /// <summary>
        /// 查询所有角色
        /// </summary>
        /// <param name="roleName">角色名称</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据多少</param>
        /// <returns></returns>
        public async Task<MPResponse<List<GetRoleModel>>> GetList(string roleName, int pageIndex = 1, int pageSize = 10)
        {
            var result = new MPResponse<List<GetRoleModel>>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();
            List<GetRoleModel> returnList = new List<GetRoleModel>();
            var listTuple = await opRoleAsync.GetList(roleName: roleName, pageIndex: pageIndex, pageSize: pageSize);
            var list = listTuple.Item1;
            #region 拼接返回值
            foreach (var item in list)
            {
                GetRoleModel entity = new GetRoleModel();
                entity.ID = item.ID;
                entity.RoleName = item.RoleName;
                entity.CreateName = item.CreateName;
                entity.RoleDesc = item.RoleDesc;
                entity.CreateTime = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                entity.LastUpdator = item.LastUpdator;
                entity.LastUpdateTime = item.LastUpdateTime.ToString("yyyy-MM-dd HH:mm:ss");
                entity.StatusDesc = item.State.Description();
                entity.Status = (int)item.State;
                entity.Rank = item.Rank;
                returnList.Add(entity);
            }
            result.Data = returnList;
            result.Count = listTuple.Item2;
            #endregion

            return result;
        }


        /// <summary>
        /// 获取有效角色列表
        /// </summary>
        /// <returns></returns>
        public async Task<MPResponse<List<GetSelRoleListModel>>> GetValidList()
        {
            var result = new MPResponse<List<GetSelRoleListModel>>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();
            List<GetSelRoleListModel> roleList = new List<GetSelRoleListModel>();
            var list = await opRoleAsync.GetValidList();
            #region 拼接返回值
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    GetSelRoleListModel entity = new GetSelRoleListModel();
                    entity.ID = item.ID;
                    entity.RoleName = item.RoleName; 
                    entity.RoleDesc = item.RoleDesc;

                    roleList.Add(entity);
                }
            }
            #endregion
            result.Data = roleList;
            return result;
        }


        /// <summary>
        /// 获取有效角色列表
        /// </summary>
        /// <returns></returns>
        public async Task<MPResponse<List<GetSelRoleListModel>>> GetValidList(long devId)
        {
            var result = new MPResponse<List<GetSelRoleListModel>>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();

            var devlist=await devRoleRepAsync.GetAllByDIID(DIID: devId);
            List<long> roleIdList = new List<long>();
            if(devlist!=null && devlist.Count > 0)
            {
                roleIdList = devlist.Select(o => o.RoleID).ToList();
            }

            List<GetSelRoleListModel> roleList = new List<GetSelRoleListModel>();
            var list = await opRoleAsync.GetListByRoleIDList(roleIdList: roleIdList);
            #region 拼接返回值
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    GetSelRoleListModel entity = new GetSelRoleListModel();
                    entity.ID = item.ID;
                    entity.RoleName = item.RoleName;
                    roleList.Add(entity);
                }
            }
            #endregion
            result.Data = roleList;
            return result;
        }

        #endregion

        #region 修改排序权重
        /// <summary>
        /// 修改角色
        /// </summary>
        /// <param name="entity">角色实体</param>
        /// <returns></returns>
        public async Task<MPResponse<bool>> UpdateRank(long id,int rank)
        {
            var result = new MPResponse<bool>();
            result.Code = MPCode.Success;
          
            var flag = await opRoleAsync.UpdateRank(id, rank);
            if (!flag) {
                result.Code = MPCode.Fail;
            }
            result.Message = result.Code.Description();

            return result;
        }
        #endregion

    }
}
