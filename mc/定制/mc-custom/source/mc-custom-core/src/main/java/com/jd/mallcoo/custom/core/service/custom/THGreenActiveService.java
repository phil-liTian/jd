package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.auto.repository.BaseRepository;
import com.jd.mallcoo.contract.Pager;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.exception.BizExceptionEx;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQConsumeBonusBase;
import com.jd.mallcoo.custom.contract.base.mq.MQReturnBonusHistoryBase;
import com.jd.mallcoo.custom.contract.dto.rewardcenter.CouponRewardDetail;
import com.jd.mallcoo.custom.contract.dto.rewardcenter.DistributeRewardRequest;
import com.jd.mallcoo.custom.contract.dto.rewardcenter.RewardConfigListRequest;
import com.jd.mallcoo.custom.contract.dto.tianhuan.*;
import com.jd.mallcoo.custom.contract.dto.tianhuan.greenactive.CheckPointStep;
import com.jd.mallcoo.custom.contract.dto.tianhuan.greenactive.Point;
import com.jd.mallcoo.custom.contract.dto.tianhuan.greenactive.ToBeClicked;
import com.jd.mallcoo.custom.contract.dto.tianhuan.greenactive.koujianjifenRequest;
import com.jd.mallcoo.custom.core.client.park.ClientPark;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.THGreenActive;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.greenactiveaction.THCheckPointRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.greenactiveaction.THGreenActiveReward;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import com.jd.mallcoo.custom.contract.base.mq.MQPayParkFeeRequest;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.Random;
import java.util.stream.Collectors;

@Service
public class THGreenActiveService extends ServiceBase {
    @Resource
    private BaseRepository<THGreenActive> THGreenActiveRepository;
    @Resource
    private RewardConfigService rewardConfigService;
    @Resource
    private BaseRepository<THGreenActiveReward> THGreenActiveRewardRepository;
    @Resource
    private BaseRepository<THCheckPointRecord> THCheckPointRecordRepository;
    @Resource
    private AsyncService asyncService;
    @Autowired
    private ClientPark clientPark;

    public THGreenActiveDto getGreenActive(BaseUserIdRequest request) {
        var user = getCurrUser(request);
        var now = LocalDateTime.now();
        var entity = THGreenActiveRepository.queryOne(createMallIdCriteria(request).and("BizStatus").is(1).and("Begin").lte(now).and("End").gt(now));
        if (entity == null) {
            throw new BizException(0, "当前时间段内没有启用的活动");
        }
        var result = ModelConverterUtil.toVo(entity, THGreenActiveDto.class);
        initRewardConfig(result);
        initReward(result, user);
        return result;
    }

    private THGreenActiveDto initRewardConfig(THGreenActiveDto activeDto) {
        var RewardConfigs = rewardConfigService.getRewardConfigList(new RewardConfigListRequest() {{
            setMallID(activeDto.getMallid());
            setIds(activeDto.getRewardIds());
        }});
        if (activeDto.getSpendConfig().getStatus()) {
            if (RewardConfigs.stream().anyMatch(x -> Objects.equals(x.getId(), activeDto.getSpendConfig().getSpendTimesRewardId()))) {
                activeDto.getSpendConfig().setRewardConfig(RewardConfigs.stream().filter(x -> Objects.equals(x.getId(), activeDto.getSpendConfig().getSpendTimesRewardId())).findFirst().get());
            }
        }
        if (activeDto.getCheckPointConfig().getStatus()) {
            for (CheckPointStep checkPointStep : activeDto.getCheckPointConfig().getCheckPointSteps()) {
                if (RewardConfigs.stream().anyMatch(x -> Objects.equals(x.getId(), checkPointStep.getRewardId()))) {
                    checkPointStep.setRewardConfig(RewardConfigs.stream().filter(x -> Objects.equals(x.getId(), checkPointStep.getRewardId())).findFirst().get());
                }
            }
            activeDto.getCheckPointConfig().setCheckPointSteps(activeDto.getCheckPointConfig().getCheckPointSteps().stream().filter(x -> x.getBegin().isBefore(LocalDateTime.now())).collect(Collectors.toList()));
            activeDto.getCheckPointConfig().getCheckPointSteps().sort((x, y) -> {
                if (x.getBegin().equals(y.getBegin())) {
                    return 0;
                }
                if (x.getBegin().isAfter(y.getBegin())) {
                    return 1;
                } else {
                    return -1;
                }
            });
        }
        if (activeDto.getTramsConfig().getStatus()) {
            if (RewardConfigs.stream().anyMatch(x -> Objects.equals(x.getId(), activeDto.getTramsConfig().getRewardId()))) {
                activeDto.getTramsConfig().setRewardConfig(RewardConfigs.stream().filter(x -> Objects.equals(x.getId(), activeDto.getTramsConfig().getRewardId())).findFirst().get());
            }
        }
        return activeDto;
    }

