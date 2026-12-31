﻿﻿﻿using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Service.ContractModel;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty;
using Mc.OpenPlatform.Service.Repository.Basic;
using Mc.OpenPlatform.Service.Repository.ThirdParty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ThirdParty
{
    /// <summary>
    /// 第三方商户相关处理 
    /// </summary>
    public class ThirdPartyShopService
    {
        #region GetInstance
        private static readonly Lazy<ThirdPartyShopService> _lazy = new Lazy<ThirdPartyShopService>(() => { return new ThirdPartyShopService(); });
        public static ThirdPartyShopService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private ThirdPartyShopService() { }
        #endregion

        #region 初始化Repository

        private static DeveloperInfoRepositoryAsync devRepAsync
        {
            get { return RepositoryContainer.Resolve<DeveloperInfoRepositoryAsync>(); }
        }

        private static AppKeyRepositoryAsync appKeyRepAsync
        {
            get { return RepositoryContainer.Resolve<AppKeyRepositoryAsync>(); }
        }

        private static AppRepositoryAsync appRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<AppRepositoryAsync>();
            }
        }

        private static ThirdPartyShopCodeRepositoryAsync tpscRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<ThirdPartyShopCodeRepositoryAsync>();
            }
        }

        private static ThirdPartySysTypeService tpsTypeService
        {
            get
            {
                return RepositoryContainer.Resolve<ThirdPartySysTypeService>();
            }
        }
        #endregion

        #region 根据用户账号信息 + 第三方商户外部编号 获取其对应的猫酷商户编号
        /// <summary>
        /// 根据用户账号信息 + 第三方商户外部编号 获取其对应的猫酷商户编号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<long>> GetShopIDByThirdCode(GetShopIDByThirdCodeParam request)
        {
            ResponseModel<long> response = new ResponseModel<long>();
            var appID = request.AppID;
            #region 基础数据获取及验证
            #region 根据公钥获取AppID
            if (string.IsNullOrWhiteSpace(appID))
            {
                //通过公钥查询应用信息
                var appkey = await appKeyRepAsync.GetByPublicKey(request.PublicKey);
                if (appkey == null)
                {
                    response.Code = (int)ClientCode.PublicKeyError;
                    response.Message = ClientCode.PublicKeyError.Description();
                    return response;
                }

                //判断此公钥是否为临时公钥，且是否已经过期
                if (appkey.IsTemporary && appkey.AnnulTime > DateTime.Now)
                {
                    response.Code = (int)ClientCode.PublicKeyExpired;
                    response.Message = ClientCode.PublicKeyExpired.Description();
                    return response;
                }
            }
            #endregion

            #region 获取App并判断可用性
            //通过应用ID查询应用信息
            var app = await appRepAsync.GetByAppID(appID);
            if (app == null)
            {
                response.Code = (int)ClientCode.AppNotExistent;
                response.Message = ClientCode.AppNotExistent.Description();
                return response;
            }
            //判断是否为临时应用
            if (!app.IsPerpetual)
            {
                //判断应用是否开始
                if (app.BeginTime > DateTime.Now)
                {
                    response.Code = (int)ClientCode.AppNotStart;
                    response.Message = ClientCode.AppNotStart.Description();
                    return response;
                }

                //判断应用是否过期
                if (app.EndTime < DateTime.Now)
                {
                    response.Code = (int)ClientCode.AppExpired;
                    response.Message = ClientCode.AppExpired.Description();
                    return response;
                }
            }
            #endregion
            #endregion

            var tpsc = await tpscRepAsync.Get(app.MallID, app.DeveloperInfoID, request.TPSCCode);
            if (tpsc == null)
            {
                response.Code = (int)ClientCode.DataIsNull;
                response.Message = ClientCode.DataIsNull.Description();
                return response;
            }
            response.Data = tpsc.ShopID;

            return response;
        }
        #endregion

        #region 根据第三方平台ID获取商户列表
        /// <summary>
        /// 根据第三方平台ID获取商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<ThirdPartyShopCodeModel>>> GetShopIDListByThird(GetShopIDListByThirdParam request)
        {
            ResponseModel<List<ThirdPartyShopCodeModel>> response = new ResponseModel<List<ThirdPartyShopCodeModel>>();

            var list = await tpscRepAsync.GetList(request.MallID, request.TPSTID);
            if (list == null || !list.Any())
            {
                response.Code = (int)ClientCode.DataIsNull;
                response.Message = ClientCode.DataIsNull.Description();
                return response;
            }
            response.Data = list.Select(o => new ThirdPartyShopCodeModel()
            {
                ShopID = o.ShopID,
                ShopCode = o.ThirdPartyCode
            }).ToList();

            return response;
        }
        #endregion
        
        #region 根据第三方平台ID获取商户列表
        /// <summary>
        /// 根据第三方平台ID获取商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<ThirdPartyShopCodeModelV2>>> GetShopIdListByThirdAndCode(GetShopIdListByThirdAndCodeParam request)
        {
            ResponseModel<List<ThirdPartyShopCodeModelV2>> response = new ResponseModel<List<ThirdPartyShopCodeModelV2>>();

            var list = await tpscRepAsync.GetListByThirdAndCode(request.ThirdPartyCode, request.TPSTID);
            if (list == null || !list.Any())
            {
                response.Code = (int)ClientCode.DataIsNull;
                response.Message = ClientCode.DataIsNull.Description();
                return response;
            }
            response.Data = list.Select(o => new ThirdPartyShopCodeModelV2()
            {
                ShopID = o.ShopID,
                ShopCode = o.ThirdPartyCode,
                MallID = o.MallID
            }).ToList();

            return response;
        }
        #endregion

        #region 根据商户ShopID,开发者DevID获取第三方ThirdCode
        /// <summary>
        /// 根据商户ShopID,开发者DevID获取第三方ThirdCode
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<ThirdPartyShopCodeModel>>> GetThirdCodeByShopID(GetThirdCodeByShopIDParm request)
        {
            ResponseModel<List<ThirdPartyShopCodeModel>> response = new ResponseModel<List<ThirdPartyShopCodeModel>>();

            List<ThirdPartyShopCode> list = new List<ThirdPartyShopCode>();

            //开发者查询
            if (request.ThirdType == 1)
            {
                list = await tpscRepAsync.GetShopCode(request.MallID, request.ShopID, request.DevID.Value);
            }
            //平台查询
            if (request.ThirdType == 2)
            {
                list = await tpscRepAsync.GetShopCode(request.MallID, request.ShopID, request.TPSTID);
            }
            if (list == null)
            {
                response.Code = (int)ClientCode.DataIsNull;
                response.Message = ClientCode.DataIsNull.Description();
                return response;
            }
            response.Data = list.Select(o => new ThirdPartyShopCodeModel()
            {
                ShopID = o.ShopID,
                ShopCode = o.ThirdPartyCode
            }).ToList();

            return response;
        }
        #endregion

        #region  通过商户ID获取第三方商户信息
        public async Task<GetThirdShopListResponse> GetThirdPartyShopListByShopID(GetThirdShopListByShopIDParm request)
        {
            GetThirdShopListResponse result = new GetThirdShopListResponse();
            result.Data = new ThirdPartyShopListModel();

            var list = await tpscRepAsync.GetThirdPartyShopCodeList(request.MallID, request.ShopID);
            var thirdDevList = list.Where(t => t.IsInline == true).ToList();
            var thirdPlatform = list.Where(t => t.IsInline == false).ToList();

            result.Data.ThirdDevList = thirdDevList.Select(t => new ThirdDev()
            {
                DevID = t.DevID,
                DevShopID = t.ThirdPartyCode

            }).ToList();

            result.Data.ThirdPlatformList = thirdPlatform.Select(t => new ThirdPlatform()
            {
                PtfID = t.TPSTID,
                PtfShopID = t.ThirdPartyCode

            }).ToList();

            return result;
        }
        #endregion

        #region 根据商场ID，第三方平台ID，第三方商户ID 获取其对应的猫酷商户ID

        /// <summary>
        /// 根据商场ID，第三方平台ID，第三方商户ID 获取其对应的猫酷商户ID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<long>> GetShopIDByThirdCodeAndTPSID(GetShopIDByThirdCodeAndTPSIDParam request)
        {
            ResponseModel<long> response = new ResponseModel<long>();
            var tpsc = await tpscRepAsync.GetOneByTpsAsync(request.MallID, request.TPSID, request.ThirdPartyCode);
            if (tpsc == null)
            {
                response.Code = (int)ClientCode.DataIsNull;
                response.Message = ClientCode.DataIsNull.Description();

            }
            else
            {
                response.Code = (int)ClientCode.Success;
                response.Data = tpsc.ShopID;
                return response;
            }
            return response;
        }
        #endregion

        #region 获取商户信息(shopID、crmShopID、devShopID)
        /// <summary>
        /// 获取商户信息(shopID、crmShopID、devShopID)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetShopInfoModelResponse> GetShopInfo(GetShopInfoParam request)
        {
            GetShopInfoModelResponse response = new GetShopInfoModelResponse();
            response.Data = new ShopInfoModel();

            if (request.McShopID.HasValue) {
                var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mc.Mall.Service.ContractModel.GetShopInfoRequest { MallID = request.MallID, ShopID = request.McShopID.Value });
                
                if (shopRes.Code == 1 && shopRes.Data.ShopID > 0)
                {
                    var list = await tpscRepAsync.GetThirdPartyShopCodeList(request.MallID, shopRes.Data.ShopID, true);
                    var thirdDevList = list.Where(t => t.DevID == request.DevID).ToList();

                    response.Data.McShopID = shopRes.Data.ShopID;
                    response.Data.CrmShopID = shopRes.Data.ShopCode;
                    response.Data.DevShopIDList = thirdDevList.Select(t => t.ThirdPartyCode).ToList();
                }
                else {
                    response.Code = shopRes.Code;
                    response.Message = shopRes.Message;
                }
                return response;

            }
            if (!string.IsNullOrEmpty(request.CrmShopID)) {
                var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mc.Mall.Service.ContractModel.GetShopInfoRequest { MallID = request.MallID, ShopID = 0, ShopCode = request.CrmShopID });
                if (shopRes.Code == 1 && shopRes.Data.ShopID > 0)
                {
                    var list = await tpscRepAsync.GetThirdPartyShopCodeList(request.MallID, shopRes.Data.ShopID, true);
                    var thirdDevList = list.Where(t => t.DevID == request.DevID).ToList();

                    response.Data.McShopID = shopRes.Data.ShopID;
                    response.Data.CrmShopID = shopRes.Data.ShopCode;
                    response.Data.DevShopIDList = thirdDevList.Select(t => t.ThirdPartyCode).ToList();
                }
                else
                {
                    response.Code = shopRes.Code;
                    response.Message = shopRes.Message;
                }
                return response;

            }

            if (!string.IsNullOrEmpty(request.DevShopID)) {
                var tpsc = await tpscRepAsync.Get(request.MallID, request.DevID, request.DevShopID);
                if (tpsc == null)
                {
                    response.Code = (int)ClientCode.DataIsNull;
                    response.Message = ClientCode.DataIsNull.Description();
                    return response;
                }else
                {
                    response.Data.McShopID = tpsc.ShopID;
                    var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mc.Mall.Service.ContractModel.GetShopInfoRequest { MallID = request.MallID, ShopID = tpsc.ShopID });
                    if (shopRes.Code==1 && shopRes.Data!=null) {
                        response.Data.CrmShopID = shopRes.Data.ShopCode;
                    }
                    response.Data.DevShopIDList = new List<string>()
                    {
                        tpsc.ThirdPartyCode
                    };
                        
                    return response;
                }
            }

            return response;
        }
        #endregion

        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AddThirdPartyShopCode(AddThirdPartyShopCodeParam param)
        {
            long devID = 0;
            if (param.ThirdPartyType == "1")
            {

                if (!long.TryParse(param.ThirdPartyID, out devID))
                {
                    return ResponseBuilder.Create(ClientCode.Fail, "开发者ID转long类型失败");
                }
                var developerInfoList = await GetDeveloperInfoPList(param.MallID);
                if (developerInfoList != null && developerInfoList.Count > 0)
                {
                    var developerInfo = developerInfoList.Find(t => t.ID == devID);
                    if (developerInfo == null)
                    {
                        return ResponseBuilder.Create(ClientCode.Fail, "开发者ID不存在");
                    }
                }
                else
                {
                    return ResponseBuilder.Create(ClientCode.Fail, "无开发者信息");
                }

            }
            else if (param.ThirdPartyType == "2")
            {
                var thirdPartySysTypeList = await tpsTypeService.GetThirdPartySysTypeAll();
                if (thirdPartySysTypeList != null && thirdPartySysTypeList.Count > 0)
                {
                    var thirdPartySysType = thirdPartySysTypeList.Find(t => t.ID == param.ThirdPartyID);
                    if (thirdPartySysType == null)
                    {
                        ResponseBuilder.Create(ClientCode.Fail, "平台ID不存在");
                    }
                }
                else
                {
                    return ResponseBuilder.Create(ClientCode.Fail, "无平台信息");
                }

            }
            else {
                return ResponseBuilder.Create(ClientCode.Fail, "无效的第三方类型");
            }

            var list = await tpscRepAsync.GetListExist(param);
            if (list!=null && list.Count>0)
            {
                return ResponseBuilder.Create(ClientCode.Fail, "该平台或开发者已与(" + list[0].ShopID + ")关联外部ID:" + list[0].ThirdPartyCode + "，无法再次关联到别的商户，如要更改关联商户，请先删除原关联！");
            }
            ThirdPartyShopCode entity = new ThirdPartyShopCode() {
                MallID = param.MallID,
                ShopID = param.ShopID,
                ThirdPartyCode = param.ThirdPartyCode,
                CreateID = 0,
                CreateName = "新增第三方商户接口",
                CreateTime = DateTime.Now,
            };
            entity.IsInline = param.ThirdPartyType == "1" ? true : false;
            if (param.ThirdPartyType == "1")
            {
                entity.IsInline = true;
                entity.DevID = devID;
            }
            else {
                entity.IsInline = false;
                entity.TPSTID = param.ThirdPartyID;
            }
            #region 数据处理

            await tpscRepAsync.Add(entity);

            if (entity.ID < 1)
            {
                return ResponseBuilder.Create(ClientCode.Fail, "新增失败");
            }

            #endregion

           return ResponseBuilder.Create(ClientCode.Success);
        }

        #endregion

        #region 根据多个商户ID获取第三方商户信息
        /// <summary>
        /// 根据多个商户ID获取第三方商户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<ThirdPartyShopCodeModel>>> GetThirdCodeByMultiShopIDs(GetThirdCodeByMultiShopIDsParm request)
        {
            ResponseModel<List<ThirdPartyShopCodeModel>> response = new ResponseModel<List<ThirdPartyShopCodeModel>>();
            response.Data = new List<ThirdPartyShopCodeModel>();

            var allShopCodes = new List<ThirdPartyShopCode>();
            foreach (var shopID in request.ShopIDs)
            {
                var shopCodes = await tpscRepAsync.GetThirdPartyShopCodeList(request.MallID, shopID);
                allShopCodes.AddRange(shopCodes);
            }

            if (allShopCodes.Count == 0)
            {
                response.Code = (int)ClientCode.DataIsNull;
                response.Message = ClientCode.DataIsNull.Description();
                return response;
            }

            response.Data = allShopCodes.Select(o => new ThirdPartyShopCodeModel()
            {
                ShopID = o.ShopID,
                ShopCode = o.ThirdPartyCode
            }).ToList();

            return response;
        }
        #endregion

        #region 获取商场所有开发者
        /// <summary>
        /// 获取所有开发者
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<List<DeveloperInfo>> GetDeveloperInfoPList(long mallID)
        {

            List<DeveloperInfo> resultList = new List<DeveloperInfo>();

            //获取所有开发者
            var developerInfoList = await devRepAsync.GetDeveloperInfoList();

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

            return resultList;
        }

        #endregion

    }
}
