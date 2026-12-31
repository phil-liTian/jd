package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.collection.CollectionUtil;
import cn.hutool.core.date.LocalDateTimeUtil;
import com.google.common.collect.Lists;
import com.jd.mallcoo.auto.repository.BaseRepository;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.RedisKeyHelper;
import com.jd.mallcoo.custom.contract.base.mq.*;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.contract.request.suning.CheckForRefundRequest;
import com.jd.mallcoo.custom.contract.request.suning.VerifyCouponRequest;
import com.jd.mallcoo.custom.core.client.consume.ConsumeClient;
import com.jd.mallcoo.custom.core.client.consume.dto.GetConsumeByTradeIDRequest;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.*;
import com.jd.mallcoo.custom.core.client.custom.CustomExtConfigClient;
import com.jd.mallcoo.custom.core.client.custom.dto.CustomBaseResponse;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigDto;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.dto.McBaseResponse;
import com.jd.mallcoo.custom.core.client.imssend.ImsSendClient;
import com.jd.mallcoo.custom.core.client.imssend.dto.GetConsumeRecordRequest;
import com.jd.mallcoo.custom.core.client.imssend.dto.ResourceRecordUnitDto;
import com.jd.mallcoo.custom.core.client.imssend.dto.ResponseListModel;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopInfoRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.ResponseModel;
import com.jd.mallcoo.custom.core.client.mall.dto.ShopInfoModel;
import com.jd.mallcoo.custom.core.client.open.OpenServiceClient;
import com.jd.mallcoo.custom.core.client.open.dto.GetListExistRequest;
import com.jd.mallcoo.custom.core.client.open.dto.GetShopIDByThirdCodeParam;
import com.jd.mallcoo.custom.core.client.open.dto.GetThirdCodeByShopIDParam;
import com.jd.mallcoo.custom.core.client.open.dto.GetThirdCodeRes;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.TrdHttpClient;
import com.jd.mallcoo.custom.core.client.thirdapi.model.AnyInvokeBaseModel;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyHttpRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.response.ApiResult;
import com.jd.mallcoo.custom.core.client.tuan.BaseResponse;
import com.jd.mallcoo.custom.core.client.tuan.ClientTuan;
import com.jd.mallcoo.custom.core.client.tuan.TuanBaseResponse;
import com.jd.mallcoo.custom.core.client.tuan.dto.*;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardResponse;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.suning.MemberTradeRecordRepository;
import com.jd.mallcoo.custom.core.repository.mongo.suning.RecordOpLogRepository;
import com.jd.mallcoo.custom.core.repository.mongo.suning.SNThirdApiTimeoutLogRepository;
import com.jd.mallcoo.custom.core.repository.mongo.suning.StackingCouponConfigRepository;
import com.jd.mallcoo.custom.core.repository.mongo.suning.TuanRefundCouponRepository;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.suning.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.time.ZoneOffset;
import java.util.*;
import java.util.stream.Collectors;

/**
 * @author : penghaiqing3
 * @date : 2024/6/7 15:40
 * @desc : 文件描述
 */
@Service
public class SuningService extends ServiceBase {

    @Autowired
    private StackingCouponConfigRepository stackingCouponConfigRepository;
    @Autowired
    private MemberTradeRecordRepository memberTradeRecordRepository;
    @Autowired
    private RecordOpLogRepository recordOpLogRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private ClientCoupon clientCoupon;

    @Autowired
    @Qualifier("CustomRedissonClient")
    private RedissonClient redissonClient;
    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private ImsSendClient imsSendClient;
    @Autowired
    private CustomExtConfigClient customExtConfigClient;
    @Autowired
    private MallClient mallClient;
    @Autowired
    private OpenServiceClient openServiceClient;
    @Autowired
    private ThirdApi thirdApi;
    @Resource
    private ConsumeClient consumeClient;
    @Resource
    private ClientTuan clientTuan;
    @Autowired
    private TuanRefundCouponRepository tuanRefundCouponRepository;
    @Autowired
    private SNThirdApiTimeoutLogRepository snThirdApiTimeoutLogRepository;
    @Autowired
    private TrdHttpClient trdHttpClient;

