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
    /// 开发者服务
    /// </summary>
    public class DeveloperService
    {
        #region 初始化

        /// <summary>
        /// 开发者权限-异步仓储
        /// </summary>
        private DeveloperAuthorityRepositoryAsync daRepAsync
        {
            get { return RepositoryContainer.Resolve<DeveloperAuthorityRepositoryAsync>(); }
        }

        /// <summary>
        /// 应用表-异步仓储
        /// </summary>
        private AppRepositoryAsync appRepAsync
        {
            get { return RepositoryContainer.Resolve<AppRepositoryAsync>(); }
        }

        /// <summary>
        /// 开发者角色-异步仓储
        /// </summary>
        private DeveloperRoleRepositoryAsync mroleRepAsync
        {
            get { return RepositoryContainer.Resolve<DeveloperRoleRepositoryAsync>(); }
        }

        /// <summary>
        /// 开发者信息-异步仓储
        /// </summary>
        private DeveloperInfoRepositoryAsync diRepAsync
        {
            get { return RepositoryContainer.Resolve<DeveloperInfoRepositoryAsync>(); }
        }

        /// <summary>
        /// 后台日志记录-异步仓储
        /// </summary>
        private MPOperatingLogRepositoryAsync mplogRepAsync
        {
            get { return RepositoryContainer.Resolve<MPOperatingLogRepositoryAsync>(); }
        }

        #endregion

        #region 开发者信息后台分页查询

        /// <summary>
        /// 开发者信息后台分页查询
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse<List<GetDeveloperInfoPageList_MPModel>>> GetDeveloperInfoPageList_MP(GetDeveloperInfoPageList_MPParam param)
        {
            var result = new MPResponse<List<GetDeveloperInfoPageList_MPModel>>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();

            var entity = new DeveloperInfo();
            entity.ID = param.DevID;
            entity.Email = param.Email;
            entity.PhoneNumber = param.PhoneNumber;
            entity.RealName = param.RealName;
            entity.State = (Mc.Mall.Enum.Status?)param.State;
            entity.Name = param.Title;

            var data = await diRepAsync.GetPageList_MP(entity, param.CreateTimeBegin, param.CreateTimeEnd, pageSize: param.PageSize, pageIndex: param.PageIndex);
            result.Data = Mc.Util.ModelConverter.ConvertObject<List<DeveloperInfo>, List<GetDeveloperInfoPageList_MPModel>>(data.Item1);
            result.Count = data.Item2;
            return result;
        }

        #endregion

        #region 获取商场所有开发者
        /// <summary>
        /// 获取所有开发者
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse<List<DeveloperInfo>>> GetDeveloperInfoPList(long mallID)
        {
            if (mallID < 0)
            {
                var res = new MPResponse<List<DeveloperInfo>>();
                res.Data = null;
                res.Code = MPCode.ParamsError;
                res.Message = MPCode.ParamsError.Description();
                return res;
            }

            List<DeveloperInfo> resultList = new List<DeveloperInfo>();

            //获取所有开发者
            var developerInfoList = await diRepAsync.GetDeveloperInfoList();

            //获取所有应用
            var appAllList = await appRepAsync.GetAppList();

            //获取商场下的应用
            var appList = appAllList.Where(a => a.MallID == mallID);

            foreach (var deves in developerInfoList)
            {
                foreach (var apps in appList)
                {
                    if (deves.ID == apps.DeveloperInfoID)
                    {
                        if (resultList.Where(p => p.ID == apps.DeveloperInfoID).Count() > 0)
                            continue;

                            resultList.Add(deves);
                    }
                }
            }

            var result = new MPResponse<List<DeveloperInfo>>();
            result.Code = MPCode.Success;
            result.Message = MPCode.Success.Description();
            result.Data = resultList;
            return result;
        }

        #endregion

        #region 修改开发者信息状态

        /// <summary>
        /// 修改开发者信息状态
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse> UpdateDeveloperInfoState(UpdateDeveloperInfoStateParam param)
        {
            #region 入参验证

            var result = new MPResponse();
            if (param.DevID < 1)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }

            #endregion

            #region 数据处理

            await diRepAsync.UpdateState(param.DevID, (Mc.Mall.Enum.Status)param.State, param.OperatingID, param.OperatingName);

            result.Code = MPCode.Success;
            result.Message = "操作" + result.Code.Description();

            #endregion

            return result;
        }

        #endregion

        #region 新增开发者

        /// <summary>
        /// 新增开发者
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse<long>> AddDeveloper(AddDeveloperParam param)
        {
            #region 入参验证

            var result = new MPResponse<long>();
            if (string.IsNullOrWhiteSpace(param.Desc))
            {
                result.Code = MPCode.NotEmptyDesc;
                result.Message = "第三方" + result.Code.Description();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.Name))
            {
                result.Code = MPCode.NotEmptyName;
                result.Message = "第三方" + result.Code.Description();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.Email))
            {
                result.Code = MPCode.NotEmptyEmail;
                result.Message = "第三方" + result.Code.Description();
                return result;
            }

            if (!Mc.Web.Util.Verifyer.IsEmail(param.Email))
            {
                result.Code = MPCode.EmailError;
                result.Message = "第三方" + result.Code.Description();
                return result;
            }

            if (param.RoleIDList == null || param.RoleIDList.Count == 0)
            {
                result.Code = MPCode.NotEmptyRoleList;
                result.Message = result.Code.Description();
                return result;
            }

            #endregion

            #region 数据处理

            try
            {
                var di = Mc.Util.ModelConverter.ConvertObject<AddDeveloperParam, DeveloperInfo>(param);
                di.CreateID = param.OperatingID;
                di.CreateName = param.OperatingName;
                di.CreateTime = DateTime.Now;
                di.State = Mc.Mall.Enum.Status.Normal;
                di.IsCheckSensitiveInfo = param.IsCheckSensitiveInfo;
                di.DisableOutputMobile = param.DisableOutputMobile;
                di.DisableOutputAddress = param.DisableOutputAddress;
                di.DisableOutputEmail = param.DisableOutputEmail;
                di.DisableOutputWXID = param.DisableOutputWXID;
                di.DisableOutputQQ = param.DisableOutputQQ;
                di.DisableOutputPlateNumber = param.DisableOutputPlateNumber;

                //先查一上名字有重名，有重名则报错
                var count = await diRepAsync.CountAsync(x => x.Name == di.Name);
                if (count > 0)
                {
                    result.Code = MPCode.Fail;
                    result.Message = "新增失败，原因：第三方名称有重复";
                    return result;
                }
                await diRepAsync.Add(di);

                if (di.ID < 1)
                {
                    result.Code = MPCode.Fail;
                    result.Message = "新增失败" + result.Code.Description();
                    return result;
                }

                #region 角色关联(现在)
                List<DeveloperRole> devRoleList = new List<DeveloperRole>();
                DeveloperRole dev;
                foreach (var item in param.RoleIDList)
                {
                    dev = new DeveloperRole();
                    dev.DeveloperInfoID = di.ID;
                    dev.RoleID = item;
                    devRoleList.Add(dev);
                }
                await mroleRepAsync.AddList(devRoleList);

                #endregion
                #region 新增日志

                await mplogRepAsync.Add(new MPOperatingLog()
                {
                    ContentAfter = devRoleList,
                    MallID = 0,
                    OperatingID = param.OperatingID,
                    OperatingName = param.OperatingName,
                    OperatingTime = DateTime.Now,
                    TableName = nameof(DeveloperRole),
                    Type = MPLogType.Add
                });
                #endregion
            }
            catch (Exception ex)
            {
                result.Code = MPCode.Fail;
                result.Message = "新增失败" + result.Code.Description();
                return result;
            }


            #endregion


            result.Code = MPCode.Success;
            result.Message = "新增" + result.Code.Description();
            return result;

            #endregion
        }


        #region 修改开发者信息

        /// <summary>
        /// 修改开发者信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse> UpdateDeveloper(UpdateDeveloperParam param)
        {
            #region 入参验证

            var result = new MPResponse();
            if (param.DevID < 1)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.Desc))
            {
                result.Code = MPCode.NotEmptyDesc;
                result.Message = "第三方" + result.Code.Description();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.Name))
            {
                result.Code = MPCode.NotEmptyName;
                result.Message = "第三方" + result.Code.Description();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.Email))
            {
                result.Code = MPCode.NotEmptyEmail;
                result.Message = "第三方" + result.Code.Description();
                return result;
            }

            if (!Mc.Web.Util.Verifyer.IsEmail(param.Email))
            {
                result.Code = MPCode.EmailError;
                result.Message = "第三方" + result.Code.Description();
                return result;
            }

            //if (param.AuthIDList == null || param.AuthIDList.Count == 0)
            //{
            //    result.Code = MPCode.NotEmptyAuthList;
            //    result.Message = result.Code.Description();
            //    return result;
            //}
            if (param.RoleIDList == null || param.RoleIDList.Count == 0)
            {
                result.Code = MPCode.NotEmptyRoleList;
                result.Message = result.Code.Description();
                return result;
            }

            #endregion

            #region 数据处理

            var di = Mc.Util.ModelConverter.ConvertObject<UpdateDeveloperParam, DeveloperInfo>(param);
            di.ID = param.DevID;
            di.UpdateID = param.OperatingID;
            di.UpdateName = param.OperatingName;
            di.UpdateTime = DateTime.Now;
            di.IsCheckSensitiveInfo = param.IsCheckSensitiveInfo;
            di.DisableOutputMobile = param.DisableOutputMobile;
            di.DisableOutputAddress = param.DisableOutputAddress;
            di.DisableOutputEmail = param.DisableOutputEmail;
            di.DisableOutputWXID = param.DisableOutputWXID;
            di.DisableOutputQQ = param.DisableOutputQQ;
            di.DisableOutputPlateNumber = param.DisableOutputPlateNumber;
            await diRepAsync.Modify(di);

            #region  开发者关联权限(已去掉)

            //List<DeveloperAuthority> DAList = new List<DeveloperAuthority>();
            //DeveloperAuthority da;
            //foreach (var item in param.AuthIDList)
            //{
            //    da = new DeveloperAuthority();
            //    da.AuthorityID = item;
            //    da.DeveloperInfoID = param.DIID;
            //    DAList.Add(da);
            //}

            //var contentBefore = await daRepAsync.GetAllByDIID(param.DIID);
            ////删除全部权限
            //await daRepAsync.DeleteAll(param.DIID);
            ////新增权限
            //await daRepAsync.AddList(DAList);

            #region 新增日志

            //await mplogRepAsync.Add(new MPOperatingLog()
            //{
            //    ContentBefore = contentBefore,
            //    ContentAfter = DAList,
            //    MallID = 0,
            //    OperatingID = param.OperatingID,
            //    OperatingName = param.OperatingName,
            //    OperatingTime = DateTime.Now,
            //    TableName = nameof(DeveloperAuthority),
            //    Type = MPLogType.Update
            //});

            #endregion

            #endregion

            #region 开发者关联角色 
            List<DeveloperRole> devRoleList = new List<DeveloperRole>();
            DeveloperRole dev;
            foreach (var item in param.RoleIDList)
            {
                dev = new DeveloperRole();
                dev.DeveloperInfoID = di.ID;
                dev.RoleID = item;
                devRoleList.Add(dev);
            }
            //获取之前开发者关联的角色
            var contentBefore = await mroleRepAsync.GetAllByDIID(param.DevID);
            if (contentBefore != null && contentBefore.Count > 0)
            {
                //删除之前开发者关联的角色
                await mroleRepAsync.DeleteAll(DIID: param.DevID);
            }
            //关联现在所选择的角色
            await mroleRepAsync.AddList(entityList: devRoleList);

            #region 增加日志
            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentBefore = contentBefore,
                ContentAfter = devRoleList,
                MallID = 0,
                OperatingID = param.OperatingID,
                OperatingName = param.OperatingName,
                OperatingTime = DateTime.Now,
                TableName = nameof(DeveloperAuthority),
                Type = MPLogType.Update
            });
            #endregion 

            #endregion

            result.Code = MPCode.Success;
            result.Message = "修改" + result.Code.Description();
            return result;

            #endregion
        }

        #endregion

        #region 通过开发者ID查询开发者权限

        /// <summary>
        /// 通过开发者ID查询开发者权限
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse<List<long>>> GetDeveloperAuthorityByDevID(GetDeveloperAuthorityByDevIDParam param)
        {
            #region 入参验证

            var result = new MPResponse<List<long>>();
            if (param.DevID < 1)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }

            #endregion

            #region 数据处理

            var DAList = await daRepAsync.GetAllByDevID(param.DevID);
            result.Data = new List<long>();
            foreach (var item in DAList)
            {
                result.Data.Add(item.AuthorityID);
            }
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();

            #endregion

            return result;
        }

        #endregion

        #region 通过开发者ID获取开发者信息

        /// <summary>
        /// 通过开发者ID获取开发者信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse<GetDeveloperInfoByDevIDModel>> GetDeveloperInfoByDevID(GetDeveloperInfoByDevIDParam param)
        {
            #region 入参验证

            var result = new MPResponse<GetDeveloperInfoByDevIDModel>();
            if (param.DevID < 1)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }

            #endregion

            #region 数据处理

            result.Code = MPCode.Success;
            result.Message = result.Code.Description();
            var developerInfo = await diRepAsync.GetAsync(param.DevID);
            if (developerInfo != null)
            {
                result.Data = Mc.Util.ModelConverter.ConvertObject<DeveloperInfo, GetDeveloperInfoByDevIDModel>(developerInfo);
                result.Data.DevID = developerInfo.ID;
            }

            //var DAList = await daRepAsync.GetAllByDIID(param.DIID);
            //foreach (var item in DAList)
            //{
            //    result.Data.AuthIDList.Add(item.AuthorityID);
            //}

            var roleList = await mroleRepAsync.GetAllByDIID(param.DevID);
            foreach (var item in roleList)
            {
                result.Data.RoleIDList.Add(item.RoleID);
            }


            return result;

            #endregion
        }

        #endregion

        #region 查询所有有效的开发者
        /// <summary>
        /// 查询所有有效的开发者
        /// </summary>
        /// <returns></returns>
        public async Task<List<GetAllDeveloperInfoModel>> GetDevelopAllList(long devId)
        {
            var list = new List<GetAllDeveloperInfoModel>();
            var selList = await diRepAsync.GetDeveloperInfoNormalList(devId: devId);
            if(selList!=null && selList.Count>0)
            {
                GetAllDeveloperInfoModel model;
                foreach (var item in selList)
                {
                    model = new GetAllDeveloperInfoModel();
                    model.DevID = item.ID;
                    model.Name = item.Name;
                    list.Add(model);
                }
            }
            return list;
        }

        #endregion

    }
}
