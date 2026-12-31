package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSON;
import com.google.common.base.Joiner;
import com.jd.mallcoo.auto.repository.BaseRepository;
import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.enums.RefundOrderSourceEnum;
import com.jd.mallcoo.custom.common.enums.hj.ServiceOrderPayStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.ServiceOrderRefundStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.ServicePayTypeEnum;
import com.jd.mallcoo.custom.common.enums.hj.ServiceTypeEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.*;
import com.jd.mallcoo.custom.common.utils.mqconfig.MqMessageUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.base.mq.CouponExpireNotifyRequest;
import com.jd.mallcoo.custom.contract.base.mq.InvoiceOrderStatusChangeRequest;
import com.jd.mallcoo.custom.contract.dto.AppRefundNotify;
import com.jd.mallcoo.custom.contract.dto.hj.*;
import com.jd.mallcoo.custom.contract.dto.hjactivity.QueueInfoRecordDTO;
import com.jd.mallcoo.custom.contract.dto.yidigang.CreateOrderResponse;
import com.jd.mallcoo.custom.contract.dto.yidigang.InvoicingResponse;
import com.jd.mallcoo.custom.contract.dto.yidigang.PayNotifyResponse;
import com.jd.mallcoo.custom.contract.dto.yidigang.payOrderNotifyRequest;
import com.jd.mallcoo.custom.contract.request.hj.*;
import com.jd.mallcoo.custom.contract.request.hjLease.HJQueryLeaseItemsRequest;
import com.jd.mallcoo.custom.contract.response.hj.HJMerchantImageItemResponse;
import com.jd.mallcoo.custom.contract.response.hj.HJReceiveServiceItemResponse;
import com.jd.mallcoo.custom.contract.response.hjpointsmall.HJRedeemableGiftResponse;
import com.jd.mallcoo.custom.core.client.bi.BIClient;
import com.jd.mallcoo.custom.core.client.bi.dto.ChangetagModel;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.CancelByVCodesParam;
import com.jd.mallcoo.custom.core.client.coupon.dto.GetMyCouponListParam;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponRequest;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponUserInfo;
import com.jd.mallcoo.custom.core.client.custom.CustomClient;
import com.jd.mallcoo.custom.core.client.custom.dto.CustomBaseResponse;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.custom.dto.LeaseItemModel;
import com.jd.mallcoo.custom.core.client.custom.dto.LeaseItemsByUIDRequest;
import com.jd.mallcoo.custom.core.client.invoice.InvoiceClient;
import com.jd.mallcoo.custom.core.client.invoice.dto.BusinessOrderModel;
import com.jd.mallcoo.custom.core.client.invoice.dto.CreateInvoiceOrderRequest;
import com.jd.mallcoo.custom.core.client.invoice.dto.InvoiceProjectModel;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopInfoRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopListByIDsRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopListByIDsResponse;
import com.jd.mallcoo.custom.core.client.msg2.MessageCenterClient;
import com.jd.mallcoo.custom.core.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.custom.core.client.msg2.dto.UserAuth;
import com.jd.mallcoo.custom.core.client.park.ClientPark;
import com.jd.mallcoo.custom.core.client.paycenter.ClientPay;
import com.jd.mallcoo.custom.core.client.paycenter.dto.OrderQueryRequest;
import com.jd.mallcoo.custom.core.client.paycenter.dto.PayOrderRequest;
import com.jd.mallcoo.custom.core.client.paycenter.dto.RefundRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.TrdHttpClient;
import com.jd.mallcoo.custom.core.client.thirdapi.model.AnyInvokeBaseModel;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyHttpRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.response.AnyResponse;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.custom.core.repository.mongo.CommonRefundOrderRepository;
import com.jd.mallcoo.custom.core.repository.mongo.IRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.*;
import com.jd.mallcoo.custom.core.repository.mongo.hj.liteappcomment.AppCommentLabelRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.liteappcomment.AppCommentRecordRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.pointsmall.HJPointsMallGiftRepository;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.CommonRefundOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.LiteAppComment.AppCommentRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.HJQueueInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.employeeCertification.HJEmployee;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.employeeCertification.HJOfficeConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.pointsmall.GiftGradePriceModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.pointsmall.HJPointsMallGift;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Component;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import javax.crypto.Cipher;
import javax.crypto.spec.SecretKeySpec;
import java.time.*;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

@Service
@Component
public class HJService extends ServiceBase {
    @Autowired
    private HJSearchTypeBIRepository hjSearchTypeBIRepository;
    @Autowired
    private HJSearckKeyBIRepository hjSearckKeyBIRepository;
    @Autowired
    private ServiceReceiveItemInfoRepository serviceReceiveItemInfoRepository;
    @Autowired
    private HJServiceReceiveConfigRepository hjServiceReceiveConfigRepository;

    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;

    @Autowired
    private HJServiceAggregationRepository hjServiceAggregationRepository;
    @Autowired
    private HJServiceReceiveOrderRepository hjServiceReceiveOrderRepository;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private ClientCoupon clientCoupon;
    @Autowired
    private ClientPay clientPay;
    @Autowired
    private CommonRefundOrderRepository commonRefundOrderRepository;
    @Autowired
    private ThirdApi thirdApi;
    @Autowired
    private MessageCenterClient messageCenterClient;
    @Autowired
    private AsyncService asyncService;

    @Resource
    private MqMessageUtil mqMessageUtil;

    @Resource
    private IRepository<CDBMemberQuery> cdbMemberQueryIRepository;

    @Resource
    private IRepository<InvoiceOrderShip> invoiceOrderShipIRepository;

    @Resource
    private IRepository<InvoiceSingleOrder> invoiceSingleOrderIRepository;

    @Autowired
    private InvoiceClient invoiceClient;

    @Autowired
    private RedisUtils redisUtils;

    @Autowired
    private CustomClient customClient;
    @Autowired
    private QueueInfoRepository queueInfoRepository;
    @Resource
    private BIClient biClient;

    @Autowired
    private YJHJParkOrderRepository yjhjParkOrderRepository;

    @Autowired
    private HJMerchantImageRepository hjMerchantImageRepository;

    @Autowired
    private MallClient mallClient;

    private String site_mp_m_domain;

    public String getSite_mp_m_domain() {
        return site_mp_m_domain;
    }

    @Value("${mall.site.domain.mp:}")
    public void setSite_mp_m_domain(String site_mp_m_domain) {
        this.site_mp_m_domain = site_mp_m_domain;
    }

    //region 搜索关键字BI
    public boolean saveSearchKey(HJSearckKeyBIRequest request) {
        HJSearckKeyBI entity = HJSearckKeyBI.CreateEntity(HJSearckKeyBI.class);
        copyProperties(request, entity);
        hjSearckKeyBIRepository.saveEntity(entity);
        return true;
    }

    public boolean saveSearchType(HJSearchTypeBIRequest request) {
        HJSearchTypeBI entity = HJSearchTypeBI.CreateEntity(HJSearchTypeBI.class);
        copyProperties(request, entity);
        hjSearchTypeBIRepository.saveEntity(entity);
        return true;
    }


    public BizResult<Boolean> updateMallCard(HJUpdateMallCardRequest request) {
        if (StringUtils.isBlank(request.getMobile())) {
            return new BizResult<>(-1, "手机号不能为空", Boolean.FALSE);
        }
        GetMallCardRequest getMallCardRequest = new GetMallCardRequest(request.getMallID(), 0, "", request.getMobile());
        UserBaseResponse<GetMallCardResponse> mallCard = clientUser.getMallCard(getMallCardRequest);
        if (mallCard == null || mallCard.getData() == null) {
            return new BizResult<>(-1, "该用户不存在！", Boolean.FALSE);
        }
        if (mallCard.getCode() != 1) {
            return new BizResult<>(mallCard.getCode(), mallCard.getMessage(), Boolean.FALSE);
        }
        UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
        updateMallCardRequest.setMallId(request.getMallID());
        updateMallCardRequest.setMobile(request.getMobile());
        Map<String, String> map = new HashMap<>();
        map.put("Remark13", request.getProvinceName());
        map.put("Remark14", request.getCityName());
        map.put("Remark15", request.getAreaName());
        map.put("Remark16", request.getStreetName());
        map.put("Remark17", request.getDetailedAddress());
        PostMallCardRequest postMallCardRequest = new PostMallCardRequest();
        postMallCardRequest.setUserInfo(JsonUtil.obj2String(map));
        MallCardPostCModel mallCardPostCModel = new MallCardPostCModel();
        mallCardPostCModel.setMallID(request.getMallID());
        mallCardPostCModel.setMobile(request.getMobile());
        mallCardPostCModel.setUID(mallCard.getData().getUID());
        mallCardPostCModel.setID(mallCard.getData().getID());
        postMallCardRequest.setMallCardPostCModel(mallCardPostCModel);
        UserBaseResponse<UserLoginCModel> response = clientUser.postMallCard(postMallCardRequest);
        if (response == null) {
            return new BizResult<>(-1, "操作失败！", Boolean.FALSE);
        }
        if (response.getCode() != 1) {
            return new BizResult<>(response.getCode(), response.getMessage(), Boolean.FALSE);
        }
        return new BizResult<>(1, "Success", Boolean.TRUE);
    }

    public BizResult<UserCModel> getUser(HJGetUserRequest request) {
        UserBaseResponse<UserCModel> user = clientUser.getUser(new GetUserRequest(
                request.getMallID(), request.getUserId()
        ));
        if (user == null || user.getCode() != 1 || user.getData() == null) {
            throw new BizException(-1, "会员不存在");
        }
        return new BizResult<>(user.getData());
    }


    // endregion

    /**
     * 聚合页配置
     *
     * @param request
     * @return
     */
    public List<HJAggregationResponse> hjAggregation(BaseMallIDRequest request) {
        return hjServiceAggregationRepository.query(
                createMallIdCriteria(request),
                HJAggregationResponse.class,
                null,
                q -> q.with(Sort.by(Sort.Direction.DESC, "Rank")));
//        var juhe = hjServiceAggregationRepository.queryByMallId(request.getMallID());
//        if (juhe == null) {
//            throw new BizException(0, "未找到聚合配置");
//        }
//        List<HJAggregationResponse> result = new ArrayList<>();
//        for (var item : juhe) {
//            result.add(ModelConverterUtil.toVo(item, HJAggregationResponse.class));
//        }
//        return result;
    }

    public List<OrderTypeResponse> orderType(BaseMallIDRequest request) {
        List<OrderTypeResponse> result = new ArrayList<>();
        var list = hjServiceAggregationRepository.queryByMallId(request.getMallID());
        for (HJServiceAggregation hjServiceAggregation : list) {
            var r = result.stream().filter(x -> x.getId() == hjServiceAggregation.getType()).findFirst();
            if (r.isEmpty()) {
                result.add(new OrderTypeResponse() {{
                    setTypeRank(hjServiceAggregation.getOrderank() == null ? 0 : hjServiceAggregation.getOrderank());
                    setId(hjServiceAggregation.getType());
                    setTypeName(ServiceTypeEnum.getDesc(hjServiceAggregation.getType()));
                }});
            } else {
                if (r.get().getTypeRank() < (hjServiceAggregation.getOrderank() == null ? 0 : hjServiceAggregation.getOrderank())) {
                    r.get().setTypeRank(hjServiceAggregation.getOrderank());
                }
            }
        }
        return result.stream().sorted((x, y) -> y.getTypeRank() - x.getTypeRank()).collect(Collectors.toList());
    }


    //region 物品领取、礼品包装
    private HJServiceReceiveConfig getByType(Integer type, Long mallid) {
        var config = hjServiceReceiveConfigRepository.queryOne(Criteria.where("Type").is(type).and("MallID").is(mallid));
        if (config == null) {
            throw new BizException(0, "全局配置不存在");
        }
        return config;
    }

    public GetAdvertisementResponse getAdvertisement(GetAdvertisementRequest request) {
        var config = getByType(request.getType(), request.getMallID());
        return ModelConverterUtil.toVo(config, GetAdvertisementResponse.class);

    }