    /**
     * 券核销
     *
     * @param request
     * @return
     */
    public Boolean verifyCoupon(VerifyCouponRequest request) {
        // 查询会员信息
        var card_res = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, request.getCardNo(), request.getMobile()));
        if (card_res.getCode() != 1) {
            throw new BizException(card_res.getCode(), card_res.getMessage());
        }
        var mall_res = mallClient.GetMallInfo(new GetMallInfoRequest(request.getMallID()));
        if (mall_res.getCode() != 1)
            throw new BizException(mall_res.getCode(), mall_res.getMessage());

        ShopInfoModel shopInfo = getShopByDevShopId(request);
        CouponByIDOrVCodeModel coupon_res = getCouponDetail(request, card_res.getData().getUID());
        // 只支持代金券核销 2026年6月25日
        if(coupon_res.Type!=null && coupon_res.Type!=1)
            throw new BizException(0, "只支持代金券核销");

        // 加锁等待
        final String tradeRecordKey = RedisKeyHelper.getTradeRecordKey(request.getMallID(), request.getOrderNo());
        RLock lock = redissonClient.getLock(tradeRecordKey);
        lock.lock();// 阻塞锁
        try {
            var stackingCouponConfig = stackingCouponConfigRepository.getValidConfig(request.getMallID(), coupon_res.CouponRuleNo);
            var tradeRecord = memberTradeRecordRepository.getTradeRecord(request.getMallID(), card_res.getData().getUID(), request.getOrderNo());
            if (tradeRecord != null) {
                if (tradeRecord.getCoupons() == null)
                    tradeRecord.setCoupons(new ArrayList<>());
                // 新增校验券已核销逻辑 2026年6月17日
                if(coupon_res.UseState == 1 && tradeRecord.getCoupons().stream().anyMatch(e->e.getvCode().equals(request.getvCode()))){
                    throw new BizException(1, "券已核销，请勿重复提交");
                }
                if (!tradeRecord.getCoupons().isEmpty() && (stackingCouponConfig == null || !stackingCouponConfig.getCanStack()))
                    throw new BizException(0, "当前券不支持叠加核销");
                long count = tradeRecord.getCoupons().stream().filter(e -> e.getRuleNo().equals(coupon_res.CouponRuleNo)).count();
                if ((count + 1) > stackingCouponConfig.getStackableNum())
                    throw new BizException(0, "超出当前券单笔订单叠加核销数量限制");
                // 如果券数量等于1,则需要都满足叠加配置
                if (tradeRecord.getCoupons().size() == 1) {
                    // 判断第一张券是否满足叠加核销逻辑
                    VerifyCoupon verifyCoupon = tradeRecord.getCoupons().stream().findFirst().get();
                    var firstStackingCouponConfig = stackingCouponConfigRepository.getValidConfig(request.getMallID(), verifyCoupon.getRuleNo());
                    if (firstStackingCouponConfig == null || firstStackingCouponConfig.getCanStack() == false)
                        throw new BizException(0, "券‘" + verifyCoupon.getCouponName() + "’不支持叠加核销,请先撤销核销该券");
                }
            } else {
                tradeRecord = new MemberTradeRecord();
                GetMallCardResponse cardInfo = card_res.getData();
                tradeRecord.setUserId(cardInfo.getUID());
                tradeRecord.setUserName(cardInfo.getUserName());
                tradeRecord.setMallName(mall_res.getData().MallName);
                tradeRecord.setMobile(cardInfo.getMobile());
                tradeRecord.setCardNo(cardInfo.getCardNo());
                tradeRecord.setShopName("无");
                tradeRecord.setDevShopID(request.getDevShopId());
                if (shopInfo != null) {
                    tradeRecord.setShopId(shopInfo.ShopID);
                    tradeRecord.setShopCode(shopInfo.ShopCode);
                    tradeRecord.setShopName(shopInfo.ShopName);
                }
                tradeRecord.setOrderNo(request.getOrderNo());
                tradeRecord.setPayAmount(0.0D);
                tradeRecord.setTotalAmount(0.0D);
                tradeRecord.setBonus(0.0D);
                tradeRecord.setTradeTime(LocalDateTime.now());
                tradeRecord.setMallid(request.getMallID());
                tradeRecord.setDel(false);
                tradeRecord.setCreateTime(LocalDateTime.now());
                tradeRecord.setUpdateTime(LocalDateTime.now());
                tradeRecord.setCanDirectRefund(false);
                var recordNo = autoIncrementedStringRepository.getNextCode("MTR", request.getMallID(), MemberTradeRecord.class.getName(),
                        "RecordNo", "00000000");
                tradeRecord.setRecordNo(recordNo);
            }
            tradeRecord.setTradeStatus(0);
            if (tradeRecord.getCoupons() == null)
                tradeRecord.setCoupons(Lists.newArrayList());
            // 核销券
            UseCouponRequest useCouponRequest = new UseCouponRequest();
            useCouponRequest.MallID = request.getMallID();
            useCouponRequest.MallName = mall_res.getData().MallName;
            if (shopInfo != null) {
                useCouponRequest.UseShopID = shopInfo.ShopID;
                useCouponRequest.UseShopName = shopInfo.ShopName;
            }

            useCouponRequest.IsAllSuccess = true;
            useCouponRequest.ChangeChannel = 6;//定制 核销
            useCouponRequest.ChangePlatform = 2;
            List<UseCouponInputModel> useInfoList = new ArrayList<>();

            var useInfo = new UseCouponInputModel();
            useInfo.VCode = request.getvCode();
            useInfoList.add(useInfo);

            useCouponRequest.UseInfoList = useInfoList;
            useCouponRequest.OperatorID = tradeRecord.getUserId();
            useCouponRequest.OperatorName = "pos消费抵扣";
            useCouponRequest.OrderNo = tradeRecord.getOrderNo();
            if(!useCouponRequest.OrderNo.contains("HS01")){
                useCouponRequest.OrderNo = request.getOrderNo()+"HS01";
            }

            useCouponRequest.orderAmount = request.getAmount();
            // 缓存memberrecord
            redisTemplate.set("Suning:"+request.getMallID()+":"+request.getvCode(),
                    request.getOrderNo(),120L);
            McBaseResponse<UseCouponModel> use_res = clientCoupon.UseCoupon(useCouponRequest);
            if (use_res.getCode() != 1) {
                throw new BizException(use_res.getCode(), use_res.getMessage());
            }
            UseCouponModel useCouponModel = use_res.getData();
            if (useCouponModel == null || useCouponModel.UseInfoList == null || useCouponModel.UseInfoList.size() == 0) {
                throw new BizException(0, "券码错误");
            }
            UseCouponOutModel userRet = useCouponModel.UseInfoList.stream().findFirst().get();
            if (userRet.Code != 1) {
                throw new BizException(userRet.Code, userRet.CodeMsg);
            }

            List<VerifyCoupon> coupons = tradeRecord.getCoupons();
            var current_coupon = new VerifyCoupon(coupon_res.CouponID,
                    coupon_res.CouponRuleNo,
                    coupon_res.VCode,
                    coupon_res.Name);
            coupons.add(current_coupon);
            memberTradeRecordRepository.saveOrUpdate(tradeRecord);
            // 核销券成功记录日志
            tradeOpLog(tradeRecord, String.format("券‘%s’[%s]核销成功,核销商户:%s",
                    current_coupon.getCouponName(), current_coupon.getvCode(), shopInfo == null ? "无" : shopInfo.ShopName));
        } catch (Exception ex) {
            throw new BizException(0, ex.getMessage());
        } finally {
            lock.unlock();
        }
        return true;
    }

    private ShopInfoModel getShopByDevShopId(VerifyCouponRequest request) {
        GetShopIDByThirdCodeParam getShopIDByThirdCodeParam = new GetShopIDByThirdCodeParam();
        getShopIDByThirdCodeParam.MallID = request.getMallID();
        getShopIDByThirdCodeParam.AppID = request.getAppId();
        getShopIDByThirdCodeParam.TPSCCode = request.getDevShopId();
        var shopId_res = openServiceClient.GetShopIDByThirdCode(getShopIDByThirdCodeParam);
        ShopInfoModel shopInfo = null;
        if (shopId_res.getCode() == 1 && shopId_res.getData() != null) {
            var shop_res = mallClient.GetShopInfo(new GetShopInfoRequest(request.getMallID(), shopId_res.getData()));
            if (shop_res.getCode() != 1)
                throw new BizException(shop_res.getCode(), shop_res.getMessage());
            shopInfo = shop_res.getData();
        }
        return shopInfo;
    }

    private CouponByIDOrVCodeModel getCouponDetail(VerifyCouponRequest request, long userId) {
        // 查券
        QuerySingleCouponParam querySingleCouponParam = new QuerySingleCouponParam();
        querySingleCouponParam.setCardVoucherInfoID(0L);
        querySingleCouponParam.setVCode(request.getvCode());
        querySingleCouponParam.setMallID(request.getMallID());
        querySingleCouponParam.setShopID(0L);

        McBaseResponse<QuerySingleCouponModel> userCoupon_res = clientCoupon.querySingleCouponBasicMessage(querySingleCouponParam);
        if (userCoupon_res.getCode() != 1)
            throw new BizException(userCoupon_res.getCode(), userCoupon_res.getMessage());
        if (userCoupon_res.getData().UserID != userId) {
            throw new BizException(0, "当前券非本人领取");
        }

        GetCouponByVCodeParam getCouponByVCodeParam = new GetCouponByVCodeParam();
        getCouponByVCodeParam.MallID = request.getMallID();
        getCouponByVCodeParam.VCode = request.getvCode();
        McBaseResponse<CouponByIDOrVCodeModel> coupon_res = clientCoupon.GetCouponByVCode(getCouponByVCodeParam);
        if (coupon_res.getCode() != 1)
            throw new BizException(coupon_res.getCode(), coupon_res.getMessage());
        return coupon_res.getData();
    }

    /**
     * 记录日志
     *
     * @param tradeRecord
     * @param opMsg
     */
    private void tradeOpLog(MemberTradeRecord tradeRecord, String opMsg) {
        RecordOpLog tradeOpLog = new RecordOpLog();
        tradeOpLog.setRefId(tradeRecord.getRecordNo());
        tradeOpLog.setRefTable("MemberTradeRecord");
        tradeOpLog.setOpTime(LocalDateTime.now());
        tradeOpLog.setOpMsg(opMsg);
        tradeOpLog.setMallid(tradeRecord.getMallid());
        tradeOpLog.setDel(false);
        tradeOpLog.setCreateTime(LocalDateTime.now());
        tradeOpLog.setUpdateTime(LocalDateTime.now());
        recordOpLogRepository.saveEntity(tradeOpLog);
    }

    public Boolean cancelVerifyCoupon(VerifyCouponRequest request) {
        // 查询会员信息
        var card_res = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, request.getCardNo(), request.getMobile()));
        if (card_res.getCode() != 1) {
            throw new BizException(card_res.getCode(), card_res.getMessage());
        }
        var tradeRecord = memberTradeRecordRepository.getTradeRecord(request.getMallID(), card_res.getData().getUID(), request.getOrderNo());
        if (tradeRecord == null) {
            throw new BizException(0, "未查询到该笔订单的券核销信息");
        }
        // 增加判断重复撤销核销的场景 2026年6月17日
        CouponByIDOrVCodeModel coupon_res = getCouponDetail(request, card_res.getData().getUID());
        // 未使用状态(说明已经被撤销核销了)
        if(coupon_res.UseState == 3){
            throw new BizException(1, "已撤销核销，请勿重复提交");
        }


        if (tradeRecord.getCoupons() == null || tradeRecord.getCoupons().size() == 0) {
            throw new BizException(0, "未查询到该笔订单的券核销信息");
        }

        VerifyCoupon verifyCoupon = tradeRecord.getCoupons().stream().filter(e -> e.getvCode().equals(request.getvCode())).findFirst().orElse(null);
        if (verifyCoupon == null) {
            throw new BizException(0, "未查询到该券的核销信息");
        }
        ShopInfoModel shopInfo = getShopByDevShopId(request);

        // 加锁等待
        final String tradeRecordKey = RedisKeyHelper.getTradeRecordKey(request.getMallID(), request.getOrderNo());
        RLock lock = redissonClient.getLock(tradeRecordKey);
        lock.lock();// 阻塞锁
        try {
            // 撤销核销该笔券
            CancelVerifiParam param = new CancelVerifiParam();
            param.IsAllowCouponConfig = false;
            CancelVerifiParam.CouponInfo_CancelVerifiParam couponInfo_cancelVerifiParam = new CancelVerifiParam.CouponInfo_CancelVerifiParam();
            couponInfo_cancelVerifiParam.MallID = tradeRecord.getMallid();
            couponInfo_cancelVerifiParam.VCode = request.getvCode();
            if (shopInfo != null) {
                couponInfo_cancelVerifiParam.ShopID = shopInfo.ShopID;
            }
            couponInfo_cancelVerifiParam.CancelTypeList = new ArrayList<>();
            couponInfo_cancelVerifiParam.CancelTypeList.add(3);
            couponInfo_cancelVerifiParam.CancelDesc = "核销错了，应该核销其他的券";
            param.CouponInfoList = new ArrayList<>();
            param.CouponInfoList.add(couponInfo_cancelVerifiParam);
            param.ChangeChannel = 6;
            param.ChangePlatform = 2;
            param.ChangePeople = "pos消费抵扣";
            param.ChangePeopleID = tradeRecord.getUserId();
            McBaseResponse<CancelVerifiModel> cancelVerifi_res = clientCoupon.CancelVerifi(param);
            if (cancelVerifi_res.getCode() != 1) {
                throw new BizException(cancelVerifi_res.getCode(), cancelVerifi_res.getMessage());
            }
            CancelVerifiModel cancelVerifiModel = cancelVerifi_res.getData();
            if (cancelVerifiModel == null || cancelVerifiModel.CouponInfoList == null || cancelVerifiModel.CouponInfoList.size() == 0) {
                throw new BizException(0, "核销券码错误");
            }
            CancelVerifiModel.CouponInfo_CancelVerifi userRet = cancelVerifiModel.CouponInfoList.stream().findFirst().get();
            if (!userRet.IsSuccess || userRet.Code != 1) {
                throw new BizException(userRet.Code, userRet.Msg);
            }
            // 核销成功
            tradeRecord.getCoupons().remove(verifyCoupon);
            if (CollectionUtil.isEmpty(tradeRecord.getCoupons())) {
                tradeRecord.setTradeStatus(-1);
            }
            memberTradeRecordRepository.saveOrUpdate(tradeRecord);
            // 保存日志
            tradeOpLog(tradeRecord, String.format("券‘%s’[%s]撤销核销成功,撤销商户:%s",
                    verifyCoupon.getCouponName(),
                    verifyCoupon.getvCode(),
                    shopInfo == null ? "无" : shopInfo.ShopName));
        } catch (Exception ex) {
            throw new BizException(0, ex.toString());
        } finally {
            lock.unlock();
        }
        return true;
    }

    public Boolean checkForRefund(CheckForRefundRequest request) {
        var tradeRecord = memberTradeRecordRepository.getTradeRecord(request.getMallID(), request.getOrderNo());
        if (tradeRecord == null) {
            throw new BizException(0, "退款的pos订单无效");
        }
        // 订单是否可以直接退
        if (null != tradeRecord.getCanDirectRefund() && tradeRecord.getCanDirectRefund()) {
            return true;
        }
        // 赠送积分
        double bonus = tradeRecord.getBonus();
        List<String> sendCoupons = new ArrayList<>();
        // 满赠赠送的权益是否可以退还
        ResponseListModel<ResourceRecordUnitDto> imssend_res = imsSendClient.GetConsumeRecords(new GetConsumeRecordRequest(tradeRecord.getMallid(),
                tradeRecord.getUserId(), tradeRecord.getMcRefId(), tradeRecord.getTradeTime()));
        if (imssend_res.getCode() == 1 && imssend_res.getData() != null
                && imssend_res.getData().size() > 0) {
            for (ResourceRecordUnitDto resoure : imssend_res.getData()) {
                bonus += resoure.getBonus();
                if (resoure.getCoupons() != null && resoure.getCoupons().size() > 0) {
                    List<String> batchIds = resoure.getCoupons().stream().map(e -> e.getBatchID()).collect(Collectors.toList());
                    sendCoupons.addAll(batchIds);
                }
            }
        }
        if (bonus > 0) {
            // 积分校验
            var card_res = clientUser.getMallCard(new GetMallCardRequest(tradeRecord.getMallid(), tradeRecord.getUserId(), tradeRecord.getCardNo(), tradeRecord.getMobile(), true));
            if (card_res.getCode() != 1) {
                throw new BizException(card_res.getCode(), card_res.getMessage());
            }
            if (card_res.getData().getBonus() < bonus) {
                throw new BizException(0, "积分不足,无法退款");
            }
        }
        if (sendCoupons.size() > 0) {
            CheckCancelVerifiParam checkCancelVerifiParam = new CheckCancelVerifiParam();
            checkCancelVerifiParam.bussinessIDs = sendCoupons;
            checkCancelVerifiParam.mallID = tradeRecord.getMallid();
            checkCancelVerifiParam.uid = tradeRecord.getUserId();
            McBaseResponse<List<CheckCancelVerifiModel>> check_res = clientCoupon.CheckCancelVerifi(checkCancelVerifiParam);
            if (check_res.getCode() == 1 && check_res.getData() != null) {
                CheckCancelVerifiModel checkCancelVerifiModel = check_res.getData().stream().filter(e -> e.code != 1).findAny().orElse(null);
                if (checkCancelVerifiModel != null)
                    throw new BizException(0, "满赠赠送的券“已使用”，不可退款");
            }
        }
        return true;
    }


    public BizResult consumeBonusNotify(MQConsumeBonus request) {
        // 指定的商场需要处理
        if (!checkMallNeedRelatedConsume(request.MallID))
            return BizResultUtil.success();
        MemberTradeRecord tradeRecord = null;

        // 非叠加券也记录订单
        var tradeNo = request.TradeSerialNo;
        if (StringUtils.isBlank(tradeNo)) {
            tradeNo = request.TradeNo;
        }
        if (StringUtils.isBlank(tradeNo)) {
            return BizResultUtil.successMsg("订单号不存在");
        }
        String tradeRecordKey = RedisKeyHelper.getTradeRecordKey(request.MallID, tradeNo);
        RLock lock = redissonClient.getLock(tradeRecordKey);
        lock.lock();
        try {
            tradeRecord = memberTradeRecordRepository.getTradeRecord(request.MallID, tradeNo);
            if (tradeRecord == null) {
                tradeRecord = new MemberTradeRecord();
                tradeRecord.setUserId(request.UserID);
                tradeRecord.setMobile(request.Mobile);
                tradeRecord.setCardNo(request.CardNo);
                tradeRecord.setShopId(request.ShopID);
                tradeRecord.setShopCode(request.ShopCode);
                tradeRecord.setDevShopID("");
                tradeRecord.setOrderNo(tradeNo);
                tradeRecord.setPayAmount(request.Amount);
                tradeRecord.setTotalAmount(request.Amount);
                tradeRecord.setBonus(request.Bonus);
                tradeRecord.setTradeTime(request.TimeTradeTime());
                tradeRecord.setCoupons(Lists.newArrayList());
                var recordNo = autoIncrementedStringRepository.getNextCode("MTR", request.MallID, MemberTradeRecord.class.getName(),
                        "RecordNo", "00000000");
                tradeRecord.setRecordNo(recordNo);
                tradeRecord.setTradeStatus(1);
                tradeRecord.setCanDirectRefund(false);
                tradeRecord.setMcRefId(request.TradeID);
                tradeRecord.setUserName(request.UserName);
                tradeRecord.setShopName(request.ShopName);
                tradeRecord.setReason("");
                tradeRecord.setMallName(request.MallName);
                tradeRecord.setMallid(request.MallID);
                tradeRecord.setDel(false);
                tradeRecord.setConsBonusOrigin(request.ConsBonusOrigin);
                tradeRecord.setCreateTime(LocalDateTime.now());
                tradeRecord.setUpdateTime(LocalDateTime.now());
                memberTradeRecordRepository.saveEntity(tradeRecord);
            } else {
                if (tradeRecord.getUserId() != request.UserID) {
                    return BizResultUtil.fail("下单人与积分人不一致");
                }
                Map<String, Object> fields = new HashMap<>();
                fields.put("mcRefId", request.TradeID);
                fields.put("shopCode", request.ShopCode);
                fields.put("payAmount", request.Amount);
                fields.put("userName", request.UserName);
                fields.put("shopName", request.ShopName);
                fields.put("bonus", request.Bonus);
                fields.put("tradeStatus", 1);//交易完成
                fields.put("tradeTime", request.TimeTradeTime());
                fields.put("consBonusOrigin", request.ConsBonusOrigin);
                fields.put("UpdateTime", LocalDateTime.now());
                memberTradeRecordRepository.updateFieldsById(tradeRecord.getId(), fields);
            }
            // 记录日志
            tradeOpLog(tradeRecord, String.format("订单‘%s’消费积分成功，积分%s", tradeRecord.getOrderNo(), request.Bonus));
        } finally {
            lock.unlock();
        }
        return BizResultUtil.success();
    }

    public BizResult returnConsumeBonusNotify(MQReturnBonusHistoryBase request) {
        // 指定的商场需要处理
        if (!checkMallNeedRelatedConsume(request.MallID))
            return BizResultUtil.success();
        var tradeRecord = memberTradeRecordRepository.getTradeRecordByTradeId(request.MallID, request.TradeID);
        if (tradeRecord == null) {
            return BizResultUtil.fail("pos订单无效");
        }
        if (tradeRecord.getUserId() != request.UID) {
            return BizResultUtil.fail("下单人与退积分人不一致");
        }
        Map<String, Object> fields = new HashMap<>();
        fields.put("bonus", request.RealBonus);
        fields.put("tradeStatus", 2);//已退款
        fields.put("UpdateTime", LocalDateTime.now());
        memberTradeRecordRepository.updateFieldsById(tradeRecord.getId(), fields);
        tradeOpLog(tradeRecord, String.format("订单‘%s’退货退积分成功，积分%s", tradeRecord.getOrderNo(), request.RealBonus));
        return BizResultUtil.success();
    }


    private boolean checkMallNeedRelatedConsume(long mallId) {
        var mallNeedRelatedConsume = getExtConfig(mallId, "MallNeedRelatedConsume");
        return mallNeedRelatedConsume!=null;
    }

    //region 积分变动、发券、核销券、撤销核销券、券过期、券作废数据同步SAP
    @Resource
    private BaseRepository<SNTuanCoupon> SNTuanCouponRepository;

    private boolean checkDataToSap(Long mallid) {
        var checkDataToSap = getExtConfig(mallid, "checkDataToSap");
        return checkDataToSap != null;
    }

    /**
     * 获取商户外部编号（按 ShopID 查询第三方商户编号）。
     * DevID 默认 1440；若商场扩展配置 ThirdShopDevID 有值则取该值。
     * 查询失败或未配置外部编号时返回 null。
     *
     * @param mallId 商场ID
     * @param shopId 商户ID
     * @return 商户外部编号
     */
    private String getShopThirdCode(Long mallId, Long shopId) {
        if (mallId == null || shopId == null || shopId <= 0) {
            return null;
        }
        // DevID 默认1440，ThirdShopDevID 配置有值则用配置值
        long devId = getExtConfig(mallId, "ThirdShopDevID", x -> StringUtils.isBlank(x) ? 1440L : Long.parseLong(x));
        GetThirdCodeByShopIDParam param = new GetThirdCodeByShopIDParam();
        param.MallID = mallId;
        param.ShopID = shopId;
        param.DevID = devId;
        param.ThirdType = 1;
        McBaseResponse<List<GetThirdCodeRes>> thirdShopResponse = openServiceClient.GetThirdCodeByShopID(param);
        if (thirdShopResponse == null || thirdShopResponse.getCode() != 1 || CollectionUtil.isEmpty(thirdShopResponse.getData())) {
            return null;
        }
        return thirdShopResponse.getData().get(0).ShopCode;
    }

    /**
     * 积分变动、消费积分处理
     *
     * @param request
     * @return
     */
    public Boolean MQBonusChange(MQBonusChangeModel request) {
        if (!checkDataToSap(request.MallID)) {
            return false;
        }
        Map<String, Object> map = new HashMap<>();
        // 公司代码
        String companyCode = getExtConfig(request.MallID, "SN_Company_Code", x -> x == null ? "G003" : x);
        // 广场编号
        String plazaCode = getExtConfig(request.MallID, "SN_Plaza_Code", x -> x == null ? "E001" : x);
        map.put("BUKRS", companyCode);
        map.put("SUPPLIER_TYPE", "209000000020");
        map.put("ECO_TYPE", "140000000040");
        map.put("STORE",plazaCode);
        map.put("UNITY_ORDER_NUM", request.EventID);
        map.put("ORDER_TYPE", "GPOS05");
        map.put("ORDER_TYPE_DESC", "手工增减积分");
        map.put("BATCH_AMT", request.GetBonus);
        map.put("EVENT_DATE", DateTimeUtil.getLocalDateTimeToStr(request.TimeCreateTime(), "yyyyMMdd"));
        map.put("EVENT_TIME", DateTimeUtil.getLocalDateTimeToStr(request.TimeCreateTime(), "HHmmss"));
        map.put("EVENT_TYPE", request.GetBonus > 0 ? "151000000010" : "151000000020");
        map.put("ZTRANSDATE", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), "yyyyMMddHHmmss"));
        // case 1025:// 积分抵扣消费
        Long shopID = 0L;
        switch (request.BonusAction) {
            case 1:
            case 1025:// 积分抵扣消费
                var consumeData = consumeClient.GetConsumeByTradeID(new GetConsumeByTradeIDRequest(request.MallID, request.RefID)).getValidateData();
                if(consumeData.ConsBonusOrigin!=null)
                {
                    //其中拍照积分、无感积分传2 pos消费积分传1
                    if(consumeData.ConsBonusOrigin == 3
                            ||consumeData.ConsBonusOrigin ==4
                            ||consumeData.ConsBonusOrigin ==15
                            ||consumeData.ConsBonusOrigin == 10
                            ||consumeData.ConsBonusOrigin == 11
                            ||consumeData.ConsBonusOrigin == 14
                            ||consumeData.ConsBonusOrigin == 16
                            ||consumeData.ConsBonusOrigin == 17
                    ){
                        map.put("BONUS_TYPE", 2);
                    }
                    else if(consumeData.ConsBonusOrigin ==5){
                        map.put("BONUS_TYPE", 1);
                    }
                    shopID = consumeData.ShopID;
                }
                if (request.BonusAction == 1
                        && Optional.ofNullable(consumeData.ID).orElse(0L)==0) {
                    throw new BizException(0, "第三方接口超时");
                }
                if((shopID == null || shopID <=0) && Optional.ofNullable(request.ShopID).orElse(0L)>0){
                    shopID = request.ShopID;
                }
                map.put("ORDER_NUM", consumeData.TradeSerialNo);
                map.put("ORDER_TYPE", "GPOS01");
                map.put("ORDER_TYPE_DESC", "广场销售订单");
                map.put("ORDER_AMT", consumeData.Amount);
                // CMMDTY_CODE 使用商户外部编号（按消费单商户ID查询），取不到时回退商户编号
                String consumeThirdCode = getShopThirdCode(request.MallID, shopID);
                map.put("CMMDTY_CODE", consumeThirdCode != null ? consumeThirdCode : consumeData.ShopCode);
                break;
            case 2101:
                map.put("ORDER_TYPE", "RETURN_ORDER");
                map.put("ORDER_TYPE_DESC", "退货单");
// map.put("REFERENCE_NUM","");
                map.put("EVENT_TYPE", "151000000060");
                return false;
            default:
                break;
        }
        var res = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.MallID);
            setMethod("SyncPointDetail");
            setArgs(new ArrayList<>() {{
                add(JsonUtil.obj2String(map));
            }});
        }});
        return res.success();
    }

    /**
     * 退货退积分处理
     *
     * @param request
     * @return
     */
    public Boolean returnConsumeBonusSyncSap(MQReturnBonusHistoryBase request) {
        if (!checkDataToSap(request.MallID)) {
            return false;
        }
        Map<String, Object> map = new HashMap<>();
        // 公司代码
        String companyCode = getExtConfig(request.MallID, "SN_Company_Code", x -> x == null ? "G003" : x);
        map.put("BUKRS", companyCode);
        map.put("SUPPLIER_TYPE", "209000000020");
        map.put("ECO_TYPE", "140000000040");
        // 广场编号
        String plazaCode = getExtConfig(request.MallID, "SN_Plaza_Code", x -> x == null ? "E001" : x);
        map.put("STORE", plazaCode);
        map.put("UNITY_ORDER_NUM", String.format("%d_%d", request.MallID, request.ID));
        map.put("BATCH_AMT", request.RealBonus);
        map.put("EVENT_DATE", DateTimeUtil.getLocalDateTimeToStr(request.TimeCreateTime(), "yyyyMMdd"));
        map.put("EVENT_TIME", DateTimeUtil.getLocalDateTimeToStr(request.TimeCreateTime(), "HHmmss"));
        map.put("ORDER_NUM", request.ID);
        map.put("ORDER_AMT", request.ReturnAmount);
        // CMMDTY_CODE 使用商户外部编号（按退货单商户ID查询），取不到时回退商户编号
        String returnThirdCode = getShopThirdCode(request.MallID, request.ShopID);
        map.put("CMMDTY_CODE", returnThirdCode != null ? returnThirdCode : request.ShopCode);
        map.put("ZTRANSDATE", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), "yyyyMMddHHmmss"));

        map.put("ORDER_TYPE", "RETURN_ORDER");
        map.put("ORDER_TYPE_DESC", "退货单");
        map.put("REFERENCE_NUM", request.TradeSerialNo);
        map.put("EVENT_TYPE", "151000000060");

        if(StringUtils.isNotBlank(request.TradeID))
        {
            var tradeRecord = memberTradeRecordRepository.getTradeRecordByTradeId(request.MallID, request.TradeID);
            if(tradeRecord!=null && tradeRecord.getConsBonusOrigin()!=null)
            {
                if(tradeRecord.getConsBonusOrigin() == 3 || tradeRecord.getConsBonusOrigin() ==4
                        ||tradeRecord.getConsBonusOrigin() ==15
                        ||tradeRecord.getConsBonusOrigin() == 10
                        ||tradeRecord.getConsBonusOrigin() == 11
                        ||tradeRecord.getConsBonusOrigin() == 14||tradeRecord.getConsBonusOrigin() == 16||tradeRecord.getConsBonusOrigin() == 17
                ){
                    map.put("BONUS_TYPE", 2);
                }
                else if(tradeRecord.getConsBonusOrigin() ==5){
                    map.put("BONUS_TYPE", 1);
                }
            }
        }



        var res = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.MallID);
            setMethod("SyncPointDetail");
            setArgs(new ArrayList<>() {{
                add(JsonUtil.obj2String(map));
            }});
        }});
        return res.success();
    }

    /**
     * 发券事件(团购购买)
     *
     * @return
     */
    public Boolean sendCoupon(MQSendCouponRequest request) {
        if (!checkDataToSap(request.MallID)) {
            return false;
        }
        if (request.Type == 1) {
            var entity = SNTuanCoupon.CreateEntity(SNTuanCoupon.class);
            entity.setMallid(request.MallID);
            entity.setvCode(request.VCode);
            entity.setTuanId(null);
            entity.setBegin(null);
            entity.setEnd(null);
            var order = new TuanBaseResponse<QueryOrderResponse>();
            var tuanRes = new BaseResponse<TuanListResult>();
            var orderDtail = clientTuan.QueryOrderDetail(new QueryOrderDetailRequest() {{
                setUserId(request.UserID);
                setMallId(request.MallID);
                setOrderItemId(request.BussinessID);
            }});
            if (orderDtail.success() && orderDtail.getData() != null
                    && orderDtail.getData().Order!=null
                    && StringUtils.isNotBlank(orderDtail.getData().Order.Id)) {
                order = clientTuan.QueryOrder(new QueryOrderRequest() {{
                    setMallId(request.MallID);
                    setUserId(request.UserID);
                    setOrderId(orderDtail.getValidateData().Order.Id);
                }});
                if (order.success()) {
                    entity.setTuanId(order.getData().getTuanId());
                    TuanBaseResponse<QueryOrderResponse> finalOrder = order;
                    tuanRes = clientTuan.GetTuanListByIds(new GetTuanListByIdsRequest(new ArrayList<>() {{
                        add(finalOrder.getValidateData().getTuanId());
                    }}));
                    if (tuanRes.success() && tuanRes.getData() != null) {
                        entity.setBegin(tuanRes.getValidateData().Tuans.stream().filter(x -> Objects.equals(x.ID, finalOrder.getData().getTuanId())).findFirst().get().BeginTime);
                        entity.setEnd(tuanRes.getValidateData().Tuans.stream().filter(x -> Objects.equals(x.ID, finalOrder.getData().getTuanId())).findFirst().get().EndTime);
                    }
                }
            }
            SNTuanCouponRepository.saveEntity(entity);
            if (request.ChannelEnumValue == 7) {
                return SyncCouponOrder(order.getValidateData(), orderDtail.getValidateData().Order, request.VCode, request.BussinessID, request, null, null);
            }
        }
        return false;
    }

    /**
     * 券过期事件(团购过期自动退)
     *
     * @return
     */
    public Boolean CouponExpireNotify(CouponExpireNotifyRequest request) {
        if (!checkDataToSap(request.getMallID())) {
            return false;
        }
        QuerySingleCouponParam querySingleCouponParam = new QuerySingleCouponParam();
        querySingleCouponParam.setCardVoucherInfoID(0L);
        querySingleCouponParam.setVCode(request.getvCode());
        querySingleCouponParam.setMallID(request.getMallID());
        querySingleCouponParam.setShopID(0L);
        McBaseResponse<QuerySingleCouponModel> userCoupon_res = clientCoupon.querySingleCouponBasicMessage(querySingleCouponParam);
        if (request.getChannelEnumValue() == 7 && userCoupon_res.getValidateData().Type == 1) {
            var orderDtail = clientTuan.QueryOrderDetail(new QueryOrderDetailRequest() {{
                setUserId(request.getUserID());
                setMallId(request.getMallID());
                setOrderItemId(request.getBussinessID());
            }});
            var order = clientTuan.QueryOrder(new QueryOrderRequest() {{
                setMallId(request.getMallID());
                setUserId(request.getUserID());
                setOrderId(orderDtail.getData().Order.Id);
            }});

            var tuanRefundCoupon_Ex = tuanRefundCouponRepository.getSyncRefundCoupon(request.getUserID(), request.getBussinessID(), request.getvCode());
            if (tuanRefundCoupon_Ex != null && tuanRefundCoupon_Ex.getSync()) {
                return true;
            }
            if (StringUtils.isBlank(orderDtail.getValidateData().Order.RefundOrderId)) {
                TuanRefundCoupon tuanRefundCoupon = new TuanRefundCoupon();
                tuanRefundCoupon.setUserId(request.getUserID());
                tuanRefundCoupon.setBussinessID(request.getBussinessID());
                tuanRefundCoupon.setvCode(request.getvCode());
                tuanRefundCoupon.setExpiredTime(LocalDateTime.now().plusDays(7));
                tuanRefundCoupon.setSync(false);
                tuanRefundCoupon.setMallid(request.getMallID());
                tuanRefundCoupon.setDel(false);
                tuanRefundCoupon.setCreateTime(LocalDateTime.now());
                tuanRefundCoupon.setUpdateTime(LocalDateTime.now());
                tuanRefundCoupon.setIsDel(false);
                tuanRefundCouponRepository.saveOrUpdate(tuanRefundCoupon);
                return true;
            }
            request.setBussinessID(orderDtail.getValidateData().Order.RefundOrderId);
            return SyncCouponOrder(order.getValidateData(), orderDtail.getValidateData().Order, request.getvCode(), request.getBussinessID(), null, request, null);
        }
        return false;
    }

    /**
     * 团购券过期自动退主动推送
     *
     * @return
     */
    public Boolean TimerSyncRefundOrder() {
        List<TuanRefundCoupon> unSyncCoupons = tuanRefundCouponRepository.getUnSyncCoupons(LocalDateTime.now());
        for (TuanRefundCoupon syncCoupon : unSyncCoupons) {
            var orderDtail = clientTuan.QueryOrderDetail(new QueryOrderDetailRequest() {{
                setUserId(syncCoupon.getUserId());
                setMallId(syncCoupon.getMallid());
                setOrderItemId(syncCoupon.getBussinessID());
            }});
            var order = clientTuan.QueryOrder(new QueryOrderRequest() {{
                setMallId(syncCoupon.getMallid());
                setUserId(syncCoupon.getUserId());
                setOrderId(orderDtail.getData().Order.Id);
            }});
            if (StringUtils.isBlank(orderDtail.getValidateData().Order.RefundOrderId)) {
                syncCoupon.setSync(false);
                tuanRefundCouponRepository.saveOrUpdate(syncCoupon);
                continue;
            }

            var ret = SyncCouponOrder(order.getValidateData(),
                    orderDtail.getValidateData().Order,
                    syncCoupon.getvCode(), orderDtail.getValidateData().Order.RefundOrderId,
                    null, null, null);
            if (ret)
            {
                syncCoupon.setSync(true);
                tuanRefundCouponRepository.saveOrUpdate(syncCoupon);
            }
        }
        return false;
    }

    /**
     * 券作废(团购退订单)
     *
     * @return
     */
    public Boolean UseStatusInvalid(MQCouponInvalidNotifyModelRequest request) {
        if (!checkDataToSap(request.MallID)) {
            return false;
        }
        QuerySingleCouponParam querySingleCouponParam = new QuerySingleCouponParam();
        querySingleCouponParam.setCardVoucherInfoID(0L);
        querySingleCouponParam.setVCode(request.VCode);
        querySingleCouponParam.setMallID(request.MallID);
        querySingleCouponParam.setShopID(0L);
        McBaseResponse<QuerySingleCouponModel> userCoupon_res = clientCoupon.querySingleCouponBasicMessage(querySingleCouponParam);
        if (request.ChannelEnumValue == 7 && userCoupon_res.getValidateData().Type == 1) {
            var orderDtail = clientTuan.QueryOrderDetail(new QueryOrderDetailRequest() {{
                setUserId(request.UserID);
                setMallId(request.MallID);
                setOrderItemId(request.BussinessID);
            }});
            var order = clientTuan.QueryOrder(new QueryOrderRequest() {{
                setMallId(request.MallID);
                setUserId(request.UserID);
                setOrderId(orderDtail.getData().Order.Id);
            }});
            // 修改待同步标记
            var tuanRefundCoupon = tuanRefundCouponRepository.getSyncRefundCoupon(request.UserID, request.BussinessID, request.VCode);
            if (tuanRefundCoupon != null) {
                tuanRefundCoupon.setSync(StringUtils.isNotBlank(orderDtail.getValidateData().Order.RefundOrderId));
                tuanRefundCouponRepository.saveOrUpdate(tuanRefundCoupon);
            } else if (StringUtils.isBlank(orderDtail.getValidateData().Order.RefundOrderId)) {
                tuanRefundCoupon = new TuanRefundCoupon();
                tuanRefundCoupon.setUserId(request.UserID);
                tuanRefundCoupon.setBussinessID(request.BussinessID);
                tuanRefundCoupon.setvCode(request.VCode);
                tuanRefundCoupon.setExpiredTime(LocalDateTime.now().plusDays(7));
                tuanRefundCoupon.setSync(false);
                tuanRefundCoupon.setMallid(request.MallID);
                tuanRefundCoupon.setDel(false);
                tuanRefundCoupon.setCreateTime(LocalDateTime.now());
                tuanRefundCoupon.setUpdateTime(LocalDateTime.now());
                tuanRefundCoupon.setIsDel(false);
                tuanRefundCouponRepository.saveOrUpdate(tuanRefundCoupon);
                return true;
            }
            request.BussinessID = orderDtail.getValidateData().Order.RefundOrderId;
            return SyncCouponOrder(order.getValidateData(), orderDtail.getValidateData().Order, request.VCode, request.BussinessID, null, null, request);

        }
        return false;
    }

    private boolean SyncCouponOrder(QueryOrderResponse order, OrderDetail orderDetail,
                                    String vcode, String OrderItemId,
                                    MQSendCouponRequest sendCouponRequest,
                                    CouponExpireNotifyRequest expireNotifyRequest,
                                    MQCouponInvalidNotifyModelRequest invalidNotifyModelRequest) {
        Map<String, Object> map = new HashMap<>();
        map.put("ZSPID", order.getOrderId());//	ID	string	20	Y	Y	订单ID（团购订单编号）
        map.put("ZSELN", order.getOrderId());//	销售订单号	string	20	Y	Y	' '团购子订单编号
        // 退款的时间去当前时间
        String zseld = DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.ofEpochSecond(orderDetail.CreateTimestamp, 0, ZoneOffset.UTC), "yyyyMMdd");
        if(StringUtils.isNotEmpty(orderDetail.RefundOrderId)){
            zseld = DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), "yyyyMMdd");
        }
        map.put("ZSELD", zseld);//	订单创建时间	string	8	Y	Y	'00000000'
        map.put("ZPAYD", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.ofEpochSecond(orderDetail.PayTimestamp, 0, ZoneOffset.UTC), "yyyyMMdd"));//	订单支付完成时间	string	8	Y	Y	'00000000'
        // 公司代码
        String companyCode = getExtConfig(order.getMallId(), "SN_Company_Code", x -> x == null ? "G003" : x);
        // 广场编号
        String plazaCode = getExtConfig(order.getMallId(), "SN_Plaza_Code", x -> x == null ? "E001" : x);
        map.put("BUKRS", companyCode);//	公司代码	string	4	Y	Y	G003
        map.put("ZSHOP", plazaCode);//	广场编码	string	10	Y	Y	E001
        map.put("ZSCID", "01");//	场景编码	string	10	Y	Y	固定传01
        map.put("ZHDID", order.getTuanId());//	活动ID	string	30	Y	Y	' '团购id
        map.put("ZSELP", "01");//	订单类型	string	10	Y	Y	01：升值券（代金券）02：券包
        map.put("ZSELL", "50");//	销售渠道	string	10	Y	Y	固定传50
        map.put("ZSELE", orderDetail.TotalPrice);//	销售金额	string	15.2	Y	Y	单位元，小数点后2位
