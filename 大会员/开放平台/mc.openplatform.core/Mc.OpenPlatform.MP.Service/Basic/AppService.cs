﻿﻿﻿﻿using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.Basic;
using Mc.OpenPlatform.MP.Code;
using Mc.OpenPlatform.MP.ContractModel;
using Mc.OpenPlatform.MP.ContractModel.DTO.Basic;
using Mc.OpenPlatform.MP.ContractModel.DTO.Shared;
using Mc.OpenPlatform.MP.Repository;
using Mc.OpenPlatform.MP.Repository.Basic;
using Mc.OpenPlatform.MP.Repository.Coupon;
using Mc.OpenPlatform.MP.Repository.Shared;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Service.Basic
{
    /// <summary>
    /// 应用服务
    /// </summary>
    public class AppService
    {
        #region 初始化

        /// <summary>
        /// 商场信息-异步仓储
        /// </summary>
        private MallRepositoryAsync mallRepAsync
        {
            get { return RepositoryContainer.Resolve<MallRepositoryAsync>(); }
        }

        /// <summary>
        /// 应用表-异步仓储
        /// </summary>
        private AppRepositoryAsync appRepAsync
        {
            get { return RepositoryContainer.Resolve<AppRepositoryAsync>(); }
        }

        /// <summary>
        /// 应用密钥-异步仓储
        /// </summary>
        private AppKeyRepositoryAsync appKeyRepAsync
        {
            get { return RepositoryContainer.Resolve<AppKeyRepositoryAsync>(); }
        }

        //

        /// <summary>
        /// 券投放信息-异步仓储
        /// </summary>
        private CouponPutInInfoRepositoryAsync cpiiRepAsync
        {
            get { return RepositoryContainer.Resolve<CouponPutInInfoRepositoryAsync>(); }
        }

        /// <summary>
        /// 开发者信息-异步仓储
        /// </summary>
        private DeveloperInfoRepositoryAsync diRepAsync
        {
            get { return RepositoryContainer.Resolve<DeveloperInfoRepositoryAsync>(); }
        }

        /// <summary>
        /// 返回结果描述
        /// </summary>
        private string msg = string.Empty;

        #endregion

        #region Web应用后台分页查询

        /// <summary>
        /// Web应用后台分页查询
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse<List<GetAppPageList_MPModel>>> GetAppPageList_MP(GetAppPageList_MPParam param)
        {
            var result = new MPResponse<List<GetAppPageList_MPModel>>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();

            var entity = new App();
            entity.ID = param.APPID;
            entity.DeveloperInfoID = param.DevID;
            entity.Name = param.Name;
            entity.MallID = param.MallID;
            entity.MallGroupID = param.MallGroupID;
            entity.OrgType = param.OrgType;
            if (param.State.HasValue)
            {
                entity.State = (Mc.Mall.Enum.Status)param.State;
            }

            var idList = new List<string>();
            List<APPKey_App> appkeyList = new List<APPKey_App>();

            var keyList = await appKeyRepAsync.GetListByDevId(devId: param.DevID, appId: param.APPID, privateKey: param.PrivateKey, publicKey: param.PublicKey);
            //判断公钥、私钥 并查询
            if (!string.IsNullOrEmpty(param.PrivateKey) || !string.IsNullOrEmpty(param.PublicKey))
            {

                if (!string.IsNullOrEmpty(param.PrivateKey))
                {
                    keyList = keyList.FindAll(x => x.PrivateKey == param.PrivateKey);
                }
                if (!string.IsNullOrEmpty(param.PublicKey))
                {
                    keyList = keyList.FindAll(x => x.PublicKey == param.PublicKey);
                }

                if (keyList.Count > 0)
                {
                    foreach (var item in keyList)
                    {
                        idList.AddRange(item.AppIDList);
                    }
                }
                else
                {
                    result.Data = new List<GetAppPageList_MPModel>();
                    return result;
                }
            }

            if (keyList.Count > 0)
            {
                APPKey_App appkey_app;
                foreach (var item in keyList)
                {
                    appkey_app = new APPKey_App();
                    appkey_app.AppIDList = item.AppIDList;
                    appkey_app.IsTemporary = item.IsTemporary;
                    appkey_app.PrivateKey = item.PrivateKey;
                    appkey_app.AnnulID = item.AnnulID;
                    appkey_app.PublicKey = item.PublicKey;
                    appkeyList.Add(appkey_app);
                }
            }
            else
            {
                result.Data = new List<GetAppPageList_MPModel>();
                result.Count = 0;
                return result;
            }


            var data = await appRepAsync.GetPageList_MP(entity, idList, param.CreateTimeBegin, param.CreateTimeEnd, param.PrivateKey, param.PublicKey, pageSize: param.PageSize, pageIndex: param.PageIndex);
            result.Data = Mc.Util.ModelConverter.ConvertObject<List<App>, List<GetAppPageList_MPModel>>(data.Item1);

            var mallList = new List<GetMallAllModel>();
            var DeveloperInfoList = new List<DeveloperInfo>();

            if (result.Data.Count > 0)
            {
                var mallIDList = result.Data.Select(o => o.MallID).ToList();
                mallList = Mc.Util.ModelConverter.ConvertObject<List<Mc.Mall.Entity.Mall>, List<GetMallAllModel>>(await mallRepAsync.GetByIDList(idList: mallIDList));

                //获取开发者IDList
                var DeveloperInfoIDList = result.Data.Select(t => t.DeveloperInfoID).ToList();
                DeveloperInfoList = await diRepAsync.GetDeveloperInfoNormalListByIDList(DeveloperInfoIDList);
            }

            result.Data.ForEach(delegate (GetAppPageList_MPModel item)
            {
                var ilist = appkeyList.Find(x => x.AppIDList.Contains(item.ID) & x.AnnulID == 0);
                if (ilist != null && ilist.IsTemporary == false)
                {
                    item.PrivateKey = ilist.PrivateKey;
                    item.PublicKey = ilist.PublicKey;
                }

                if (mallList != null && mallList.Count > 0)
                {
                    var mallEn = mallList.Find(x => x.ID == item.MallID);
                    if (mallEn != null)
                    {
                        item.MallName = mallEn.Name;
                    }
                }

                if (DeveloperInfoList != null && DeveloperInfoList.Count > 0)
                {
                    var DeveloperInfo = DeveloperInfoList.Find(x => x.ID == item.DeveloperInfoID);
                    if (DeveloperInfo != null)
                    {
                        item.DeveloperInfoName = DeveloperInfo.Name;
                    }
                }

            });

            result.Count = data.Item2;
            return result;
        }

        #endregion

        #region 获取所有应用
        /// <summary>
        /// 获取所有应用
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<List<App>> GetAppList_MP()
        {
            return await appRepAsync.GetAppList();
        }

        #endregion

        #region 新增应用

        /// <summary>
        /// 新增应用
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<MPResponse> AddApp(AddAppParam param)
        {
            #region 入参验证

            var result = new MPResponse();
            if (param.DevID < 1 || (param.OrgType == 2 && param.MallID < 1) || (param.OrgType == 1 && param.MallGroupID < 1))
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }
            if (string.IsNullOrWhiteSpace(param.Name))
            {
                result.Code = MPCode.ParamsError;
                result.Message = "应用名称不能为空";
                return result;
            }
            if (param.AppTypeID <= 0)
            {
                result.Code = MPCode.ParamsError;
                result.Message = "应用类型不能为空";
                return result;
            }

            if (param.IsPerpetual == false && (param.BeginTime == DateTime.MinValue || param.EndTime == DateTime.MinValue))
            {
                result.Code = MPCode.ParamsError;
                result.Message = "请选择正确的应用有效时间";
                return result;
            }

            #endregion

            #region 数据处理

            var entity = Mc.Util.ModelConverter.ConvertObject<AddAppParam, App>(param);
            entity.CreateID = param.OperatingID;
            entity.CreateName = param.OperatingName;
            entity.CreateTime = DateTime.Now;
            entity.DeveloperInfoID = param.DevID;
            entity.State = Mall.Enum.Status.Normal;
            entity.OrgType = param.OrgType;
            entity.MallIDList = param.MallIDList ?? new List<long>();
            await appRepAsync.Add(entity);

            var appIdList = new List<string>();
            appIdList.Add(entity.ID);
            AppKey appkeyModel = new AppKey();
            appkeyModel.AppIDList = appIdList;
            appkeyModel.DeveloperInfoID = entity.DeveloperInfoID;
            //获取ProjectID
            appkeyModel.ProjectID = param.ProjectID;
            appkeyModel.PrivateKey = Mc.Util.GUDIHelper.GetBy16();
            appkeyModel.PublicKey = Mc.Util.GUDIHelper.GetBy6();
            appkeyModel.IsTemporary = false;
            await appKeyRepAsync.AppKeyInsert(entity: appkeyModel);

            //判断是否需要投放券
            if (param.PutInfoList == null || param.PutInfoList.Count == 0)
            {
                result.Code = MPCode.Success;
                result.Message = "新增" + result.Code.Description();
                return result;
            }

            msg = "应用新增成功";

            //券投放
            var turpItem = await CouponPutInV3(param.PutInfoList, param.MallID, param.DevID, entity.ID, param.Name, param.OperatingID, param.OperatingName);

            result.Code = turpItem.Item1 ? MPCode.Success : MPCode.Fail;
            result.Message = turpItem.Item2;
            return result;

            #endregion
        }

        /// <summary>
        /// 新增应用
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<MPResponse> AddApp_HuiYuanTong(AddAppParam param)
        {
            #region 入参验证

            var result = new MPResponse();
            if (param.DevID < 1 || (param.OrgType == 2 && param.MallID < 1) || (param.OrgType == 1 && param.MallGroupID < 1))
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }
            if (string.IsNullOrWhiteSpace(param.Name))
            {
                result.Code = MPCode.ParamsError;
                result.Message = "应用名称不能为空";
                return result;
            }
            if (param.AppTypeID <= 0)
            {
                result.Code = MPCode.ParamsError;
                result.Message = "应用类型不能为空";
                return result;
            }

            if (param.IsPerpetual == false && (param.BeginTime == DateTime.MinValue || param.EndTime == DateTime.MinValue))
            {
                result.Code = MPCode.ParamsError;
                result.Message = "请选择正确的应用有效时间";
                return result;
            }

            #endregion

            #region 数据处理

            var entity = Mc.Util.ModelConverter.ConvertObject<AddAppParam, App>(param);
            entity.CreateID = param.OperatingID;
            entity.CreateName = param.OperatingName;
            entity.CreateTime = DateTime.Now;
            entity.DeveloperInfoID = param.DevID;
            entity.State = Mall.Enum.Status.Normal;
            entity.OrgType = param.OrgType;
            entity.MallIDList = param.MallIDList ?? new List<long>();
            await appRepAsync.Add(entity);

            var appIdList = new List<string>();
            appIdList.Add(entity.ID);
            AppKey appkeyModel = new AppKey();
            appkeyModel.AppIDList = appIdList;
            appkeyModel.DeveloperInfoID = entity.DeveloperInfoID;
            //获取ProjectID
            appkeyModel.ProjectID = param.ProjectID;
            appkeyModel.PrivateKey = Mc.Util.GUDIHelper.GetBy16();
            appkeyModel.PublicKey = Mc.Util.GUDIHelper.GetBy6();
            appkeyModel.IsTemporary = false;
            await appKeyRepAsync.AppKeyInsert(entity: appkeyModel);

            result.Code = MPCode.Success;
            result.Message = entity.ID;
            return result;

            #endregion
        }

        #endregion

        #region 修改应用信息

        /// <summary>
        /// 修改应用信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse> UpdateApp(UpdateAppParam param)
        {
            #region 入参验证

            var result = new MPResponse();
            if (string.IsNullOrWhiteSpace(param.APPID))
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }

            if (param.AppTypeID <= 0)
            {
                result.Code = MPCode.ParamsError;
                result.Message = "应用类型不能为空";
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.Name))
            {
                result.Code = MPCode.ParamsError;
                result.Message = "应用名称不能为空";
                return result;
            }

            if (param.IsPerpetual == false && (param.BeginTime == DateTime.MinValue || param.EndTime == DateTime.MinValue))
            {
                result.Code = MPCode.ParamsError;
                result.Message = "请选择正确的应用有效时间";
                return result;
            }

            #endregion

            #region 数据处理

            var entity = Mc.Util.ModelConverter.ConvertObject<UpdateAppParam, App>(param);
            entity.MallIDList = param.MallIDList ?? new List<long>();
            entity.UpdateID = param.OperatingID;
            entity.UpdateName = param.OperatingName;
            entity.UpdateTime = DateTime.Now;
            entity.ID = param.APPID;
            if (entity.OrgType == 2)
            {
                entity.MallIDList = new List<long>() { entity.MallID };
            }
            await appRepAsync.Modify(entity.ID, entity);

            msg = "应用信息修改成功";
            //判断是否需要投放券
            if (param.PutInfoList == null || param.PutInfoList.Count == 0)
            {
                result.Code = MPCode.Success;
                result.Message = msg;
                return result;
            }

            //券投放
            //var isSuccess = await CouponPutIn(param.PutInfoList, param.MallID, param.DevID, param.APPID, param.Name, param.OperatingID, param.OperatingName, false);
            var turpItem = await CouponPutInV3(param.PutInfoList, param.MallID, param.DevID, param.APPID, param.Name, param.OperatingID, param.OperatingName);
            result.Code = turpItem.Item1 ? MPCode.Success : MPCode.Fail;
            result.Message = turpItem.Item2;
            return result;

            #endregion
        }

        #endregion


        #region 券投放（券中心2.0
        /// <summary>
        /// 券投放（券中心2.0）
        /// </summary>
        /// <param name="PutInfoList">投放信息集合</param>
        /// <param name="MallID">商场ID</param>
        /// <param name="DevID">开发者ID</param>
        /// <param name="APPID">应用ID</param>
        /// <param name="WAName">应用名称</param>
        /// <param name="OperatingID">操作人ID</param>
        /// <param name="OperatingName">操作人姓名</param>
        /// <param name="IsAddLoalData">是否新增本地投放数据</param>
        /// <returns></returns>
        private async Task<Tuple<bool, string>> CouponPutInV3(List<PutInInfo_App> PutInfoList, long MallID, long DevID, string APPID, string WAName, long OperatingID, string OperatingName, bool IsAddLoalData = true)
        {
            //操作是否成功
            bool isSuccess = true;
            string strMess = "";

            #region 查询本地券已投放信息，用于验重
            if (PutInfoList!=null && PutInfoList.Count > 0)
            {
                var AddCVRIDs = PutInfoList.FindAll(x => x.PICMID < 1).Select(x => x.CVRID).Distinct().ToList();
                var addExists = await cpiiRepAsync.AddCVRIDIsExists(APPID, AddCVRIDs);
                if (addExists)
                {
                    return new Tuple<bool, string>(false, "请不要重复投放相同的券");
                }
            }
           
            #endregion

            #region 生成券投放或修改投放信息的数据
            //存储修改券投放数据的集合
            var _PutInfoList_Update = new List<Mc.Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
            //存储新增券投放数据的集合
            var _PutInfoList_Add = new List<Mc.Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
            Mc.Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity _PutInfo = null;
            foreach (var item in PutInfoList)
            {
                _PutInfo = new Mc.Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity();

                var putinfo = new CouponPutInInfo();

                if (item.PICMID < 1 && IsAddLoalData)
                {
                    #region 新增本地券投放信息

                    putinfo.CVRID = item.CVRID;
                    putinfo.DeveloperInfoID = DevID;
                    putinfo.MallID = MallID;
                    putinfo.PICMID = 0;
                    putinfo.State = Mall.Enum.Status.Freezed;
                    putinfo.AppID = APPID;
                    putinfo.CouponName = item.CouponName;
                    putinfo.CouponRuleNo = item.CouponRuleNo;

                    #region 仅限首次新增时临时存储使用,让其在投放失败时可以重试的字段

                    putinfo.EDMaxGet = item.EDMaxGet;
                    putinfo.EPMaxGet = item.EPMaxGet;
                    putinfo.IsEDMaxGetInfinite = item.IsEDMaxGetInfinite;
                    putinfo.IsEPMaxGetInfinite = item.IsEPMaxGetInfinite;
                    putinfo.CouponType = item.CouponType;

                    #endregion

                    await cpiiRepAsync.Add(putinfo, OperatingID, OperatingName);

                    #endregion

                    _PutInfo.StoreCount = item.PutInStoreCount;
                }
                else
                {
                    //修改时查询出投放记录，把其ID作为ThirdPartyItemID传给券中心
                    putinfo = await cpiiRepAsync.GetByPCIMIDAsync(item.PICMID);
                    _PutInfo.StoreCount = item.OperationCount;
                }

                _PutInfo.ID = item.PICMID;
                _PutInfo.CardVoucherRuleID = item.CVRID;
                _PutInfo.EDMaxGet = item.EDMaxGet;
                _PutInfo.EPMaxGet = item.EPMaxGet;
                _PutInfo.IsEDMaxGetInfinite = item.IsEDMaxGetInfinite;
                _PutInfo.IsEPMaxGetInfinite = item.IsEPMaxGetInfinite;
                _PutInfo.PutInChannelID = 12;
                _PutInfo.ThirdPartyID = APPID;
                _PutInfo.ThirdPartyItemID = putinfo.ID;
                _PutInfo.ThirdPartyName = WAName;
                _PutInfo.Type = (Mc.CouponCenter.Enum.CardVoucherType)item.CouponType;
                if (item.PICMID < 1)
                {
                    _PutInfoList_Add.Add(_PutInfo);
                }
                else
                {
                    _PutInfoList_Update.Add(_PutInfo);
                }
            }
            #endregion

            var apiResult_update2 = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
            {
                MallID = MallID,
                UserID = OperatingID,
                UserName = OperatingName,
                AddPutInCoupon = _PutInfoList_Add,
                UpdatePutInCoupon = _PutInfoList_Update
            });

            if (apiResult_update2.Code == Coupon.API.ClientCode.APIClientCode.Success && string.IsNullOrEmpty(apiResult_update2.Data.FailKey))
            {
                isSuccess = true;
                strMess = "成功";
                #region 修改本地数据
                foreach (var item in _PutInfoList_Add)
                {
                    var key = Convert.ToString(item.ThirdPartyID + item.ThirdPartyItemID.ToString());
                    if (apiResult_update2.Data.ItemResult.ContainsKey(key))
                    {
                        var putInResult = apiResult_update2.Data.ItemResult[key];
                        //更新投放ID和投放信息的状态
                        await cpiiRepAsync.ModifyPICMID(Convert.ToInt64(item.ThirdPartyItemID), Convert.ToInt64(putInResult.PutInID));

                    }
                }
                #endregion

            }
            else
            {
                isSuccess = false;
                strMess = apiResult_update2.Message;
            }
            return new Tuple<bool, string>(isSuccess, strMess);
        }
        #endregion

        #region 修改应用状态

        /// <summary>
        /// 修改应用状态
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse> UpdateAppState(UpdateAppStateParam param)
        {
            #region 入参验证

            var result = new MPResponse();
            if (string.IsNullOrWhiteSpace(param.APPID))
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }

            #endregion

            #region 数据处理

            await appRepAsync.ModifyState(param.APPID, (Mc.Mall.Enum.Status)param.State, param.OperatingID, param.OperatingName);
            result.Code = MPCode.Success;
            result.Message = "修改应用状态" + result.Code.Description();
            return result;

            #endregion
        }

        #endregion

        #region 更新应用密钥

        /// <summary>
        /// 更新应用密钥
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse> UpdateAppKey(UpdateAppKeyParam param)
        {
            #region 入参验证

            var result = new MPResponse();
            if (string.IsNullOrWhiteSpace(param.APPID) || param.ExpireTime < 1)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }

            #endregion

            #region 数据处理 

            var isSuccess = await appKeyRepAsync.AppKeyUpdate(id: param.ID, appId: param.APPID, devId: param.DevID, projectId: param.ProjectID, expireTime: param.ExpireTime, userId: param.OperatingID, userName: param.OperatingName, privateKey: param.PrivateKey, publicKey: param.PublicKey);
            //var data = await appRepAsync.ModifyWebAPPKey(param.APPID, param.ExpireTime, param.OperatingID, param.OperatingName);
            if (isSuccess)
            {
                result.Code = MPCode.Success;
                result.Message = "更新应用密钥" + result.Code.Description();
            }
            else
            {
                result.Code = MPCode.Fail;
                result.Message = "更新应用密钥" + result.Code.Description();
            }
            return result;

            #endregion
        }

        #endregion

        #region 获取应用详细信息

        /// <summary>
        /// 获取应用详细信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse<GetAppByAPPIDModel>> GetAppByAPPID(GetAppByAPPIDParam param)
        {
            var result = new MPResponse<GetAppByAPPIDModel>();
            if (string.IsNullOrWhiteSpace(param.APPID))
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }

            var webapp = await appRepAsync.GetAsync(param.APPID);
            if (webapp == null)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }

            //根据商场ID查询上传名称


            result.Code = MPCode.Success;
            result.Message = result.Code.Description();

            result.Data = Mc.Util.ModelConverter.ConvertObject<App, GetAppByAPPIDModel>(webapp);

            if (result.Data != null && result.Data.MallID > 0)
            {
                var mallEn = await mallRepAsync.GetByID(Id: result.Data.MallID);
                if (mallEn != null)
                {
                    result.Data.MallName = mallEn.Name;
                }
            }

            //获取数据
            var keyList = await appKeyRepAsync.GetListByDevId(devId: 0, appId: param.APPID, privateKey: "", publicKey: "");
            List<APPKey_App> appkeyList = new List<APPKey_App>();
            APPKey_App appkey;
            if (keyList.Count > 0)
            {
                foreach (var item in keyList)
                {
                    appkey = new APPKey_App();
                    appkey.PublicKey = item.PublicKey;
                    appkey.PrivateKey = item.PrivateKey;
                    appkey.IsTemporary = item.IsTemporary;
                    appkey.EndTime = item.EndTime;
                    appkey.AnnulName = item.AnnulName;
                    appkey.AnnulTime = item.AnnulTime;

                    appkeyList.Add(appkey);
                }
            }
            result.Data.KeyList = appkeyList;
            result.Data.APPID = webapp.ID;
            result.Data.WAName = webapp.Name;
            result.Data.Logo = webapp.Logo;
            var di = await diRepAsync.GetAsync(webapp.DeveloperInfoID, p => new { p.ID, p.Name });
            result.Data.DIName = di.Name;

            //获取本地存储的投放信息集合
            var LoaclPutInList = await cpiiRepAsync.GetList(param.APPID);
            if (LoaclPutInList == null || LoaclPutInList.Count == 0)
            {
                return result;
            }
            //var apiparamlist = new List<CardVoucher.ContractModel.CouponRuleInfoModel>();
            //CardVoucher.ContractModel.CouponRuleInfoModel apiparam = null;
            var listParm = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleListParam
            {
                GetCouponRuleInList = new List<Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In>()
            };
            foreach (var item in LoaclPutInList)
            {
                if (item.State == Mall.Enum.Status.Normal)
                {
                    listParm.GetCouponRuleInList.Add(
                          new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In
                          {
                              CVRID = item.CVRID,
                              PutInID = item.PICMID
                          }
                        );
                }
            }

            //从卡券系统获取
            //var apiresult = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCouponRuleList(apiparamlist);
            var apiresult = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(listParm);
            if (apiresult.Code != Coupon.API.ClientCode.APIClientCode.Success)
            {
                result.Code = MPCode.CouponPutInError;
                result.Message = result.Code.Description();
                return result;
            }
            PutInInfo_App pii = null;
            foreach (var item in apiresult.Data.GetCouponRuleOutList)
            {
                pii = new PutInInfo_App();
                pii.CouponName = item.Name;
                pii.CouponRuleNo = item.RuleNo;
                pii.CouponType = (int)item.Type;
                pii.CouponTypeName = item.Type.Description();
                pii.CVRID = item.ID;
                pii.IsPwdForVerify = item.IsPwdForVerify ? "是" : "否";
                pii.Verification = item.Verification.Description();
                pii.StoreCount = item.StoreCount;
                pii.StoreOverCount = item.StoreOverGount;
                if (item.PutInID < 1)
                {
                    pii.State = "投放失败";
                    pii.PICMID = 0;
                    var entity = LoaclPutInList.Where(x => x.CVRID == item.ID & x.PICMID == 0 & x.State == Mall.Enum.Status.Freezed).ToList()[0];
                    pii.EDMaxGet = entity.EDMaxGet;
                    pii.EPMaxGet = entity.EPMaxGet;
                    pii.IsEDMaxGetInfinite = entity.IsEDMaxGetInfinite;
                    pii.IsEPMaxGetInfinite = entity.IsEPMaxGetInfinite;
                    pii.PutInStoreCount = entity.StoreCount;
                }
                else
                {
                    pii.State = "投放成功";
                    pii.PICMID = item.PutInID;
                    pii.EDMaxGet = item.EDMaxGet;
                    pii.EPMaxGet = item.EPMaxGet;
                    pii.IsEDMaxGetInfinite = item.IsEDMaxGetInfinite;
                    pii.IsEPMaxGetInfinite = item.IsEPMaxGetInfinite;
                    pii.PutInStoreOverCount = item.PutInStoreOverGount;
                    pii.PutInStoreCount = item.PutInStoreCount;
                    pii.EDMaxGetOverplus = item.EDMaxGetOverplus;
                }

                result.Data.PutInfoList.Add(pii);
            }

            return result;
        }

        #endregion


        /// <summary>
        /// 获取简化的App信息（不包含卡券相关投放信息）
        /// </summary>
        /// <param name="param">GetAppByAPPIDParam</param>
        /// <returns>简化的App信息</returns>
        public async Task<MPResponse<GetAppByAPPIDModel>> GetSimpleAppByAPPID(GetAppByAPPIDParam param)
        {
            var result = new MPResponse<GetAppByAPPIDModel>();
            if (string.IsNullOrWhiteSpace(param.APPID))
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }

            var webapp = await appRepAsync.GetAsync(param.APPID);
            if (webapp == null)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }

            result.Code = MPCode.Success;
            result.Message = result.Code.Description();

            result.Data = Mc.Util.ModelConverter.ConvertObject<App, GetAppByAPPIDModel>(webapp);

            if (result.Data != null && result.Data.MallID > 0)
            {
                var mallEn = await mallRepAsync.GetByID(Id: result.Data.MallID);
                if (mallEn != null)
                {
                    result.Data.MallName = mallEn.Name;
                }
            }

            result.Data.APPID = webapp.ID;
            result.Data.WAName = webapp.Name;
            result.Data.Logo = webapp.Logo;
            var di = await diRepAsync.GetAsync(webapp.DeveloperInfoID, p => new { p.ID, p.Name });
            result.Data.DIName = di.Name;

            // 查询AppKey表数据
            var keyList = await appKeyRepAsync.GetListByDevId(devId: 0, appId: param.APPID, privateKey: "", publicKey: "");
            result.Data.KeyList = new List<APPKey_App>();
            foreach (var item in keyList)
            {
                if (item.AnnulID == 0) // 只添加未被废除的AppKey
                {
                    result.Data.KeyList.Add(new APPKey_App
                    {
                        PublicKey = item.PublicKey,
                        PrivateKey = item.PrivateKey,
                        IsTemporary = item.IsTemporary,
                        EndTime = item.EndTime,
                        AnnulName = item.AnnulName,
                        AnnulTime = item.AnnulTime
                    });
                }
            }

            // 不包含卡券相关投放信息
            result.Data.PutInfoList = null;

            return result;
        }

        #region 删除单条投放信息

        /// <summary>
        /// 删除单条投放信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse> DeleteCouponRulePutIn(DeleteCouponRulePutInParam param)
        {
            var result = new MPResponse();
            if (param.MallID < 1 || param.PICMID < 1)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }
            var info = await cpiiRepAsync.GetByPCIMIDAsync(param.PICMID);
            var _delete = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>
                    {
                         new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity{
                              ID =  param.PICMID,
                               ThirdPartyID = info.ID
                         }
                    };
            var apiResult = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(
                new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                {
                    MallID = param.MallID,
                    UserID = param.OperatingID,
                    UserName = param.OperatingName,
                    DeletePutInCoupon = _delete
                }
            );
            if (apiResult.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                //删除投放信息
                await cpiiRepAsync.Delete(param.PICMID, param.OperatingID, param.OperatingName);
                result.Code = MPCode.Success;
                result.Message = result.Code.Description();
                return result;
            }
            else
            {
                result.Code = MPCode.Fail;
                result.Message = result.Code.Description();
                return result;
            }
        }

        #endregion

        #region 第三方开发投放列表查询

        /// <summary>
        /// 第三方开发投放列表查询
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse<ThirdPartyAPPListModel>> GetThirdPartyAppInPage(ThirdPartyAPPParam param)
        {
            MPResponse<ThirdPartyAPPListModel> result = new MPResponse<ThirdPartyAPPListModel>();
            result.Data = new ThirdPartyAPPListModel();
            var resultForApp = await appRepAsync.GetThirdPartyAppInPage(param);
            //由于开发者的数量不会特别的多，所以这边把开发者全部取出来
            var resultForDev = await diRepAsync.GetDeveloperInfoList();
            //遍历应用，取出开发者
            foreach (var item in resultForApp.Item1)
            {
                ThirdPartyAPPEntity entity = new ThirdPartyAPPEntity();
                entity.ID = item.ID;
                entity.APPName = item.Name;
                entity.DevID = item.DeveloperInfoID;
                entity.DevName = (resultForDev.FirstOrDefault(l => l.ID == item.DeveloperInfoID) ?? new DeveloperInfo()).Name;//取得是第三方名称
                entity.ValidateString = item.IsPerpetual ? "永久有效" : (item.BeginTime.ToString("yyyy-MM-dd") + " 至 " + item.EndTime.ToString("yyyy-MM-dd"));
                result.Data.ThirdPartyAPP.Add(entity);
            }
            result.Code = MPCode.Success;
            result.Count = resultForApp.Item2;
            return result;
        }

        #endregion

        #region 提供给商场层使用的修改第三方开发者投放券

        /// <summary>
        /// 提供给商场层使用的修改第三方开发者投放券
        /// </summary>
        /// <returns></returns>
        public async Task<MPResponse> UpdateAppPutInForMall(UpdateAppPutInParam param)
        {
            MPResponse result = new MPResponse();

            //通过APPID拿到appName
            var filter = AppRepositoryAsync.Filter.Eq(nameof(App.ID), param.APPID) & AppRepositoryAsync.Filter.Eq(nameof(App.MallID), param.MallID)
                          & AppRepositoryAsync.Filter.Eq(nameof(App.DeveloperInfoID), param.DevID);
            var app = await appRepAsync.GetAsync(filter);
            if (app == null)//当前传递的数据有误
            {
                result.Code = MPCode.ParamsError;
                result.Message = MPCode.ParamsError.Description();
                return result;
            }

            //判断当前的开发者是否处于冻结状态
            var filterForDev = DeveloperInfoRepositoryAsync.Filter.Eq(nameof(DeveloperInfo.ID), param.DevID) &
                    DeveloperInfoRepositoryAsync.Filter.Eq(nameof(DeveloperInfo.State), Mc.Mall.Enum.Status.Normal);
            var develop = await diRepAsync.GetAsync(filterForDev);
            if (develop == null)
            {
                result.Code = MPCode.DevelopIsNotAtRightState;
                result.Message = "保存失败," + MPCode.DevelopIsNotAtRightState.Description();
                return result;
            }

            //修改app的应用投放
            var resultData = await this.CouponPutInV3(param.PutInfoList, param.MallID, param.DevID, param.APPID, app.Name, param.OperatingID, param.OperatingName);
            result.Code = resultData.Item1 ? MPCode.Success : MPCode.Fail;
            result.Message = resultData.Item2;
            return result;
        }

        /// <summary>
        /// 提供给商场层使用的删除投放记录，增加逻辑，判断当前的开发账号是否处于冻结状态
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse> DeleteCouponRulePutInForMall(DeleteCouponRulePutInParamForMall param)
        {
            //判断当前的开发者是否处于冻结状态
            var filter = DeveloperInfoRepositoryAsync.Filter.Eq(nameof(DeveloperInfo.ID), param.DevID) &
                    DeveloperInfoRepositoryAsync.Filter.Eq(nameof(DeveloperInfo.State), Mc.Mall.Enum.Status.Normal);
            var develop = await diRepAsync.GetAsync(filter);
            if (develop == null)
            {
                MPResponse result = new MPResponse()
                {
                    Code = MPCode.DevelopIsNotAtRightState,
                    Message = "删除失败," + MPCode.DevelopIsNotAtRightState.Description()
                };
                return result;
            }

            var tempParam = Mc.Util.ModelConverter.ConvertObject<DeleteCouponRulePutInParamForMall, DeleteCouponRulePutInParam>(param);
            return await this.DeleteCouponRulePutIn(tempParam);
        }

        /// <summary>
        /// 批量删除当前开发者、当前应用下的券投放关系。校验全部通过后才调用券中心，本地一次更新；任一失败则不改本地数据。
        /// </summary>
        public async Task<MPResponse<BatchDeleteCouponRulePutInResult>> BatchDeleteCouponRulePutInForMall(BatchDeleteCouponRulePutInParamForMall param)
        {
            var result = new MPResponse<BatchDeleteCouponRulePutInResult>
            {
                Data = new BatchDeleteCouponRulePutInResult()
            };
            if (param == null || param.MallID < 1 || param.DevID < 1 || string.IsNullOrWhiteSpace(param.APPID)
                || param.PICMIDList == null || param.PICMIDList.Count == 0 || param.PICMIDList.Any(x => x < 1))
            {
                result.Code = MPCode.ParamsError;
                result.Message = "参数异常";
                return result;
            }

            var picmIds = param.PICMIDList.Distinct().ToList();
            if (!param.HasDeletePermission)
            {
                await cpiiRepAsync.WriteBatchDeleteLog(param.MallID, param.OperatingID, param.OperatingName, new
                {
                    param.MallID,
                    param.DevID,
                    param.APPID,
                    PICMIDList = picmIds
                }, null, false, "登录超时或没有此权限！");
                result.Code = MPCode.Fail;
                result.Message = "登录超时或没有此权限！";
                return result;
            }

            var develop = await diRepAsync.GetAsync(DeveloperInfoRepositoryAsync.Filter.Eq(nameof(DeveloperInfo.ID), param.DevID)
                & DeveloperInfoRepositoryAsync.Filter.Eq(nameof(DeveloperInfo.State), Mc.Mall.Enum.Status.Normal));
            if (develop == null)
            {
                const string message = "删除失败,开发者已被冻结";
                await cpiiRepAsync.WriteBatchDeleteLog(param.MallID, param.OperatingID, param.OperatingName, new
                {
                    param.MallID,
                    param.DevID,
                    param.APPID,
                    PICMIDList = picmIds
                }, null, false, message);
                result.Code = MPCode.DevelopIsNotAtRightState;
                result.Message = "删除失败," + MPCode.DevelopIsNotAtRightState.Description();
                return result;
            }

            var app = await appRepAsync.GetAsync(AppRepositoryAsync.Filter.Eq(nameof(App.ID), param.APPID)
                & AppRepositoryAsync.Filter.Eq(nameof(App.MallID), param.MallID)
                & AppRepositoryAsync.Filter.Eq(nameof(App.DeveloperInfoID), param.DevID));
            if (app == null)
            {
                const string message = "删除失败，应用不存在或不属于当前开发者";
                await cpiiRepAsync.WriteBatchDeleteLog(param.MallID, param.OperatingID, param.OperatingName, new
                {
                    param.MallID,
                    param.DevID,
                    param.APPID,
                    PICMIDList = picmIds
                }, null, false, message);
                result.Code = MPCode.ParamsError;
                result.Message = message;
                return result;
            }

            var records = await cpiiRepAsync.GetByPICMIDList(picmIds);
            var grouped = records.GroupBy(x => x.PICMID).ToList();
            if (grouped.Count != picmIds.Count || grouped.Any(x => x.Count() != 1))
            {
                return await FailBatchDelete(param, picmIds, records, "部分投放配置已发生变化，请刷新后重试。");
            }

            var owned = grouped.Select(x => x.First()).ToList();
            if (owned.Any(x => x.MallID != param.MallID || x.DeveloperInfoID != param.DevID || x.AppID != param.APPID))
            {
                await cpiiRepAsync.WriteBatchDeleteLog(param.MallID, param.OperatingID, param.OperatingName, new
                {
                    param.MallID,
                    param.DevID,
                    param.APPID,
                    PICMIDList = picmIds
                }, null, false, "删除失败，无权操作其他应用的投放券");
                result.Code = MPCode.Fail;
                result.Message = "删除失败，无权操作其他应用的投放券";
                return result;
            }

            var notActive = owned.Where(x => x.State != Mc.Mall.Enum.Status.Normal).ToList();
            if (notActive.Count > 0)
            {
                if (notActive.Count == owned.Count && notActive.All(x => x.State == Mc.Mall.Enum.Status.Deleted))
                {
                    result.Code = MPCode.Success;
                    result.Data.DeletedCount = owned.Count;
                    result.Message = "删除成功，已删除 " + owned.Count + " 张投放券";
                    await cpiiRepAsync.WriteBatchDeleteLog(param.MallID, param.OperatingID, param.OperatingName, owned, new
                    {
                        Result = "Idempotent",
                        DeletedCount = owned.Count,
                        param.APPID,
                        param.DevID,
                        PICMIDList = picmIds
                    }, true, null);
                    return result;
                }
                var brief = FormatCouponBrief(notActive);
                var changedMessage = "部分投放配置已发生变化，请刷新后重试。";
                if (!string.IsNullOrEmpty(brief))
                {
                    changedMessage += brief;
                }
                return await FailBatchDelete(param, picmIds, owned, changedMessage);
            }

            var deleteList = owned.Select(info => new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity
            {
                ID = info.PICMID,
                ThirdPartyID = info.ID
            }).ToList();
            var apiResult = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(
                new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                {
                    MallID = param.MallID,
                    UserID = param.OperatingID,
                    UserName = param.OperatingName,
                    DeletePutInCoupon = deleteList
                });
            var couponFailed = apiResult == null || apiResult.Code != Coupon.API.ClientCode.APIClientCode.Success
                || (apiResult.Data != null && !string.IsNullOrEmpty(apiResult.Data.FailKey));
            if (couponFailed)
            {
                var failMessage = "删除失败，本次批量删除未生效，请处理后重试";
                if (apiResult != null && !string.IsNullOrWhiteSpace(apiResult.Message))
                {
                    failMessage += "：" + apiResult.Message;
                }
                return await FailBatchDelete(param, picmIds, owned, failMessage);
            }

            try
            {
                await cpiiRepAsync.DeleteMany(owned, param.APPID, param.OperatingID, param.OperatingName);
            }
            catch (Exception ex)
            {
                await cpiiRepAsync.WriteBatchDeleteLog(param.MallID, param.OperatingID, param.OperatingName, owned, null, false, ex.Message);
                result.Code = MPCode.Fail;
                result.Message = "删除失败，本次批量删除未生效，请刷新后确认最新状态";
                return result;
            }

            result.Code = MPCode.Success;
            result.Data.DeletedCount = owned.Count;
            result.Message = "删除成功，已删除 " + owned.Count + " 张投放券";
            return result;
        }

        private async Task<MPResponse<BatchDeleteCouponRulePutInResult>> FailBatchDelete(BatchDeleteCouponRulePutInParamForMall param, List<long> picmIds, List<CouponPutInInfo> records, string message)
        {
            await cpiiRepAsync.WriteBatchDeleteLog(param.MallID, param.OperatingID, param.OperatingName, new
            {
                param.MallID,
                param.DevID,
                param.APPID,
                PICMIDList = picmIds,
                Records = records
            }, null, false, message);
            return new MPResponse<BatchDeleteCouponRulePutInResult>
            {
                Code = MPCode.Fail,
                Message = message,
                Data = new BatchDeleteCouponRulePutInResult()
            };
        }

        private static string FormatCouponBrief(IEnumerable<CouponPutInInfo> list)
        {
            var parts = list.Select(x =>
            {
                var name = string.IsNullOrWhiteSpace(x.CouponName) ? ("投放" + x.PICMID) : x.CouponName;
                return string.IsNullOrWhiteSpace(x.CouponRuleNo) ? name : name + "（" + x.CouponRuleNo + "）";
            }).Distinct().Take(5).ToList();
            return parts.Count == 0 ? "" : "涉及：" + string.Join("、", parts);
        }

        #endregion

        /// <summary>
        /// 修改应用信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse> UpdateAppName(string APPID, string name, long updateID, string updateName)
        {
            MPResponse res = new MPResponse();
            var state = await appRepAsync.ModifyName(APPID, name, updateID, updateName);
            if (state)
            {
                res.Code = MPCode.Success;
            }
            else
            {
                res.Code = MPCode.Fail;
            }
            return res;
        }
    }
}
