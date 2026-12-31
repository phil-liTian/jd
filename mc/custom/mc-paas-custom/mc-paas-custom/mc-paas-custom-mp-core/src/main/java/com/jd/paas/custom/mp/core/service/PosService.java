package com.jd.paas.custom.mp.core.service;

import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.*;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.mp.contract.base.GetByIdAndMallIdRequest;
import com.jd.paas.custom.mp.core.client.coupon.ClientCoupon;
import com.jd.paas.custom.mp.core.client.coupon.dto.CouponBaseResponse;
import com.jd.paas.custom.mp.core.client.coupon.dto.FreezeAndThawParam;
import com.jd.paas.custom.mp.core.client.coupon.dto.GetMyCouponListModel;
import com.jd.paas.custom.mp.core.client.coupon.dto.GetMyCouponListParam;
import com.jd.paas.custom.mp.core.client.imssend.ImsSendClient;
import com.jd.paas.custom.mp.core.client.imssend.dto.GetConsumeRecordRequest;
import com.jd.paas.custom.mp.core.client.imssend.dto.ResourceRecordUnitDto;
import com.jd.paas.custom.mp.core.client.imssend.dto.ResponseListModel;
import com.jd.paas.custom.mp.core.client.user.ClientUser;
import com.jd.paas.custom.mp.core.repository.mongo.*;
import com.jd.paas.custom.mp.core.repository.mongo.point.IntegralDeductionRecordRepository;
import com.jd.paas.custom.pojo.mongo.pos.*;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.mp.contract.request.*;
import com.jd.paas.custom.mp.contract.response.dto.*;
import com.jd.paas.custom.mp.core.client.user.dto.*;
import io.swagger.models.Model;
import org.apache.commons.collections4.CollectionUtils;
import org.apache.commons.lang3.StringUtils;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.Callable;
import java.util.concurrent.ExecutorService;
import java.util.stream.Collectors;

/**
 * @Author penghaiqing3
 * @Date 2025/2/10 10:41
 * @Desc pos逻辑控制
 */
@Service
public class PosService {

    @Autowired
    private RefundCompensateOrderRepository refundCompensateOrderRepository;
    @Autowired
    private RefundCompensateOrderLogRepository refundCompensateOrderLogRepository;
    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;

    @Autowired
    private ClientUser clientUser;
    @Autowired
    private ExecutorService coreThreadPool;
    @Autowired
    private ImsSendClient imsSendClient;
    @Autowired
    private ClientCoupon clientCoupon;

    @Autowired
    private RedissonClient redissonClient;

    @Autowired
    private IntegralDeductionRecordRepository integralDeductionRecordRepository;

    @Autowired
    private CouponVerificationRuleRepository couponVerificationRuleRepository;

    @Autowired
    private CouponVerificationOrderRepository couponVerificationOrderRepository;

    /**
     * 积分兑换比例
     */
    private static final double RATIO = 0.01;

    /**
     * 分页查询退货补偿订单列表
     *
     * @param request
     * @return
     */
    public BizResult<Pager<RefundCompensateOrderDto>> compensateOrderList(CompensateOrderListRequest request) {
        return BizResultUtil.success(refundCompensateOrderRepository.compensateOrderList(request));
    }