//        map.put("ZDISE", "");//	优惠金额	string	15.2	Y	Y	0 传空
        map.put("ZSEAR", orderDetail.TotalPrice);//	应收款金额	string	15.2	Y	Y	0 销售金额
        map.put("ZSESR", orderDetail.PayCash);//	实收款金额	string	15.2	Y	Y	0 实付金额
        map.put("ZMEMN", orderDetail.UserMobile);//	会员编号	string	20	Y	Y	传手机号
//        map.put("ZDIST", "");//	优惠类型	string	20	　	Y	留空
//        map.put("ZRULE", "");//	备注	string	100	　	Y	留空
        map.put("ZREVD", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), "yyyyMMdd"));//	传输日期	string	8	Y	Y	'00000000'（当前时间）
        map.put("ZREVT", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), "HHmmss"));//	传输时间	string	6	Y	Y	'000000'（当前时间）

        List<Map<String, Object>> itemsList = new ArrayList<>();
        var itemMap = new HashMap<String, Object>();
        itemMap.put("ZSPID", vcode);//	ID	string	20	Y	Y	该订单售卖的代金券号（Vcode）
        itemMap.put("ZSELN", order.getOrderId());//	销售订单号	string	20	Y	Y	' '团购子订单编号
        itemMap.put("ZSELP", "01");//	销售订单项目号	string	22	Y	Y	01,02,03顺序增长
        itemMap.put("ZSELD", zseld);//	订单创建时间	string	8	Y	Y	'00000000'
        itemMap.put("ZPAYD", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.ofEpochSecond(orderDetail.PayTimestamp, 0, ZoneOffset.UTC), "yyyyMMdd"));//	订单支付完成时间	string	8	Y	Y	'00000000'
        itemMap.put("BUKRS", companyCode);//	公司代码	string	4	Y	Y	G003
        itemMap.put("ZSHOP", plazaCode);//	广场编码	string	10	Y	Y	E001
        itemMap.put("ZSQNO", "01");//	顺序号	string	5	Y	Y	01,02,03顺序增长
