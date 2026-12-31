using Mc.Content.Service.Code;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Repository.Logs;
using Mc.Custom.ClientApp.Repository.XC;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.InnerAuth;
using Mc.Custom.ClientApp.Service.ContractModel.InnerAuth.XC;
using Mc.Custom.ClientApp.Service.ContractModel.Test;
using Mc.Custom.ClientApp.Service.ZoINa;
using Mc.Custom.ClientApp.Service.ZZW;
using Mc.Custom.Entity.InnerAuth;
using Mc.Custom.WeiXin.ContractModels;
using Mc.MallCardHelper;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class InnerAuthService
    {
        private static ThirdMPUserRepo thirdMPUserRepo => RepositoryContainer.Resolve<ThirdMPUserRepo>();
        private static BindMPUserRepo bindMPUserRepo => RepositoryContainer.Resolve<BindMPUserRepo>();

        private static MLong_CustomRepostory<WYOrganization> wyOrganizationRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<WYOrganization>>();

        private static XCMPSinglePointAuthRepo mpSinglePointAuthRepo => RepositoryContainer.Resolve<XCMPSinglePointAuthRepo>();
        private static ExceptionLogRepo exceptionLogRepo => RepositoryContainer.Resolve<ExceptionLogRepo>();

        /// <summary>
        /// 岗位
        /// </summary>
        private static MLong_CustomRepostory<WYPosition> wyPositionRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<WYPosition>>();
        /// <summary>
        /// 人员
        /// </summary>
        private static MLong_CustomRepostory<WYEmployee> wyEmployeeRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<WYEmployee>>();


        public static async Task<ResponseModel> AddUser(ThirdMPUserRequest request)
        {
            var filter = ThirdMPUserRepo.Filter.Where(e => e.AccountID == request.AccountID && e.GroupID == request.GroupID);
            var model = new Entity.InnerAuth.ThirdMPUser
            {
                AccountID = request.AccountID,
                AccountName = request.AccountName,
                CreateTime = DateTime.Now,
                Creator = "system",
                CreatorID = 0,
                RealName = request.RealName,
                OrgNo = request.OrgNo,
                Status = Mall.Enum.Status.Normal,
                UpdateTime = DateTime.Now,
                Updator = "system",
                UpdatorID = 0,
                UserType = request.UserType,
                RoleCode = request.RoleCode,
                GroupID = request.GroupID,
                Email = request.Email,
                MallID = request.MallID,
                Mobile = request.Mobile,
                NickName = request.NickName
            };
            await thirdMPUserRepo.FindOneAndUpdateAsync(filter, model, true);
            return new ResponseModel { };
        }





        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> DeleteMPUser(RemoveThirdMPUserRequest request)
        {
            await thirdMPUserRepo.DeleteOneAsync(request.ID);
            return new ResponseModel { };
        }

        public static async Task UpdateGroupID()
        {
            await wyPositionRepo.UpdateManyAsync(e => e.RelatedID == 5, Builders<WYPosition>.Update.Set(e => e.RelatedID, 18));
            await wyEmployeeRepo.UpdateManyAsync(e => e.RelatedID == 5, Builders<WYEmployee>.Update.Set(e => e.RelatedID, 18));
            await wyOrganizationRepo.UpdateManyAsync(e => e.RelatedID == 5, Builders<WYOrganization>.Update.Set(e => e.RelatedID, 18));
        }

        /// <summary>
        /// 查询第三方项目id与猫酷项目ID的关联
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<List<MallRelationsModel>>> QueryMallRelations(QueryMallRelationsRequest request)
        {
            // 查询项目映射
            var shipsRes = await MallExtentionConfigService.GetMallExtentionConfigByKey(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                ConfigKey = $"InnerAuth_MallRelations_{request.PrjID}"
            });
            if (shipsRes.Code == 0)
            {
                return new ResponseModel<List<MallRelationsModel>> { Code = 0, Message = "请先联系开发，维护项目映射关系" };
            }
            if (shipsRes.Data.ConfigValue == "WYOrganization")// 新城集团
            {
                var orgs = await wyOrganizationRepo.GetListAsync(e => e.Status != Mall.Enum.Status.Deleted && !e.IsDel && e.MallList != null);
                var ships = new List<MallRelationsModel>();
                foreach (var org in orgs)
                {
                    if (org.MallList.Count > 0)
                    {
                        org.MallList.ForEach(e =>
                        {
                            if (!ships.Any(f => f.OuterPrjID == org.OrgID && f.MallID == e.ID))
                            {
                                ships.Add(new MallRelationsModel
                                {
                                    MallID = e.ID,
                                    OuterPrjID = org.OrgID
                                });
                            }
                        });
                    }
                }
                return new ResponseModel<List<MallRelationsModel>>
                {
                    Data = ships
                };
            }
            return new ResponseModel<List<MallRelationsModel>> { Code = 0, Message = "请先联系开发，维护项目映射关系" };
        }

        public static async Task<ResponseModel<string>> SetUserStatus(StatusRequest request)
        {
            var employee = await wyEmployeeRepo.GetAsync(x => x.ID == request.ID && x.EmployeeID == request.RefID);
            if (employee == null)
            {
                return new ResponseModel<string> { Code = 0, Message = "用户不存在" };
            }
            employee.Status = (Mall.Enum.Status)request.Status;
            await wyEmployeeRepo.UpdateOneAsync(e=>e.ID == employee.ID,employee);
            
            return new ResponseModel<string> { };
        }

        #region 新城吾悦组织信息同步
        public static async Task<ResponseModel> ResetOrganizations()
        {
            await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
            {
                MallID = 777,
                Method = "ResetOrgs",
                Args = new List<string> { }
            })).ConfigureAwait(false);

            var org = await wyOrganizationRepo.GetAsync(e => e.OrgName == "新城");
            if (org != null && org.RelatedID == 0)
            {
                org.RelatedID = CommonService.EnvironmentType == "0" ? 7 : 625;
                await wyOrganizationRepo.UpdateOneAsync(e => e.ID == org.ID, org);
            }
            return new ResponseModel { };
        }

        /// <summary>
        /// 组织信息同步
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> SyncOrganizations()
        {
            // 查询待同步组织的数量
            var orgCountRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
            {
                MallID = 777,
                Method = "GetOrgCount",
                Args = new List<string> { }
            })).ConfigureAwait(false);
            if (orgCountRes.Code != 1)
            {
                return new ResponseModel { Code = 1, Message = orgCountRes.Message };
            }
            var count = 0;
            int.TryParse(orgCountRes.Data.Response, out count);
            if (count == 0)
            {
                return new ResponseModel { };
            }
            // 多次获取同步的数据(每次50条)
            var repeat = count / 50 + 1;
            // 异步更新
            new Task(async () =>
            {
                for (int i = 0; i < repeat; i++)
                {
                    try
                    {
                        await UpdateOrganizations();
                    }
                    catch (Exception ex)
                    {
                        await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog
                        {
                            CreateTime = DateTime.Now,
                            Exception = ex.ToString(),
                            Type = Enum.Logs.BusinessLogType.LDOrgSync,
                            TypeName = Enum.Logs.BusinessLogType.LDOrgSync.GetDesc()
                        });
                    }
                }
            }).Start();
            return new ResponseModel { };
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <returns></returns>
        public static async Task UpdateOrganizations()
        {
            // 查询待同步组织的数量
            var orgCountRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
            {
                MallID = 777,
                Method = "GetOrgList",
                Args = new List<string> { }
            })).ConfigureAwait(false);
            // 集团ID
            var groupId = CommonService.EnvironmentType == "0" ? 7 : 625;
            if (orgCountRes.Code == 1)
            {
                var orgList = JsonConvert.DeserializeObject<List<MdmorgunitModel>>(orgCountRes.Data.Response);
                if (orgList != null && orgList.Count > 0)
                {
                    foreach (var org in orgList)
                    {
                        var wyorg = await wyOrganizationRepo.GetAsync(e => e.OrgID == org.hid);
                        var status = (org.deptStatus == "是" && org.dataStatus == "A") ? Mall.Enum.Status.Normal : Mall.Enum.Status.Freezed;
                        if (string.IsNullOrWhiteSpace(org.deptLevel))
                            org.deptLevel = "";
                        if (string.IsNullOrWhiteSpace(org.superiorHid))
                            org.superiorHid = "";

                        if (wyorg == null)
                        {
                            wyorg = new WYOrganization
                            {
                                IsDel = false,
                                CreateTime = DateTime.Now,
                                CreatorID = 0,
                                Creator = "自动同步",
                                OrgID = org.hid,
                                OrgName = org.name,
                                OrgLevel = Enum.InnerAuth.OrgLevel.Unknow,
                                Status = status,
                                UpdateTime = DateTime.Now,
                                Updator = "",
                                DeptLevel = org.deptLevel,
                                DeptType = org.deptType,
                                SuperiorHid = org.superiorHid,
                                DisplayNumber = org.displayNumber,
                                RelatedID = groupId
                            };
                            await wyOrganizationRepo.InsertAsync(wyorg);
                        }
                        else
                        {
                            wyorg.OrgName = org.name;
                            wyorg.Status = status;
                            wyorg.DeptLevel = org.deptLevel;
                            wyorg.DeptType = org.deptType;
                            wyorg.SuperiorHid = org.superiorHid;
                            wyorg.UpdateTime = DateTime.Now;
                            wyorg.UpdatorID = 0;
                            wyorg.Updator = "自动同步";
                            wyorg.DisplayNumber = org.displayNumber;
                            wyorg.RelatedID = groupId;
                            await wyOrganizationRepo.UpdateOneAsync(e => e.ID == wyorg.ID, wyorg);
                        }
                    }
                    // 更新处理状态
                    await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
                    {
                        MallID = 777,
                        Method = "UpdateOrgs",
                        Args = new List<string> { string.Join("\",\"", orgList.Select(e => e.id).ToArray()) }
                    })).ConfigureAwait(false);
                }
            }
        }
        #endregion

        #region 新城吾悦人员信息同步

        ///// <summary>
        ///// 同步人员和岗位
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public static async Task<ResponseModel> SyncPositionAndEmployee(BaseRequest request)
        //{
        //    await SyncPosition();
        //    await SyncEmployee();
        //}
        /// <summary>
        /// 同步岗位
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> SyncPosition(BaseRequest request)
        {
            // 查询待同步岗位的数量
            var posCountRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
            {
                MallID = 777,
                Method = "GetPositionCount",
                Args = new List<string> { }
            })).ConfigureAwait(false);
            if (posCountRes.Code != 1)
            {
                await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog
                {
                    CreateTime = DateTime.Now,
                    Exception = $"失败:{posCountRes.Message}",
                    Type = Enum.Logs.BusinessLogType.CustomMP,
                    TypeName = "同步岗位—获取总数"
                });
                return new ResponseModel() { Code = 1, Message = $"失败:{posCountRes.Message}" };
            }
            var count = 0;
            int.TryParse(posCountRes.Data.Response, out count);
            if (count == 0)
            {
                await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog
                {
                    CreateTime = DateTime.Now,
                    Exception = "没有可同步的岗位数据",
                    Type = Enum.Logs.BusinessLogType.CustomMP,
                    TypeName = "同步岗位—获取总数"
                });
                return new ResponseModel() { Code = 1, Message = $"没有可同步的岗位数据" };
            }
            // 多次获取同步的数据(每次50条)
            var repeat = count / 50 + 1;

            // 异步更新
            new Task(async () =>
            {
                for (int i = 0; i < repeat; i++)
                {
                    try
                    {
                        await UpdatePosition();
                    }
                    catch (Exception ex)
                    {
                        await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog
                        {
                            CreateTime = DateTime.Now,
                            Exception = ex.ToString(),
                            Type = Enum.Logs.BusinessLogType.CustomMP,
                            TypeName = "同步岗位"
                        });
                    }
                    await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog
                    {
                        CreateTime = DateTime.Now,
                        Exception = $"总数-{repeat};执行次数-{i}",
                        Type = Enum.Logs.BusinessLogType.CustomMP,
                        TypeName = "同步岗位"
                    });
                }
            }).Start();
            return new ResponseModel();
        }
        /// <summary>
        /// 更新岗位
        /// </summary>
        /// <returns></returns>
        private static async Task UpdatePosition()
        {
            // 集团ID
            var groupId = CommonService.EnvironmentType == "0" ? 7 : 625;
            // 查询待同步组织的数量
            var positionRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
            {
                MallID = 777,
                Method = "GetPositionList",
                Args = new List<string> { }
            })).ConfigureAwait(false);
            if (positionRes.Code == 1)
            {
                var positionList = JsonConvert.DeserializeObject<List<MdmPositionModel>>(positionRes.Data.Response);
                if (positionList != null && positionList.Count > 0)
                {
                    foreach (var position in positionList)
                    {
                        var status = (position.psitionStatus == "是" && position.masterdataDataStatus == "A") ? Mall.Enum.Status.Normal : Mall.Enum.Status.Freezed;
                        var wyposition = new WYPosition
                        {
                            IsDel = false,
                            CreateTime = DateTime.Now,
                            CreatorID = 0,
                            Creator = "自动同步",
                            OrgID = "basedata",
                            PositionID = position.hid,
                            PositionCode = position.code,
                            PositionName = position.name,
                            SuperiorHid = position.superiorHid,
                            Status = status,
                            OldOrgID = position.orgHid,
                            UpdateTime = DateTime.Now,
                            Updator = "",
                            RelatedID = groupId
                        };
                        await wyPositionRepo.FindOneAndUpdateAsync(x => x.PositionID == position.hid && x.OrgID == "basedata" && x.OldOrgID == position.hid, wyposition, true);
                        #region  更新关系岗位
                        await wyPositionRepo.UpdateManyAsync(x => x.PositionID == position.hid && x.OrgID != "basedata", Builders<WYPosition>.Update.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, "自动同步").Set(x => x.UpdatorID, 0).Set(x => x.PositionName, wyposition.PositionName).Set(x => x.Status, wyposition.Status));
                        #endregion
                    }
                    // 更新处理状态
                    await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
                    {
                        MallID = 777,
                        Method = "updatePositions",
                        Args = new List<string> { string.Join("\",\"", positionList.Select(e => e.id).ToArray()) }
                    })).ConfigureAwait(false);
                }
            }
        }

        /// <summary>
        /// 同步人员
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> SyncEmployee(BaseRequest request)
        {
            // 查询待同步岗位的数量
            var empCountRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
            {
                MallID = 777,
                Method = "GetEmployeeCount",
                Args = new List<string> { }
            })).ConfigureAwait(false);

            if (empCountRes.Code != 1)
            {
                await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog
                {
                    CreateTime = DateTime.Now,
                    Exception = $"失败:{empCountRes.Message}",
                    Type = Enum.Logs.BusinessLogType.CustomMP,
                    TypeName = "同步人员—获取总数"
                });
                return new ResponseModel() { Code = 1, Message = $"失败:{empCountRes.Message}" };
            }
            var count = 0;
            int.TryParse(empCountRes.Data.Response, out count);
            if (count == 0)
            {
                await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog
                {
                    CreateTime = DateTime.Now,
                    Exception = "没有可同步的人员数据",
                    Type = Enum.Logs.BusinessLogType.CustomMP,
                    TypeName = "同步人员—获取总数"
                });
                return new ResponseModel() { Code = 1, Message = $"没有可同步的人员数据" };
            }
            // 多次获取同步的数据(每次50条)
            var repeat = count / 50 + 1;
            // 异步更新
            new Task(async () =>
            {
                for (int i = 0; i < repeat; i++)
                {
                    try
                    {
                        await UpdateEmployee();
                    }
                    catch (Exception ex)
                    {
                        await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog
                        {
                            CreateTime = DateTime.Now,
                            Exception = ex.ToString(),
                            Type = Enum.Logs.BusinessLogType.CustomMP,
                            TypeName = "同步人员"
                        });
                    }
                    await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog
                    {
                        CreateTime = DateTime.Now,
                        Exception = $"总数-{repeat};执行次数-{i}",
                        Type = Enum.Logs.BusinessLogType.CustomMP,
                        TypeName = "同步人员"
                    });
                }
            }).Start();
            return new ResponseModel();
        }
        /// <summary>
        /// 更新人员
        /// </summary>
        /// <returns></returns>
        private static async Task UpdateEmployee()
        {
            // 集团ID
            var groupId = CommonService.EnvironmentType == "0" ? 7 : 625;
            // 查询待同步组织的数量
            var employeeRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
            {
                MallID = 777,
                Method = "GetEmployeeList",
                Args = new List<string> { }
            })).ConfigureAwait(false);
            if (employeeRes.Code == 1)
            {
                var employeeList = JsonConvert.DeserializeObject<List<MdmemployeeModel>>(employeeRes.Data.Response);
                if (employeeList != null && employeeList.Count > 0)
                {
                    foreach (var employee in employeeList)
                    {
                        //获取岗位元数据
                        var position = await wyPositionRepo.GetAsync(x => x.PositionID == employee.positionHid && x.OrgID == "basedata");//获取岗位
                        var status = (employee.employeeStatus == "在职" && employee.mdmemployeeDataStatus == "A" && employee.mdmemporgDatastatus == "A") ? Mall.Enum.Status.Normal : Mall.Enum.Status.Freezed;
                        var wyemployee = new WYEmployee
                        {
                            IsDel = false,
                            CreateTime = DateTime.Now,
                            CreatorID = 0,
                            Creator = "自动同步",
                            EmployeeID = employee.employeeId,
                            EmployeeCode = employee.code,
                            EmployeeName = employee.name,
                            AccountName = employee.accountName,
                            Gender = employee.gender,
                            PositionID = employee.positionHid,
                            PositionName = position?.PositionName ?? "",
                            OrgID = employee.orgHid,
                            Status = status,
                            UpdateTime = DateTime.Now,
                            Updator = "自动同步",
                            RelatedID = groupId
                        };
                        await wyEmployeeRepo.FindOneAndUpdateAsync(e => e.EmployeeID == employee.employeeId && e.PositionID == employee.positionHid, wyemployee, true);
                        #region 更新岗位关系
                        var wyposition = new WYPosition
                        {
                            IsDel = false,
                            CreateTime = DateTime.Now,
                            CreatorID = 0,
                            Creator = "自动同步",
                            OrgID = employee.orgHid,
                            PositionID = employee.positionHid,
                            PositionCode = position?.PositionCode ?? "",
                            PositionName = position?.PositionName ?? "",
                            SuperiorHid = position?.SuperiorHid ?? "",
                            Status = position?.Status ?? Mc.Mall.Enum.Status.Normal,
                            OldOrgID = position?.OldOrgID ?? "",
                            UpdateTime = DateTime.Now,
                            Updator = "",
                            RelatedID = groupId
                        };
                        var exist_wyposition = await wyPositionRepo.GetAsync(x => x.PositionID == wyposition.PositionID
                            && x.OrgID == wyposition.OrgID && x.OldOrgID == wyposition.OldOrgID,readPreference:ReadPreference.Primary);
                        if (exist_wyposition != null)
                        {
                            wyposition.Roles = exist_wyposition.Roles;
                        }
                        await wyPositionRepo.FindOneAndUpdateAsync(x => x.PositionID == wyposition.PositionID 
                            && x.OrgID == wyposition.OrgID && x.OldOrgID == wyposition.OldOrgID, wyposition, true);
                        #endregion
                    }
                    // 更新处理状态
                    await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
                    {
                        MallID = 777,
                        Method = "updateEmployees",
                        Args = new List<string> { string.Join("\",\"", employeeList.Select(e => e.employeeId).ToArray()) }
                    })).ConfigureAwait(false);

                    // 更新关系状态
                    await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
                    {
                        MallID = 777,
                        Method = "updateEmporg",
                        Args = new List<string> { string.Join("\",\"", employeeList.Select(e => e.emporgID).ToArray()) }
                    })).ConfigureAwait(false);
                }
            }
        }
        #endregion


        public static async Task<ResponseModel<MPUserModel>> QueryMPUser(QueryMPUserRequest request)
        {
            if (request.PrjID == 29 || request.PrjID == 3 || request.PrjID == 2)// 新城集团
            {
                return await QueryXCUserInfo(request);
            }
            if (request.PrjID == 30 || request.PrjID == 4)
            {
                return await QueryZNUserInfo(request);
            }
            if (request.PrjID == 31 || request.PrjID == 5)
            {
                // 中南集团
                return await ZolNaAuthService.ZolNaUserInfo(request.AccountID);
            }
            if (request.PrjID == 34 || request.PrjID == 7)
            {
                return await JinDiService.ThirdMpUserInfo(request.AccountID);
            }

            if (request.PrjID == 39 || request.PrjID == 8 || request.PrjID == 10)
            {
                return await YYTCSSOService.ThirdMpUserInfo((int)request.PrjID, request.AccountID);
            }
            // 第三方用户映射
            if(request.PrjID == 36 || request.PrjID == 10 
                || request.PrjID == 36 || request.PrjID == 9 
                || request.PrjID == 38 || request.PrjID == 40 || request.PrjID == 11
                || request.PrjID == 12 || request.PrjID == 44 || request.PrjID == 13 || request.PrjID == 14 
                || request.PrjID == 15 || request.PrjID >= 45)
            {
                return await ZZWSSOService.ThirdMpUserInfo((int)request.PrjID, request.AccountID);
            }

            var prjConfig = await MC.MPUser.IAuth.Client.APIClient.GetInstance.GetConfigAsync(new MPUser.IAuth.API.ContractModel.DTO.API.V1.Project.Param.GetConfigParam
            {
                ProjectID = request.PrjID
            });
            if (prjConfig.Code != 1)
            {
                return new ResponseModel<MPUserModel>
                {
                    Code = 0,
                    Message = prjConfig.Message
                };
            }
            var filter = ThirdMPUserRepo.Filter.Where(e => e.AccountID == request.AccountID && e.GroupID == request.PrjID.ToString());
            var account = await thirdMPUserRepo.GetAsync(filter);
            if (account == null)
            {
                return new ResponseModel<MPUserModel>
                {
                    Code = 0,
                    Message = "用户不存在"
                };
            }
            if (account.UserType == 1)
            {
                account.OrgNo = prjConfig.Data.GroupID.ToString();
            }
            return new ResponseModel<MPUserModel>
            {
                Data = new MPUserModel
                {
                    AccountID = account.AccountID,
                    AccountName = account.AccountName,
                    Email = account.Email,
                    Mobile = account.Mobile,
                    NickName = account.NickName,
                    OrgNo = account.OrgNo,
                    RealName = account.RealName,
                    RoleCode = account.RoleCode,
                    UserType = account.UserType
                }
            };
        }

        private static async Task<ResponseModel<MPUserModel>> QueryXCUserInfo(QueryMPUserRequest request)
        {

            if (string.IsNullOrEmpty(request.AccountID))
            {
                return new ResponseModel<MPUserModel>
                {
                    Code = 0,
                    Message = "无效的参数"
                };
            }
            #region 查询用户
            var userList = await wyEmployeeRepo.GetListAsync(x => x.AccountName == request.AccountID && x.Status == Mall.Enum.Status.Normal,
                sortExp: e => e.UpdateTime, sortType: SortType.Descending);
            if (userList == null|| userList.Count == 0)
            {
                return new ResponseModel<MPUserModel>
                {
                    Code = 0,
                    Message = "用户不存在"
                };
            }
            #endregion

            #region 组织机构判断
            var orgids = userList.Select(e => e.OrgID).ToList();
            var orgList = await wyOrganizationRepo.GetListAsync(e => orgids.Contains(e.OrgID) && e.Status == Mall.Enum.Status.Normal);
            if(orgList == null || orgList.Count == 0 )
            {
                return new ResponseModel<MPUserModel>
                {
                    Code = 0,
                    Message = "所属组织已被冻结"
                };
            }
            var  noMalls = orgList.Where(e => e.MallList == null || e.MallList.Count == 0);
            if(noMalls!=null && noMalls.Count() >0)
            {
                var noMallOids = noMalls.Select(e => e.OrgID).ToList();
                userList = userList.Where(e => !noMallOids.Contains(e.OrgID)).ToList();
                if (userList == null || userList.Count == 0)
                {
                    return new ResponseModel<MPUserModel>
                    {
                        Code = 0,
                        Message = "用户未关联有效的商场"
                    };
                }
            }
            #endregion

            WYEmployee user = null;
            // 岗位有角色的用户
            var pids = userList.Where(e=>!string.IsNullOrEmpty(e.PositionID)).Select(e => e.PositionID).ToList();
            if (pids != null && pids.Count > 0)
            {
                var positions = await wyPositionRepo.GetListAsync(e => pids.Contains(e.PositionID) && e.Status == Mall.Enum.Status.Normal);
                var role_count = 0;
                foreach (var position in positions)
                {
                    if (position.Roles != null && position.Roles.Count > role_count)
                    {
                        user = userList.FirstOrDefault(e => e.PositionID == position.PositionID && e.OrgID == position.OrgID);
                        role_count = position.Roles.Count;
                    }
                }
            }

            if (user == null)
            {
                user = userList.FirstOrDefault();
            }

            var account = new MPUserModel
            {
                AccountID = user.AccountName,
                AccountName = user.EmployeeName,
                OrgNo = user.OrgID,
                RoleCode = user.PositionID + "_" + user.OrgID,
            };

            // 查询部门
            account.OrgNo = "10653";
            account.MallIDList = new List<long> { 10653 };
            var wyorg = await wyOrganizationRepo.GetAsync(e => e.OrgID == user.OrgID && e.Status == Mall.Enum.Status.Normal);
            if (wyorg != null)
            {
                account.UserType = wyorg.OrgLevel == Enum.InnerAuth.OrgLevel.Group ? 1 : 2;
                account.OrgName = wyorg.OrgName;
                if (wyorg.MallID > 0)
                    account.OrgNo = wyorg.MallID.ToString();
                if (wyorg.MallList != null && wyorg.MallList.Count > 0)
                {
                    account.MallIDList = wyorg.MallList.Select(e => e.ID).ToList();
                }
            }
            return new ResponseModel<MPUserModel>
            {
                Data = account
            };
        }

        private static async Task<ResponseModel<MPUserModel>> QueryZNUserInfo(QueryMPUserRequest request)
        {
            if (string.IsNullOrEmpty(request.AccountID))
            {
                return new ResponseModel<MPUserModel>
                {
                    Code = 0,
                    Message = "无效的参数"
                };
            }
            #region 查询用户
            var userList = await wyEmployeeRepo.GetListAsync(x => (x.AccountName == request.AccountID || x.EmployeeID == request.AccountID) && x.Status == Mall.Enum.Status.Normal);
            if (userList == null || userList.Count == 0)
            {
                return new ResponseModel<MPUserModel>
                {
                    Code = 0,
                    Message = "用户不存在"
                };
            }
            #endregion
            #region 查询权限最高的用户
            var orgIDs = userList.Select(e => e.OrgID).Distinct().ToList();
            if(orgIDs.Count == 0)
            {
                return new ResponseModel<MPUserModel>
                {
                    Code = 0,
                    Message = "用户所属组织不存在"
                };
            }
            var wyorgList = await wyOrganizationRepo.GetListAsync(e => orgIDs.Contains(e.OrgID) && e.Status == Mall.Enum.Status.Normal);
            if (wyorgList == null || wyorgList.Count == 0)
            {
                return new ResponseModel<MPUserModel>
                {
                    Code = 0,
                    Message = "用户所属组织不存在"
                };
            }
            #endregion
            var gtOrg = wyorgList.FirstOrDefault(e=>e.OrgLevel == Enum.InnerAuth.OrgLevel.Group);
            if(gtOrg == null)
            {
                gtOrg = wyorgList.Where(e=> e.MallList!=null&&e.MallList.Count>0).FirstOrDefault();
            }
            if(gtOrg == null)
            {
                return new ResponseModel<MPUserModel>
                {
                    Code = 0,
                    Message = "未配置关联的商场"
                };
            }
            var defultUser = userList.FirstOrDefault(e=>e.OrgID == gtOrg.OrgID);
            var account = new MPUserModel
            {
                AccountID = defultUser.AccountName,
                AccountName = defultUser.EmployeeName,
                UserType = gtOrg.OrgLevel == Enum.InnerAuth.OrgLevel.Group ? 1 : 2,
                OrgName = gtOrg.OrgName,
                OrgNo = gtOrg.OrgID,
                RoleCode = defultUser.PositionID + "_" + defultUser.OrgID,
            };

            // 查询部门
            account.OrgNo = "";
            account.MallIDList = new List<long> {  };
            if (gtOrg.MallID > 0)
                account.OrgNo = gtOrg.MallID.ToString();
            if (gtOrg.MallList != null && gtOrg.MallList.Count > 0)
            {
                account.MallIDList = gtOrg.MallList.Select(e => e.ID).ToList();
            }
            return new ResponseModel<MPUserModel>
            {
                Data = account
            };
        }


        public static async Task<ResponseModel> UnBindMPUser(UnBindMPUserRequest request)
        {
            var bindUser = await bindMPUserRepo.GetAsync(e => e.AccountID == request.AccountID && e.Status == Enum.InnerAuth.BindUserStatus.Bind);
            if (bindUser == null)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = "账户非绑定状态,无需解绑"
                };
            }

            // 解绑
            bindUser.Status = Enum.InnerAuth.BindUserStatus.UnBind;
            bindUser.UpdateTime = DateTime.Now;
            bindUser.Updator = "竞优";
            await bindMPUserRepo.UpdateOneAsync(e => e.ID == bindUser.ID, bindUser);
            return new ResponseModel { };
        }
    }
}