    private THGreenActiveDto initReward(THGreenActiveDto activeDto, UserCModel user) {
        activeDto.setToBeClickeds(new ArrayList<>());
        activeDto.getSpendConfig().setRewardTotalBonus(0D);
        activeDto.getTramsConfig().setRewardTotal(0);
        var where = createMallIdCriteria(new BaseMallIDRequest() {{
            setMallID(activeDto.getMallid());
        }}).and("UserId").is(user.getID()).and("ActiveId").is(activeDto.getId());
        var RewardRewardList = THGreenActiveRewardRepository.query(where);
        for (THGreenActiveReward thGreenActiveReward : RewardRewardList.stream().filter(x -> !x.getClicked()).collect(Collectors.toList())) {
            if (thGreenActiveReward.getRewardType() == 1 && thGreenActiveReward.getBonus() == 0D) {
                continue;
            }
            activeDto.getToBeClickeds().add(new ToBeClicked() {{
                setBonus(thGreenActiveReward.getBonus());
                setType(thGreenActiveReward.getRewardType());
                setGreenActiveRewardId(thGreenActiveReward.getId());
                setTaskType(thGreenActiveReward.getTaskType());
                setCouponName(thGreenActiveReward.getCouponName());
            }});
        }

        for (THGreenActiveReward thGreenActiveReward : RewardRewardList.stream().filter(THGreenActiveReward::getClicked).collect(Collectors.toList())) {
            switch (thGreenActiveReward.getTaskType()) {
                case 1:
                    if (thGreenActiveReward.getRewardType() == 1) {
                        activeDto.getSpendConfig().setRewardTotalBonus(activeDto.getSpendConfig().getRewardTotalBonus() + thGreenActiveReward.getBonus());
                    }
                    break;
                case 3:
                    activeDto.getTramsConfig().setRewardTotal(activeDto.getTramsConfig().getRewardTotal() + 1);
                    break;
            }
        }

        if (activeDto.getCheckPointConfig().getStatus()) {
            var listPoint = THCheckPointRecordRepository.query(createMallIdCriteria(new BaseMallIDRequest() {{
                setMallID(activeDto.getMallid());
            }}).and("UserId").is(user.getID()).and("ActiveId").is(activeDto.getId()));
            for (CheckPointStep checkPointStep : activeDto.getCheckPointConfig().getCheckPointSteps()) {
                for (Point point : checkPointStep.getPoints()) {
                    point.setChecked(false);
                    if (listPoint.stream().anyMatch(x -> x.getPointId().equals(point.getPointId()))) {
                        point.setChecked(true);
                    }
                }
            }
        }

        return activeDto;
    }

