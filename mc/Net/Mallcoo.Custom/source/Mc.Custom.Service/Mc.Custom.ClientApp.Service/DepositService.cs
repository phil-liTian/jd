using EmitMapper;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Repository.Deposit;
using Mc.Custom.ClientApp.Service.ContractModel.Deposit;
using Mc.Custom.ClientApp.Service.MQ;
using Mc.Custom.Entity.CommonModel;
using Mc.Custom.Entity.Deposit;
using Mc.Incentive.Enum;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.PayCenter.Client;
using Mc.PayCenter.Protocol;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Custom.Code;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using System.Text;

namespace Mc.Custom.ClientApp.Service
{
    public class DepositService
    {

        #region 储值卡 配置信息
        DepositConfigRepo configRepo => RepositoryContainer.Resolve<DepositConfigRepo>();
        DepositCouponOrderRepo _DepositCouponOrderRepo => RepositoryContainer.Resolve<DepositCouponOrderRepo>();
        public async Task<DepositConfigResponse> GetDepositConfig(DepositRequest request)
        {
            var res = new DepositConfigResponse();

            // 数据
            var data = await configRepo.GetDepositConfig(request.MallID);
            if (data == null)
            {
                res.Code = 0;
                res.Message = "服务异常,请重试";
                return res;
            }

            res.Data = ObjectMapperManager.DefaultInstance.GetMapper<DepositConfig, DepositConfigModel>().Map(data);

            var mallExtention = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = "Park1903GlobalConfig"
            });
            if (mallExtention.Code == 1 && mallExtention.Data != null && !string.IsNullOrWhiteSpace(mallExtention.Data.ConfigValue))
            {
                var configValueObj = Newtonsoft.Json.JsonConvert.DeserializeObject<DepositGlobalConfigModel>(mallExtention.Data.ConfigValue);
                if (configValueObj.DepositConfig != null && configValueObj.DepositConfig.Recharge != null && configValueObj.DepositConfig.Recharge.Count > 0)
                {
                    res.Data.RechargeList = configValueObj.DepositConfig.Recharge;
                }
            }