//        itemMap.put("MATNR", "");//	商品号	string	18	Y	Y	留空
        itemMap.put("MTART", "11");//	商品类型	string	4	Y	Y	11
        itemMap.put("SATNR", vcode);//	商品索引码	string	18	Y	Y	该订单售卖的代金券号 （Vcode）
//        itemMap.put("ZSTOR", "");//	店铺编码	string	20	　	Y	留空
        itemMap.put("ZICES", "0");//	进项税	string	15.2	　	Y	0
        itemMap.put("ZOCES", "0");//	销项税	string	15.2	　	Y	0
        itemMap.put("ZCTAX", "0");//	消费税	string	15.2	　	Y	0
        itemMap.put("ZXSSL", "1");//	销售数量	string	15.2	Y	Y	0 传1

        GetCouponByVCodeParam getCouponByVCodeParam = new GetCouponByVCodeParam();
        getCouponByVCodeParam.MallID = order.getMallId();
        getCouponByVCodeParam.VCode = vcode;
        McBaseResponse<CouponByIDOrVCodeModel> coupon_res = clientCoupon.GetCouponByVCode(getCouponByVCodeParam);
        if (coupon_res.getCode() != 1 && coupon_res.getData() !=null)
            throw new BizException(coupon_res.getCode(), coupon_res.getMessage());
        CouponByIDOrVCodeModel couponDetail = coupon_res.getData();


        // 代金券模版中券面额
        itemMap.put("ZREPR", Optional.ofNullable(couponDetail.ReduceMoney).orElse(0.0));
        //itemMap.put("ZREPR", orderDetail.TotalPrice);//	零售价	string	15.2	Y	Y	单笔订单的支付金额平均分到发的券上,如果除不尽，保留尾差加到最后一个行明细上,单位元小数点后保留两位    例：订单付款1元发了三张券    平均值 1/3=0.33元 尾差0.01元     券1分摊金额=0.33元    券1分摊金额=0.33元     券3分摊金额=0.33+0.01(尾差)=0.34元（成本价）
        // 代金券模版中成本金额
        itemMap.put("ZSEPR", couponDetail.SingleCosts);
        //itemMap.put("ZSEPR", orderDetail.TotalPrice);//	销售价	string	15.2	Y	Y	成本价