    public checkPointResponse checkPoint(CheckPointRequest request) {
        var now = LocalDateTime.now();
        var entity = THGreenActiveRepository.queryById(request.getActiveId());

        var checkPointStep = entity.getCheckPointConfig().getCheckPointSteps().stream().filter(x -> Objects.equals(x.getStepId(), request.getStepId())).findFirst();
        if (checkPointStep.isEmpty()) {
            throw new BizException(1001, "打卡阶段数据错误或不在打卡阶段内");
        }
        var point = checkPointStep.get().getPoints().stream().filter(x -> x.getPointId().equals(request.getPointId())).findFirst();
        if (point.isEmpty()) {
            throw new BizException(1002, "打卡点不存在");
        }
        var result = new checkPointResponse() {{
            setSuccess(false);
            setPointName(point.get().getPointName());
            setPointId(point.get().getPointId());
            setAllSuccess(false);
        }};
        if (entity.getBizStatus() != 1) {
            throw new BizExceptionEx(1000, "活动更新中，请稍后再试", result);
        }
        if (entity.getBegin().isAfter(now)) {
            throw new BizExceptionEx(1000, "活动未开始", result);
        }
        if (entity.getEnd().isBefore(now)) {
            throw new BizExceptionEx(1000, "活动已结束", result);
        }

        if (checkPointStep.get().getBegin().isAfter(now)) {
            throw new BizExceptionEx(1001, "该打卡点位未开始", result);
        }
        if (checkPointStep.get().getEnd().isBefore(now)) {
            throw new BizExceptionEx(1001, "该打卡点位已过期", result);
        }
        var listCheckPoints = THCheckPointRecordRepository.query(createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("ActiveId").is(request.getActiveId()));
        if (listCheckPoints.stream().anyMatch(x -> x.getPointId().equals(request.getPointId()))) {
            throw new BizExceptionEx(1003, "您已打卡过该点位", result);
        } else {
            var user = getCurrUser(request);
            THCheckPointRecord thCheckPointRecord = THCheckPointRecord.CreateEntity(THCheckPointRecord.class);
            thCheckPointRecord.setActiveId(request.getActiveId());
            thCheckPointRecord.setPointId(request.getPointId());
            thCheckPointRecord.setUserId(request.getUserId());
            thCheckPointRecord.setMallid(request.getMallID());
            thCheckPointRecord.setPointName(point.get().getPointName());
            thCheckPointRecord.setActiveName(entity.getName());
            thCheckPointRecord.setMobile(user.getMobile());

            listCheckPoints.add(thCheckPointRecord);
            if (checkPointStep.get().getPoints().size() == listCheckPoints.size()) {
                result.setAllSuccess(true);
                var mallcard = getCurrUserCard(new BaseUserIdRequest() {{
                    setMallID(request.getMallID());
                    setUserId(request.getUserId());
                }});
                reward(checkPointStep.get().getRewardId(), request.getMallID(), request.getUserId(),
                        mallcard.getMobile(), mallcard.getCardNo(), checkPointStep.get().getStepId(), entity.getId(), entity.getName(), 2, false, null, 0D, null, null, null);
            }
            THCheckPointRecordRepository.saveEntity(thCheckPointRecord);
            result.setSuccess(true);
            return result;
        }
    }


    public Pager<GreenActiveRewardResponse> GreenActiveReward(GreenActiveRewardRequest request) {
        var where = createMallIdCriteria(request).and("UserId").is(request.getUserId());
        where.orOperator(Criteria.where("RewardType").is(2), Criteria.where("RewardType").is(1).and("Clicked").is(true).and("Bonus").gt(0D));
        if (request.getActiveId() != null) {
            where.and("ActiveId").is(request.getActiveId());
        }
        return THGreenActiveRewardRepository.getPage(request.getPageModel(), where, GreenActiveRewardResponse.class);
    }

    /**
     * 点击气泡发积分
     *
     * @param request
     * @return
     */
    public Boolean clickCarbonated(IdRequest request) {
        var thGreenActiveReward = THGreenActiveRewardRepository.queryOne(createMallIdCriteria(request).and("_id").is(request.getId()).and("Clicked").is(false));
        if (thGreenActiveReward == null) {
            throw new BizException(0, "未找到奖励或已领取");
        }
        return Carbonated(thGreenActiveReward);
    }

    public Boolean clickAllCarbonated(IdRequest request) {
        try {
            var active = THGreenActiveRepository.queryOne(createMallIdCriteria(request).and("_id").is(request.getId()));
            var thGreenActiveRewards = THGreenActiveRewardRepository.query(createMallIdCriteria(request).and("ActiveId").is(active.getId()).and("UserId").is(request.getUserId()).and("Clicked").is(false));
            for (THGreenActiveReward thGreenActiveReward : thGreenActiveRewards) {
                Carbonated(thGreenActiveReward);
//                Thread.sleep(100);
            }
        } catch (Exception ex) {
            throw new BizException(0, "发生异常");
        }
        return true;
    }

