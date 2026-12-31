using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class YDBonusDiscountService : BaseDiscountService, IDiscountService
    {
        YDBonusCofingRepo ydBounsConfigRepo = RepositoryContainer.Resolve<YDBonusCofingRepo>();
        YDBounsDiscountUseInfoRepo ydBounsDiscountUseInfoRepo = RepositoryContainer.Resolve<YDBounsDiscountUseInfoRepo>();

        public YDBonusDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = "移动用户停车权益";
            result.Data.ShowType = 0;
            result.Data.Status = true;

            #region 异常会员
            if (request.CardNo == Code.CodeEnum.Exception.GetDesc() || request.Mobile == Code.CodeEnum.Exception.GetDesc()
                 || request.RefID == Code.CodeEnum.Exception.GetDesc()
                 || request.CardTitle == Code.CodeEnum.Exception.GetDesc()
                )
            {
                result.Data.Status = false;
                result.Data.IsShow = true;
                RightsModel mT = new RightsModel();
                mT.OrderRecord = request.OrderRecord;
                mT.RightsID = "";
                mT.Amount = 0;
                mT.Minutes = 0;
                mT.RightsType = 0;
                result.Data.RightsList.Add(mT);
                result.Data.ListTips = "系统异常暂无法为您提供优惠";
                return result;
            }
            if (request.Bonus == -2)
            {
                result.Data.IsShow = false;//不展示
                result.Data.Status = false;
                result.Data.ListTips = $"您的会员卡已冻结";
                return result;
            }
            if (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            var ydBounsConfig = await ydBounsConfigRepo.GetAsync(x => x.MallID == request.MallID);
            if (ydBounsConfig == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc() + "|配置不存在";
                return result;
            }

            var memberRight = await getYDBounsDiscountUseInfo(request.MallID, request.UID);
            if (memberRight == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc() + "|权益不存在";
                return result;
            }

            result.Data.IsShow = true;//展示
            result.Data.Status = true;

            RightsModel m = new RightsModel();
            m.OrderRecord = request.OrderRecord;
            m.RightsID = memberRight.ID;
            m.RightsType = 0;
            m.Amount = memberRight.Amount;
            m.Minutes = 0;
            if (m.RightsType == 0)
            {
                m.RightsName = $"已使用{memberRight.CYBonus}移动积分兑换的{(m.Amount / (double)100.0).ToString("0.##")}元停车优惠";
            }
            result.Data.RightsList.Add(m);

            return result;
        }

        /// <summary>
        /// 核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                string rightID = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }
                if (string.IsNullOrEmpty(rightID))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightID = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                if (!string.IsNullOrWhiteSpace(rightID) && (amount > 0 || minutes > 0))
                {
                    if (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }

                    //此处需要验证memberrightsid与uid相匹配
                    var memberRight = await ydBounsDiscountUseInfoRepo.GetListAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.CombineNo == rightID, readPreference: ReadPreference.PrimaryPreferred);
                    if (memberRight?.Count > 0)
                    {
                        if (memberRight.Sum(x => x.Amount) != amount)
                        {
                            result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                            result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                            return result;
                        }
                    }
                    else
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                        return result;
                    }

                    await ydBounsDiscountUseInfoRepo.UpdateManyAsync(filterExp: x => x.CombineNo == rightID, updateExp: u => u.Set(x => x.Status, 2).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UsedTime, DateTime.Now).Set( x => x.OrderTradeNo, order.OrderTradeNo), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                }
                else
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = $"订单优惠项{request.OrderRecord}为空";
                    return result;
                }

            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 回滚权益优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            ParkFeeOrderLog log = new ParkFeeOrderLog();
            ParkFeeOrder order = null;
            try
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    if (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }

                    //此处需要验证memberrightsid与uid相匹配
                    var memberRight = await ydBounsDiscountUseInfoRepo.GetListAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.CombineNo == rightModel.RightsID, readPreference: ReadPreference.PrimaryPreferred);
                    if (memberRight?.Count > 0)
                    {
                        if (memberRight.Sum(x => x.Amount) != rightModel.Amount)
                        {
                            result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                            result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                            return result;
                        }
                    }
                    else
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                        return result;
                    }

                    await ydBounsDiscountUseInfoRepo.UpdateManyAsync(filterExp: x => x.CombineNo == rightModel.RightsID, updateExp: u => u.Set(x => x.Status, 1).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UsedTime, null), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                }

            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            finally
            {
                //await WriteLog(result, order);
            }
            return result;
        }


        private async Task<YDBounsDiscountUseInfo> getYDBounsDiscountUseInfo(long mallID, long uid)
        {
            //var memberRight = await ydBounsDiscountUseInfoRepo.GetMemerRight(mallID, uid);
            //return memberRight;
            YDBounsDiscountUseInfo memberRight = null;
            var memberRightList = await ydBounsDiscountUseInfoRepo.GetMemerRightList(mallID, uid, 1);
            if (memberRightList?.Count > 0)
            {
                string guid = Guid.NewGuid().ToString("N");
                List<string> ids = memberRightList.Select(x => x.ID).ToList();
                await ydBounsDiscountUseInfoRepo.UpdateManyAsync(x => ids.Contains(x.ID), x => x.Set(m => m.CombineNo, guid));
                memberRight = new YDBounsDiscountUseInfo()
                {
                    CYBonus = memberRightList.Sum(x => x.CYBonus),
                    CYMobile = memberRightList.First().CYMobile,
                    Amount = memberRightList.Sum(x => x.Amount),
                    ID = guid
                };
            }

            return memberRight;
        }
    }
}
