using Mallcoo.XmlConfigHelper;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    public class ParkUserService : BasicParkService
    {
        /// <summary>
        /// 设置用户权益
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="mobile"></param>
        /// <param name="cardNo"></param>
        /// <param name="pid"></param>
        /// <param name="ctid"></param>
        /// <returns></returns>
        public async Task<MemberRightsResponse> SetUserRight(long mallID, long uid, string mobile, string cardNo, long pid, long ctid)
        {
            MemberRightsResponse result = new MemberRightsResponse();

            await memberRightsLogRepo.InsertAsync(new MemberRightsLog(mallID, uid, mobile, cardNo, pid, ctid));

            result.Data = new MemberRightsModel();
            result.Data.Success = true;
            return result;
        }

        /// <summary>
        /// 获取用户权益
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<MemberRightsResponse> GetUserRight(long mallID, long uid)
        {
            MemberRightsResponse result = new MemberRightsResponse();
            result.Data = new MemberRightsModel();
            result.Data.Success = true;

            if (uid == 0)
            {
                return result;
            }

            var order = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.UID == uid
            && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date)
            && x.MemberRightAmountOffset > 0 && x.OrderStatus == PayOrderStatus.Payed && x.ExternCallStatus == Enum.ExternCallStatus.Success && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess);
            if (order == null)
            {
                return result;
            }

            result.Data.IsUseRight = 1;
            return result;
        }

        /// <summary>
        /// 获取常用车牌列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="openid"></param>
        /// <returns></returns>
        public async Task<CommonPlateListResponse> GetCommonPlateList(long mallID, long parkId, long uid, string openid, string uuid, int carInpuType)
        {
            CommonPlateListResponse result = new CommonPlateListResponse();
            result.Data = new CommonPlateModel();
            result.Data.PlateNoList = new List<string>();
            if(parkId == 0)
            {
                var list = await parkRepo.ParkList(mallID);
                if(list != null && list.Count > 0)
                {
                    parkId = list[0].ID;
                }
            }
            var plateNoList = await commonPlateRepo.GetPlateNoListByUIDOrOpenId(mallID, parkId, uid, openid, uuid, carInpuType, 50);
            //plateNoList.Reverse();
            //plateNoList.ForEach(x => {
            //    if (!string.IsNullOrWhiteSpace(x.PlateNo))
            //    {
            //        result.Data.PlateNoList.Add(x.PlateNo.Replace("-", ""));
            //    }
            //});
            result.Data.PlateNoList = CommonUtil.GetHistoryPlateNoList(plateNoList);
            result.Data.DefaultPlateNo = result.Data.PlateNoList.Count > 0 ? result.Data.PlateNoList[0] : "";

            var park = await parkRepo.GetAsync(x => x.ID == parkId && x.MallID == mallID);
            result.Data.PayDesc = park == null ? "" : park.PayDesc;//.Replace("\r\n", "</br>");
            result.Data.DefaultProvince = (park == null || string.IsNullOrWhiteSpace(park.DefaultProvince)) ? "京" : park.DefaultProvince;
            result.Data.Ad = mallID.GetDefaultConfig("Advertisement");

            if (uid != 0)
            {
                //获取用户
                var user = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallID, UID = uid });
                if (user.Code == 1 && user.Data != null)
                {
                    result.Data.DefaultPlateNo = string.IsNullOrWhiteSpace(user.Data.CarNO) ? result.Data.DefaultPlateNo : user.Data.CarNO;
                }
            }

            result.Data.DefaultPlateNo = result.Data.DefaultPlateNo.Replace("-", "");

            return result;
        }

        /// <summary>
        /// 获取常用车牌列表 不区分车场
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="openid"></param>
        /// <returns></returns>
        public async Task<CommonPlateListResponse> GetCommonPlateListV2(long mallID, long parkId, long uid, string openid, string uuid, int carInputType)
        {
            CommonPlateListResponse result = new CommonPlateListResponse();
            result.Data = new CommonPlateModel();
            result.Data.PlateNoList = new List<string>();
            if (parkId == 0)
            {
                var list = await parkRepo.ParkList(mallID);
                if (list != null && list.Count > 0)
                {
                    parkId = list[0].ID;
                }
            }
            var plateNoList = await commonPlateRepo.GetPlateNoListByUIDOrOpenId(mallID, 0, uid, openid, uuid, carInputType, 50);
            //plateNoList.Reverse();
            //plateNoList.ForEach(x => {
            //    if (!string.IsNullOrWhiteSpace(x.PlateNo)) { 
            //        result.Data.PlateNoList.Add(x.PlateNo.Replace("-", ""));
            //    }
            //});
            result.Data.PlateNoList = CommonUtil.GetHistoryPlateNoList(plateNoList);
            result.Data.DefaultPlateNo = result.Data.PlateNoList.Count > 0 ? result.Data.PlateNoList[0] : "";

            var park = await parkRepo.GetAsync(x => x.ID == parkId && x.MallID == mallID);
            result.Data.PayDesc = park == null ? "" : park.PayDesc;//.Replace("\r\n", "</br>");
            result.Data.DefaultProvince = (park == null || string.IsNullOrWhiteSpace(park.DefaultProvince)) ? "京" : park.DefaultProvince;
            result.Data.Ad = "";
            result.Data.DefaultPlateNo = "";

            return result;
        }

        /// <summary>
        /// 删除常用车牌列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="openid"></param>
        /// <returns></returns>
        public async Task<CommonPlateListResponse> DelCommonPlateList(long mallID, long parkId, long uid, string openid, string uuid, int carInputType)
        {
            CommonPlateListResponse result = new CommonPlateListResponse();
            result.Data = new CommonPlateModel();
            result.Data.PlateNoList = new List<string>();
            await commonPlateRepo.DelPlateNoListByUIDOrOpenId(mallID, parkId, uid, openid, uuid, carInputType);

            return result;
        }

        /// <summary>
        /// 添加常用车牌
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkId"></param>
        /// <param name="uid"></param>
        /// <param name="openid"></param>
        /// <returns></returns>
        public async Task<CommonPlateListResponse> AddCommonPlateList(long mallID, long parkId, long uid, string openid, string plateNo, string uuid, int carInputType)
        {
            CommonPlateListResponse result = new CommonPlateListResponse();
            result.Data = new CommonPlateModel();
            result.Data.PlateNoList = new List<string>();
            if (!string.IsNullOrWhiteSpace(plateNo) && (uid > 0 || !string.IsNullOrWhiteSpace(openid) || !string.IsNullOrWhiteSpace(uuid)))
            {
                var commonPlate = new CommonPlate(mallID, parkId, uid, openid, plateNo, uuid);
                commonPlate.CarInputType = carInputType;
                await commonPlateRepo.AddorUpdate(commonPlate);
            }

            return result;
        }

        /// <summary>
        /// 添加已缴费车牌
        /// </summary>
        /// <param name="parkFeeOrder"></param>
        /// <returns></returns>
        public async Task AddPayedPlate(ParkFeeOrder parkFeeOrder)
        {
            try
            {
                if (parkFeeOrder.ParkOrderStatus == Enum.ParkOrderStatus.Success)
                {
                    if (!string.IsNullOrWhiteSpace(parkFeeOrder.PlateNo) && (parkFeeOrder.UID > 0 || !string.IsNullOrWhiteSpace(parkFeeOrder.OpenId) || !string.IsNullOrWhiteSpace(parkFeeOrder.UUID)))
                    {
                        var plate = new CommonPlate(parkFeeOrder.MallID, parkFeeOrder.ParkID, parkFeeOrder.UID, parkFeeOrder.OpenId, parkFeeOrder.PlateNo, parkFeeOrder.UUID, true);
                        plate.CarInputType = parkFeeOrder.CarInputType;
                        await commonPlateRepo.AddorUpdate(plate);
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// 根据车牌获取车场用户
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<GetParkUserResponse> GetParkUserByPlateNo(long mallID, string parkCode, string plateNo)
        {
            GetParkUserResponse result = new GetParkUserResponse();

            var park = await parkRepo.GetAsync(x => x.MallID == mallID && x.ParkCode == parkCode);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            var commonPlate = await commonPlateRepo.GetAsync(x => x.MallID == mallID && x.ParkID == park.ID && x.PlateNo == plateNo, null, x => x.ID,SortType.Descending);
            var userID = commonPlate == null ? 0 : commonPlate.UID;

            result.Data = new ParkUserModel() { ID = userID, ParkID = park.ID, ParkName = park.ParkName };
            return result;
        }

        /// <summary>
        /// 获取用户卡等级
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<GetMemberRightResponse> GetMemberGrade(long mallID, long uid)
        {
            GetMemberRightResponse result = new GetMemberRightResponse();
            MallCardCModel mallCardRes = null;
            //获取会员卡
            var mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, UserID = uid, ISRealBonus = false });
            if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) mallCardRes = mallCard.Data;
            result.Data = new MemberRightModel();

            if (mallCardRes != null)
                result.Data.MemberGrade = mallCardRes.CardTitle;
            return result;
        }

        /// <summary>
        /// 获取常用车牌列表 不区分车场
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="openid"></param>
        /// <returns></returns>
        public async Task<CommonPlateListResponse> GetCommonPlateListForA(long mallID, long parkId, long uid, string openid, string uuid, int carInputType)
        {
            CommonPlateListResponse result = new CommonPlateListResponse();
            result.Data = new CommonPlateModel();
            result.Data.PlateNoList = new List<string>();

            var plateNoList = new List<CommonPlate>();
            if (uid > 0)
            {
                plateNoList = await commonPlateRepo.GetPlateNoListByUIDOrOpenId(mallID, 0, uid, openid, uuid, carInputType, 50);
            }

            result.Data.PlateNoList = CommonUtil.GetHistoryPlateNoList(plateNoList);
            result.Data.DefaultPlateNo = result.Data.PlateNoList.Count > 0 ? result.Data.PlateNoList[0] : "";

            var park = await parkRepo.GetAsync(x => x.ID == parkId && x.MallID == mallID);
            result.Data.DefaultProvince = (park == null || string.IsNullOrWhiteSpace(park.DefaultProvince)) ? "京" : park.DefaultProvince;

            return result;
        }

    }
}
