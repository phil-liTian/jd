using EmitMapper;
using Mc.Gift.Entity;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Config;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.Repository;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Service.Gift
{
    public  class GiftConfigService:BaseService
    {


        MallGiftConfigRepo mallGiftConfigRepo;
        /// <summary>
        /// 依赖注入
        /// </summary>
        /// <param name="mallGiftConfigRepo"></param>
        public GiftConfigService(MallGiftConfigRepo _mallGiftConfigRepo) 
        {
            mallGiftConfigRepo = _mallGiftConfigRepo;
        }
        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseResponse<GiftConfigModel>> GetConfig(BaseMallIDRequest request)
        {
            var config =await mallGiftConfigRepo.GetMallGiftConfig(request.MallID);
            if (config == null)
            {
                var mallRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest()
                {
                    MallID = request.MallID,
                });
                if (mallRes.Code == 1 && mallRes.Data != null)
                {
                    config = new MallGiftConfig();
                    config.MallID = mallRes.Data.MallID;
                    config.MallName = mallRes.Data.MallName;
                    config.IsHasCarousel = false;
                    config.IsUseBonusCoin = true;
                    config.CoinName = "积分";
                    config.SigleExchangeMaxCount = 1;
                    config.IsGiftTypeHavePhoto = false;
                    config.IsSupportExpress = false;
                }
                else 
                {
                    return new BaseResponse<GiftConfigModel>()
                    {
                        Code= mallRes.Code,
                        Message= string.IsNullOrEmpty(mallRes.Message)?"未获取到商场配置": mallRes.Message
                    };
                
                }
            }
            return new BaseResponse<GiftConfigModel>()
            {
                Data= ObjectMapperManager.DefaultInstance.GetMapper<MallGiftConfig, GiftConfigModel>().Map(config)
            };

        }

        /// <summary>
        /// 更新配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseResponse> UpdateConfig(UpdateConfigRequest request,bool hasCustomPageSize,bool hasAIHelpWrite)
        {
            if (CurrentUser==null) 
            {
                return new BaseResponse()
                {
                    Code=0,
                    Message="未获取到当前登录人信息"
                };
            }
            //根据mallId获取配置
            var config = await mallGiftConfigRepo.GetMallGiftConfig(request.MallID);
            if (config!= null)
            { //编辑
                #region 编辑
                config.UpdatorID = CurrentUser.UserId;
                config.Updator = CurrentUser.UserName;
                config.UpdateTime = DateTime.Now;
                if (request.Type == 1)//保存基础数据
                {
                    config.IsHasCarousel = request.IsHasCarousel;
                    config.IsUseBonusCoin = request.IsUseBonusCoin;
                    config.CoinName = request.CoinName;
                    config.SigleExchangeMaxCount = request.SigleExchangeMaxCount;
                    config.IsGiftTypeHavePhoto = request.IsGiftTypeHavePhoto;
                    config.ExchangeNotes = request.ExchangeNotes;
                    config.IsShowSellOut = request.IsShowSellOut;
                    config.IsExpiredReturnStock = request.IsExpiredReturnStock;
                    config.IsReturnStockAndFee = !request.IsExpiredReturnStock ? false : request.IsReturnStockAndFee;
                    config.IsOpenStockReminder = request.IsOpenStockReminder;
                    config.StockReminder = ObjectMapperManager.DefaultInstance.GetMapper<StockReminderModel, StockReminder>().Map(request.StockReminder);
                    config.IsArrivalNotice = request.IsArrivalNotice;
                    config.ShareContent = ObjectMapperManager.DefaultInstance.GetMapper<ShareContentModel, ShareContent>().Map(request.ShareContent);
                    config.IsShowCountdownByList = request.IsShowCountdownByList;
                    config.IsShowCountdown = request.IsShowCountdown;
                    config.IsCaptcha = request.IsCaptcha;
                    if (hasCustomPageSize)
                    {
                        config.PhotoSize = ObjectMapperManager.DefaultInstance.GetMapper<PhotoSizeModel, PhotoSize>().Map(request.PhotoSize);
                        config.ThumbnailSize = ObjectMapperManager.DefaultInstance.GetMapper<PhotoSizeModel, PhotoSize>().Map(request.ThumbnailSize);
                    }
                    if (hasAIHelpWrite)
                    {
                        config.IsShowAIHelpWrite = request.IsShowAIHelpWrite;
                    }
                }
                else if (request.Type == 2)//高级设置
                {
                    config.PayType = request.PayType;
                    config.CouponType = request.CouponType;
                    config.ExchangeRate = ObjectMapperManager.DefaultInstance.GetMapper<ExchangeRateModel, ExchangeRate>().Map(request.ExchangeRate);
                    config.IsSupportExpress = request.IsSupportExpress;
                }
                await mallGiftConfigRepo.EditMallGiftConfig(config.ID, config);
                #endregion
            }
            else { //新增
                var addConfig = new MallGiftConfig()
                {
                    Creator = CurrentUser.UserName,
                    CreatorID = CurrentUser.UserId,
                    CreateTime = DateTime.Now,
                    MallID = request.MallID,
                    MallName = request.MallName,
                };
                if (request.Type == 1)//基础
                {
                    addConfig.IsHasCarousel = request.IsHasCarousel;
                    addConfig.IsUseBonusCoin = request.IsUseBonusCoin;
                    addConfig.CoinName = request.CoinName;
                    addConfig.SigleExchangeMaxCount = request.SigleExchangeMaxCount;
                    addConfig.IsGiftTypeHavePhoto = request.IsGiftTypeHavePhoto;
                    addConfig.ExchangeNotes = request.ExchangeNotes;
                    addConfig.IsShowSellOut = request.IsShowSellOut;
                    addConfig.IsExpiredReturnStock = request.IsExpiredReturnStock;
                    addConfig.IsReturnStockAndFee = !request.IsExpiredReturnStock ? false : request.IsReturnStockAndFee;
                    addConfig.IsOpenStockReminder = request.IsOpenStockReminder;
                    addConfig.StockReminder = ObjectMapperManager.DefaultInstance.GetMapper<StockReminderModel, StockReminder>().Map(request.StockReminder);
                    addConfig.IsArrivalNotice = request.IsArrivalNotice;
                    addConfig.ShareContent = ObjectMapperManager.DefaultInstance.GetMapper<ShareContentModel, ShareContent>().Map(request.ShareContent) ;
                    addConfig.IsShowCountdownByList = request.IsShowCountdownByList;
                    addConfig.IsShowCountdown = request.IsShowCountdown;
                    addConfig.IsCaptcha = request.IsCaptcha;
                    if (hasCustomPageSize)
                    {
                        addConfig.PhotoSize = ObjectMapperManager.DefaultInstance.GetMapper<PhotoSizeModel, PhotoSize>().Map(request.PhotoSize);
                        addConfig.ThumbnailSize = ObjectMapperManager.DefaultInstance.GetMapper<PhotoSizeModel, PhotoSize>().Map(request.ThumbnailSize);
                    }
                    if (hasAIHelpWrite)
                    {
                        addConfig.IsShowAIHelpWrite = request.IsShowAIHelpWrite;
                    }
                }
                else if (request.Type == 2)//高级设置
                {
                    addConfig.PayType = request.PayType;
                    addConfig.CouponType = request.CouponType;
                    addConfig.ExchangeRate = ObjectMapperManager.DefaultInstance.GetMapper<ExchangeRateModel, ExchangeRate>().Map(request.ExchangeRate) ;
                    addConfig.IsSupportExpress = request.IsSupportExpress;
                    addConfig.IsHasCarousel = false;
                    addConfig.IsUseBonusCoin = true;
                    addConfig.CoinName = "积分";
                    addConfig.SigleExchangeMaxCount = 1;
                    addConfig.IsGiftTypeHavePhoto = false;
                    addConfig.IsSupportExpress = false;
                }
                else {

                    return new BaseResponse()
                    {
                        Code=0,
                        Message="参数异常"
                    };
                }
                await mallGiftConfigRepo.AddMallGiftConfig(addConfig);
            }
            return new BaseResponse();
;        }
    }
}
