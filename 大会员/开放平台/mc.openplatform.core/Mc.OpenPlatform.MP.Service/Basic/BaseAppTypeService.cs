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
    /// 基础信息类型
    /// </summary>
    public class BaseAppTypeService
    {
        #region 初始化

        /// <summary>
        /// 应用类型表--异步仓储
        /// </summary>
        private BaseAppTypeRepositoryAsync appTypeAsync
        {
            get { return RepositoryContainer.Resolve<BaseAppTypeRepositoryAsync>(); }
        }

        /// <summary>
        /// 应用管理--异步仓储
        /// </summary>
        private AppRepositoryAsync appAsync
        {
            get { return RepositoryContainer.Resolve<AppRepositoryAsync>(); }
        }

        /// <summary>
        /// 应用类型角色对应表--异步仓储
        /// </summary>
        private BaseAppTypeOpenRoleRepositoryAsync appTypeOPRoleAsync
        {
            get { return RepositoryContainer.Resolve<BaseAppTypeOpenRoleRepositoryAsync>(); }
        }

        /// <summary>
        /// 后台日志记录-异步仓储
        /// </summary>
        private MPOperatingLogRepositoryAsync mplogRepAsync
        {
            get { return RepositoryContainer.Resolve<MPOperatingLogRepositoryAsync>(); }
        }

        #endregion 

        /// <summary>
        /// 新增应用类型
        /// </summary>
        /// <param name="entity">应用类型</param>
        /// <returns></returns>
        public async Task<MPResponse<bool>> BaseAppTypeInsert(AddAppTypeParam param)
        {
            var result = new MPResponse<bool>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();

            #region 数据判断
            if (string.IsNullOrEmpty(param.Name))
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }
            if (param.RoleIDList == null || param.RoleIDList.Count <= 0)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }
            #endregion

            #region 判断名称是否重复
            var isExists = await appTypeAsync.IsExists(id: 0,  name: param.Name);
            if (isExists)
            {
                result.Code = MPCode.APPTypeNameExist;
                result.Message = result.Code.Description();
                return result;
            }
            #endregion

            #region 数据处理            
            var entity = Mc.Util.ModelConverter.ConvertObject<AddAppTypeParam, BaseAppType>(param);
            entity.UpdateID = entity.CreateID;
            entity.UpdateName = entity.CreateName;
            entity.UpdateTime = entity.CreateTime = DateTime.Now;
            bool isAdd = await appTypeAsync.BaseAppTypeInsert(entity: entity);
            #endregion

            #region 新增 

            if (!isAdd)
            {
                result.Code = MPCode.Fail;
                result.Message = "新增失败";
                return result;
            }
            #region 拼接应用类型与角色对应关系数据
            //应用类型与角色对应关系表
            List<BaseAppTypeOpenRole> openRoleList = new List<BaseAppTypeOpenRole>();
            BaseAppTypeOpenRole appRole;
            foreach (var item in param.RoleIDList)
            {
                appRole = new BaseAppTypeOpenRole();
                appRole.AppTypeID = entity.ID;
                appRole.OpenRoleID = item;
                openRoleList.Add(appRole);
            }

            #endregion

            await appTypeOPRoleAsync.AddList(entityList: openRoleList);

            #region 新增日志
            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentAfter = entity,
                MallID = 0,
                OperatingID = param.CreateID,
                OperatingName = param.CreateName,
                OperatingTime = DateTime.Now,
                TableName = nameof(BaseAppType),
                Type = MPLogType.Add
            });

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentAfter = openRoleList,
                MallID = 0,
                OperatingID = param.CreateID,
                OperatingName = param.CreateName,
                OperatingTime = DateTime.Now,
                TableName = nameof(BaseAppTypeOpenRole),
                Type = MPLogType.Add
            });

            #endregion

            #endregion

            return result;
        }

        /// <summary>
        /// 修改应用类型
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse<bool>> UpdateBaseAppType(UpdateAppTypeParam param)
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
            if (string.IsNullOrEmpty(param.Name))
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }
            if (param.RoleIDList == null || param.RoleIDList.Count <= 0)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }
            #endregion

            #region 判断名称是否重复
            var isExists = await appTypeAsync.IsExists(id: param.ID, name: param.Name);
            if (isExists)
            {
                result.Code = MPCode.APPTypeNameExist;
                result.Message = result.Code.Description();
                return result;
            }
            #endregion

            var typeContentBefore = await appTypeAsync.GetAsync(id: param.ID);

            var entity=await appTypeAsync.BaseAppType_Up(Id: param.ID, name: param.Name, updator: param.UpdateName, updateID: param.UpdateID);

            #region 拼接数据
            //应用类型与角色对应关系表
            List<BaseAppTypeOpenRole> openRoleList = new List<BaseAppTypeOpenRole>();
            BaseAppTypeOpenRole appRole;
            foreach (var item in param.RoleIDList)
            {
                appRole = new BaseAppTypeOpenRole();
                appRole.AppTypeID = param.ID;
                appRole.OpenRoleID = item;
                openRoleList.Add(appRole);
            }
            //查询之前关联关系
            var contentBefore = await appTypeOPRoleAsync.GetAllByAppTypeID(appTypeID: param.ID);
            if (contentBefore != null && contentBefore.Count > 0)
            {
                await appTypeOPRoleAsync.DeleteAll(appTypeID: param.ID);
            }
            await appTypeOPRoleAsync.AddList(openRoleList);

            #endregion

            #region 新增日志

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentBefore= typeContentBefore,
                ContentAfter = entity,
                MallID = 0,
                OperatingID = param.UpdateID,
                OperatingName = param.UpdateName,
                OperatingTime = DateTime.Now,
                TableName = nameof(BaseAppType),
                Type = MPLogType.Update
            });

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentBefore = contentBefore,
                ContentAfter = openRoleList,
                MallID = 0,
                OperatingID = param.UpdateID,
                OperatingName = param.UpdateName,
                OperatingTime = DateTime.Now,
                TableName = nameof(BaseAppTypeOpenRole),
                Type = MPLogType.Update
            });
            #endregion

            return result;
        }


        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="Id">应用类型Id</param>
        /// <param name="status">状态</param>
        /// <param name="updator"></param>
        /// <param name="updateID"></param>
        /// <returns></returns>
        public async Task<MPResponse<bool>> AppType_UpStatus(long Id, Mc.Mall.Enum.Status status, string updator, long updateID)
        {
            var result = new MPResponse<bool>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();
            if (status == Mall.Enum.Status.Freezed)
            {
                var isExists = await appAsync.IsExistsByAppID(typeId: Id);
                if (isExists)
                {
                    result.Data = false;
                    result.Message = "应用管理已经关联该类型,请先删除关联关系";
                    return result;
                }
            }
            var contentBefore = await appTypeAsync.GetAsync(id: Id);
            var findEn = await appTypeAsync.AppType_UpStatus(Id: Id, status: status, updator: updator, updateID: updateID);
            bool isEditSuc = (findEn != null);

            #region 新增日志
            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentBefore = contentBefore,
                ContentAfter = findEn,
                MallID = 0,
                OperatingID = updateID,
                OperatingName = updator,
                OperatingTime = DateTime.Now,
                TableName = nameof(BaseAppType),
                Type = MPLogType.Update
            });
            #endregion

            result.Data = isEditSuc;

            return result;
        }
       
        /// <summary>
        /// 查询应用类型
        /// </summary>
        /// <param name="Id">应用类型Id</param>
        /// <returns></returns>
        public async Task<MPResponse<GetAppTypeListModel>> GetListById_Async(long Id)
        {
            var result = new MPResponse<GetAppTypeListModel>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();
            GetAppTypeListModel model = new GetAppTypeListModel();
            //应用类型
            var appTypeModel = await appTypeAsync.GetAsync(x => x.ID == Id);
            if (appTypeModel != null)
            {
                model.ID = appTypeModel.ID;
                model.Name = appTypeModel.Name;
            }
            //选择的应用类型角色
            var appRoleTypeList = await appTypeOPRoleAsync.GetAllByAppTypeID(appTypeID: Id);
            if (appRoleTypeList != null && appRoleTypeList.Count > 0)
            {
                model.RoleIDList = appRoleTypeList.Select(o => o.OpenRoleID).ToList();
            }
            result.Data = model;
            return result;
        }

        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="param">查询实体</param>
        /// <returns></returns>
        public async Task<MPResponse<List<GetAppTypeListModel>>> GetList_Async(GetAppTypeList_Param param)
        {
            var result = new MPResponse<List<GetAppTypeListModel>>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();

            var itemTurp = await appTypeAsync.GetList_Async(name: param.Name, status: param.Status, startTime: param.CreateTimeBegin, endTime: param.CreateTimeEnd, pageIndex: param.PageIndex, pageSize: param.PageSize);

            #region 拼接返回值
            List<GetAppTypeListModel> list = new List<GetAppTypeListModel>();
            if (itemTurp.Item2 > 0)
            {
                foreach (var item in itemTurp.Item1)
                {
                    GetAppTypeListModel entity = new GetAppTypeListModel();
                    entity.ID = item.ID;
                    entity.Name = item.Name;
                    entity.Status = (int)item.State;
                    entity.CreateName = item.CreateName;
                    entity.CreateTime = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    entity.LastUpdateTime = item.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    entity.LastUpdator = item.UpdateName;
                    list.Add(entity);
                }
            }
            result.Data = list;
            result.Count = itemTurp.Item2;
            #endregion 
            return result;
        }


    }
}
