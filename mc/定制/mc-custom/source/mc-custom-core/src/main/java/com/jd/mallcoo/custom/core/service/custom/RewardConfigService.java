package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.auto.repository.BaseRepository;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.dto.rewardcenter.*;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponModel;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponRequest;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponUserInfo;
import com.jd.mallcoo.custom.core.client.user.dto.BonusPostRequest;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.rewardcenter.CouponReward;
import com.jd.mallcoo.custom.pojo.mongo.custom.rewardcenter.PointReward;
import com.jd.mallcoo.custom.pojo.mongo.custom.rewardcenter.RewardConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.rewardcenter.RewardRecord;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import java.util.Random;


import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Random;
import java.util.stream.Collectors;

@Service
public class RewardConfigService extends ServiceBase {
    @Resource
    private BaseRepository<RewardConfig> RewardConfigRepository;

    @Resource
    private BaseRepository<RewardRecord> RewardRecordRepository;
    @Resource
    private ClientCoupon clientCoupon;
    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;


    public List<com.jd.mallcoo.custom.contract.dto.rewardcenter.RewardConfig> getRewardConfigList(RewardConfigListRequest request) {
        return RewardConfigRepository.query(createMallIdCriteria(request).and("_id").in(request.getIds()), com.jd.mallcoo.custom.contract.dto.rewardcenter.RewardConfig.class);
    }

    public com.jd.mallcoo.custom.contract.dto.rewardcenter.RewardConfig getRewardConfig(IdRequest request) {
        var config = RewardConfigRepository.queryOne(createMallIdCriteria(request).and("_id").is(request.getId()));
        if (config == null) {
            throw new BizException(0, "未找到奖励信息");
        }
        return ModelConverterUtil.toVo(config, com.jd.mallcoo.custom.contract.dto.rewardcenter.RewardConfig.class);
    }

    public DistributeRewardResponse distributeReward(DistributeRewardRequest request) {
        String key = String.format("Reward:ID_%d", request.getId());
        DistributeRewardResponse result = new DistributeRewardResponse() {{
            setSuccess(true);
            setPointRewardResult(new PointRewardResult() {{
                setSuccess(true);
            }});
            setCouponRewardResult(new CouponRewardResult() {{
                setSuccess(true);
                setCouponRewardDetails(new ArrayList<>());
            }});
        }};
        try {
            if(redisUtils.getLock(key, 1, 3000L)){
                var rewardConfig = RewardConfigRepository.queryOne(createMallIdCriteria(request).and("_id").is(request.getId()).and("BizStatus").is(1));
                if (rewardConfig == null) {
                    throw new BizException(0, "奖励配置不存在或未启用");
                }
                var orderId = autoIncrementedRepository.getNextId(request.getMallID(), "RewardRecord", "orderId");
                result.setOrderId(orderId);
                if (rewardConfig.getCouponReward().getHasReward() && (request.getRewardType() == 0 || request.getRewardType() == 2)) {
                    result.setCouponRewardResult(Reward(rewardConfig.getCouponReward(), request, rewardConfig, orderId));
                }
                if (rewardConfig.getPointReward().getHasReward() && (request.getRewardType() == 0 || request.getRewardType() == 1)) {
                    if (rewardConfig.getPointReward().getCustomPoint()) {
                        rewardConfig.getPointReward().setPoint(request.getCustomPoint());
                    }
                    result.setPointRewardResult(Reward(rewardConfig.getPointReward(), request, rewardConfig, orderId));
                }
            }
        } catch (BizException ex) {
            result.setMsg(ex.getMessage());
            result.setSuccess(false);
        } catch (Exception ex) {
            result.setMsg("未知异常");
            result.setSuccess(false);
        } finally {
            redisUtils.releaseLock(key);
        }
        return result;
    }