    /**
     * 补偿单撤销
     *
     * @param request
     * @return
     */
    public BizResult cancelCompensateOrder(CancelCompensateOrderRequest request) {
        // 1. 查询退货补偿单
        RefundCompensateOrder refundCompensateOrder = refundCompensateOrderRepository.findByCompensateOrderId(request);
        if (refundCompensateOrder == null) {
            return BizResultUtil.fail("退货补偿单不存在");
        }
        // 2.退货补偿单状态
        if (refundCompensateOrder.getCompensateStatus() != CompensateStatusEnum.WAIT_CONFIRM.getCode()) {
            return BizResultUtil.fail("仅支持'待确认'状态的补偿订单撤销");
        }
        // 释放券
        boolean needLog = freezeCouponRights(refundCompensateOrder.getMallId(), ModelConverterUtil.toVos(refundCompensateOrder.getImsRightsList(), RefundCompensateOrderDto.ImsRightsEntityDto.class), false);
        RefundCompensateOrderLog releaseLog = createLog(refundCompensateOrder.getOrderNo(), needLog ? "满赠赠券已释放" : "满赠赠券无需释放", "");
        refundCompensateOrderLogRepository.save(releaseLog);

        RefundCompensateOrderLog refundCompensateOrderLog = new RefundCompensateOrderLog();
        refundCompensateOrderLog.setOrderNo(refundCompensateOrder.getOrderNo());

        refundCompensateOrder = refundCompensateOrder.ProxyClass();
        refundCompensateOrder.setCompensateStatus(CompensateStatusEnum.CANCEL.getCode());
        ServiceUtil.defaultVal(refundCompensateOrder);
        refundCompensateOrderRepository.updateOne(refundCompensateOrder.getId(), refundCompensateOrder.getChangeMap());
        // 3. 记录日志
        refundCompensateOrderLog.setRefNo("");
        refundCompensateOrderLog.setMessage("客服台手动撤销退货补偿单");
        if (StringUtils.isNotBlank(request.getCancelReason())) {
            refundCompensateOrderLog.setMessage("客服台手动撤销：" + request.getCancelReason());
        }
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        refundCompensateOrderLog.setOperatorID(currentUser.getId());
        refundCompensateOrderLog.setOperatorName(currentUser.getName());
        refundCompensateOrderLog.setOperatorTime(LocalDateTime.now());
        refundCompensateOrderLogRepository.save(refundCompensateOrderLog);
        return BizResultUtil.success();
    }

    /**
     * 搜索消费订单
     *
     * @param request
     * @param needNoRefund 筛选未退单订单
     * @return
     */
    public BizResult<List<ConsumeOrderDto>> searchConsumeOrders(SearchConsumeOrdersRequest request, boolean needNoRefund) {
        GetConsumeBonusListRequest getConsumeBonusListRequest = new GetConsumeBonusListRequest();
        getConsumeBonusListRequest.setMallId(request.getMallId());
        getConsumeBonusListRequest.setPageSize(100);
        getConsumeBonusListRequest.setPagingId(0);
        getConsumeBonusListRequest.setShopID(request.getShopId());
        if (request.getConsumeStartTime() == null) {
            request.setConsumeStartTime(LocalDateTime.now().minusDays(30));
            request.setConsumeEndTime(LocalDateTime.now());
        }
        getConsumeBonusListRequest.setConsumeStartTime(request.getConsumeStartTime());
        getConsumeBonusListRequest.setConsumeEndTime(request.getConsumeEndTime());

        List<Integer> consBonusOrigins = new ArrayList<>();
        consBonusOrigins.add(2);
        consBonusOrigins.add(5);
        consBonusOrigins.add(25);
        getConsumeBonusListRequest.setConsBonusOriginList(consBonusOrigins);
        if (StringUtils.isBlank(request.getMobile()) && StringUtils.isBlank(request.getTradeSerialNo())
                && request.getShopId() == null) {
            return BizResultUtil.fail("订单流水号、手机号、商户不能同时为空");
        }
        getConsumeBonusListRequest.setMobile(request.getMobile());
        getConsumeBonusListRequest.setTradeNo(request.getTradeSerialNo());
        UserBaseResponse<ConsumeBonusListModel> consumeBonusListRes = clientUser.GetConsumeBonusList(getConsumeBonusListRequest);
        if (consumeBonusListRes.getCode() != 1 || consumeBonusListRes.getData() == null) {
            return BizResultUtil.success(new ArrayList<>());
        }
        List<ConsumeBonusListModel.ConsBonusDetailModel> consBonusList = consumeBonusListRes.getData().getConsBonusDetailList();
        // 未退单且流水号存在且积分渠道=POS积分、POS自助积分或扫码积分
        if (needNoRefund) {
            consBonusList = consBonusList.stream().filter(item ->
                            item.getConsRefundType() != null && item.getConsRefundType() == 1 && StringUtils.isNotBlank(item.getTradeNo()))
                    .collect(Collectors.toList());
        } else {
            consBonusList = consBonusList.stream().filter(item -> StringUtils.isNotBlank(item.getTradeNo()))
                    .collect(Collectors.toList());
        }

        // 关联查询退货补偿单是否存在
        List<RefundCompensateOrder> existCompensateOrders = new ArrayList<>();
        if (CollectionUtils.isNotEmpty(consBonusList)) {
            List<String> tradeIdList = consBonusList.stream().map(e -> e.getTradeID()).collect(Collectors.toList());
            existCompensateOrders = refundCompensateOrderRepository.getExistCompensateOrderBySerialNos(request.getMallId(), tradeIdList);
        }

        List<RefundCompensateOrder> finalExistCompensateOrders = existCompensateOrders;
        List<ConsumeOrderDto> retList = consBonusList.stream().map(item -> {
            ConsumeOrderDto consumeOrderDto = new ConsumeOrderDto();
            consumeOrderDto.setId(item.getId());
            consumeOrderDto.setTradeID(item.getTradeID());
            consumeOrderDto.setShopID(item.getShopID());
            consumeOrderDto.setShopCode(item.getShopCode());
            consumeOrderDto.setMobile(item.getMobile());
            consumeOrderDto.setCardNo(item.getCardNo());
            consumeOrderDto.setTradeNo(item.getTradeNo());
            consumeOrderDto.setTradeSerialNo(item.getTradeSerialNo());
            consumeOrderDto.setTradeTime(item.getTradeTime());
            consumeOrderDto.setBonusTime(item.getCreateTime());
            consumeOrderDto.setBonusChannel(item.getConsBonusOrigin());
            consumeOrderDto.setBonusChannelDesc(formatChannel(item.getConsBonusOrigin()));
            consumeOrderDto.setAmount(item.getAmount());
            consumeOrderDto.setBonus(item.getBonus());
            consumeOrderDto.setRealAmount(item.getRealAmount());
            consumeOrderDto.setShopName(item.getShopName());
            consumeOrderDto.setCreated(finalExistCompensateOrders.stream().anyMatch(e -> e.getTradeId().equals(item.getTradeID())));
            return consumeOrderDto;
        }).collect(Collectors.toList());
        return BizResultUtil.success(retList);
    }

