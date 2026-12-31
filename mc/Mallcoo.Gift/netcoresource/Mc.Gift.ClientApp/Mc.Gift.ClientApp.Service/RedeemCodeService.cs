using EmitMapper;
using Mc.ClientUser.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Redeem.MP.Repository;
using Mc.Redeem.ClientApp.ContractModel;
using Mc.Redeem.Enum;
using Mc.Redeem.Entity;
using System.Configuration;
using Mc.Gift.ClientApp.Service;
using Mc.CouponCenter.Enum;

namespace Mc.Redeem.ClientApp.Service
{
    public class RedeemService
    {
        private RedeemCodeRepo _redeemCodeRepo;
        private RedeemRecordRepo _redeemRecordRepo;
        private VoucherCodeRepo _voucherCodeRepo;
        private RedeemCodeConfigRepo _redeemCodeConfigRepo ;

        public RedeemService(RedeemCodeRepo redeemCodeRepo, RedeemRecordRepo redeemRecordRepo, VoucherCodeRepo voucherCodeRepo, RedeemCodeConfigRepo redeemCodeConfigRepo)
        {
            this._redeemCodeRepo = redeemCodeRepo;
            this._redeemRecordRepo = redeemRecordRepo;
            this._voucherCodeRepo = voucherCodeRepo;
            this._redeemCodeConfigRepo = redeemCodeConfigRepo;
        }

        #region 兑换

        /// <summary>
        /// 兑换接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RedeemResponse> DoRedeem(RedeemRequest request)
        {
            var redeemRes = new RedeemResponse();
            var now = DateTime.Now;//当前时间
            string redisKey = $"RedeemCode:DoRedeem_{request.MallID}_{request.UID}";//
            var redisValue =await RedisServiceClient.CacheInstance.GetAsync<List<DateTime>>(redisKey);
            #region 判断兑换
            if (redisValue!=null&& redisValue.Count>=5) {
                if (redisValue[4].AddMinutes(2)> now)
                {
                        redeemRes.Code = 103;
                        redeemRes.Message = "兑换码输入错误次数过多，请于2分钟后再试";
                        return redeemRes;
                }
                //小于2分钟删除
                await RedisServiceClient.CacheInstance.RemoveAsync(redisKey);
            }
            if (redisValue==null|| redisValue.Count >= 5) 
            {
                redisValue = new List<DateTime>();
            }
            #endregion
            #region 获取兑换码信息
            var voucherCode = await _voucherCodeRepo.GetByCode(request.MallID, request.Code);
            //兑换码不存在
            if (voucherCode?.ID == null)
            {
                redeemRes.Code = 101;
                redeemRes.Message = "兑换码输入有误";
                redisValue.Add(now);
                await RedisServiceClient.CacheInstance.SetAsync<List<DateTime>>(redisKey, redisValue);
                return redeemRes;
            }
            //兑换码已使用
            if (voucherCode.CodeStatus == CodeStatus.Used)
            {
                redeemRes.Code = 102;
                redeemRes.Message = "兑换码已被使用";
                redisValue.Add(now);
                await RedisServiceClient.CacheInstance.SetAsync<List<DateTime>>(redisKey, redisValue);
                return redeemRes;
            }
            #endregion

            //获取兑换场景信息
            var redeemCode = await _redeemCodeRepo.GetRedeemCodeDetail(voucherCode.RCID);

            //兑换码判断环境
            if (voucherCode.RedeemType== RedeemType.Link&& request.DataSource!=9) 
            {
                redeemRes.Code = 102;
                redeemRes.Message = "兑换失败，兑换码只能在小程序端使用！";
                return redeemRes;
            }

            #region 基础数据

            //兑换记录
            var record = new RedeemRecord
            {
                RCID = redeemCode.ID,
                MallID = request.MallID,
                Title = redeemCode.Title,
                Provider = redeemCode.Provider,
                Count = 1,
                RedeemType= redeemCode.RedeemType,
                CreateTime = DateTime.Now,
                OpenId=request.OpenId,
            };

            #endregion
            MallCardGetResponse mallCard = null;
            #region 用户基础信息判断
            if (voucherCode.RedeemType != RedeemType.Link || !redeemCode.RedeemLink.IsSuitVisitor)
            {
                if (request.UID <= 0)
                {
                    redeemRes.Code = 320;
                    redeemRes.Message = "用户token错误或已过期";
                    return redeemRes;
                }
                var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest { MallID = request.MallID, UID = request.UID });
                if (user.Code != 1 || user.Data == null || user.Data.Status != Mall.Enum.Status.Normal)
                {
                    redeemRes.Code = 0;
                    redeemRes.Message = "用户不存在或已冻结！";
                    return redeemRes;
                }
                record.UserName = user.Data.UserName;
                record.NickName = user.Data.NickName;
                record.UID = user.Data.ID;
                record.Mobile = user.Data.Mobile;
                #region 会员基础信息
                //会员卡信息
                mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest { MallID = request.MallID, UserID = request.UID, ISRealBonus = true });
                record.CardNo = mallCard?.Data?.CardNo;
                #endregion
            }
            #endregion
            // 预生成ID
            //record.ID =await redeemRecordRepo.CreateIncIDAsync();