    /**
     * 根据奖励记录发放积分
     *
     * @param thGreenActiveReward
     * @return
     */
    private Boolean Carbonated(THGreenActiveReward thGreenActiveReward) {
        THGreenActiveReward dbTHGreenActiveReward = thGreenActiveReward.CreateEntity();
        var active = THGreenActiveRepository.queryById(thGreenActiveReward.getActiveId());
        String refId=String.format("GreenActive%d_%d_%d", thGreenActiveReward.getMallid(), thGreenActiveReward.getUserId(), thGreenActiveReward.getId());
        if (thGreenActiveReward.getRewardType() == 1) {
            dbTHGreenActiveReward.setGrantTime(LocalDateTime.now());
            dbTHGreenActiveReward.setStatus(1);
            switch (thGreenActiveReward.getTaskType()) {
                case 1:
                    if (thGreenActiveReward.getTimesReward() != null && thGreenActiveReward.getTimesReward()) {
                        var PointRewardResult = rewardConfigService.distributeReward(new DistributeRewardRequest() {{
                            setMallID(thGreenActiveReward.getMallid());
                            setId(active.getSpendConfig().getSpendTimesRewardId());
                            setRewardType(1);
                            setUserId(thGreenActiveReward.getUserId());
                            setMobile(thGreenActiveReward.getMobile());
                            setCardNo(thGreenActiveReward.getCardNo());
                            setRefId(refId);
                        }});
                        if (!PointRewardResult.getSuccess() || !PointRewardResult.getPointRewardResult().getSuccess()) {
                            dbTHGreenActiveReward.setStatus(-1);
                            dbTHGreenActiveReward.setMsg(PointRewardResult.getMsg());
                        }
                    } else {
                        BonusPostRequest bonusPost = new BonusPostRequest();
                        bonusPost.setBonus(thGreenActiveReward.getBonus());
                        bonusPost.setBonusAction(2000);
                        bonusPost.setBonusTime(LocalDateTime.now());
                        bonusPost.setMallID(thGreenActiveReward.getMallid());
                        bonusPost.setReason(String.format("绿色能量值多倍积分：%s", active.getName()));
                        bonusPost.setUserID(thGreenActiveReward.getUserId());
                        bonusPost.setRefID(refId);
                        clientuser.ModifyVipBonus(bonusPost);
                        dbTHGreenActiveReward.setBonusRefId(refId);
                    }
                    break;
                case 2:
                    var step = active.getCheckPointConfig().getCheckPointSteps().stream().filter(x -> Objects.equals(x.getStepId(), thGreenActiveReward.getStepId())).findFirst();
                    var PointRewardResult = rewardConfigService.distributeReward(new DistributeRewardRequest() {{
                        setMallID(thGreenActiveReward.getMallid());
                        setId(step.get().getRewardId());
                        setRewardType(1);
                        setUserId(thGreenActiveReward.getUserId());
                        setMobile(thGreenActiveReward.getMobile());
                        setCardNo(thGreenActiveReward.getCardNo());
                        setRefId(refId);
                    }});
                    if (!PointRewardResult.getSuccess() || !PointRewardResult.getPointRewardResult().getSuccess()) {
                        dbTHGreenActiveReward.setStatus(-1);
                        dbTHGreenActiveReward.setMsg(PointRewardResult.getMsg());
                    }
                    dbTHGreenActiveReward.setRewardOrderId(PointRewardResult.getOrderId());

                    break;
                case 3:
                    var tramsRewardResult = rewardConfigService.distributeReward(new DistributeRewardRequest() {{
                        setMallID(thGreenActiveReward.getMallid());
                        setId(active.getTramsConfig().getRewardId());
                        setRewardType(1);
                        setUserId(thGreenActiveReward.getUserId());
                        setMobile(thGreenActiveReward.getMobile());
                        setCardNo(thGreenActiveReward.getCardNo());
                        setRefId(refId);
                    }});
                    if (!tramsRewardResult.getSuccess() || !tramsRewardResult.getPointRewardResult().getSuccess()) {
                        dbTHGreenActiveReward.setStatus(-1);
                        dbTHGreenActiveReward.setMsg(tramsRewardResult.getMsg());
                    }
                    dbTHGreenActiveReward.setRewardOrderId(tramsRewardResult.getOrderId());
                    break;
            }
        }
        dbTHGreenActiveReward.setClicked(true);
        THGreenActiveRewardRepository.saveEntity(dbTHGreenActiveReward);
        return true;
    }