    private String formatChannel(int consBonusOrigin) {
        switch (consBonusOrigin) {
            case 2:
                return "扫码积分";
            case 25:
                return "POS自助积分";
            default:
                return "POS积分";
        }
    }

    /**
     * 根据消费单检索关联权益
     *
     * @param request
     * @return
     */
    public BizResult<SearchRightsByTradeDto> searchRightsByTrade(SearchRightsByTradeRequest request) {
        ConsumeBonusListModel.ConsBonusDetailModel consBonus =
                getConsumeOrderById(request.getMallId(), request.getMobile(), request.getId());
        return BizResultUtil.success(genSearchRights(request.getMallId(), request.getMobile(), consBonus));
    }

    private ConsumeBonusListModel.ConsBonusDetailModel getConsumeOrderById(long mallId, String mobile, long tradeId) {
        GetConsumeBonusListRequest getConsumeBonusListRequest = new GetConsumeBonusListRequest();
        getConsumeBonusListRequest.setMallId(mallId);
        getConsumeBonusListRequest.setPageSize(1);
        getConsumeBonusListRequest.setPagingId(0);
        getConsumeBonusListRequest.setMobile(mobile);
        getConsumeBonusListRequest.setIDList(new ArrayList<>() {{
            add(tradeId);
        }});
        UserBaseResponse<ConsumeBonusListModel> consumeBonusListRes = clientUser.GetConsumeBonusList(getConsumeBonusListRequest);
        if (consumeBonusListRes.getCode() != 1 || consumeBonusListRes.getData() == null || consumeBonusListRes.getData().getCount() == 0) {
            throw new BizException("未查询到消费积分数据");
        }
        ConsumeBonusListModel.ConsBonusDetailModel consBonus =
                consumeBonusListRes.getData().getConsBonusDetailList().stream().findFirst().get();
        // 未退单且流水号存在且积分渠道=POS积分、POS自助积分或扫码积分
        if (consBonus.getConsRefundType() != null && consBonus.getConsRefundType() != 1) {
            throw new BizException("该笔消费已退单");
        }
        // 关联查询退货补偿单是否存在
        List<String> tradeIdList = new ArrayList<>();
        tradeIdList.add(consBonus.getTradeID());
        var existCompensateOrders = refundCompensateOrderRepository.getExistCompensateOrderBySerialNos(mallId, tradeIdList);
        if (CollectionUtils.isNotEmpty(existCompensateOrders))
            throw new BizException("该笔消费已存在退货补偿单");
        return consBonus;
    }