//        itemMap.put("ZDISE", "");//	优惠金额	string	15.2	Y	Y	0 传空
        // 代金券模版中成本金额
        itemMap.put("ZSELE", couponDetail.SingleCosts);
        //itemMap.put("ZSELE", orderDetail.TotalPrice);//	销售金额	string	15.2	Y	Y	销售额=零售价*销售数量成本价

        itemMap.put("ZREVD", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), "yyyyMMdd"));//	传输日期	string	8	Y	Y	'00000000'
        itemMap.put("ZREVT", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), "HHmmss"));//	传输时间	string	6	Y	Y	'000000'

        List<Map<String, Object>> paymentsList = new ArrayList<>();
        var paymentMap = new HashMap<String, Object>();
        paymentMap.put("ZSPID", order.getOrderId());//	ID	string	20	Y	Y	订单支付行记录ID （团购订单单号）
        paymentMap.put("ZSELN", order.getOrderId());//	销售订单号	string	20	Y	Y	' '（团购订单单号）
        paymentMap.put("ZSELP", "01");//	销售订单行项目号	string	22	Y	Y	01,02,03顺序增长
        paymentMap.put("ZSELD", zseld);//	订单创建时间	string	8	Y	Y	'00000000'
        paymentMap.put("ZPAYD", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.ofEpochSecond(orderDetail.PayTimestamp, 0, ZoneOffset.UTC), "yyyyMMdd"));//	订单支付完成时间	string	8	Y	Y	'00000000'
        paymentMap.put("BUKRS", companyCode);//	公司代码	string	4	Y	Y	G003
        paymentMap.put("ZSHOP", plazaCode);//	广场编码	string	10	Y	Y	E001
        paymentMap.put("ZSQNO", "01");//	顺序号	string	5	Y	Y	01,02,03顺序增长
        paymentMap.put("ZPAYE", orderDetail.PayCash);//	支付金额	string	15.2	Y	Y	单位元，小数点后2位（实付金额）
