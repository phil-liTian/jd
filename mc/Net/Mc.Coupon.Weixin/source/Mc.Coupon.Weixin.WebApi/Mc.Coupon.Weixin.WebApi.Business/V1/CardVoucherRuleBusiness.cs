using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.Weixin.ContractModel.V1;
using Mc.Coupon.Weixin.ContractModel.V1.Stocks;
using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum;
using Mc.Coupon.Weixin.Enum.ConponCenter;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Service.V1;
using Mc.Coupon.Weixin.Util;
using Mc.Coupon.Weixin.WebApi.ContractModel;
using Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon;
using Mc.Coupon.Weixin.WebApi.ContractModel.V1.Stocks;
using Mc.Coupon.Weixin.WebApi.Repository.WxCoupon;
using Mc.Coupon.Weixin.WebApi.Service.V1;
using Newtonsoft.Json;

namespace Mc.Coupon.Weixin.WebApi.Business.V1
{
    /// <summary>
    /// 券规则业务层
    /// </summary>
    public class CardVoucherRuleBusiness
    {
        #region 初始化服务
        /// <summary>
        /// 券规则表服务
        /// </summary>
        private static CardVoucherRuleService ruleService = new CardVoucherRuleService();
        /// <summary>
        /// 本地券相关表的服务
        /// </summary>
        private static CouponSuccessService couponSuccessService = new CouponSuccessService();
        /// <summary>
        /// 微信券批次相关服务
        /// </summary>
        private static StockService stockService = new StockService();
        /// <summary>
        /// 错误日志服务
        /// </summary>
        private static ErrorLogService _errlogService = new ErrorLogService();
        /// <summary>
        /// 清结算中心服务
        /// </summary>
        private static OccupyOrderService occupyService = new OccupyOrderService();