    private SearchRightsByTradeDto genSearchRights(long mallId, String mobile, ConsumeBonusListModel.ConsBonusDetailModel consBonus) {
        RefundCompensateOrderDto.CompensateBonusDto compensateBonusDto = new RefundCompensateOrderDto.CompensateBonusDto();
        compensateBonusDto.setCashBonus(0);
        compensateBonusDto.setWaitRepayBonus(0);
        compensateBonusDto.setImsBonus(0);
        compensateBonusDto.setConsumeBonus(consBonus.getBonus());

        GetMallCardResponse cardAccount = getCardAccount(mallId, mobile);
        compensateBonusDto.setAccountBonus(cardAccount.getBonus());
        // 满赠权益
        List<RefundCompensateOrderDto.ImsRightsEntityDto> rightsByTrade = getRightsByTrade(cardAccount.getUID(), mallId, consBonus.getTradeID(), consBonus.getTradeTime());
        // 积分抵现
        Criteria recordWhere = Criteria.where(DBConst.MAll_ID).is(mallId)
                .and("TradeSerialNo").is(consBonus.getTradeNo());
        var dbRecord = integralDeductionRecordRepository.get(new Query(recordWhere));
        if (dbRecord != null) {
            compensateBonusDto.setCashBonus(dbRecord.getUseBonus());
        }

        compensateBonusDto.setImsBonus(rightsByTrade.stream().mapToDouble(e -> e.getRightsBonus()).sum());
        compensateBonusDto.setTotalBonus(compensateBonusDto.getAccountBonus() + compensateBonusDto.getCashBonus());
        compensateBonusDto.setDecBonus(compensateBonusDto.getWaitRepayBonus() + compensateBonusDto.getImsBonus() + compensateBonusDto.getConsumeBonus());
        compensateBonusDto.setSurplusBonus(compensateBonusDto.getTotalBonus() - compensateBonusDto.getDecBonus());
        compensateBonusDto.setEstimateBonusAmount(0);
        compensateBonusDto.setRealBonusAmount(0);
        if (compensateBonusDto.getSurplusBonus() < 0) {
            compensateBonusDto.setEstimateBonusAmount(-compensateBonusDto.getSurplusBonus() * RATIO);
            compensateBonusDto.setRealBonusAmount(compensateBonusDto.getEstimateBonusAmount());
        }
        SearchRightsByTradeDto searchRights = new SearchRightsByTradeDto();
        double compensateAmount = rightsByTrade.stream().mapToDouble(e -> e.getCompensateAmount()).sum();
        searchRights.setEstimateAmount(compensateBonusDto.getEstimateBonusAmount() + compensateAmount);
        double realAmount = rightsByTrade.stream().mapToDouble(e -> e.getRealCompensateAmount()).sum();
        searchRights.setRealAmount(compensateBonusDto.getRealBonusAmount() + realAmount);
        searchRights.setImsRightsList(rightsByTrade);
        searchRights.setCompensateBonus(compensateBonusDto);
        // 是否需要创建退货补偿单
        boolean needCompensate = rightsByTrade.stream()
                .anyMatch(e -> e.getRightsType() != 0 && e.getRightsStatus() == 1)
                || compensateBonusDto.getSurplusBonus() < 0;
        searchRights.setNeedCompensate(needCompensate);
        return searchRights;
    }


    private GetMallCardResponse getCardAccount(long mallId, String mobile) {
        UserBaseResponse<GetMallCardResponse> mallCard = clientUser.getMallCard(new GetMallCardRequest(mallId, 0, "", mobile, true));
        if (mallCard.getCode() != 1 || mallCard.getData() == null || mallCard.getData().getID() == 0) {
            throw new BizException(0, "未查询到积分账户信息");
        }
        return mallCard.getData();
    }


    private List<RefundCompensateOrderDto.ImsRightsEntityDto> getRightsByTrade(long userId, long mallId, String tradeId, LocalDateTime tradeTime) {
        List<RefundCompensateOrderDto.ImsRightsEntityDto> imsRights = new ArrayList<>();
        ResponseListModel<ResourceRecordUnitDto> imsSend_res = imsSendClient.GetConsumeRecords(new GetConsumeRecordRequest(mallId,
                userId,
                tradeId, tradeTime.minusDays(2)));
        if (imsSend_res.getCode() != 1 || CollectionUtils.isEmpty(imsSend_res.getData()))
            return new ArrayList<>();
        List<String> sendCouponBatchIds = new ArrayList<>();
        for (ResourceRecordUnitDto resoure : imsSend_res.getData()) {
            if (resoure.getBonus() > 0) {
                imsRights.add(getImsRightsBonus(resoure));
            }
            if (resoure.getCoupons() != null && resoure.getCoupons().size() > 0) {
                List<String> batchIds = resoure.getCoupons().stream().map(e -> e.getBatchID()).collect(Collectors.toList());
                sendCouponBatchIds.addAll(batchIds);
            }
        }
        // 查询券信息
        if (sendCouponBatchIds.size() > 0) {
            imsRights.addAll(getImsRightsCouponStatus(mallId, sendCouponBatchIds, userId, imsSend_res.getData()));
        }
        return imsRights.stream().sorted((o1, o2) -> Long.compare(o1.getPlanId(), o2.getPlanId())).collect(Collectors.toList());
    }