    public ReceiveInfoByIdResponse getReceiveInfoById(IdRequest request) {
        var entity = serviceReceiveItemInfoRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "数据不存在");
        }
        var config = getByType(entity.getType(), request.getMallID());
        ReceiveInfoByIdResponse result = ModelConverterUtil.toVo(entity, ReceiveInfoByIdResponse.class);
        result.setAgreement(config.getAgreement());
        return result;
    }

    /**
     * 发券
     *
     * @param entity
     * @param logs
     * @param userCard
     * @param user
     * @param orderNo
     * @param mallid
     * @param order
     * @return
     */
    private Boolean SendCoupon(HJServiceReceiveItemInfo entity,
                               List<OperateLog> logs,
                               GetMallCardResponse userCard,
                               UserCModel user, String orderNo,
                               Long mallid, HJServiceReceiveOrder order
    ) {
        var userCouponList = new ArrayList<SendCouponUserInfo>();

        for (var couponinfo : entity.getCouponInfoList()) {
            for (var index = 0; index < order.getNum(); index++) {
                SendCouponUserInfo userCoupon = new SendCouponUserInfo();
                userCoupon.CardNo = userCard.getCardNo();
                userCoupon.Mobile = userCard.getMobile();
                userCoupon.PICMID = couponinfo.getPutID();
                userCoupon.UserID = order.getUserID();
                userCoupon.UserName = user.getUserName();
                userCoupon.TraceID = String.format("%s_%s_%s_%d", entity.getId(), couponinfo.getPutID(), orderNo, index);
                userCoupon.BussinessID = String.format("%s_%s_%d", entity.getId(), orderNo, index);
                userCouponList.add(userCoupon);
            }
        }
        SendCouponRequest sendCouponRequest = new SendCouponRequest();
        sendCouponRequest.MallID = mallid;
        sendCouponRequest.ReceiveState = 1;
        sendCouponRequest.ChangeChannel = entity.getType().equals(ServiceTypeEnum.GOODSCOLLECTION.getCode()) ? 60 : 61;
        sendCouponRequest.IsAllSuccess = true;
        sendCouponRequest.ChangePlatform = 11;
        sendCouponRequest.UserList = userCouponList;
        var sendCoupon = clientCoupon.SendCoupon(sendCouponRequest);
        if (sendCoupon.getCode() == 1 && sendCoupon.getData() != null && !sendCoupon.getData().isEmpty()) {
            List<ReceiveOrderCouponInfoModel> coupons = new ArrayList<>();
            for (var couponinfo : sendCoupon.getData()) {
                var coupon = entity.getCouponInfoList().stream().filter(x -> x.getRuleID() == couponinfo.CVRID).findFirst().get();
                if (couponinfo.Code == 1) {
                    coupon.setRemainCount(coupon.getRemainCount() - 1);
                    coupons.add(new ReceiveOrderCouponInfoModel(coupon.getCouponName(), coupon.getPutID(), coupon.getRuleID(), coupon.getCouponYXQ(), couponinfo.VCode));
                    logs.add(new OperateLog(user.getID(), user.getUserName(), LocalDateTime.now(), String.format("%s券发放成功", coupon.getCouponName())));
                } else {
                    logs.add(new OperateLog(user.getID(), user.getUserName(), LocalDateTime.now(), String.format("%s券发放失败", coupon.getCouponName())));
                }
            }
            order.setCouponInfoList(coupons);
            order.setSuccessTime(LocalDateTime.now());
            order.setOrderStatus(ServiceOrderPayStatusEnum.Success.getCode());
            return true;
        } else {
            return false;
        }

    }

    /**
     * 创建订单
     *
     * @param request
     * @return
     */
    public CreateOrderResponse createReceiveInfoOrder(CreateReveiveInfoOrderRequest request) {
        LocalDateTime now = LocalDateTime.of(LocalDateTime.now().toLocalDate(), LocalTime.of(0, 0, 0, 0));
        var orders = hjServiceReceiveOrderRepository.query(
                Criteria.where("MallID").is(request.getMallID())
                        .and("UserID").is(request.getUserId())
                        .and("ItemID").is(request.getReveiveInfoId())
                        .andOperator(Criteria.where("CreateTime").gte(now).andOperator(Criteria.where("CreateTime").lte(now.plusDays(1)))));
        if (orders.stream().filter(x -> x.getOrderStatus().equals(ServiceOrderPayStatusEnum.PAY_WAIT.getCode())).count() > 0) {
            throw new BizException(0, "有未支付完成的订单");
        }
        var user = getCurrUser(request);
        var usercarddata = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), request.getUserId(), null, null));
        if (usercarddata.getCode() != 1) {
            throw new BizException(usercarddata.getCode(), usercarddata.getMessage());
        }
        var userCard = usercarddata.getData();
        var entity = serviceReceiveItemInfoRepository.queryById(request.getReveiveInfoId());
        if (entity == null) {
            throw new BizException(0, "未找到数据");
        }
        if (entity.getInventory() <= 0) {
            throw new BizException(0, "剩余库存不足");
        }
        var count = orders.stream().filter(x ->
                (x.getOrderStatus().equals(ServiceOrderPayStatusEnum.PAY_SUCCESS.getCode()) || x.getOrderStatus().equals(ServiceOrderPayStatusEnum.Success.getCode()))
                        && x.getOrderRefundStatus().equals(ServiceOrderRefundStatusEnum.None.getCode())).mapToLong(x -> x.getNum()).sum();
        if (entity.getReceiveLimit() > 0) {
            if (count >= entity.getReceiveLimit()) {
                throw new BizException(0, "已超过您今日可兑换数量");
            }
            if (request.getCount() + count > entity.getReceiveLimit()) {
                throw new BizException(0, "已超过您今日可兑换数量");
            }
        }
        var cardConfig = entity.getMemberCardConfigList().stream().filter(x -> x.getCardTypeID() != null && x.getCardTypeID().equals(request.getCardTypeID())).findFirst();
        if (cardConfig.isEmpty()) {
            throw new BizException(0, "未找到卡等级的配置");
        }
        var cardc = cardConfig.get();
        if (cardc.getCardLevel() > userCard.getCardLevel()) {
            throw new BizException(0, "未达到购买等级");
        }

        HJServiceReceiveOrder order = HJServiceReceiveOrder.CreateEntity(HJServiceReceiveOrder.class);
        var orderNo = autoIncrementedRepository.getNextCode("HJS" + request.getMallID(), request.getMallID(), "HJServiceReceiveOrder", "OrderNo", "00000000000000");
        List<OperateLog> logs = new ArrayList<>();
        logs.add(new OperateLog(user.getID(), user.getUserName(), LocalDateTime.now(), "用户创建订单"));
        order.setOrderStatus(ServiceOrderPayStatusEnum.PAY_WAIT.getCode());
        order.setOrderRefundStatus(ServiceOrderRefundStatusEnum.None.getCode());
        order.setMallid(request.getMallID());
        order.setUserID(user.getID());
        order.setNum(request.getCount());
        order.setReduceFeeStatus(0);
        if (request.getQuotaType() == 0) {
            if (cardc.getBonus() * request.getCount() != request.getTotal()) {
                throw new BizException(0, "积分总额计算错误");
            }
            order.setPayBonus(request.getTotal());
            order.setPayType(ServicePayTypeEnum.SCORE.getCode());
            BonusPostRequest bonusPost = new BonusPostRequest();
            bonusPost.setBonus(-request.getTotal());
            bonusPost.setBonusAction(2000);
            bonusPost.setBonusTime(LocalDateTime.now());
            bonusPost.setCreatorID(user.getID());
            bonusPost.setCreator(user.getUserName());
            bonusPost.setMallID(request.getMallID());
            bonusPost.setReason(String.format("服务平台-%s", entity.getType().equals(ServiceTypeEnum.GOODSCOLLECTION.getCode()) ? "便民服务" : "礼品包装"));
            bonusPost.setUserID(user.getID());
            bonusPost.setCost(0);
            bonusPost.setPwd("");
            bonusPost.setRefID(String.format("%d_%d_%s", request.getMallID(), user.getID(), orderNo));
            try {
                var bonusResult = clientUser.ModifyVipBonus(bonusPost);
                order.setPayTime(LocalDateTime.now());
                if (bonusResult.getCode() == 1) {
                    order.setReduceFeeStatus(1);
                    order.setPayOrderID(bonusPost.getRefID());
                    order.setOrderStatus(ServiceOrderPayStatusEnum.PAY_SUCCESS.getCode());
                    logs.add(new OperateLog(user.getID(), user.getUserName(), LocalDateTime.now(), "用户积分支付成功"));
                    var sendResult = SendCoupon(entity, logs, userCard, user, orderNo, request.getMallID(), order);
                    if (!sendResult) {
                        order.setRefundOrderID(bonusPost.getRefID() + "_Revoke");
                        logs.add(new OperateLog(user.getID(), user.getUserName(), LocalDateTime.now(), "发券失败，退回积分"));
                        ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest = new ModifyVipBonusRevokeRequest();
                        modifyVipBonusRevokeRequest.setMallID(bonusPost.getMallID());
                        modifyVipBonusRevokeRequest.setUserID(bonusPost.getUserID());
                        modifyVipBonusRevokeRequest.setBonusAction(bonusPost.getBonusAction());
                        modifyVipBonusRevokeRequest.setBonus(-bonusPost.getBonus());
                        modifyVipBonusRevokeRequest.setRollBackRefID(bonusPost.getRefID() + "_Revoke");
                        modifyVipBonusRevokeRequest.setRefID(bonusPost.getRefID());
                        var revokeResult = clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
                        if (revokeResult.getCode() == 1) {
                            order.setReduceFeeStatus(2);
                            logs.add(new OperateLog(user.getID(), user.getUserName(), LocalDateTime.now(), "发券失败，退回积分成功"));
                            order.setOrderRefundStatus(ServiceOrderRefundStatusEnum.REFUNDED.getCode());
                        } else {
                            order.setReduceFeeStatus(-3);
                            order.setOrderRefundStatus(ServiceOrderRefundStatusEnum.REFUND_FAIL.getCode());
                            logs.add(new OperateLog(user.getID(), user.getUserName(), LocalDateTime.now(), "发券失败，退回积分失败"));
                        }

                    }
                }
                if (bonusResult.getCode() != 1) {
                    throw new BizException(0, bonusResult.getMessage());
//                    order.setReduceFeeStatus(-1);
//                    order.setOrderStatus(ServiceOrderPayStatusEnum.PAY_FAIL.getCode());
//                    logs.add(new OperateLog(user.getID(), user.getUserName(), LocalDateTime.now(), String.format("用户积分支付失败:%s", bonusResult.getMessage())));
                }
            } catch (Exception ex) {
                order.setOrderStatus(ServiceOrderPayStatusEnum.PAY_FAIL.getCode());
                logs.add(new OperateLog(user.getID(), user.getUserName(), LocalDateTime.now(), String.format("用户积分支付失败:%s", ex.getMessage())));
            }
        }
        if (request.getQuotaType() == 1) {
            if (cardc.getAmount().doubleValue() * request.getCount() != request.getTotal()) {
                throw new BizException(0, "金额总额计算错误");
            }
            order.setPayAmount(request.getTotal());
            order.setPayType(ServicePayTypeEnum.CASH.getCode());
            if (order.getPayAmount() == 0) {
                order.setOrderStatus(ServiceOrderPayStatusEnum.PAY_SUCCESS.getCode());
                logs.add(new OperateLog(user.getID(), user.getUserName(), LocalDateTime.now(), "支付总金额为0，无需支付"));
                var sendResult = SendCoupon(entity, logs, userCard, user, orderNo, request.getMallID(), order);
            } else {
                var payResult = clientPay
                        .createOrder(new PayOrderRequest(orderNo,
                                order.getPayAmount(), order.getMallid(),
                                String.format("服务平台-%s", entity.getType().equals(ServiceTypeEnum.GOODSCOLLECTION.getCode()) ? "便民服务" : "礼品包装").concat(orderNo),
                                order.getUserID(),
                                15,
                                27,
                                request.getCallbackUrl() + orderNo));
                if (payResult.getCode() == 1) {
                    order.setOrderStatus(ServiceOrderPayStatusEnum.PAY_WAIT.getCode());
                    order.setPayOrderID(payResult.getData().PayOrderId);
                    order.setPaymentPlatformTradeNo(payResult.getData().TransactionId);
                    logs.add(new OperateLog(user.getID(), user.getUserName(), LocalDateTime.now(), "用户创建支付订单成功"));

                } else {
                    order.setOrderStatus(ServiceOrderPayStatusEnum.PAY_FAIL.getCode());
                    logs.add(new OperateLog(user.getID(), user.getUserName(), LocalDateTime.now(), String.format("用户创建支付订单失败：%s", payResult.getMessage())));
                }
            }

        }
        order.setType(entity.getType());
        order.setOrderNo(orderNo);
        order.setCardNo(userCard.getCardNo());
        order.setMemberCardInfo(cardc);
        order.setMobile(user.getMobile());
        order.setUserID(request.getUserId());
        order.setItemID(entity.getId());
        order.setItemName(entity.getName());
        order.setAddress(entity.getAddress());
        order.setItemRemark(entity.getItemRemark());
        if (order.getOrderStatus().equals(ServiceOrderPayStatusEnum.PAY_SUCCESS.getCode()) || order.getOrderStatus().equals(ServiceOrderPayStatusEnum.Success.getCode()) || order.getOrderStatus().equals(ServiceOrderPayStatusEnum.PAY_WAIT.getCode())) {
            HJServiceReceiveItemInfo tempentity = entity.CreateEntity();
            tempentity.setInventory(entity.getInventory() - request.getCount());
            tempentity.setCouponInfoList(entity.getCouponInfoList());
            serviceReceiveItemInfoRepository.saveEntity(tempentity);
            final String ordertype = order.getType().toString();
            var type = (ServiceTypeEnum.getDesc(order.getType()));
            var sendmsgResult = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("QMSendMessage");
                setArgs(new ArrayList<>() {{
                    add(ordertype);
                    add(type);
                    add("text");
                    add(String.format("%s,顾客提交了一笔订单，请前往后台处理:%s", type, String.format("%sa/custom/hj/convenientrecord?mallid=%d&type=%s", site_mp_m_domain, request.getMallID(), ordertype)));
                }});
            }});
            if (sendmsgResult.getCode() == 1) {
                var res = sendmsgResult.getFormatData(SendMsgResult.class);
                if (res.getErrcode() == 0) {
                    logs.add(new OperateLog(user.getID(), user.getNickName(), LocalDateTime.now(), "推送消息至智能客服成功"));
                } else {
                    logs.add(new OperateLog(user.getID(), user.getNickName(), LocalDateTime.now(), String.format("推送消息至智能客服失败:%s", res.getErrmsg())));
                }
            } else {
                logs.add(new OperateLog(user.getID(), user.getNickName(), LocalDateTime.now(), "推送消息至智能客服失败"));
            }

            //region 发消息模板 推送消息
            try {
                asyncService.asyncDo(() -> {
                    var sendRequest = new SendMessageRequest();
                    sendRequest.Module = "custombusiness";
                    if (entity.getType() == 1) {
                        sendRequest.Event = "HuiJu_GoodsCollection_Success";//便民服务
                    } else {
                        sendRequest.Event = "HuiJu_GiftWrapping_Success";//礼品包装
                    }
                    Map<String, String> parameters = new HashMap<>();
                    parameters.put("ServiceName", String.format("%s,%s,下单成功", ServiceTypeEnum.getDesc(entity.getType()), entity.getName()));
                    parameters.put("Address", entity.getAddress());
                    parameters.put("CreateTime", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), ""));//下单时间
                    parameters.put("OrderNo", orderNo);
                    sendRequest.Parameters = parameters;
                    sendRequest.MallId = request.getMallID();
                    var userAuth = new UserAuth();
                    userAuth.UserId = request.getUserId();
                    userAuth.UserType = 1;
                    sendRequest.UserAuth = userAuth;
                    messageCenterClient.sendMessage(sendRequest);
                });
            } catch (Exception exception) {

            }
            //endregion
        }
        order.setLogs(logs);
        order = hjServiceReceiveOrderRepository.saveEntity(order);
        return new CreateOrderResponse(order.getId(), orderNo, order.getPayOrderID(), order.getPayAmount());
    }


    /**
     * 支付成功通知
     *
     * @param request
     * @return
     */
    public PayNotifyResponse HJSPayOrderNotify(payOrderNotifyRequest request) {
        var order = hjServiceReceiveOrderRepository.queryOne(Criteria.where("OrderNo").is(request.getOrderNo()));
        if (order == null) {
            return new PayNotifyResponse(0, "支付订单不存在");
        }
        if (order.getOrderStatus().equals(ServiceOrderPayStatusEnum.PAY_SUCCESS.getCode())) {
            return new PayNotifyResponse(1);
        }
        if (!order.getOrderStatus().equals(ServiceOrderPayStatusEnum.PAY_WAIT.getCode())) {
            return new PayNotifyResponse(0, "订单状态有误");
        }
        var payState = clientPay.orderStateQuery(new OrderQueryRequest(order.getMallid(), order.getOrderNo()));

        if (payState.getCode() != 1) {
            return new PayNotifyResponse(0, String.format("支付单号:%s支付中心支付单不存在", request.getPayOrderId()));
        }
        var userdata = clientUser.getUser(new GetUserRequest(order.getMallid(), null, order.getUserID()));
        var user = userdata.getData();
        var usercarddata = clientUser.getMallCard(new GetMallCardRequest(order.getMallid(), order.getUserID(), null, null));
        var userCard = usercarddata.getData();
        var logs = order.getLogs();
        var entity = serviceReceiveItemInfoRepository.queryById(order.getItemID());
        if (entity == null) {
            return new PayNotifyResponse(0, String.format("未找到%s数据", order.getType().equals(ServiceTypeEnum.GOODSCOLLECTION.getCode()) ? "便民服务" : "礼品包装"));
        }
        if (payState.getData().PayOrderState == 4 || payState.getData().PayOrderState == 6) {
            HJServiceReceiveItemInfo tempentity = entity.CreateEntity();
            tempentity.setInventory(entity.getInventory() - order.getNum());
            serviceReceiveItemInfoRepository.saveEntity(tempentity);
            logs.add(new OperateLog(user.getID(), user.getUserName(), LocalDateTime.now(), String.format("支付失败，支付状态%d", payState.getData().PayOrderState)));
            HJServiceReceiveOrder temporder = order.CreateEntity();
            temporder.setLogs(logs);
            temporder.setOrderStatus(ServiceOrderPayStatusEnum.PAY_FAIL.getCode());
            hjServiceReceiveOrderRepository.saveEntity(temporder);
            return new PayNotifyResponse(0, String.format("支付单号:%s支付中心支付单未支付成功", request.getPayOrderId()));
        }

        if (payState.getData() == null || payState.getData().PayOrderState != 3) {
            return new PayNotifyResponse(0, String.format("支付单号:%s支付中心支付单未支付成功", request.getPayOrderId()));
        }
        HJServiceReceiveOrder order2 = order.CreateEntity();
        order2.setPaymentPlatformTradeNo(payState.getData().TransactionId);
        order2.setOrderStatus(ServiceOrderPayStatusEnum.Success.getCode());
        DateTimeFormatter df = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        order2.setPayTime(LocalDateTime.parse(request.getPaymentTime().replace("T", " ").replace("+08:00", ""), df));
        order2.setPayChannel(request.getPayChannel());
        SendCoupon(entity, logs, userCard, user, order.getOrderNo(), order.getMallid(), order);
        order2.setLogs(logs);
        order2.setCouponInfoList(order.getCouponInfoList());
        order2.setOrderStatus(order.getOrderStatus());
        order2.setSuccessTime(order.getSuccessTime());
        hjServiceReceiveOrderRepository.saveEntity(order2);
        HJServiceReceiveItemInfo tempEntity = entity.CreateEntity();
        tempEntity.setCouponInfoList(entity.getCouponInfoList());
        serviceReceiveItemInfoRepository.saveEntity(tempEntity);
        return new PayNotifyResponse(1);
    }

    /**
     * 订单列表
     *
     * @param request
     * @return
     */
    public Pager<ServiceReceiveOrderorderListResponse> serviceReceiveOrderList(ServiceReceiveOrderorderListRequest request) {
        Criteria where = Criteria.where("UserID").is(request.getUserId()).and("MallID").is(request.getMallID());
        if (request.getType() != null) {
            where = where.and("Type").is(request.getType());
        }
        switch (request.getStatus()) {
            case 1:
                where = where.and("OrderStatus").is(ServiceOrderPayStatusEnum.PAY_WAIT.getCode());
                break;
            case 2:
                where = where.and("OrderStatus").in(new ArrayList<>() {{
                    add(ServiceOrderPayStatusEnum.PAY_SUCCESS.getCode());
                    add(ServiceOrderPayStatusEnum.Success.getCode());
                }}).and("OrderRefundStatus").in(new ArrayList<>() {{
                    add(ServiceOrderRefundStatusEnum.PARTIAL_REFUNDING.getCode());
                    add(ServiceOrderRefundStatusEnum.PARTIAL_REFUND_FAIL.getCode());
                    add(ServiceOrderRefundStatusEnum.PARTIAL_REFUND_SUCCESS.getCode());
                    add(ServiceOrderRefundStatusEnum.None.getCode());

                }});
                break;
            case 3:
                where = where.orOperator(Criteria.where("OrderStatus").in(new ArrayList<>() {{
                    add(ServiceOrderPayStatusEnum.PAY_CANCEL.getCode());
                    add(ServiceOrderPayStatusEnum.PAY_FAIL.getCode());
                }}), Criteria.where("OrderRefundStatus").in(new ArrayList<>() {{
                    add(ServiceOrderRefundStatusEnum.REFUNDED.getCode());
                    //add(ServiceOrderRefundStatusEnum.PARTIAL_REFUND_SUCCESS.getCode());
                }}));
//              where=where.andOperator(Criteria.where("OrderStatus").is(ServiceOrderPayStatusEnum.PAY_CANCEL.getCode()).orOperator(Criteria.where("OrderStatus").ne(ServiceOrderRefundStatusEnum.None.getCode())));
                break;
        }
        return hjServiceReceiveOrderRepository.getPage(request.getPageModel(), where, ServiceReceiveOrderorderListResponse.class);
    }


    /**
     * 订单详情
     *
     * @param request
     * @return
     */
    public OrderDetailResponse orderDetail(OrderDetailRequest request) {
        var entity = hjServiceReceiveOrderRepository.queryOne(
                Criteria.where("OrderNo").is(request.getOrderNO()).
                        and("MallID").is(request.getMallID()).
                        and("UserID").is(request.getUserId()));
        if (entity == null) {
            throw new BizException(0, "未找到数据");
        }
        if (!entity.getUserID().equals(request.getUserId())) {
            throw new BizException(0, "非法访问数据");
        }
        var hjServiceReceiveItemInfo = serviceReceiveItemInfoRepository.queryById(entity.getItemID());
        OrderDetailResponse result = ModelConverterUtil.toVo(entity, OrderDetailResponse.class);
        if (hjServiceReceiveItemInfo != null) {
            result.setInfocouponInfoList(new ArrayList<>());
            for (var item : hjServiceReceiveItemInfo.getCouponInfoList()) {
                result.getInfocouponInfoList().add(new OrderCouponResponse() {{
                    setCouponName(item.getCouponName());
                    setCouponYXQ(item.getCouponYXQ());
                }});
            }
        }
        return result;
    }

    /**
     * 取消订单
     *
     * @param request
     * @return
     */
    public Boolean cancleServiceOrder(IdRequest request) {
        var order = hjServiceReceiveOrderRepository.queryById(request.getId());
        if (!order.getUserID().equals(request.getUserId())) {
            throw new BizException(0, String.format("非法访问数据"));
        }
        if (!order.getOrderStatus().equals(ServiceOrderPayStatusEnum.PAY_WAIT.getCode())) {
            throw new BizException(0, "订单状态错误");
        }
        var user = getCurrUser(request);
        HJServiceReceiveOrder tempOrder = order.CreateEntity();
        order.getLogs().add(new OperateLog(order.getUserID(), user.getUserName(), LocalDateTime.now(), "用户取消订单"));
        tempOrder.setLogs(order.getLogs());
        tempOrder.setOrderStatus(ServiceOrderPayStatusEnum.PAY_CANCEL.getCode());
        hjServiceReceiveOrderRepository.saveEntity(tempOrder);

        var entity = serviceReceiveItemInfoRepository.queryById(order.getItemID());
        HJServiceReceiveItemInfo tempentity = entity.CreateEntity();
        tempentity.setInventory(entity.getInventory() + order.getNum());
        serviceReceiveItemInfoRepository.saveEntity(tempentity);

        //region 发消息模板 推送消息
        try {
            asyncService.asyncDo(() -> {
                var sendRequest = new SendMessageRequest();
                sendRequest.Module = "custombusiness";
                if (order.getType() == 1) {
                    sendRequest.Event = "HuiJu_GoodsCollection_Cancel";//便民服务
                } else {
                    sendRequest.Event = "HuiJu_GiftWrapping_Cancel";//礼品包装
                }
                Map<String, String> parameters = new HashMap<>();
                parameters.put("ServiceName", String.format("%s,%s,取消订单", ServiceTypeEnum.getDesc(order.getType()), order.getItemName()));
                parameters.put("Address", order.getAddress());
                parameters.put("CancelTime", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), ""));// DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(),""));//退款成功时间
                parameters.put("OrderNo", order.getOrderNo());
                sendRequest.Parameters = parameters;
                sendRequest.MallId = order.getMallid();
                var userAuth = new UserAuth();
                userAuth.UserId = order.getUserID();
                userAuth.UserType = 1;
                sendRequest.UserAuth = userAuth;
                messageCenterClient.sendMessage(sendRequest);
            });
        } catch (Exception exception) {

        }
        //endregion

        return true;
    }

    /**
     * 订单券列表
     *
     * @param request
     * @return
     */
    public List<OrderCouponResponse> orderCoupons(IdRequest request) {
        List<OrderCouponResponse> result = new ArrayList<>();
        var order = hjServiceReceiveOrderRepository.queryById(request.getId());
        if (order == null) {
            throw new BizException(0, "未找到订单");
        }
        if (!order.getUserID().equals(request.getUserId())) {
            throw new BizException(0, "非法访问数据");
        }
//        if(!order.getOrderStatus().equals(ServiceOrderPayStatusEnum.Success.getCode())){
//            throw new BizException(0, "订单未完成");
//        }
        if (order.getCouponInfoList() == null || order.getCouponInfoList().size() == 0) {
            return new ArrayList<>();
        }
        var vcCodes = order.getCouponInfoList().stream().map(x -> x.getCouponVCode()).collect(Collectors.toList());
        var couponListData = clientCoupon.getMyCouponList(new GetMyCouponListParam() {{
            MallID = request.getMallID();
            UserID = request.getUserId();
            VCodeList = vcCodes;
            MinID = 0L;
            PageSize = 200;
        }});
        if (couponListData.getCode() == 1) {

            DateTimeFormatter df = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");
            for (var coupon : couponListData.getData()) {
                result.add(new OrderCouponResponse() {{
                    setCouponName(coupon.Name);
                    setCouponStatus(coupon.UseState);
                    setPutID(coupon.PICMID);
                    setCouponYXQ(coupon.ValidityPeriodDesc);
                    setEnableTime(LocalDateTime.parse(coupon.EnableTime.replace("T", " ").replace("+08:00", ""), df));
                    setOverdueTime(LocalDateTime.parse(coupon.OverdueTime.replace("T", " ").replace("+08:00", ""), df));
                    setRuleID(coupon.CouponID);
                    setvCode(coupon.VCode);
                    setBussinessID(coupon.BussinessID);
                }});
            }
            return result;

        } else {
            throw new BizException(couponListData.getCode(), couponListData.getMessage());
        }
    }

    /**
     * 退款
     *
     * @param request
     * @return
     */
    public Boolean refundforService(RefundforServiceRequest request) {
        var user = getCurrUser(request);
        var order = hjServiceReceiveOrderRepository.queryById(request.getId());
        if (order == null) {
            throw new BizException(0, "未找到订单");
        }

        if (!order.getUserID().equals(request.getUserId())) {
            throw new BizException(0, String.format("非法访问数据"));
        }
        if (order.getNum() < request.getCount()) {
            throw new BizException(0, "退款数量错误");
        }
        var count = commonRefundOrderRepository.count(Criteria.where("OrderSource").is(RefundOrderSourceEnum.RECEIVE_SERVICE.getCode())
                .and("OrderNo").is(order.getOrderNo()).and("OrderRefundStatus").is(ServiceOrderRefundStatusEnum.REFUNDING.getCode()));
        if (count > 0) {
            throw new BizException(0, "有未完成的退款订单");
        }
        var vcodeList = order.getCouponInfoList().stream().map(x -> x.getCouponVCode()).collect(Collectors.toList());

        var couponListData = clientCoupon.getMyCouponList(new GetMyCouponListParam() {{
            MallID = request.getMallID();
            UserID = request.getUserId();
            VCodeList = vcodeList;
            MinID = 0L;
            PageSize = 200;
        }});
        if (couponListData.getCode() == 1) {
            var couponList = couponListData.getData().stream().filter(x -> x.UseState == 3 || x.UseState == 2).collect(Collectors.toList());
            if (couponList.size() < request.getCount()) {
                throw new BizException(0, "退款数量错误");
            }
            HJServiceReceiveOrder dborder = order.CreateEntity(true);
            var RefundNo = autoIncrementedRepository.getNextCode("REFHJS", request.getMallID(), "HJServiceReceiveOrder", "RefundOrderID", "00000000000000");
            order.getLogs().add(new OperateLog(order.getUserID(), user.getUserName(), LocalDateTime.now(), "用户发起退款操作"));
            if (order.getPayType().equals(ServicePayTypeEnum.CASH.getCode())) {
                Double price = order.getPayAmount() / order.getNum();
                var refunOrder = CommonRefundOrder.CreateEntity(CommonRefundOrder.class);
                refunOrder.setMallid(request.getMallID());
                refunOrder.setOrderNo(order.getOrderNo());
                refunOrder.setOrderSource(RefundOrderSourceEnum.RECEIVE_SERVICE.getCode());
                refunOrder.setRefundAmount(price * request.getCount());
                refunOrder.setOrderRefundStatus(ServiceOrderRefundStatusEnum.REFUNDING.getCode());
                refunOrder.setPayOrderID(order.getPayOrderID());
                List<OperateLog> refunOrderlog = new ArrayList<>() {{
                    add(new OperateLog(order.getUserID(), user.getUserName(), LocalDateTime.now(), "发起退款申请"));
                }};
                var refResult = clientPay.createRefund(new RefundRequest(price * request.getCount(), user.getID(), order.getOrderNo(), "荟聚定制服务，用户发起退款操作", RefundNo));
                if (refResult.getCode() == 1) {
                    dborder.setRefundOrderID(refResult.getData().RefundId);
                    refunOrder.setRefundOrderID(refResult.getData().RefundId);
                    dborder.setOrderRefundStatus(ServiceOrderRefundStatusEnum.REFUNDING.getCode());
                    order.getLogs().add(new OperateLog(order.getUserID(), user.getUserName(), LocalDateTime.now(), "微信支付已受理退款，钱款将在1-7个工作日内返还您的账户"));
                    refunOrderlog.add(new OperateLog(order.getUserID(), user.getUserName(), LocalDateTime.now(), "微信支付已受理退款，钱款将在1-7个工作日内返还您的账户"));
                } else {
                    order.getLogs().add(new OperateLog(order.getUserID(), user.getUserName(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));
                    refunOrderlog.add(new OperateLog(order.getUserID(), user.getUserName(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));
                }
                refunOrder.setLogs(refunOrderlog);
                commonRefundOrderRepository.saveEntity(refunOrder);
            } else if (order.getPayType().equals(ServicePayTypeEnum.SCORE.getCode())) {
                dborder.setRefundOrderID(RefundNo);
                Double price = order.getPayBonus() / order.getNum();
                BonusPostRequest bonusPost = new BonusPostRequest();
                bonusPost.setBonus(price * request.getCount());
                bonusPost.setBonusAction(2000);
                bonusPost.setBonusTime(LocalDateTime.now());
                bonusPost.setCreatorID(user.getID());
                bonusPost.setCreator(user.getUserName());
                bonusPost.setMallID(request.getMallID());
                bonusPost.setReason(String.format("服务平台-%s退款", order.getType().equals(ServiceTypeEnum.GOODSCOLLECTION.getCode()) ? "便民服务" : "礼品包装").concat(order.getOrderNo()));
                bonusPost.setUserID(user.getID());
                bonusPost.setCost(0);
                bonusPost.setPwd("");
                bonusPost.setRefID(String.format("%d_%d_%s", request.getMallID(), user.getID(), RefundNo));
                var bonusResult = clientUser.ModifyVipBonus(bonusPost);
                if (bonusResult.getCode() == 1) {
                    if (couponList.size() == request.getCount()) {
                        dborder.setOrderRefundStatus(ServiceOrderRefundStatusEnum.REFUNDED.getCode());
                        dborder.setOrderStatus(ServiceOrderPayStatusEnum.PAY_CANCEL.getCode());
                    } else {
                        dborder.setOrderRefundStatus(ServiceOrderRefundStatusEnum.PARTIAL_REFUND_SUCCESS.getCode());
                    }

                    //region 发消息模板 推送消息
                    try {
                        asyncService.asyncDo(() -> {
                            var sendRequest = new SendMessageRequest();
                            sendRequest.Module = "custombusiness";
                            if (order.getType() == 1) {
                                sendRequest.Event = "HuiJu_GoodsCollection_Refund";//便民服务
                            } else {
                                sendRequest.Event = "HuiJu_GiftWrapping_Refund";//礼品包装
                            }
                            Map<String, String> parameters = new HashMap<>();
                            parameters.put("ServiceName", String.format("%s,%s,退积分成功", ServiceTypeEnum.getDesc(order.getType()), order.getItemName()));
                            parameters.put("Address", order.getAddress());
                            parameters.put("RefundTime", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), ""));// DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(),""));//退款成功时间
                            parameters.put("OrderNo", order.getOrderNo());
                            sendRequest.Parameters = parameters;
                            sendRequest.MallId = order.getMallid();
                            var userAuth = new UserAuth();
                            userAuth.UserId = order.getUserID();
                            userAuth.UserType = 1;
                            sendRequest.UserAuth = userAuth;
                            messageCenterClient.sendMessage(sendRequest);
                        });
                    } catch (Exception exception) {

                    }
                    //endregion

                    order.getLogs().add(new OperateLog(order.getUserID(), user.getUserName(), LocalDateTime.now(), "退积分成功"));
                    var listvcode = couponList.stream().map(x -> x.VCode).collect(Collectors.toList());
                    var cancelResult = clientCoupon.CancelByVCodes(new CancelByVCodesParam() {{
                        MallID = request.getMallID();
                        UID = request.getUserId();
                        VCodes = listvcode.subList(0, request.getCount());
                        ChangeChannel = order.getType().equals(ServiceTypeEnum.GOODSCOLLECTION) ? 47 : 48;
                        ChangePlatform = 9;
                    }});
                    if (cancelResult.getCode() == 1) {
                        order.getLogs().add(new OperateLog(order.getUserID(), user.getUserName(), LocalDateTime.now(), String.format("券作废成功:%s", Joiner.on(",").join(listvcode.subList(0, request.getCount())))));
                    } else {
                        order.getLogs().add(new OperateLog(order.getUserID(), user.getUserName(), LocalDateTime.now(), String.format("券作废失败:%s", cancelResult.getMessage())));
                        ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest = new ModifyVipBonusRevokeRequest();
                        modifyVipBonusRevokeRequest.setMallID(bonusPost.getMallID());
                        modifyVipBonusRevokeRequest.setUserID(bonusPost.getUserID());
                        modifyVipBonusRevokeRequest.setBonusAction(bonusPost.getBonusAction());
                        modifyVipBonusRevokeRequest.setBonus(-bonusPost.getBonus());
                        modifyVipBonusRevokeRequest.setRollBackRefID(bonusPost.getRefID() + "_Revoke");
                        modifyVipBonusRevokeRequest.setRefID(bonusPost.getRefID());
                        var revokeResult = clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
                        if (revokeResult.getCode() == 1) {
                            order.getLogs().add(new OperateLog(user.getID(), user.getUserName(), LocalDateTime.now(), "券作废失败，退回积分成功"));
                            if (couponList.size() == request.getCount()) {
                                order.setOrderRefundStatus(ServiceOrderRefundStatusEnum.REFUNDED.getCode());
                            } else {
                                order.setOrderRefundStatus(ServiceOrderRefundStatusEnum.PARTIAL_REFUND_SUCCESS.getCode());
                            }
                        } else {
                            order.setOrderRefundStatus(ServiceOrderRefundStatusEnum.REFUND_FAIL.getCode());
                            order.getLogs().add(new OperateLog(user.getID(), user.getUserName(), LocalDateTime.now(), "券作废失败，退回积分失败"));
                        }

                    }

                } else {
                    order.getLogs().add(new OperateLog(order.getUserID(), user.getUserName(), LocalDateTime.now(), String.format("退积分失败:%s", bonusResult.getMessage())));
                }
            }
            dborder.setLogs(order.getLogs());
            hjServiceReceiveOrderRepository.saveEntity(dborder);
            return true;
        } else {
            throw new BizException(couponListData.getCode(), couponListData.getMessage());
        }
    }

    /**
     * 退款通知
     *
     * @param request
     * @return
     */
    public PayNotifyResponse HJSRefundOrderNotify(AppRefundNotify request) {
        var refunOrder = commonRefundOrderRepository.queryOne(Criteria.where("OrderRefundStatus").is(ServiceOrderRefundStatusEnum.REFUNDING.getCode()).and("RefundOrderID").is(request.RefundId));
        if (refunOrder == null) {
//            return new PayNotifyResponse(0, "支付订单不存在");
            return new PayNotifyResponse(0, String.format("退款单号为:%s的退款订单未找到", request.RefundId));
        }
        var order = hjServiceReceiveOrderRepository.queryOne(Criteria.where("OrderRefundStatus").is(ServiceOrderRefundStatusEnum.REFUNDING.getCode()).and("RefundOrderID").is(request.RefundId));
        if (order == null) {
            return new PayNotifyResponse(0, String.format("退款单号为:%s的退款订单未找到", request.RefundId));
        }
        var user = getCurrUser(new BaseUserIdRequest() {{
            setMallID(order.getMallid());
            setUserId(order.getUserID());
        }});
        var vcodeList = order.getCouponInfoList().stream().map(x -> x.getCouponVCode()).collect(Collectors.toList());


        CommonRefundOrder dbrefunOrder = refunOrder.CreateEntity();
        HJServiceReceiveOrder dborder = order.CreateEntity();
        var couponListData = clientCoupon.getMyCouponList(new GetMyCouponListParam() {{
            MallID = order.getMallid();
            UserID = order.getUserID();
            VCodeList = vcodeList;
            MinID = 0L;
            PageSize = 200;
        }});
        OperateLog log = null;
        if (couponListData.getCode() == 1) {
            int count = (int) (refunOrder.getRefundAmount() / (order.getPayAmount() / order.getNum()));
            var couponList = couponListData.getData().stream().filter(x -> x.UseState == 3 || x.UseState == 2).collect(Collectors.toList());
            if (request.Success) {
                refunOrder.getLogs().add(new OperateLog(order.getUserID(), user.getUserName(), LocalDateTime.now(), "退款成功"));
                if (count == couponList.size()) {
                    dbrefunOrder.setOrderRefundStatus(ServiceOrderRefundStatusEnum.REFUNDED.getCode());
                    dborder.setOrderRefundStatus(ServiceOrderRefundStatusEnum.REFUNDED.getCode());
                    dborder.setOrderStatus(ServiceOrderPayStatusEnum.PAY_CANCEL.getCode());
                } else {
                    dbrefunOrder.setOrderRefundStatus(ServiceOrderRefundStatusEnum.PARTIAL_REFUND_SUCCESS.getCode());
                    dborder.setOrderRefundStatus(ServiceOrderRefundStatusEnum.PARTIAL_REFUND_SUCCESS.getCode());
                }
                var listvcode = couponList.stream().sorted((x, y) -> x.getUseState() > y.getUseState() ? 1 : 0).map(x -> x.VCode).collect(Collectors.toList());
                var cancelResult = clientCoupon.CancelByVCodes(new CancelByVCodesParam() {{
                    MallID = order.getMallid();
                    UID = order.getUserID();
                    VCodes = listvcode.subList(0, count);
                    ChangeChannel = order.getType().equals(ServiceTypeEnum.GOODSCOLLECTION) ? 47 : 48;
                    ChangePlatform = 9;
                }});
                if (cancelResult.getCode() == 1) {
                    log = new OperateLog(order.getUserID(), user.getUserName(), LocalDateTime.now(), String.format("券作废成功:%s", Joiner.on(",").join(listvcode.subList(0, count))));
                    var entity = serviceReceiveItemInfoRepository.queryById(order.getItemID());
                    HJServiceReceiveItemInfo tempentity = entity.CreateEntity();
                    tempentity.setInventory(entity.getInventory() + order.getNum());
                    serviceReceiveItemInfoRepository.saveEntity(tempentity);
                } else {
                    log = new OperateLog(order.getUserID(), user.getUserName(), LocalDateTime.now(), String.format("券作废失败:%s", Joiner.on(",").join(listvcode.subList(0, count))));
                }

                //region 发消息模板 推送消息
                try {
                    asyncService.asyncDo(() -> {
                        var sendRequest = new SendMessageRequest();
                        sendRequest.Module = "custombusiness";
                        if (order.getType() == 1) {
                            sendRequest.Event = "HuiJu_GoodsCollection_Refund";//便民服务
                        } else {
                            sendRequest.Event = "HuiJu_GiftWrapping_Refund";//礼品包装
                        }
                        Map<String, String> parameters = new HashMap<>();
                        parameters.put("ServiceName", String.format("%s,%s,退款成功", ServiceTypeEnum.getDesc(order.getType()), order.getItemName()));
                        parameters.put("Address", order.getAddress());
                        parameters.put("RefundTime", request.RefundTime);// DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(),""));//退款成功时间
                        parameters.put("OrderNo", order.getOrderNo());
                        sendRequest.Parameters = parameters;
                        sendRequest.MallId = order.getMallid();
                        var userAuth = new UserAuth();
                        userAuth.UserId = order.getUserID();
                        userAuth.UserType = 1;
                        sendRequest.UserAuth = userAuth;
                        messageCenterClient.sendMessage(sendRequest);
                    });
                } catch (Exception exception) {

                }
                //endregion

            } else {
                log = new OperateLog(order.getUserID(), user.getUserName(), LocalDateTime.now(), String.format("退款失败:%s", request.ErrMsg));
                dbrefunOrder.setOrderRefundStatus(ServiceOrderRefundStatusEnum.REFUND_FAIL.getCode());
                refunOrder.getLogs().add(log);
            }
            order.getLogs().add(log);
            dborder.setLogs(order.getLogs());
            dbrefunOrder.setLogs(refunOrder.getLogs());
            hjServiceReceiveOrderRepository.saveEntity(dborder);
            commonRefundOrderRepository.saveEntity(dbrefunOrder);
            return new PayNotifyResponse(1);
        } else {
            return new PayNotifyResponse(couponListData.getCode(), couponListData.getMessage());
        }
    }

    public List<RetListResponse> getRetList(OrderDetailRequest request) {
        var order = hjServiceReceiveOrderRepository.queryOne(
                Criteria.where("OrderNo").is(request.getOrderNO()).
                        and("MallID").is(request.getMallID()).
                        and("UserID").is(request.getUserId()));
        if (order == null) {
            throw new BizException(0, "未找到订单");
        }
        if (!order.getUserID().equals(request.getUserId())) {
            throw new BizException(0, "非法访问数据");
        }
        Double price = 0d;
        if (order.getPayType() == ServicePayTypeEnum.CASH.getCode()) {
            price = order.getPayAmount() / order.getNum();
        } else {
            price = order.getPayBonus() / order.getNum();
        }
        final Double fprice = price;
        var list = commonRefundOrderRepository.query(
                Criteria.where("OrderNo").is(order.getOrderNo()).
                        and("PayOrderID").is(order.getPayOrderID()).
                        and("OrderSource").is(RefundOrderSourceEnum.RECEIVE_SERVICE.getCode()), RetListResponse.class, (x, y) -> {
                    if (fprice > 0) {
                        y.setNum((int) (x.getRefundAmount() / fprice));
                    }
                });
        return list;
    }

    public Boolean orderExpire() {
        var orders = hjServiceReceiveOrderRepository.query(Criteria.where("OrderStatus").is(ServiceOrderPayStatusEnum.PAY_WAIT.getCode()));
        orders = orders.stream().filter(x -> x.getCreateTime().isBefore(LocalDateTime.now().plusMinutes(-15))).collect(Collectors.toList());
        for (var order : orders) {
            order.getLogs().add(new OperateLog(0, "服务", LocalDateTime.now(), "订单超时未支付，取消订单"));
            HJServiceReceiveOrder dbOrder = order.CreateEntity();
            dbOrder.setOrderStatus(ServiceOrderPayStatusEnum.PAY_FAIL.getCode());
            dbOrder.setLogs(order.getLogs());
            hjServiceReceiveOrderRepository.saveEntity(dbOrder);
        }
        return true;
    }

    public Boolean CouponExpirNotify(CouponExpireNotifyRequest request) {
        if (redisUtils.getLock(String.format("mallid_%d:userId_%d:couponCode_%s", request.getMallID(), request.getUserID(), request.getvCode()), 1, 3000L)) {
            var where = createMallIdCriteria(new BaseMallIDRequest() {{
                setMallID(request.getMallID());
            }});
            where.and("UserID").is(request.getUserID());
            var userOrders = hjServiceReceiveOrderRepository.query(where);
            for (HJServiceReceiveOrder itemOrder : userOrders) {
                for (ReceiveOrderCouponInfoModel itemCoupon : itemOrder.getCouponInfoList()) {
                    if (itemCoupon.getCouponVCode().equals(request.getvCode())) {
                        refundforService(new RefundforServiceRequest() {{
                            setId(itemOrder.getId());
                            setCount(1);
                            setUserId(request.getUserID());
                            setMallID(request.getMallID());
                        }});
                        return true;
                    }
                }
            }
            return true;
        }
        throw new BizException(0, "请求过于频繁");
    }
    // endregion

    //region 广播服务,失物招领

    @Autowired
    private ServiceRegisterConfigRepository serviceRegisterConfigRepository;

    @Autowired
    private BroadcastRegistrationRecordRepository broadcastRegistrationRecordRepository;

    @Autowired
    private LostArticleRegistrationRecordRepository lostArticleRegistrationRecordRepository;

    @Autowired
    private ServiceRegisterCategoryRepository serviceRegisterCategoryRepository;

    /**
     * 根据类型和商场ID全局配置
     *
     * @param request
     * @return
     */
    public BizResult<ServiceRegisterConfigDto> getServiceRegisterConfig(GetServiceRegisterConfigRequest request) {
        var config = serviceRegisterConfigRepository.getConfigByTypeAndMallID(request.getMallID(), request.getType());
        if (config == null) {
            return new BizResult<>(null);
        }
        ServiceRegisterConfigDto dto = ModelConverterUtil.toVo(config, ServiceRegisterConfigDto.class);
        if (request.getType() == 4) {
            var categories = serviceRegisterCategoryRepository.getServiceRegisterCategoryList(config.getId());
            dto.setCategories(ModelConverterUtil.toVos(categories, ServiceRegisterCategoryDto.class));
        }
        return new BizResult<>(dto);
    }

    //region 广播


    /**
     * 分页获取广播登记记录
     *
     * @param request
     * @return
     */
    public Pager<BroadcastRegistrationRecordDto> getBroadcastRegistrationRecordList(BroadcastRegistrationRecordRequest request) {
        var where = Criteria.where("UserId")
                .is(LoginUtil.getUserId()).and("MallID").is(request.getMallID());
        if (request.getOrderStatus() != null) {
            where.and("OrderStatus").is(request.getOrderStatus());
        }

        return
                broadcastRegistrationRecordRepository.getPage(request.getPage().getPageIndex(), request.getPage().getPageSize(),
                        where,
                        BroadcastRegistrationRecordDto.class);
    }

    /**
     * 获取广播记录详情
     *
     * @param request
     * @return
     */
    public BizResult<BroadcastRegistrationRecordDto> getBroadcastRegistrationRecord(HuiJuServiceIDRequest request) {
        var entity = broadcastRegistrationRecordRepository.getRecordByIdAndUserId(request.getId(), LoginUtil.getUserId(), request.getMallID());
        if (entity == null) {
            return new BizResult<>(0, "未找到订单记录");
        } else {
            var resultRes = ModelConverterUtil.toVo(entity, BroadcastRegistrationRecordDto.class);
            return new BizResult<>(resultRes);
        }
    }

    /**
     * 取消广播订单
     *
     * @param request
     * @return
     */
    public BizResult cancelBroadcast(HuiJuServiceIDRequest request) {
        var entity = broadcastRegistrationRecordRepository.getRecordByIdAndUserId(request.getId(), LoginUtil.getUserId(), request.getMallID());
        if (entity == null) {
            return new BizResult<>(0, "未找到订单记录");
        }
        if (entity.getAuditStatus() != 1) {
            return new BizResult<>(0, "该订单无法取消，请联系客服处理。");
        }
        var bool = broadcastRegistrationRecordRepository.cancelOrder(request.getId());
        if (bool) {

            //region 发消息模板 推送消息
            try {
                asyncService.asyncDo(() -> {
                    var sendRequest = new SendMessageRequest();
                    sendRequest.Module = "custombusiness";
                    sendRequest.Event = "HuiJu_RadioBroadcast_Cancel";
                    Map<String, String> parameters = new HashMap<>();
                    parameters.put("ServiceName", String.format("%s,%s,取消订单", ServiceTypeEnum.getDesc(3), entity.getCategoryName()));
                    parameters.put("CancelTime", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), ""));// DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(),""));//退款成功时间
                    parameters.put("OrderNo", entity.getOrderNo());
                    sendRequest.Parameters = parameters;
                    sendRequest.MallId = entity.getMallid();
                    var userAuth = new UserAuth();
                    userAuth.UserId = entity.getUserId();
                    userAuth.UserType = 1;
                    sendRequest.UserAuth = userAuth;
                    messageCenterClient.sendMessage(sendRequest);
                });
            } catch (Exception exception) {

            }
            //endregion

            return new BizResult();
        } else {
            return new BizResult<>(0, "取消失败，请刷新重试.");
        }
    }

    /**
     * 广播下单
     *
     * @return
     */
    public BizResult<BroadcastRegistrationRecordDto> broadcastRegistration(BroadcastRegistrationRequest request) {
        var config = serviceRegisterConfigRepository.getConfigByTypeAndMallID(
                request.getMallID(), 3);
        if (config == null) {
            return new BizResult<>(0, "无可用的广播服务");
        }
        if (config.getCategories() == null || config.getCategories().size() == 0) {
            return new BizResult<>(0, "无可用的广播类型");
        }
        //region 获取用户信息
        var userRes = clientUser.getUser(new GetUserRequest(request.getMallID(), "", LoginUtil.getUserId()));
        if (userRes.getCode() != 1) {
            return new BizResult<>(userRes.getCode(), userRes.getMessage());
        } else if (userRes.getData() == null) {
            return new BizResult<>(0, "获取用户信息失败");
        }
        //endregion
        var category = config.getCategories().stream().filter(item -> item.getId().equals(request.getCategoryId())).findFirst().orElse(null);
        HJBroadcastRegistrationRecord record = new HJBroadcastRegistrationRecord();
        record.setCategoryName(category.getName());
        record.setUserName(userRes.getData().getNickName());
        record.setUserId(LoginUtil.getUserId());
        record.setMobile(userRes.getData().getMobile());
        record.setCategoryId(request.getCategoryId());
        record.setBroadcastContent(request.getBroadcastContent());
        record.setBroadcastsNumber(request.getBroadcastsNumber());
        record.setBroadcastsRemarks(request.getBroadcastsRemarks());
        record.setMallid(request.getMallID());
        //record.setLostArticleName(record.getLostArticleName());
        OperateLog log = new OperateLog(LoginUtil.getUserId(), userRes.getData().getNickName(), LocalDateTime.now(), "广播登记");
        record.setLogs(new ArrayList<>() {{
            add(log);
        }});
        record = broadcastRegistrationRecordRepository.createRecord(record);

        //region 发消息模板 推送消息
        try {
            HJBroadcastRegistrationRecord finalRecord = record;
            asyncService.asyncDo(() -> {
                var sendRequest = new SendMessageRequest();
                sendRequest.Module = "custombusiness";
                sendRequest.Event = "HuiJu_RadioBroadcast_Success";
                Map<String, String> parameters = new HashMap<>();
                parameters.put("ServiceName", String.format("%s,%s,下单成功", ServiceTypeEnum.getDesc(3), category.getName()));
                parameters.put("CreateTime", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), ""));// DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(),""));//退款成功时间
                parameters.put("OrderNo", finalRecord.getOrderNo());
                sendRequest.Parameters = parameters;
                sendRequest.MallId = request.getMallID();
                var userAuth = new UserAuth();
                userAuth.UserId = LoginUtil.getUserId();
                userAuth.UserType = 1;
                sendRequest.UserAuth = userAuth;
                messageCenterClient.sendMessage(sendRequest);
            });
        } catch (Exception exception) {

        }
        //endregion

        try {
            var sendmsgResult = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("QMSendMessage");
                setArgs(new ArrayList<>() {{
                    add(String.valueOf(ServiceTypeEnum.RADIOBROADCAST.getCode()));
                    add(ServiceTypeEnum.RADIOBROADCAST.getDesc());
                    add("text");
                    add(String.format("%s,顾客提交了一笔订单，请前往后台处理:%s",
                            ServiceTypeEnum.RADIOBROADCAST.getDesc(), site_mp_m_domain.concat("a/custom/hj/broadcastRecord?mallID=").concat(String.valueOf(request.getMallID()))));
                }});
            }});
            if (sendmsgResult.getCode() == 1) {
                var res = sendmsgResult.getFormatData(SendMsgResult.class);
                if (res.getErrcode() == 0) {
                    broadcastRegistrationRecordRepository.addLogs(record.getId(), new OperateLog(LoginUtil.getUserId(), userRes.getData().getNickName(), LocalDateTime.now(), "推送消息至智能客服成功"));
                } else {
                    broadcastRegistrationRecordRepository.addLogs(record.getId(),
                            new OperateLog(LoginUtil.getUserId(), userRes.getData().getNickName(),
                                    LocalDateTime.now(), String.format("推送消息至智能客服失败:%s", res.getErrmsg())));
                }
            } else {
                broadcastRegistrationRecordRepository.addLogs(record.getId(), new OperateLog(LoginUtil.getUserId(), userRes.getData().getNickName(), LocalDateTime.now(), "推送消息至智能客服失败"));
            }
        } catch (Exception ex) {
            broadcastRegistrationRecordRepository.addLogs(record.getId(),
                    new OperateLog(LoginUtil.getUserId(), userRes.getData().getNickName(),
                            LocalDateTime.now(), String.format("推送消息至智能客服失败:%s", ex.getMessage())));
        }


        if (record.getId() > 0) {
            return new BizResult(ModelConverterUtil.toVo(record, BroadcastRegistrationRecordDto.class));
        } else {
            return new BizResult(0, "登记失败，请联系客服台");
        }
    }
    //endregion  广播

    //region 失物

    /**
     * 获取失物订单列表
     *
     * @param request
     * @return
     */
    public Pager<LostArticleRegistrationRecordDto> getLostArticleRegistrationRecordList(LostArticleRegistrationRecordRequest request) {
        var where = Criteria.where("MallID").is(request.getMallID()).and("ProjectType").is(request.getProjectType());
        if (request.getProjectType() == 2) {
            where.and("UserId")
                    .is(LoginUtil.getUserId());
        } else if (request.getProjectType() == 1) {
            where.and("OrderStatus")
                    .ne(2);
        }
        if (request.getLostArticleStatus() != null) {
            where.and("LostArticleStatus").is(request.getLostArticleStatus());
        }
        return
                lostArticleRegistrationRecordRepository.getPage(request.getPage().getPageIndex(), request.getPage().getPageSize(),
                        where,
                        LostArticleRegistrationRecordDto.class);

    }

    /**
     * 获取失物记录详情
     *
     * @param request
     * @return
     */
    public BizResult<LostArticleRegistrationRecordDto> getLostArticleRegistrationRecord(HuiJuServiceIDRequest request) {
        var entity = lostArticleRegistrationRecordRepository.getRecordById(request.getId(), request.getMallID());
        if (entity == null) {
            return new BizResult<>(0, "未找到订单记录");
        } else {
            var resultRes = ModelConverterUtil.toVo(entity, LostArticleRegistrationRecordDto.class);
            return new BizResult<>(resultRes);
        }
    }

    /**
     * 变更失物记录的状态
     * （取消订单，已找到）
     *
     * @param request
     * @return
     */
    public BizResult updateLostArticleStatus(UpdateLostArticleStatusRequest request) {
        var entity = lostArticleRegistrationRecordRepository.getRecordByIdAndUserId(request.getId(), LoginUtil.getUserId(), request.getMallID());
        if (entity == null) {
            return new BizResult<>(0, "未找到订单记录");
        }
        //取消订单
        if (request.getStatus() == 1) {
            if (entity.getOrderStatus() != 1) {
                return new BizResult<>(0, "该订单无法取消，请刷新重试。");
            }
            var cancel = lostArticleRegistrationRecordRepository.cancelOrder(entity);
            if (!cancel) {
                return new BizResult<>(0, "取消失败，请刷新重试.");
            }

            //region 发消息模板 推送消息
            try {
                HJLostArticleRegistrationRecord finalRecord = lostArticleRegistrationRecordRepository.getRecordById(request.getId(), request.getMallID());
                asyncService.asyncDo(() -> {
                    var sendRequest = new SendMessageRequest();
                    sendRequest.Module = "custombusiness";
                    sendRequest.Event = "HuiJu_LostAndFound_Cancel";
                    Map<String, String> parameters = new HashMap<>();
                    parameters.put("ServiceName", String.format("%s,%s,取消订单", ServiceTypeEnum.getDesc(4), finalRecord.getCategoryName()));
                    parameters.put("CancelTime", DateTimeUtil.getLocalDateTimeToStr(finalRecord.getUpdateTime(), ""));
                    parameters.put("Address", finalRecord.getAddress());
                    parameters.put("OrderNo", finalRecord.getOrderNo());
                    sendRequest.Parameters = parameters;
                    sendRequest.MallId = request.getMallID();
                    var userAuth = new UserAuth();
                    userAuth.UserId = finalRecord.getUserId();
                    userAuth.UserType = 1;
                    sendRequest.UserAuth = userAuth;
                    messageCenterClient.sendMessage(sendRequest);
                });
            } catch (Exception exception) {

            }
            //endregion

        }
        //已找到
        else if (request.getStatus() == 2) {
            if (entity.getOrderStatus() != 1) {
                return new BizResult<>(0, "该订单异常，请联系客服");
            }
            HJLostArticleRegistrationRecord recruitmentOrder = null;
            if (StringUtils.isNotEmpty(request.getRecruitmentOrderNo())) {
                recruitmentOrder = lostArticleRegistrationRecordRepository.getRecruitmentOrder(request.getMallID(), request.getRecruitmentOrderNo());
                if (recruitmentOrder == null) {
                    return new BizResult<>(0, "招领登记订单不存在.");
                }
                if (recruitmentOrder.getOrderStatus() != 1) {
                    return new BizResult<>(0, "招领登记订单不存在.");
                }
            }
            var complete = lostArticleRegistrationRecordRepository.completeOrder(request.getId(), request.getRecruitmentOrderNo());
            if (!complete) {
                return new BizResult<>(0, "操作失败，请刷新重试.");
            }

            //region 发消息模板 推送消息
            try {
                HJLostArticleRegistrationRecord finalRecord = lostArticleRegistrationRecordRepository.getRecordById(request.getId(), request.getMallID());
                asyncService.asyncDo(() -> {
                    var sendRequest = new SendMessageRequest();
                    sendRequest.Module = "custombusiness";
                    sendRequest.Event = "HuiJu_LostAndFound_Done";
                    Map<String, String> parameters = new HashMap<>();
                    parameters.put("ServiceName", String.format("%s,%s,已找到", ServiceTypeEnum.getDesc(4), finalRecord.getCategoryName()));
                    parameters.put("Time", DateTimeUtil.getLocalDateTimeToStr(finalRecord.getUpdateTime(), ""));
                    parameters.put("Address", finalRecord.getAddress());
                    parameters.put("OrderNo", finalRecord.getOrderNo());
                    sendRequest.Parameters = parameters;
                    sendRequest.MallId = request.getMallID();
                    var userAuth = new UserAuth();
                    userAuth.UserId = finalRecord.getUserId();
                    userAuth.UserType = 1;
                    sendRequest.UserAuth = userAuth;
                    messageCenterClient.sendMessage(sendRequest);
                });
            } catch (Exception exception) {

            }
            //endregion

            if (recruitmentOrder != null) {
                var isUpdateRecruitmentOrderStatus = lostArticleRegistrationRecordRepository.UpdateRecruitmentOrderStatus(
                        recruitmentOrder.getId(), entity.getOrderNo(), request.getMallID(),
                        entity.getUserName(), entity.getUserId(), entity.getMobile());
                lostArticleRegistrationRecordRepository.addLog(request.getId(),
                        new OperateLog(0, "", LocalDateTime.now(), "关联订单【" + recruitmentOrder.getOrderNo() + "】" + (isUpdateRecruitmentOrderStatus ? "处理成功" : "处理失败")));
            }
        } else {
            return new BizResult<>(0, "参数异常");
        }
        return new BizResult();
    }

    /**
     * 失物登记
     *
     * @param request
     * @return
     */
    public BizResult<LostArticleRegistrationRecordDto> lostArticleRegistration(LostArticleRegistrationRequest request, boolean isAIMessage) {
        var config = serviceRegisterConfigRepository.getConfigByTypeAndMallID(
                request.getMallID(), 4);
        if (config == null) {
            return new BizResult<>(0, "无可用的失物服务");
        }
        var categories = serviceRegisterCategoryRepository.getServiceRegisterCategoryList(config.getId());
        if (categories == null || categories.size() == 0) {
            return new BizResult<>(0, "无可用的失物类型");
        }
        //region 获取用户信息
        var userRes = clientUser.getUser(new GetUserRequest(request.getMallID(), "", LoginUtil.getUserId()));
        if (userRes.getCode() != 1) {
            return new BizResult<>(userRes.getCode(), userRes.getMessage());
        } else if (userRes.getData() == null) {
            return new BizResult<>(0, "获取用户信息失败");
        }
        //endregion
        var category = categories.stream().filter(item -> item.getId().equals(request.getCategoryId())).findFirst().orElse(null);
        if (category == null) {
            return new BizResult<>(0, "所选失物类型不存在");
        }
        HJLostArticleRegistrationRecord record = new HJLostArticleRegistrationRecord();
        record.setMallid(request.getMallID());
        record.setCategoryName(category.getName());
        record.setCategoryId(request.getCategoryId());
        record.setAddress(request.getAddress());
        record.setRegistrant(request.getUserName());
        if (request.getTime() == null) {
            record.setTime(LocalDate.now());
        } else {
            record.setTime(request.getTime());
        }
        record.setDesc(request.getDesc());
        record.setUserId(LoginUtil.getUserId());
        record.setUserName(userRes.getData().getNickName());
        record.setMobile(userRes.getData().getMobile());
        record.setPhotos(request.getPhotos());
        OperateLog log = new OperateLog(LoginUtil.getUserId(), record.getUserName(), LocalDateTime.now(), "失物登记");
        record.setLogs(new ArrayList<>() {{
            add(log);
        }});
        record.setParameters(ModelConverterUtil.toVos(request.getParameters(), HJServiceRegisterRecordParameter.class));
        record.setParameterCode(record.splitParameterCode());
        record = lostArticleRegistrationRecordRepository.createRecord(record);

        //region 发消息模板 推送消息
        try {
            HJLostArticleRegistrationRecord finalRecord = record;
            asyncService.asyncDo(() -> {
                var sendRequest = new SendMessageRequest();
                sendRequest.Module = "custombusiness";
                sendRequest.Event = "HuiJu_LostAndFound_Success";
                Map<String, String> parameters = new HashMap<>();
                parameters.put("ServiceName", String.format("%s,%s,下单成功", ServiceTypeEnum.getDesc(4), finalRecord.getCategoryName()));
                parameters.put("CreateTime", DateTimeUtil.getLocalDateTimeToStr(finalRecord.getCreateTime(), ""));
                parameters.put("Address", finalRecord.getAddress());
                parameters.put("OrderNo", finalRecord.getOrderNo());
                sendRequest.Parameters = parameters;
                sendRequest.MallId = request.getMallID();
                var userAuth = new UserAuth();
                userAuth.UserId = finalRecord.getUserId();
                userAuth.UserType = 1;
                sendRequest.UserAuth = userAuth;
                messageCenterClient.sendMessage(sendRequest);
            });
        } catch (Exception exception) {

        }
        //endregion

        if(isAIMessage){ //荟聚 智能客服发消息接口
            try {
                var sendmsgResult = thirdApi.AnyMallCard(new AnyRequest() {{
                    setMallID(request.getMallID());
                    setMethod("QMSendMessage");
                    setArgs(new ArrayList<>() {{
                        add(String.valueOf(ServiceTypeEnum.LOSTANDFOUND.getCode()));
                        add(ServiceTypeEnum.LOSTANDFOUND.getDesc());
                        add("text");
                        add(String.format("%s,顾客提交了一笔订单，请前往后台处理:%s",
                                ServiceTypeEnum.LOSTANDFOUND.getDesc(), site_mp_m_domain.concat("a/custom/hj/lostArticleRecord?mallID=").concat(String.valueOf(request.getMallID()))
                        ));
                    }});
                }});
                if (sendmsgResult.getCode() == 1) {
                    var res = sendmsgResult.getFormatData(SendMsgResult.class);
                    if (res.getErrcode() == 0) {
                        lostArticleRegistrationRecordRepository.addLog(record.getId(), new OperateLog(LoginUtil.getUserId(), userRes.getData().getNickName(), LocalDateTime.now(), "推送消息至智能客服成功"));
                    } else {
                        lostArticleRegistrationRecordRepository.addLog(record.getId(),
                                new OperateLog(LoginUtil.getUserId(), userRes.getData().getNickName(),
                                        LocalDateTime.now(), String.format("推送消息至智能客服失败:%s", res.getErrmsg())));
                    }
                } else {
                    lostArticleRegistrationRecordRepository.addLog(record.getId(), new OperateLog(LoginUtil.getUserId(), userRes.getData().getNickName(), LocalDateTime.now(), "推送消息至智能客服失败"));
                }
            } catch (Exception ex) {
                lostArticleRegistrationRecordRepository.addLog(record.getId(),
                        new OperateLog(LoginUtil.getUserId(), userRes.getData().getNickName(),
                                LocalDateTime.now(), String.format("推送消息至智能客服失败:%s", ex.getMessage())));
            }
        }

        if (record.getId() > 0) {
            var result = ModelConverterUtil.toVo(record, LostArticleRegistrationRecordDto.class);
            result.setBroadcastCategoryId(config.getBroadcastCategoryId());
            return new BizResult(result);
        } else {
            return new BizResult(0, "登记失败，请联系客服台");
        }
    }

    /**
     * 模糊搜索失物订单编号
     *
     * @param request
     * @return
     */
    public BizResult<List<String>> getRecruitmentOrderNoByOrderNo(RecruitmentOrderNoByOrderNoRequest request) {
        var result = lostArticleRegistrationRecordRepository.getRecruitmentOrderNoByOrderNo(request.getOrderNo(), request.getMallID());
        return new BizResult<>(result);
    }

    /**
     * 刷失物的分类数据
     *
     * @return
     */
    public BizResult brushServiceRegisterCategoryData(BaseMallIDRequest request) {
        var config = serviceRegisterConfigRepository.getConfigByTypeAndMallID(request.getMallID(), 4);
        if (config == null) {
            return new BizResult(0, "不存在配置");
        }
        if (!CollectionUtils.isEmpty(config.getCategories())) {
            for (var item : config.getCategories()) {
                ServiceRegisterCategory category = new ServiceRegisterCategory();
                //region 基础数据
                category.setConfigId(config.getId());
                category.setMallId(config.getMallid());
                category.setCreator(config.getCreator());
                category.setCreateTime(config.getCreateTime());
                category.setCreatorId(config.getCreatorId());
                category.setUpdater(config.getUpdator());
                category.setUpdaterId(config.getUpdatorId());
                category.setUpdateTime(config.getUpdateTime());
                //endregion
                //region 分类数据
                category.setName(item.getName());
                category.setId(item.getId());
                //endregion
                serviceRegisterCategoryRepository.save(category);
            }
        }
        return new BizResult();
    }

    //endregion
    //endregion
    //region 荟聚小程序评价
    @Autowired
    private AppCommentLabelRepository appCommentLabelRepository;
    @Autowired
    private AppCommentRecordRepository appCommentRecordRepository;

    /**
     * 获取评论标签
     *
     * @return
     */
    public BizResult<List<AppCommentLabelDto>> getCommentLabel(BaseMallIDRequest request) {
        var result = appCommentLabelRepository.getLabels(request.getMallID());
        return new BizResult<>(ModelConverterUtil.toVos(result, AppCommentLabelDto.class));
    }

    /**
     * 提交反馈
     *
     * @param request
     * @return
     */
    public BizResult submitComment(SubmitCommentRequest request) {
        var record = new AppCommentRecord();
        record.setMallid(request.getMallID());
        //region 判断今天是否提交过
        var has = appCommentRecordRepository.hasCommentRecordByNowDate(LoginUtil.getUserId(), request.getMallID());
        if (has) {
            return new BizResult(0, "您今日已提交过，请明日再来");
        }
        //endregion
        //region 获取用户信息
        GetMallCardRequest getMallCardRequest = new GetMallCardRequest(request.getMallID(), LoginUtil.getUserId(), "", "");
        UserBaseResponse<GetMallCardResponse> mallCard = clientUser.getMallCard(getMallCardRequest);
        if (mallCard == null || mallCard.getData() == null) {
            return new BizResult<>(-1, "该用户不存在！", Boolean.FALSE);
        }
        if (mallCard.getCode() != 1) {
            return new BizResult<>(mallCard.getCode(), mallCard.getMessage(), Boolean.FALSE);
        }
        record.setMobile(mallCard.getData().getMobile());
        record.setCardNo(mallCard.getData().getCardNo());
        record.setUserId(mallCard.getData().getUID());
        //endregion
        //region 初始化数据
        record.setCreateTime(LocalDateTime.now());
        record.setIsDel(false);
        record.setUpdateTime(LocalDateTime.now());
        record.setLabelId(request.getLabelId());
        record.setContent(request.getContent());
        record.setStarLevel(request.getStarLevel());
        //endregion
        //region 获取标签
        if (request.getLabelId() != null && request.getLabelId() > 0) {
            var label = appCommentLabelRepository.getLabel(request.getLabelId());
            if (label == null) {
                return new BizResult(0, "所选标签不存在，请刷新页面重试");
            }
            record.setLabelName(label.getName());
        }
        //endregion
        record = appCommentRecordRepository.saveEntity(record);
        if (record.getId() > 0) {
            return new BizResult();
        } else {
            return new BizResult(0, "反馈失败");
        }
    }

    /**
     * 今日是否提交过
     *
     * @return
     */
    public BizResult<Boolean> hasSubmitCommentByDay(BaseMallIDRequest request) {
        var has = appCommentRecordRepository.hasCommentRecordByNowDate(LoginUtil.getUserId(), request.getMallID());
        return new BizResult<>(has);
    }

    /**
     * 获取今日提交数据
     */
    public BizResult<AppCommentRecordDto> GetCommentRecordByDay(BaseMallIDRequest request) {
        var record = appCommentRecordRepository.GetCommentRecordByNowDate(LoginUtil.getUserId(), request.getMallID());
        return new BizResult<>(ModelConverterUtil.toVo(record, AppCommentRecordDto.class));
    }
    //endregion

    //region

    /**
     * 全部订单列表
     *
     * @param request
     * @return
     */
    public Pager<ServiceOrderResponse> serviceOrderList(ServiceOrderRequest request) {
        long totalCount = 0;
        var dto = new ArrayList<ServiceOrderResponse>();

        if (request.getType() == null || request.getType() == 0) {
            //便民服务、礼品包装
            Criteria gWhere = Criteria.where("UserID").is(LoginUtil.getUserId()).and("MallID").is(request.getMallID());
            gWhere.and("Type").in(new ArrayList<>() {{
                add(1);
                add(2);
            }});
            var gOrder = hjServiceReceiveOrderRepository.getPage(request.getPage().getPageIndex(),
                    request.getPage().getPageSize(),
                    gWhere, ServiceReceiveOrderorderListResponse.class);
            if (gOrder != null && gOrder.getData() != null) {
                totalCount += gOrder.getTotalCount();
                var ngOrder = gOrder.getData().stream().map(x -> {
                    ServiceOrderResponse temp = new ServiceOrderResponse();
                    temp.setType(x.getType());
                    temp.setId(x.getId());
                    temp.setOrderNo(x.getOrderNo());
                    temp.setCreateTime(x.getCreateTime());
                    temp.setOrderStatus(x.getOrderStatus());
                    temp.setItemName(x.getItemName());
                    temp.setPayType(x.getPayType());
                    temp.setPayAmount(x.getPayAmount());
                    temp.setPayBonus(x.getPayBonus());
                    temp.setExpireTime(x.getExpireTime());
                    return temp;
                }).collect(Collectors.toList());
                dto.addAll(ngOrder);
            }

            //广播服务
            Criteria broadcastWhere = Criteria.where("UserId").is(LoginUtil.getUserId()).and("MallID").is(request.getMallID());
            var broadcastOrder = broadcastRegistrationRecordRepository.getPage(request.getPage().getPageIndex(), request.getPage().getPageSize(),
                    broadcastWhere,
                    BroadcastRegistrationRecordDto.class);
            if (broadcastOrder != null && broadcastOrder.getData() != null) {
                totalCount += broadcastOrder.getTotalCount();
                var nbOrder = broadcastOrder.getData().stream().map(x -> {
                    ServiceOrderResponse temp = new ServiceOrderResponse();
                    temp.setType(3);
                    temp.setId(x.getId());
                    temp.setOrderNo(x.getOrderNo());
                    temp.setCreateTime(x.getCreateTime());
                    temp.setAuditStatus(x.getAuditStatus());
                    temp.setOrderStatus(x.getOrderStatus());
                    temp.setBroadcastStatus(x.getBroadcastStatus());
                    return temp;
                }).collect(Collectors.toList());
                dto.addAll(nbOrder);
            }

            //失物招领
            Criteria lostWhere = Criteria.where("MallID").is(request.getMallID()).and("ProjectType").is(request.getProjectType());
            if (request.getProjectType() == 2) {
                lostWhere.and("UserId")
                        .is(LoginUtil.getUserId());
            } else if (request.getProjectType() == 1) {
                lostWhere.and("OrderStatus")
                        .ne(2);
            }
            var lostOrder =
                    lostArticleRegistrationRecordRepository.getPage(request.getPage().getPageIndex(), request.getPage().getPageSize(),
                            lostWhere,
                            LostArticleRegistrationRecordDto.class);
            if (lostOrder != null && lostOrder.getData() != null) {
                totalCount += lostOrder.getTotalCount();
                var nlOrder = lostOrder.getData().stream().map(x -> {
                    ServiceOrderResponse temp = new ServiceOrderResponse();
                    temp.setType(4);
                    temp.setId(x.getId());
                    temp.setOrderNo(x.getOrderNo());
                    temp.setCreateTime(x.getCreateTime());
                    temp.setOrderStatus(x.getOrderStatus());
                    temp.setLostArticleStatus(x.getLostArticleStatus());
                    return temp;
                }).collect(Collectors.toList());
                dto.addAll(nlOrder);
            }

            //排队订单 线上 排队 预约 订单
//            var userInfo = getCurrUser(new BaseUserIdRequest() {{
//                setMallID(request.getMallID());
//                setUserId(LoginUtil.getUserId());
//            }});
//            if(userInfo != null){
//                Criteria queueWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("Mobile").is(userInfo.getMobile()).and("EntryMethodType").is(1).and("Status").in(1,2,3,4,5); //排队订单
            Criteria queueWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserID").is(LoginUtil.getUserId()).and("EntryMethodType").is(1).and("Status").in(1, 2, 3, 4, 5, 6); //排队订单

            var queueRecord =
                    queueInfoRepository.getPage(request.getPage().getPageIndex(), request.getPage().getPageSize(),
                            queueWhere,
                            QueueInfoRecordDTO.class);

            if (queueRecord != null && queueRecord.getData() != null) {
                totalCount = queueRecord.getTotalCount();
                //计算
                var nlOrder = queueRecord.getData().stream().map(x -> {
                    ServiceOrderResponse temp = new ServiceOrderResponse();
                    temp.setType(5);
                    temp.setId(x.getId());
                    temp.setOrderNo(x.getRecordNo());
                    temp.setActivityTitle(x.getActivityTitle());
                    temp.setSignNo(x.getSignNo());
                    temp.setQueueTime(x.getQueueTime());
                    temp.setQueueStatus(x.getStatus());
                    temp.setCreateTime(x.getQueueTime());
                    if (x.getStatus() == 1 || x.getStatus() == 2) {
                        LocalDateTime nowTime = LocalDateTime.now();
                        LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(), nowTime.getMonth(), nowTime.getDayOfMonth(), 0, 0, 0);
                        //计算 等位时长、等位人数(排队中、已叫号未入场)
                        Criteria waitCountWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).ne(x.getId()).and("EntryMethodType").is(1).and("Status").in(1, 2);
                        waitCountWhere.andOperator(Criteria.where("QueueTime").gt(dayTime).andOperator(
                                Criteria.where("QueueTime").lt(x.getQueueTime())
                        ));

                        long waitCount = queueInfoRepository.count(waitCountWhere);
//                            List<HJQueueInfo> queueInfoList = queueInfoRepository.query(waitCountWhere);
//                            if(!CollectionUtils.isEmpty(queueInfoList)){
//                                waitCount = queueInfoList.stream().mapToInt(HJQueueInfo::getNumber).sum();
//                            }
                        temp.setWaitCount(waitCount);


                        // 将 LocalDateTime 转换为 ZonedDateTime，以便于计算时间间隔
                        ZonedDateTime zonedDateTime = x.getQueueTime().atZone(ZoneId.systemDefault());
                        // 将 ZonedDateTime 转换为 Instant
                        Instant instant = zonedDateTime.toInstant();
                        // 获取当前时间的 Instant
                        Instant now = Instant.now();
                        // 计算时间间隔
                        Duration duration = Duration.between(instant, now);
                        // 将时间间隔转换为分钟
                        long minutes = duration.toMinutes();
                        temp.setWaitTime(minutes);
                    }
                    return temp;
                }).collect(Collectors.toList());
                dto.addAll(nlOrder);
            }
