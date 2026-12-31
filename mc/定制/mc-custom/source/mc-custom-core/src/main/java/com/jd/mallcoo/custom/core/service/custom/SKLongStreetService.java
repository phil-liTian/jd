package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.base.WeChatStepRequest;
import com.jd.mallcoo.custom.contract.dto.sklongstreet.*;
import com.jd.mallcoo.custom.contract.dto.wuyue.GetApplyRecordResponse;
import com.jd.mallcoo.custom.core.client.consume.ConsumeClient;
import com.jd.mallcoo.custom.core.client.consume.dto.*;
import com.jd.mallcoo.custom.core.client.dto.McBaseResponse;
import com.jd.mallcoo.custom.core.client.fun.FunClient;
import com.jd.mallcoo.custom.core.client.fun.dto.SendUserChance;
import com.jd.mallcoo.custom.core.client.fun.dto.SendUserChanceItem;
import com.jd.mallcoo.custom.core.client.fun.dto.UserAddChanceParam;
import com.jd.mallcoo.custom.core.client.liteapp.LiteAppClient;
import com.jd.mallcoo.custom.core.client.liteapp.dto.DecryptWeChatDataRequest;
import com.jd.mallcoo.custom.core.client.liteapp.dto.DecryptWeChatDataResponse;
import com.jd.mallcoo.custom.core.client.liteapp.dto.StepInfoListResponse;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.custom.core.client.user.dto.GetUserRequest;
import com.jd.mallcoo.custom.core.client.user.dto.ReturnConsumeForOpenRequest;
import com.jd.mallcoo.custom.core.client.user.dto.SerialNumberWeak;
import com.jd.mallcoo.custom.core.repository.mongo.IRepository;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.sklongstreet.SKLongReceiveRecords;
import com.jd.mallcoo.custom.pojo.mongo.custom.sklongstreet.SKLongUserWeChatStep;
import com.jd.mallcoo.custom.pojo.mongo.custom.sklongstreet.SKMarketingActivitiesConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.sklongstreet.SKUserConsume;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class SKLongStreetService extends ServiceBase {
    @Autowired
    private ConsumeClient consumeClient;
    @Autowired
    private ClientUser clientUser;

    @Autowired
    private LiteAppClient liteAppClient;

    @Autowired
    private AsyncService asyncService;
    @Autowired
    private FunClient funClient;

    @Autowired
    private IRepository<SKLongUserWeChatStep> skLongUserWeChatStepIRepository;

    @Autowired
    private IRepository<SKUserConsume> skUserConsumeIRepository;
    @Autowired
    private IRepository<SKMarketingActivitiesConfig> skMarketingActivitiesConfigIRepository;
    @Autowired
    private IRepository<SKLongReceiveRecords> skLongReceiveRecordsIRepository;

    public Boolean ConsumeBonus(SkLongMQConsume request) {
        var userData = clientUser.getUser(new GetUserRequest(request.MallID, request.UserID));
        if (userData.getCode() != 1) {
            return false;
        }
        SKUserConsume skUserConsume = SKUserConsume.CreateEntity(SKUserConsume.class);
        skUserConsume.setAmount(request.Amount);
        skUserConsume.setMobile(userData.getData().Mobile);
        skUserConsume.setRefId(request.TradeID);
        skUserConsume.setShopCode(request.ShopCode);
        skUserConsume.setShopId(request.ShopID);
        skUserConsume.setTradTime(request.TimeTradeTime());
        skUserConsume.setMallid(request.MallID);
        skUserConsume.setUserid(request.UserID);
        skUserConsumeIRepository.saveEntity(skUserConsume);
        var getconsumeReq = new GetConsumeRequest() {{
            SerialNumberWeak = new SerialNumberWeakModel() {{
                MallID = request.MallID;
                ShopID = request.ShopID;
                ShopCode = request.ShopCode;
                Amount = request.Amount;
                TradeTime = request.TimeTradeTime();
                DeviceID = request.DeviceID;
                TradeSerialNo = request.TradeSerialNo;
            }};
        }};
        UserBaseResponse<GetConsumeResponse> consumeData = null;
        int count = 0;
        do {
            consumeData = consumeClient.GetConsume(getconsumeReq);
            count += 1;
            try {
                Thread.sleep(1000L);
            } catch (InterruptedException e) {
                throw new RuntimeException(e);
            }
            if (consumeData.getCode() != 1) {
                throw new BizException(consumeData.getCode(), consumeData.getMessage());
            }
        } while ((consumeData.getCode() != 1 || consumeData.getData() == null) && count <= 10);
        if (consumeData.getData() == null) {
            return false;
        }
        com.jd.mallcoo.custom.core.client.user.UserBaseResponse<GetConsumeResponse> finalConsumeData = consumeData;
        var result = consumeClient.ConsumeV2(new ConsumeRequestV2() {{
            MallID = request.tMallid();
//            ShopID = request.ShopID;
            TradeSerialNo = request.TradeSerialNo;
            UserID = request.UserID;
            DeviceID = request.DeviceID;
            Channel = request.Channel;
            BonusChannel = request.ConsBonusOrigin;
            IsComplate = request.IsComplate;
//            OpreateUserID= request.UserID
//            OpreateUserName=request.AppChannelName
//            ConsumePhotoList=request.lis
//            RefID = request.RefID;
            Desc = request.Desc;
            PayType = request.PayType;
            PayAmount = request.Amount;
            TotalAmount = finalConsumeData.getData().TotalAmount;
            ConsumePayList = finalConsumeData.getData().ConsumePayList == null ? new ArrayList<>() :
                    finalConsumeData.getData().ConsumePayList.stream().map(x -> new ConsumePay() {{
                        PayType = x.PayType;
                        Amount = x.Amount;
                        PayNo = x.PayNo;
                    }}).collect(Collectors.toList());
            ConsumePromotionList = finalConsumeData.getData().ConsumePromotionList == null ? new ArrayList<>() :
                    finalConsumeData.getData().ConsumePromotionList.stream().map(x -> new ConsumePromotion() {{
                        PromotionType = x.PromotionType;
                        RuleNo = x.RuleNo;
                        No = x.No;
                        Desc = x.Desc;
                        Amount = x.Amount;
                    }}).collect(Collectors.toList());
            PromotionAmount = finalConsumeData.getData().PromotionAmount;
            TradeTime = request.TimeTradeTime();
            TradeNO = request.TradeNO;
            AppChannelID = request.AppChannelID;
            AppChannelName = request.AppChannelName;
            BusinessSourceID = request.BusinessSourceID;
            BusinessSourceData = request.BusinessSourceData;
            ShopCode = request.ShopCode;
            Other = request.Other;
            ConsumeSkuList = finalConsumeData.getData().ConsumeSkuList == null ? new ArrayList<>() : finalConsumeData.getData().ConsumeSkuList.stream().map(x -> new ConsumeSku() {{
                ShopName = x.ShopName;
                SkuNumber = x.SkuNumber;
                ShopType = x.ShopType;
                ShopUnitCost = x.ShopUnitCost;
                ShopNumber = x.ShopNumber;
                ShopTotalPrice = x.ShopTotalPrice;
                DiscountsAmount = x.DiscountsAmount;
                DealWithAmount = x.DealWithAmount;
                Remark = x.Remark;
            }}).collect(Collectors.toList());
        }});
        if (result.getCode() == 1) {
            return true;
        }
        throw new BizException(result.getCode(), result.getMessage());
    }

    public Boolean ReturnConsumeForOpen(SKMQReturnBonusHistory request) {
        clientUser.ReturnConsumeForOpen(new ReturnConsumeForOpenRequest() {{
            Channel = request.Channel;
            ReturnAmount = request.ReturnAmount;
            ReturnDateTime = request.TimeCreateTime();
            ReturnSerialNo = request.ReturnSerialNo;
            UID = request.UID;
            SerialNumberWeak = new SerialNumberWeak() {{
                MallID = request.tMallid();
                Amount = request.ConsumeAmount;
                DeviceID = "";
                ShopCode = request.ShopCode;
                TradeSerialNo = request.TradeSerialNo;
                TradeTime = request.TimeTradeTime();
            }};
        }});
        return true;
    }

    public Long weChatStep(WeChatStepRequest request) {
        var begin = LocalDateTime.now().plusDays(-LocalDateTime.now().getDayOfWeek().getValue() - 1).toLocalDate();
        var end = LocalDateTime.now().plusDays(7 - LocalDateTime.now().getDayOfWeek().getValue()).toLocalDate();
        var resp = liteAppClient.DecryptWeChatData(new DecryptWeChatDataRequest() {{
            setMallId(request.getMallID());
            setAppId(request.getAppId());
            setCode(request.getCode());
            setEncryptedData(request.getEncryptedData());
            setIv(request.getIv());

        }});
        if (resp.getCode() != 1) {
            throw new BizException(resp.getCode(), resp.getMessage());
        }
        var data = resp.getData().convert(StepInfoListResponse.class);
        asyncService.asyncDo(() -> {
            for (StepInfoListResponse.StepInfoList stepInfo : data.getStepInfoList().stream().skip(data.getStepInfoList().size() - 8).collect(Collectors.toList())) {
                var where = createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("Date").is(stepInfo.DateStr());
                var entity = skLongUserWeChatStepIRepository.queryOne(where);
                if (entity == null) {
                    entity = SKLongUserWeChatStep.CreateEntity(SKLongUserWeChatStep.class);
                } else {
                    entity = entity.CreateEntity();
                }
                entity.setSteps(stepInfo.getStep());
                entity.setMallid(request.getMallID());
                entity.setUserId(request.getUserId());
                entity.setDate(stepInfo.DateStr());
                entity.setTimeDate(stepInfo.DateLocal());
                skLongUserWeChatStepIRepository.saveEntity(entity);
            }
        });
        return data.getStepInfoList().stream().filter(x -> x.DateLocal().isAfter(begin) && x.DateLocal().isBefore(end)).mapToLong(StepInfoListResponse.StepInfoList::getStep).sum();
    }

    public ActiviteConfigResponse getConfig(BaseUserIdRequest request) {
        var now = LocalDateTime.now();
        var begin = now.plusDays(-LocalDateTime.now().getDayOfWeek().getValue() - 1).toLocalDate();
        var end = now.plusDays(7 - LocalDateTime.now().getDayOfWeek().getValue()).toLocalDate();
        var config = skMarketingActivitiesConfigIRepository.queryOne(createMallIdCriteria(request).and("Status").is(1).and("OperationStatus").is(1));
        if (config == null) {
            throw new BizException(0, "当前时间没有活动");
        }
        if (config.getEnd() != null && config.getEnd().isBefore(now)) {
            throw new BizException(0, "活动已结束");
        }
        List<SKLongReceiveRecords> list = new ArrayList<>();
        if (request.getUserId() != null && request.getUserId() > 0) {
            var recordWhere = createMallIdCriteria(request);
            recordWhere.and("ConfigId").is(config.getId());
            recordWhere.and("UserId").is(request.getUserId());
            list = skLongReceiveRecordsIRepository.query(recordWhere);
        }
        ActiviteConfigResponse resp = ModelConverterUtil.toVo(config, ActiviteConfigResponse.class);
        var sumSteps = skLongUserWeChatStepIRepository.sum(
                createMallIdCriteria(request).and("UserId").is(request.getUserId()).
                        andOperator(
                                Criteria.where("TimeDate").gt(begin),
                                Criteria.where("TimeDate").lt(end)),
                "Steps", SKLongUserWeChatStep::getSteps, "UserId"
        );
        var sumConsume = skUserConsumeIRepository.sum(
                createMallIdCriteria(request).and("UserId").is(request.getUserId()).
                        andOperator(
                                Criteria.where("TradTime").gte(LocalDateTime.of(now.toLocalDate(), LocalTime.MIN)),
                                Criteria.where("TradTime").lte(LocalDateTime.of(now.toLocalDate(), LocalTime.MAX))),
                "Amount", SKUserConsume::getAmount, "UserId"
        );

        for (com.jd.mallcoo.custom.contract.dto.sklongstreet.SKMarketingRuleConfig skMarketingRuleConfig : resp.getSkMarketingRuleConfigs()) {
            skMarketingRuleConfig.setHasQualifications(false);
            if (resp.getType() == 0) {
                if (sumSteps >= skMarketingRuleConfig.getSteps()) {
                    skMarketingRuleConfig.setHasQualifications(true);
                }
            } else {
                if (sumSteps >= skMarketingRuleConfig.getSteps() && sumConsume >= skMarketingRuleConfig.getAmount()) {
                    skMarketingRuleConfig.setHasQualifications(true);
                }
            }
            var countDay = list.stream().filter(
                    x -> x.getRuleId().equals(skMarketingRuleConfig.getRuleId()) &&
                            x.getCreateTime().isAfter(LocalDateTime.of(now.toLocalDate(), LocalTime.MIN)) &&
                            x.getCreateTime().isBefore(LocalDateTime.of(now.toLocalDate(), LocalTime.MAX))
            ).count();

            var countWeek = list.stream().filter(
                    x -> x.getRuleId().equals(skMarketingRuleConfig.getRuleId()) &&
                            x.getCreateTime().isAfter(LocalDateTime.of(begin, LocalTime.MAX)) &&
                            x.getCreateTime().isBefore(LocalDateTime.of(end, LocalTime.MIN))
            ).count();
            countDay = config.getLimitDay() - countDay;
            countWeek = config.getLimitWeek() - countWeek;
            if (countWeek <= 0) {
                countDay = 0;
            } else if (countWeek < countDay) {
                countDay = countWeek;
            }
            skMarketingRuleConfig.setCountDay(countDay);
            if (countDay <= 0) {
                skMarketingRuleConfig.setHasQualifications(false);
            }

        }
        return resp;
    }

    public Boolean receive(ReceiveRequest request) {
        var now = LocalDateTime.now();
        var begin = now.plusDays(-now.getDayOfWeek().getValue()).toLocalDate();
        var end = now.plusDays(7 - now.getDayOfWeek().getValue() - 1).toLocalDate();
        var config = skMarketingActivitiesConfigIRepository.queryOne(createMallIdCriteria(request).and("Status").is(1).and("OperationStatus").is(1));
        //region 基本参数验证
        if (config == null) {
            throw new BizException(0, "当前时间没有活动");
        }
        if (config.getEnd() != null && config.getEnd().isBefore(now)) {
            throw new BizException(0, "活动已结束");
        }
        if (config.getId() != request.getConfigId()) {
            throw new BizException(0, "营销活动错误");
        }
        var rule = config.getSkMarketingRuleConfigs().stream().filter(x -> x.getRuleId().equals(request.getRuleId())).findFirst();
        if (rule.isEmpty()) {
            throw new BizException(0, "规则编号错误");
        }
        //endregion

        //region 验证是否到达领取上限
        var recordWhere = createMallIdCriteria(request);
        recordWhere.and("ConfigId").is(config.getId());
        recordWhere.and("UserId").is(request.getUserId());
        recordWhere.and("RuleId").is(request.getRuleId());
        List<SKLongReceiveRecords> list = skLongReceiveRecordsIRepository.query(recordWhere);
        var countDay = list.stream().filter(
                x -> x.getRuleId().equals(request.getRuleId()) &&
                        x.getCreateTime().isAfter(LocalDateTime.of(now.toLocalDate(), LocalTime.MIN)) &&
                        x.getCreateTime().isBefore(LocalDateTime.of(now.toLocalDate(), LocalTime.MAX))
        ).count();

        var countWeek = list.stream().filter(
                x -> x.getRuleId().equals(request.getRuleId()) &&
                        x.getCreateTime().isAfter(LocalDateTime.of(begin, LocalTime.MIN)) &&
                        x.getCreateTime().isBefore(LocalDateTime.of(end, LocalTime.MAX))
        ).count();
        countDay = config.getLimitDay() - countDay;
        countWeek = config.getLimitWeek() - countWeek;
        if (countWeek <= 0) {
            countDay = 0;
        } else if (countWeek < countDay) {
            countDay = countWeek;
        }
        if (countDay <= 0) {
            throw new BizException(0, "您的领取次数已达上限，请明天再试试吧！");
        }
        //endregion

        //region 领取要求验证
        var sumConsume = 0D;
        var sumSteps = skLongUserWeChatStepIRepository.sum(
                createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("TimeDate").gte(begin).lt(end),
                "Steps", SKLongUserWeChatStep::getSteps, "UserId"
        );
        if (config.getType() == 1) {
            sumConsume = skUserConsumeIRepository.sum(
                    createMallIdCriteria(request).and("UserId").is(request.getUserId()).
                            andOperator(
                                    Criteria.where("TradTime").gte(LocalDateTime.of(now.toLocalDate(), LocalTime.MIN)),
                                    Criteria.where("TradTime").lte(LocalDateTime.of(now.toLocalDate(), LocalTime.MAX))),
                    "Amount", SKUserConsume::getAmount, "UserId"
            );
        }
        boolean canReceive = sumSteps >= rule.get().getSteps();
        if (config.getType() == 1) {
            canReceive = sumConsume >= rule.get().getAmount();
        }
        if (!canReceive) {
            throw new BizException(0, "未达到领取要求");
        }
        //endregion
        var mallcard = getCurrUserCard(request);

        UserAddChanceParam userAddChanceParam = new UserAddChanceParam();
        userAddChanceParam.ChannelBusinessID = "Carbon_Credits_" + config.getGameModel().getGameId();
        userAddChanceParam.ChannelBusinessName = "定制低碳积分-".concat(config.getType() == 1 ? "步数+消费" : "步数").concat("奖励");
        userAddChanceParam.ChannelNo = 28;
        userAddChanceParam.MallID = request.getMallID();
        userAddChanceParam.TracID =config.getId()+ "Carbon_Credits_" + rule.get().getRuleId() + "_" + request.getUserId() + "_" + DateTimeUtil.getLocalDateTimeToStr(now, "yyyyMMdd") + countDay;
        List<SendUserChance> sendUserChances = new ArrayList<>();
        SendUserChance sendUserChance = new SendUserChance();
        sendUserChance.UserID = request.getUserId();
        List<SendUserChanceItem> sendUserChanceItems = new ArrayList<>();
        sendUserChanceItems.add(new SendUserChanceItem() {{
            Count = Math.toIntExact(rule.get().getFrequency());
            LotteryID = config.getGameModel().getGameId();
            LotteryType = Integer.parseInt(config.getGameModel().getGameTypeCode());
        }});
        sendUserChance.SendUserChanceItems = sendUserChanceItems;
        sendUserChances.add(sendUserChance);
        userAddChanceParam.SendUserChances = sendUserChances;
        var lotteryRes = funClient.SendUserChance(userAddChanceParam);
        if (lotteryRes.getCode() == 1) {
            SKLongReceiveRecords entity = SKLongReceiveRecords.CreateEntity(SKLongReceiveRecords.class);
            entity.setConfigId(config.getId());
            entity.setUserId(request.getUserId());
            entity.setType(config.getType());
            entity.setRuleId(rule.get().getRuleId());
            entity.setSteps(sumSteps.longValue());
            entity.setAmount(sumConsume);
            entity.setFrequency(rule.get().getFrequency());
            entity.setMobile(mallcard.getMobile());
            entity.setLotteryID(config.getGameModel().getGameId());
            entity.setLotteryName(config.getGameModel().getGameName());
            entity.setMallid(request.getMallID());
            entity.setLotteryUrl(config.getGameModel().getGameUrl());
            entity.setRuleAmount(rule.get().getAmount());
            entity.setRuleSteps(rule.get().getSteps());
            skLongReceiveRecordsIRepository.saveEntity(entity);
            return true;
        } else {
            throw new BizException(lotteryRes.getCode(), lotteryRes.getMessage());
        }
    }

    public StepTotalResponse stepTotal(BaseUserIdRequest request) {
        StepTotalResponse response = new StepTotalResponse();
        var now = LocalDateTime.now();
        var end = now.plusDays(-7).toLocalDate().toString();
        var where = createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("Date").gte(end);
        var listStep = skLongUserWeChatStepIRepository.query(where);
        response.setSevenSteps(listStep.stream().mapToLong(SKLongUserWeChatStep::getSteps).sum());
        response.setLocalDaySteps(listStep.stream().filter(x -> x.getDate().equals(now.toLocalDate().toString())).mapToLong(SKLongUserWeChatStep::getSteps).sum());
        response.setAmount(skUserConsumeIRepository.sum(
                createMallIdCriteria(request).and("UserId").is(request.getUserId()).
                        andOperator(
                                Criteria.where("TradTime").gte(LocalDateTime.of(now.toLocalDate(), LocalTime.MIN)),
                                Criteria.where("TradTime").lte(LocalDateTime.of(now.toLocalDate(), LocalTime.MAX))),
                "Amount", SKUserConsume::getAmount, "UserId"
        ));
        return response;
    }


    public Pager<ReceiveListResponse> receiveList(ReceiveListRequest request) {
        var where = createMallIdCriteria(request);
        where.and("UserId").is(request.getUserId());
        return skLongReceiveRecordsIRepository.getPage(request.getPageModel(), where, ReceiveListResponse.class);
    }

    public Boolean refreshStatus() {
        Criteria where = Criteria.where("StartTime").lte(LocalDateTime.now());
        var listConfig = skMarketingActivitiesConfigIRepository.query(where);
        if (!listConfig.isEmpty()) {
            var groupData = listConfig.stream().collect(Collectors.groupingBy(SKMarketingActivitiesConfig::getMallid));
            groupData.forEach((x, y) -> {
                var config = y.stream().min(
                        (k, z) ->
                                (int) DateTimeUtil.diffDate(k.getStartTime(),z.getStartTime(),3));

                if(config.get().getStatus()!=1){
                    SKMarketingActivitiesConfig entity=  config.get().CreateEntity();
                    entity.setStatus(1);
                    skMarketingActivitiesConfigIRepository.saveEntity(entity);
                }
                var configs = y.stream().filter(k -> k.getStatus() == 1&&k.getId()!=config.get().getId()).collect(Collectors.toList());
                if(!configs.isEmpty()){
                    for (SKMarketingActivitiesConfig skMarketingActivitiesConfig : configs) {
                        skMarketingActivitiesConfig=skMarketingActivitiesConfig.CreateEntity();
                        skMarketingActivitiesConfig.setStatus(0);
                        skMarketingActivitiesConfigIRepository.saveEntity(skMarketingActivitiesConfig);

                    }
                }
            });
        }
        return true;
    }
}