    private List<RefundCompensateOrderDto.ImsRightsEntityDto> getImsRightsCouponStatus(long mallId, List<String> sendCouponBatchIds, long userId,
                                                                                       List<ResourceRecordUnitDto> imsSendRights) {

        List<RefundCompensateOrderDto.ImsRightsEntityDto> imsRights = new ArrayList<>();
        GetMyCouponListParam getMyCouponListParam = new GetMyCouponListParam();
        getMyCouponListParam.BusinessIDList = sendCouponBatchIds.stream().distinct().collect(Collectors.toList());
        getMyCouponListParam.MallID = mallId;
        getMyCouponListParam.PageIndex = 1;
        getMyCouponListParam.PageSize = 1000;
        getMyCouponListParam.UserID = userId;
        getMyCouponListParam.MinID = 0L;
        CouponBaseResponse<List<GetMyCouponListModel>> myCouponList = clientCoupon.getMyCouponList(getMyCouponListParam);
        if (myCouponList.getCode() != 1 || CollectionUtils.isEmpty(myCouponList.getData())) {
            return imsRights;
        }
        for (GetMyCouponListModel sendCoupon : myCouponList.getData()) {
            ResourceRecordUnitDto resourceRecordUnitDto = imsSendRights.stream()
                    .filter(e -> e.getCoupons() != null
                            && e.getCoupons().stream().anyMatch(c -> c.getBatchID().equals(sendCoupon.BussinessID)))
                    .findFirst().orElse(null);
            if (resourceRecordUnitDto != null) {
                imsRights.add(getImsRightsCoupon(resourceRecordUnitDto, sendCoupon));
            }
        }
        return imsRights;
    }

    private RefundCompensateOrderDto.ImsRightsEntityDto getImsRightsCoupon(ResourceRecordUnitDto resoure, GetMyCouponListModel couponModel) {
        RefundCompensateOrderDto.ImsRightsEntityDto imsRightsDto = new RefundCompensateOrderDto.ImsRightsEntityDto();
        imsRightsDto.setPlanId(resoure.getPlanId());
        imsRightsDto.setPlanName(resoure.getPlanName());
        imsRightsDto.setRightsName(couponModel.Name);
        imsRightsDto.setRightsId(couponModel.CouponID);
        imsRightsDto.setRightsNo(couponModel.RuleNo);
        imsRightsDto.setRightsBonus(0);
        imsRightsDto.setRightsType(couponModel.Type);
        CardVoucherTypeEnum cardVoucherTypeEnum = CommonEnum.getEnum(couponModel.Type, CardVoucherTypeEnum.class);
        imsRightsDto.setRightsTypeName(cardVoucherTypeEnum.getDesc());
        imsRightsDto.setRightsStatus(couponModel.UseState);
        imsRightsDto.setNeedCompensate(couponModel.UseState == 1);
        imsRightsDto.setCompensateAmount(0);
        imsRightsDto.setRealCompensateAmount(0);
        if (couponModel.UseState == 1) {
            imsRightsDto.setCompensateAmount(cardVoucherTypeEnum == CardVoucherTypeEnum.Vouchers ? couponModel.ReduceMoney : 0);
            imsRightsDto.setRealCompensateAmount(imsRightsDto.getCompensateAmount());
        }

        return imsRightsDto;
    }