            res.Code = 1;
            res.Message = "";
            return res;
        }
        #endregion


        #region 储值卡 充值列表
        DepositPayListRepo depositPayRepo => RepositoryContainer.Resolve<DepositPayListRepo>();

        public async Task<DepositPayListResponse> GetPayList(DepositPayRequest request)
        {
            var res = new DepositPayListResponse();

            // 数据
            var data = await depositPayRepo.GetPayList(request.MallID, request.UID, request.PageIndex, request.PageSize);
            if (data == null)
            {
                res.Code = 0;
                res.Message = "服务异常,请重试";
                return res;
            }
            res.Data = ObjectMapperManager.DefaultInstance.GetMapper<List<DepositPay>, List<DepositPayListModel>>().Map(data);
            res.Code = 1;
            res.Message = "";
            return res;
        }

        public async Task<DepositStoredListResponse> GetStoredList(DepositStoredListRequest request)
        {
            DepositStoredListResponse response = null;

            var mallcard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
            });
            if (mallcard.Code != 1)
            {
                response.Code = (int)CodeEnum.Error;
                response.Message = mallcard.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : mallcard.Message;
                return response;
            }
            request.CardNo = request.CardNo = mallcard.Data.CardNo;
            var apiResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "AccountRecordQuery",
                Args = new List<string> { request.CardNo, request.starttime, request.endtime }
            })).ConfigureAwait(false);

            if (apiResult.Code != 1)
            {
                response.Code = (int)CodeEnum.Error;
                response.Message = apiResult.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : apiResult.Message;
                return response;
            }
            var stored = JsonConvert.DeserializeObject<StoredList>(apiResult.Data);

            DepositStoredListResponse depositStoredList = null;
            if (stored != null)
            {
                var storedList = new List<StoredListModel>();
                storedList.AddRange(stored.data.Select(p => new StoredListModel
                {
                    AMOUNT = (double.Parse(p.AMOUNT)).ToString("N2"),
                    TXDATE = p.TXDATE
                }));
                depositStoredList = new DepositStoredListResponse()
                {
                    Code = 1,
                    Data = storedList
                };
            }

            return depositStoredList;
        }


        public async Task<ContractModel.ResponseModel<bool>> GetDepsitPayOrderResult(DepositPayRequest request)
        {
            var res = new ContractModel.ResponseModel<bool>();
            #region  查config
            var config = await configRepo.GetDepositConfig(request.MallID);
            if (config == null)
            {
                res.Code = 0;
                res.Message = "储值卡配置不存在";
                return res;
            }
            #endregion
            #region 查订单
            var order = await depositPayRepo.GetAsync(e => e.OrderNo == request.OrderNo && e.MallID == request.MallID && e.UID == request.UID);//查订单
            if (order == null)
            {
                res.Code = 0;
                res.Message = "订单不存在";
                return res;
            }
            if (order.Status == Mc.Custom.Enum.Deposit.DepositPayStatus.WaitPay || order.Status == Mc.Custom.Enum.Deposit.DepositPayStatus.PayFail || order.Status == Mc.Custom.Enum.Deposit.DepositPayStatus.Cancel)
            {
                res.Data = false;
            }
            else
            {
                res.Data = true;

            }

            #endregion

            return res;
        }

        /// <summary>
        /// 支付订单详情
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        /// </summary>
        public async Task<ContractModel.ResponseModel<int>> GetDepositPayOrderDetail(DepositPayRequest request)
        {
            var res = new ContractModel.ResponseModel<int>();

            #region 查订单
            var order = await depositPayRepo.GetAsync(e => e.OrderNo == request.OrderNo && e.MallID == request.MallID && e.UID == request.UID);//查订单
            if (order == null)
            {
                res.Code = 0;
                res.Message = "订单不存在";
                return res;
            }
            #endregion
            // 实时查询支付状态，解决异步未及时回调的问题
            if (order.Status == Enum.Deposit.DepositPayStatus.WaitPay && !string.IsNullOrEmpty(order.PayOrderID))
            {
                res.Data = 2;
                res.Message = "支付中";

                var OrderStateRes = await PayService.Instance.OrderStateQueryAsync(new OrderQueryRequest { MallId = order.MallID, OrderNo = order.PayOrderID });
                if (OrderStateRes.Code == 1 && OrderStateRes.Data != null)// 成功
                {
                    if (OrderStateRes.Data.PayOrderState == PayCenter.Enum.PayState.Success)
                    {
                        //order.Status = Enum.Deposit.DepositPayStatus.PaySuccess;
                        res.Data = 1;
                        res.Message = "支付成功";
                    }
                }
            }
            else if (order.Status == Mc.Custom.Enum.Deposit.DepositPayStatus.PayFail || order.Status == Mc.Custom.Enum.Deposit.DepositPayStatus.Cancel)
            {
                res.Data = 0;
                res.Message = "支付失败";
            }
            else
            {
                res.Data = 1;
                res.Message = "支付成功";
            }
            return res;
        }
        #endregion

        #region 储值卡 开卡/修改 信息

        DepositMemberRepo memberRepo => RepositoryContainer.Resolve<DepositMemberRepo>();

        public async Task<DepositMemberInfoResponse> GetMemberInfo(DepositRequest request)
        {
            var res = new DepositMemberInfoResponse();
            var resData = new DepositMemberInfoModel();


            var memberdata = await memberRepo.GetMemberInfoByID(request.MallID, request.UID);

            //if (memberdata == null)
            {
                if (memberdata != null)
                {
                    resData.ID = memberdata.ID;
                    resData.MallID = memberdata.MallID;
                }
                //获取用户信息
                var userInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = request.MallID,
                    UID = request.UID
                });
                //获取会员卡号
                var mallcard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UID
                });
                if (mallcard.Code == 1)
                {
                    resData.CardNo = mallcard.Data.CardNo;
                }
                if (userInfo.Code == 1)
                {
                    resData.Name = userInfo.Data.UserName;
                    resData.Gender = userInfo.Data.Gender_New;
                    if (userInfo.Data.Birthday != null)
                    {
                        resData.Birthday = userInfo.Data.Birthday.Value.ToString("yyyy-MM-dd");
                    }
                    resData.IdentificationNumber = userInfo.Data.IDNum;
                    resData.Mobile = userInfo.Data.Mobile;
                    if (userInfo.Data.HasChildren.HasValue)
                    {
                        if (userInfo.Data.HasChildren != ClientUser.Enum.HasChildren.Secret)
                        {
                            resData.HadChild = (int)userInfo.Data.HasChildren;
                        }
                    }
                    if (userInfo.Data.ProvincialAreas != null)
                    {
                        var cityModel = JsonConvert.DeserializeObject<Mc.Custom.ClientApp.Service.ContractModel.Deposit.DepositCityModel>(userInfo.Data.ProvincialAreas.ToString());
                        if (cityModel != null)
                        {
                            resData.City = cityModel.Province + " " + cityModel.City + " " + cityModel.Districts;
                            resData.CityCodes = cityModel.ProvinceID + "," + cityModel.CityID + "," + cityModel.DistrictsID;
                        }
                    }
                    resData.HadChild = userInfo.Data.ChildrenCount_New.HasValue ? userInfo.Data.ChildrenCount_New.Value : -1;
                    resData.Mobile = userInfo.Data.Mobile;
                    resData.RecommenderNo = userInfo.Data.Reference;
                    resData.Address = userInfo.Data.Address;
                    resData.Children = new List<ContractModel.Deposit.Child>();
                    if (userInfo.Data.ChildrenCount_New.HasValue && userInfo.Data.ChildrenCount_New.Value > 0)
                    {
                        for (var i = 0; i < userInfo.Data.ChildrenCount_New.Value; i++)
                        {
                            var child = new ContractModel.Deposit.Child();

                            child.CName = GetModelValue("Remark" + (i * 4 + 3), userInfo.Data);
                            var gender = GetModelValue("Remark" + (i * 4 + 4), userInfo.Data);
                            child.CGender = (gender == "男" ? Mall.Enum.GenderType.Male : gender == "女" ? Mall.Enum.GenderType.Female : Mall.Enum.GenderType.Unknown);
                            child.CBirthday = GetModelValue("Remark" + (i * 4 + 5), userInfo.Data);
                            child.CSchool = GetModelValue("Remark" + (i * 4 + 6), userInfo.Data);
                            resData.Children.Add(child);
                        }
                    }

                    res.Data = resData;
                    res.Code = 1;
                    return res;
                }
                res.Code = 0;
                res.Data = resData;
                res.Message = "";
                return res;
            }

            res.Data = ObjectMapperManager.DefaultInstance.GetMapper<DepositMember, DepositMemberInfoModel>().Map(memberdata);
            res.Code = 1;
            res.Message = "";
            return res;
        }

        public async Task<DepositMemberInfoResponse> SubmitCardInfo(DepositRequest request)
        {
            var res = new DepositMemberInfoResponse();

            if (string.IsNullOrWhiteSpace(request.CardInfo))
            {
                res.Code = 0;
                res.Message = "提交的数据为空";
                return res;
            }
            try
            {
                var sumbited = JsonConvert.DeserializeObject<Mc.Custom.Entity.Deposit.DepositMember>(request.CardInfo);
                sumbited.UID = request.UID;
                sumbited.CardPwd = "";

                //判断用户是否线下开通储值卡
                var account = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "AccountQuery",
                    Args = new List<string> { request.CardNo }
                })).ConfigureAwait(false);

                if (account.Code != 1 && account.Code != 1044)
                {
                    res.Code = (int)CodeEnum.Error;
                    res.Message = account.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : account.Message;
                    return res;
                }
                if (account.Code == 1044)
                {
                    var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = request.MallID,
                        Method = "AccountOpenCard",
                        Args = new List<string> { request.CardInfo }
                    })).ConfigureAwait(false);

                    if (member.Code != 1 && member.Code != 1040)//1040
                    {
                        res.Code = (int)CodeEnum.Error;
                        res.Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message;
                        return res;
                    }
                    else
                    {
                        sumbited.OpenCardTime = DateTime.Now;
                        res.Message = member.Message;// 1040,提示已绑卡
                    }
                }

                if (sumbited.ID > 0)
                {//已开卡
                 //更新数据
                    var memberdata = await memberRepo.GetMemberInfoByTableID(request.MallID, sumbited.ID);
                    sumbited.OpenCardTime = memberdata.OpenCardTime;
                    sumbited.Balance = memberdata.Balance;
                    await memberRepo.UpdateDepositInfo(sumbited);
                }
                else
                {//未开卡
                    var memberdata = await memberRepo.GetMemberInfoByID(request.MallID, request.UID);
                    if (memberdata == null)
                    {
                        await memberRepo.InsertDepositInfo(sumbited);
                    }
                    else
                    {
                        sumbited.ID = memberdata.ID;
                        sumbited.OpenCardTime = memberdata.OpenCardTime;
                        sumbited.Balance = memberdata.Balance;
                        await memberRepo.UpdateDepositInfo(sumbited);
                    }
                }

                #region 更新用户中心数据

                int hasChild = 0;
                if (sumbited.HadChild > 0)
                {
                    hasChild = 1;
                }
                var citys = sumbited.City.Split(' ');
                var cityObj = "";
                if (citys.Length > 0 && sumbited.CityCodes.Length > 0)
                {
                    var cityCodes = sumbited.CityCodes.Split(',').Select(o => long.Parse(o)).ToArray();
                    cityObj = JsonConvert.SerializeObject(new { ProvinceID = cityCodes[0], CityID = cityCodes[1], DistrictsID = cityCodes[2], Province = citys[0], City = citys[1], Districts = citys[2] });
                }

                var userModel = new DepositMemberUserInfoModel()
                {
                    UserName = sumbited.Name,
                    Gender = sumbited.Gender,
                    Birthday = sumbited.Birthday,
                    HasChildren = hasChild,
                    ChildrenCount = sumbited.HadChild,
                    IDNum = sumbited.IdentificationNumber,
                    Mobile = sumbited.Mobile,
                    Reference = sumbited.RecommenderNo,
                    ProvincialAreas = cityObj,
                    Address = sumbited.Address,
                    Remark1 = sumbited.CertificateType,
                    Remark2 = sumbited.CertificateID,
                    UpdateTime = DateTime.Now,
                };

                if (sumbited.Children != null && sumbited.Children.Count > 0)
                {
                    for (var i = 0; i < sumbited.Children.Count; i++)
                    {
                        var child = sumbited.Children[i];
                        SetModelValue("Remark" + (i * 4 + 3), child.CName, userModel);
                        SetModelValue("Remark" + (i * 4 + 4), child.CGender == Mall.Enum.GenderType.Male ? "男" : child.CGender == Mall.Enum.GenderType.Female ? "女" : "未知", userModel);
                        SetModelValue("Remark" + (i * 4 + 5), child.CBirthday, userModel);
                        SetModelValue("Remark" + (i * 4 + 6), child.CSchool, userModel);
                    }
                }

                //开卡成功，记录开卡数据；
                //.ToJson(),// $"{{\"UserName\":\"{sumbited.Name}\",\"Gender_New\":\"{sumbited.Gender}\",\"Birthday\":\"{sumbited.Birthday}\",\"HasChildren\":\"{hasChild}\",\"ChildrenCount_New\":\"{sumbited.HadChild}\",\"IDNum\":\"{sumbited.IdentificationNumber}\",\"Mobile\":\"{sumbited.Mobile}\",\"Reference\":\"{sumbited.RecommenderNo}\",\"ProvincialAreas\":{cityObj},\"Address\":\"{sumbited.Address}\",\"Remark1\":\"{sumbited.CertificateType}\",\"UpdateTime\":\"{DateTime.Now}\"}}",
                var userRequest = new ClientUser.Service.ContractModel.UserPostRequestV2()
                {
                    UserInfo = JsonConvert.SerializeObject(userModel),
                    UserPostCModel = new ClientUser.Service.ContractModel.UserPostCModel()
                    {
                        MallID = request.MallID,
                        ID = request.UID,
                        BusinessSourceID = request.BusinessSourceID,
                        BusinessSourceData = request.BusinessSourceData
                    }
                };

                await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(userRequest);

                #endregion

                res.Code = 1;
                return res;
            }
            catch (Exception ex)
            {
                res.Code = 0;
                res.Message = ex.Message;
                return res;
            }

        }


        #region 注册流程 开通 储值卡(供小程序)
        public async Task<DepositMemberInfoResponse> CreateDepositMemberForMini(DepositRequest request)
        {
            var res = new DepositMemberInfoResponse();

            if (string.IsNullOrWhiteSpace(request.CardInfo))
            {
                res.Code = 0;
                res.Message = "提交的数据为空";
                return res;
            }
            try
            {
                //先查询 卡编号（验证开卡成功）
                var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
                {
                    UserID = request.UID,
                    MallID = request.MallID
                });
                if (mallcardRes.Code != 1)
                {
                    res.Code = 0;
                    res.Message = "会员卡开卡进行中";
                    return res;
                }

                var memberModel = JsonConvert.DeserializeObject<CreateDepositMemberModel>(request.CardInfo);
                memberModel.CardNo = mallcardRes.Data.CardNo;

                Random random = new Random();
                memberModel.CardPwd = random.Next(100000, 999999).ToString();

                var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "AccountOpenCard",
                    Args = new List<string> { JsonConvert.SerializeObject(memberModel) }
                })).ConfigureAwait(false);

                var sumbited = JsonConvert.DeserializeObject<Mc.Custom.Entity.Deposit.DepositMember>(request.CardInfo);
                sumbited.UID = request.UID;
                sumbited.CardPwd = "";
                sumbited.CardNo = mallcardRes.Data.CardNo;

                if (member.Code != 1 && member.Code != 1040)//1040
                {
                    res.Code = (int)CodeEnum.Error;
                    res.Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message;
                    return res;
                }
                else
                {
                    sumbited.OpenCardTime = DateTime.Now;
                    res.Message = member.Message;// 1040,提示已绑卡
                }

                if (sumbited.ID > 0)
                {//已开卡
                 //更新数据
                    var memberdata = await memberRepo.GetMemberInfoByTableID(request.MallID, sumbited.ID);
                    sumbited.OpenCardTime = memberdata.OpenCardTime;
                    sumbited.Balance = memberdata.Balance;
                    await memberRepo.UpdateDepositInfo(sumbited);
                }
                else
                {//未开卡
                    var memberdata = await memberRepo.GetMemberInfoByID(request.MallID, request.UID);
                    if (memberdata == null)
                    {
                        await memberRepo.InsertDepositInfo(sumbited);
                    }
                    else
                    {
                        sumbited.ID = memberdata.ID;
                        sumbited.OpenCardTime = memberdata.OpenCardTime;
                        sumbited.Balance = memberdata.Balance;
                        await memberRepo.UpdateDepositInfo(sumbited);
                    }
                }

                #region 更新用户中心数据

                int hasChild = 0;
                if (sumbited.HadChild > 0)
                {
                    hasChild = 1;
                }
                var citys = sumbited.City.Split(' ');
                var cityObj = "";
                if (citys.Length > 0 && sumbited.CityCodes.Length > 0)
                {
                    var cityCodes = sumbited.CityCodes.Split(',').Select(o => long.Parse(o)).ToArray();
                    cityObj = JsonConvert.SerializeObject(new { ProvinceID = cityCodes[0], CityID = cityCodes[1], DistrictsID = cityCodes[2], Province = citys[0], City = citys[1], Districts = citys[2] });
                }

                var userModel = new DepositMemberUserInfoModel()
                {
                    UserName = sumbited.Name,
                    Gender = sumbited.Gender,
                    Birthday = sumbited.Birthday,
                    HasChildren = hasChild,
                    ChildrenCount = sumbited.HadChild,
                    IDNum = sumbited.IdentificationNumber,
                    Mobile = sumbited.Mobile,
                    Reference = sumbited.RecommenderNo,
                    ProvincialAreas = cityObj,
                    Address = sumbited.Address,
                    Remark1 = sumbited.CertificateType,
                    Remark2 = sumbited.CertificateID,
                    UpdateTime = DateTime.Now,
                };

                if (sumbited.Children != null && sumbited.Children.Count > 0)
                {
                    for (var i = 0; i < sumbited.Children.Count; i++)
                    {
                        var child = sumbited.Children[i];
                        SetModelValue("Remark" + (i * 4 + 3), child.CName, userModel);
                        SetModelValue("Remark" + (i * 4 + 4), child.CGender == Mall.Enum.GenderType.Male ? "男" : child.CGender == Mall.Enum.GenderType.Female ? "女" : "未知", userModel);
                        SetModelValue("Remark" + (i * 4 + 5), child.CBirthday, userModel);
                        SetModelValue("Remark" + (i * 4 + 6), child.CSchool, userModel);
                    }
                }

                //开卡成功，记录开卡数据；
                //.ToJson(),// $"{{\"UserName\":\"{sumbited.Name}\",\"Gender_New\":\"{sumbited.Gender}\",\"Birthday\":\"{sumbited.Birthday}\",\"HasChildren\":\"{hasChild}\",\"ChildrenCount_New\":\"{sumbited.HadChild}\",\"IDNum\":\"{sumbited.IdentificationNumber}\",\"Mobile\":\"{sumbited.Mobile}\",\"Reference\":\"{sumbited.RecommenderNo}\",\"ProvincialAreas\":{cityObj},\"Address\":\"{sumbited.Address}\",\"Remark1\":\"{sumbited.CertificateType}\",\"UpdateTime\":\"{DateTime.Now}\"}}",
                var userRequest = new ClientUser.Service.ContractModel.UserPostRequestV2()
                {
                    UserInfo = JsonConvert.SerializeObject(userModel),
                    UserPostCModel = new ClientUser.Service.ContractModel.UserPostCModel()
                    {
                        MallID = request.MallID,
                        ID = request.UID,
                        BusinessSourceID = request.BusinessSourceID,
                        BusinessSourceData = request.BusinessSourceData
                    }
                };

                await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(userRequest);

                #endregion

                res.Code = 1;
                return res;
            }
            catch (Exception ex)
            {
                res.Code = 0;
                res.Message = ex.Message;
                return res;
            }

        }

        #endregion

        #endregion

        #region 储值卡 消费记录
        public async Task<DepositExpenseListResponse> GetExpenseList(DepositRequest request)
        {
            var res = new DepositExpenseListResponse();

            var mallcard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
            });
            if (mallcard.Code != 1)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = mallcard.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : mallcard.Message;
                return res;
            }

            request.CardNo = mallcard.Data.CardNo;
            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "SaleRecordQuery",
                Args = new List<string> { request.CardNo, "", "" }
            })).ConfigureAwait(false);

            if (member.Code != (int)CodeEnum.Success)
            {
                return new DepositExpenseListResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };
            }

            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<ContractModel.Deposit.ExpenseListModel>(member.Data);

            res.Code = 1;
            res.Data = bindResObj.data;
            return res;

        }

        #endregion

        #region 储值卡 卡信息
        public async Task<DepositUserInfoResponse> GetDepositInfo(DepositRequest request)
        {
            var res = new DepositUserInfoResponse();

            //判断该用户是否已开通会员
            var mallcard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
                ISRealBonus = true
            });
            var userReq = new UserGetRequest() { MallID = request.MallID, UID = request.UID };
            var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(userReq);
            if (mallcard.Code == 1)
            {

                int syncState = (int)mallcard.Data.SyncState;
                if (syncState == 2)
                {//开卡成功
                    request.CardNo = mallcard.Data.CardNo;

                }
                else if (syncState == 0 || syncState == 3)
                {//不存在 //失败/超时
                    res.Code = 403;
                    res.Message = mallcard.Message;
                    return res;
                }
                else if (syncState == 1)
                {//处理中
                    res.Code = 11403;
                    res.Message = "开卡中";
                    return res;
                }

            }
            else
            {
                res.Code = mallcard.Code;
                res.Message = mallcard.Message;
                return res;
            }

            //判断用户是否开通储值卡
            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "AccountQuery",
                Args = new List<string> { request.CardNo }
            })).ConfigureAwait(false);

            if (member.Code != 1)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message;
                return res;
            }
            var memberdata = await memberRepo.GetMemberInfoByID(request.MallID, request.UID);
            try
            {
                var queryRes = Newtonsoft.Json.JsonConvert.DeserializeObject<AccountQueryInfo>(member.Data);

                if (memberdata == null)
                {
                    DepositMember depositMember = new DepositMember()
                    {
                        MallID = request.MallID,
                        Name = userResponse.Data != null ? userResponse.Data.UserName : "",
                        UID = mallcard.Data.UID,
                        Mobile = mallcard.Data.Mobile,
                        CardNo = mallcard.Data.CardNo,
                        CardPwd = "",
                        Birthday = "",
                        City = "",
                        CityCodes = "",
                        Address = "",
                        CertificateType = "",
                        IdentificationNumber = "",
                        RecommenderNo = "",
                        Children = new List<Entity.Deposit.Child>(),
                        OpenCardTime = DateTime.Now,
                        Balance = queryRes.data.FirstOrDefault() != null ? (double)queryRes.data.FirstOrDefault().AOMUNT : 0,
                        Gender = userResponse.Data != null ? userResponse.Data.Gender_New.GetValueOrDefault() : Mall.Enum.GenderType.Unknown
                    };
                    await memberRepo.InsertDepositInfo(depositMember);
                }
                var info = new DepositUserInfoModel();
                info.CardNo = mallcard.Data.CardNo;
                info.CardTitle = mallcard.Data.CardTitle;
                if (queryRes.data.Count > 0)
                {
                    info.Aomunt = queryRes.data[0].AOMUNT;

                    #region 更新 memberinfo 表中的余额 
                    //var memberdata = await memberRepo.GetMemberInfoByID(request.MallID, request.UID);

                    await memberRepo.FindOneAndUpdateAsync(x => x.MallID == request.MallID && x.UID == request.UID, x => x.Set(u => u.Balance, (double)info.Aomunt)
                        .Set(u => u.Status, (int)mallcard.Data.Status));

                    #endregion
                }
                else
                {
                    await memberRepo.FindOneAndUpdateAsync(x => x.MallID == request.MallID && x.UID == request.UID, x => x.Set(u => u.Status, (int)mallcard.Data.Status));
                }

                var waitPay = await depositPayRepo.GetWaitPayList(request.MallID, request.CardNo);
                if (waitPay != null)
                {
                    info.WaitPayCount = waitPay.Count;
                }

                res.Data = info;
                res.Code = 1;
                res.Message = queryRes.msg;
                return res;

            }
            catch (Exception)
            {
                return new DepositUserInfoResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };
            }

        }
        /// <summary>
        /// 会员消费二维码生成接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetVipSaleQRcode(DepositRequest request)
        {
            var res = new ContractModel.ResponseModel<string>();

            if (string.IsNullOrWhiteSpace(request.CardNo))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = "参数异常";
                return res;
            }

            //储值卡二维码
            var qrCode = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "VipSaleQRcode",
                Args = new List<string> { request.CardNo }
            })).ConfigureAwait(false);

            if (qrCode.Code != 1)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = qrCode.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : qrCode.Message;
                return res;
            }
            try
            {
                var qrRes = Newtonsoft.Json.JsonConvert.DeserializeObject<AccountSaleID>(qrCode.Data);
                if (qrRes.data.Count > 0)
                {
                    res.Data = qrRes.data[0].SALEID;
                }

                res.Code = 1;
                return res;

            }
            catch (Exception)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = qrCode.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : qrCode.Message;
                return res;
            }

        }
        /// <summary>
        /// 会员储蓄卡余额查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<decimal>> GetDepositAomunt(DepositRequest request)
        {
            var res = new ContractModel.ResponseModel<decimal>();
            if (string.IsNullOrWhiteSpace(request.CardNo))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = "参数异常";
                return res;
            }

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "AccountQuery",
                Args = new List<string> { request.CardNo }
            })).ConfigureAwait(false);

            if (member.Code != 1)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message;
                return res;
            }
            try
            {
                var queryRes = Newtonsoft.Json.JsonConvert.DeserializeObject<AccountQueryInfo>(member.Data);
                //if (queryRes.code != 200) //未开卡 "1044" 找不到储值账户
                //{//请求成功 
                //    res.Code = queryRes.code;
                //    res.Message = queryRes.msg;
                //    return res;
                //}
                if (queryRes.data.Count > 0)
                {
                    res.Data = queryRes.data[0].AOMUNT;
                    #region 更新 memberinfo 表中的余额 

                    await memberRepo.FindOneAndUpdateAsync(x => x.MallID == request.MallID && x.CardNo == request.CardNo, x => x.Set(u => u.Balance, (double)res.Data));

                    #endregion

                }


                res.Code = 1;
                return res;

            }
            catch (Exception)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message;
                return res;
            }

        }

        /// <summary>
        /// 短信获取接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> ShortMessageAcquisition(DepositRequest request)
        {
            var res = new ContractModel.ResponseModel<string>();
            //储值卡二维码
            var qrCode = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "ShortMessageAcquisition",
                Args = new List<string> { request.Mobile }
            })).ConfigureAwait(false);

            if (qrCode.Code != 1)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = qrCode.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : qrCode.Message;
                return res;
            }
            try
            {
                var qrRes = Newtonsoft.Json.JsonConvert.DeserializeObject<VerificationCodeModel>(qrCode.Data);
                if (qrRes.data != null)
                {
                    res.Data = qrRes.data.VerificationCode;
                }

                res.Code = 1;
                return res;

            }
            catch (Exception)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = qrCode.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : qrCode.Message;
                return res;
            }

        }

        /// <summary>
        /// 修改支付密码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> PaymentPasswordChange(DepositRequest request)
        {
            var res = new ContractModel.ResponseModel<string>();

            var qrCode = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "VIPPaymentPasswordReset",//充值密码
                Args = new List<string> { request.Mobile, request.VCode, request.NewPwd }
            })).ConfigureAwait(false);

            if (qrCode.Code != 1)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = qrCode.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : qrCode.Message;
                return res;
            }
            res.Code = 1;
            return res;

        }


        #endregion

        #region 签名字符串处理

        public static String getParamSrc(Dictionary<string, string> paramsMap)
        {
            var vDic = (from objDic in paramsMap orderby objDic.Key ascending select objDic);
            StringBuilder str = new StringBuilder();
            foreach (KeyValuePair<string, string> kv in vDic)
            {
                string pkey = kv.Key;
                string pvalue = kv.Value;
                str.Append(pkey + "=" + pvalue + "&");
            }

            String result = str.ToString().Substring(0, str.ToString().Length - 1);
            return result;
        }
        #endregion

        #region 储值卡 充值
        //流水号
        private static AutoIncrementedRepo autoIncrementedRepo => RepositoryContainer.Resolve<AutoIncrementedRepo>();

        public async Task<ContractModel.ResponseModel<DepositPayModel>> DepositRecharge(DepositRequest request)
        {
            var res = new ContractModel.ResponseModel<DepositPayModel>();

            if (request.PayType != 2)
            {
                res.Code = 0;
                res.Message = "请选择正确的储值卡充值方式";
                return res;
            }

            var mallExtention = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = "P1903_RechargeList"
            });
            if (mallExtention.Code == 1 &&  mallExtention.Data != null && !string.IsNullOrWhiteSpace(mallExtention.Data.ConfigValue))
            {
                //配置存在，验证金额列表
                var amountList = mallExtention.Data.ConfigValue.Split(',').ToList();
                var isLegal = amountList.Any(a => a == request.Amount.ToString());
                if (!isLegal)
                {
                    res.Code = 0;
                    res.Message = "请选择正确的储值卡充值金额";
                    return res;
                }
            }

            var mallcard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
            });
            if (mallcard.Code != 1)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = mallcard.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : mallcard.Message;
                return res;
            }
            request.CardNo = mallcard.Data.CardNo;
            request.Mobile = mallcard.Data.Mobile;

            #region 获取推荐人ID
            var memberdata = await memberRepo.GetMemberInfoByID(request.MallID, request.UID);

            request.RecommenderNo = "";
            if (request.ShareUID.HasValue && request.ShareUID.Value > 0 && mallcard.Data.UID != request.ShareUID.Value)
            {
                var Sharemallcord = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
                {
                    UserID = request.ShareUID.Value,
                    MallID = request.MallID
                });
                if (Sharemallcord.Code == 1 && Sharemallcord.Data != null)
                {
                    request.RecommenderNo = Sharemallcord.Data.Mobile;
                }
            }
            //if (memberdata != null)
            //{
            //    var memberInfo = ObjectMapperManager.DefaultInstance.GetMapper<DepositMember, DepositMemberInfoModel>().Map(memberdata);
            //    if (memberInfo.RecommenderNo != null)
            //    {
            //        request.RecommenderNo = memberInfo.RecommenderNo;
            //    }
            //}

            #endregion
            #region 创建订单
            // 生成订单号
            var orderNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("DepositPay", "OrderNo", request.MallID);
            // 生成订单
            var depositOrder = new DepositPay
            {
                PayMoney = (double)request.Amount,
                Balance = memberdata.Balance,
                CardNo = request.CardNo,
                CreateTime = DateTime.Now,
                MallID = request.MallID,
                Mobile = request.Mobile,
                OrderNo = "CZ" + orderNo,
                UID = request.UID,
                RecommenderNo = request.RecommenderNo,
                PayType = request.PayType == 1 ? Enum.Deposit.DepositPayType.GiftCard : Enum.Deposit.DepositPayType.Cash,
                Status = Mc.Custom.Enum.Deposit.DepositPayStatus.WaitPay,
                UpdateTime = DateTime.Now
            };
            await depositPayRepo.InsertAsync(depositOrder);
            var logs = new List<DepositPayOrderRecordLog> {
                new DepositPayOrderRecordLog {
                    Operation = "业务系统 ---> 用户充值，成功创建充值订单",
                    UpdateTime = DateTime.Now,
                    //Updator = mallcard.Data.UserName,
                    UpdatorID = request.UID
                }
            };
            #endregion
            #region 创建支付订单
            if (request.PayType == 2)//现金支付
            {
                var payOrder = new PayOrderRequest
                {
                    OrderNo = depositOrder.OrderNo,
                    Amount = (decimal)depositOrder.PayMoney,
                    MallId = request.MallID,
                    OrderDes = string.Format("储值卡充值{0}元", depositOrder.PayMoney),
                    UserId = depositOrder.UID,
                    ExpireMintues = 15,//订单过期时间
                    PayTarget = 14,//后台配置的值 应用ID
                    ReturnUrl = request.CallbackUrl + depositOrder.OrderNo,
                    CreateTime = DateTime.Now,
                };
                var createPayOrder = await PayService.Instance.CreatePayOrderAsync(payOrder);
                if (createPayOrder.Code != 1)
                {
                    // 创建支付中心支付单
                    logs.Add(new DepositPayOrderRecordLog
                    {
                        Operation = $"业务系统 ---> 创建支付中心支付单失败，{createPayOrder.Message},订单状态变更为:订单关闭",
                        UpdateTime = DateTime.Now,
                        //Updator = cardRes.Data.UserName,
                        UpdatorID = request.UID
                    });
                    res.Code = createPayOrder.Code;
                    res.Message = createPayOrder.Message;
                    return res;
                }
                logs.Add(new DepositPayOrderRecordLog
                {
                    Operation = "业务系统 ---> 创建支付订单成功，订单状态变更为:待支付",
                    UpdateTime = DateTime.Now,
                    //Updator = cardRes.Data.UserName,
                    UpdatorID = request.UID
                });
                depositOrder.PayOrderID = createPayOrder.Data.PayOrderId;
                depositOrder.Status = Mc.Custom.Enum.Deposit.DepositPayStatus.WaitPay;

            }

            #endregion
            await depositPayRepo.FindOneAndUpdateAsync(x => x.ID == depositOrder.ID, x => x.Set(u => u.PayOrderID, depositOrder.PayOrderID)
                        .Set(u => u.Status, depositOrder.Status)
                        .Set(u => u.Logs, logs));
            res.Data = new DepositPayModel
            {
                OrderID = depositOrder.ID,
                PayOrderID = depositOrder.PayOrderID,
                Amount = (decimal)depositOrder.PayMoney,
                OrderNo = depositOrder.OrderNo
            };
            return res;

        }

        public async Task<ContractModel.ResponseModel<DepositPayModel>> DepositRechargeV2(DepositRequest request)
        {
            var res = new ContractModel.ResponseModel<DepositPayModel>();

            if (request.PayType != 2)
            {
                res.Code = 2;
                res.Message = "请选择正确的储值卡充值方式";
                return res;
            }


            var mallRechargeExtention = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = "P1903_RechargeList"
            });
            if (mallRechargeExtention.Code == 1 && mallRechargeExtention.Data != null && !string.IsNullOrWhiteSpace(mallRechargeExtention.Data.ConfigValue))
            {
                //配置存在，验证金额列表
                var amountList = mallRechargeExtention.Data.ConfigValue.Split(',').ToList();
                var isLegal = amountList.Any(a => a == request.Amount.ToString());
                if (!isLegal)
                {
                    res.Code = 0;
                    res.Message = "请选择正确的储值卡充值金额";
                    return res;
                }
            }

            var mallExtention = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = "Park1903GlobalConfig"
            });
            if (mallExtention.Code == 1 && mallExtention.Data != null && !string.IsNullOrWhiteSpace(mallExtention.Data.ConfigValue))
            {
                var configValueObj = Newtonsoft.Json.JsonConvert.DeserializeObject<DepositGlobalConfigModel>(mallExtention.Data.ConfigValue);
                if (configValueObj.DepositConfig != null && configValueObj.DepositConfig.Recharge != null && configValueObj.DepositConfig.Recharge.Count > 0)
                {
                    var aInfo = configValueObj.DepositConfig.Recharge.Where(item => item.RKEY.Equals(request.AmountID) && item.RVALUE.Equals(request.Amount.ToString())).FirstOrDefault();
                    if (aInfo == null)
                    {
                        res.Code = 0;
                        res.Message = "请选择正确的储值卡充值金额";
                        return res;
                    }
                }
                #region  验证签名
                var signStr = $"amountId={request.AmountID}&amount={request.Amount}&timestamp={request.Timestamp}";
                var md5Sign = DesUtil.MD5EncryptTo32(signStr).ToLower();
                if (DesUtil.MD5EncryptTo32(signStr).ToLower() != request.Signature)//签名不相等
                {
                    res.Code = 0;
                    res.Message = "入参校验失败";
                    return res;
                }
                #endregion
            }

            var mallcard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
            });
            if (mallcard.Code != 1)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = mallcard.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : mallcard.Message;
                return res;
            }
            request.CardNo = mallcard.Data.CardNo;
            request.Mobile = mallcard.Data.Mobile;

            #region 获取推荐人ID
            var memberdata = await memberRepo.GetMemberInfoByID(request.MallID, request.UID);

            request.RecommenderNo = "";
            if (request.ShareUID.HasValue && request.ShareUID.Value > 0 && mallcard.Data.UID != request.ShareUID.Value)
            {
                var Sharemallcord = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
                {
                    UserID = request.ShareUID.Value,
                    MallID = request.MallID
                });
                if (Sharemallcord.Code == 1 && Sharemallcord.Data != null)
                {
                    request.RecommenderNo = Sharemallcord.Data.Mobile;
                }
            }
            //if (memberdata != null)
            //{
            //    var memberInfo = ObjectMapperManager.DefaultInstance.GetMapper<DepositMember, DepositMemberInfoModel>().Map(memberdata);
            //    if (memberInfo.RecommenderNo != null)
            //    {
            //        request.RecommenderNo = memberInfo.RecommenderNo;
            //    }
            //}

            #endregion
            #region 创建订单
            // 生成订单号
            var orderNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("DepositPay", "OrderNo", request.MallID);
            // 生成订单
            var depositOrder = new DepositPay
            {
                PayMoney = (double)request.Amount,
                Balance = memberdata.Balance,
                CardNo = request.CardNo,
                CreateTime = DateTime.Now,
                MallID = request.MallID,
                Mobile = request.Mobile,
                OrderNo = "CZ" + orderNo,
                UID = request.UID,
                RecommenderNo = request.RecommenderNo,
                PayType = request.PayType == 1 ? Enum.Deposit.DepositPayType.GiftCard : Enum.Deposit.DepositPayType.Cash,
                Status = Mc.Custom.Enum.Deposit.DepositPayStatus.WaitPay,
                UpdateTime = DateTime.Now
            };
            await depositPayRepo.InsertAsync(depositOrder);
            var logs = new List<DepositPayOrderRecordLog> {
                new DepositPayOrderRecordLog {
                    Operation = "业务系统 ---> 用户充值，成功创建充值订单",
                    UpdateTime = DateTime.Now,
                    //Updator = mallcard.Data.UserName,
                    UpdatorID = request.UID
                }
            };
            #endregion
            #region 创建支付订单
            if (request.PayType == 2)//现金支付
            {
                var payOrder = new PayOrderRequest
                {
                    OrderNo = depositOrder.OrderNo,
                    Amount = (decimal)depositOrder.PayMoney,
                    MallId = request.MallID,
                    OrderDes = string.Format("储值卡充值{0}元", depositOrder.PayMoney),
                    UserId = depositOrder.UID,
                    ExpireMintues = 15,//订单过期时间
                    PayTarget = 14,//后台配置的值 应用ID
                    ReturnUrl = request.CallbackUrl + depositOrder.OrderNo,
                    CreateTime = DateTime.Now,
                };
                var createPayOrder = await PayService.Instance.CreatePayOrderAsync(payOrder);
                if (createPayOrder.Code != 1)
                {
                    // 创建支付中心支付单
                    logs.Add(new DepositPayOrderRecordLog
                    {
                        Operation = $"业务系统 ---> 创建支付中心支付单失败，{createPayOrder.Message},订单状态变更为:订单关闭",
                        UpdateTime = DateTime.Now,
                        //Updator = cardRes.Data.UserName,
                        UpdatorID = request.UID
                    });
                    res.Code = createPayOrder.Code;
                    res.Message = createPayOrder.Message;
                    return res;
                }
                logs.Add(new DepositPayOrderRecordLog
                {
                    Operation = "业务系统 ---> 创建支付订单成功，订单状态变更为:待支付",
                    UpdateTime = DateTime.Now,
                    //Updator = cardRes.Data.UserName,
                    UpdatorID = request.UID
                });
                depositOrder.PayOrderID = createPayOrder.Data.PayOrderId;
                depositOrder.Status = Mc.Custom.Enum.Deposit.DepositPayStatus.WaitPay;

            }

            #endregion
            await depositPayRepo.FindOneAndUpdateAsync(x => x.ID == depositOrder.ID, x => x.Set(u => u.PayOrderID, depositOrder.PayOrderID)
                        .Set(u => u.Status, depositOrder.Status)
                        .Set(u => u.Logs, logs));
            res.Data = new DepositPayModel
            {
                OrderID = depositOrder.ID,
                PayOrderID = depositOrder.PayOrderID,
                Amount = (decimal)depositOrder.PayMoney,
                OrderNo = depositOrder.OrderNo
            };
            return res;

        }


        #region 礼品卡校验 充值
        public async Task<ContractModel.ResponseModel<decimal>> GiftCardVerification(DepositRequest request)
        {
            var res = new ContractModel.ResponseModel<decimal>();

            var mallcard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
            });
            if (mallcard.Code != 1)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = mallcard.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : mallcard.Message;
                return res;
            }
            request.CardNo = mallcard.Data.CardNo;
            request.Mobile = mallcard.Data.Mobile;

            #region 获取推荐人ID
            var memberdata = await memberRepo.GetMemberInfoByID(request.MallID, request.UID);
            request.RecommenderNo = "";
            decimal paymoney = 0;
            if (memberdata != null)
            {
                var memberInfo = ObjectMapperManager.DefaultInstance.GetMapper<DepositMember, DepositMemberInfoModel>().Map(memberdata);
                if (memberInfo != null)
                {
                    if (memberInfo.RecommenderNo != null)
                    {
                        request.RecommenderNo = memberInfo.RecommenderNo;
                    }
                    paymoney = memberInfo.Balance;
                }

            }

            #endregion
            #region 创建订单
            // 生成订单号
            var orderNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("DepositPay", "OrderNo", request.MallID);
            // 生成订单
            var depositOrder = new DepositPay
            {
                PayMoney = (double)paymoney,
                Balance = memberdata.Balance,
                CardNo = request.CardNo,
                CreateTime = DateTime.Now,
                MallID = request.MallID,
                Mobile = request.Mobile,
                OrderNo = "CZ" + orderNo,
                UID = request.UID,
                RecommenderNo = request.RecommenderNo,
                PayType = Enum.Deposit.DepositPayType.GiftCard,
                Status = Mc.Custom.Enum.Deposit.DepositPayStatus.WaitPay,
                UpdateTime = DateTime.Now
            };

            #endregion
            #region 礼品卡充值

            //var paychannel = "礼品卡充值";
            string desc = string.Empty;
            string clientSystemTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");// HH:mm:ss
            var giftcard = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GiftCardVerification",
                Args = new List<string> { request.CardNo, request.GiftCardNo, clientSystemTime, request.GiftCardPwd }
            })).ConfigureAwait(false);

            if (giftcard.Code != (int)CodeEnum.Success)
            {
                //desc = string.Format("业务系统 ---> 礼品卡充值失败，订单状态变更为:充值失败（已退款）--->{0}--->{1}", giftcard.Message, paychannel);
                //logs.Add(new DepositPayOrderRecordLog
                //{
                //    Operation = desc,
                //    UpdateTime = DateTime.Now,
                //    Updator = ""
                //});
                //await depositPayRepo.FindOneAndUpdateAsync(DepositPayListRepo.Filter.Where(e => e.ID == depositOrder.ID), DepositPayListRepo.Update
                //    .Set(e => e.Status, Mc.Custom.Enum.Deposit.DepositPayStatus.Refunded)
                //    .Set(e => e.Logs, logs)
                //    .Set(e => e.PayChannel, Mc.Mall.Enum.PayType.NoSelect)
                //    .Set(e => e.UpdateTime, DateTime.Now));

                res.Code = 0;
                res.Message = desc;
                return res;
            }

            await depositPayRepo.InsertAsync(depositOrder);
            var logs = new List<DepositPayOrderRecordLog> {
                new DepositPayOrderRecordLog {
                    Operation = "业务系统 ---> 用户充值，成功创建充值订单",
                    UpdateTime = DateTime.Now,
                    UpdatorID = request.UID
                }
            };

            try
            {
                var qrRes = Newtonsoft.Json.JsonConvert.DeserializeObject<GiftCardVerificationModel>(giftcard.Data);
                if (qrRes.data != null)
                {
                    desc = string.Format("业务系统 ---> 充值成功，订单状态变更为:充值成功");
                    logs.Add(new DepositPayOrderRecordLog
                    {
                        Operation = desc,
                        UpdateTime = DateTime.Now,
                        Updator = ""
                    });
                    decimal money = decimal.Parse(qrRes.data) - paymoney;
                    depositOrder = await depositPayRepo.FindOneAndUpdateAsync(DepositPayListRepo.Filter.Where(e => e.ID == depositOrder.ID), DepositPayListRepo.Update
                          .Set(e => e.Status, Mc.Custom.Enum.Deposit.DepositPayStatus.Success)
                          .Set(e => e.PayMoney, (double)money)
                          .Set(e => e.Balance, double.Parse(qrRes.data))// 2021.9.3，增加 更新 充值订单表中的余额
                          .Set(e => e.Logs, logs)
                          .Set(e => e.PayTime, DateTime.Now) //礼品卡充值时间
                          .Set(e => e.PayChannel, Mc.Mall.Enum.PayType.NoSelect)
                          .Set(e => e.UpdateTime, DateTime.Now));

                    //充值成功 消息通知
                    RechargeSuccessNotification(depositOrder);

                    res.Data = decimal.Parse(qrRes.data);
                    res.Code = 1;
                    return res;
                }

                //desc = string.Format("业务系统 ---> 充值成功,但未正常返余额，订单状态变更为:充值成功");
                //logs.Add(new DepositPayOrderRecordLog
                //{
                //    Operation = desc,
                //    UpdateTime = DateTime.Now,
                //    Updator = ""
                //});
                //await depositPayRepo.FindOneAndUpdateAsync(DepositPayListRepo.Filter.Where(e => e.ID == depositOrder.ID), DepositPayListRepo.Update
                //      .Set(e => e.Status, Mc.Custom.Enum.Deposit.DepositPayStatus.Success)
                //      .Set(e => e.Logs, logs)
                //      .Set(e => e.PayTime, DateTime.Now)
                //      .Set(e => e.PayChannel, Mc.Mall.Enum.PayType.NoSelect)
                //      .Set(e => e.UpdateTime, DateTime.Now));

                res.Code = (int)CodeEnum.Error;
                res.Message = giftcard.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : giftcard.Message;
                return res;

            }
            catch (Exception)
            {

                //desc = string.Format("业务系统 ---> 礼品卡充值成功，订单状态变更为:充值失败（已退款）--->{0}", giftcard.Message);
                //logs.Add(new DepositPayOrderRecordLog
                //{
                //    Operation = desc,
                //    UpdateTime = DateTime.Now,
                //    Updator = ""
                //});
                //await depositPayRepo.FindOneAndUpdateAsync(DepositPayListRepo.Filter.Where(e => e.ID == depositOrder.ID), DepositPayListRepo.Update
                //       .Set(e => e.Status, Mc.Custom.Enum.Deposit.DepositPayStatus.Success)
                //      .Set(e => e.Logs, logs)
                //      .Set(e => e.PayTime, DateTime.Now)
                //      .Set(e => e.PayChannel, Mc.Mall.Enum.PayType.NoSelect)
                //      .Set(e => e.UpdateTime, DateTime.Now));

                res.Code = (int)CodeEnum.Error;
                res.Message = giftcard.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : giftcard.Message;

                return res;

            }


            #endregion


        }

        #endregion

        #region 退款
        public async Task<ContractModel.ResponseModel<DepositPayModel>> DepositRechargeRefund(DepositPay order)
        {
            var res = new ContractModel.ResponseModel<DepositPayModel>();
            //查订单 
            var filter = DepositPayListRepo.Filter.Where(e => e.OrderNo == order.OrderNo && e.MallID == order.MallID && e.UID == order.UID);
            var refundOrderID = "CZ_refund_" + order.OrderNo;
            var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
            {
                Amount = (decimal)order.PayMoney,
                OperatorUserId = order.UID,
                OrderNo = order.PayOrderID,
                RefundDes = "充值失败",
                RefundNo = refundOrderID
            });
            if (refundRes.Code == 1)
            {
                order.Status = Enum.Deposit.DepositPayStatus.Refunding;
                order.UpdateTime = DateTime.Now;
                order.refundOrderID = refundOrderID;
                order.Logs.Add(new DepositPayOrderRecordLog()
                {
                    Operation = "业务系统 ---> 自动退款创建退款单成功",
                    UpdateTime = DateTime.Now,
                    UpdatorID = order.UID
                });
                await depositPayRepo.UpdateOneAsync(filter, order);
                res.Code = CodeEnum.Success.GetValue();
                res.Message = "退款单创建成功";
                return res;
            }
            else
            {
                order.Status = Enum.Deposit.DepositPayStatus.RefundFail;
                order.UpdateTime = DateTime.Now;
                order.Logs.Add(new DepositPayOrderRecordLog()
                {
                    Operation = $"业务系统--->自动退款创建退款单失败,{refundRes.Message}",
                    UpdateTime = DateTime.Now,
                    UpdatorID = order.UID
                });
                await depositPayRepo.UpdateOneAsync(filter, order);
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "退款单创建失败-" + refundRes.Message;
                return res;
            }

        }
        #endregion

        #region 支付回调/退款回调
        /// <summary>
        /// 支付回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayDepositOrderNotify(AppPayNotify notify)
        {
            var result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            var order = await depositPayRepo.GetAsync(e => e.OrderNo == notify.OrderNo && e.PayOrderID == notify.PayOrderId);
            string desc = string.Empty;
            if (order == null)
            {
                desc = string.Format("支付中心 ---> 订单号:{0},支付单号:{1}的待支付的订单未找到", notify.OrderNo, notify.PayOrderId);
                result.Code = 0;
                result.Message = desc;
                return result;
            }

            if (order.Status != Enum.Deposit.DepositPayStatus.WaitPay)
            {
                desc = string.Format("支付中心 ---> 订单号:{0},支付单号:{1},订单状态不是待支付状态", notify.OrderNo, notify.PayOrderId);
                result.Code = 1;
                result.Message = desc;
                return result;
            }

            if (order.PayMoney != (double)notify.Amount)
            {
                desc = string.Format("支付中心 ---> 支付完成,但订单支付金额{0}不等于订单金额{1}", notify.Amount, order.PayMoney);
                order.Logs.Add(new DepositPayOrderRecordLog
                {
                    Operation = desc,
                    UpdateTime = DateTime.Now,
                    Updator = "支付回调"
                });
                await depositPayRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.Logs, order.Logs));
                result.Code = 1;
                result.Message = desc;
                return result;
            }

            order.Logs.Add(new DepositPayOrderRecordLog
            {
                Operation = "支付中心 ---> 支付完成,订单状态变更内容变更为:已支付待充值",
                UpdateTime = DateTime.Now,
                Updator = "支付回调"
            });

            var u_order = await depositPayRepo.FindOneAndUpdateAsync(x => x.ID == order.ID
                && x.Status == Enum.Deposit.DepositPayStatus.WaitPay, x => x.Set(u => u.Status, Mc.Custom.Enum.Deposit.DepositPayStatus.PaySuccess)
                .Set(u => u.PaymentTime, notify.PaymentTime) //增加支付时间，与充值时间的区分开
                .Set(u => u.PayChannel, (Mc.Mall.Enum.PayType)notify.PayChannel));


            if (u_order == null)
            {
                desc = string.Format("支付中心 ---> 订单号:{0},支付单号:{1},订单状态不是待支付状态", notify.OrderNo, notify.PayOrderId);
                result.Code = 1;
                result.Message = desc;
                return result;
            }

            var payChannel = (Mc.Mall.Enum.PayType)notify.PayChannel;


            string paytype = "Other";
            if (payChannel == Mall.Enum.PayType.AliPay || payChannel == Mall.Enum.PayType.AliPayWap || payChannel == Mall.Enum.PayType.AliAppPay || payChannel == Mall.Enum.PayType.AliWapPay || payChannel == Mall.Enum.PayType.AliNoSec || payChannel == Mall.Enum.PayType.AliJsPay)
            {
                paytype = "AliPay";
            }
            else if (payChannel == Mall.Enum.PayType.MpPay || payChannel == Mall.Enum.PayType.WeixinPay || payChannel == Mall.Enum.PayType.WftWx || payChannel == Mall.Enum.PayType.WxNoSec || payChannel == Mall.Enum.PayType.WxMin)
            {
                paytype = "WeiXin";
            }
            else if (payChannel == Mall.Enum.PayType.UnionPay || payChannel == Mall.Enum.PayType.UnionPayControl || payChannel == Mall.Enum.PayType.UnionPayAllWay || payChannel == Mall.Enum.PayType.UmsWxPay)
            {
                paytype = "Unionpay";
            }


            var RecommenderNo = order.RecommenderNo;
            //支付，成功之后进行第三方增加金额
            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = order.MallID,
                Method = "AccountRecharge",
                Args = new List<string> { order.CardNo, order.OrderNo, order.PayMoney.ToString(), paytype, "", notify.PaymentTime.ToString("yyyy-MM-dd HH:mm:ss"), "", "mallcoo", RecommenderNo }
            })).ConfigureAwait(false);
            // 充值接口超时
            if (member.Code == -1)
            {
                // 查询是否充值成功
                var record = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = order.MallID,
                    Method = "getRechargeRecord",
                    Args = new List<string> { order.OrderNo }
                })).ConfigureAwait(false);
                if (record.Code != 1)
                {
                    desc = string.Format("业务系统 ---> 支付完成,但充值失败且查询充值记录失败，订单状态变更为:已支付充值失败（待退款）--->{0}--->{1}", record.Message, payChannel.Description());
                    await RechargeFail(desc, order, notify);

                    result.Code = 0;
                    result.Message = desc;
                    return result;
                }
                else
                {
                    //查询一下最新的余额
                   var aomunt = await GetDepositAomunt(new DepositRequest() { CardNo = order.CardNo });
                    if (aomunt.Code == 1 && aomunt.Data > 0)
                    {
                        order.Balance = (double)aomunt.Data;
                    }
                    desc = string.Format("业务系统 ---> 查询充值记录成功，订单状态变更为:充值成功");
                    await RechargeSuccess(desc, order, notify);
                    result.Code = 1;
                    return result;
                }
            }
            // 充值接口失败
            if (member.Code != 1)
            {
                desc = string.Format("业务系统 ---> 支付完成,但充值失败，订单状态变更为:已支付充值失败（待退款）--->{0}--->{1}", member.Message, payChannel.Description());
                await RechargeFail(desc, order, notify);

                result.Code = 0;
                result.Message = desc;
                return result;
            }

            var memberRes = Newtonsoft.Json.JsonConvert.DeserializeObject<AccountRechargeModel>(member.Data);
            if (memberRes != null && memberRes.data != null && memberRes.data.BALANCEAMOUNT > 0)
            {
                order.Balance = (double)memberRes.data.BALANCEAMOUNT;
            }
            desc = string.Format("业务系统 ---> 充值成功，订单状态变更为:充值成功");
            await RechargeSuccess(desc, order, notify);

            result.Code = 1;
            return result;

        }

        /// <summary>
        /// 充值失败处理
        /// </summary>
        /// <param name="failDesc"></param>
        /// <param name="depositPay"></param>
        /// <param name="payNotify"></param>
        /// <returns></returns>
        private async Task RechargeFail(string failDesc, DepositPay depositPay, AppPayNotify payNotify)
        {
            depositPay.Logs.Add(new DepositPayOrderRecordLog
            {
                Operation = failDesc,
                UpdateTime = DateTime.Now,
                Updator = ""
            });

            var s_order = await depositPayRepo.FindOneAndUpdateAsync(DepositPayListRepo.Filter.Where(e => e.ID == depositPay.ID), DepositPayListRepo.Update
              .Set(e => e.PaymentPlatformTradeNo, payNotify.TransactionId)
              .Set(e => e.Status, Mc.Custom.Enum.Deposit.DepositPayStatus.Refunding)
              .Set(e => e.Logs, depositPay.Logs)
              .Set(e => e.PayTime, DateTime.Now)
              .Set(e => e.PayChannel, (Mc.Mall.Enum.PayType)payNotify.PayChannel).Set(e => e.UpdateTime, DateTime.Now));

            if (s_order != null)
            {
                //自动退款操作
                await DepositRechargeRefund(s_order);
            }
            else
            {
                //自动退款操作
                await DepositRechargeRefund(depositPay);
            }
        }

        /// <summary>
        ///充值成功
        /// </summary>
        /// <param name="depositPay"></param>
        /// <param name="payNotify"></param>
        /// <returns></returns>
        private async Task RechargeSuccess(string sucDesc, DepositPay depositPay, AppPayNotify payNotify)
        {
            depositPay.Logs.Add(new DepositPayOrderRecordLog
            {
                Operation = sucDesc,
                UpdateTime = DateTime.Now,
                Updator = ""
            });

            depositPay = await depositPayRepo.FindOneAndUpdateAsync(DepositPayListRepo.Filter.Where(e => e.ID == depositPay.ID), DepositPayListRepo.Update
                  .Set(e => e.PaymentPlatformTradeNo, payNotify.TransactionId)
                  .Set(e => e.Status, Mc.Custom.Enum.Deposit.DepositPayStatus.Success)
                  .Set(e => e.Balance, depositPay.Balance)//2021.9.3，增加 更新 充值订单表中的余额
                  .Set(e => e.Logs, depositPay.Logs)
                  .Set(e => e.PayTime, DateTime.Now)
                  .Set(e => e.PayChannel, (Mc.Mall.Enum.PayType)payNotify.PayChannel)
                  .Set(e => e.UpdateTime, DateTime.Now));

            //订单编号、会员卡号、手机号、支付时间、支付金额、充值时间、储值卡余额、充值方式、支付渠道，状态取充值成功、事件发生时间取充值时间。
            //充值成功 消息通知
            RechargeSuccessNotification(depositPay);

        }
        /// <summary>
        /// 充值成功 消息通知
        /// </summary>
        /// <param name="depositPay"></param>
        /// <returns></returns>
        private void RechargeSuccessNotification(DepositPay depositPay)
        {
            var message = new
            {
                MallID = depositPay.MallID,
                UID = depositPay.UID,
                OrderNo = depositPay.OrderNo,//订单编号
                CardNo = depositPay.CardNo,
                Mobile = depositPay.Mobile,
                PaymentTime = depositPay.PaymentTime,//支付时间(支付中心支付)
                PayMoney = depositPay.PayMoney,//支付金额
                PayTime = depositPay.PayTime,//充值时间
                Balance = depositPay.Balance,//储值卡余额
                PayType = depositPay.PayType,//充值方式: 1:礼品卡;  2:现金
                PayChannel = depositPay.PayChannel,//支付渠道，
                Status = depositPay.Status,// 1:充值成功
                CreateTime = depositPay.CreateTime // 充值订单创建时间
            };
            CustomRabbitClient.MQClient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(message),
                CustomRabbitClient.DepositRechargeSuccessRouteKey, CustomRabbitClient.EXCHANGE);

        }



        /// <summary>
        /// 退款 回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> RefundCallBackNotifyByPayCenter(AppRefundNotify notify)
        {
            var result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            if (string.IsNullOrEmpty(notify.RefundNo))
            {
                result.Code = 0;// CodeEnum.Fail.GetValue();
                result.Message = "无效的参数";
                return result;
            }
            var order = await depositPayRepo.GetAsync(DepositPayListRepo.Filter.Where(e => e.refundOrderID == notify.RefundNo));
            var desc = string.Empty;
            if (order == null)
            {
                desc = string.Format("退款单号为:{0}的退款订单未找到", notify.RefundNo);
                result.Code = 0;// CodeEnum.Fail.GetValue();
                result.Message = desc;
                return result;
            }
            if (notify.Success)
            {
                if (order.Status != Enum.Deposit.DepositPayStatus.Refunding)
                {
                    result.Code = 0;
                    result.Message = "订单状态不是退款中";
                    return result;
                }
                //未完成订单退款
                order.Status = Enum.Deposit.DepositPayStatus.Refunded;//退款成功标记

                order.UpdateTime = DateTime.Now;
                order.Logs.Add(new DepositPayOrderRecordLog()
                {
                    Operation = "支付中心 ---> 退款完成,收到支付中心退款结果通知，退款结果：成功",
                    UpdateTime = DateTime.Now,
                    Updator = "退款回调",
                });
                var config = await depositPayRepo.GetAsync(e => e.MallID == order.MallID);
                await depositPayRepo.UpdateOneAsync(DepositPayListRepo.Filter.Where(e => e.refundOrderID == notify.RefundNo), order);
            }
            else
            {
                var fail_body = Newtonsoft.Json.JsonConvert.SerializeObject(notify);
                desc = string.Format("退款失败,支付中心退款报文：{0}", fail_body);
                order.Status = Enum.Deposit.DepositPayStatus.RefundFail;
                order.UpdateTime = DateTime.Now;
                order.Logs.Add(new DepositPayOrderRecordLog()
                {
                    Operation = $"支付中心 ---> {desc}",
                    UpdateTime = DateTime.Now,
                    Updator = "退款回调",
                });
                await depositPayRepo.UpdateOneAsync(DepositPayListRepo.Filter.Where(e => e.refundOrderID == notify.RefundNo), order);
            }
            result.Code = 1;
            return result;
        }


        #endregion

        #endregion

        #region 电子券相关接口
        /// <summary>
        /// 根据会员号查询账户名下所有电子券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public async Task<DepositCouponResponse> GetElectronicCouponses(DepositCouponRequest request)
        {
            var res = new DepositCouponResponse();

            #region UID 换 卡号
            var cardResponse = await GetUserCardNoByUID(request.MallID, request.UID);
            if (cardResponse.Code != 1)
            {
                res.Code = cardResponse.Code;
                res.Message = cardResponse.Message;
                return res;
            }
            request.CardNo = cardResponse.Data;
            //request.CardNo = "20210000000052";

            if (string.IsNullOrEmpty(request.CardNo))
            {
                res.Code = 0;
                res.Message = "未查到当前用户会员卡信息";
                return res;
            }
            #endregion

            var qrCode = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "getElectronicCouponses",
                Args = new List<string> { request.CardNo }
            })).ConfigureAwait(false);

            if (qrCode.Code != 1)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = qrCode.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : qrCode.Message;
                return res;
            }
            try
            {
                var qrRes = Newtonsoft.Json.JsonConvert.DeserializeObject<List<DepositCouponModel>>(qrCode.Data);
                if (qrRes != null)
                {
                    res.Data = qrRes;
                }
                res.Code = 1;
                return res;

            }
            catch (Exception)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = qrCode.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : qrCode.Message;
                return res;
            }
        }
        /// <summary>
        ///  提供线上电子券核销码生成
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DepositCouponSaleIDResponse> GetElectronicCouponseQRCode(DepositCouponRequest request)
        {
            var res = new DepositCouponSaleIDResponse();

            #region 参数验证
            if (string.IsNullOrEmpty(request.CouponNo))
            {
                res.Code = 0;
                res.Message = "参数错误";
                return res;
            }
            #endregion

            #region UID 换 卡号
            var cardResponse = await GetUserCardNoByUID(request.MallID, request.UID);
            if (cardResponse.Code != 1)
            {
                res.Code = cardResponse.Code;
                res.Message = cardResponse.Message;
                return res;
            }
            request.CardNo = cardResponse.Data;
            //request.CardNo = "20210000000052";

            if (string.IsNullOrEmpty(request.CardNo))
            {
                res.Code = 0;
                res.Message = "未查到当前用户会员卡信息";
                return res;
            }
            #endregion


            //储值卡二维码
            var qrCode = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "getElectronicCouponseQRCode",
                Args = new List<string> { request.CardNo, request.CouponNo }
            })).ConfigureAwait(false);

            if (qrCode.Code != 1)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = qrCode.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : qrCode.Message;
                return res;
            }
            try
            {
                var qrRes = Newtonsoft.Json.JsonConvert.DeserializeObject<List<DepositCouponSaleIDModel>>(qrCode.Data);
                if (qrRes != null)
                {
                    res.Data = qrRes;
                }

                res.Code = 1;
                return res;

            }
            catch (Exception)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = qrCode.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : qrCode.Message;
                return res;
            }

        }
        /// <summary>
        ///  电子券赠送
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DepositCouponResponse> ElectronicCouponseGive(DepositCouponRequest request)
        {
            var res = new DepositCouponResponse();

            #region 参数验证
            if (string.IsNullOrEmpty(request.RecipientMobile) || string.IsNullOrEmpty(request.CouponNo))
            {
                res.Code = 0;
                res.Message = "参数错误";
                return res;
            }
            #endregion

            #region UID 换 卡号
            var cardResponse = await GetUserCardNoByUID(request.MallID, request.UID);
            if (cardResponse.Code != 1)
            {
                res.Code = cardResponse.Code;
                res.Message = cardResponse.Message;
                return res;
            }
            request.CardNo = cardResponse.Data;
            //request.CardNo = "20210000000052";

            if (string.IsNullOrEmpty(request.CardNo))
            {
                res.Code = 0;
                res.Message = "未查到当前用户会员卡信息";
                return res;
            }
            #endregion

            #region 验证被赠送会员 身份
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, Mobile = request.RecipientMobile };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code != 1)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }
            #endregion
            string clientSystemTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");// HH:mm:ss

            request.RecipientCardNo = mallCardRes.Data.CardNo;
            var qrCode = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "electronicCouponseGive",
                Args = new List<string> { request.CardNo, request.CouponNo, request.RecipientCardNo, clientSystemTime }
            })).ConfigureAwait(false);

            if (qrCode.Code != 1)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = qrCode.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : qrCode.Message;
                return res;
            }

            res.Code = 1;
            return res;
        }
        /// <summary>
        ///  扫码领券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DepositCouponResponse> ScanCodeCollectLectronicCouponse(DepositCouponRequest request)
        {
            var res = new DepositCouponResponse();

            #region UID 换 卡号
            var cardResponse = await GetUserCardNoByUID(request.MallID, request.UID);
            if (cardResponse.Code != 1)
            {
                res.Code = cardResponse.Code;
                res.Message = cardResponse.Message;
                return res;
            }
            request.CardNo = cardResponse.Data;

            if (string.IsNullOrEmpty(request.CardNo))
            {
                res.Code = 0;
                res.Message = "未查到当前用户会员卡信息";
                return res;
            }
            #endregion
            string clientSystemTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");// HH:mm:ss

            var qrCode = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "scanCodeCollectLectronicCouponse",
                Args = new List<string> { request.BatchID, request.CardNo, clientSystemTime }
            })).ConfigureAwait(false);

            if (qrCode.Code != 1)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = qrCode.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : qrCode.Message;
                return res;
            }

            res.Code = 1;
            return res;
        }

        #endregion

        #region 红包相关接口
        /// <summary>
        /// 红包充值
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<DepositPayModel>> RedEnvelopeRecharge(DepositRedEnvelopeRequest request)
        {
            var res = new ContractModel.ResponseModel<DepositPayModel>();

            #region 验证入参
            if (string.IsNullOrEmpty(request.CallbackUrl) || request.Amount <= 0)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "无效的参数";
                return res;
            }
            #endregion

            var mallcard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
            });
            if (mallcard.Code != 1)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = mallcard.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : mallcard.Message;
                return res;
            }

            #region 创建订单
            // 生成订单号
            var orderNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("DepositRedEnvelopePay", "OrderNo", request.MallID);
            var logs = new List<DepositPayOrderRecordLog> {
                new DepositPayOrderRecordLog {
                    Operation = "业务系统 ---> 用户充值，成功创建发红包充值订单",
                    UpdateTime = DateTime.Now,
                    //Updator = cardRes.Data.UserName,
                    UpdatorID = request.UID
                }
            };
            // 生成订单
            var depositOrder = new DepositRedEnvelopePay
            {
                PayMoney = (double)request.Amount,
                CardNo = mallcard.Data.CardNo,
                CreateTime = DateTime.Now,
                MallID = request.MallID,
                Mobile = mallcard.Data.Mobile,
                OrderNo = "RE" + orderNo,
                UID = request.UID,
                Status = Mc.Custom.Enum.Deposit.DepositRedEnvelopePayStatus.WaitPay,
                UpdateTime = DateTime.Now,
                Logs = logs,
            };
            await depositRedEnvelopePayRepo.InsertAsync(depositOrder);
            #endregion

            #region 创建支付订单
            var payOrder = new PayOrderRequest
            {
                OrderNo = depositOrder.OrderNo,
                Amount = (decimal)depositOrder.PayMoney,
                MallId = request.MallID,
                OrderDes = string.Format("红包充值{0}元", depositOrder.PayMoney),
                UserId = depositOrder.UID,
                ExpireMintues = 15,//订单过期时间
                PayTarget = 20,//后台配置的值 应用ID
                ReturnUrl = request.CallbackUrl + depositOrder.OrderNo,
                CreateTime = DateTime.Now,
            };
            var createPayOrder = await PayService.Instance.CreatePayOrderAsync(payOrder);
            if (createPayOrder.Code != 1)
            {
                // 创建支付中心支付单
                depositOrder.Logs.Add(new DepositPayOrderRecordLog
                {
                    Operation = $"业务系统 ---> 创建支付中心支付单失败，{createPayOrder.Message},订单状态变更为:订单关闭",
                    UpdateTime = DateTime.Now,
                    //Updator = cardRes.Data.UserName,
                    UpdatorID = request.UID
                });
                depositOrder.Status = Mc.Custom.Enum.Deposit.DepositRedEnvelopePayStatus.Cancel;

                await depositRedEnvelopePayRepo.FindOneAndUpdateAsync(x => x.ID == depositOrder.ID, x => x.Set(u => u.Status, depositOrder.Status)
                          .Set(u => u.Logs, depositOrder.Logs));

                res.Code = createPayOrder.Code;
                res.Message = createPayOrder.Message;
                return res;
            }
            depositOrder.Logs.Add(new DepositPayOrderRecordLog
            {
                Operation = "业务系统 ---> 创建支付订单成功，订单状态变更为:待支付",
                UpdateTime = DateTime.Now,
                //Updator = cardRes.Data.UserName,
                UpdatorID = request.UID
            });
            depositOrder.PayOrderID = createPayOrder.Data.PayOrderId;
            depositOrder.Status = Mc.Custom.Enum.Deposit.DepositRedEnvelopePayStatus.WaitPay;

            #endregion
            await depositRedEnvelopePayRepo.FindOneAndUpdateAsync(x => x.ID == depositOrder.ID, x => x.Set(u => u.PayOrderID, depositOrder.PayOrderID)
                        .Set(u => u.Status, depositOrder.Status)
                        .Set(u => u.Logs, depositOrder.Logs));
            res.Data = new DepositPayModel
            {
                OrderID = depositOrder.ID,
                PayOrderID = depositOrder.PayOrderID,
                Amount = (decimal)depositOrder.PayMoney,
                OrderNo = depositOrder.OrderNo
            };
            return res;

        }

        /// <summary>
        /// （发红包）先支付中心充值
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //
        public async Task<ContractModel.ResponseModel<string>> HandOutRedEnvelope(DepositRedEnvelopeRequest request)
        {
            var res = new ContractModel.ResponseModel<string>();

            #region 验证入参
            if (string.IsNullOrEmpty(request.OrderNo))
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "无效的参数";
                return res;
            }
            #endregion
            //根据单号 查询 充值订单 (支付成功，才可以发红包)
            var filter = DepositRedEnvelopePayListRepo.Filter.Where(e => e.OrderNo == request.OrderNo && e.MallID == request.MallID);
            //拿到订单 
            var order = await depositRedEnvelopePayRepo.GetAsync(filter);

            if (order == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "当前订单不存在";
                return res;
            }
            if (order.Status == Enum.Deposit.DepositRedEnvelopePayStatus.WaitPay)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "当前订单待支付";
                return res;
            }
            if (order.Status != Enum.Deposit.DepositRedEnvelopePayStatus.Success)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "当前订单状态异常";
                return res;
            }
            #region UID 换 卡号
            //var cardResponse = await GetUserCardNoByUID(request.MallID, request.UID);
            //if (cardResponse.Code != 1)
            //{
            //    res.Code = cardResponse.Code;
            //    res.Message = cardResponse.Message;
            //    return res;
            //}
            //request.CardNo = cardResponse.Data;
            ////request.CardNo = "20210000000052";

            //if (string.IsNullOrEmpty(request.CardNo))
            //{
            //    res.Code = 0;
            //    res.Message = "未查到当前用户会员卡信息";
            //    return res;
            //}
            #endregion

            string clientSystemTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");// HH:mm:ss
            request.Type = "01";
            var handOut = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "handOutRedEnvelope",
                Args = new List<string> { order.CardNo, request.Type, order.PayMoney.ToString(), clientSystemTime, "24:00:00" }
            })).ConfigureAwait(false);

            string desc = string.Empty;
            if (handOut.Code != (int)CodeEnum.Success)
            {
                desc = string.Format("业务系统 ---> 支付完成,发红包失败，订单状态变更为:已支付 发红包失败（待退款）--->{0}", handOut.Message);
                order.Logs.Add(new DepositPayOrderRecordLog
                {
                    Operation = desc,
                    UpdateTime = DateTime.Now,
                    Updator = ""
                });

                var s_order = await depositRedEnvelopePayRepo.FindOneAndUpdateAsync(DepositRedEnvelopePayListRepo.Filter.Where(e => e.ID == order.ID), DepositRedEnvelopePayListRepo.Update
                  .Set(e => e.Status, Mc.Custom.Enum.Deposit.DepositRedEnvelopePayStatus.Refunding)
                  .Set(e => e.Logs, order.Logs)
                  .Set(e => e.RedEnvelopeTime, DateTime.Now)
                  .Set(e => e.UpdateTime, DateTime.Now));

                // 发红包失败 自动退款操作
                await DepositRedEnvelopeRechargeRefund(s_order);

                res.Code = 0;
                res.Message = desc;
                return res;
            }

            desc = string.Format("业务系统 ---> 红包发放成功，订单状态变更为:成功");
            order.Logs.Add(new DepositPayOrderRecordLog
            {
                Operation = desc,
                UpdateTime = DateTime.Now,
                Updator = ""
            });
            await depositRedEnvelopePayRepo.FindOneAndUpdateAsync(DepositRedEnvelopePayListRepo.Filter.Where(e => e.ID == order.ID), DepositRedEnvelopePayListRepo.Update
                  .Set(e => e.RedEnvelopeID, handOut.Data) //红包ID 入表
                  .Set(e => e.Status, Mc.Custom.Enum.Deposit.DepositRedEnvelopePayStatus.HandOutSuccess)
                  .Set(e => e.Logs, order.Logs)
                  .Set(e => e.RedEnvelopeTime, DateTime.Now)
                  .Set(e => e.UpdateTime, DateTime.Now));

            res.Data = handOut.Data;
            res.Code = 1;
            return res;

        }
        /// <summary>
        /// //(领红包）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public async Task<DepositRedEnvelopeResponse> ReceiveRedEnvelope(DepositRedEnvelopeRequest request)
        {
            var res = new DepositRedEnvelopeResponse();

            #region 验证入参
            if (string.IsNullOrEmpty(request.RedEnvelopeID))
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "无效的参数";
                return res;
            }
            #endregion

            #region 查询红包订单
            //根据红包ID， 查询 红包充值订单 (有订单，本人红包)
            var filter = DepositRedEnvelopePayListRepo.Filter.Where(e => e.MallID == request.MallID && e.RedEnvelopeID == request.RedEnvelopeID);
            //拿到订单 
            var order = await depositRedEnvelopePayRepo.GetAsync(filter);
            if (order == null)
            {
                res.Code = 0;
                res.Message = "红包不存在";
                return res;
            }
            #endregion

            #region 验证红包是否本人发出
            if (order.UID == request.UID)
            {
                res.Code = 0;
                res.Message = "无法领取本人发出的红包";
                return res;
            }
            #endregion

            #region 验证红包状态
            //红包充值订单列表中 发出人 会员ID
            var statusData = await GetRedEnvelopeStatus(new DepositRedEnvelopeRequest() { MallID = request.MallID, RedEnvelopeID = request.RedEnvelopeID, CardNo = order.CardNo });
            if (statusData.Code == 1 && statusData.Data != null && statusData.Data.Count > 0)
            {
                var statusModel = statusData.Data[0];
                if (statusModel.Status != "00")
                {
                    //不可领取
                    res.Code = 0;
                    switch (statusModel.Status)
                    {
                        case "01":
                            res.Message = "红包已领取";
                            break;
                        case "02":
                            res.Message = "红包退款中";
                            break;
                        case "03":
                            res.Message = "红包已退款";
                            break;
                    }
                    return res;
                }
            }
            else
            {
                res.Code = 0;
                res.Message = statusData.Message;
                return res;
            }
            #endregion

            #region UID 换 卡号
            //获取红包领取人 会员卡号
            var cardResponse = await GetUserCardNoByUID(request.MallID, request.UID);
            if (cardResponse.Code != 1)
            {
                res.Code = cardResponse.Code;
                res.Message = cardResponse.Message;
                return res;
            }
            request.CardNo = cardResponse.Data;
            //request.CardNo = "20210000000052";

            if (string.IsNullOrEmpty(request.CardNo))
            {
                res.Code = 0;
                res.Message = "未查到当前用户会员卡信息";
                return res;
            }
            #endregion


            string clientSystemTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");// HH:mm:ss
            var qrCode = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "receiveRedEnvelope",
                Args = new List<string> { request.RedEnvelopeID, request.CardNo, clientSystemTime }
            })).ConfigureAwait(false);

            if (qrCode.Code != 1)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = qrCode.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : qrCode.Message;
                return res;
            }

            res.Code = 1;
            return res;

        }

        /// <summary>
        /// //(领商场红包）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public async Task<DepositRedEnvelopeResponse> ReceiveRedEnvelopeByMall(DepositRedEnvelopeByMallRequest request)
        {
            var res = new DepositRedEnvelopeResponse();

            #region 验证入参
            if (string.IsNullOrEmpty(request.BatchID))
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "无效的参数";
                return res;
            }
            #endregion
            #region UID 换 卡号
            var cardResponse = await GetUserCardNoByUID(request.MallID, request.UID);
            if (cardResponse.Code != 1)
            {
                res.Code = cardResponse.Code;
                res.Message = cardResponse.Message;
                return res;
            }
            request.CardNo = cardResponse.Data;
            //request.CardNo = "20210000000052";

            if (string.IsNullOrEmpty(request.CardNo))
            {
                res.Code = 0;
                res.Message = "未查到当前用户会员卡信息";
                return res;
            }
            #endregion

            string clientSystemTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");// HH:mm:ss
            var qrCode = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "HandOutRedEnvelopeByMall",
                Args = new List<string> { request.BatchID, request.CardNo, clientSystemTime }
            })).ConfigureAwait(false);

            if (qrCode.Code != 1)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = qrCode.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : qrCode.Message;
                return res;
            }

            res.Code = 1;
            return res;

        }


        /// <summary>
        /// (红包退款成功后，通知第三方）（支付中心退款 成功回调 触发）
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="redEnvelopeID"></param>
        /// <returns></returns>
        public async Task<DepositRedEnvelopeResponse> RedEnvelopeRefundSuccess(DepositRedEnvelopePay orderPay)
        {
            var res = new DepositRedEnvelopeResponse();
            // 
            var refundData = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = orderPay.MallID,
                Method = "redEnvelopeRefund", //mallcoo 退款成功后，通知第三方
                Args = new List<string> { orderPay.RedEnvelopeID }
            })).ConfigureAwait(false);

            // 接口超时，查询红包状态
            if (refundData.Code == -1)
            {
                orderPay.Logs.Add(new DepositPayOrderRecordLog()
                {
                    Operation = "业务系统 ---> 红包过期，退款成功，通知第三方退款结果超时；",
                    UpdateTime = DateTime.Now,
                    Updator = "退款结果通知",
                });

                var statusData = await GetRedEnvelopeStatus(new DepositRedEnvelopeRequest() { MallID = orderPay.MallID, RedEnvelopeID = orderPay.RedEnvelopeID, CardNo = orderPay.CardNo });
                if (statusData.Code == 1 && statusData.Data != null && statusData.Data.Count > 0)
                {
                    var statusModel = statusData.Data[0];
                    if (statusModel.Status == "00")
                    {
                        //未领取，再次通知
                        var newRefundData = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                        {
                            MallID = orderPay.MallID,
                            Method = "redEnvelopeRefund", //mallcoo 退款成功后，通知第三方
                            Args = new List<string> { orderPay.RedEnvelopeID }
                        })).ConfigureAwait(false);

                        if (newRefundData.Code != 1)
                        {
                            string desc = string.Format("业务系统 ---> 红包过期，退款成功，二次通知第三方退款结果，通知失败--{0}", newRefundData.Message);
                            orderPay.Logs.Add(new DepositPayOrderRecordLog()
                            {
                                Operation = desc,
                                UpdateTime = DateTime.Now,
                                Updator = "退款结果通知",
                            });
                            //await depositRedEnvelopePayRepo.UpdateOneAsync(DepositRedEnvelopePayListRepo.Filter.Where(e => e.ID == orderPay.ID), orderPay);

                            await depositRedEnvelopePayRepo.FindOneAndUpdateAsync(DepositRedEnvelopePayListRepo.Filter.Where(e => e.ID == orderPay.ID), DepositRedEnvelopePayListRepo.Update
                                       .Set(e => e.Logs, orderPay.Logs)
                                       .Set(e => e.UpdateTime, DateTime.Now));



                            res.Code = (int)CodeEnum.Error;
                            res.Message = desc;
                            return res;
                        }
                        orderPay.Logs.Add(new DepositPayOrderRecordLog()
                        {
                            Operation = "业务系统 ---> 红包过期，退款成功，二次通知第三方退款结果，通知成功！",
                            UpdateTime = DateTime.Now,
                            Updator = "退款结果通知",
                        });
                        //await depositRedEnvelopePayRepo.UpdateOneAsync(DepositRedEnvelopePayListRepo.Filter.Where(e => e.ID == orderPay.ID), orderPay);

                        await depositRedEnvelopePayRepo.FindOneAndUpdateAsync(DepositRedEnvelopePayListRepo.Filter.Where(e => e.ID == orderPay.ID), DepositRedEnvelopePayListRepo.Update
                                   .Set(e => e.Logs, orderPay.Logs)
                                   .Set(e => e.UpdateTime, DateTime.Now));

                        res.Code = 1;
                        res.Message = "业务系统 ---> 红包过期，退款成功，二次通知第三方退款结果，通知成功！";
                        return res;
                    }
                }


                res.Code = -1;
                res.Message = "业务系统 ---> 红包过期，退款成功，通知第三方退款结果超时；";
                return res;
            }

            if (refundData.Code != 1)
            {
                string desc = string.Format("业务系统 ---> 红包过期，退款成功，通知第三方退款结果，通知失败--{0}", refundData.Message);

                res.Code = (int)CodeEnum.Error;
                res.Message = desc;// refundData.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : refundData.Message;
                return res;
            }

            orderPay.Logs.Add(new DepositPayOrderRecordLog()
            {
                Operation = "业务系统 ---> 红包过期，退款成功，通知第三方退款结果，通知成功！",
                UpdateTime = DateTime.Now,
                Updator = "退款结果通知",
            });
            await depositRedEnvelopePayRepo.FindOneAndUpdateAsync(DepositRedEnvelopePayListRepo.Filter.Where(e => e.ID == orderPay.ID), DepositRedEnvelopePayListRepo.Update
                       .Set(e => e.Logs, orderPay.Logs)
                       .Set(e => e.UpdateTime, DateTime.Now));

            res.Code = 1;
            res.Message = "业务系统 ---> 红包过期，退款成功，通知第三方退款结果，通知成功！";
            return res;

        }

        /// <summary>
        /// //（查询红包状态）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public async Task<DepositRedEnvelopeResponse> GetRedEnvelopeStatus(DepositRedEnvelopeRequest request)
        {
            var res = new DepositRedEnvelopeResponse();

            #region UID 换 卡号
            //var cardResponse = await GetUserCardNoByUID(request.MallID, request.UID);
            //if (cardResponse.Code != 1)
            //{
            //    res.Code = cardResponse.Code;
            //    res.Message = cardResponse.Message;
            //    return res;
            //}
            //request.CardNo = cardResponse.Data;
            ////request.CardNo = "20210000000052";

            //if (string.IsNullOrEmpty(request.CardNo))
            //{
            //    res.Code = 0;
            //    res.Message = "未查到当前用户会员卡信息";
            //    return res;
            //}
            #endregion

            var qrCode = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "getRedEnvelopeStatus",
                Args = new List<string> { request.RedEnvelopeID, request.CardNo }
            })).ConfigureAwait(false);

            if (qrCode.Code != 1)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = qrCode.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : qrCode.Message;
                return res;
            }

            try
            {
                var qrRes = Newtonsoft.Json.JsonConvert.DeserializeObject<List<DepositRedEnvelopeModel>>(qrCode.Data);
                if (qrRes != null)
                {
                    res.Data = qrRes;
                }

                res.Code = 1;
                return res;

            }
            catch (Exception)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = qrCode.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : qrCode.Message;
                return res;
            }

        }

        /// <summary>
        /// 根据UID获取用户卡号
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetUserCardNoByUID(long mallID, long uid)
        {
            var res = new ContractModel.ResponseModel<string>();

            var mallCardReq = new MallCardGetRequest() { MallID = mallID, UserID = uid };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code == 1)
            {
                res.Data = mallCardRes.Data.CardNo;
                res.Code = 1;
                return res;
            }
            res.Code = mallCardRes.Code;
            res.Message = mallCardRes.Message;
            return res;
        }


        #region 红包-支付中心-充值回调

        DepositRedEnvelopePayListRepo depositRedEnvelopePayRepo => RepositoryContainer.Resolve<DepositRedEnvelopePayListRepo>();

        #region 退款
        /// <summary>
        /// 供 第三方调用，开放平台接口(丰泽验证红包过期，调用此接口通知mallcoo退款)
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.ResponseModel<string>> DepositRedEnvelopeRechargeRefundForOpen(DepositRedEnvelopeRequest request)
        {
            var res = new Service.ContractModel.ResponseModel<string>();
            // 要不要先验证 红包ID 红包状态 

            //根据红包ID 查询 充值订单 (支付成功，才可以发起退款)
            var filter = DepositRedEnvelopePayListRepo.Filter.Where(e => e.RedEnvelopeID == request.RedEnvelopeID && e.Status == Enum.Deposit.DepositRedEnvelopePayStatus.HandOutSuccess && e.MallID == request.MallID);
            //拿到订单 
            var order = await depositRedEnvelopePayRepo.GetAsync(filter);

            if (order == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "退款单创建失败-未查到可退款红包";
                return res;
            }
            //通过支付单号 发起退款
            var refundOrderID = "RE_refund_" + order.OrderNo;
            var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
            {
                Amount = (decimal)order.PayMoney,
                OperatorUserId = order.UID,
                OrderNo = order.PayOrderID,
                RefundDes = "红包过期",
                RefundNo = refundOrderID
            });
            if (order.Logs == null)
            {
                order.Logs = new List<DepositPayOrderRecordLog>();
            }
            if (refundRes.Code == 1)
            {
                order.Status = Enum.Deposit.DepositRedEnvelopePayStatus.Refunding;
                order.UpdateTime = DateTime.Now;
                order.RefundOrderID = refundOrderID;
                order.Logs.Add(new DepositPayOrderRecordLog()
                {
                    Operation = "业务系统 ---> 红包过期退款创建退款单成功",
                    UpdateTime = DateTime.Now,
                    UpdatorID = order.UID
                });
                //await depositRedEnvelopePayRepo.UpdateOneAsync(filter, order);

                await depositRedEnvelopePayRepo.FindOneAndUpdateAsync(DepositRedEnvelopePayListRepo.Filter.Where(e => e.ID == order.ID), DepositRedEnvelopePayListRepo.Update
                                   .Set(e => e.Status, Mc.Custom.Enum.Deposit.DepositRedEnvelopePayStatus.Refunding)
                                   .Set(e => e.Logs, order.Logs)
                                   .Set(e => e.RefundOrderID, order.RefundOrderID)
                                   .Set(e => e.UpdateTime, DateTime.Now));

                res.Code = CodeEnum.Success.GetValue();
                res.Message = "退款单创建成功";
                return res;
            }
            else
            {
                order.Status = Enum.Deposit.DepositRedEnvelopePayStatus.RefundFail;
                order.UpdateTime = DateTime.Now;
                order.Logs.Add(new DepositPayOrderRecordLog()
                {
                    Operation = $"业务系统--->红包过期退款创建退款单失败,{refundRes.Message}",
                    UpdateTime = DateTime.Now,
                    UpdatorID = order.UID
                });
                //await depositRedEnvelopePayRepo.UpdateOneAsync(filter, order);
                await depositRedEnvelopePayRepo.FindOneAndUpdateAsync(DepositRedEnvelopePayListRepo.Filter.Where(e => e.ID == order.ID), DepositRedEnvelopePayListRepo.Update
                   .Set(e => e.Status, Mc.Custom.Enum.Deposit.DepositRedEnvelopePayStatus.RefundFail)
                   .Set(e => e.Logs, order.Logs)
                   .Set(e => e.UpdateTime, DateTime.Now));

                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "退款单创建失败-" + refundRes.Message;
                return res;
            }

        }

        /// <summary>
        /// 主动退款 (发红包失败，向支付中心 发起退款)(主动退款成功，不用通知第三方)（通过订单中 红包ID 判断）
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<DepositPayModel>> DepositRedEnvelopeRechargeRefund(DepositRedEnvelopePay order)
        {
            var res = new ContractModel.ResponseModel<DepositPayModel>();

            var filter = DepositRedEnvelopePayListRepo.Filter.Where(e => e.OrderNo == order.OrderNo && e.MallID == order.MallID && e.UID == order.UID);
            var refundOrderID = "RE_refund_" + order.OrderNo;
            var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
            {
                Amount = (decimal)order.PayMoney,
                OperatorUserId = order.UID,
                OrderNo = order.PayOrderID,
                RefundDes = "红包发放失败",
                RefundNo = refundOrderID
            });
            if (refundRes.Code == 1)
            {
                order.Status = Enum.Deposit.DepositRedEnvelopePayStatus.Refunding;
                order.UpdateTime = DateTime.Now;
                order.RefundOrderID = refundOrderID;
                order.Logs.Add(new DepositPayOrderRecordLog()
                {
                    Operation = "业务系统 ---> 红包发放失败退款创建退款单成功",
                    UpdateTime = DateTime.Now,
                    UpdatorID = order.UID
                });
                //await depositRedEnvelopePayRepo.UpdateOneAsync(filter, order);
                await depositRedEnvelopePayRepo.FindOneAndUpdateAsync(DepositRedEnvelopePayListRepo.Filter.Where(e => e.ID == order.ID), DepositRedEnvelopePayListRepo.Update
                   .Set(e => e.Status, order.Status)
                   .Set(e => e.Logs, order.Logs)
                   .Set(e => e.RefundOrderID, order.RefundOrderID)
                   .Set(e => e.UpdateTime, DateTime.Now));

                res.Code = CodeEnum.Success.GetValue();
                res.Message = "退款单创建成功";
                return res;
            }
            else
            {
                order.Status = Enum.Deposit.DepositRedEnvelopePayStatus.RefundFail;
                order.UpdateTime = DateTime.Now;
                order.Logs.Add(new DepositPayOrderRecordLog()
                {
                    Operation = $"业务系统--->红包发放失败退款创建退款单失败,{refundRes.Message}",
                    UpdateTime = DateTime.Now,
                    UpdatorID = order.UID
                });
                //await depositRedEnvelopePayRepo.UpdateOneAsync(filter, order);
                await depositRedEnvelopePayRepo.FindOneAndUpdateAsync(DepositRedEnvelopePayListRepo.Filter.Where(e => e.ID == order.ID), DepositRedEnvelopePayListRepo.Update
                              .Set(e => e.Status, order.Status)
                              .Set(e => e.Logs, order.Logs)
                              .Set(e => e.UpdateTime, DateTime.Now));

                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "退款单创建失败-" + refundRes.Message;
                return res;
            }

        }

        #endregion

        #region 支付回调/退款回调
        /// <summary>
        /// 支付回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayDepositRedEnvelopeOrderNotifyByPayCenter(AppPayNotify notify)
        {
            var result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            var order = await depositRedEnvelopePayRepo.GetAsync(e => e.OrderNo == notify.OrderNo && e.PayOrderID == notify.PayOrderId);
            string desc = string.Empty;
            if (order == null)
            {
                desc = string.Format("支付中心 ---> 订单号:{0},支付单号:{1}的待支付的订单未找到", notify.OrderNo, notify.PayOrderId);
                result.Code = 0;
                result.Message = desc;
                return result;
            }

            if (order.Status != Enum.Deposit.DepositRedEnvelopePayStatus.WaitPay)
            {
                desc = string.Format("支付中心 ---> 订单号:{0},支付单号:{1},订单状态不是待支付状态", notify.OrderNo, notify.PayOrderId);
                result.Code = 1;
                result.Message = desc;
                return result;
            }

            if (order.PayMoney != (double)notify.Amount)
            {
                desc = string.Format("支付中心 ---> 支付完成,但订单支付金额{0}不等于订单金额{1}", notify.Amount, order.PayMoney);
                order.Logs.Add(new DepositPayOrderRecordLog
                {
                    Operation = desc,
                    UpdateTime = DateTime.Now,
                    Updator = "支付回调"
                });
                await depositRedEnvelopePayRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.Logs, order.Logs));
                result.Code = 1;
                result.Message = desc;
                return result;
            }

            order.Logs.Add(new DepositPayOrderRecordLog
            {
                Operation = "支付中心 ---> 支付完成,订单状态变更内容变更为:已支付成功",
                UpdateTime = DateTime.Now,
                Updator = "支付回调"
            });

            var u_order = await depositRedEnvelopePayRepo.FindOneAndUpdateAsync(x => x.ID == order.ID
                && x.Status == Enum.Deposit.DepositRedEnvelopePayStatus.WaitPay, x => x.Set(u => u.Status, Mc.Custom.Enum.Deposit.DepositRedEnvelopePayStatus.Success)
                .Set(u => u.PaymentTime, notify.PaymentTime)
                .Set(u => u.PayChannel, (Mc.Mall.Enum.PayType)notify.PayChannel));


            if (u_order == null)
            {
                desc = string.Format("支付中心 ---> 订单号:{0},支付单号:{1},订单状态不是待支付状态", notify.OrderNo, notify.PayOrderId);
                result.Code = 1;
                result.Message = desc;
                return result;
            }

            //var payChannel = (Mc.Mall.Enum.PayType)notify.PayChannel;

            //change 2021.1.21 支付成功，修改订单状态，前端触发发红包接口；
            await depositRedEnvelopePayRepo.FindOneAndUpdateAsync(DepositRedEnvelopePayListRepo.Filter.Where(e => e.ID == order.ID), DepositRedEnvelopePayListRepo.Update
                                           .Set(e => e.PaymentPlatformTradeNo, notify.TransactionId)
                                           //.Set(e => e.Status, Mc.Custom.Enum.Deposit.DepositRedEnvelopePayStatus.Success)
                                           .Set(e => e.Logs, order.Logs)
                                           //.Set(e => e.PayChannel, (Mc.Mall.Enum.PayType)notify.PayChannel)
                                           .Set(e => e.UpdateTime, DateTime.Now));

            result.Code = 1;
            return result;


            //支付，成功之后进行第三方发红包
            // 先支付，在发红包？？怎么发，收到支付中心回调通知在支付成功结果页发红包？这个时候，怎么将红包发给好友？（分享！！！领红包页面）

            //string clientSystemTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");// HH:mm:ss
            //var handOut = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            //{
            //    MallID = order.MallID,
            //    Method = "handOutRedEnvelope",
            //    Args = new List<string> { order.CardNo, "01", order.PayMoney.ToString(), clientSystemTime, "72:00:00" }
            //})).ConfigureAwait(false);

            //if (handOut.Code != (int)CodeEnum.Success)
            //{
            //    desc = string.Format("业务系统 ---> 支付完成,但充值失败，订单状态变更为:已支付 发红包失败（待退款）--->{0}--->{1}", handOut.Message, payChannel.Description());
            //    order.Logs.Add(new DepositPayOrderRecordLog
            //    {
            //        Operation = desc,
            //        UpdateTime = DateTime.Now,
            //        Updator = ""
            //    });

            //    var s_order = await depositRedEnvelopePayRepo.FindOneAndUpdateAsync(DepositRedEnvelopePayListRepo.Filter.Where(e => e.ID == order.ID), DepositRedEnvelopePayListRepo.Update
            //      .Set(e => e.PaymentPlatformTradeNo, notify.TransactionId)
            //      .Set(e => e.Status, Mc.Custom.Enum.Deposit.DepositRedEnvelopePayStatus.Refunding)
            //      .Set(e => e.Logs, order.Logs)
            //      .Set(e => e.RedEnvelopeTime, DateTime.Now)
            //      .Set(e => e.PayChannel, (Mc.Mall.Enum.PayType)notify.PayChannel).Set(e => e.UpdateTime, DateTime.Now));

            //    // 发红包失败 自动退款操作
            //    await DepositRedEnvelopeRechargeRefund(s_order);

            //    result.Code = 0;
            //    result.Message = desc;
            //    return result;
            //}

            //desc = string.Format("业务系统 ---> 红包发放成功，订单状态变更为:成功");
            //order.Logs.Add(new DepositPayOrderRecordLog
            //{
            //    Operation = desc,
            //    UpdateTime = DateTime.Now,
            //    Updator = ""
            //});
            //await depositRedEnvelopePayRepo.FindOneAndUpdateAsync(DepositRedEnvelopePayListRepo.Filter.Where(e => e.ID == order.ID), DepositRedEnvelopePayListRepo.Update
            //      .Set(e => e.PaymentPlatformTradeNo, notify.TransactionId)
            //      .Set(e => e.RedEnvelopeID, handOut.Data) //红包ID 入表
            //      .Set(e => e.Status, Mc.Custom.Enum.Deposit.DepositRedEnvelopePayStatus.Success)
            //      .Set(e => e.Logs, order.Logs)
            //      .Set(e => e.RedEnvelopeTime, DateTime.Now)
            //      .Set(e => e.PayChannel, (Mc.Mall.Enum.PayType)notify.PayChannel)
            //      .Set(e => e.UpdateTime, DateTime.Now));

            //result.Code = 1;
            //return result;

        }

        /// <summary>
        /// 退款 回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> RedEnvelopeRefundCallBackNotifyByPayCenter(AppRefundNotify notify)
        {
            var result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            if (string.IsNullOrEmpty(notify.RefundNo))
            {
                result.Code = 0;// CodeEnum.Fail.GetValue();
                result.Message = "无效的参数";
                return result;
            }
            var order = await depositRedEnvelopePayRepo.GetAsync(DepositRedEnvelopePayListRepo.Filter.Where(e => e.RefundOrderID == notify.RefundNo));
            var desc = string.Empty;
            if (order == null)
            {
                desc = string.Format("退款单号为:{0}的退款订单未找到", notify.RefundNo);
                result.Code = 0;// CodeEnum.Fail.GetValue();
                result.Message = desc;
                return result;
            }
            if (notify.Success)
            {
                if (order.Status != Enum.Deposit.DepositRedEnvelopePayStatus.Refunding)
                {
                    result.Code = 0;// CodeEnum.Fail.GetValue();
                    result.Message = "订单状态不是退款中";
                    return result;
                }
                //未完成订单退款
                order.Status = Enum.Deposit.DepositRedEnvelopePayStatus.Refunded;//退款成功标记

                order.UpdateTime = DateTime.Now;
                order.Logs.Add(new DepositPayOrderRecordLog()
                {
                    Operation = "支付中心 ---> 退款完成,收到支付中心退款结果通知，退款结果：成功",
                    UpdateTime = DateTime.Now,
                    Updator = "退款回调",
                });
                //var config = await depositRedEnvelopePayRepo.GetAsync(e => e.MallID == order.MallID);
                await depositRedEnvelopePayRepo.UpdateOneAsync(DepositRedEnvelopePayListRepo.Filter.Where(e => e.RefundOrderID == notify.RefundNo), order);

                //退款成功，验证当前订单 为红包超时退款，则通知第三方
                if (string.IsNullOrEmpty(order.RedEnvelopeID))
                {
                    // 没有红包ID，发红包失败退款,不做额外处理
                }
                else
                {
                    //红包超时未领取，退款成功，通知第三方
                    await RedEnvelopeRefundSuccess(order);
                }

            }
            else
            {
                var fail_body = Newtonsoft.Json.JsonConvert.SerializeObject(notify);
                desc = string.Format("退款失败,支付中心退款报文：{0}", fail_body);
                order.Status = Enum.Deposit.DepositRedEnvelopePayStatus.RefundFail;
                order.UpdateTime = DateTime.Now;
                order.Logs.Add(new DepositPayOrderRecordLog()
                {
                    Operation = $"支付中心 ---> {desc}",
                    UpdateTime = DateTime.Now,
                    Updator = "退款回调",
                });
                await depositRedEnvelopePayRepo.UpdateOneAsync(DepositRedEnvelopePayListRepo.Filter.Where(e => e.RefundOrderID == notify.RefundNo), order);
            }
            result.Code = 1;
            return result;
        }


        #endregion

        #endregion

        #endregion

        #region 订单周期任务
        /// <summary>
        /// 订单管理任务
        /// </summary>
        /// <returns></returns>
        public async Task RedEnvelopePayOrderManagerJob()
        {
            var createTime = DateTime.Now.AddHours(-1);
            try
            {
                var orderList = await depositRedEnvelopePayRepo.GetListAsync(o => o.MallID > 0 && o.CreateTime.HasValue && o.CreateTime.Value >= createTime && o.Status == Enum.Deposit.DepositRedEnvelopePayStatus.WaitPay);
                var tagTime = DateTime.Now.AddMinutes(-15);
                foreach (var order in orderList)
                {
                    //关闭逾期未支付订单
                    if (order.CreateTime < tagTime)
                    {
                        order.Status = Enum.Deposit.DepositRedEnvelopePayStatus.PayFail;
                        var log = new DepositPayOrderRecordLog()
                        {
                            Operation = $"业务系统 ---> 支付超时，订单状态变更为:已关闭",
                            UpdateTime = DateTime.Now,
                            UpdatorID = 0,
                            Updator = "定制站点服务",
                        };
                        if (order.Logs == null)
                        {
                            order.Logs = new List<DepositPayOrderRecordLog> { log };
                        }
                        else
                        {
                            order.Logs.Add(log);
                        }
                        await depositRedEnvelopePayRepo.ChangeStatusByOrderNoAsync(order);
                    }

                }
            }
            catch
            {

            }

        }
        #endregion


        #region 储值卡 兑换积分
        DepositExchangeConfigRepo exchangeConfigRepo => RepositoryContainer.Resolve<DepositExchangeConfigRepo>();
        private static MLong_CustomRepostory<CommonOrderLog> orderLogRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<CommonOrderLog>>();
        private static MLong_CustomRepostory<DepositExchangeOrder> exchangeOrderRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<DepositExchangeOrder>>();

        /// <summary>
        /// 兑换积分配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DepositExchangeConfigResponse> GetDepositExchangeConfig(DepositRequest request)
        {
            var res = new DepositExchangeConfigResponse();

            // 数据
            var data = await exchangeConfigRepo.GetDepositExchangeConfig(request.MallID);
            if (data == null)
            {
                res.Code = 0;
                res.Message = "服务异常,请重试";
                return res;
            }
            res.Data = ObjectMapperManager.DefaultInstance.GetMapper<DepositExchangeConfig, DepositExchangeConfigModel>().Map(data);
            res.Code = 1;
            res.Message = "";
            return res;
        }
        /// <summary>
        /// 兑换积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.ResponseModel<double>> ExchangeBonus(DepositExchangeBonusRequest request)
        {
            #region 参数校验
            if (string.IsNullOrEmpty(request.Pwd) || request.Bonus <= 0)
            {
                return new Service.ContractModel.ResponseModel<double> { Code = 2, Message = "参数错误" };
            }
            #endregion
            //TODO:1、验证用户
            var logs = new List<OrderRecordLog>();
            var userRes = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest { MallID = request.MallID, UID = request.UID });
            var cardRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (cardRes.Code != 1)
                return new Service.ContractModel.ResponseModel<double> { Code = cardRes.Code, Message = cardRes.Message };

            //TODO:2、获取积分配置
            var config = await GetDepositExchangeConfig(new DepositRequest { MallID = request.MallID });
            if (config.Code != 1)
            {
                return new Service.ContractModel.ResponseModel<double> { Code = config.Code, Message = config.Message };
            }

            //TODO:3、验证规则配置
            if (config.Data.StartTime > DateTime.Now || config.Data.EndTime < DateTime.Now)
            {
                return new Service.ContractModel.ResponseModel<double> { Code = 0, Message = "兑换活动未开始" };
            }

            string orderNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("DepositExchangeOrder", "OrderNo", request.MallID);
            var log = new CommonOrderLog
            {
                MallID = request.MallID,
                CollectionName = "DepositExchangeOrder",
                OrderNo = orderNo,
                UpdatorID = request.UID,
                Updator = userRes.Data.UserName,
                Operation = $"外部编号：{cardRes.Data.RefID},会员卡号：{cardRes.Data.CardNo}",
                UpdateTime = DateTime.Now
            };
            await orderLogRepostory.InsertAsync(log);

            //TODO:4、生成Code
            var vipCode = await GetVipSaleQRcode(new DepositRequest { MallID = request.MallID, CardNo = cardRes.Data.CardNo });
            if (vipCode.Code != 1)
                return new Service.ContractModel.ResponseModel<double> { Code = vipCode.Code, Message = vipCode.Message };

            log.Operation = $"储值卡生成会员消费码VipSaleQRcode接口调用成功";
            await orderLogRepostory.InsertAsync(log);

            decimal amount = (decimal)request.Bonus * (config.Data.Amount / (decimal)config.Data.Bonus);
            amount = Math.Round(amount,2);
            var couponOrder = new DepositExchangeOrder
            {
                MallID = request.MallID,
                UID = request.UID,
                CardNo = cardRes.Data.CardNo,
                Amount = amount,
                Bonus = request.Bonus,
                OrderNo = orderNo,
                ShopID = config.Data.ShopID,
                ShopName = config.Data.ShopName,
                CreateTime = DateTime.Now,
            };

            Dictionary<string, string> dic = new Dictionary<string, string>();
            dic.Add("serialno", orderNo);
            dic.Add("vipcode", vipCode.Data);
            dic.Add("password", request.Pwd);
            dic.Add("storecode", config.Data.ShopID.ToString());
            dic.Add("verificationamount", amount.ToString());
            dic.Add("verificationdate", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            dic.Add("verificationsource", "01");
            dic.Add("remark", "储值余额兑换积分");

            //TODO:5、扣减余额
            var res = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam {
                Method = "CardVerification",
                MallID = request.MallID, 
                Args = new List<string> { dic.ToJson() } 
            });
            // 核销接口超时
            if (res.Code == -1)
            {
                log.Operation = $"储值卡核销接口CardVerification调用超时";
                await orderLogRepostory.InsertAsync(log);

                // 查询是否核销成功
                var record = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "GetRechargeRecord",
                    Args = new List<string> { orderNo }
                })).ConfigureAwait(false);
                if (record.Code != 1)
                {
                    log.Operation = $"储值卡核销接口调用超时且查询交易记录失败";
                    await orderLogRepostory.InsertAsync(log);

                    couponOrder.OrderStatus = DepositExchangeOrderStatus.VerificationFail; //核销失败
                    //插入数据库
                    await exchangeOrderRepostory.InsertAsync(couponOrder);

                    return new Service.ContractModel.ResponseModel<double> { Code = record.Code, Message = record.Message };
                }
                log.Operation = $"储值卡核销接口调用超时、查询交易记录成功";
                await orderLogRepostory.InsertAsync(log);

                couponOrder.OrderStatus = DepositExchangeOrderStatus.VerificationSuccess; //核销成功
                //插入数据库
                await exchangeOrderRepostory.InsertAsync(couponOrder);

            }
            else if (res.Code != -1 && res.Code != 1)
            {

                log.Operation = $"储值卡核销接口调用失败";
                await orderLogRepostory.InsertAsync(log);
                couponOrder.OrderStatus = DepositExchangeOrderStatus.VerificationFail; //核销失败
                //插入数据库
                await exchangeOrderRepostory.InsertAsync(couponOrder);

                return new Service.ContractModel.ResponseModel<double> { Code = res.Code, Message = res.Message };
            }
            if (res.Code == 1)
            {
                log.Operation = $"储值卡核销接口CardVerification调用成功";
                await orderLogRepostory.InsertAsync(log);
                couponOrder.OrderStatus = DepositExchangeOrderStatus.VerificationSuccess; //核销成功
                //插入数据库
                await exchangeOrderRepostory.InsertAsync(couponOrder);
            }

            //TODO:5、加积分
            var modifyRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
            {
                Bonus = request.Bonus,
                BonusAction = ClientUser.Enum.BonusAction.Others,
                Reason = "储值余额兑换积分",
                BonusTime = DateTime.Now,
                //CreatorID = request.UID,
                MallID = request.MallID,
                UserID = request.UID,
                RefID = $"{orderNo}_{request.Bonus}"
            });
            if (modifyRes.Code == 1)
            {
                //加积分成功
                log.Operation = $"兑换{request.Bonus}积分成功";
                await orderLogRepostory.InsertAsync(log);
                couponOrder.OrderStatus = DepositExchangeOrderStatus.Success;
                //更新 数据库
                await exchangeOrderRepostory.FindOneAndUpdateAsync(x => x.MallID == couponOrder.MallID && x.OrderNo == couponOrder.OrderNo, x =>x.Set(u => u.OrderStatus, couponOrder.OrderStatus).Set(u => u.UpdateTime, DateTime.Now));
                //兑换积分发消息
                ExchangeBonusSuccessNotification(couponOrder);

                return new Service.ContractModel.ResponseModel<double> { Code = 1, Data = request.Bonus };
            }
            else
            {
                log.Operation = $"兑换{request.Bonus}积分失败-{modifyRes.Message}";
                await orderLogRepostory.InsertAsync(log);
                couponOrder.OrderStatus = DepositExchangeOrderStatus.Fail;
                //更新 数据库
                await exchangeOrderRepostory.FindOneAndUpdateAsync(x => x.MallID == couponOrder.MallID && x.OrderNo == couponOrder.OrderNo, x => x.Set(u => u.OrderStatus, couponOrder.OrderStatus).Set(u => u.UpdateTime, DateTime.Now));
                //兑换积分发消息
                ExchangeBonusSuccessNotification(couponOrder);

                return new Service.ContractModel.ResponseModel<double> { Code = 0, Message = "积分发放失败" };
            }

        }

        /// <summary>
        /// 储值卡余额兑换积分 消息通知
        /// </summary>
        /// <param name="exchangeOrder"></param>
        /// <returns></returns>
        private void ExchangeBonusSuccessNotification(DepositExchangeOrder exchangeOrder)
        {
            var message = new
            {
                MallID = exchangeOrder.MallID,
                UID = exchangeOrder.UID,
                CardNo = exchangeOrder.CardNo,
                OrderNo = exchangeOrder.OrderNo,//订单编号
                CreateTime = exchangeOrder.CreateTime, // 核销订单创建时间
                ShopID = exchangeOrder.ShopID,//商户ID
                ShopName = exchangeOrder.ShopName,//商户名
                Amount = exchangeOrder.Amount,//核销金额
                Bonus = exchangeOrder.Bonus,//兑换积分
                Status = exchangeOrder.OrderStatus //核销成功，兑换积分状态 1:兑换成功，0:兑换积分失败
            };
            CustomRabbitClient.MQClient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(message),
                CustomRabbitClient.DepositExchangeSuccessRouteKey, CustomRabbitClient.EXCHANGE);

        }

        #endregion 储值卡 兑换积分


        /// <summary>
        /// 获取类中的属性值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public string GetModelValue(string FieldName, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object o = Ts.GetProperty(FieldName).GetValue(obj, null);
                string Value = Convert.ToString(o);
                if (string.IsNullOrEmpty(Value))
                {
                    return null;
                }

                return Value;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 设置类中的属性值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="Value"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public bool SetModelValue(string FieldName, string Value, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object v = Convert.ChangeType(Value, Ts.GetProperty(FieldName).PropertyType);
                Ts.GetProperty(FieldName).SetValue(obj, v, null);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task Order(DepositCouponOrder order)
        {
            await _DepositCouponOrderRepo.InsertAsync(order);
            if (order.OrderStatus == DepositCouponOrderStatus.Success || order.OrderStatus == DepositCouponOrderStatus.Fail)
            {
                //消费通知
                CardConsumptionSuccessNotification(order);
            }

        }
        public async Task<DepositCouponOrder> GetOrder(long id)
        {
            return await _DepositCouponOrderRepo.GetAsync(d => d.ID == id);
        }

        public async Task<Tuple<List<DepositCouponOrder>,long>> GetOrderPageList(CouponOrderRequest request)
        {
            var fitler = DepositCouponOrderRepo.Filter.Where(d => d.MallID == request.Mallid);
            var sort = DepositCouponOrderRepo.Sort.Descending(d => d.CreateTime);
            var list = await _DepositCouponOrderRepo.GetListAsync(filter: fitler, sort: sort, limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            var count = await _DepositCouponOrderRepo.CountAsync(fitler);
            return Tuple.Create(list,count);
            
        }
        /// <summary>
        /// 储值卡 消费 消息通知
        /// </summary>
        /// <param name="couponOrder"></param>
        /// <returns></returns>
        private void CardConsumptionSuccessNotification(DepositCouponOrder couponOrder)
        {
            var message = new
            {
                MallID = couponOrder.MallID,
                UID = couponOrder.UID,
                CardNo = couponOrder.CardNo,
                OrderNo = couponOrder.OrderNo,//订单编号
                CreateTime = couponOrder.CreateTime, // 订单创建时间
                ShopID = couponOrder.ShopID,//商户ID
                ShopName = couponOrder.ShopName,//商户名
                Amount = couponOrder.Amount,//消费金额
                PayAmount = couponOrder.PayAmount,//支付金额
                DiscountAmount = couponOrder.DiscountAmount,//折扣金额
                CouponID = couponOrder.CouponID,//券ID
                CouponName = couponOrder.CouponName,//使用券名称
                CouponRuleNo = couponOrder.CouponRuleNo,//券码
                Status = couponOrder.OrderStatus //核销成功：支付状态 0:支付成功，1:支付失败
            };
            CustomRabbitClient.MQClient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(message),
                CustomRabbitClient.DepositConsumptionSuccessRouteKey, CustomRabbitClient.EXCHANGE);

        }

    }
}
