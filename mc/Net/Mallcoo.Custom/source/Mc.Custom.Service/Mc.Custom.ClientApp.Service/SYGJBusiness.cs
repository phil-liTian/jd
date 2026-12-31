using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.Service.ContractModel.SYGJ;
using Mc.Custom.Entity.SYGJ;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class SYGJBusiness:BaseBusiness
    {

        private static MLong_CustomRepostory<SYGJActivity> SYGJActivityRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<SYGJActivity>>();
        private static MLong_CustomRepostory<SYGJCollectionRecord> SYGJCollectionRecordRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<SYGJCollectionRecord>>();

        /// <summary>
        /// 获取活动详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ActivityDetail> GetActivityDetail(ActivityDetailRequest request)
        {
            ActivityDetail result = null;
            var detail = await getDetail(request.Mallid, request.ActivityId, request.Code,request.UID);
            result = new ActivityDetail()
            {
                Begin = detail.Item1.Begin,
                CodeStatus = false,
                CouponIds = detail.Item1.CouponRuleList.Select(x => new CouponDetail() { CouponId = x.RuleID, Count = x.RewardCount }).ToList(),
                Description = detail.Item1.Description,
                End = detail.Item1.End,
                MainImg = detail.Item1.MainImg,
                Titile = detail.Item1.Titile,
                CountStatus = true,
                IsReceive = !detail.Item5
            };
            if (detail.Item2 == null || detail.Item2.UserId != 0)
            {
                var config = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = request.Mallid,
                    ConfigKey = "SYGJActivityStatusCode",
                });
                if (config.Code == 1 && config.Data != null)
                {
                    if (config.Data.ConfigValue == request.Code)
                    {
                        result.CodeStatus = true;
                    }
                    if (config.Data.ConfigValue == request.Code && detail.Item1.RemainingPlaces <= 0)
                    {
                        result.CountStatus = false;
                    }
                }
                else
                {
                    result.CodeStatus = false;
                }
            }
            else
            {
                result.CodeStatus = true;
            }
            return result;
        }

        private async Task<Tuple<SYGJActivity, SYGJCollectionRecord, bool,string,bool>> getDetail(long Mallid, long ActivityId,string Code,long Uid=0)
        {
            bool result3 = false;
            string result4 = "";
            bool result5 = true;
            var entity = await SYGJActivityRepository.GetAsync(x => x.MallID == Mallid && x.ID == ActivityId);
            if (entity == null)
            {
                throw new Exception("未找到活动信息");
            }

            var codeEntity = await SYGJCollectionRecordRepository.GetAsync(x => x.ActivityId == ActivityId && x.Code == Code);

            if (codeEntity == null || codeEntity.UserId != 0)
            {
                var config = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = Mallid,
                    ConfigKey = "SYGJActivityStatusCode",
                });
                if (config.Code == 1 && config.Data != null)
                {
                    result4 = config.Data.ConfigValue;
                    if (config.Data.ConfigValue == Code)
                    {
                        result3 = true;
                    }
                }
                else
                {
                    result3 = false;
                }
            }
            else
            {
                result3 = true;
            }
            if (Uid > 0)
            {
                var userEntity = await SYGJCollectionRecordRepository.GetAsync(x => x.ActivityId == ActivityId && x.UserId == Uid);
                if (userEntity != null)
                {
                    result5 = false;
                }
            }
            return new Tuple<SYGJActivity, SYGJCollectionRecord, bool,string,bool>(entity,codeEntity,result3,result4, result5);
        }

        /// <summary>
        /// 一键领取券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> Receive(ReceiveRequest request)
        {
            var detail = await getDetail(request.Mallid, request.ActivityId, request.Code, request.UID);
            if (!detail.Item5)
            {
                throw new Exception("您已参与过该活动！");
            }
            if (detail.Item1.Begin <= DateTime.Now && DateTime.Now < detail.Item1.End)
            {
                if (!detail.Item3)
                {
                    throw new Exception("该码已失效");
                }
                if (detail.Item4 == request.Code&& detail.Item1.RemainingPlaces <= 0)
                {
                    throw new Exception("当前活动参与已达上限");
                }
                var user = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest() { MallID = request.Mallid, UID = request.UID });
                var userCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    UserID = request.UID,
                    MallID = request.Mallid
                });

                var MSendCoupon = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam()
                {
                    ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.SYGJActivity,
                    ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.MiniWeixin,
                    IsAllSuccess = true,
                    MallID = request.Mallid,
                    ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                    UserList = detail.Item1.CouponRuleList.Select(item => new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo()
                    {
                        CardNo = user.Data.ThirdCardNo,
                        Mobile = user.Data.Mobile,
                        PICMID = item.PutID,
                        UserID = user.Data.ID,
                        UserName = user.Data.UserName,
                        TraceID = Guid.NewGuid().ToString(),
                        BussinessID = detail.Item1.ActivityNo
                    }).ToList()
                });
                if (MSendCoupon.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    //更新领取数据
                    if (detail.Item4 == request.Code)
                    {
                        await SYGJCollectionRecordRepository.InsertAsync(new SYGJCollectionRecord()
                        {
                            ActivityId = request.ActivityId,
                            UserId = user.Data.ID,
                            Code = request.Code,
                            MallID = request.Mallid,
                            Mobile = user.Data.Mobile,
                            CardNo = user.Data.ThirdCardNo,
                            CardId = (userCard.Data?.ID).HasValue ? (userCard.Data?.ID).Value : 0,
                            CardName = userCard.Data?.CardTitle
                        });
                        detail.Item1.RemainingPlaces = detail.Item1.RemainingPlaces - 1;
                        await SYGJActivityRepository.UpdateOneAsync(x => x.ID == detail.Item1.ID, detail.Item1);
                        return true;
                    }
                    else
                    {
                        detail.Item2.UserId = user.Data.ID;
                        detail.Item2.Mobile = user.Data.Mobile;
                        detail.Item2.CardNo = user.Data.ThirdCardNo;
                        detail.Item2.CardId = (userCard.Data?.ID).HasValue ? (userCard.Data?.ID).Value : 0;
                        detail.Item2.CardName = userCard.Data?.CardTitle;
                        await SYGJCollectionRecordRepository.UpdateOneAsync(x => x.ID == detail.Item2.ID, detail.Item2);
                        return true;
                    }
                }
                else
                {
                    throw new Exception(MSendCoupon.Message);
                }
            }
            else
            {
                throw new Exception("不在活动时间内");
            }
        }
    }
}