    private static RefundCompensateOrderDto.ImsRightsEntityDto getImsRightsBonus(ResourceRecordUnitDto resoure) {
        RefundCompensateOrderDto.ImsRightsEntityDto imsRightsDto = new RefundCompensateOrderDto.ImsRightsEntityDto();
        imsRightsDto.setPlanId(resoure.getPlanId());
        imsRightsDto.setPlanName(resoure.getPlanName());
        imsRightsDto.setRightsType(0);
        imsRightsDto.setRightsTypeName("积分");
        imsRightsDto.setRightsId(0L);
        imsRightsDto.setRightsName(resoure.getBonus() + "积分");
        imsRightsDto.setRightsBonus(resoure.getBonus());
        imsRightsDto.setRightsStatus(0);
        imsRightsDto.setNeedCompensate(false);
        imsRightsDto.setCompensateAmount(0);
        imsRightsDto.setRealCompensateAmount(0);
        return imsRightsDto;
    }

    /**
     * 创建退货补偿单
     *
     * @param request
     * @return
     */
    public BizResult createCompensateOrder(CreateCompensateOrderRequest request) {
        // 参考金额、实际金额都是0，无需补偿
        if (request.getEstimateAmount() == 0 && request.getRealAmount() == 0) {
            // 排除掉券无需补偿的情况
            if (CollectionUtils.isNotEmpty(request.getImsRightsList()) && request.getImsRightsList().stream().noneMatch(r -> r.getRightsStatus() == 1)) {
                return BizResultUtil.fail("当前消费单无需创建退货补偿订单");
            }
        }

        ConsumeBonusListModel.ConsBonusDetailModel consBonus =
                getConsumeOrderById(request.getMallId(), request.getMobile(), request.getId());
        SearchRightsByTradeDto rights = genSearchRights(request.getMallId(), request.getMobile(), consBonus);
        // 校验补偿积分数值是否匹配
        if (rights.getCompensateBonus().getSurplusBonus() != request.getCompensateBonus().getSurplusBonus()) {
            return BizResultUtil.fail("用户积分出现变动，请刷新重试");
        }

        // 一个用户只能有一笔待偿待确认订单
        UserBaseResponse<UserCModel> user_res = clientUser.getUser(new GetUserRequest(request.getMallId(), request.getMobile(), 0));
        RLock lock = redissonClient.getLock("CompensateOrder:" + user_res.getData().getID());
        lock.lock();
        try {
            boolean existOrder = refundCompensateOrderRepository.existWaitConfirmOrder(user_res.getData().getID());
            if (existOrder) {
                return BizResultUtil.fail("存在待确认订单未处理，请先处理");
            }
        } finally {
            lock.unlock();
        }
        // 生成退货补偿单
        RefundCompensateOrder refundCompensateOrder = new RefundCompensateOrder();
        refundCompensateOrder.setMallId(request.getMallId());
        String nextCode = autoIncrementedRepository.getNextCode("RCO", "RefundCompensateOrder", "OrderNo", "0000000");
        refundCompensateOrder.setOrderNo(nextCode);
        List<RefundCompensateOrderLog> logs = new ArrayList<>();
        if (CollectionUtils.isNotEmpty(request.getImsRightsList())) {
            // 冻结券
            boolean needLog = freezeCouponRights(request.getMallId(), rights.getImsRightsList(), true);
            logs.add(createLog(nextCode, needLog ? "满赠赠券已冻结" : "满赠赠券无需冻结", ""));
            List<ImsRightsEntity> ims_rights = ModelConverterUtil.toVos(request.getImsRightsList(), ImsRightsEntity.class);
            refundCompensateOrder.setImsRightsList(ims_rights);
        }

        refundCompensateOrder.setTradeId(consBonus.getTradeID());
        refundCompensateOrder.setTradeSerialNo(consBonus.getTradeNo());
        refundCompensateOrder.setShopId(consBonus.getShopID());
        refundCompensateOrder.setShopName(consBonus.getShopName());
        refundCompensateOrder.setAmount(consBonus.getAmount());
        refundCompensateOrder.setConsumeTime(consBonus.getTradeTime());

        refundCompensateOrder.setUserId(user_res.getData().ID);
        refundCompensateOrder.setMobile(consBonus.getMobile());
        refundCompensateOrder.setCardNo(consBonus.getCardNo());

        CompensateBonusEntity compensateBonus = ModelConverterUtil.toVo(request.getCompensateBonus(), CompensateBonusEntity.class);
        refundCompensateOrder.setCompensateBonus(compensateBonus);
        refundCompensateOrder.setCompensateStatus(CompensateStatusEnum.WAIT_CONFIRM.getCode());
        refundCompensateOrder.setEstimateAmount(request.getEstimateAmount());
        refundCompensateOrder.setRealAmount(request.getRealAmount());
        refundCompensateOrder.setCompensateRemark(request.getCompensateRemark());
        ServiceUtil.defaultVal(refundCompensateOrder);
        // 保存退货补偿单
        refundCompensateOrderRepository.save(refundCompensateOrder);
        // 创建日志
        logs.add(createLog(nextCode, "退货补偿单创建成功,消费单号:" + consBonus.getTradeNo(), ""));
        refundCompensateOrderLogRepository.insertBatch(logs);
        return BizResultUtil.success(nextCode);
    }

