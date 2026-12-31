package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSONArray;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ExchangeStatusEnum;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ReduceFeeStatusEnum;
import com.jd.mallcoo.custom.common.enums.dlsdgc.SendCouponStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.dlsdgc.*;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponRequest;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponUserInfo;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.custom.core.repository.mongo.dlsdgc.GiftActivityRepository;
import com.jd.mallcoo.custom.core.repository.mongo.dlsdgc.GiftCouponInfoRepository;
import com.jd.mallcoo.custom.core.repository.mongo.dlsdgc.GiftExchangeOrderRepository;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.dlsdgc.GiftExchangeOrder;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.collections4.CollectionUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:05
 */
@Service
public class DaLianShiDaiService extends ServiceBase {

    @Autowired
    private GiftActivityRepository giftActivityRepository;

    @Autowired
    private GiftCouponInfoRepository giftCouponInfoRepository;

    @Autowired
    private GiftExchangeOrderRepository giftExchangeOrderRepository;

    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;

    @Autowired
    private ClientUser clientUser;
    @Autowired
    private ClientCoupon clientCoupon;
    @Autowired
    private RedisUtils redisTemplate;

    public GiftActivityInfoResponse getGiftActivityInfo(GiftActivityRequest request) {
        var activity = giftActivityRepository.getGiftActivity(request.getId());
        if (activity == null) {
            throw new BizException(0, "未找到活动配置信息");
        }
        if(activity.getStatus()==null||activity.getStatus()!=1){
            throw new BizException(0, "未找到活动配置信息");
        }
        GiftActivityInfoResponse result = new GiftActivityInfoResponse();
        BeanUtils.copyProperties(activity, result);

        return result;
    }