    private PointRewardResult Reward(PointReward config, DistributeRewardRequest request, RewardConfig rewardConfig, Long orderId) {

        var result = new PointRewardResult() {{
            setSuccess(false);
            setPoint(config.getPoint());
        }};
        if (!config.getHasReward()) {
            throw new BizException(0, "奖励不包含积分");
        }
        if (config.getLimitPoint() > 0) {
            var RewardRecordList = RewardRecordRepository.query(createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("RewardConfigId").is(rewardConfig.getId()).and("RewardType").is(1));
            var userPointSum = RewardRecordList.stream().mapToDouble(RewardRecord::getPoint).sum();
            if (userPointSum >= config.getLimitPoint()) {
                throw new BizException(0, "已达奖励积分上限");
            }
            if (config.getLimitPoint() - userPointSum <= config.getPoint()) {
                config.setPoint(config.getLimitPoint() - userPointSum);
            }
        }
        BonusPostRequest bonusPost = new BonusPostRequest();
        bonusPost.setBonus(config.getPoint());
        bonusPost.setBonusAction(2000);
        bonusPost.setBonusTime(LocalDateTime.now());
        bonusPost.setMallID(request.getMallID());
        bonusPost.setReason(String.format("奖励中心发放：%s", rewardConfig.getConfigName()));
        bonusPost.setUserID(request.getUserId());
        Random random = new Random();
        int randomNumber = random.nextInt(1000);
        if(StrUtil.isEmpty(request.getRefId())){
            bonusPost.setRefID(String.format("%d_%d_%d_%s_%d", request.getMallID(), request.getUserId(), rewardConfig.getId(), DateTimeUtil.getTimeOfNow(),randomNumber));
        }else {
            bonusPost.setRefID(request.getRefId());
        }
        var ModifyVipBonusData = clientuser.ModifyVipBonus(bonusPost);
        RewardRecord rewardRecord = RewardRecord.CreateEntity(RewardRecord.class);
        if (ModifyVipBonusData.getCode() == 1) {
            result.setSuccess(true);
            rewardRecord.setSuccess(true);
        } else {
            String msg = ModifyVipBonusData.getData().getMessage();
            if (StrUtil.isEmpty(msg)) {
                msg = ModifyVipBonusData.getMessage();
            }
            result.setErrorMsg(msg);
            rewardRecord.setSuccess(false);
            rewardRecord.setErrMsg(msg);
        }
        rewardRecord.setRewardType(1);
        rewardRecord.setUserId(request.getUserId());
        rewardRecord.setMobile(request.getMobile());
        rewardRecord.setCardNo(request.getCardNo());
        rewardRecord.setPoint(config.getPoint());
        rewardRecord.setMallid(request.getMallID());
        rewardRecord.setOrderId(orderId);
        rewardRecord.setRewardConfigId(rewardConfig.getId());
        rewardRecord.setRewardConfigName(rewardConfig.getConfigName());

        RewardRecordRepository.saveEntity(rewardRecord);
        return result;
    }

