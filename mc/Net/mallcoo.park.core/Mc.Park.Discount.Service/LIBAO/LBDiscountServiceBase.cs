using MallCoo.Framework.MongoDB;
using Mc.Mall.Code;
using Mc.Park.Entity;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 丽宝
    /// </summary>
    public class LBDiscountServiceBase : BaseDiscountService
    {

        /// <summary>
        /// 验证 单车牌单日是否可使用权益
        /// 一个车牌一天只能使用一次会员权益优惠（一个会员一天也只能使用一次权益）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <param name="type"></param>
        /// <param name="limitUser">限制单人单日单车牌</param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckDiscountUsedInfo(long mallID, long parkID, string plateNo, int type, long uid)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            var checkUserOnePlateRes = await CheckByUser(mallID, uid, plateNo, type);
            if (checkUserOnePlateRes.Code != 1)
            {
                return checkUserOnePlateRes;
            }

            var checkByPlate = await CheckByPlate(mallID, uid, parkID, plateNo, type);
            if (checkByPlate.Code != 1)
            {
                return checkByPlate;
            }
            return result;
        }


        /// <summary>
        /// 限制单人权益
        /// </summary>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByUser(long mallID, long uid, string plateNo, int type)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            var useRecord = await xcDiscountUseInfoRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && x.CreateTime == DateTime.Now.Date);
            if (useRecord != null)
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = Code.CodeEnum.RightHasUsed.GetDesc() + " " + uid;
            }
            return result;
        }

        /// <summary>
        /// 按车牌 限制使用人数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByPlate(long mallID, long uid, long parkID, string plateNo, int type)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            //查询该车牌当天的优惠使用记录
            var useInfoList = await xcDiscountUseInfoRepo.GetListAsync(x => x.MallID == mallID && x.PlateNo == plateNo && x.CreateTime == DateTime.Now.Date, sortExp: x => x.CreateTime, sortType: SortType.Descending);
            if (useInfoList?.Count > 0)
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = Code.CodeEnum.RightHasUsed.GetDesc() + " " + plateNo;
                return result;
            }
            return result;
        }

        // <summary>
        /// 插入记录
        /// </summary>
        /// <param name="order"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        protected async Task InsertDiscountUseInfo(ParkFeeOrder order, int type)
        {
            XCDiscountUseInfo useInfo = new XCDiscountUseInfo();
            useInfo.MallID = order.MallID;
            useInfo.ParkID = order.ParkID;
            useInfo.PlateNo = order.PlateNo;
            var userUsedRight = new UserUsedRight();
            userUsedRight.UID = order.UID;
            userUsedRight.TypeList.Add(type);
            useInfo.UserUsedRightList.Add(userUsedRight);
            useInfo.UID = order.UID;
            await xcDiscountUseInfoRepo.InsertAsync(useInfo);
        }

        /// <summary>
        /// 删除 回滚
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        protected async Task DeleteDiscountUseInfo(ParkFeeOrder order, int type)
        {
            var userRecord = await xcDiscountUseInfoRepo.FindOneAndDeleteAsync(u => u.MallID == order.MallID && u.UID == order.UID && u.CreateTime == DateTime.Now.Date);
            if (userRecord == null)
            {
                var useInfo = await xcDiscountUseInfoRepo.GetAsync(x => x.MallID == order.MallID && x.PlateNo == order.PlateNo && x.CreateTime == DateTime.Now.Date, sortExp: x => x.CreateTime, sortType: SortType.Descending);
                if (useInfo != null)
                {
                    int index = useInfo.UserUsedRightList.FindIndex(x => x.UID == order.UID);
                    useInfo.UserUsedRightList[index].TypeList.Remove(type);
                    if (useInfo.UserUsedRightList[index].TypeList.Count == 0)
                        useInfo.UserUsedRightList.RemoveAt(index);
                    useInfo.UpdateTime = DateTime.Now;
                    await xcDiscountUseInfoRepo.UpdateOneAsync(x => x.ID == useInfo.ID, useInfo);
                }
            }
        }
    }
}