    public GiftActivityResponse getGiftCouponInfo(GiftActivityRequest request) {
        var activity = giftActivityRepository.getGiftActivity(request.getId());
        if (activity == null) {
            throw new BizException(0, "未找到活动配置信息");
        }
        if(activity.getStatus()==null||activity.getStatus()!=1){
            throw new BizException(0, "未找到活动配置信息");
        }
        var bonus = getUsableBonus(request.getMallID(), LoginUtil.getUserId(), activity.getClearTime());
        GiftActivityResponse result = new GiftActivityResponse();
        BeanUtils.copyProperties(activity, result);
        result.setUsableBonus(bonus);
        if (activity.getStartTime() != null) {
            result.setStartTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getStartTime(), DateTimeUtil.DATETIME_FORMAT));
        }
        if (activity.getEndTime() != null) {
            result.setEndTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getEndTime(), DateTimeUtil.DATETIME_FORMAT));
        }
        if (activity.getClearTime() != null) {
            result.setClearTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getClearTime(), DateTimeUtil.DATETIME_FORMAT));
        }
        List<String> giftIdentity = new ArrayList<>();
        result.setBonusBandList(new ArrayList<>());
        if (bonus != null && bonus > 0) {
            //判断档位
            for (var bonusBand : activity.getBonusBandList()
            ) {
                if (bonus >= bonusBand.getMinBonus() && bonus < bonusBand.getMaxBonus()) {
                    //拿到对应 identity
                    giftIdentity.add(bonusBand.getIdentifier());
                    var bonusInfo = new GiftBonusBand();
                    BeanUtils.copyProperties(bonusBand, bonusInfo);
                    result.getBonusBandList().add(bonusInfo);
                }
            }
        }
        result.setGiftCouponInfoList(new ArrayList<>());
        //查询礼品券列表
        if (CollectionUtils.isNotEmpty(giftIdentity)) {
            Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and("ActivityID").is(request.getId());
            criteria.and("GiftIdentifier").in(giftIdentity);
            var couponInfos = giftCouponInfoRepository.query(criteria);
            if (!couponInfos.isEmpty()) {
                var couponList = ModelConverterUtil.toVos(couponInfos, GiftCouponInfoResponse.class);
                result.setGiftCouponInfoList(couponList);
            }
        }
        return result;
    }

    /**
     * 获取可参与的积分
     * @param request
     * @return
     */
    public Double getUsableBonus(UsableBonusRequest request) {
        Double bonus = 0D;
        var activity = giftActivityRepository.getGiftActivity(request.getId());
        if (activity == null) {
            throw new BizException(0, "未找到活动配置信息");
        }
        UserExpiredBonusPlanRequest userExpiredBonusPlanRequest = new UserExpiredBonusPlanRequest();
        userExpiredBonusPlanRequest.setUserId(LoginUtil.getUserId());
        userExpiredBonusPlanRequest.setMallId(request.getMallID());
        userExpiredBonusPlanRequest.setClearTime(activity.getClearTime());
        var result = clientUser
                .getUserExpiredBonusPlan(userExpiredBonusPlanRequest);
        if (result.getCode() != 1) {
            throw new BizException(result.getCode(), result.getMessage());
        }
        if (!CollectionUtils.isEmpty(result.getData())) {
            bonus = result.getData().stream().mapToDouble(p -> p.getBonus()).sum();
        }
        return bonus;
    }

    /**
     * 获取清零积分计划
     * @param mallId
     * @param userId
     * @param clearTime
     * @return
     */
    public Double getUsableBonus(long mallId, long userId, LocalDateTime clearTime) {
        Double bonus = 0D;
        UserExpiredBonusPlanRequest userExpiredBonusPlanRequest = new UserExpiredBonusPlanRequest();
        userExpiredBonusPlanRequest.setUserId(userId);
        userExpiredBonusPlanRequest.setMallId(mallId);
        userExpiredBonusPlanRequest.setClearTime(clearTime);
        var result =
                clientUser.getUserExpiredBonusPlan(userExpiredBonusPlanRequest);
        if (result.getCode() != 1) {
            throw new BizException(result.getCode(), result.getMessage());
        }
        if (!CollectionUtils.isEmpty(result.getData())) {
            bonus = result.getData().stream().mapToDouble(p -> p.getBonus()).sum();
        }
        return bonus;
    }

    /**
     * 兑换礼品
     *
     * @param request
     * @return
     */
    public Boolean exchangeGift(ExchangeGiftRequest request) {
        var activity = giftActivityRepository.getGiftActivity(request.getActivityId());
        var now=LocalDateTime.now();
        if (activity == null) {
            throw new BizException(0, "未找到活动配置信息");
        }
        if(activity.getStartTime().isAfter(now)){
            throw new BizException(0, "活动未开始");
        }
        if(activity.getEndTime().isBefore(now)){
            throw new BizException(0, "活动已结束");
        }
        var gift = giftCouponInfoRepository.getGiftCoupon(request.getGiftId());
        if (gift == null) {
            throw new BizException(0, "未找到礼品配置信息");
        }
        if (gift.getRemainCount()==null||gift.getRemainCount() < 1) {
            throw new BizException(0, "礼品库存不足");
        }

        //region 加缓存 单用户15秒限制
        var redisKey = String.format("DLSDGC_ExchangeGift:%d_%d_%d", request.getMallID(), activity.getId(), LoginUtil.getUserId());
        if(redisTemplate.exists(redisKey)){
            throw new BizException(0, "请勿频繁操作");
        }
        //记录兑换，防止频繁操作
        redisTemplate.set(redisKey, LoginUtil.getUserId(),2L);//15s
        //endregion

        //region  是否兑换过
        if(giftExchangeOrderRepository.existsOrderByUserID(activity.getId(),LoginUtil.getUserId())){
            throw new BizException(0, "该活动您已参加过");
        }
        //endregion
        var bonus = getUsableBonus(request.getMallID(), LoginUtil.getUserId(), activity.getClearTime()).longValue();
        if (bonus != request.getBonus()) {
            throw new BizException(0, "积分异常，请刷新重试");
        }
        var bonusBand = activity.getBonusBandList().stream().filter(e -> e.getIdentifier().equals(gift.getGiftIdentifier())).findFirst().get();
        if (bonusBand == null) {
            throw new BizException(0, "礼品信息有误");
        }
        if (bonus < bonusBand.getMinBonus() || bonus > bonusBand.getMaxBonus()) {
            throw new BizException(0, "您没有兑换的权限");
        }
        //region 扣减库存
        var giftExchange = giftCouponInfoRepository.UpdateCouponCount(gift.getId(), 1);
        //endregion
        //region 获取用户信息
        var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), "", LoginUtil.getUserId()));
        if (userData.getCode() != 1) {
            throw new BizException(userData.getCode(), userData.getMessage());
        }
        //endregion
        //region 获取会员信息
        var cardData = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), LoginUtil.getUserId(), "", ""));
        if (cardData.getCode() != 1) {
            throw new BizException(cardData.getCode(), cardData.getMessage());
        }
        //endregion
        //region 初始化数据
        var orderNo = autoIncrementedRepository.getNextCode("DaLianShiDai", 1000000, GiftExchangeOrder.class.getName(),
                "OrderNum", "000000000000000");
        GiftExchangeOrder giftExchangeOrder = new GiftExchangeOrder();
        giftExchangeOrder.setUpdateTime(LocalDateTime.now());
        giftExchangeOrder.setCreateTime(LocalDateTime.now());
        giftExchangeOrder.setMallid(request.getMallID());
        giftExchangeOrder.setOrderNum(orderNo);
        giftExchangeOrder.setUserId(LoginUtil.getUserId());
        giftExchangeOrder.setMemberCard(cardData.getData().getCardNo());
        giftExchangeOrder.setMobile(cardData.getData().getMobile());
        giftExchangeOrder.setActivityID(request.getActivityId());
        giftExchangeOrder.setActivityName(activity.getName());
        giftExchangeOrder.setGiftId(gift.getId());
        giftExchangeOrder.setGiftName(gift.getGiftName());
        giftExchangeOrder.setCouponName(gift.getCouponName());
        giftExchangeOrder.setRuleNo(gift.getRuleNo());
        giftExchangeOrder.setExchangeTime(LocalDateTime.now());
        giftExchangeOrder.setDeductBonus(request.getBonus());
        giftExchangeOrder.setExchangeStatus(ExchangeStatusEnum.EXCHANGING.getCode());
        giftExchangeOrder.setReduceFeeStatus(ReduceFeeStatusEnum.UnReduce.getCode());
        giftExchangeOrder.setSendCouponStatus(SendCouponStatusEnum.UN_SEND_COUPON.getCode());
        giftExchangeOrder.setLogs(new ArrayList<>() {{
            add(new OperateLog(LoginUtil.getUserId(), userData.getData().getUserName(), LocalDateTime.now(), "创建订单成功,扣减礼品库存：1"));
        }});
        giftExchangeOrder.setIsDel(false);
        giftExchangeOrder = giftExchangeOrderRepository.saveEntity(giftExchangeOrder);
        //endregion
        //region 扣减积分
        ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
        String reduceFeeMsg = "";
        BonusPostRequest bonusPost = new BonusPostRequest();
        bonusPost.setBonus(-request.getBonus());
        bonusPost.setBonusAction(1000);
        bonusPost.setBonusTime(LocalDateTime.now());
        bonusPost.setCreatorID(LoginUtil.getUserId());
        bonusPost.setCreator(userData.getData().getUserName());
        bonusPost.setMallID(request.getMallID());
        bonusPost.setReason("定制积分换礼-".concat(activity.getName()).concat(gift.getGiftName()));
        bonusPost.setUserID(LoginUtil.getUserId());
        bonusPost.setCost(0);
        bonusPost.setPwd("");
        bonusPost.setRefID(request.getMallID() + "_" + LoginUtil.getUserId() + "_" + giftExchangeOrder.getUserId() + "_" + giftExchangeOrder.getOrderNum());
        try {
            var bonusResult = clientUser.ModifyVipBonus(bonusPost);
            if (bonusResult.getCode() != 1) {
                reduceFeeStatus = ReduceFeeStatusEnum.Failed;
                reduceFeeMsg = bonusResult.getMessage();
            }
        } catch (Exception ex) {
            reduceFeeStatus = ReduceFeeStatusEnum.Timeout;
            reduceFeeMsg = ex.getMessage();
        }
        if (reduceFeeStatus == ReduceFeeStatusEnum.Failed) {
            //扣减积分异常
            giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), ExchangeStatusEnum.FAILED,
                    ReduceFeeStatusEnum.Failed, null,
                    new OperateLog(LoginUtil.getUserId(), userData.getData().getUserName(), LocalDateTime.now(), "积分扣减失败:".concat(reduceFeeMsg)));
            //region 恢复库存
            var giftExchangeAdd = giftCouponInfoRepository.UpdateCouponCount(gift.getId(), -1);
            //endregion
            giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), null, null, null,
                    new OperateLog(LoginUtil.getUserId(),
                            userData.getData().getUserName(),
                            LocalDateTime.now(),
                            "积分扣减失败,".concat(giftExchangeAdd ? "恢复礼品库存：1" : "恢复礼品库存失败"))
            );
            throw new BizException(0, "礼品兑换失败，请详询客服");
        } else if (reduceFeeStatus == ReduceFeeStatusEnum.Timeout) {
            giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), null,
                    ReduceFeeStatusEnum.Timeout, null,
                    new OperateLog(LoginUtil.getUserId(), userData.getData().getUserName(), LocalDateTime.now(), "积分扣减失败:".concat(reduceFeeMsg)));
            throw new BizException(0, "礼品兑换失败，请详询客服");
        }else{
            giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), null,
                    ReduceFeeStatusEnum.Reduced, null,
                    new OperateLog(LoginUtil.getUserId(), userData.getData().getUserName(), LocalDateTime.now(), "积分扣减成功:".concat(String.valueOf(request.getBonus()))));
        }
        //endregion
        //region 发券
        SendCouponStatusEnum sendCouponStatus = SendCouponStatusEnum.SENT_COUPON;
        String sendCouponMsg = "";
        LocalDateTime expiredTime=null;
        String vCode="";
        String sendCouponThirdMsg="";
        var userCouponList = new ArrayList<SendCouponUserInfo>();
        SendCouponUserInfo userCoupon = new SendCouponUserInfo();
        userCoupon.CardNo = cardData.getData().getCardNo();
        userCoupon.Mobile = cardData.getData().getMobile();
        userCoupon.PICMID = gift.getPutID();
        userCoupon.UserID = LoginUtil.getUserId();
        userCoupon.UserName = userData.getData().getUserName();
        userCoupon.TraceID = activity.getId() + "_" +
                gift.getId() + "_" + giftExchangeOrder.getId();
        userCoupon.BussinessID = giftExchangeOrder.getOrderNum();
        userCouponList.add(userCoupon);
        SendCouponRequest sendCouponRequest =new SendCouponRequest();
        sendCouponRequest.MallID=request.getMallID();
        sendCouponRequest.ReceiveState=1;
        sendCouponRequest.ChangeChannel=59;
        sendCouponRequest.IsAllSuccess=true;
        sendCouponRequest.ChangePlatform=11;
        sendCouponRequest.UserList=userCouponList;
        try {
            var sendCoupon=clientCoupon.SendCoupon(sendCouponRequest);
            sendCouponThirdMsg= JSONArray.toJSON(sendCoupon).toString();
            if(sendCoupon.getCode()!=1) {
                //发券失败
                sendCouponStatus = SendCouponStatusEnum.SEND_COUPON_FAILED;
                sendCouponMsg = sendCoupon.getMessage();
            }else if(sendCoupon.getData()==null||sendCoupon.getData().size()!=1)
            {
                sendCouponStatus = SendCouponStatusEnum.SEND_COUPON_FAILED;
                sendCouponMsg = "券返回参数异常".concat(JSONArray.toJSON(sendCoupon).toString());
            }else{
                expiredTime=sendCoupon.getData().get(0).OverdueTime;
                vCode=sendCoupon.getData().get(0).VCode;
            }
        }catch (Exception ex)
        {
            sendCouponStatus = SendCouponStatusEnum.SEND_COUPON_TIMEOUT;
            sendCouponMsg = ex.getMessage();
            sendCouponThirdMsg=JSONArray.toJSON(sendCouponRequest).toString();
        }
        if(sendCouponStatus==SendCouponStatusEnum.SEND_COUPON_FAILED){
            giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), ExchangeStatusEnum.FAILED,
                    null, SendCouponStatusEnum.SEND_COUPON_FAILED,
                    new OperateLog(LoginUtil.getUserId(), userData.getData().getUserName(), LocalDateTime.now(), "发券失败:".concat(sendCouponMsg).concat(sendCouponThirdMsg)));
            //region 回滚库存
            boolean giftExchangeAdd = giftCouponInfoRepository.UpdateCouponCount(gift.getId(), -1);
            giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), null, null, null,
                    new OperateLog(LoginUtil.getUserId(),
                            userData.getData().getUserName(),
                            LocalDateTime.now(),
                            "发券失败,".concat(giftExchangeAdd ? "恢复礼品库存：1" : "恢复礼品库存失败"))
            );
            //endregion
            //region 回滚积分
            try {
                ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest=new ModifyVipBonusRevokeRequest();
                modifyVipBonusRevokeRequest.setMallID(bonusPost.getMallID());
                modifyVipBonusRevokeRequest.setUserID(bonusPost.getUserID());
                modifyVipBonusRevokeRequest.setBonusAction(bonusPost.getBonusAction());
                modifyVipBonusRevokeRequest.setBonus(-bonusPost.getBonus());
                modifyVipBonusRevokeRequest.setRollBackRefID(bonusPost.getRefID()+"_Revoke");
                modifyVipBonusRevokeRequest.setRefID(bonusPost.getRefID());
                var revokeResult=clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
                if(revokeResult.getCode()==1){
                    giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), null, ReduceFeeStatusEnum.Returned, null,
                            new OperateLog(LoginUtil.getUserId(),
                                    userData.getData().getUserName(),
                                    LocalDateTime.now(),
                                    "发券失败,回滚积分成功:".concat(revokeResult.getMessage()).concat("请求参数：").concat(JSONArray.toJSON(modifyVipBonusRevokeRequest).toString()).concat(";返回值:")
                                            .concat(JSONArray.toJSON(revokeResult).toString()).concat(";")));
                }else{
                    giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), null, ReduceFeeStatusEnum.ReturnedFail, null,
                            new OperateLog(LoginUtil.getUserId(),
                                    userData.getData().getUserName(),
                                    LocalDateTime.now(),
                                    "发券失败,回滚积分失败;请求参数：".concat(JSONArray.toJSON(modifyVipBonusRevokeRequest).toString()).concat(";返回值:")
                                            .concat(JSONArray.toJSON(revokeResult).toString()).concat(";")));
                }
            }catch (Exception ex){
                giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), null, ReduceFeeStatusEnum.ReturnedFail, null,
                        new OperateLog(LoginUtil.getUserId(),
                                userData.getData().getUserName(),
                                LocalDateTime.now(),
                                "发券失败,回滚积分失败:".concat(ex.getMessage())));
            }
            //endregion
            throw new BizException(0, "礼品兑换失败，请详询客服");
        }else if (sendCouponStatus==SendCouponStatusEnum.SEND_COUPON_TIMEOUT){
            giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), ExchangeStatusEnum.FAILED,
                    null, SendCouponStatusEnum.SEND_COUPON_TIMEOUT,
                    new OperateLog(LoginUtil.getUserId(), userData.getData().getUserName(), LocalDateTime.now(), "发券超时:".concat(sendCouponMsg).concat(sendCouponThirdMsg)));
            throw new BizException(0, "礼品兑换失败，请详询客服");
        }
        giftExchangeOrderRepository.updateCouponVCode(giftExchangeOrder.getId(),expiredTime,vCode);
        giftExchangeOrderRepository.updateStatus(giftExchangeOrder.getId(), ExchangeStatusEnum.SUCCESS,
                ReduceFeeStatusEnum.Reduced, SendCouponStatusEnum.SENT_COUPON,
                new OperateLog(LoginUtil.getUserId(), userData.getData().getUserName(), LocalDateTime.now(), "扣减积分成功，发券成功"));
        //endregion
        return true;
    }

    /**
     * 获取订单列表
     * @param request
     * @return
     */
    public Pager<GiftExchangeOrderModel> getOrderList(ExchangeOrderRequest request) {
        var where = Criteria.where("UserId")
                .is(LoginUtil.getUserId()).and("MallID").is(request.getMallID()).and("ExchangeStatus").is(ExchangeStatusEnum.SUCCESS.getCode());

        return
                giftExchangeOrderRepository.getPage(request.getPage(),
                        where,
                        GiftExchangeOrderModel.class);
    }
}