//        paymentMap.put("ZBAKT", "");//	银行卡类型	string	10	　	Y	留空
//        paymentMap.put("ZPAYI", "");//	支付信息	string	50	　	Y	留空
        paymentMap.put("ZREVD", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), "yyyyMMdd"));//	传输日期	string	8	Y	Y	'00000000'
        paymentMap.put("ZREVT", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), "HHmmss"));//	传输时间	string	6	Y	Y	'000000'
        String ZPAYM = "";
        String ZPAYT = "";
        switch (orderDetail.PayChannel) {
            case 21:
            case 89:
            case 10:
            case 88:
            case 2:
            case 20:
                ZPAYM = "支付宝";
                ZPAYT = "30";
                break;
            case 8:
            case 9:
            case 23:
            case 25:
                ZPAYM = "微信";
                ZPAYT = "41";
                break;
        }
        paymentMap.put("ZPAYM", ZPAYM);//	支付方式名称	string	20	Y	Y	30:支付宝 41：微信 23：积分 22：优惠券
        paymentMap.put("ZPAYT", ZPAYT);//	支付方式类型	string	10	Y	Y	30:支付宝 41：微信 23：积分 22：优惠券
        if (sendCouponRequest != null) {
            map.put("ZSTAT", "03");//	状态	string	10	Y	Y	03：支付完成(已发券) 53：已退款
            map.put("ZSELT", "0");//	销售类型	string	2	Y	Y	0：买券 1：退款
            map.put("ZSELG", "0");//	销售标识	string	2	Y	Y	0：买券 1：退款
            itemMap.put("ZSELT", "0");//	销售类型	string	2	Y	Y	0：买券 1：退款
        } else {
            map.put("ZSTAT", "53");//	状态	string	10	Y	Y	03：支付完成(已发券) 53：已退款
            map.put("ZSELT", "1");//	销售类型	string	2	Y	Y	0：买券 1：退款
            map.put("ZSELG", "1");//	销售标识	string	2	Y	Y	0：买券 1：退款
            itemMap.put("ZSELT", "1");//	销售类型	string	2	Y	Y	0：买券 1：退款
        }
        itemsList.add(itemMap);
        paymentsList.add(paymentMap);
        map.put("itemsList", itemsList);
        map.put("paymentsList", paymentsList);
        var res = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(order.getMallId());
            setMethod("SyncCouponOrder");
            setArgs(new ArrayList<>() {{
                add(JsonUtil.obj2String(map));
            }});
        }});
        return res.success();
    }

    /**
     * 团购券核销
     *
     * @return
     */
    public Boolean UseCoupon(MQUseCouponRequest request) {
        if (!checkDataToSap(request.MallID)) {
            return false;
        }
        if (request.Type == 1) {
            var snCoupon = SNTuanCouponRepository.queryOne(Criteria.where("MallID").is(request.MallID).and("VCode").is(request.VCode));
            var memberTradeRecord = memberTradeRecordRepository.queryOne(Criteria.where("coupons.vCode").is(request.VCode).and("MallID").is(request.MallID));
            var orderItemId = "";
            if(memberTradeRecord != null){
                orderItemId = memberTradeRecord.getOrderNo();
            }
            if(StringUtils.isBlank(orderItemId)){
                orderItemId = (String)redisTemplate.get("Suning:"+request.MallID+":"+request.VCode);
            }

            if (snCoupon == null) {
                snCoupon = SNTuanCoupon.CreateEntity(SNTuanCoupon.class);
            } else {
                snCoupon = snCoupon.CreateEntity();
            }
            snCoupon.setOrderItemId(orderItemId);
            snCoupon.setMallid(request.MallID);
            snCoupon.setvCode(request.VCode);
            snCoupon.setShopId(request.OperatorShopID);
            SNTuanCouponRepository.saveEntity(snCoupon);

            var couponDetail = clientCoupon.GetRuleListByIDs(new GetRuleListByIDRequest() {{
                RuleIDs = new ArrayList<>() {{
                    add(request.CVRID);
                }};
            }});
            if (!couponDetail.getValidateData().isEmpty()) {
                ResponseModel<ShopInfoModel> shopData = new ResponseModel<>();
                if (request.OperatorShopID != 0) {
                    shopData = mallClient.GetShopInfo(new GetShopInfoRequest(request.MallID, request.OperatorShopID));
                }
                var CouponByIDOrVCodeModelData = clientCoupon.GetCouponByVCode(new GetCouponByVCodeParam() {{
                    MallID = request.MallID;
                    VCode = request.VCode;
                }});
                return SyncCouponInfo(request.VCode, couponDetail.getValidateData().get(0), true, CouponByIDOrVCodeModelData.getValidateData());

            } else {
                throw new BizException(couponDetail.getCode(), couponDetail.getMessage());
            }
        }
        return false;

    }


    /**
     * 团购券核销
     *
     * @return
     */
    public Boolean UseCouponTempSync(UseCouponTempSyncRequest request) {
        var snCoupon = SNTuanCouponRepository.queryOne(Criteria.where("MallID").is(request.getMallId())
                .and("VCode").is(request.getCouponCode()));
        if (snCoupon != null) {
            if(snCoupon.getTuanId()!=null && snCoupon.getTuanId()>0)
            {
                long tuanId = snCoupon.getTuanId();
                snCoupon = snCoupon.CreateEntity();
                var tuanRes = clientTuan.GetTuanListByIds(new GetTuanListByIdsRequest(new ArrayList<>() {{
                    add(tuanId);
                }}));
                if (tuanRes.success() && tuanRes.getData() != null) {
                    snCoupon.setBegin(tuanRes.getValidateData().Tuans.stream().filter(x -> Objects.equals(x.ID,
                            tuanId)).findFirst().get().BeginTime);
                    snCoupon.setEnd(tuanRes.getValidateData().Tuans.stream().filter(x -> Objects.equals(x.ID,
                            tuanId)).findFirst().get().EndTime);
                    snCoupon.setUpdateTime(LocalDateTime.now());
                    // 更新时间
                    SNTuanCouponRepository.updateById(snCoupon);
                }
            }

            // 查询券详情
            var CouponByIDOrVCodeModelData = clientCoupon.GetCouponByVCode(new GetCouponByVCodeParam() {{
                MallID = request.getMallId();
                VCode = request.getCouponCode();
            }});

            if (CouponByIDOrVCodeModelData.getCode() == 1 && CouponByIDOrVCodeModelData.getData()!=null) {

                if(CouponByIDOrVCodeModelData.getData().UseState != 1){
                    throw new BizException("该券非核销状态");
                }

                McBaseResponse<GetCouponListByRuleModel> getCouponListByRuleNo = clientCoupon.GetCouponListByRuleNo(new GetCouponListByRuleParam() {{
                    setMallID(request.getMallId());
                    setRuleNo(CouponByIDOrVCodeModelData.getData().CouponRuleNo);
                    setRuleID(0);
                    setPageID(0);
                    setPageSize(1);
                }});
                if(getCouponListByRuleNo.getCode()!=1 || getCouponListByRuleNo.getData() == null || CollectionUtil.isEmpty(getCouponListByRuleNo.getData().CouponList))
                    throw new BizException("无有效券");
                GetRuleListByIDReponse getRuleListByIDReponse = getCouponListByRuleNo.getData().CouponList.stream()
                        .findFirst().get();
                var couponDetail = clientCoupon.GetRuleListByIDs(new GetRuleListByIDRequest() {{
                    RuleIDs = new ArrayList<>() {{
                        add(getRuleListByIDReponse.RuleID);
                    }};
                }});

                return SyncCouponInfo(request.getCouponCode(),
                        couponDetail.getValidateData().get(0), true,
                        CouponByIDOrVCodeModelData.getValidateData());

            } else {
                throw new BizException(CouponByIDOrVCodeModelData.getCode(), CouponByIDOrVCodeModelData.getMessage());
            }
        }
        throw new BizException("未查询到团购单据");
    }


    /**
     * 团购券撤销核销
     *
     * @return
     */
    public Boolean cancelVerifyCouponToSap(MQUseCancelNotifyRequest request) {
        if (!checkDataToSap(request.getMallId())) {
            return false;
        }
        QuerySingleCouponParam querySingleCouponParam = new QuerySingleCouponParam();
        querySingleCouponParam.setCardVoucherInfoID(0L);
        querySingleCouponParam.setVCode(request.getvCode());
        querySingleCouponParam.setMallID(request.getMallId());
        querySingleCouponParam.setShopID(0L);
        McBaseResponse<QuerySingleCouponModel> userCoupon_res = clientCoupon.querySingleCouponBasicMessage(querySingleCouponParam);
        if (userCoupon_res.getValidateData().Type == 1) {
            var couponDetail = clientCoupon.GetRuleListByIDs(new GetRuleListByIDRequest() {{
                RuleIDs = new ArrayList<>() {{
                    add(request.getCvrId());
                }};
            }});
            var CouponByIDOrVCodeModelData = clientCoupon.GetCouponByVCode(new GetCouponByVCodeParam() {{
                MallID = request.getMallId();
                VCode = request.getvCode();
            }});
            return SyncCouponInfo(request.getvCode(), couponDetail.getValidateData().get(0), false, CouponByIDOrVCodeModelData.getValidateData());
        }
        return false;
    }

    private boolean SyncCouponInfo(String Vcode, GetRuleListByIDReponse couponDetail, boolean isUse, CouponByIDOrVCodeModel couponByIDOrVCodeModel) {
        String config_DevID = getExtConfig(couponDetail.MallID, "SN_Shop_DevID", x -> x == null ? "1440" : x);

        // 查主库
        var snTuanCOupon = SNTuanCouponRepository
                .queryOneByPrimary(Criteria.where("MallID").is(couponDetail.MallID).and("VCode").is(Vcode));
        if (snTuanCOupon == null) {
            throw new BizException(0, "未找到发券数据");
        }
        String ThirdPartyCode = "";
        if (snTuanCOupon.getShopId() != null) {
            var ThirdPartyShopCode = openServiceClient.GetListExist(new GetListExistRequest() {{
                MallID = couponDetail.MallID;
                DevID = config_DevID;
                ShopID = snTuanCOupon.getShopId();
            }});
            if (ThirdPartyShopCode.getValidateData().isEmpty()) {
                throw new BizException(0, "未找到第三方商户id");
            }
            ThirdPartyCode = ThirdPartyShopCode.getValidateData().get(0).ThirdPartyCode;
        }

        // 广场ID
        String plazaId = getExtConfig(couponDetail.MallID, "SN_Plaza_ID", x -> x == null ? "E001" : x);

        Map<String, Object> map = new HashMap<>();
        map.put("id", Vcode);//	唯一ID	string	bigint(20)	Y	Y	唯一确定券每一次核销/撤销核销的ID（Vcode）
        map.put("couponId", Vcode);//	券编号	string	bigint(20)	Y	Y	　Vcode
        map.put("plazaId", plazaId);//	广场ID	string	varchar(10)	Y	Y	G003
        map.put("orderNo", snTuanCOupon.getOrderItemId());//	订单号	string	varchar(30)	Y	Y	用券销售订单号（猫管家核券情况，传核销时间作为订单号）团购子订单号
        map.put("refOrderNo", isUse ? "" : snTuanCOupon.getOrderItemId());//	原订单号	string	varchar(30)	Y	Y	撤销核销传原订单（退货场景）团购子订单号
        map.put("hasRet", isUse ? "0" : "1");//	是否已退货	string	int(11)	Y	Y	0 否（正常） 1 是（退货）核销传0，撤销核销传1
        map.put("resourceId", couponDetail.RuleNo.substring(2));//	所属券资源编号	string	bigint(20)	Y	Y	　券模板编号
        map.put("name", couponDetail.Name);//	券资源名称	string	varchar(100)	Y	Y	　券模板名称
        map.put("money", couponDetail.ReduceMoney);//	券面额	string	decimal(9,2)	Y	Y	　减免金额
        map.put("price", couponDetail.SingleCosts);//	券成本	string	decimal(9,2)	Y	Y	代金券成本值（制券时必配置）
        map.put("couponStartTime", couponByIDOrVCodeModel.EnableTime);//	券有效期自	string	datetime	　	Y	　
        map.put("couponEndTime", couponByIDOrVCodeModel.OverdueTime);//	券有效期至	string	datetime	　	Y	　
        map.put("sendType", couponDetail.SingleCosts.equals(0D) ? "3" : "4");//	发送方式	string	char(1)		Y	　非必填
        map.put("activityId", snTuanCOupon.getTuanId() != null ? (snTuanCOupon.getTuanId() + "") : couponDetail.RuleNo.substring(couponDetail.RuleNo.length() - 9));//	券分发活动id	string	bigint(20)		Y	　团购业务必传团购id  团购id
        map.put("startTime", (snTuanCOupon.getTuanId() != null && snTuanCOupon.getBegin()!=null) ? LocalDateTimeUtil.format(snTuanCOupon.getBegin(),"yyyy/MM/dd HH:mm:ss") : couponByIDOrVCodeModel.EnableTime);//	活动开始时间	string	datetime	　	Y	　团购的开始时间
        map.put("endTime", (snTuanCOupon.getTuanId() != null && snTuanCOupon.getEnd()!=null) ? LocalDateTimeUtil.format(snTuanCOupon.getEnd(),"yyyy/MM/dd HH:mm:ss") : couponByIDOrVCodeModel.OverdueTime);//	活动结束时间	string	datetime	　	Y	　    团购的开始结束时间
        map.put("shopId", ThirdPartyCode);//	所属商铺ID	string	varchar(20)	Y	Y	　核销商户外部id
        map.put("sharePoint", 0);//	广场承担比例	string	tinyint(3)	Y	Y
        if (couponByIDOrVCodeModel.IsCompensation) {
            map.put("sharePoint", 100);//	广场承担比例	string	tinyint(3)	Y	Y
            if (Optional.ofNullable(couponDetail.IsCompenScale).orElse(false) && couponByIDOrVCodeModel.JoinShopList != null && snTuanCOupon.getShopId() != null && snTuanCOupon.getShopId() > 0 &&
                    couponByIDOrVCodeModel.JoinShopList.stream().anyMatch(x -> Objects.equals(x.ID, snTuanCOupon.getShopId())) &&
                    couponByIDOrVCodeModel.JoinShopList.stream().filter(x -> Objects.equals(x.ID, snTuanCOupon.getShopId())).findFirst().get().CompenScale >= 0) {
                map.put("sharePoint", couponByIDOrVCodeModel.JoinShopList.stream().filter(x -> Objects.equals(x.ID, snTuanCOupon.getShopId())).findFirst().get().CompenScale);
            }
        }
        List<Map<String, Object>> couponScopesList = new ArrayList<>();
        Map<String, Object> couponScope = new HashMap<>();
        couponScope.put("id", snTuanCOupon.getTuanId());
        couponScope.put("shopId", ThirdPartyCode);
        couponScope.put("levelFourCategroy", "%");
        couponScope.put("commodityId", "%");
        couponScope.put("receiveCoupon", "1");
        couponScope.put("resourceId", couponDetail.RuleNo.substring(2));
        couponScope.put("sharePoint", map.get("sharePoint"));
        couponScopesList.add(couponScope);
        map.put("couponScopesList", couponScopesList);
        var res = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(couponDetail.MallID);
            setMethod("SyncCouponInfo");
            setArgs(new ArrayList<>() {{
                add(JsonUtil.obj2String(map));
            }});
        }});
        return res.success();
    }
    //endregion

    /**
     * 超时数据重新同步
     * @return
     */
    public BizResult timerReSyncToSuning() {
        // 一次读取20条待重试数据，按重试次数升序(越小越先取)，且重试次数<=3
        List<SNThirdApiTimeoutLog> logs = snThirdApiTimeoutLogRepository.getReSyncLogs();
        for (SNThirdApiTimeoutLog log:logs){
            try {
                ApiResult result = trdHttpClient.Any(new AnyHttpRequest() {{
                    setMethod("TimerReSyncToSuning");
                    setMallID(10000L);
                    setRequestObjs(Arrays.asList(log.getUrl(),log.getArgs()));
                }});
                AnyInvokeBaseModel mbRes = result.getFormatData(AnyInvokeBaseModel.class);
                if(mbRes!=null && mbRes.getSuccess())
                {
                    // 调用成功，删除记录
                    snThirdApiTimeoutLogRepository.removeById(log.getId());
                } else {
                    // 调用失败，重试次数+1并更新最后一次重试时间
                    snThirdApiTimeoutLogRepository.increaseRetryCount(log.getId(),
                            (log.getRetryCount() == null ? 0 : log.getRetryCount()) + 1);
                }
            } catch (Exception ex) {}
        }

        return BizResultUtil.success(logs);
    }
}