    // 创建退货补偿单日志
    private RefundCompensateOrderLog createLog(String orderNo, String msg, String refNo) {
        RefundCompensateOrderLog refundCompensateOrderLog = new RefundCompensateOrderLog();
        refundCompensateOrderLog.setOrderNo(orderNo);
        refundCompensateOrderLog.setRefNo(refNo);
        refundCompensateOrderLog.setMessage(msg);
        refundCompensateOrderLog.setOperatorID(ServiceUtil.currentUser().getId());
        refundCompensateOrderLog.setOperatorName(ServiceUtil.currentUser().getName());
        refundCompensateOrderLog.setOperatorTime(LocalDateTime.now());
        return refundCompensateOrderLog;
    }


    /**
     * 冻结满赠券
     *
     * @param imsRightsList
     */
    private boolean freezeCouponRights(long mallId,
                                       List<RefundCompensateOrderDto.ImsRightsEntityDto> imsRightsList,
                                       boolean freeze) {
        List<RefundCompensateOrderDto.ImsRightsEntityDto> noUseCoupons = imsRightsList.stream().filter(e -> e.getRightsType() != 0 && e.getRightsStatus() == 3)
                .collect(Collectors.toList());
        if (CollectionUtils.isNotEmpty(noUseCoupons)) {
            List<Callable<CouponBaseResponse>> tasks = new ArrayList<>();
            for (RefundCompensateOrderDto.ImsRightsEntityDto imsRightsEntityDto : noUseCoupons) {
                tasks.add(new Callable() {
                    @Override
                    public CouponBaseResponse call() throws Exception {
                        FreezeAndThawParam freezeAndThawParam = new FreezeAndThawParam();
                        freezeAndThawParam.setMallID(mallId);
                        freezeAndThawParam.setCouponID(imsRightsEntityDto.getRightsId());
                        freezeAndThawParam.setFreeze(freeze);
                        freezeAndThawParam.setChangeChannel(2);
                        freezeAndThawParam.setChangePlatform(2);
                        freezeAndThawParam.setChangePeopleID(ServiceUtil.currentUser().getId());
                        freezeAndThawParam.setChangePeople(ServiceUtil.currentUser().getName());
                        return clientCoupon.FreezeAndThaw(freezeAndThawParam);
                    }
                });
            }
            try {
                coreThreadPool.invokeAll(tasks);
            } catch (Exception ex) {

            }
            return true;
        }
        return false;
    }

    /**
     * 订单操作日志
     *
     * @param request
     * @return
     */
    public BizResult<List<RefundCompensateOrderLogDto>> compensateOrderLogList(CompensateOrderLogListRequest request) {
        List<RefundCompensateOrderLog> logList = refundCompensateOrderLogRepository.getLogList(request.getMallId(), request.getOrderNo());
        return BizResultUtil.success(ModelConverterUtil.toVos(logList, RefundCompensateOrderLogDto.class));
    }

    /**
     * pos 退货补偿单详情
     *
     * @param request
     * @return
     */
    public BizResult<RefundCompensateOrderDetailDto> compensateOrderDetail(GetByIdAndMallIdRequest request) {
        RefundCompensateOrder refundCompensateOrder = refundCompensateOrderRepository.getByIdAndMallId(request.getId(), request.getMallId());
        if (refundCompensateOrder == null)
            throw new BizException("退货补偿单不存在");
        RefundCompensateOrderDetailDto refundCompensateOrderDto = ModelConverterUtil.toVo(refundCompensateOrder, RefundCompensateOrderDetailDto.class);
        //查询消费信息
        SearchConsumeOrdersRequest searchConsumeOrdersRequest = new SearchConsumeOrdersRequest();
        searchConsumeOrdersRequest.setTradeSerialNo(refundCompensateOrder.getTradeSerialNo());
        searchConsumeOrdersRequest.setShopId(refundCompensateOrder.getShopId());
        searchConsumeOrdersRequest.setConsumeStartTime(refundCompensateOrder.getConsumeTime().minusDays(1));
        searchConsumeOrdersRequest.setConsumeEndTime(refundCompensateOrder.getConsumeTime().plusDays(1));
        searchConsumeOrdersRequest.setMobile(refundCompensateOrder.getMobile());
        searchConsumeOrdersRequest.setMallId(refundCompensateOrder.getMallId());
        BizResult<List<ConsumeOrderDto>> consumeOrderList = searchConsumeOrders(searchConsumeOrdersRequest, false);
        refundCompensateOrderDto.setConsumeDataList(consumeOrderList.getData());
        return BizResultUtil.success(refundCompensateOrderDto);
    }