//            }

            //处理dto 排序
            dto.sort((t1, t2) -> t2.getCreateTime().compareTo(t1.getCreateTime()));

        } else {
            if (request.getType() == 1 || request.getType() == 2) {
                Criteria gWhere = Criteria.where("UserID").is(LoginUtil.getUserId()).and("MallID").is(request.getMallID()).and("Type").is(request.getType());
                switch (request.getOrderStatus()) {
                    case 1:
                        gWhere = gWhere.and("OrderStatus").is(ServiceOrderPayStatusEnum.PAY_WAIT.getCode());
                        break;
                    case 2:
                        gWhere = gWhere.and("OrderStatus").in(new ArrayList<>() {{
                            add(ServiceOrderPayStatusEnum.PAY_SUCCESS.getCode());
                            add(ServiceOrderPayStatusEnum.Success.getCode());
                        }}).and("OrderRefundStatus").in(new ArrayList<>() {{
                            add(ServiceOrderRefundStatusEnum.PARTIAL_REFUNDING.getCode());
                            add(ServiceOrderRefundStatusEnum.PARTIAL_REFUND_FAIL.getCode());
                            add(ServiceOrderRefundStatusEnum.PARTIAL_REFUND_SUCCESS.getCode());
                            add(ServiceOrderRefundStatusEnum.None.getCode());
                        }});
                        break;
                    case 3:
                        gWhere = gWhere.orOperator(Criteria.where("OrderStatus").in(new ArrayList<>() {{
                            add(ServiceOrderPayStatusEnum.PAY_CANCEL.getCode());
                            add(ServiceOrderPayStatusEnum.PAY_FAIL.getCode());
                        }}), Criteria.where("OrderRefundStatus").in(new ArrayList<>() {{
                            add(ServiceOrderRefundStatusEnum.REFUNDED.getCode());
                        }}));
                        break;
                }

                var order = hjServiceReceiveOrderRepository.getPage(request.getPage().getPageIndex(), request.getPage().getPageSize(), gWhere, ServiceReceiveOrderorderListResponse.class);

                if (order != null && order.getData() != null) {
                    totalCount = order.getTotalCount();
                    var ngOrder = order.getData().stream().map(x -> {
                        ServiceOrderResponse temp = new ServiceOrderResponse();
                        temp.setType(x.getType());
                        temp.setId(x.getId());
                        temp.setOrderNo(x.getOrderNo());
                        temp.setCreateTime(x.getCreateTime());
                        temp.setOrderStatus(x.getOrderStatus());
                        temp.setItemName(x.getItemName());
                        temp.setPayType(x.getPayType());
                        temp.setPayAmount(x.getPayAmount());
                        temp.setPayBonus(x.getPayBonus());
                        return temp;
                    }).collect(Collectors.toList());
                    dto.addAll(ngOrder);
                }

            } else if (request.getType() == 3) {
                Criteria bWhere = Criteria.where("UserId").is(LoginUtil.getUserId()).and("MallID").is(request.getMallID());
                if (request.getOrderStatus() != null) {
                    bWhere.and("OrderStatus").is(request.getOrderStatus());
                }

                var order = broadcastRegistrationRecordRepository.getPage(request.getPage().getPageIndex(), request.getPage().getPageSize(),
                        bWhere,
                        BroadcastRegistrationRecordDto.class);
                if (order != null && order.getData() != null) {
                    totalCount = order.getTotalCount();
                    var nbOrder = order.getData().stream().map(x -> {
                        ServiceOrderResponse temp = new ServiceOrderResponse();
                        temp.setType(3);
                        temp.setId(x.getId());
                        temp.setOrderNo(x.getOrderNo());
                        temp.setCreateTime(x.getCreateTime());
                        temp.setAuditStatus(x.getAuditStatus());
                        temp.setOrderStatus(x.getOrderStatus());
                        temp.setBroadcastStatus(x.getBroadcastStatus());
                        return temp;
                    }).collect(Collectors.toList());
                    dto.addAll(nbOrder);
                }

            } else if (request.getType() == 4) {
                Criteria lWhere = Criteria.where("MallID").is(request.getMallID()).and("ProjectType").is(request.getProjectType());
                if (request.getProjectType() == 2) {
                    lWhere.and("UserId")
                            .is(LoginUtil.getUserId());
                } else if (request.getProjectType() == 1) {
                    lWhere.and("OrderStatus")
                            .ne(2);
                }
                if (request.getOrderStatus() != null) {
                    lWhere.and("LostArticleStatus").is(request.getOrderStatus());
                }
                var order =
                        lostArticleRegistrationRecordRepository.getPage(request.getPage().getPageIndex(), request.getPage().getPageSize(),
                                lWhere,
                                LostArticleRegistrationRecordDto.class);
                if (order != null && order.getData() != null) {
                    totalCount = order.getTotalCount();
                    var nlOrder = order.getData().stream().map(x -> {
                        ServiceOrderResponse temp = new ServiceOrderResponse();
                        temp.setType(4);
                        temp.setId(x.getId());
                        temp.setOrderNo(x.getOrderNo());
                        temp.setCreateTime(x.getCreateTime());
                        temp.setOrderStatus(x.getOrderStatus());
                        temp.setLostArticleStatus(x.getLostArticleStatus());
                        return temp;
                    }).collect(Collectors.toList());
                    dto.addAll(nlOrder);
                }
            } else if (request.getType() == 5) {
                //线上 排队 预约 订单
//                var userInfo = getCurrUser(new BaseUserIdRequest() {{
//                    setMallID(request.getMallID());
//                    setUserId(LoginUtil.getUserId());
//                }});
//                if(userInfo != null){
//                    Criteria queueWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("Mobile").is(userInfo.getMobile()).and("EntryMethodType").is(1).and("Status").in(1,2,3,4,5); //排队订单
                Criteria queueWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserID").is(LoginUtil.getUserId()).and("EntryMethodType").is(1).and("Status").in(1, 2, 3, 4, 5); //排队订单

                var queueRecord =
                        queueInfoRepository.getPage(request.getPage().getPageIndex(), request.getPage().getPageSize(),
                                queueWhere,
                                QueueInfoRecordDTO.class);

                if (queueRecord != null && queueRecord.getData() != null) {
                    totalCount = queueRecord.getTotalCount();
                    //计算
                    var nlOrder = queueRecord.getData().stream().map(x -> {
                        ServiceOrderResponse temp = new ServiceOrderResponse();
                        temp.setType(5);
                        temp.setId(x.getId());
                        temp.setOrderNo(x.getRecordNo());
                        temp.setActivityTitle(x.getActivityTitle());
                        temp.setSignNo(x.getSignNo());
                        temp.setQueueTime(x.getQueueTime());
                        temp.setQueueStatus(x.getStatus());
                        if (x.getStatus() == 1 || x.getStatus() == 2) {
                            LocalDateTime nowTime = LocalDateTime.now();
                            LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(), nowTime.getMonth(), nowTime.getDayOfMonth(), 0, 0, 0);
                            //计算 等位时长、等位人数(排队中、已叫号未入场)
                            Criteria waitCountWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).ne(x.getId()).and("EntryMethodType").is(1).and("Status").in(1, 2);
                            waitCountWhere.andOperator(Criteria.where("QueueTime").gt(dayTime).andOperator(
                                    Criteria.where("QueueTime").lt(x.getQueueTime())
                            ));
                            long waitCount = 0;// queueInfoRepository.count(waitCountWhere);
                            List<HJQueueInfo> queueInfoList = queueInfoRepository.query(waitCountWhere);
                            if (!CollectionUtils.isEmpty(queueInfoList)) {
                                waitCount = queueInfoList.stream().mapToInt(HJQueueInfo::getNumber).sum();
                            }
                            temp.setWaitCount(waitCount);

                            // 将 LocalDateTime 转换为 ZonedDateTime，以便于计算时间间隔
                            ZonedDateTime zonedDateTime = x.getQueueTime().atZone(ZoneId.systemDefault());
                            // 将 ZonedDateTime 转换为 Instant
                            Instant instant = zonedDateTime.toInstant();
                            // 获取当前时间的 Instant
                            Instant now = Instant.now();
                            // 计算时间间隔
                            Duration duration = Duration.between(instant, now);
                            // 将时间间隔转换为分钟
                            long minutes = duration.toMinutes();
                            temp.setWaitTime(minutes);
                        }
                        return temp;
                    }).collect(Collectors.toList());
                    dto.addAll(nlOrder);
                }
            }