            #region 兑换积分
            if (voucherCode.RedeemType == RedeemType.Bonus)
            {
                if (mallCard.Code != 1 || mallCard.Data == null)
                {
                    redeemRes.Code = 0;
                    redeemRes.Message = "此功能为会员专享，您还不是本商城会员，或您还未绑定实体会员卡，请前往我的-会员板块，免费申请或绑定会员卡，享受更多会员特权。";
                    return redeemRes;
                }
                redeemRes.Code = 0;
                redeemRes.Message = "敬请期待";
                return redeemRes;
            }
            #endregion


            #region 兑换游戏机会
            if (voucherCode.RedeemType == RedeemType.Game)
            {
                redeemRes.Code = 0;
                redeemRes.Message = "敬请期待";
                return redeemRes;
            }
            #endregion
            #region  判断兑换券
            //更新兑换码状态为已使用
            var codeEntity = await _voucherCodeRepo.UpdateStatus(request.MallID, request.Code, CodeStatus.Used);
            if (codeEntity == null)
            {
                redeemRes.Code = 0;
                redeemRes.Message = "兑换失败，兑换码已经被使用或不存在！";
                return redeemRes;
            }

            //写入兑换记录
            await _redeemRecordRepo.Add(record);
            #endregion
            #region 兑换券
            //调用兑换券接口
            if (voucherCode.RedeemType == RedeemType.Coupon)
            {
                #region 更新券数据
                record.VoucherType = redeemCode.RedeemVoucher.VoucherType;
                record.VoucherName = redeemCode.RedeemVoucher.VorcherName;
                record.VoucherNo = redeemCode.RedeemVoucher.VoucherNo;
                record.PutInVoucherID = redeemCode.RedeemVoucher.PutInVoucherID;
                record.VoucherRuleID = redeemCode.RedeemVoucher.VoucherRuleID;
                #endregion
                var bussinessID = Guid.NewGuid().ToString("N");
                var couponRequest = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
                {
                    ChangeChannel = CouponChangeChannelV2.RedemptionCode,
                    IsAllSuccess = true,
                    MallID = request.MallID,
                    ReceiveState = ReceiveState.Receive,
                    UserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo> { new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo {
                                               CardNo =  record.CardNo,
                                                 Mobile= record.Mobile,
                                                  NickName = record.NickName,
                                                   PICMID = redeemCode.RedeemVoucher.PutInVoucherID,
                                                    TraceID = bussinessID,
                                                 UserID=request.UID,
                                                  UserName =  record.UserName
                                          } }
                };
                CouponChangePlatformV2 _s = CouponChangePlatformV2.Web;
                switch (request.DataSource)
                {
                    case 1:
                        _s = CouponChangePlatformV2.Android;
                        break;
                    case 2:
                        _s = CouponChangePlatformV2.IOS;
                        break;
                    case 3:
                        _s = CouponChangePlatformV2.Web;
                        break;
                    case 4:
                        _s = CouponChangePlatformV2.None;
                        break;
                    case 5:
                        _s = CouponChangePlatformV2.WiXin;
                        break;
                    case 9:
                        _s = CouponChangePlatformV2.MiniWeixin;
                        break;
                }
                couponRequest.ChangePlatform = _s;

                var couponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(couponRequest);

                if (couponResult.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    record.Code = request.Code;
                    record.Status = RedeemStatus.Success;
                    record.VCode = couponResult.Data[0].VCode;
                    record.CVIID = couponResult.Data[0].CVIID;
                    await _redeemCodeRepo.UpdateCount(request.MallID, redeemCode.ID);

                    await _redeemRecordRepo.UpdateRecord(record);

                    redeemRes.Code = 1;
                    string couponUrl = ConfigurationManager.AppSettings["SiteDomain_Coupon"];//获取券地址
                    redeemRes.Data =new RedeemResponseModel() { 
                    
                    Message = "【" + redeemCode.RedeemVoucher.VorcherName + "】1张",
                    PageUrl=$"{couponUrl}{request.MallID}",
                        Type= voucherCode.RedeemType,
                    };
                    return redeemRes;
                }
                else
                {
                    record.Status = RedeemStatus.Fail;
                    record.ErrMsg = "调用卡券接口失败 ：" + couponResult.Message;

                    await _redeemRecordRepo.UpdateRecord(record);

                    //更新兑换码状态为未使用
                    await _voucherCodeRepo.UpdateStatus(request.MallID, request.Code, CodeStatus.Normal);

                    redeemRes.Code = 0;
                    redeemRes.Message = couponResult.Message;
                    return redeemRes;
                }
            }
            #endregion