    /**
     * 消费(发券)、打卡(发券,生成积分气泡)、新能源出行发放奖励(发券,生成积分气泡)
     *
     * @param rewardId
     * @param mallid
     * @param userId
     * @param stepId
     * @param activeId
     * @param activeName
     * @param taskType
     * @return
     */
    private Boolean reward(Long rewardId, Long mallid, Long userId, String mobile, String cardno,
                           Long stepId, Long activeId, String activeName, Integer taskType,
                           Boolean timesReward, LocalDateTime tradeTime, Double Amount, String ShopCode, Long ShopID, String ShopName) {
        var config = rewardConfigService.getRewardConfig(new IdRequest() {{
            setId(rewardId);
            setMallID(mallid);
        }});
        if (config.getPointReward().getHasReward()) {
            THGreenActiveReward thGreenActiveReward = THGreenActiveReward.CreateEntity(THGreenActiveReward.class);
            thGreenActiveReward.setActiveId(activeId);
            thGreenActiveReward.setActiveName(activeName);
            thGreenActiveReward.setTaskType(taskType);
            thGreenActiveReward.setRewardType(1);
            thGreenActiveReward.setBonus(config.getPointReward().getPoint());
            thGreenActiveReward.setClicked(false);
            thGreenActiveReward.setStatus(0);
            thGreenActiveReward.setUserId(userId);
            thGreenActiveReward.setMobile(mobile);
            thGreenActiveReward.setCardNo(cardno);
            thGreenActiveReward.setStepId(stepId);
            thGreenActiveReward.setMallid(mallid);
            thGreenActiveReward.setTradeTime(tradeTime);
            thGreenActiveReward.setTimesReward(timesReward);
            thGreenActiveReward.setAmount(Amount);
            thGreenActiveReward.setShopCode(ShopCode);
            thGreenActiveReward.setShopID(ShopID);
            thGreenActiveReward.setShopName(ShopName);
            THGreenActiveRewardRepository.saveEntity(thGreenActiveReward);
        }
        if (config.getCouponReward().getHasReward()) {
            var rewardResult = rewardConfigService.distributeReward(new DistributeRewardRequest() {{
                setRewardType(2);
                setId(rewardId);
                setUserId(userId);
                setMallID(mallid);
                setMobile(mobile);
                setCardNo(cardno);
            }});
            if (rewardResult.getSuccess()) {
                if (rewardResult.getCouponRewardResult().getSuccess()) {
                    for (CouponRewardDetail couponRewardDetail : rewardResult.getCouponRewardResult().getCouponRewardDetails()) {
                        THGreenActiveReward thGreenActiveReward = THGreenActiveReward.CreateEntity(THGreenActiveReward.class);
                        thGreenActiveReward.setGrantTime(LocalDateTime.now());
                        thGreenActiveReward.setStatus(1);
                        thGreenActiveReward.setActiveId(activeId);
                        thGreenActiveReward.setActiveName(activeName);
                        thGreenActiveReward.setTaskType(taskType);
                        thGreenActiveReward.setRewardType(2);
                        thGreenActiveReward.setCouponCode(couponRewardDetail.getVcode());
                        thGreenActiveReward.setCouponName(couponRewardDetail.getCouponName());
                        thGreenActiveReward.setClicked(false);
                        thGreenActiveReward.setUserId(userId);
                        thGreenActiveReward.setMobile(mobile);
                        thGreenActiveReward.setCardNo(cardno);
                        thGreenActiveReward.setStepId(stepId);
                        thGreenActiveReward.setTimesReward(timesReward);
                        thGreenActiveReward.setAmount(Amount);
                        thGreenActiveReward.setShopCode(ShopCode);
                        thGreenActiveReward.setShopID(ShopID);
                        thGreenActiveReward.setShopName(ShopName);
                        thGreenActiveReward.setRewardOrderId(rewardResult.getOrderId());
                        thGreenActiveReward.setMallid(mallid);
                        thGreenActiveReward.setTradeTime(tradeTime);
                        THGreenActiveRewardRepository.saveEntity(thGreenActiveReward);
                    }
                }
            }
        }
        return true;
    }

