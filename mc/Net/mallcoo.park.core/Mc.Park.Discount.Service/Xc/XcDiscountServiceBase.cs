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
    /// 新城 优惠基础类
    /// </summary>
    public class XcDiscountServiceBase : BaseDiscountService
    {
        /// <summary>
        /// 新城验证 单车牌单日是否可使用权益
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
        /// 限制单人单日单车牌
        /// </summary>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByUser(long mallID, long uid, string plateNo, int type)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            var useRecord = await xcDiscountUseInfoRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && x.CreateTime == DateTime.Now.Date/* && x.UseType == type*/);
            if (useRecord != null)
            {
                if (useRecord.PlateNo.Equals(plateNo))//同车牌不判权益
                {
                }
                else //不同车牌都不可用
                {
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = Code.CodeEnum.RightHasUsed.GetDesc() + " " + uid;
                }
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
            //查询各种优惠的单车牌限制数
            var discount = await parkCouponWhiteListRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID && x.Type == 1);
            if (discount != null)
            {
                int useNumberLimit = 0;
                switch (type)
                {
                    case 1:
                        useNumberLimit = discount.PlateUseNumberByMultiCoupon;
                        break;
                    case 2:
                        useNumberLimit = discount.PlateUseNumberByCoupon;
                        break;
                    case 3:
                        useNumberLimit = discount.PlateUseNumberByMallAllowance;
                        break;
                    case 4:
                        useNumberLimit = discount.PlateUseNumberByMemberRight;
                        break;
                    case 5:
                        useNumberLimit = discount.PlateUseNumberByBonusRight;
                        break;
                }
                if (useNumberLimit > 0)
                {
                    //查询该车牌当天的优惠使用记录
                    var useInfoList = await xcDiscountUseInfoRepo.GetListAsync(x => x.MallID == mallID && x.PlateNo == plateNo && x.CreateTime == DateTime.Now.Date, sortExp: x => x.CreateTime, sortType: SortType.Descending);
                    if (useInfoList != null && useInfoList.Count > 0)
                    {
                        int count = 0;
                        foreach (var useInfo in useInfoList)
                        {
                            //判断当前用户的各个权益 同车牌无限使用
                            var userUsedRight = useInfo.UserUsedRightList.FirstOrDefault(x => x.UID == uid);
                            if (userUsedRight != null)
                            {
                                continue;
                            }
                            count += useInfo.UserUsedRightList.Count;
                        }
                        //判断车辆限制的用户数
                        if (count >= useNumberLimit)
                        {
                            result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                            result.Message = Code.CodeEnum.RightHasUsed.GetDesc() + " " + plateNo;
                            return result;
                        }
                    }
                }
            }
            return result;
        }

        /// <summary>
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
