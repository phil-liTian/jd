using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.THGC;
using Mc.Custom.MP.Business.BaseModel;
using Mc.Custom.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class THGCBusiness : BaseBusiness
    {
        private MLong_CustomRepostory<OnTrialProduct> OnTrialProductRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<OnTrialProduct>>();
        private MLong_CustomRepostory<OnTrialProductOrder> OnTrialProductOrderRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<OnTrialProductOrder>>();
        private MLong_CustomRepostory<TrialReportDetail> TrialReportDetailRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<TrialReportDetail>>();

        AutoIncrementedRepository autoIncrementedRepository => RepositoryContainer.Resolve<AutoIncrementedRepository>();

        public async Task<Tuple<List<OnTrialProduct>,long>> SearchOnTrialProduct(long mallid, string Name, int? Status, int? pageIndex = null, int? pageSize = null)
        {
            Expression<Func<OnTrialProduct, bool>> filter = x => x.MallID == mallid && !x.IsDel;
            if (!string.IsNullOrEmpty(Name))
            {
                filter = filter.And(x => x.Name.Contains(Name));
            }
            var list= await OnTrialProductRepostory.GetListAsync(filter,null,x=>x.ID, SortType.Descending);

            if (Status.HasValue)
            {
                list = list.Where(x => x.Status == Status.Value).ToList();
            }
            if (pageIndex.HasValue && pageSize.HasValue)
            {

                return new Tuple<List<OnTrialProduct>, long>(list.Skip((pageIndex.Value - 1) * pageSize.Value).Take(pageSize.Value).ToList(), list.Count);
            }
            else
            {
                return new Tuple<List<OnTrialProduct>, long>(list, 0);
            }
        }

        public async Task<(bool,string)> SaveOnTrialProduct(OnTrialProduct entity)
        {
            try
            {
                entity = DefaultVal<OnTrialProduct>(entity);
                if (entity.ID > 0)
                {
                    var dbentity =await OnTrialProductRepostory.GetAsync(x => x.ID == entity.ID);
                    var chazhi = entity.Totaltock - dbentity.Totaltock;
                    entity.SurplusStock = dbentity.SurplusStock + chazhi;
                    entity.ReturnProductNum = dbentity.ReturnProductNum;
                    entity.GrantNum = dbentity.GrantNum;
                    entity.ReportNum = dbentity.ReportNum;
                    if (entity.SurplusStock < 1)
                    {
                        return (false, "计算出剩余库存将小于1，无法保存");
                    }
                    if (dbentity.DataStatus == 1)
                    {
                        return (false, "只能修改冻结状态的试用商品");
                    }
                    entity.PutIncoupon = (await ChangeCoupon(new List<Entity.PutInCoupon>() { entity.PutIncoupon }, new List<Entity.PutInCoupon>() { entity.PutIncoupon }, entity.MallID, entity.OnTrialProductNo, entity.Name, 38)).FirstOrDefault();

                    if (entity.TrialReport.NeedReport && entity.TrialReport.HasReward && entity.TrialReport.HasCoupon)
                    {
                        entity.TrialReport.CouponsReward = await ChangeCoupon(entity.TrialReport.CouponsReward, entity.TrialReport.CouponsReward, entity.MallID, entity.OnTrialProductNo, entity.Name, 39);
                    }
                    await OnTrialProductRepostory.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    entity.SurplusStock = entity.Totaltock;
                    entity.OnTrialProductNo = await autoIncrementedRepository.GetSerialNumberWidthMallID(nameof(OnTrialProduct), "OnTrialProductNo", entity.MallID);

                    entity.PutIncoupon = (await ChangeCoupon(new List<Entity.PutInCoupon>() { entity.PutIncoupon }, new List<Entity.PutInCoupon>() { entity.PutIncoupon }, entity.MallID, entity.OnTrialProductNo, entity.Name, 38)).FirstOrDefault();

                    if (entity.TrialReport.NeedReport && entity.TrialReport.HasReward && entity.TrialReport.HasCoupon)
                    {
                        entity.TrialReport.CouponsReward = await ChangeCoupon(new List<Entity.PutInCoupon>(), entity.TrialReport.CouponsReward, entity.MallID, entity.OnTrialProductNo, entity.Name, 39);
                    }
                    await OnTrialProductRepostory.InsertAsync(entity);
                }
                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }

        }

        public async Task<(bool, string)> ChangeWeight(long mallid, long id, int weight)
        {
            var entity = await GetById(mallid, id);
            if (entity == null)
            {
                return (false, "未找到数据信息");
            }
            entity.Weight = weight;
            await OnTrialProductRepostory.FindOneAndUpdateAsync(x => x.ID == entity.ID, entity);
            return (true, string.Empty);
        }

        public async Task<(bool, OnTrialProductOrder)> checkOrderCoupon(long mallid, long orderId)
        {
            var order = await OnTrialProductOrderRepostory.GetAsync(x => x.MallID == mallid && x.ID == orderId);
            if (order != null)
            {
                return (order.UseStatus==1, order);
            }
            else
            {
                throw new BaseCustomException("未找到订单");
            }
        }

        public async Task<(bool, string)> ReturnProduct(long mallid, long orderId, bool UseStatus)
        {
            try
            {
                var orderUse = await checkOrderCoupon(mallid, orderId);
                var order = orderUse.Item2;
                if (orderUse.Item1 != UseStatus)
                {
                    return (false, "试用券的试用状态已被更改");
                }
                if (order.IsSubmitReport)
                {
                    return (false, "已提交试用报告的订单不能退货");
                }
                if (UseStatus == false)
                {
                    var cancelCoupon = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByVCodesAsync(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByVCodesParam()
                    {
                        ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.TrialProduct,
                        ChangePeople = CurrentUser.UserName,
                        ChangePeopleID = CurrentUser.UserId,
                        ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.MiniWeixin,
                        MallID = mallid,
                        UID = order.UserId,
                        VCodes = order.OnTrialCoupons.Select(x => x.VCode).ToList()
                    });
                    if (cancelCoupon.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        order.OnTrialCouponStatus = 2;
                        var returnBonus = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                        {
                            Bonus = order.PayPoints,
                            MallID = mallid,
                            UserID = order.UserId,
                            //业务唯一单号
                            RefID = $"{mallid}{order.OnTrialProductNo}{order.UserId}_return",
                            BonusTime = DateTime.Now,
                            BonusAction = ClientUser.Enum.BonusAction.Others,
                            Reason = $"用户：{order.UserId},退货：{order.OnTrialProductName}"
                        });
                        if (returnBonus.Code == 1)
                        {
                            order.OrderStatus = -1;
                            await OnTrialProductOrderRepostory.UpdateOneAsync(x => x.ID == order.ID, order);
                            var config = await OnTrialProductRepostory.GetAsync(x => x.ID == order.OnTrialProductId);
                            config.ReturnProductNum += 1;
                            await OnTrialProductRepostory.UpdateOneAsync(x => x.ID == config.ID, config);
                        }
                    }
                    else
                    {
                        return (false, "作废券失败：" + cancelCoupon.Message);
                    }
                }

            }
            catch (Exception ex)
            {

                return (false, ex.Message);
            }
            return (false,null);
        }

        public async Task<(bool, string)> ToExamine(long mallid, long id, bool Ishow, double Weight)
        {
            var detail = await TrialReportDetailRepostory.GetAsync(x => x.ID == id && x.MallID == mallid && x.Status == 1);
            if (detail != null)
            {
                try
                {
                    detail.IsShow = Ishow;
                    detail.Weight = Weight;
                    detail.ApplyStatus = 1;
                    await TrialReportDetailRepostory.UpdateOneAsync(x => x.ID == detail.ID, detail);
                    return (true, "审核成功");
                }
                catch (Exception ex)
                {
                    return (true, ex.Message);
                }
            }
            else
            {
                return (false, "试用报告不存在");
            }
        }

        public async Task<(bool, string)> OnTrialProductChangeStatus(long mallid, long id, int status)
        {
            var entity = await GetById(mallid, id);
            if (entity == null)
            {
                return (false, "该试用商品不存在");
            }
            if (status != 1 && status != 0)
            {
                return (false, "输入状态不正确");
            }
            //if (entity.Status >= 3)
            //{
            //    return (false, "即将开始的试用商品不允许修改状态");
            //}
            if (entity.DataStatus != status)
            {
                entity.DataStatus = status;
                await OnTrialProductRepostory.UpdateOneAsync(x => x.ID == entity.ID, entity);
                return (true, string.Empty);
            }
            else
            {
                return (false, $"当前试用品状态已经是{(entity.DataStatus == 0 ? "冻结" : "已启用")}");
            }
        }

        public async Task<(bool, string)> DeleteOnTrialProduct(long mallid, long id)
        {
            try
            {
                var entity = await GetById(mallid, id);
                if (entity != null)
                {
                    if (entity.Status!=0)
                    {
                        return (false, "只能删除冻结状态的试用商品");
                    }
                    await Del(OnTrialProductRepostory, entity);
                    return (true, "");
                }
                else
                {
                    return (false, "未找到要删除的数据");
                }
            }
            catch (Exception ex)
            {

                return (false, ex.Message);
            }

        }

        public async Task<OnTrialProduct> GetById(long mallid, long id)
        {
            return await OnTrialProductRepostory.GetAsync(x =>x.MallID== mallid&& x.ID == id && !x.IsDel);
        }

        public async Task<Tuple<List<OnTrialProductOrder>, long>> SearchOnTrialOrder(long mallid, int? orderStatus, long? OnTrialProductId, string mobile, string CardNo, int? pageIndex = null, int? pageSize = null)
        {
            Expression<Func<OnTrialProductOrder, bool>> filter = x => x.MallID == mallid ;
            if (OnTrialProductId.HasValue)
            {
                filter = filter.And(x => x.OnTrialProductId == OnTrialProductId);
            }
            if (orderStatus.HasValue)
            {
                filter = filter.And(x => x.OrderStatus == orderStatus.Value);
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = filter.And(x => x.Mobile.Contains(mobile));
            }
            if (!string.IsNullOrEmpty(CardNo))
            {
                filter = filter.And(x => x.CardNo.Contains(CardNo));
            }
            return await OnTrialProductOrderRepostory.TupleList(filter, null, x => x.ExchangeTime, SortType.Descending, null, null, pageIndex, pageSize);
        }
        public async Task<Tuple<List<TrialReportDetail>, long>> TrialReportList(long mallid, long? OnTrialProductId, string mobile, string CardNo, string OrderNo,  int pageIndex = 1, int pageSize = 10)
        {
            Expression<Func<TrialReportDetail, bool>> filter = x => x.MallID == mallid;
            if (OnTrialProductId.HasValue)
            {
                filter = filter.And(x => x.OnTrialProductId == OnTrialProductId);
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = filter.And(x => x.Mobile.Contains(mobile) );
            }
            if (!string.IsNullOrEmpty(CardNo))
            {
                filter = filter.And(x => x.CardNo.Contains(CardNo));
            }
            if (!string.IsNullOrEmpty(OrderNo))
            {
                filter = filter.And(x => x.OrderNO.Contains(OrderNo));
            }
            return await TrialReportDetailRepostory.TupleList(filter, null, x => x.ID, SortType.Descending, null, null, pageIndex, pageSize);
        }

        public async Task<(ReadImgTrialReportDetail, bool)> TrialReportDetail(long mallid, long id)
        {
            var detail = await TrialReportDetailRepostory.GetAsync(x => x.ID == id && x.MallID == mallid && x.Status == 1);
            ReadImgTrialReportDetail result = null;
            if (detail != null)
            {
                result = new ReadImgTrialReportDetail()
                {
                    ApplyStatus = detail.ApplyStatus,
                    Avatar = detail.Avatar,
                    IsShow = detail.IsShow,
                    MallID = detail.MallID,
                    MallName = detail.MallName,
                    Mobile = detail.Mobile,
                    ID = detail.ID,
                    OnTrialProductId = detail.OnTrialProductId,
                    OnTrialProductName = detail.OnTrialProductName,
                    OnTrialProductNo = detail.OnTrialProductNo,
                    CardId = detail.CardId,
                    CardName = detail.CardName,
                    CardNo = detail.CardNo,
                    Content = detail.Content,
                    CouponRewardStatus = detail.CouponRewardStatus,
                    ExchangeTime = detail.ExchangeTime,
                    OrderNO = detail.OrderNO,
                    Photos = detail.Photos,
                    PointRewardStatus = detail.PointRewardStatus,
                    Status = detail.Status,
                    SubmitTime = detail.SubmitTime,
                    Title = detail.Title,
                    UserId = detail.UserId,
                    UserName = detail.UserName,
                    Weight = detail.Weight
                };
            }
            return (result, result != null);
        }
    }
}
