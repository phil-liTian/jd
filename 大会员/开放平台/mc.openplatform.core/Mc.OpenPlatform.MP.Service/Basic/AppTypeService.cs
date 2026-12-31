using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.MP.ContractModel.DTO.Basic;
using Mc.OpenPlatform.MP.Repository;
using Mc.OpenPlatform.MP.Repository.Basic;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.OpenPlatform.MP.ContractModel;
using Mc.OpenPlatform.MP.Code;
using Mc.OpenPlatform.Enum;

namespace Mc.OpenPlatform.MP.Service.Basic
{
    /// <summary>
    /// 应用类型
    /// </summary>
    public class AppTypeService
    {
        #region 初始化

        /// <summary>
        /// 应用类型表--异步仓储
        /// </summary>
        private AppTypeRepositoryAsync appTypeAsync
        {
            get { return RepositoryContainer.Resolve<AppTypeRepositoryAsync>(); }
        }

        /// <summary>
        /// 应用管理--异步仓储
        /// </summary>
        private AppRepositoryAsync appAsync
        {
            get { return RepositoryContainer.Resolve<AppRepositoryAsync>(); }
        }


        /// <summary>
        /// 基础应用类型表--异步仓储
        /// </summary>
        private BaseAppTypeRepositoryAsync baseAppTypeAsync
        {
            get { return RepositoryContainer.Resolve<BaseAppTypeRepositoryAsync>(); }
        }