    /**
     * 消费积分生成奖励气泡、发放券
     *
     * @param request
     * @return
     */
    public Boolean consumeBonusNotify(MQConsumeBonusBase request) {
//        var now = LocalDateTime.now();
        var mallidRequest = new BaseMallIDRequest() {{
            setMallID(request.MallID);
        }};
        var entity = THGreenActiveRepository.queryOne(createMallIdCriteria(mallidRequest).and("BizStatus").is(1).and("Begin").lte(request.TimeTradeTime()).and("End").gt(request.TimeTradeTime()));
        if (entity != null && entity.getSpendConfig().getStatus() && entity.getSpendConfig().getShopIds().stream().anyMatch(x -> x.getId() == request.ShopID)) {
            var userActiveReward = THGreenActiveRewardRepository.query(
                    createMallIdCriteria(mallidRequest).
                            and("ActiveId").is(entity.getId()).
                            and("UserId").is(request.UserID).
                            and("RewardType").is(1).
                            and("TaskType").is(1)
            );
            var sumBouns = userActiveReward.stream().mapToDouble(THGreenActiveReward::getBonus).sum();
            var mallcard = getCurrUserCard(new BaseUserIdRequest() {{
                setMallID(request.MallID);
                setUserId(request.UserID);
            }});
            if (sumBouns < entity.getSpendConfig().getRewardLimit()) {
                var Bonus = request.Bonus * (entity.getSpendConfig().getMultiple());
                if (Bonus + sumBouns >= entity.getSpendConfig().getRewardLimit()) {
                    Bonus = entity.getSpendConfig().getRewardLimit() - sumBouns;
                }

                THGreenActiveReward thGreenActiveReward = THGreenActiveReward.CreateEntity(THGreenActiveReward.class);
                thGreenActiveReward.setActiveId(entity.getId());
                thGreenActiveReward.setActiveName(entity.getName());
                thGreenActiveReward.setTaskType(1);
                thGreenActiveReward.setStatus(0);
                thGreenActiveReward.setRewardType(1);
                thGreenActiveReward.setBonus(Bonus);
                thGreenActiveReward.setClicked(false);
                thGreenActiveReward.setUserId(request.UserID);
                thGreenActiveReward.setCardNo(mallcard.getCardNo());
                thGreenActiveReward.setMobile(mallcard.getMobile());
                thGreenActiveReward.setTradeID(request.TradeID);
                thGreenActiveReward.setMallid(request.MallID);
                thGreenActiveReward.setTradeTime(request.TimeTradeTime());
                thGreenActiveReward.setAmount(request.Amount);
                thGreenActiveReward.setShopCode(request.ShopCode);
                thGreenActiveReward.setShopID(request.ShopID);
                thGreenActiveReward.setShopName(request.ShopName);
                THGreenActiveRewardRepository.saveEntity(thGreenActiveReward);
                userActiveReward.add(thGreenActiveReward);
            } else {
                THGreenActiveReward thGreenActiveReward = THGreenActiveReward.CreateEntity(THGreenActiveReward.class);
                thGreenActiveReward.setActiveId(entity.getId());
                thGreenActiveReward.setActiveName(entity.getName());
                thGreenActiveReward.setTaskType(1);
                thGreenActiveReward.setRewardType(1);
                thGreenActiveReward.setBonus(0D);
                thGreenActiveReward.setStatus(0);
                thGreenActiveReward.setClicked(false);
                thGreenActiveReward.setUserId(request.UserID);
                thGreenActiveReward.setCardNo(mallcard.getCardNo());
                thGreenActiveReward.setMobile(mallcard.getMobile());
                thGreenActiveReward.setTradeID(request.TradeID);
                thGreenActiveReward.setMallid(request.MallID);
                thGreenActiveReward.setAmount(request.Amount);
                thGreenActiveReward.setShopCode(request.ShopCode);
                thGreenActiveReward.setShopID(request.ShopID);
                thGreenActiveReward.setShopName(request.ShopName);
                thGreenActiveReward.setTradeTime(request.TimeTradeTime());
                THGreenActiveRewardRepository.saveEntity(thGreenActiveReward);
                userActiveReward.add(thGreenActiveReward);
            }
            var now = LocalDateTime.now();
            var begin = LocalDateTime.of(now.getYear(), now.getMonth(), 1, 0, 0, 0);
            var end = begin.plusMonths(1).plusSeconds(-1);
            if (userActiveReward.stream().filter(x -> x.getTradeTime().isAfter(begin) && x.getTradeTime().isBefore(end)).count() >= entity.getSpendConfig().getSpendTimes()) {
                var couponCount = THGreenActiveRewardRepository.count(
                        createMallIdCriteria(mallidRequest).
                                and("ActiveId").is(entity.getId()).
                                and("UserId").is(request.UserID).
//                                and("RewardType").is(2).
        and("TaskType").is(1).
                                and("TimesReward").is(true).
                                and("CreateTime").gte(begin).lte(end)
                );
                if (couponCount == 0) {
                    reward(entity.getSpendConfig().getSpendTimesRewardId(), request.MallID, request.UserID,
                            mallcard.getMobile(), mallcard.getCardNo(), null, entity.getId(), entity.getName(), 1,
                            true, request.TimeTradeTime(), null, null, null, null);
                }
            }
            return true;
        }
        return false;
    }


