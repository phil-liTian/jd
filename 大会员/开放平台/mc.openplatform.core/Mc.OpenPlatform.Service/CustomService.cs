using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Service.ContractModel;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.Custom;
using Mc.OpenPlatform.Service.Repository.Basic;
using Mc.OpenPlatform.Service.Repository.Custom;
using Mc.OpenPlatform.Service.ThirdParty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mc.OpenPlatform.Service
{
    public class CustomService
    {
        #region GetInstance
        private static readonly Lazy<CustomService> _lazy = new Lazy<CustomService>(() => { return new CustomService(); });
        public static CustomService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private CustomService() { }
        #endregion
        private CouponPutInInfoRepositoryAsync cpiiRepAsync
        {
            get { return RepositoryContainer.Resolve<CouponPutInInfoRepositoryAsync>(); }
        }
        private AppRepositoryAsync appRepository
        {
            get { return RepositoryContainer.Resolve<AppRepositoryAsync>(); }
        }

        public async Task<ResponseModel<CouponPutResponse>> CouponPutIn(CouponPutInParam request)
        {
            List<CouponPutInInfo> couponPutInInfos = new List<CouponPutInInfo>();
            if (request.PutInfoList != null && request.PutInfoList.Count > 0)
            {
                var AddCVRIDs = request.PutInfoList.Select(x => x.CVRID).Distinct().ToList();
                couponPutInInfos = await cpiiRepAsync.GetByCVRIDs(request.APPID, AddCVRIDs);
            }
            var app = await appRepository.GetByAppID(request.APPID);
            if (app == null)
            {
                return ResponseBuilder.Create<CouponPutResponse>(ClientCode.Fail, "APPID 无效");
            }
            var _PutInfoList_Update = new List<Mc.Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
            var _PutInfoList_Add = new List<Mc.Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
            Mc.Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity _PutInfo = null;

            foreach (var item in request.PutInfoList)
            {
                _PutInfo = new Mc.Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity();

                var putinfo = couponPutInInfos.FirstOrDefault(n => n.CVRID == item.CVRID);
                if (putinfo == null)
                {
                    putinfo = new CouponPutInInfo();
                    putinfo.CVRID = item.CVRID;
                    putinfo.DeveloperInfoID = app.DeveloperInfoID;
                    putinfo.MallID = request.MallID;
                    putinfo.PICMID = 0;
                    putinfo.State = Mall.Enum.Status.Freezed;
                    putinfo.AppID = request.APPID;
                    putinfo.CouponName = item.CouponName;
                    putinfo.CouponRuleNo = item.CouponRuleNo;
                    putinfo.EDMaxGet = item.EDMaxGet;
                    putinfo.EPMaxGet = item.EPMaxGet;
                    putinfo.IsEDMaxGetInfinite = item.IsEDMaxGetInfinite;
                    putinfo.IsEPMaxGetInfinite = item.IsEPMaxGetInfinite;
                    putinfo.CouponType = item.CouponType;
                    putinfo.CreateTime = DateTime.Now;
                    putinfo.origin = 1;
                    putinfo.OperatingID = request.OperatingID;
                    putinfo.OperatingName = request.OperatingName;
                    await cpiiRepAsync.Add(putinfo, request.OperatingID, request.OperatingName);
                    _PutInfo.StoreCount = item.PutInStoreCount > 0 ? item.PutInStoreCount : item.OperationCount;
                }
                else
                {
                    _PutInfo.StoreCount = item.OperationCount != 0 ? item.OperationCount : item.PutInStoreCount;
                }
                _PutInfo.ID = putinfo.PICMID;
                _PutInfo.CardVoucherRuleID = item.CVRID;
                _PutInfo.EDMaxGet = item.EDMaxGet;
                _PutInfo.EPMaxGet = item.EPMaxGet;
                _PutInfo.IsEDMaxGetInfinite = item.IsEDMaxGetInfinite;
                _PutInfo.IsEPMaxGetInfinite = item.IsEPMaxGetInfinite;
                _PutInfo.PutInChannelID = 12;
                _PutInfo.ThirdPartyID = request.APPID;
                _PutInfo.ThirdPartyItemID = putinfo.ID;
                _PutInfo.ThirdPartyName = app.Name;
                _PutInfo.Type = (Mc.CouponCenter.Enum.CardVoucherType)item.CouponType;
                if (putinfo.PICMID < 1)
                {
                    _PutInfoList_Add.Add(_PutInfo);
                }
                else
                {
                    _PutInfoList_Update.Add(_PutInfo);
                }
            }
            var apiResult_update2 = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
            {
                MallID = request.MallID,
                UserID = request.OperatingID,
                UserName = request.OperatingName,
                AddPutInCoupon = _PutInfoList_Add,
                UpdatePutInCoupon = _PutInfoList_Update
            });
            if (apiResult_update2.Code == Coupon.API.ClientCode.APIClientCode.Success && string.IsNullOrEmpty(apiResult_update2.Data.FailKey))
            {
                var dto = new List<PutInEntity>();
                foreach (var item in _PutInfoList_Add)
                {
                    var key = Convert.ToString(item.ThirdPartyID + item.ThirdPartyItemID.ToString());
                    if (apiResult_update2.Data.ItemResult.ContainsKey(key))
                    {
                        var putInResult = apiResult_update2.Data.ItemResult[key];
                        await cpiiRepAsync.ModifyPICMID(Convert.ToInt64(item.ThirdPartyItemID), Convert.ToInt64(putInResult.PutInID));
                        dto.Add(new PutInEntity
                        {
                            ID = Convert.ToInt64(item.ThirdPartyItemID),
                            CardVoucherRuleID = Convert.ToInt64(item.CardVoucherRuleID),
                            PutInID = Convert.ToInt64(putInResult.PutInID),
                            Type = 1,
                            OperationCount = item.StoreCount
                        }); ;
                    }
                }
                foreach (var item in _PutInfoList_Update)
                {
                    var key = Convert.ToString(item.ThirdPartyID + item.ThirdPartyItemID.ToString());
                    if (apiResult_update2.Data.ItemResult.ContainsKey(key))
                    {
                        var putInResult = apiResult_update2.Data.ItemResult[key];
                        dto.Add(new PutInEntity
                        {
                            ID = Convert.ToInt64(item.ThirdPartyItemID),
                            CardVoucherRuleID = Convert.ToInt64(item.CardVoucherRuleID),
                            PutInID = Convert.ToInt64(putInResult.PutInID),
                            Type = 2,
                            OperationCount = item.StoreCount
                        });
                    }
                }
                return ResponseBuilder.Create<CouponPutResponse>(ClientCode.Success, new CouponPutResponse() { PutInEntites = dto });
            }
            else
            {
                return ResponseBuilder.Create<CouponPutResponse>(ClientCode.Fail, apiResult_update2.Message);
            }
        }

    }
}