        /// <summary>
        /// 应用类型角色对应表--异步仓储
        /// </summary>
        private AppTypeOpenRoleRepositoryAsync appTypeOPRoleAsync
        {
            get { return RepositoryContainer.Resolve<AppTypeOpenRoleRepositoryAsync>(); }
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
        public async Task<MPResponse<bool>> AppTypeInsert(AddAppTypeParam param)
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
            if (param.DeveloperInfoID <= 0)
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
            var isExists=await appTypeAsync.IsExists(Id: 0, devID: param.DeveloperInfoID, name: param.Name);
            if (isExists)
            {
                result.Code = MPCode.APPTypeNameExist;
                result.Message = result.Code.Description();
                return result;
            }
            #endregion

            #region 数据处理            
            var entity = Mc.Util.ModelConverter.ConvertObject<AddAppTypeParam, AppType>(param);
            entity.UpdateID = entity.CreateID;
            entity.UpdateName = entity.CreateName;
            entity.UpdateTime = entity.CreateTime = DateTime.Now;
            bool isAdd= await appTypeAsync.AppTypeInsert(entity: entity);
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
            List<AppTypeOpenRole> openRoleList = new List<AppTypeOpenRole>();
            AppTypeOpenRole appRole;
            foreach (var item in param.RoleIDList)
            {
                appRole = new AppTypeOpenRole();
                appRole.AppTypeID = entity.ID;
                appRole.DeveloperInfoID = param.DeveloperInfoID;
                appRole.OpenRoleID = item;
                openRoleList.Add(appRole);
            }

            #endregion

            await appTypeOPRoleAsync.AddList(entityList: openRoleList);

            #region 新增日志

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentAfter = openRoleList,
                MallID = 0,
                OperatingID = param.CreateID,
                OperatingName = param.CreateName,
                OperatingTime = DateTime.Now,
                TableName = nameof(AppTypeOpenRole),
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
        public async Task<MPResponse<bool>> UpdateAppType(UpdateAppTypeParam param)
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
            if (param.DeveloperInfoID <= 0)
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
            var isExists = await appTypeAsync.IsExists(Id: param.ID, devID: param.DeveloperInfoID, name: param.Name);
            if (isExists)
            {
                result.Code = MPCode.APPTypeNameExist;
                result.Message = result.Code.Description();
                return result;
            }
            #endregion

            await appTypeAsync.AppType_Up(Id: param.ID, name: param.Name, updator: param.UpdateName, updateID: param.UpdateID);

            #region 拼接数据
            //应用类型与角色对应关系表
            List<AppTypeOpenRole> openRoleList = new List<AppTypeOpenRole>();
            AppTypeOpenRole appRole;
            foreach (var item in param.RoleIDList)
            {
                appRole = new AppTypeOpenRole();
                appRole.AppTypeID = param.ID;
                appRole.DeveloperInfoID = param.DeveloperInfoID;
                appRole.OpenRoleID = item;
                openRoleList.Add(appRole);
            }
            //查询之前关联关系
            var contentBefore = await appTypeOPRoleAsync.GetAllByAppTypeID(appTypeID: param.ID);
            if(contentBefore!=null && contentBefore.Count > 0)
            {
                await appTypeOPRoleAsync.DeleteAll(appTypeID: param.ID);
            }
            await appTypeOPRoleAsync.AddList(openRoleList);

            #endregion

            #region 新增日志
            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentBefore = contentBefore,
                ContentAfter = openRoleList,
                MallID = 0,
                OperatingID = param.UpdateID,
                OperatingName = param.UpdateName,
                OperatingTime = DateTime.Now,
                TableName = nameof(AppTypeOpenRole),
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
        public async Task<MPResponse<bool>> ModifyStatus(long Id,long devId, Mc.Mall.Enum.Status status, string updator, long updateID)
        {
            var result = new MPResponse<bool>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();
            if(status== Mall.Enum.Status.Freezed)
            {
                var isExists = await appAsync.IsExistsByDevID(devId: devId, typeId: Id);
                if (isExists)
                {
                    result.Data = false;
                    result.Message = "应用管理已经关联该类型,请先删除关联关系";
                    return result;
                }
            }
            result.Data=await appTypeAsync.AppType_UpStatus(Id: Id, status: status, updator: updator, updateID: updateID);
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

            var itemTurp = await appTypeAsync.GetList_Async(name: param.Name, devId: param.DeveloperInfoID, status: param.Status, startTime: param.CreateTimeBegin, endTime: param.CreateTimeEnd, pageIndex: param.PageIndex, pageSize: param.PageSize);

            #region 拼接返回值
            List<GetAppTypeListModel> list = new List<GetAppTypeListModel>();
            if(itemTurp.Item2>0)
            {
                foreach(var item in itemTurp.Item1)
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
            var appTypeModel= await appTypeAsync.GetAsync(x => x.ID == Id);
            if (appTypeModel != null)
            {
                model.ID = appTypeModel.ID;
                model.Name = appTypeModel.Name;
            }
            //选择的应用类型角色
            var appRoleTypeList = await appTypeOPRoleAsync.GetAllByAppTypeID(appTypeID: Id);
            if(appRoleTypeList!=null && appRoleTypeList.Count>0)
            {
                model.RoleIDList = appRoleTypeList.Select(o => o.OpenRoleID).ToList();
            }

            result.Data = model;

            return result;
        }

        /// <summary>
        /// 获取应用下有效的应用类型
        /// </summary>
        /// <param name="devId"></param>
        /// <returns></returns>
        public async Task<MPResponse<List<GetNomalApppTypeListModel>>> GetListByDevId_Async(long devId)
        {
            var result = new MPResponse<List<GetNomalApppTypeListModel>>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();
            List<GetNomalApppTypeListModel> list = new List<GetNomalApppTypeListModel>();
            var appTypeList = await appTypeAsync.GetListAsync(x => x.DeveloperInfoID == devId && x.State== Mall.Enum.Status.Normal);
            if(appTypeList!=null && appTypeList.Count>0)
            {
                GetNomalApppTypeListModel appType;
                foreach (var item in appTypeList)
                {
                    appType = new GetNomalApppTypeListModel();
                    appType.ID = item.ID;
                    appType.Name = item.Name;
                    appType.IsBaseType = false;
                    list.Add(appType);
                }
            }

            var baseAppTypeList = await baseAppTypeAsync.GetList_Async();
            if(baseAppTypeList!=null && baseAppTypeList.Count > 0)
            {
                GetNomalApppTypeListModel appType;
                foreach (var item in baseAppTypeList)
                {
                    appType = new GetNomalApppTypeListModel();
                    appType.ID = item.ID;
                    appType.Name = "[基础]" + item.Name;
                    appType.IsBaseType = true;
                    list.Add(appType);
                }
            }


            result.Data = list;

            return result;
        }


    }
}