    private CouponRewardResult Reward(CouponReward config, DistributeRewardRequest request, RewardConfig rewardConfig, Long orderId) {
        var userCouponList = new ArrayList<SendCouponUserInfo>();
        List<RewardRecord> listRewardRecord = new ArrayList<>();
        if (!config.getHasReward()) {
            throw new BizException(0, "奖励不包含券");
        }
        var AllCouponRewards = RewardRecordRepository.query(
                createMallIdCriteria(request).
                        and("RewardConfigId").is(rewardConfig.getId()).
                        and("UserId").is(request.getUserId()).
                        and("Success").is(true).
                        and("RewardType").is(2));
        for (CouponInfoModel coupon : config.getCouponInfoModels()) {
            var CouponRewards = AllCouponRewards.stream().filter(x -> x.getRuleNo().equals(coupon.getRuleNo())).collect(Collectors.toList());
            var RewardCount = coupon.getRewardCount();
            if (coupon.getLimit() != null && coupon.getLimit() > 0) {
                if (CouponRewards.size() >= coupon.getLimit()) {
                    throw new BizException(0, String.format("券%s【%s】奖励发放上限", coupon.getCouponName(), coupon.getRuleNo()));
                }
                if (CouponRewards.size() + RewardCount >= coupon.getLimit()) {
                    RewardCount = coupon.getLimit() - CouponRewards.size();
                }
            }
            if (RewardCount > coupon.getRemainCount()) {
                throw new BizException(0, String.format("券%s【%s】库存不足", coupon.getCouponName(), coupon.getRuleNo()));
            }


            for (var i = 1; i <= RewardCount; i++) {
                String TraceID = String.format("%d_%d_%d_%s_%d", rewardConfig.getId(), coupon.getPutID(), request.getUserId(), DateTimeUtil.formatDateToString(DateTimeUtil.yyyyMMddHH24mmssSSS), i);
                SendCouponUserInfo userCoupon = new SendCouponUserInfo();
                userCoupon.PICMID = coupon.getPutID();
                userCoupon.UserID = request.getUserId();
                userCoupon.TraceID = TraceID;
                userCoupon.BussinessID = rewardConfig.getId() + "_" + coupon.getPutID() + "_" + request.getUserId();
                userCouponList.add(userCoupon);

                RewardRecord rewardRecord = RewardRecord.CreateEntity(RewardRecord.class);
                rewardRecord.setRewardType(2);
                rewardRecord.setUserId(request.getUserId());
                rewardRecord.setMobile(request.getMobile());
                rewardRecord.setCardNo(request.getCardNo());
                rewardRecord.setMallid(request.getMallID());
                rewardRecord.setOrderId(orderId);
                rewardRecord.setTraceID(TraceID);
                rewardRecord.setCouponName(coupon.getCouponName());
                rewardRecord.setRuleNo(coupon.getRuleNo());
                rewardRecord.setRewardConfigId(rewardConfig.getId());
                rewardRecord.setRewardConfigName(rewardConfig.getConfigName());
                listRewardRecord.add(rewardRecord);
                coupon.setRemainCount(coupon.getRemainCount() - 1);
            }
        }
        SendCouponRequest sendCouponRequest = new SendCouponRequest();
        sendCouponRequest.MallID = request.getMallID();
        sendCouponRequest.ReceiveState = 1;
        sendCouponRequest.ChangeChannel = config.getGrantChannelId().intValue();
        sendCouponRequest.IsAllSuccess = true;
        sendCouponRequest.ChangePlatform = 11;
        sendCouponRequest.UserList = userCouponList;
        var SendCouponResult = clientCoupon.SendCoupon(sendCouponRequest);
        if (SendCouponResult.getCode() == 1) {
            for (SendCouponModel datum : SendCouponResult.getData()) {
                if (datum.Code != 1) {
                    throw new BizException(datum.Code, datum.CodeMsg);
                }
                var rewardRecord = listRewardRecord.stream().filter(x -> x.getTraceID().equals(datum.TraceID)).findFirst().get();
                rewardRecord.setVcode(datum.VCode);
                rewardRecord.setSuccess(datum.Code == 1);
                rewardRecord.setErrMsg(datum.CodeMsg);
                RewardRecordRepository.saveEntity(rewardRecord);
            }
        } else {
            throw new BizException(SendCouponResult.getCode(), SendCouponResult.getMessage());
        }
        RewardConfig dbRewardConfig = rewardConfig.CreateEntity(true);
        dbRewardConfig.setCouponReward(config);
        RewardConfigRepository.saveEntity(dbRewardConfig);
        return new CouponRewardResult() {{
            setSuccess(true);
            setCouponRewardDetails(listRewardRecord.stream().map(x -> new CouponRewardDetail() {{
                setCouponName(x.getCouponName());
                setRuleNo(x.getRuleNo());
                setVcode(x.getVcode());
                setTraceID(x.getTraceID());
                setSuccess(x.getSuccess());
                setErrMsg(x.getErrMsg());

            }}).collect(Collectors.toList()));
        }};
    }
}