    public Boolean returnConsumeBonusNotify(MQReturnBonusHistoryBase request) {
        var mallidRequest = new BaseMallIDRequest() {{
            setMallID(request.MallID);
        }};
        var reward = THGreenActiveRewardRepository.queryOne(createMallIdCriteria(mallidRequest).and("UserId").is(request.UID).and("TradeID").is(request.TradeID));
        if (reward != null) {
            if (!StrUtil.isEmpty(reward.getTradeID()) && reward.getBonus() > 0 && reward.getClicked()) {
                var modifyVipBonusRevokeRequest = new ModifyVipBonusRevokeRequest();
                modifyVipBonusRevokeRequest.setMallID(request.MallID);
                modifyVipBonusRevokeRequest.setUserID(request.UID);
                modifyVipBonusRevokeRequest.setBonusAction(2000);
                modifyVipBonusRevokeRequest.setBonus(-reward.getBonus());
                modifyVipBonusRevokeRequest.setRollBackRefID(reward.getTradeID() + "_Revoke");
                modifyVipBonusRevokeRequest.setRefID(reward.getBonusRefId());
                var revokeResult = clientuser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
                if (revokeResult.getCode() != 1) {
                    var mallcard = clientuser.getMallCard(new GetMallCardRequest(request.MallID, request.UID, null, null) {{
                        setiSRealBonus(true);
                    }});
                    BonusPostRequest bonusPost = new BonusPostRequest();
                    bonusPost.setBonus(-mallcard.getData().getBonus());
                    bonusPost.setBonusAction(2000);
                    bonusPost.setBonusTime(LocalDateTime.now());
                    bonusPost.setMallID(request.MallID);
                    bonusPost.setReason(String.format("退还绿色能量值多倍积分：%s", reward.getActiveName()));
                    bonusPost.setUserID(request.UID);
                    bonusPost.setRefID(reward.getTradeID() + "_Revoke");
                    clientuser.ModifyVipBonus(bonusPost);
                }
            }
            reward = reward.CreateEntity();
            reward.setIsDel(true);
            THGreenActiveRewardRepository.saveEntity(reward);

        }
        return true;
    }