    /**
     * 券核销规则列表
     *
     * @param request
     * @return
     */
    public BizResult<Pager<CouponVerificationRuleDto>> couponVerificationRuleList(CouponVerificationRuleListRequest request) {
        return BizResultUtil.success(couponVerificationRuleRepository.couponVerificationRuleList(request));
    }

    /**
     * 券核销管理列表
     *
     * @param request
     * @return
     */
    public BizResult<Pager<CouponVerificationOrderDto>> couponVerificationOrderList(CouponVerificationOrderListRequest request) {
        return BizResultUtil.success(couponVerificationOrderRepository.couponVerificationOrderList(request));
    }

    /**
     * 新增抵扣规则
     *
     * @param request
     * @return
     */
    public BizResult addCouponVerificationRule(AddCouponVerificationRuleRequest request) {
        CouponVerificationRule couponVerificationRule = new CouponVerificationRule();
        if (request.getId() != null && request.getId() > 0) {
            couponVerificationRule = couponVerificationRuleRepository.getById(request.getMallId(), request.getId());
            if (couponVerificationRule == null)
                return BizResultUtil.fail("券核销规则不存在");
        }
        couponVerificationRule = couponVerificationRule.ProxyClass();
        couponVerificationRule.setMallId(request.getMallId());
        couponVerificationRule.setCouponTemplateId(request.getCouponTemplateId());
        couponVerificationRule.setCouponTemplateCode(request.getCouponTemplateCode());
        couponVerificationRule.setCouponTitle(request.getCouponTitle());
        couponVerificationRule.setRuleType(request.getRuleType());
        couponVerificationRule.setDeductionCondition(request.getDeductionCondition());
        couponVerificationRule.setDeductionAmount(request.getDeductionAmount());
        couponVerificationRule.setMaxUsagePerOrder(request.getMaxUsagePerOrder());
        couponVerificationRule.setEffectiveTimeStart(request.getEffectiveStartTime());
        couponVerificationRule.setEffectiveTimeEnd(request.getEffectiveEndTime());
        // 根据时间判断状态
        if (LocalDateTime.now().compareTo(request.getEffectiveStartTime()) < 0) {
            couponVerificationRule.setRuleStatus(CouponVerificationRuleEnum.PENDING.getCode());
        } else if (LocalDateTime.now().compareTo(request.getEffectiveEndTime()) > 0) {
            couponVerificationRule.setRuleStatus(CouponVerificationRuleEnum.INACTIVE.getCode());
        } else {
            couponVerificationRule.setRuleStatus(CouponVerificationRuleEnum.ACTIVE.getCode());
        }

        // 如果是生效中的状态，同一个模板只能有一个
        boolean hasRule = couponVerificationRuleRepository.hasActivedRule(couponVerificationRule);
        if (hasRule)
            return BizResultUtil.fail("券'" + request.getCouponTitle() + "'存在重复的生效时间段");

        couponVerificationRule.setBizStatus(1);
        couponVerificationRule.setDel(false);
        ServiceUtil.defaultVal(couponVerificationRule);
        couponVerificationRuleRepository.saveEntity(couponVerificationRule);
        return BizResultUtil.success();
    }

    public BizResult<CouponVerificationRuleDto> getCouponVerificationRule(GetByIdAndMallIdRequest request) {
        CouponVerificationRule couponVerificationRule = couponVerificationRuleRepository.getById(request.getMallId(), request.getId());
        if (couponVerificationRule == null)
            return BizResultUtil.fail("券核销规则不存在");
        return BizResultUtil.success(ModelConverterUtil.toVo(couponVerificationRule,CouponVerificationRuleDto.class));
    }
}