//            }
        }
        return new Pager<ServiceOrderResponse>(request.getPage().getPageIndex(), request.getPage().getPageSize(), totalCount, dto);

    }


    /**
     * 全部未完结订单数量
     */
    public Long serviceOrderCount(BaseMallIDRequest request) {
        long totalCount = 0;
        //便民服务、礼品包装
        Criteria gWhere = Criteria.where("UserID").is(LoginUtil.getUserId()).and("MallID").is(request.getMallID())
                .and("OrderStatus").is(ServiceOrderPayStatusEnum.PAY_WAIT.getCode());//待支付
        gWhere.and("Type").in(new ArrayList<>() {{
            add(1);
            add(2);
        }});
        totalCount += hjServiceReceiveOrderRepository.count(gWhere);

        //广播服务
        Criteria broadcastWhere = Criteria.where("UserId").is(LoginUtil.getUserId()).and("MallID").is(request.getMallID())
                .and("OrderStatus").is(1).and("BroadcastStatus").is(1);//已下单、未广播
        totalCount += broadcastRegistrationRecordRepository.count(broadcastWhere);

        //失物招领
        Criteria lostWhere = Criteria.where("MallID").is(request.getMallID()).and("ProjectType").is(2).and("UserId").is(LoginUtil.getUserId())
                .and("LostArticleStatus").is(-1);//失物，未找到
        totalCount += lostArticleRegistrationRecordRepository.count(lostWhere);

        //排队订单 线上 排队 预约 订单
        Criteria queueWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserID").is(LoginUtil.getUserId())
                .and("EntryMethodType").is(1).and("Status").in(1, 2); //排队中订单
        totalCount += queueInfoRepository.count(queueWhere);

        return totalCount;

    }
    //endregion

    public Boolean hjQueryUser(hjQueryUserRequest request) {
        var count = cdbMemberQueryIRepository.count(Criteria.
                where("MallID").is(request.getMallId()).
                and("UserId").is(request.getUserId()).
                and("CreateTime").gte(LocalDateTime.of(LocalDate.now(), LocalTime.MIN)).lt(LocalDateTime.of(LocalDate.now(), LocalTime.MAX))
        );
        if (count > 0) {
            return true;
        }
        CDBMemberQuery entity = CDBMemberQuery.CreateEntity(CDBMemberQuery.class);
        BeanUtils.copyProperties(request, entity);
        entity.setMallid(request.getMallId());
        cdbMemberQueryIRepository.saveEntity(entity);
        mqMessageUtil.sendMessage("HJCDBMemberQuery", request);
        return true;
    }

    //region 根据车牌号查询会员信息
    @Autowired
    private ClientPark clientPark;

    public BizResult<UserInfoByPlateNoDto> getUserInfoByPlateNo(GetUserInfoByPlateNoRequest request) {
        if (StringUtils.isEmpty(request.getPlateNo())) {
            return new BizResult<>(0, "参数异常");
        }
        try {
            request.setPlateNo(AESDecrypt(request.getPlateNo(), "0123456789HuiJu"));
        } catch (Exception ex) {
            return new BizResult<>(0, "解析车牌号失败");
        }
        var getUserInfoByPlateNoRequest = new com.jd.mallcoo.custom.core.client.park.dto.GetUserInfoByPlateNoRequest();
        getUserInfoByPlateNoRequest.setMallId(request.getMallId());
        getUserInfoByPlateNoRequest.setPlateNo(request.getPlateNo());
        var res = clientPark.getUserInfoByPlateNo(getUserInfoByPlateNoRequest);
        if (res.getCode() != 1) {
            return new BizResult<>(res.getCode(), request.getPlateNo() + ":" + res.getMessage());
        }
        UserInfoByPlateNoDto result = new UserInfoByPlateNoDto();
        result.setPlateNo(getUserInfoByPlateNoRequest.getPlateNo());
        result.setUserId(res.getData().getUserId());
        result.setUserName(res.getData().getUserName());
        result.setCardNo(res.getData().getCardNo());
        return new BizResult<>(result);
    }

    /**
     * AES算法解密
     *
     * @Param:base64Encrypted密文
     * @Param:key密钥
     */
    private String AESDecrypt(String base64Encrypted, String key) throws Exception {
        // 创建AES解密算法实例
        Cipher cipher = Cipher.getInstance("AES/ECB/PKCS5Padding");
        SecretKeySpec keySpec = new SecretKeySpec(getAesKey(key.getBytes()), "AES");

        // 初始化为解密模式，并将密钥注入到算法中
        cipher.init(Cipher.DECRYPT_MODE, keySpec);

        // 将Base64编码的密文解码
        byte[] encrypted = Base64.getDecoder().decode(base64Encrypted);

        // 解密
        byte[] decrypted = cipher.doFinal(encrypted);
        return new String(decrypted);
    }

    /**
     * 获取真正的key
     *
     * @param keyArray
     * @return
     */
    private byte[] getAesKey(byte[] keyArray) {
        byte[] newArray = new byte[16]; // 创建一个长度为16的新字节数组

        if (keyArray.length < 16) { // 检查输入的密钥数组是否少于16个字节
            for (int i = 0; i < newArray.length; i++) {
                if (i >= keyArray.length) {
                    newArray[i] = 0;
                } else {
                    newArray[i] = keyArray[i];
                }
            }
        } else {
            newArray = keyArray;
        }

        return newArray;
    }
    //endregion

    //region 宜家荟聚车场订单定制开票
    private final String invoiceOrderDesSecret = "yj24inv@";

    /**
     * 车场订单查询
     *
     * @param request
     * @return
     */
    public BizResult<List<ParkInvoiceOrderDto>> getParkInvoiceOrderList(ParkInvoiceOrderListRequest request) {
        // 1.订单数据
        var param = new ArrayList<String>();
        param.add(request.getPlateNo());
        param.add(request.getStartTime());
        param.add(request.getEndTime());
        param.add((request.getPageIndex() - 1) + "");
        param.add(request.getPageSize() + "");
        AnyResponse paymentBillResult = thirdApi.AnyMallCard(new AnyRequest("QueryPaymentBill", param, request.getMallId()));
        List<ParkInvoiceOrderDto> orderList = new ArrayList<>();
        if (paymentBillResult.getCode() == 1) {
            orderList = paymentBillResult.getFormatDataList(ParkInvoiceOrderDto.class);
        }
        if (orderList == null)
            orderList = new ArrayList();

        // 按照入场时间正序排序
        orderList = orderList.stream().sorted(Comparator
                        .comparing(ParkInvoiceOrderDto::getEnter_time).reversed())
                .collect(Collectors.toList());

        // 2.车场名称
        var _parkName = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(request.getMallId(), "HJ_ParkName"));
        var parkName = "";
        if (_parkName.getData() != null && _parkName.getData().getConfigValue() != null) {
            parkName = _parkName.getData().getConfigValue();
        }
        // 3.开票状态
        if (orderList.size() > 0) {
            List<String> orderNos = orderList.stream().map(ParkInvoiceOrderDto::getBill_code).collect(Collectors.toList());
            List<InvoiceOrderShip> orderShips = queryOrderInvoiceList(request.getMallId(), orderNos);
            for (ParkInvoiceOrderDto order : orderList) {
                order.setPark_name(parkName);
                if (order.getInvoice_status() == 0) {
                    // 兼容老的数据
                    InvoiceOrderShip orderShip = orderShips.stream()
                            .filter(x -> x.getBusinessOrderNo()
                                    .equals(order.getBill_code())).findFirst().orElse(null);
                    if (orderShip == null)
                        orderShip = orderShips.stream()
                                .filter(x -> x.getBillCodes() != null && x.getBillCodes()
                                        .contains(order.getBill_code())).findFirst().orElse(null);
                    if (orderShip != null)
                        order.setInvoice_status(orderShip.getInvoiceStatus());
                }
                // 生成账单ID
                order.setBill_id(AESUtil.encrypt(order.getBill_code()
                        + MyStrUtil.formatMoney(order.getPay_value()), invoiceOrderDesSecret));
            }
        }
        return BizResultUtil.success(orderList);
    }

    /**
     * 预下单
     *
     * @param request
     * @return
     */
    public BizResult<InvoicingResponse> preOpenInvoiceOrder(PreOpenInvoiceOrderRequest request) {
        List<PreOpenInvoiceOrderRequest.BillOrderModel> billOrders
                = request.getBill_order_list();
        if (CollectionUtils.isEmpty(billOrders)) {
            billOrders = new ArrayList<>();
            PreOpenInvoiceOrderRequest.BillOrderModel billOrderModel =
                    new PreOpenInvoiceOrderRequest.BillOrderModel();
            billOrderModel.setPay_value(request.getPay_value());
            billOrderModel.setEnter_time(request.getEnter_time());
            billOrderModel.setLeave_time(request.getLeave_time());
            billOrderModel.setBill_id(request.getBill_id());
            billOrderModel.setBill_code(request.getBill_code());
            billOrderModel.setCar_no(request.getCar_no());
            billOrders.add(billOrderModel);
        }
        double pay_money = 0;
        LocalDateTime startTime = null;
        LocalDateTime endTime = null;
        List<BusinessOrderModel> businessOrderModels = new ArrayList<>();
        for (PreOpenInvoiceOrderRequest.BillOrderModel billOrder : billOrders) {
            var bill_no = AESUtil.decrypt(billOrder.getBill_id(), invoiceOrderDesSecret);
            if (StringUtils.isBlank(bill_no)) {
                return BizResultUtil.fail("发票订单有误");
            }
            if (!bill_no.equals(billOrder.getBill_code()
                    + MyStrUtil.formatMoney(billOrder.getPay_value())))
                return BizResultUtil.fail("发票订单有误");
            if (startTime == null) {
                startTime = billOrder.getEnter_time();
                endTime = billOrder.getLeave_time();
            }
            // 取最小时间与最大时间
            startTime = startTime.isBefore(billOrder.getEnter_time()) ? startTime : billOrder.getEnter_time();
            endTime = endTime.isAfter(billOrder.getLeave_time()) ? endTime : billOrder.getLeave_time();
            businessOrderModels.add(new BusinessOrderModel(billOrder.getBill_code(),
                    billOrder.getBill_code(),
                    billOrder.getBill_code() + billOrder.getCar_no()));
            pay_money += billOrder.getPay_value();
        }
        request.setEnter_time(startTime);
        request.setLeave_time(endTime);
        request.setPay_value(pay_money);

        String businessOrderNo = "";
        // 判断bill_code是否已申请
        List<String> billCodes = businessOrderModels.stream().map(e -> e.OrderNo).collect(Collectors.toList());
        var orderShips = queryOrderInvoiceList(request.getMallID(), billCodes);
        if (!CollectionUtils.isEmpty(orderShips)) {
            if(orderShips.size() > 1)
            {
                // 多笔订单返回错误结果
                return BizResultUtil.fail("存在订单已申请开票,请刷新重试");
            }
            // 单笔订单获取对应的businessOrderNo
            businessOrderNo = orderShips.get(0).getBusinessOrderNo();
            if(!CollectionUtils.isEmpty(orderShips.get(0).getBillCodes()))
                billCodes = orderShips.get(0).getBillCodes();
        }
        else{
            businessOrderNo = autoIncrementedRepository.getNextCode("HJI" + request.getMallID(),
                    request.getMallID(), "InvoiceOrderShip",
                    "BusinessOrderNo", "00000000000000");
        }

        List<InvoiceProjectModel> invoiceProjectModels = new ArrayList<>();
        invoiceProjectModels.add(new InvoiceProjectModel(1, request.getPay_value() * 100));

        CreateInvoiceOrderRequest invoiceOrderRequest = new CreateInvoiceOrderRequest(request.getMallID(),
                LoginUtil.getUserId(), 10, businessOrderModels.size(), (int) (request.getPay_value() * 100), businessOrderModels,
                invoiceProjectModels, "", businessOrderNo, 10, request.getEnter_time());
        invoiceOrderRequest.UseIncoiceCenterGoodsConfig = true;
        invoiceOrderRequest.OrderEndTime = request.getLeave_time();
        invoiceOrderRequest.RefID = request.getUuid();
        var invoiceOrder = invoiceClient.createInvoiceOrder(invoiceOrderRequest);
        if (invoiceOrder.getCode() != 1) {
            return BizResultUtil.fail(invoiceOrder.getMessage());
        } else {
            // 生成关联表
            if (redisUtils.getLock(invoiceOrder.getData().BusinessOrderNo, 1, 2000L)) {
                InvoiceOrderShip orderShip = invoiceOrderShipIRepository.queryOne(Criteria.where("businessOrderNo")
                        .is(invoiceOrder.getData().BusinessOrderNo));
                if (orderShip == null) {
                    orderShip = new InvoiceOrderShip();
                }
                if (orderShip.getInvoiceStatus() != 2) {
                    orderShip = orderShip.CreateEntity();
                    orderShip.setInvoiceOrderNo(invoiceOrder.getData().InvoiceOrderNo);
                    orderShip.setBusinessOrderNo(invoiceOrder.getData().BusinessOrderNo);
                    orderShip.setInvoiceStatus(1);
                    orderShip.setApplyTime(LocalDateTime.now());
                    orderShip.setInvoiceTime(LocalDateTime.now());
                    orderShip.setMallid(request.getMallID());
                    orderShip.setCreateTime(LocalDateTime.now());
                    orderShip.setUpdateTime(LocalDateTime.now());
                    orderShip.setBillCodes(billCodes);
                    orderShip.setIsDel(false);
                    invoiceOrderShipIRepository.saveEntity(orderShip);
                    // 根据billCodes批量生成关联订单 InvoiceSingleOrder
                    for (String billCode : billCodes) {
                        InvoiceSingleOrder singleOrder = invoiceSingleOrderIRepository
                                .queryOne(Criteria.where("businessOrderNo")
                                        .is(invoiceOrder.getData().BusinessOrderNo)
                                        .and("billCode").is(billCode));
                        if(singleOrder == null)
                            singleOrder = new InvoiceSingleOrder();
                        singleOrder = singleOrder.CreateEntity();
                        singleOrder.setMallid(request.getMallID());
                        singleOrder.setInvoiceOrderNo(invoiceOrder.getData().InvoiceOrderNo);
                        singleOrder.setBusinessOrderNo(invoiceOrder.getData().BusinessOrderNo);
                        singleOrder.setBillCode(billCode);
                        singleOrder.setCreateTime(LocalDateTime.now());
                        invoiceSingleOrderIRepository.saveEntity(singleOrder);
                    }
                }
                redisUtils.releaseLock(invoiceOrder.getData().BusinessOrderNo);
            }
            return BizResultUtil.success(new InvoicingResponse(invoiceOrder.getData().InvoiceOrderNo, invoiceOrder.getData().BusinessOrderNo, invoiceOrder.getData().ReturnUrl));
        }
    }

    private List<InvoiceOrderShip> queryOrderInvoiceList(long mallId, List<String> billCodes) {
        List<InvoiceSingleOrder> singleOrders = invoiceSingleOrderIRepository
                .query(Criteria.where(DBConsts.MAll_ID).is(mallId)
                        .and("billCode").in(billCodes));
        List<String> combineBillCodes = new ArrayList<>();
        combineBillCodes.addAll(billCodes);
        if (!CollectionUtils.isEmpty(singleOrders)) {
            // 查询主单
            List<String> orderNos = singleOrders.stream().map(e -> e.getBusinessOrderNo()).collect(Collectors.toList());
            combineBillCodes.addAll(orderNos);
        }
        return invoiceOrderShipIRepository
                .query(Criteria.where(DBConsts.MAll_ID).is(mallId)
                        .and("businessOrderNo").in(combineBillCodes)
                        .and("invoiceStatus").ne(0));
    }

    /**
     * 开票状态变更事件
     *
     * @param request
     * @return
     */
    public BizResult invoiceStatusChangeNotify(InvoiceOrderStatusChangeRequest request) {
        var orderShip = invoiceOrderShipIRepository.queryOne(Criteria.where("MallID").is(request.getMallId())
                .and("businessOrderNo").is(request.getBusinessOrderNo())
                .and("invoiceOrderNo").is(request.getOrderNo()), true);

        if (orderShip == null)
            return BizResultUtil.fail("未找到匹配的订单");
        Map<String, Object> upFields = new HashMap<>();
        int invoiceStatus = 0;
        if (request.getInvoiceStatus() == 3) {
            invoiceStatus = 2;
            upFields.put("invoiceTime", LocalDateTime.now());
        } else if (request.getInvoiceStatus() == 1 || request.getInvoiceStatus() == 2)
            invoiceStatus = 1;
        else {
            // 开票失败直接设置订单删除状态
            invoiceStatus = 0;
            upFields.put(DBConsts.IS_DEL, true);
        }
        upFields.put("invoiceStatus", invoiceStatus);
        // 更新关联表及订单表状态
        try {
            List<InvoiceSingleOrder> singleOrderList = invoiceSingleOrderIRepository.query(Criteria.where(DBConsts.MAll_ID).is(request.getMallId())
                    .and("businessOrderNo").is(request.getBusinessOrderNo()));
            for (InvoiceSingleOrder singleOrder : singleOrderList) {
                yjhjParkOrderRepository.updateInvoiceStatus(singleOrder.getMallid(), singleOrder.getBillCode(), invoiceStatus);
                if (invoiceStatus == 0) {
                    singleOrder = singleOrder.CreateEntity();
                    singleOrder.setIsDel(true);
                    singleOrder.setDel(true);
                    invoiceSingleOrderIRepository.saveEntity(singleOrder);
                }
            }
        } catch (Exception e) {
        }

        invoiceOrderShipIRepository.updateFieldsById(orderShip.getId(), upFields);
        return BizResultUtil.success();
    }
    //endregion

    //region 荟聚员工认证
    @Resource
    private BaseRepository<HJOfficeConfig> HJOfficeConfigRepository;
    @Resource
    private BaseRepository<HJEmployee> HJEmployeeRepository;

    public Boolean applyHJEmployee(ApplyHJEmployeeRequest request) {
        var hJEmployee = HJEmployeeRepository.queryOne(createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("Status").ne(-2));
        if (hJEmployee == null || hJEmployee.getStatus() == -1) {
            if (HJOfficeConfigRepository.count(createMallIdCriteria(request).and("OfficeName").is(request.getOffice())) == 0) {
                throw new BizException(0, "办公楼错误");
            }
            var mallcard = getCurrUserCard(request);
//            if (!mallcard.getMobile().equals(request.getMobile())) {
//                throw new BizException(0, "手机号与登陆会员不匹配");
//            }
            if (hJEmployee == null) {
                hJEmployee = HJEmployee.CreateEntity(HJEmployee.class);
            } else {
                hJEmployee = hJEmployee.CreateEntity();
            }
            hJEmployee.setMallid(request.getMallID());
            hJEmployee.setMobile(mallcard.getMobile());
            hJEmployee.setUserName(request.getUserName());
            hJEmployee.setEmail(request.getEmail());
            hJEmployee.setOffice(request.getOffice());
            hJEmployee.setCompany(request.getCompany());
            hJEmployee.setUserId(request.getUserId());
            hJEmployee.setStatus(0);
            hJEmployee.setGender(request.getGender());
            HJEmployeeRepository.saveEntity(hJEmployee);
            return true;
        } else {
            throw new BizException(0, "请勿重复申请");
        }
    }

    public ApplyHJEmployeeResponse applyHJEmployeeResult(BaseUserIdRequest request) {
        var hJEmployee = HJEmployeeRepository.queryOne(createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("Status").ne(-2));
        if (hJEmployee == null) {
            return new ApplyHJEmployeeResponse();
        }
        return ModelConverterUtil.toVo(hJEmployee, ApplyHJEmployeeResponse.class);
    }

    public List<String> HJOfficeConfigList(BaseMallIDRequest request) {
        var list = HJOfficeConfigRepository.query(createMallIdCriteria(request));
        return list.stream().map(HJOfficeConfig::getOfficeName).collect(Collectors.toList());
    }


    //endregion

    //region 办公楼券包
    public CouponListResponse getCouponList(BaseUserIdRequest request) {
        CouponListResponse response = new CouponListResponse();
        var hj_mallid = getExtConfig(request.getMallID(), "HJ_MallId");
        if (hj_mallid != null) {
            var mallid = Long.parseLong(hj_mallid);
            var mallCard = getCurrUserCard(request);
            var ShopMallCard = clientuser.getMallCard(new GetMallCardRequest() {{
                setMallID(mallid);
                setMobile(mallCard.getMobile());
            }});
            if (ShopMallCard.getCode() == 1) {
                var MyCouponResult = clientCoupon.getMyCouponList(new GetMyCouponListParam() {{
                    MallID = mallid;
                    UserID = ShopMallCard.getData().getUID();
                    MinID = 0L;
                    PageSize = 200;
                }});
                if (MyCouponResult.getCode() == 1 && MyCouponResult.getData() != null) {
                    response.setMallCoupon(MyCouponResult.getData().stream().map(x ->
                            JSON.parseObject(JSON.toJSONString(x), CouponListResponse.GetMyCouponListModel.class)
                    ).collect(Collectors.toList()));
                }
            }
        }
        var MyCouponResult = clientCoupon.getMyCouponList(new GetMyCouponListParam() {{
            MallID = request.getMallID();
            UserID = request.getUserId();
            MinID = 0L;
            PageSize = 200;
        }});
        if (MyCouponResult.getCode() == 1 && MyCouponResult.getData() != null) {
            response.setOfficeCoupon(MyCouponResult.getData().stream().map(x -> JSON.parseObject(JSON.toJSONString(x), CouponListResponse.GetMyCouponListModel.class)).collect(Collectors.toList()));
        }
        return response;
    }
    //endregion

    //region 同步注册商场会员
    public Boolean asyncCreateMember(AsyncCreateMemberRequest request) {
        var hj_mallid = getExtConfig(request.getMallID(), "HJ_MallId");
        if (hj_mallid == null) {
            throw new BizException(0, "未配置购物中心商场id");
        }
        var mallid = Long.parseLong(hj_mallid);
        var currUser = getCurrUser(request);
        request.setMobile(currUser.getMobile());
        var mallCard = clientuser.getMallCard(new GetMallCardRequest() {{
            setMallID(mallid);
            setMobile(request.getMobile());
        }});
        long hj_mallid_userId = 0;
        try {
            if (mallCard.getCode() == 403) {
                Map<String, String> map = new HashMap<>();
                PostMallCardRequest postMallCardRequest = new PostMallCardRequest();
                postMallCardRequest.setUserInfo(JsonUtil.obj2String(map));
                MallCardPostCModel mallCardPostCModel = new MallCardPostCModel();
                mallCardPostCModel.setMallID(mallid);
                mallCardPostCModel.setMobile(request.getMobile());
                mallCardPostCModel.setDataSource(11);
                mallCardPostCModel.setBusinessSourceID(28901);
                var mapBusinessSourceData = new HashMap<>();
                mapBusinessSourceData.put("FormMallid", request.getMallID());
                mallCardPostCModel.setBusinessSourceData(JsonUtil.obj2String(mapBusinessSourceData));
                postMallCardRequest.setMallCardPostCModel(mallCardPostCModel);
                UserBaseResponse<UserLoginCModel> response = clientUser.postMallCard(postMallCardRequest);
                hj_mallid_userId = response.getData().getUID();
                return response.success();
            }
            if (mallCard.getCode() == 1) {
                hj_mallid_userId = mallCard.getData().getUID();
            }
        } finally {
            if (hj_mallid_userId != 0) {
                long finalHj_mallid_userId = hj_mallid_userId;
                biClient.UserTag_Import(new ArrayList<>() {{
                    add(new ChangetagModel() {{
                        setMallId(mallid);
                        setUserId(finalHj_mallid_userId);
                        setTagGroup("荟聚办公");
                        setTagName("办公注册用户");
                    }});
                }});
            }
        }
        return false;

    }
    //endregion

    public CertificateInterfacesMKResponse certificateInterfacesMK(BaseUserIdRequest request) {
        var mallcard = getCurrUserCard(request);
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("certificateInterfacesMK");
            setArgs(new ArrayList<>() {{
                add(mallcard.getMobile());
            }});
        }});
        return resp.getFormatData(CertificateInterfacesMKResponse.class);
    }



    //region 极验插件 二次校验
    public Boolean validate(ValidateRequest request) {
        if(StringUtils.isEmpty(request.getLot_number()) || StringUtils.isEmpty(request.getCaptcha_output()) || StringUtils.isEmpty(request.getPass_token())
            || StringUtils.isEmpty(request.getGen_time())){
            throw new BizException(0, "参数异常");
        }
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("Validate");
            setArgs(new ArrayList<>() {{
                add(request.getLot_number());
                add(request.getCaptcha_output());
                add(request.getPass_token());
                add(request.getGen_time());
            }});
        }});

        if(resp.getCode() == 1 && resp.getData() != null && resp.getData().equals("success")){
            return true;
        }
        return false;
    }
    //endregion


    //region 小程序首页对接宜家产品展示

    @Autowired
    private TrdHttpClient trdHttpClient;
    /**
     * 获取小程序首页对接宜家产品展示
     * @return
     */
    public String getYiJiaContentLivat(BaseMallIDRequest request){
        var result = trdHttpClient.Any(new AnyHttpRequest() {{
            setMethod("GetYiJiaContentlivat");
            setMallID(request.getMallID());
            setRequestObjs(Arrays.asList(""));
        }});
        if(result.code==1){
            var  mb_res = result.getFormatData(AnyInvokeBaseModel.class);
            if(mb_res!=null && mb_res.getSuccess()) {
                return mb_res.getResponse();
            }else{
                throw new BizException(0,mb_res.getExceptionMessage());
            }

        }else{
            throw new BizException(0,result.Message);
        }
    }
    //endregion


    //region 商户图片查询
    /**
     * 查询商户已配置图片（单条）
     * @param request 请求参数
     * @return 商户图片信息（含shopLogo）
     */
    public HJMerchantImageItemResponse queryMerchantImage(HJMerchantImageQueryRequest request) {
        var list = hjMerchantImageRepository.queryByMallIdAndMerchantId(request.getMallID(), request.getShopID());

        var resp = new HJMerchantImageItemResponse();
        if (!CollectionUtils.isEmpty(list)) {
            var item = list.get(0);
            resp.setShopID(item.getShopID());
            resp.setShopName(item.getShopName());
            resp.setImageUrl(item.getImageUrl());
        } else {
            throw new BizException(0, "商户暂无企微码配置");
        }
        // 通过ShopID查询商户信息，获取Logo
        try {
            var shopInfoResp = mallClient.GetShopInfo(new GetShopInfoRequest(request.getMallID(), request.getShopID()));
            if (shopInfoResp != null && shopInfoResp.success() && shopInfoResp.getData() != null) {
                resp.setShopLogo(shopInfoResp.getData().Logo);
                resp.setShopName(shopInfoResp.getData().ShopName);
            }
        } catch (Exception e) {
            // 查询商户信息失败不影响主流程
        }
        return resp;
    }

    /**
     * 批量查询商户已配置图片
     * @param request 请求参数，包含商场ID和商户ID列表
     * @return 商户图片信息列表（仅返回已配置图片的商户）
     */
    public List<HJMerchantImageItemResponse> queryMerchantImageList(HJMerchantImageBatchQueryRequest request) {
        var shopIDs = request.getShopIDs();
        // 去重，保留入参顺序
        var distinctShopIDs = shopIDs.stream().filter(Objects::nonNull).distinct().collect(Collectors.toList());
        if (distinctShopIDs.isEmpty()) {
            return new ArrayList<>();
        }

        // 1. 批量查询已配置图片，仅保留查询到的商户组装返回
        var imageList = hjMerchantImageRepository.queryByMallIdAndMerchantIds(request.getMallID(), distinctShopIDs);
        if (CollectionUtils.isEmpty(imageList)) {
            return new ArrayList<>();
        }

        // 2. 批量查询商户基本信息（获取Logo）
        var matchedShopIDs = imageList.stream().map(HJMerchantImage::getShopID).distinct().collect(Collectors.toList());
        var shopInfoMap = new HashMap<Long, GetShopListByIDsResponse.GetShopListByIDs>();
        try {
            var shopListResp = mallClient.GetShopListByIDs(new GetShopListByIDsRequest(request.getMallID(), matchedShopIDs));
            if (shopListResp != null && shopListResp.success() && shopListResp.getData() != null
                    && !CollectionUtils.isEmpty(shopListResp.getData().ShopList)) {
                for (var shop : shopListResp.getData().ShopList) {
                    shopInfoMap.put(shop.ShopID, shop);
                }
            }
        } catch (Exception e) {
            // 查询商户信息失败不影响主流程
        }

        // 3. 组装响应
        var result = new ArrayList<HJMerchantImageItemResponse>(imageList.size());
        for (var item : imageList) {
            var resp = new HJMerchantImageItemResponse();
            resp.setShopID(item.getShopID());
            resp.setImageUrl(item.getImageUrl());

            resp.setShopName(item.getShopName());
            var shopInfo = shopInfoMap.get(item.getShopID());
            if (shopInfo != null) {
                resp.setShopLogo(shopInfo.Logo);
                resp.setShopName(shopInfo.Name);
            }
            result.add(resp);
        }
        return result;
    }
    //endregion

    //region 第三方积分商城礼品同步
    @Autowired
    private HJPointsMallGiftRepository hjPointsMallGiftRepository;

    /**
     * 同步第三方积分商城礼品信息
     * 接收第三方积分商城推送的上架礼品信息
     * 支持初始全量推送（只推有库存的上架商品）
     * 支持增量推送（只传有变动的部分，按上下架状态更新）
     * 不存历史状态，只展示上架的商品
     * 参考：HJEnergyService#modifyEnergy 的写法
     *
     * @param request 礼品同步请求
     * @return 是否成功
     */
    public BizResult<Boolean> syncPointsMallGift(HJSyncPointsMallGiftRequest request) {
        if (request.getMallID() <= 0 || request.getGifts() == null || request.getGifts().isEmpty()) {
            return BizResultUtil.fail(-2, "参数异常");
        }

        String redisKey = String.format("HJ_PointsMallGift_Sync:%d", request.getMallID());
        if (!redisUtils.getLock(redisKey, String.valueOf(System.currentTimeMillis()), 5000L)) {
            throw new BizException(0, "操作频繁，稍后再试");
        }

        try {
            for (var item : request.getGifts()) {
                if (item.getGiftId() == null || item.getGiftId().isEmpty()) {
                    continue;
                }

                Criteria where = Criteria.where("MallID").is(request.getMallID())
                        .and("GiftId").is(item.getGiftId());
                var dbGift = hjPointsMallGiftRepository.queryOne(where);

                Integer shelfStatus = item.getStatus() == null ? 1 : item.getStatus();

                if (dbGift == null) {
                    // 不存在则新增（只对上架的商品做新增；下架增量数据无需创建）
                    if (shelfStatus != 1) {
                        continue;
                    }
                    var entity = HJPointsMallGift
                            .CreateEntity(HJPointsMallGift.class);
                    entity.setMallid(request.getMallID());
                    entity.setGiftId(item.getGiftId());
                    entity.setGiftName(item.getGiftName());
                    entity.setGiftImage(item.getGiftImage());
                    entity.setStatus(shelfStatus);
                    entity.setGiftCategory(item.getGiftCategory());
                    entity.setLastSyncTime(LocalDateTime.now());
                    entity.setGradePrices(ModelConverterUtil.toVos(item.getGradePrices(), GiftGradePriceModel.class));
                    hjPointsMallGiftRepository.saveEntity(entity);
                } else {
                    // 已存在则更新
                    HJPointsMallGift entity = dbGift.CreateEntity();
                    if (item.getGiftName() != null) {
                        entity.setGiftName(item.getGiftName());
                    }
                    if (item.getGiftImage() != null) {
                        entity.setGiftImage(item.getGiftImage());
                    }
                    if (item.getGradePrices() != null && !item.getGradePrices().isEmpty()) {
                        entity.setGradePrices(ModelConverterUtil.toVos(item.getGradePrices(), GiftGradePriceModel.class));
                    }
                    if(item.getStatus() != null){
                        entity.setStatus(shelfStatus);
                    }
                    if(item.getGiftCategory() != null){
                        entity.setGiftCategory(item.getGiftCategory());
                    }
                    entity.setLastSyncTime(LocalDateTime.now());
                    hjPointsMallGiftRepository.saveEntity(entity);
                }
            }
            return BizResultUtil.success(true);
        } catch (Exception ex) {
            throw new BizException(0, String.format("积分商城礼品同步失败：%s", ex.getMessage()));
        } finally {
            redisUtils.releaseLock(redisKey);
        }
    }

    public BizResult<Boolean> syncPointsMallGiftItem(HJPointsMallGiftItemRequest request) {
        if (request.getMallID() <= 0 || request.getGiftId() == null || request.getGiftId().isEmpty()) {
            return BizResultUtil.fail(-2, "参数异常");
        }

        String redisKey = String.format("HJ_PointsMallGift_Sync:%d_%s", request.getMallID(), request.getGiftId());
        if (!redisUtils.getLock(redisKey, String.valueOf(System.currentTimeMillis()), 5000L)) {
            throw new BizException(0, "操作频繁，稍后再试");
        }

        try {

            Criteria where = Criteria.where("MallID").is(request.getMallID())
                    .and("GiftId").is(request.getGiftId());
            var dbGift = hjPointsMallGiftRepository.queryOne(where);

            Integer shelfStatus = request.getStatus() == null ? 1 : request.getStatus();

            if (dbGift == null) {

                var entity = HJPointsMallGift
                        .CreateEntity(HJPointsMallGift.class);
                entity.setMallid(request.getMallID());
                entity.setGiftId(request.getGiftId());
                entity.setGiftName(request.getGiftName());
                entity.setGiftImage(request.getGiftImage());
                entity.setDetailUrl(request.getDetailUrl());
                entity.setStatus(shelfStatus);
                entity.setGiftCategory(request.getGiftCategory());
                entity.setLastSyncTime(LocalDateTime.now());
                entity.setGradePrices(ModelConverterUtil.toVos(request.getGradePrices(), GiftGradePriceModel.class));
                hjPointsMallGiftRepository.saveEntity(entity);
            } else {
                // 已存在则更新
                HJPointsMallGift entity = dbGift.CreateEntity();
                if (request.getGiftName() != null) {
                    entity.setGiftName(request.getGiftName());
                }
                if (request.getGiftImage() != null) {
                    entity.setGiftImage(request.getGiftImage());
                }
                if(request.getDetailUrl() != null){
                    entity.setDetailUrl(request.getDetailUrl());
                }
                if (request.getGradePrices() != null && !request.getGradePrices().isEmpty()) {
                    entity.setGradePrices(ModelConverterUtil.toVos(request.getGradePrices(), GiftGradePriceModel.class));
                }
                if(request.getStatus() != null){
                    entity.setStatus(shelfStatus);
                }
                if(request.getGiftCategory() != null){
                    entity.setGiftCategory(request.getGiftCategory());
                }
                entity.setLastSyncTime(LocalDateTime.now());
                hjPointsMallGiftRepository.saveEntity(entity);
            }

            return BizResultUtil.success(true);
        } catch (Exception ex) {
            throw new BizException(0, String.format("积分商城礼品同步失败：%s", ex.getMessage()));
        } finally {
            redisUtils.releaseLock(redisKey);
        }
    }
    /**
     * 查询用户可兑换礼品（分档向往型推荐）
     * <p>根据用户卡级匹配价格，再按当前可用积分 P 将礼品分三档推荐：
     * <ul>
     *   <li>低档（&lt; P×50%）4 个、中档（P×50% ≤ &lt; P）6 个、高档（P ≤ &lt; P×120%）2 个</li>
     *   <li>高档为"向往型"礼品，暂不可兑但接近，激励用户继续积攒</li>
     *   <li>某档不足时按相邻低档级联补足，保持总数接近 12，避免空窗</li>
     *   <li>P×50% 小于最小礼品积分（含 P=0）时，退化为返回积分最低的至多 12 个</li>
     * </ul>
     * 返回礼品名称、礼品图片、对应用户卡级的礼品所需积分，整体按所需积分升序。
     *
     * @param request 请求参数，包含UserID和MallID
     * @return 分档推荐礼品列表（至多 12 个）
     */
    public List<HJRedeemableGiftResponse> queryRedeemableGifts(HJQueryRedeemableGiftRequest request) {
        // 1. 查询用户会员卡信息，获取卡级和可用积分
        BaseUserIdRequest userIdRequest = new BaseUserIdRequest(request.getUserId(), request.getMallID());
        var mallCard = getCurrUserCard(userIdRequest);
        int userCardLevel = mallCard.getCardLevel();
        long userCardTypeID = mallCard.getCardTypeID() != null ? mallCard.getCardTypeID().longValue() : 0;
        long userPoints = (long) mallCard.getBonus();

        // 2. 查询该商场所有上架礼品
        Criteria where = Criteria.where("MallID").is(request.getMallID())
                .and("Status").is(1);
        var giftList = hjPointsMallGiftRepository.query(where);

        if (giftList == null || giftList.isEmpty()) {
            return new ArrayList<>();
        }

        // 3. 遍历礼品，按用户卡级匹配价格，收集所有有效候选（requiredPoints > 0）
        List<HJRedeemableGiftResponse> candidates = new ArrayList<>();
        for (var gift : giftList) {
            if (gift.getGradePrices() == null || gift.getGradePrices().isEmpty()) {
                continue;
            }

            // 优先按CardTypeID匹配，其次按CardLevel匹配，最后取第一个作为默认
            GiftGradePriceModel matchedPrice = null;
            GiftGradePriceModel levelMatchedPrice = null;
            for (var gradePrice : gift.getGradePrices()) {
                if (gradePrice.getCardTypeID() != null && gradePrice.getCardTypeID() == userCardTypeID) {
                    matchedPrice = gradePrice;
                    break;
                }
                if (gradePrice.getCardLevel() != null && gradePrice.getCardLevel() == userCardLevel) {
                    levelMatchedPrice = gradePrice;
                }
            }
            if (matchedPrice == null) {
                matchedPrice = levelMatchedPrice;
            }
            if (matchedPrice == null) {
                matchedPrice = gift.getGradePrices().get(0);
            }

            // 取现价积分，若无现价则取原价
            Long requiredPoints = matchedPrice.getCurrentPoints() != null
                    ? matchedPrice.getCurrentPoints()
                    : matchedPrice.getOriginalPoints();

            if (requiredPoints == null || requiredPoints <= 0) {
                continue;
            }

            HJRedeemableGiftResponse item = new HJRedeemableGiftResponse();
            item.setGiftId(gift.getGiftId());
            item.setGiftName(gift.getGiftName());
            item.setGiftImage(gift.getGiftImage());
            item.setDetailUrl(gift.getDetailUrl());
            item.setRequiredPoints(requiredPoints);
            candidates.add(item);
        }

        // 4. 按积分分档选品：低档4 / 中档6 / 高档2，不足按相邻低档级联补足
        return selectTieredGifts(candidates, userPoints);
    }

    /**
     * 按积分分档选品（向往型推荐）
     * <p>相对用户当前积分 P 将候选礼品分三档，每档取所需积分最低的 N 个：
     * <ul>
     *   <li>低档：req &lt; P×50%，配额 4</li>
     *   <li>中档：P×50% ≤ req &lt; P，配额 6</li>
     *   <li>高档：P ≤ req &lt; P×120%，配额 2（向往型）</li>
     * </ul>
     * req ≥ P×120% 的礼品剔除。某档不足时自上而下补足，优先取相邻低档余量，再级联至其它档位。
     * 当 P×50% 小于最小礼品积分（含 P=0）时，退化为返回积分最低的至多 12 个。
     * 阈值用整数交叉相乘，避免浮点误差。
     *
     * @param candidates 已匹配价格的候选礼品（requiredPoints > 0）
     * @param userPoints 用户当前可用积分 P
     * @return 至多 12 个礼品，按所需积分升序
     */
    private List<HJRedeemableGiftResponse> selectTieredGifts(
            List<HJRedeemableGiftResponse> candidates, long userPoints) {
        if (candidates.isEmpty()) {
            return new ArrayList<>();
        }

        Comparator<HJRedeemableGiftResponse> byReq =
                Comparator.comparingLong(HJRedeemableGiftResponse::getRequiredPoints);

        long minReq = candidates.stream()
                .mapToLong(HJRedeemableGiftResponse::getRequiredPoints)
                .min().getAsLong();

        // 规则4：P×50% 小于最小礼品积分（含 P=0）→ 退化为最低 12 个，不分档
        if (userPoints / 2 < minReq) {
            return candidates.stream().sorted(byReq).limit(12).collect(Collectors.toList());
        }

        // 分档（整数交叉相乘，避免浮点误差）：低 req*2<P，中 req<P，高 req*5<P*6
        List<HJRedeemableGiftResponse> low = new ArrayList<>();
        List<HJRedeemableGiftResponse> mid = new ArrayList<>();
        List<HJRedeemableGiftResponse> high = new ArrayList<>();
        for (var c : candidates) {
            long r = c.getRequiredPoints();
            if (r * 2 < userPoints) {
                low.add(c);
            } else if (r < userPoints) {
                mid.add(c);
            } else if (r * 5 < userPoints * 6) {
                high.add(c);
            }
            // else: req >= P×1.2，剔除
        }
        low.sort(byReq);
        mid.sort(byReq);
        high.sort(byReq);

        int[] lowPtr = {0};
        int[] midPtr = {0};
        int[] highPtr = {0};
        List<HJRedeemableGiftResponse> result = new ArrayList<>();

        // 基础配额：低4 / 中6 / 高2
        lowPtr[0] += drainInto(low, lowPtr[0], 4, result);
        midPtr[0] += drainInto(mid, midPtr[0], 6, result);
        highPtr[0] += drainInto(high, highPtr[0], 2, result);

        // 补足至 12：按优先级依次抽取各档剩余量，凑满即止。
        // 优先级：中档（主推区间）→ 低档（易得）→ 高档（向往型，最后补）。
        // 各档指针记录已消费位置，保证不重复取，单次遍历即可耗尽所有余量。
        int[][] refillPtrs = {midPtr, lowPtr, highPtr};
        List<List<HJRedeemableGiftResponse>> refillTiers = Arrays.asList(mid, low, high);
        for (int i = 0; i < refillTiers.size() && result.size() < 12; i++) {
            int[] ptr = refillPtrs[i];
            ptr[0] += drainInto(refillTiers.get(i), ptr[0], 12 - result.size(), result);
        }

        result.sort(byReq);
        return result;
    }

    /**
     * 从 source 的 fromIndex 起取最多 maxTake 个追加到 target
     *
     * @param source    源列表（已排序）
     * @param fromIndex 起始下标
     * @param maxTake   最多取多少个
     * @param target    目标列表
     * @return 实际取出的数量
     */
    private int drainInto(List<HJRedeemableGiftResponse> source, int fromIndex, int maxTake,
                          List<HJRedeemableGiftResponse> target) {
        if (maxTake <= 0 || fromIndex >= source.size()) {
            return 0;
        }
        int take = Math.min(maxTake, source.size() - fromIndex);
        for (int i = 0; i < take; i++) {
            target.add(source.get(fromIndex + i));
        }
        return take;
    }
    //endregion


    //region 便民服务 物品列表（对外服务接口）

    /**
     * 查询便民服务（ServiceTypeEnum.GOODSCOLLECTION，type=1）物品列表
     * 简化版：仅返回基本字段，不查询券中心库存、不补强卡级配置
     * @param request 请求参数（MallID、PageIndex、PageSize）
     * @return 物品分页列表
     */
    public List<HJReceiveServiceItemResponse> queryReceiveServiceItemList(
            HJReceiveServiceItemListRequest request) {

        if (request.getMallID() <= 0) {
            throw new BizException(0, "MallID不能为空");
        }
        if (request.getUserId() == null || request.getUserId() <= 0) {
            throw new BizException(CodeEnum.FAIL.getCode(), "UserId 参数异常");
        }

        // 查询用户会员卡，获取卡样ID和卡等级，用于匹配各物品的卡级价格
        var mallCard = getCurrUserCard(new BaseUserIdRequest(request.getUserId(), request.getMallID()));
        Integer cardTypeID = mallCard.getCardTypeID();
        Long userCardTypeID = cardTypeID != null ? cardTypeID.longValue() : null;
        int userCardLevel = mallCard.getCardLevel();

        // 读取便民服务聚合配置，以 categoryList 的明细及顺序作为返回基准
        List<HJServiceAggregation> aggregationList = hjServiceAggregationRepository.query(
                Criteria.where("MallID").is(request.getMallID())
                        .and("Type").is(ServiceTypeEnum.GOODSCOLLECTION.getCode()),
                q -> q.with(Sort.by(Sort.Direction.DESC, "Rank").and(Sort.by(Sort.Direction.DESC, DBConsts.ID))));

        HJServiceAggregation targetAggregation = aggregationList.stream()
                .filter(x -> x.getCategoryList() != null && !x.getCategoryList().isEmpty())
                .findFirst()
                .orElse(null);

        if (targetAggregation == null) {
            return new ArrayList<>();
        }

        List<Long> orderedItemIds = new ArrayList<>();
        Map<Long, String> detailUrlMap = new HashMap<>();
        for (var categoryItem : targetAggregation.getCategoryList()) {
            if (categoryItem == null || StringUtils.isBlank(categoryItem.getItemId())) {
                continue;
            }
            try {
                long itemId = Long.parseLong(categoryItem.getItemId());
                if (!orderedItemIds.contains(itemId)) {
                    orderedItemIds.add(itemId);
                }
                detailUrlMap.putIfAbsent(itemId, categoryItem.getUrl());
            } catch (Exception ignore) {
            }
        }

        if (orderedItemIds.isEmpty()) {
            return new ArrayList<>();
        }

        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and("Type").is(ServiceTypeEnum.GOODSCOLLECTION.getCode())
                .and(DBConsts.ID).in(orderedItemIds);

        List<HJServiceReceiveItemInfo> entityList = serviceReceiveItemInfoRepository.query(criteria);
        Map<Long, HJServiceReceiveItemInfo> entityMap = entityList.stream()
                .collect(Collectors.toMap(HJServiceReceiveItemInfo::getId, x -> x, (a, b) -> a));

        List<HJServiceReceiveItemInfo> orderedEntities = new ArrayList<>();
        for (Long itemId : orderedItemIds) {
            HJServiceReceiveItemInfo entity = entityMap.get(itemId);
            if (entity != null) {
                orderedEntities.add(entity);
            }
        }

        List<HJReceiveServiceItemResponse> dataList = new ArrayList<>();
        for (HJServiceReceiveItemInfo entity : orderedEntities) {
            HJReceiveServiceItemResponse vo = new HJReceiveServiceItemResponse();
            vo.setId(entity.getId());
            vo.setMallID(entity.getMallid() == null ? 0L : entity.getMallid());
            vo.setType(entity.getType());
            vo.setItemNo(entity.getItemNo());
            vo.setName(entity.getName());
            vo.setPhoto(entity.getPhoto());
            vo.setIcon(entity.getIcon());
            vo.setNoDetail(entity.getNoDetail());
            vo.setInventory(entity.getInventory());
            vo.setInventoryCount(entity.getInventoryCount());
            vo.setAddress(entity.getAddress());
            vo.setDetailUrl(detailUrlMap.get(entity.getId()));
            vo.setReceiveLimit(entity.getReceiveLimit());
            vo.setItemRemark(entity.getItemRemark());
            vo.setUpgradeUrl(entity.getUpgradeUrl());
            if (entity.getCreateTime() != null) {
                vo.setCreateTimeStr(DateTimeUtil.getLocalDateTimeToStr(
                        entity.getCreateTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (entity.getUpdateTime() != null) {
                vo.setUpdateTimeStr(DateTimeUtil.getLocalDateTimeToStr(
                        entity.getUpdateTime(), DateTimeUtil.DATETIME_FORMAT));
            }

            // 按用户 cardLevel 匹配支付金额/积分
            if (userCardLevel >= 0 && !CollectionUtils.isEmpty(entity.getMemberCardConfigList())) {
                MemberCardReceiveModel matched = null;
                for (MemberCardReceiveModel cfg : entity.getMemberCardConfigList()) {
                    if (cfg.getCardLevel() != null && cfg.getCardLevel() == userCardLevel) {
                        matched = cfg;
                        break;
                    }
                }
                if (matched != null) {
                    vo.setCardTypeID(matched.getCardTypeID());
                    vo.setAmount(matched.getAmount());
                    vo.setBonus(matched.getBonus());
                }
            }

            dataList.add(vo);
        }

        return dataList;
    }
    //endregion

    //region 物品租借

    /**
     * 查询物品租借列表
     * 参照 queryReceiveServiceItemList 方法，先读取物品租借聚合配置，以 categoryList 的明细及顺序作为返回基准
     * 通过 CustomClient 调用 .NET 项目 /api/custom/Lease/LeaseItemsByUID 接口
     * @param request 请求参数（UserId、MallID、PageIndex、PageSize、ItemIDs）
     * @return 物品列表
     */
    public List<LeaseItemModel> queryLeaseItems(HJQueryLeaseItemsRequest request) {
        if (request.getMallID() <= 0) {
            throw new BizException(CodeEnum.FAIL.getCode(), "MallID 参数异常");
        }
        if (request.getUserId() == null || request.getUserId() <= 0) {
            throw new BizException(CodeEnum.FAIL.getCode(), "UserId 参数异常");
        }

        // 1. 读取物品租借聚合配置
        HJServiceAggregation aggregation = hjServiceAggregationRepository.queryOne(
                Criteria.where("MallID").is(request.getMallID())
                        .and("Type").is(ServiceTypeEnum.LEASE.getCode()));

        // 2. 从聚合配置提取有序物品ID列表和 detailUrl 映射（单次遍历）
        List<Long> itemIDsToQuery = null;
        Map<String, String> detailUrlMap = new HashMap<>();
        if (aggregation != null && !CollectionUtils.isEmpty(aggregation.getCategoryList())) {
            LinkedHashSet<Long> idSet = new LinkedHashSet<>();
            for (var categoryItem : aggregation.getCategoryList()) {
                if (categoryItem == null || StringUtils.isBlank(categoryItem.getItemId())) continue;
                try {
                    long itemId = Long.parseLong(categoryItem.getItemId());
                    idSet.add(itemId);
                    detailUrlMap.putIfAbsent(categoryItem.getItemId(), categoryItem.getUrl());
                } catch (NumberFormatException ignore) {}
            }
            itemIDsToQuery = new ArrayList<>(idSet);
        }

        if (CollectionUtils.isEmpty(itemIDsToQuery)) {
            throw new BizException(0, "查询物品列表失败：响应为空");
        }

        // 3. 调用 .NET 接口获取物品列表
        LeaseItemsByUIDRequest clientReq = new LeaseItemsByUIDRequest();
        clientReq.setMallID(request.getMallID());
        clientReq.setUID(request.getUserId());
        clientReq.setPageIndex(0);
        clientReq.setPageSize(200);
        clientReq.setItemIDs(itemIDsToQuery);

        CustomBaseResponse<List<LeaseItemModel>> resp = customClient.LeaseItemsByUID(clientReq);
        if (resp == null) {
            throw new BizException(0, "查询物品列表失败：响应为空");
        }
        if (resp.getCode() != 1) {
            throw new BizException(0, StringUtils.isNotEmpty(resp.getMessage()) ? resp.getMessage() : "查询物品列表失败");
        }

        List<LeaseItemModel> allItems = resp.getData() == null ? new ArrayList<>() : resp.getData();

        // 4. 按 categoryList 顺序重排并填充 detailUrl
        Map<String, LeaseItemModel> itemMap = allItems.stream()
                .filter(item -> item.getID() != null)
                .collect(Collectors.toMap(
                        item -> String.valueOf(item.getID()),
                        item -> item,
                        (a, b) -> a));

        List<LeaseItemModel> orderedItems = new ArrayList<>();
        for (Long id : itemIDsToQuery) {
            String idStr = String.valueOf(id);
            LeaseItemModel item = itemMap.get(idStr);
            if (item != null) {
                item.setDetailUrl(detailUrlMap.get(idStr));
                orderedItems.add(item);
            }
        }
        return orderedItems;
    }
    //endregion
}