        /// <summary>
        /// 券使用明细DB
        /// </summary>
        private static CouponUseDetailRepoAsync couponUseRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<CouponUseDetailRepoAsync>(); }
        }


        #endregion

        #region 券中心相关查询及操作
        /// <summary>
        ///条件分查询可以查出的批次ID进行微信同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task UpdateRuleListAsync(GetRulesParam request)
        {
            var ruleList = await ruleService.GetRuleStockIds(request);
            #region 获取证书配置
            var certConfig = await CommpnBusiness.GetCertConfig();
            if (certConfig.Code != Code.APIClientCode.Success)
            {
                var param = JsonConvert.SerializeObject(request);
                await _errlogService.InsertBusinessLogAsync("CardVoucherRuleBusiness.UpdateRuleListAsync", certConfig.Message, certConfig.Code.ToString(), param, ErrorLogBusinessType.CardVoucherRuleBusiness);
            }
            #endregion 
            foreach (var rule in ruleList)
            {
                //同步单张券
                await AsyncStock(rule.RuleNo, certConfig.Data);
            }
        }
        /// <summary>
        /// 同步单张券规则
        /// </summary>
        /// <param name="stockId"></param>
        /// <returns></returns>
        public async Task AsyncStock(string stockId, WxCertConfig certConfig)
        {
            try
            {
                var stock = await stockService.GetStockDetailAsync(certConfig, stockId);
                if (stock == null)
                {
                    return;
                }
                CardVoucherRule entity = GetCardVoucherRuleEntity(stock);
                var old = await ruleService.GetRuleByIdAsync(ruleNo: entity.RuleNo);

                if (old == null)
                {
                    await ruleService.InsertAsync(entity);
                }
                else
                {
                    await ruleService.UpdateAsync(entity, old);
                }

                //创建清结算单
                await occupyService.CreateOccupyOrder(entity, old);

            }
            catch (Exception ex)
            {
                var param = JsonConvert.SerializeObject(new { stockId });
                await _errlogService.InsertExceptionLogAsync("CardVoucherRuleBusiness.AsyncStock", "同步单张券批次出错", ex, param);
            }
        }
        /// <summary>
        /// 券中心查询券规则列表(分页)（仅访问DB）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<InnerGetRulesModel> GetRuleListAsync(GetRulesParam request)
        {
            var result = new InnerGetRulesModel { GetRulesList = new List<InnerGetRules_Out>() };
            var dbResult = await ruleService.GetCVRListAsync(request);
            if (dbResult != null && dbResult.Item2 != null && dbResult.Item2.Count > 0)
            {
                result.Count = dbResult.Item1;
                dbResult.Item2.ForEach(entity =>
                {
                    result.GetRulesList.Add(InnerGetRulesModel(entity));
                });
            }
            return result;
        }
        /// <summary>
        ///  券中心根据ID集合查询券规则（仅访问DB）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<InnerRuleInfoModel>> GetRuleListByIDAsync(GetRuleListByIDsParam request)
        {
            var result = new List<InnerRuleInfoModel> { };
            var ruleList = await ruleService.GetCVRListByIdsAsync(request.RuleIDs);
            ruleList.ForEach(rule =>
            {
                result.Add(GetInnerRuleInfoModel(rule));
            });
            return result;
        }
        /// <summary>
        /// 券规则DB实体转换成券中心需要的类型（分页查询）
        /// </summary>
        /// <param name="rule"></param>
        /// <returns></returns>
        private InnerGetRules_Out InnerGetRulesModel(CardVoucherRule rule)
        {
            return new InnerGetRules_Out
            {
                ID = rule.ID,
                MallID = rule.MallID,
                RuleNo = rule.RuleID,
                Name = rule.RuleName,
                Subtitle = string.Empty,
                Type = CardVoucherType.Vouchers,
                Verification = VerificationType.ShopVerification,
                YXQ = rule.AvailableBeginTime.ToString("yyyy-MM-dd HH:mm:ss") + "-" + rule.AvailableEndTime.ToString("yyyy-MM-dd HH:mm:s"),
                IndateType = IndateType.Fixed,
                FixedDateBegin = rule.AvailableBeginTime,
                FixedDateEnd = rule.AvailableEndTime,
                IsThirdVCode = false,
                StoreCount = rule.StoreCount,
                StoreOverCount = rule.StoreOverCount,
                JoinShopList = rule.JoinShopList,
                JoinMallList = new List<JoinMall> { new JoinMall { ID = rule.MallID, Logo = rule.MallLogo, Name = rule.MallName } },
                LevelType = 1,
                CreateLevelType = 1,
                UpdateName = rule.UpdateName,
                UpdateTime = rule.UpdateTime
            };
        }
        /// <summary>
        /// 券规则DB实体转换成券中心需要的类型（ID列表查询)
        /// </summary>
        /// <param name="rule"></param>
        /// <returns></returns>
        private InnerRuleInfoModel GetInnerRuleInfoModel(CardVoucherRule rule)
        {
            return new InnerRuleInfoModel
            {
                MallID = rule.MallID,
                //券模块的券模板ID = 券模板主键
                PlatformID = rule.ID,
                //卡券模板编号 = 自定义生成的编号
                PlatformRuleNo = rule.RuleID,
                Name = rule.RuleName,
                //卡券类型默认代金券
                Type = CardVoucherType.Vouchers,
                //单张券成本=微信券的实际面额
                SingleCosts = Math.Round((double)rule.CouponAmount / 100, 2),
                //减免金额=微信券的实际面额
                ReduceMoney = Math.Round((double)rule.CouponAmount / 100, 2),
                //抵扣条件=微信券的使用金额门槛
                Deductible = Math.Round((double)rule.TransactionMinNum / 100, 2),
                //描述
                Desc = rule.Description,
                //是否第三方券
                IsThirdVCode = false,
                //总库存
                StoreCount = rule.StoreCount,
                //剩余库存
                StoreOverCount = rule.StoreOverCount,
                //券有效期=固定有效期
                IndateType = IndateType.Fixed,
                //有效期开始时间
                FixedDateBegin = rule.AvailableBeginTime,
                //有效期结束时间
                FixedDateEnd = rule.AvailableEndTime,
                //商家核销
                Verification = VerificationType.ShopVerification,
                //可核销的商家
                JoinShopList = rule.JoinShopList,
                //参与商场
                JoinMallList = new List<JoinMall> { new JoinMall { ID = rule.MallID, Logo = rule.MallLogo, Name = rule.MallName } },
                //减免金额=微信券的实际面额
                InsteadMoney = Math.Round((double)rule.CouponAmount / 100, 2),

                //展示类型与券中心约定传5
                ShowType = 5,
                //微信券指定商家后全业务都可核销
                IsAllApplyBusiness = true,
                //券平台类别与券中心约定传3
                PlatformType = 3,

                PartTimeList = new List<int> { 1, 2, 3, 4, 5, 6, 7 },

                UseButton = new UseButton { UseButtonName = "去使用", UseButtonType = UseButtonType.CustomUrl, UseButtonUrl = "" },
                ValidityDateDesc = DateTimeExt.GetUseSpanDsc_Fixed(rule.AvailableBeginTime, rule.AvailableEndTime),



                Subtitle = string.Empty,
                Color = string.Empty,
                DiscountAmount = null,
                CoverImage = string.Empty,
                ConsumerHotline = string.Empty,


                IsShareLQLink = false,
                IsPwdForVerify = false,
                OperationTips = string.Empty,
                UseDesc = string.Empty,
                //商场logo ，
                MallLogo = string.Empty,
                InsteadTime = 0,
                ExchangeInfo = string.Empty,
                YouHuiInfo = string.Empty,
                DPTList = null,
                ApplyChannelList = null,

                //Remark1 = new RemarkNodeShow_Out
                //{
                //    OriginalName = "MaxCouponByDay",
                //    OriginalValue = rule.MaxCouponByDay.ToString(),
                //    DescName = "单天最高发券数",
                //    DescValue = rule.MaxCouponByDay.ToString()
                //},
                //Remark2 = new RemarkNodeShow_Out
                //{
                //    OriginalName = "MaxCouponsPerUser",
                //    OriginalValue = rule.MaxCouponsPerUser.ToString(),
                //    DescName = "单用户领取上限",
                //    DescValue = rule.MaxCouponsPerUser.ToString()
                //}
            };
        }
        #endregion

        #region 同步服务
        /// <summary>
        /// 同步微信券批次到本地券规则表
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse> AsyncStockList(AsyncStocksParam request)
        {
            if (request == null)
            {
                return new APIResponse
                {
                    Code = Code.APIClientCode.ParamError,
                    Message = Code.APIClientCode.ParamError.Description()
                };
            }
            try
            {
                #region 获取证书配置
                var certConfig = await CommpnBusiness.GetCertConfig();

                if (certConfig.Code != Code.APIClientCode.Success)
                {
                    await _errlogService.InsertBusinessLogAsync("CardVoucherRuleBusiness.AsyncStockList", "同步券规则获取证书失败", certConfig.Code.ToString(), JsonConvert.SerializeObject(request), ErrorLogBusinessType.CardVoucherRuleBusiness);
                    return new APIResponse
                    {
                        Code = certConfig.Code,
                        Message = certConfig.Message
                    };
                }
                #endregion

                #region 调用微信接口获取券批次
                var stockList = new List<StockEntity>();
                if (string.IsNullOrWhiteSpace(request.StockId))
                {
                    //批量同步
                    var result = await stockService.GetAllStockList(certConfig.Data, request);
                    if (result == null || result.data == null || result.data.Count == 0 || result.total_count == 0)
                    {
                        return new APIResponse
                        {
                            Code = Code.APIClientCode.DataIsNull,
                            Message = Code.APIClientCode.DataIsNull.Description()
                        };
                    }
                    stockList = result.data;
                }
                else
                {
                    //单张同步
                    var result = await stockService.GetStockDetailAsync(certConfig.Data, request.StockId);
                    if (result == null)
                    {
                        return new APIResponse
                        {
                            Code = Code.APIClientCode.DataIsNull,
                            Message = Code.APIClientCode.DataIsNull.Description()
                        };
                    }
                    stockList.Add(result);
                }

                #endregion

                #region 循环组装本地券模板实体，并更新DB

                foreach (var stock in stockList)
                {
                    CardVoucherRule entity = GetCardVoucherRuleEntity(stock);
                    var old = await ruleService.GetRuleByIdAsync(ruleNo: entity.RuleNo);

                    if (old == null)
                    {
                        await ruleService.InsertAsync(entity);
                    }
                    else
                    {
                        await ruleService.UpdateAsync(entity, old);
                    }

                    //创建清结算单
                    await occupyService.CreateOccupyOrder(entity, old);
                }
                #endregion
            }
            catch (Exception ex)
            {
                await _errlogService.InsertExceptionLogAsync("StockBusiness.AsyncStockList", "同步券规则报错", ex, JsonConvert.SerializeObject(request));
            }

            return new APIResponse
            {
                Code = Code.APIClientCode.Success
            };
        }

        /// <summary>
        /// 同步券批次核销商户
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse> AsyncStockJoinShop(AsyncStockJoinShopParam request)
        {
            var rules = await ruleService.GetHasMallRule(request.MallID, request.StockID);
            if (rules == null || rules.Count == 0)
            {
                return new APIResponse
                {
                    Code = Code.APIClientCode.Failure,
                    Message = "需要同步的券规则为空"
                };
            }
            #region 获取服务商证书配置
            var serverCertConfig = await CommpnBusiness.GetCertConfig();
            if (serverCertConfig.Code != Code.APIClientCode.Success)
            {
                return new APIResponse
                {
                    Code = Code.APIClientCode.CertError,
                    Message = Code.APIClientCode.CertError.Description()
                };
            }
            #endregion

            foreach (var rule in rules)
            {
                try
                {
                    #region 微信查微信商户号  开放平台查猫酷商户号  取交集获取当前券规则的猫酷商户号
                    //获取当前批次在微信的核销商户信息
                    var stockMerchants = new List<string>();
                    try
                    {
                        stockMerchants = await stockService.GetShopDetailAsync(serverCertConfig.Data, rule.RuleNo);
                    }
                    catch (Exception ex)
                    {
                        await _errlogService.InsertExceptionLogAsync("StockBusiness.AsyncStockList", "同步商户获取微信商户异常", ex,
                           JsonConvert.SerializeObject(new { rule.RuleNo }));
                        continue;
                    }

                    if (stockMerchants == null || stockMerchants.Count == 0)
                    {
                        await ruleService.UpdateShop(rule.ID, shopList: new List<JoinShop>(), merchants: new List<string>());
                        continue;
                    }

                    //开放平台获取当前商场的微信平台商户
                    var mallShops = OpenPlatform.Service.Client.APIClient.GetInstance.GetShopIDListByThird(
                        new OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty.GetShopIDListByThirdParam
                        {
                            MallID = rule.MallID,
                            TPSTID = "wechat"
                        }
                    );
                    if (mallShops == null || mallShops.Code != 1 || mallShops.Data == null || mallShops.Data.Count == 0)
                    {
                        await _errlogService.InsertBusinessLogAsync("StockBusiness.AsyncStockList", "同步商户获取猫酷商户失败", mallShops.Message,
                            JsonConvert.SerializeObject(new { rule.MallID, TPSTID = "wechat" }), ErrorLogBusinessType.CardVoucherRuleBusiness);
                        continue;
                    }
                    //取交集获取当前批次的核销商户猫酷商户ID
                    var ruleshops = mallShops.Data.Where(x => stockMerchants.Contains(x.ShopCode))
                        .Select(x => new JoinShop { MallID = rule.MallID, ID = x.ShopID }).ToList();
                    if (ruleshops.Count == 0)
                    {
                        await ruleService.UpdateShop(rule.ID, shopList: new List<JoinShop>(), merchants: stockMerchants);
                        continue;
                    }
                    #endregion

                    #region DB查商户Name  Logo 
                    var shopIds = ruleshops.Select(x => x.ID).ToList();
                    var shops = await ruleService.GetShopListByIds(shopIds);
                    ruleshops.ForEach(ruleShop =>
                    {
                        var shop = shops.FirstOrDefault(x => x.ID == ruleShop.ID);
                        if (shop != null)
                        {
                            ruleShop.Logo = shop.Logo;
                            ruleShop.Name = shop.Name;
                        }
                    });
                    #endregion


                    await ruleService.UpdateShop(rule.ID, ruleshops, stockMerchants);

                    #region 告诉券中心更新了哪些商户
                    var paramJoinShop = new List<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.JoinShop>();
                    ruleshops.ForEach(shop =>
                    {
                        paramJoinShop.Add(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.JoinShop
                        {
                            MallID = shop.MallID,
                            ID = shop.ID,
                            Logo = shop.Logo,
                            Name = shop.Name
                        });
                    });
                    var paramJoinMall = new List<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.JoinMall>();
                    paramJoinMall.Add(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.JoinMall { ID = rule.MallID, Logo = rule.MallLogo, Name = rule.MallName });
                    var saveResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SaveVerificationRuleAsync(
                            new Coupon.API.ContractModel.DTO.V1.Rule.SaveVerificationRuleParam
                            {
                                IsApplyToAll = true,
                                JoinShopList = paramJoinShop,
                                PlatformID = rule.ID,
                                MallID = rule.MallID,
                                JoinMallList = paramJoinMall,
                                PlatformType = CouponCenter.Enum.PlatformType.Weixin
                            }
                     );
                    #endregion

                    #region 根据券中心的返回更新版本号
                    if (saveResult.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        await ruleService.UpdateVersionId(rule.ID, saveResult.Data.VersionID);
                    }

                    #endregion
                }
                catch (Exception ex)
                {
                    await _errlogService.InsertExceptionLogAsync("StockBusiness.AsyncStockList", "同步商户报错", ex, JsonConvert.SerializeObject(new { rule.ID }));
                }
            }

            return new APIResponse
            {
                Code = Code.APIClientCode.Success
            };
        }
        #endregion

        #region 微信券到本地券的类型转换
        /// <summary>
        /// 微信券批次类型到本地券模板类型的转换
        /// </summary>
        /// <param name="stockEntity"></param>
        /// <returns></returns>
        private CardVoucherRule GetCardVoucherRuleEntity(StockEntity stock)
        {
            return new CardVoucherRule
            {
                #region 批次信息
                RuleName = stock.stock_name,
                RuleNo = stock.stock_id,
                StockStatus = (WxStockStatus)stock.status.ToEnum(typeof(WxStockStatus)),
                StockCreateTime = stock.create_time.ToDateTime(),
                Description = stock.description,
                AvailableBeginTime = stock.available_begin_time.ToDateTime(),
                AvailableEndTime = stock.available_end_time.ToDateTime(),
                DistributedCoupons = stock.distributed_coupons,
                StoreOverCount = stock.stock_use_rule.max_coupons - stock.distributed_coupons,
                StartTime = stock.start_time.ToDateTime(),
                StopTime = stock.stop_time.ToDateTime(),
                #endregion

                #region 批次规则信息
                StoreCount = stock.stock_use_rule.max_coupons,
                MaxCouponByDay = stock.stock_use_rule.max_coupon_by_day,
                MaxAmount = stock.stock_use_rule.max_amount,
                MaxAmountByDay = stock.stock_use_rule.max_amount_by_day,
                MaxCouponsPerUser = stock.stock_use_rule.max_coupons_per_user,
                CouponAmount = stock.stock_use_rule.fixed_normal_coupon.coupon_amount,
                TransactionMinNum = stock.stock_use_rule.fixed_normal_coupon.transaction_minimum,
                #endregion

                #region 其他字段
                Type = CardVoucherType.Vouchers,
                StockEntity = JsonConvert.SerializeObject(stock),
                State = State.Normal,
                OverdueReturnType = ExecuteStatus.None,

                //商户相关的  再同步商户时处理
                //JoinShopList
                //Merchants
                //VersionId

                //商场相关  再绑定商场时处理
                //MallID
                //MallName
                //MallLogo

                #endregion

                #region 通用字段
                CreateTime = DateTime.Now,
                CreateName = "Async",
                CreatorID = 0,
                UpdateTime = DateTime.Now,
                UpdateName = "Async",
                UpdatorID = 0
                #endregion
            };
        }
        #endregion

        #region 下载微信券明细文件
        /// <summary>
        /// 下载微信券使用明细文件上传OSS
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<DownloadResponse>> DownLoadStockFlow(DownloadParm param)
        {
            #region 获取服务商证书配置
            var serverCertConfig = await CommpnBusiness.GetCertConfig();
            if (serverCertConfig.Code != Code.APIClientCode.Success)
            {
                return new APIResponse<DownloadResponse>
                {
                    Code = Code.APIClientCode.Failure,
                    Message = "下载微信券明细文件接口证书错误"
                };
            }
            #endregion
            //获取下载地址
            var flowResponse = await stockService.GetStockFlowUrl(serverCertConfig.Data, param.StockId, param.TaskType);
            if (string.IsNullOrWhiteSpace(flowResponse.url))
            {
                if (flowResponse.code == "APPID_MCHID_NOT_MATCH" && flowResponse.message == "账单文件不存在")
                {
                    return new APIResponse<DownloadResponse>
                    {
                        Code = Code.APIClientCode.DataIsNull,
                        Message = "APPID_MCHID_NOT_MATCH账单文件不存在"
                    };
                }
                else
                {
                    return new APIResponse<DownloadResponse>
                    {
                        Code = Code.APIClientCode.Failure,
                        Message = "获取下载地址失败"
                    };
                }
            }
            //下载核销明细
            var downLoadResult = await stockService.GetStockFlow(serverCertConfig.Data, param.StockId, flowResponse.url);
            if (string.IsNullOrWhiteSpace(downLoadResult))
            {
                return new APIResponse<DownloadResponse>
                {
                    Code = Code.APIClientCode.Failure,
                    Message = "下载微信核销明细为空"
                };
            }
            //存储为本地csv
            var fileName = string.Format("{0}{1}{2}", param.StockId, param.TaskType.ToString(), DateTime.Now.ToString("yyyyMMdd"));
            var fileSaveResult = CsvFileHelper.SaveCsvFile(fileName, downLoadResult);
            if (string.IsNullOrWhiteSpace(fileSaveResult.Item1))
            {
                return new APIResponse<DownloadResponse>
                {
                    Code = Code.APIClientCode.Failure,
                    Message = "文件存储异常:" + fileSaveResult.Item2
                };
            }

            //文件上传oss
            var uploadResult = CommpnBusiness.UpLoadFilesToOSS(fileSaveResult.Item1);
            if (uploadResult.Code != Code.APIClientCode.Success)
            {
                return new APIResponse<DownloadResponse>
                {
                    Code = uploadResult.Code,
                    Message = uploadResult.Message
                };
            }

            //本地文件读成datatable
            var table = CsvFileHelper.CsvToDataTable(fileSaveResult.Item1);
            //table转实体集合
            var entityList = await couponSuccessService.GetCouponUseDetailList(param.MallID, table);
            if (entityList == null)
            {
                return new APIResponse<DownloadResponse>
                {
                    Code = Code.APIClientCode.Failure,
                    Message = "文件数据转换实体失败，请检查下载的文件：" + uploadResult.Data,
                };
            }
            //datatable数据存入MongoDB
            CouponTransactionType transactionType = param.TaskType == DownloadTaskType.StockUseFlow ? CouponTransactionType.Pay : CouponTransactionType.Refund;
            await couponSuccessService.BatchDeleteAsync(param.StockId, transactionType);
            await couponSuccessService.BatchInsertAsync(entityList);

            //计算总条数
            var totalcount = entityList.Count;
            //计算总券数
            var couponCount = entityList.Select(x => x.CouponId).Distinct().Count();
            //计算总金额
            var amount = entityList.Sum(x => x.CouponAmount);

            //删除本地文件
            if (File.Exists(fileSaveResult.Item1))
            {
                File.Delete(fileSaveResult.Item1);
            }
            return new APIResponse<DownloadResponse>
            {
                Code = Code.APIClientCode.Success,
                Data = new DownloadResponse
                {
                    OssUrl = uploadResult.Data,
                    Amount = amount,
                    TotalCount = totalcount,
                    CouponCount = couponCount
                }
            };
        }
        #endregion

        #region 更新最近1小时内微信新建的券
        /// <summary>
        /// 更新最近1小时内微信新建的券
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse> AsyncStockByRecently()
        {
            //更新1小时内微信新建的券
            await AsyncStockList(new AsyncStocksParam
            {
                CreateStartTime = DateTime.Now.AddHours(-1),
                CreateEndTime = DateTime.Now
            });

            return new APIResponse();
        }
        #endregion

        #region 更新指定商场的所有券模板
        /// <summary>
        /// 更新指定商场的所有券模板
        /// </summary>
        /// <param name="Request"></param>
        /// <returns></returns>
        public async Task<APIResponse> AsyncStockByMall(AsyncStockByMallParam request)
        {
            //更新当前商城所有的券信息（停止状态的除外）
            await UpdateRuleListAsync(new GetRulesParam()
            {
                MallID = request.MallID
            });

            return new APIResponse();
        }
        #endregion
    }
}