    public Boolean payParkFee(MQPayParkFeeRequest request) {
        if (request.baseNew()) {
            var getUserInfoByPlateNoRequest = new com.jd.mallcoo.custom.core.client.park.dto.GetUserInfoByPlateNoRequest();
            getUserInfoByPlateNoRequest.setMallId(request.MallID);
            getUserInfoByPlateNoRequest.setPlateNo(request.PlateNo);
            var res = clientPark.getUserInfoByPlateNo(getUserInfoByPlateNoRequest);
            if (res.getCode() == 1 && res.getData().getUserId() == request.UID) {
                var now = LocalDateTime.now();
                var begin = LocalDateTime.of(now.getYear(), now.getMonth(), 1, 0, 0, 0);
                var end = begin.plusMonths(1).plusSeconds(-1);
                var mallidRequest = new BaseMallIDRequest() {{
                    setMallID(request.MallID);
                }};
                var entity = THGreenActiveRepository.queryOne(createMallIdCriteria(mallidRequest).and("BizStatus").is(1).and("Begin").lte(now).and("End").gt(now));
                if (entity != null && entity.getTramsConfig().getStatus()) {
                    var tramsCount = THGreenActiveRewardRepository.count(
                            createMallIdCriteria(mallidRequest).
                                    and("ActiveId").is(entity.getId()).
                                    and("UserId").is(request.UID).
                                    and("TaskType").is(3).
                                    and("TimesReward").is(true).
                                    and("CreateTime").gte(begin).lte(end)
                    );
                    if (tramsCount < entity.getTramsConfig().getRewardLimit()) {
                        var mallcard = getCurrUserCard(new BaseUserIdRequest() {{
                            setMallID(request.MallID);
                            setUserId(request.UID);
                        }});
                        reward(entity.getTramsConfig().getRewardId(), request.MallID, request.UID, mallcard.getMobile(), mallcard.getCardNo(), null,
                                entity.getId(), entity.getName(), 3, true, null, 0D, null, null, null);
                        return true;
                    }
                }
            }

        }
        return false;
    }


    public Boolean CarbonatedAll() {
        asyncService.asyncDo(() -> {
            var now = LocalDateTime.now();
            var actives = THGreenActiveRepository.query(Criteria.where("BizStatus").is(1).and("End").lt(now));
            var activeIds = actives.stream().map(BusinessLongEntity::getId).collect(Collectors.toList());
            Query query = new Query(Criteria.where("Clicked").is(false).and("ActiveId").in(activeIds).and("Status").is(0));
            query.limit(1000);
            var list = THGreenActiveRewardRepository.query(query);
            for (THGreenActiveReward thGreenActiveReward : list) {
                if (thGreenActiveReward.getRewardType() == 1) {
                    try {
                        Carbonated(thGreenActiveReward);
                        Thread.sleep(10);
                    } catch (InterruptedException e) {
//                        throw new RuntimeException(e);
                    }
                } else {
                    THGreenActiveReward dbthGreenActiveReward = thGreenActiveReward.CreateEntity();
                    dbthGreenActiveReward.setClicked(true);
                    THGreenActiveRewardRepository.saveEntity(dbthGreenActiveReward);
                }
            }
        });
        return true;
    }

    public UserBaseResponse<BonusPostModel> koujianjifen(koujianjifenRequest request) {
        BonusPostRequest bonusPost = new BonusPostRequest();
        bonusPost.setBonus(request.getPoint());
        bonusPost.setBonusAction(2000);
        bonusPost.setBonusTime(LocalDateTime.now());
        bonusPost.setMallID(request.getMallID());
        bonusPost.setReason(String.format("奖励撤回"));
        bonusPost.setUserID(request.getUserId());
        Random random = new Random();
        int randomNumber = random.nextInt(1000);
        bonusPost.setRefID(String.format("%d_%d_%s_%d", request.getMallID(), request.getUserId(), DateTimeUtil.getTimeOfNow(), randomNumber));
        return clientuser.ModifyVipBonus(bonusPost);
    }
}