            #region 兑换链接
            //兑换链接
            if (voucherCode.RedeemType == RedeemType.Link)
            {
                record.RedeemLink = redeemCode.RedeemLink?.JumpUrl ?? "";
                record.Code = request.Code;
                record.Status = RedeemStatus.Success;
                await _redeemCodeRepo.UpdateCount(request.MallID, redeemCode.ID);

                await _redeemRecordRepo.UpdateRecord(record);

                redeemRes.Code = 1;
                redeemRes.Data = new RedeemResponseModel
                {
                    Message = "",
                    PageUrl = record.RedeemLink,
                    Type = voucherCode.RedeemType
                };
                return redeemRes;
            }
            #endregion
            redeemRes.Code = 0;
            redeemRes.Message = "兑换码不可用";
            return redeemRes;
        }

        #endregion

        #region 全局配置
        public async Task<RedeemConfigResponse> GetRedeemCodeConfig(RedeemConfigRequest request) {
            var config =await _redeemCodeConfigRepo.GetRedeemCodeConfig(request.MallID);
            if (config==null) {

                config = new RedeemConfig();
            }
            var resultData = new RedeemConfigModel()
            {
                Photo = config.Photo,
                ExchangeNotes=config.ExchangeNotes
            };
            return new RedeemConfigResponse()
            {
                Code = 1,
                Data = resultData,
            };
        }

        #endregion

        #region 兑换记录
        public async Task<RedeemRecordResponse> GetRedeemRecords(RedeemRecordRequest request)
        {
            if (request.UID<=0&&string.IsNullOrEmpty(request.OpenId))//uid和openid都没有值
            {
                return new RedeemRecordResponse()
                {

                    Code = 0,
                    Message = "参数错误"
                };
            }
            string couponUrl = ConfigurationManager.AppSettings["SiteDomain_Coupon"];//获取券地址
            var data = await _redeemRecordRepo.GetRecords(request.MallID, request.OpenId, request.UID,request.PageIndex,request.PageSize);
            var resultData = data.Select(item => new RedeemRecordModel()
            {
                Title = item.Title,
                CreateTime = item.CreateTime,
                Status = item.Status,
                PageUrl = item.RedeemType == RedeemType.Link ? item.RedeemLink : item.RedeemType == RedeemType.Coupon && item.CVIID >0? $"{couponUrl}{request.MallID}/MyCoupon/Details?couponID={item.CVIID}" : ""
            }).ToList();
            return new RedeemRecordResponse()
            {
                Code = 1,
                Data = resultData
            };
        }
        #endregion
    }
}
