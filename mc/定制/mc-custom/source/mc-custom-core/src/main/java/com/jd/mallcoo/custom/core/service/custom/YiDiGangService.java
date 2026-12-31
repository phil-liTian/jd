package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.util.StrUtil;
import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.auto.repository.BaseRepository;
import com.jd.mallcoo.bizlock.aop.annotation.BizLock;
import com.jd.mallcoo.custom.common.enums.PayStatusEnum;
import com.jd.mallcoo.custom.common.enums.UserStatusEnum;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ReduceFeeStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.common.utils.otm.ObjToMapUtils;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.base.mq.MQActivityTicketNotifyRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQActivityTicketRefundNotifyRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQConsumeBonusBase;
import com.jd.mallcoo.custom.contract.base.mq.MQReturnBonusHistoryBase;
import com.jd.mallcoo.custom.contract.dto.rewardcenter.DistributeRewardRequest;
import com.jd.mallcoo.custom.contract.dto.xtd.greenintegral.DeductRightsModel;
import com.jd.mallcoo.custom.contract.dto.xtd.greenintegral.RightsRuleModel;
import com.jd.mallcoo.custom.contract.dto.xtd.greenintegral.RollbackRightsModel;
import com.jd.mallcoo.custom.contract.dto.yidigang.*;
import com.jd.mallcoo.custom.contract.dto.yidigang.greentask.*;
import com.jd.mallcoo.custom.contract.request.xtd.DeductStandardRightsRequest;
import com.jd.mallcoo.custom.contract.request.xtd.GetStandardRightsRequest;
import com.jd.mallcoo.custom.contract.request.xtd.RollbackStandardRightsRequest;
import com.jd.mallcoo.custom.core.annotation.Concurrent;
import com.jd.mallcoo.custom.core.client.invoice.InvoiceClient;
import com.jd.mallcoo.custom.core.client.invoice.dto.BusinessOrderModel;
import com.jd.mallcoo.custom.core.client.invoice.dto.CreateInvoiceOrderRequest;
import com.jd.mallcoo.custom.core.client.invoice.dto.InvoiceProjectModel;
import com.jd.mallcoo.custom.core.client.invoice.dto.QueryInvoiceOrderRequest;
import com.jd.mallcoo.custom.core.client.liteapp.LiteAppClient;
import com.jd.mallcoo.custom.core.client.liteapp.dto.DecryptWeChatDataRequest;
import com.jd.mallcoo.custom.core.client.liteapp.dto.StepInfoListResponse;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopInfoRequest;
import com.jd.mallcoo.custom.core.client.medal.MedalClient;
import com.jd.mallcoo.custom.core.client.medal.dto.GetUserMissionListRequest;
import com.jd.mallcoo.custom.core.client.medal.dto.UserMedalRequest;
import com.jd.mallcoo.custom.core.client.medal.dto.UserMissionListResponse;
import com.jd.mallcoo.custom.core.client.medal.dto.grantMedalByMobileForOpenRequest;
import com.jd.mallcoo.custom.core.client.msg2.MessageCenterClient;
import com.jd.mallcoo.custom.core.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.custom.core.client.msg2.dto.UserAuth;
import com.jd.mallcoo.custom.core.client.paycenter.ClientPay;
import com.jd.mallcoo.custom.core.client.paycenter.dto.OrderQueryRequest;
import com.jd.mallcoo.custom.core.client.paycenter.dto.PayOrderRequest;
import com.jd.mallcoo.custom.core.client.paycenter.dto.RefundRequest;
import com.jd.mallcoo.custom.core.client.promotion.PromotionClient;
import com.jd.mallcoo.custom.core.client.promotion.dto.ActivityRefundOrderRequest;
import com.jd.mallcoo.custom.core.client.promotion.dto.GetOrderByOrderNoRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.custom.core.repository.mongo.IRepository;
import com.jd.mallcoo.custom.core.repository.mongo.yidigang.*;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask.ActivityTask;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask.Checkpoint;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask.ClockTask;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask.ConsumerTask;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask.OfficeSpaceTask;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask.ShareTask;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask.StepTask;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask.*;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.text.DecimalFormat;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class YiDiGangService extends ServiceBase {

    @Autowired
    private GlobalConfigRepository globalConfigRepository;

    @Autowired
    private MonthCarUserRepository monthCarUserRepository;

    @Autowired
    private PayOrderInfoRepository payOrderInfoRepository;

    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;

    @Autowired
    private MonthCarInfoRepository monthCarInfoRepository;
    @Autowired
    private InvoicingConfigRepository invoicingConfigRepository;
    @Autowired
    private YDGEmployeeRepository ydgEmployeeRepository;
    @Autowired
    private YDGActivityTicketConfigRepository ticketConfigRepository;
    @Autowired
    private YDGActivityRewardPointRecordRepository pointRecordRepository;
    @Resource
    private RewardConfigService rewardConfigService;

    @Autowired
    private ClientUser clientuser;
    @Autowired
    private ClientPay clientPay;
    @Autowired
    private InvoiceClient invoiceclient;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private MedalClient medalClient;
    @Autowired
    private ThirdApi thirdApi;
    @Autowired
    private PromotionClient promotionClient;

    @Autowired
    private YDGMCWhiteListRepository ydgmcWhiteListRepository;
    @Autowired
    private YDGRenewRemindRecordRepository ydgRenewRemindRecordRepository;
    @Autowired
    private MessageCenterClient messageCenterClient;

    @Autowired
    private YDGSelectProductRepository productRepository;
    @Autowired
    private YDGSelectShopRepository shopRepository;
    @Resource
    private IRepository<YDGUserType> ydgUserTypeIRepository;
    @Resource
    private IRepository<YDGCompany> ydgCompanyIRepository;
    @Resource
    private MallClient mallClient;
    @Resource
    private IRepository<CarNOChangeRecord> carNOChangeRecordIRepository;


    @Resource
    private BaseRepository<GreenValueTask> GreenValueTaskRepository;
    @Resource
    private BaseRepository<GreenValueGlobalConfig> GreenValueGlobalConfigRepository;
    @Resource
    private BaseRepository<YDGAudit> YDGAuditRepository;
    @Resource
    private BaseRepository<GreenValueRecord> GreenValueRecordRepository;
    @Resource
    private BaseRepository<UserGreenValue> UserGreenValueRepository;
    @Resource
    private BaseRepository<UserTaskRecord> UserTaskRecordRepository;

    @Resource
    private BaseRepository<MonthUserGreenValue> MonthUserGreenValueRepository;
    @Autowired
    private LiteAppClient liteAppClient;
    @Autowired
    protected RedisUtils redisUtils;


    //region 月租车

    /**
     * 根据车牌号查询停简单用户id
     *
     * @param CardNo
     * @param mallid
     * @return
     */
    private List<QueryCarInfoResponse.CarList> getTJDUserInfoid(String CardNo, Long mallid) {
        QueryCarInfoRequest q = new QueryCarInfoRequest() {{
            setCarNum(CardNo);
            setStart(0);
            setLimit(100);
        }};
        var queryRes = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(mallid);
            setMethod("tcRentSetqueryCarInfo");
            setArgs(new ArrayList<>() {{
                add(JsonUtil.obj2String(q));
            }});
        }});
        if (queryRes.getCode() != 1) {
            throw new BizException(queryRes.getCode(), queryRes.getMessage());
        }
        var qcResp = queryRes.getFormatData(QueryCarInfoResponse.class);
        if (qcResp.getCarList() == null || qcResp.getCarList().size() == 0) {
            return null;
        }
        return qcResp.getCarList();
    }

    private PayOrderInfo getValidityOrder(BaseUserIdRequest request) {
        return payOrderInfoRepository.queryOne(
                createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("PayStatus").is(3),
                q -> q.with(Sort.by(Sort.Direction.DESC, DBConsts.ID)));
    }

    /**
     * 查询月租车用户
     *
     * @param request
     * @param whereUserStatus
     * @return
     */
    private MonthCarUser gUser(BaseUserIdRequest request, boolean whereUserStatus) {
        if (whereUserStatus) {
            return monthCarUserRepository.queryOne(Criteria.where("UserId").is(request.getUserId()).and("MallID")
                    .is(request.getMallID()).and("UserStatus").is(1));
        } else {
            return monthCarUserRepository.queryOne(createMallIdCriteria(request).and("UserId").is(request.getUserId()), q -> q.with(Sort.by(Sort.Direction.DESC, "_id")));
        }
    }

    /**
     * 停简单绑定车辆id
     *
     * @param cardNo
     * @param mallid
     * @param user
     * @return
     */
    private String searandBindCard(String cardNo, Long mallid, MonthCarUser user) {
        QueryCarInfoRequest q = new QueryCarInfoRequest() {{
            setCarNum(cardNo);
            setStart(0);
            setLimit(100);
        }};
        var queryRes = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(mallid);
            setMethod("tcRentSetqueryCarInfo");
            setArgs(new ArrayList<>() {{
                add(JsonUtil.obj2String(q));
            }});
        }});
        if (queryRes.getCode() != 1) {
            throw new BizException(queryRes.getCode(), queryRes.getMessage());
        }
        var qcResp = queryRes.getFormatData(QueryCarInfoResponse.class);


        if (qcResp.getCarList() == null || qcResp.getCarList().size() == 0) {
            AddCarInfoRequest addCarInfoRequest = new AddCarInfoRequest() {{
                setOperatorLogin(user.getUserId() + "");
                setOperatorId(user.getUserId() + "");
                setCarNum(cardNo);
                setCarNumColor("blue");
                setUserinfoId(user.gettJD_userinfoId());
            }};
            var addCarData = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(mallid);
                setMethod("tcRentSetaddCarInfo");
                setArgs(new ArrayList<>() {{
                    add(JsonUtil.obj2String(addCarInfoRequest));
                    add(user.gettJD_userinfoId());
                }});
            }});
            if (addCarData.getCode() == 1) {
                var addCardResp = addCarData.getFormatData(AddCarInfoResponse.class);
                return addCardResp.getCarinfoId();
            } else {
                throw new BizException(addCarData.getCode(), addCarData.getMessage());
            }
        } else {
            var bind = qcResp.getCarList().stream().filter(x -> !x.getUserinfoId().equals(user.gettJD_userinfoId())).findFirst();
            if (bind.isEmpty()) {
                return qcResp.getCarList().get(0).getCarinfoId();
            } else {
                throw new BizException(0, String.format("车牌%s已被其他车主绑定", cardNo));
            }
        }
    }

    private void tjdCard(MonthCarUser user, PayOrderInfo order, PayOrderInfo order2) {
        var timeFormat = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
//        if (StrUtil.isEmpty(user.gettJD_cardId())) {
            AddCardRequest addrequest = new AddCardRequest() {{
                setEndDt(order.getInvalidTime().format(timeFormat));
                setStartDt(order.getEffectTime().format(timeFormat));
                setOperatorLogin(user.getUserId() + "");
                setOperatorId(user.getUserId() + "");
                setUserinfoId(user.gettJD_userinfoId());
            }};
            var addCardRes = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(order.getMallid());
                setMethod("tcRentSetaddCard");
                setArgs(new ArrayList<>() {{
                    add(JsonUtil.obj2String(addrequest));
                    add(user.gettJD_userinfoId());
                }});
            }});
            if (addCardRes.getCode() == 1) {
                var addCard = addCardRes.getFormatData(AddCardRequest.AddCardResponse.class);
                user.settJD_cardId(addCard.getCardId());
                MonthCarUser tempuser = user.CreateEntity();
                tempuser.settJD_cardId(addCard.getCardId());
                order2.settJD_cardId(addCard.getCardId());
                monthCarUserRepository.saveEntity(tempuser);
            } else {
                throw new BizException(0,addCardRes.getMessage());
//                order2.setErrorMsg(addCardRes.getMessage());
            }
//        } else {
//            AddCardRequest.UpdateCardRequest updateCardRequest = new AddCardRequest.UpdateCardRequest() {{
//                setCardId(user.gettJD_cardId());
//                setEndDt(order.getInvalidTime().format(timeFormat));
//                setOperatorLogin(user.getUserId() + "");
//                setOperatorId(user.getUserId() + "");
//                setEnableState("0");
//            }};
//            var updateRes = thirdApi.AnyMallCard(new AnyRequest() {{
//                setMallID(order.getMallid());
//                setMethod("tcRentSetupdateCard");
//                setArgs(new ArrayList<>() {{
//                    add(JsonUtil.obj2String(updateCardRequest));
//                    add(user.gettJD_userinfoId());
//                }});
//            }});
//            if (updateRes.getCode() != 1) {
//                order2.setErrorMsg(updateRes.getMessage());
//            }
//        }
    }

    /**
     * 创建月租车辆
     *
     * @param order
     * @param user
     * @param TJD_carinfoId
     * @param CarNum
     */
    private void CreateMonthCarInfo(PayOrderInfo order, MonthCarUser user, String TJD_carinfoId, String CarNum) {
        MonthCarInfo mcard = MonthCarInfo.CreateEntity(MonthCarInfo.class);
        mcard.setBindUser(order.getUserId());
        mcard.setCarNum(CarNum);
        mcard.setCompany(user.getCompany());
        mcard.setEffectTime(order.getEffectTime());
        mcard.setInvalidTime(order.getInvalidTime());
        mcard.setMallid(order.getMallid());
        mcard.setOrderNum(order.getOrderNum());
        mcard.setPhone(user.getPhone());
        mcard.setRelationTime(LocalDateTime.now());
        mcard.setUserName(user.getName());
        mcard.setUserType(user.getUserType());
        mcard.setBuildId(user.getBuildId());
        mcard.setBuildName(user.getBuildName());
        mcard.setTJD_carinfoId(TJD_carinfoId);
        monthCarInfoRepository.saveEntity(mcard);
    }

    /**
     * 验证停简单车牌绑定信息
     *
     * @param Mallid
     * @param CarNum
     * @param userInfoId
     * @return
     */
    private String validateTJDCardNo(Long Mallid, String CarNum, String userInfoId) {
        String tjd_userInfoId = "", carinfoId = "";
        if (!StrUtil.isEmpty(CarNum)) {
            var listCar = getTJDUserInfoid(CarNum, Mallid);
            if (listCar == null) {
                tjd_userInfoId = null;
            } else {
                tjd_userInfoId = listCar.get(0).getUserinfoId();
                carinfoId = listCar.get(0).getCarinfoId();
            }
            if (tjd_userInfoId != null && !tjd_userInfoId.equals(userInfoId)) {
                throw new BizException(0, String.format("车牌%s已经被其他用户绑定，请前往停简单线下解绑", CarNum));
            }
        }
        return carinfoId;
    }


    /**
     * 查询月租类型
     *
     * @param request
     * @return
     */
    public List<GetUserTypeResponse> getUserType(GetUserTypeRequest request) {
        var now = LocalDateTime.now();
        var types = ydgUserTypeIRepository.query(createMallIdCriteria(request).and("BizStatus").is(1).and("Type").is(request.getType()).and("Effective").lt(now).and("Expiration").gte(now));
        if (request.getType() == 1 && request.getUserId() > 0) {
            var ydgEmployee = ydgEmployeeRepository.queryOne(createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("IsEnable").is(true).and("AuditStatus").is(1));
            if (ydgEmployee != null && ydgEmployee.getCompanyId() != null && ydgEmployee.getCompanyId() > 0) {
                types = types.stream().filter(x -> x.getSelectCompany().stream().anyMatch(k -> Objects.equals(k.getCompanyId(), ydgEmployee.getCompanyId()))).collect(Collectors.toList());
            } else {
                return new ArrayList<>();
            }
        }
        List<GetUserTypeResponse> result = types.stream().filter(x -> !x.getWhite()).map(x -> {
            if (x.getUnit() == 2 && (x.getBegin().isAfter(now) || x.getEnd().isBefore(now))) {
                return null;
            }
            var temp = new GetUserTypeResponse();
            BeanUtils.copyProperties(x, temp);
            temp.setSelectCompany(x.getSelectCompany().stream().map(k -> new GetUserTypeResponse.SelectCompany() {{
                setCompanyName(k.getCompanyName());
                setCompanyId(k.getCompanyId());
            }}).collect(Collectors.toList()));
            return temp;

        }).collect(Collectors.toList());
        List<YDGMCWhiteList> whiteList = new ArrayList<>();
        if (request.getUserId() > 0) {
            whiteList = getWhiteList(request);
        }
        List<YDGUserType> finalTypes = types;
        result.addAll(whiteList.stream().map(x -> {
            if (!x.validity()) {
                return null;
            }
            var userType = finalTypes.stream().filter(o -> o.getId() == x.getType()).findFirst();
            if (userType.isEmpty()) {
                return null;
            }
            var temp = new GetUserTypeResponse();
            BeanUtils.copyProperties(userType.get(), temp);
            temp.setSelectCompany(userType.get().getSelectCompany().stream().map(k -> new com.jd.mallcoo.custom.contract.dto.yidigang.GetUserTypeResponse.SelectCompany() {{
                setCompanyName(k.getCompanyName());
                setCompanyId(k.getCompanyId());
            }}).collect(Collectors.toList()));
            temp.setEffective(x.getEffective());
            temp.setExpiration(x.getExpiration());
            temp.setPrice(x.getPrice());
            temp.setBegin(x.getBegin());
            temp.setEnd(x.getEnd());
            temp.setIntegerVal(x.getIntegerVal());
            return temp;
        }).collect(Collectors.toList()));
        return result.stream().filter(Objects::nonNull).collect(Collectors.toList());
    }

    private List<YDGUserType> getUserType(Long mallid) {
        return ydgUserTypeIRepository.query(Criteria.where("MallID").is(mallid));
    }

    /**
     * 根据id查询月租类型
     *
     * @param request
     * @return
     */
    public GetUserTypeResponse getUserTypeById(UserTypeByIdRequest request) {
        var entity = ydgUserTypeIRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "月租类型不存在");
        }
        var result = new GetUserTypeResponse();
        BeanUtils.copyProperties(entity, result);
        result.setSelectCompany(entity.getSelectCompany().stream().map(k -> new GetUserTypeResponse.SelectCompany() {{
            setCompanyName(k.getCompanyName());
            setCompanyId(k.getCompanyId());
        }}).collect(Collectors.toList()));
        if (entity.getWhite()) {
            var whiteList = getWhiteList(request);
            var white = whiteList.stream().filter(x -> x.getType() == entity.getId()).findFirst();
            var now = LocalDateTime.now();
            if (white.isEmpty()) {
                throw new BizException(0, "月租类型白名单异常");
            }
            result.setEffective(white.get().getEffective());
            result.setExpiration(white.get().getExpiration());
            result.setPrice(white.get().getPrice());
            result.setBegin(white.get().getBegin());
            result.setEnd(white.get().getEnd());
            result.setIntegerVal(white.get().getIntegerVal());
        }
        if (request.getValidate() && !result.validity()) {
            throw new BizException(0, "月租类型失效");
        }
        return result;
    }

    /**
     * 查询月租车配置
     *
     * @param request
     * @return
     */
    public MonthConfigResponse getMonthConfig(BaseUserIdRequest request) {
        var config = globalConfigRepository.getConfig(request.getMallID());
        if (config == null) {
            throw new BizException(0, "未找到配置信息");
        }
        var userTYpeReq = new GetUserTypeRequest() {{
            setMallID(request.getMallID());
            setType(0);
            setUserId(request.getUserId());
        }};
        var type0 = getUserType(userTYpeReq);
        userTYpeReq.setType(1);
        var type1 = getUserType(userTYpeReq);
        return new MonthConfigResponse() {{
            setDurationMonth(config.getDurationMonth());
            setTopPhoto(config.getTopPhoto());
            setType0(!type0.isEmpty());
            setType1(!type1.isEmpty());
        }};
    }

    /**
     * 月租车用户信息
     *
     * @param request
     * @return
     */
    public IsCompanyInsideAndConfigResponse isCompanyInsideAndConfig(
            IsCompanyInsideAndConfigRequest request) {
        var config = globalConfigRepository.getConfig(request.getMallID());
        if (config == null) {
            throw new BizException(0, "未找到配置信息");
        }
        IsCompanyInsideAndConfigResponse result = new IsCompanyInsideAndConfigResponse();
        boolean isCompanyInside = false;
//        var usetType = config.getUserTypeManagerList().stream().filter(x -> x.getUserType() == 2)
//                .collect(Collectors.toList());
//        if (usetType.size() == 1) {
//            isCompanyInside = usetType.get(0).getCompanyIds().contains(request.getCompanyId());
        result = ModelConverterUtil.toVo(config, IsCompanyInsideAndConfigResponse.class);
        result.setCompanyInside(isCompanyInside);
        var monthCarUser = monthCarUserRepository
                .queryOne(Criteria.where("UserId").is(request.getUserId()).and("UserStatus").is(1).and("MallID")
                        .is(request.getMallID()));
        if (monthCarUser != null) {
            result.setCurrUserType(monthCarUser.getUserType());
            result.setEffectiveUser(true);
            result.setCarNumOne(monthCarUser.getCarNumOne());
            result.setCarNumTwo(monthCarUser.getCarNumTwo());

        } else {
            result.setEffectiveUser(false);
        }

        var payorderinfos = payOrderInfoRepository.query(Criteria.where("UserId").is(request.getUserId())
                .and("PayStatus").is(3).and("MallID")
                .is(request.getMallID()));
        List<MonthCardOrder> monthCardOrders = new ArrayList<>();
        var listUserType = getUserType(request.getMallID());
        if (!payorderinfos.isEmpty()) {
            for (var item : payorderinfos) {
                MonthCardOrder e = new MonthCardOrder();
                BeanUtils.copyProperties(item, e);
                var userType = listUserType.stream().filter(x -> x.getId() == e.getPriceType()).findFirst();
                userType.ifPresent(ydgUserType -> e.setUserTypeName(ydgUserType.getTypeName()));
                monthCardOrders.add(e);
            }
            result.setEffectiveOrder(true);
        } else {
            result.setEffectiveOrder(false);
        }
        var payStatus0 = payOrderInfoRepository.queryOne(Criteria.where("UserId").is(request.getUserId())
                .and("PayStatus").is(0).and("MallID").is(request.getMallID()).and("CreateTime").gt(LocalDateTime.now().plusMinutes(-15)));
        if (payStatus0 != null) {
            MonthCardOrder e = new MonthCardOrder();
            BeanUtils.copyProperties(payStatus0, e);
            var userType = listUserType.stream().filter(x -> x.getId() == e.getPriceType()).findFirst();
            userType.ifPresent(ydgUserType -> e.setUserTypeName(ydgUserType.getTypeName()));
            monthCardOrders.add(e);
        }
        result.setMonthCardOrders(monthCardOrders);
        result.setBeginReletDay(config.getBeginReletDay());
        result.setEndReletDay(config.getEndReletDay());
        return result;
//        }
//        throw new BizException(0, "配置了多个内部员工配置");
    }

    /**
     * 申请月租车
     *
     * @param request
     * @return
     */

    public Boolean applyMonthCard(ApplyMonthCardRequest request) {
        var validity_user = gUser(request, true);
//        if (users != null) {
//            throw new BizException(0, "您已申请过月租车业务");
//        }
        var user = getCurrUser(request);
//        var config = globalConfigRepository.getConfig(request.getMallID());
//        if (config == null) {
//            throw new BizException(0, "未找到配置信息");
//        }
//        var userType = config.getUserTypeManagerList().stream().filter(x -> x.getUserType() == request.getUserType()).findFirst();
//        if (userType.isEmpty()) {
//            throw new BizException(0, "未找到车主类型配置");
//        }
        var ydgUserType = getUserTypeById(new UserTypeByIdRequest() {{
            setId(request.getUserType());
            setUserId(request.getUserId());
            setMallID(request.getMallID());
            setValidate(false);
        }});
        if (!ydgUserType.validity()) {
            throw new BizException(0, "月租类型失效");
        }

        MonthCarUser entity = MonthCarUser.CreateEntity(MonthCarUser.class);
        entity.setPhone(user.getMobile());
        entity.setName(user.getUserName());
        entity.setUserId(request.getUserId());
        entity.setMallid(request.getMallID());
        entity.setUserType(request.getUserType());
//        copyProperties(request, entity);
        entity.setUsergroupId(ydgUserType.getUsergroupId());
        entity.setAgreementManager(ydgUserType.getAgreementManager());
        var ydgCompany = new YDGCompany();
        if (ydgUserType.getType() == 1) {
            var ydgEmployee = new YDGEmployee();
            ydgEmployee = ydgEmployeeRepository.queryOne(createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("IsEnable").is(true).and("AuditStatus").is(1));
            if (ydgEmployee == null) {
                throw new BizException(0, "该用户未认证，无法申请写字楼员工月租类型");
            }
            ydgCompany = ydgCompanyIRepository.queryOne(createMallIdCriteria(request).and("_id").is(ydgEmployee.getCompanyId()));
            if (ydgCompany == null) {
                throw new BizException(0, "公司信息错误，请联系管理员");
            }
            entity.setBuildName(ydgCompany.getBuildName());
            entity.setBuildId(ydgCompany.getBuildid());
            entity.setCompany(ydgCompany.getCnName());
        }

        String tjd_userInfoId = "";
        var order = getValidityOrder(request);
        if (order != null) {//老用户申请
            entity.setCarNumOne(order.getCarNumOne());
            entity.setCarNumTwo(order.getCarNumTwo());
            if (validity_user == null) {
                validity_user = gUser(request, false);
                if (validity_user == null) {
                    throw new BizException(0, "数据异常");
                }
            }
            tjd_userInfoId = validity_user.gettJD_userinfoId();
            String finalTjd_userInfoId = tjd_userInfoId;
            UpdateUserGroupRelationRequest req = new UpdateUserGroupRelationRequest() {{
                setOperatorId(user.getID() + "");
                setOperatorLogin(user.getID() + "");
                setUserinfoId(finalTjd_userInfoId);
                setGroupIds(new ArrayList<>() {{
                    add(ydgUserType.getUsergroupId());
                }});
            }};
            var UpUserGroupResp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("tcRentSetupdateUserGroupRelation");
                setArgs(new ArrayList<>() {{
                    add(JsonUtil.obj2String(req));
                }});
            }});
            if (UpUserGroupResp.getCode() != 1) {
                throw new BizException(UpUserGroupResp.getCode(), UpUserGroupResp.getMessage());
            }
        } else {
            //新用户申请
//            var type = 0;
//            if (!StrUtil.isEmpty(request.getCarNumOne())) {
//                tjd_userInfoId = getTJDUserInfoid(request.getCarNumOne(), request.getMallID());
//                type = 1;
//            }
//            if (!StrUtil.isEmpty(request.getCarNumTwo())) {
//                var temptjd_userInfoId = getTJDUserInfoid(request.getCarNumTwo(), request.getMallID());
//                if (!StrUtil.isEmpty(tjd_userInfoId) && !StrUtil.isEmpty(temptjd_userInfoId) && !tjd_userInfoId.equals(temptjd_userInfoId)) {
//                    throw new BizException(0, "车牌已经被其他用户绑定，请前往停简单线下解绑");
//                }
//                if (StrUtil.isEmpty(tjd_userInfoId)) {
//                    tjd_userInfoId = temptjd_userInfoId;
//                    type = 2;
//                }
//            }
//            if (StrUtil.isEmpty(tjd_userInfoId) || (validity_user != null && tjd_userInfoId.equals(validity_user.gettJD_userinfoId()))) {
            if (validity_user != null) {
                MonthCarUser finalValidity_user = validity_user;
                DeleteUserRequest deleteUserRequest = new DeleteUserRequest() {{
                    setUserinfoId(finalValidity_user.gettJD_userinfoId());
                    setOperatorId(request.getUserId() + "");
                    setOperatorLogin("用户重新申请月租车");
                }};
                var deleteUserData = thirdApi.AnyMallCard(new AnyRequest() {{
                    setMallID(request.getMallID());
                    setMethod("tcRentSetdeleteUser");
                    setArgs(new ArrayList<>() {{
                        add(JsonUtil.obj2String(deleteUserRequest));
                    }});
                }});
                if (deleteUserData.getCode() != 1) {
                    throw new BizException(deleteUserData.getCode(), deleteUserData.getMessage());
                }
            }
            NocompanyCreateUserRequest req;
            var username = user.getID() + "";
            if (!StrUtil.isBlank(user.getUserName())) {
                username = user.getUserName();
                if (username.length() > 10) {
                    username = username.substring(0, 10);
                }
            }
            String finalUsername = username;
            var companyName = ydgCompany.getCnName();
            if (StrUtil.isBlank(companyName)) {
                req = new NocompanyCreateUserRequest() {{
                    setName(finalUsername);
                    setOperatorId(user.getID() + "");
                    setPhone(user.getMobile());
                    setOperatorLogin(user.getID() + "");
                    setUsergroupId(ydgUserType.getUsergroupId());
                }};
            } else {
                req = new CreateUserRequest() {{
                    setName(finalUsername);
                    setOperatorId(user.getID() + "");
                    setPhone(user.getMobile());
                    setOperatorLogin(user.getID() + "");
                    setUsergroupId(ydgUserType.getUsergroupId());
                    setCompany(companyName);
                }};
            }
            var createUserData = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("tcRentSetcreateUser");
                setArgs(new ArrayList<>() {{
                    add(JsonUtil.obj2String(req));
                }});
            }});
            if (createUserData.getCode() != 1) {
                throw new BizException(createUserData.getCode(), "缴费失败");
            }
            var createuserResp = createUserData.getFormatData(CreateUserResponse.class);
            tjd_userInfoId = createuserResp.getUserinfoId();
//            } else {
//                throw new BizException(0, String.format("车牌%s已被其他车主绑定", type == 1 ? request.getCarNumOne() : request.getCarNumTwo()));
//            }
        }
        entity.settJD_userinfoId(tjd_userInfoId);
        entity.setUserStatus(1);
        entity.setAuthTime(LocalDateTime.now());
        monthCarUserRepository.saveEntity(entity);
        if (validity_user != null) {
            MonthCarUser dbvalidity_user = validity_user.CreateEntity();
            dbvalidity_user.setUserStatus(2);
            monthCarUserRepository.saveEntity(dbvalidity_user);
        }
        return true;
    }

    /**
     * 是否产生过有效订单
     *
     * @param request
     * @return
     */
    public Boolean hasOrder(BaseUserIdRequest request) {
        var user = gUser(request, true);
        if (user == null) {
            throw new BizException(0, "当前用户没有有效的月租车用户身份");
        }
        return getValidityOrder(request) != null;

    }

    public Boolean unbindCardNo(ChangebindCardNoRequest request) {
        LocalDateTime now = LocalDateTime.now();
        var config = globalConfigRepository.getConfig(request.getMallID());
        if (config == null) {
            throw new BizException(0, "全局配置不存在");
        }
        var strMonth = DateTimeUtil.getLocalDateTimeToStr(now, "yyyy-MM");
        var ChangeRecord = carNOChangeRecordIRepository.queryOne(createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("MonthTag").is(strMonth));
        if (ChangeRecord == null) {
            ChangeRecord = CarNOChangeRecord.CreateEntity(CarNOChangeRecord.class);
            ChangeRecord.setMonthTag(strMonth);
            ChangeRecord.setTimes(0);
            ChangeRecord.setUserId(request.getUserId());
            ChangeRecord.setMallid(request.getMallID());
        } else {
            if (ChangeRecord.getTimes() >= config.getUnbindTime() && config.getUnbindTime() != 0) {
                throw new BizException(0, "超过解绑限制次数");
            }
            var times = ChangeRecord.getTimes();
            ChangeRecord = ChangeRecord.CreateEntity();
            ChangeRecord.setTimes(times);
        }

        var user = gUser(request, true);
        if (user == null) {
            throw new BizException(0, "未找到用户信息");
        }
        if (StrUtil.isEmpty(user.getCarNumTwo()) && StrUtil.isEmpty(user.getCarNumOne())) {
            throw new BizException(0, "非法解绑车牌");
        }
        if (!request.getCardNo().equals(user.getCarNumOne()) && !request.getCardNo().equals(user.getCarNumTwo())) {
            throw new BizException(0, "非法解绑车牌");
        }

        var cards = monthCarInfoRepository.query(createMallIdCriteria(request).and("BindUser").is(user.getUserId()).and("InvalidTime").gte(now).and("CarNum").is(request.getCardNo()));
        if (cards.isEmpty()) {
            throw new BizException(0, "非法解绑车牌");
        }

        DeleteCarInfoRequest req = new DeleteCarInfoRequest() {{
            setCarinfoId(cards.get(0).getTJD_carinfoId());
            setOperatorId(user.getUserId() + "");
            setOperatorLogin(user.getUserId() + "");
        }};
        var delCardResp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("tcRentSetdeleteCarInfo");
            setArgs(new ArrayList<>() {{
                add(JsonUtil.obj2String(req));
                add(user.gettJD_userinfoId());
            }});
        }});
        if (delCardResp.success()) {
            for (MonthCarInfo card : cards) {
                del(monthCarInfoRepository, card);
            }
            Criteria criteria = Criteria.where("PayStatus").is(3).and("InvalidTime").gte(now).and("MallID")
                    .is(request.getMallID());
            criteria.orOperator(Criteria.where("CarNumOne").is(request.getCardNo()), Criteria.where("CarNumTwo").is(request.getCardNo()));
            var payorderinfos = payOrderInfoRepository.query(criteria);
            for (PayOrderInfo payorderinfo : payorderinfos) {
                PayOrderInfo dbpayorderinfo = payorderinfo.CreateEntity();
                if (request.getCardNo().equals(payorderinfo.getCarNumTwo())) {
                    dbpayorderinfo.setCarNumTwo("");
                }
                if (request.getCardNo().equals(payorderinfo.getCarNumOne())) {
                    dbpayorderinfo.setCarNumOne("");
                }
                payOrderInfoRepository.saveEntity(dbpayorderinfo);
            }
            MonthCarUser dbuser = user.CreateEntity();
            if (request.getCardNo().equals(user.getCarNumTwo())) {
                dbuser.setCarNumTwo("");
            }
            if (request.getCardNo().equals(user.getCarNumOne())) {
                dbuser.setCarNumOne("");
            }
            monthCarUserRepository.saveEntity(dbuser);
            ChangeRecord.setTimes(ChangeRecord.getTimes() + 1);
            carNOChangeRecordIRepository.saveEntity(ChangeRecord);
            return true;
        }
        return false;
    }

    /**
     * 停简单白名单
     *
     * @param request
     * @return
     */
    private List<YDGMCWhiteList> getWhiteList(BaseUserIdRequest request) {
        var user = getCurrUser(request);
        return ydgmcWhiteListRepository.query(Criteria.where("Mobile").is(user.getMobile()).and("Status").is(1));
    }


    /**
     * 创建月租车订单
     *
     * @param request
     * @return
     */
    public CreateOrderResponse createOrder(CreateOrderRequest request) {

        LocalDateTime now = LocalDateTime.now();
        var criteriaUser = Criteria.where("MallID")
                .is(request.getMallID()).and("UserStatus").is(1).and("UserId").ne(request.getUserId());

        var ulist = monthCarUserRepository.query(criteriaUser);
        if (!StrUtil.isEmpty(request.getCarNumOne())) {
            if (ulist.stream().filter(x -> (x.getCarNumOne() + "").equals(request.getCarNumOne())
                    || (x.getCarNumTwo() + "").equals(request.getCarNumOne())).count() > 0) {
                throw new BizException(0, String.format("车牌%s已被其他用户绑定", request.getCarNumOne()));
            }
        }
        if (!StrUtil.isEmpty(request.getCarNumTwo())) {
            if (ulist.stream().filter(x -> (x.getCarNumOne() + "").equals(request.getCarNumTwo())
                    || (x.getCarNumTwo() + "").equals(request.getCarNumTwo())).count() > 0) {
                throw new BizException(0, String.format("车牌%s已被其他用户绑定", request.getCarNumTwo()));
            }
        }
        var user = monthCarUserRepository
                .queryOne(createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("UserStatus").is(1));
        if (user == null) {
            throw new BizException(0, "用户未申请月租车业务");
        }
        MonthCarUser finalUser = user;
        String TJD_carinfoId1 = validateTJDCardNo(request.getMallID(), request.getCarNumOne(), user.gettJD_userinfoId());
        String TJD_carinfoId2 = validateTJDCardNo(request.getMallID(), request.getCarNumTwo(), user.gettJD_userinfoId());

        var ydgUserType = getUserTypeById(new UserTypeByIdRequest() {{
            setId(finalUser.getUserType());
            setUserId(request.getUserId());
            setMallID(request.getMallID());
            setValidate(false);
        }});

//        var ydgUserType = ydgUserTypeIRepository.queryById(user.getUserType());
//        if (ydgUserType == null) {
//            throw new BizException(0, "未找到与用户匹配的用户分类配置");
//        }
        if (!ydgUserType.validity()) {
            throw new BizException(0, "月租类型已失效,请重新申请");
        }
        if (ydgUserType.getType() == 1) {
            var where = createMallIdCriteria(request);
            where.and("UserId").is(request.getUserId()).and("IsEnable").is(true);
            var ydgEmployee = ydgEmployeeRepository.queryOne(where);
            if (ydgEmployee == null) {
                throw new BizException(0, "员工身份不存在或被禁用");
            }
            if (ydgUserType.getSelectCompany().stream().noneMatch(x -> Objects.equals(x.getCompanyId(), ydgEmployee.getCompanyId()))) {
                throw new BizException(0, "当前月租类型不支持该员工所属公司");
            }
        }
        QueryCarInfoRequest.QueryCarInfoRequestV2 q = new QueryCarInfoRequest.QueryCarInfoRequestV2() {{
            setUserinfoId(finalUser.gettJD_userinfoId());
            setStart(0);
            setLimit(10);
        }};
        var queryRes = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(finalUser.getMallid());
            setMethod("tcRentSetqueryCarInfo");
            setArgs(new ArrayList<>() {{
                add(JsonUtil.obj2String(q));
            }});
        }});
        if (queryRes.getCode() != 1) {
            throw new BizException(queryRes.getCode(), queryRes.getMessage());
        }
        var qcResp = queryRes.getFormatData(QueryCarInfoResponse.class);

//        var config = globalConfigRepository.queryOneByMallId(request.getMallID());
//        if (config == null) {
//            throw new BizException(0, "未找到配置信息");
//        }

//        if (config.getBeginReletDay() > now.getDayOfMonth() || config.getEndReletDay() < now.getDayOfMonth()) {
//            throw new BizException(0,
//                    String.format("可购买月租卡为每月%d-%d", config.getBeginReletDay(), config.getEndReletDay()));
//        }


//        var typeConfigs = config.getUserTypeManagerList().stream()
//                .filter(x -> x.getUserType().equals(userType)).collect(Collectors.toList());
//        if (typeConfigs == null || typeConfigs.isEmpty()) {
//            throw new BizException(0, "未找到与用户匹配的用户分类配置");
//        }
        PayOrderInfo order = PayOrderInfo.CreateEntity(PayOrderInfo.class);
        copyProperties(request, order);
//        var typeConfig = typeConfigs.get(0);
//        YDGMCWhiteList white = null;
//        if (ydgUserType.getWhite()) {
//            var list = getWhiteList(request);
//            var temp = list.stream().filter(x -> x.getType().equals(ydgUserType.getId())).findFirst();
//            if (temp.isPresent()) {
//                white = temp.get();
//            }
//            if (white == null) {
//                throw new BizException(0, "白名单类型数据不能使用");
//            }
//        }
//
//        if (white == null) {
//            white = new YDGMCWhiteList() {{
//                setUnit(ydgUserType.getUnit());
//                setBegin(ydgUserType.getBegin());
//                setEnd(ydgUserType.getEnd());
//                setIntegerVal(ydgUserType.getIntegerVal());
//                setPrice(ydgUserType.getPrice());
//            }};
//        }
        if (ydgUserType.getToll()) {
            switch (ydgUserType.getUnit()) {
                case 0:
                case 1:
                    BigDecimal num1 = BigDecimal.valueOf(ydgUserType.getPrice());
                    BigDecimal num2 = new BigDecimal(request.getDuration());
                    BigDecimal result = num1.multiply(num2);
                    if (request.getTotalAmount().doubleValue() != result.doubleValue()) {
                        throw new BizException(0, "计算的总金额不正确");
                    }
                    break;
                case 2:
                case 3:
                    if (request.getTotalAmount().doubleValue() != ydgUserType.getPrice()) {
                        throw new BizException(0, "计算的总金额不正确");
                    }
                    break;
            }
        }
        switch (ydgUserType.getUnit()) {
            case 0://天
                order.setInvalidTime(order.getEffectTime().plusDays(request.getDuration()).plusSeconds(-1));
                break;
            case 1://月
                order.setInvalidTime(order.getEffectTime().plusDays(request.getDuration() * 30).plusSeconds(-1));
                break;
            case 3://包干价
                order.setInvalidTime(order.getEffectTime().plusDays(ydgUserType.getIntegerVal() * 30).plusSeconds(-1));
                order.setDuration(ydgUserType.getIntegerVal().longValue());
                break;
            case 2://固定时长
                order.setEffectTime(ydgUserType.getBegin());
                order.setInvalidTime(ydgUserType.getEnd());
                break;
        }
//            unit = white.getUnit();


        var carddata = clientuser.getMallCard(new GetMallCardRequest(request.getMallID(), request.getUserId(), "", ""));
        if (carddata.getCode() != 1) {
            throw new BizException(carddata.getCode(), carddata.getMessage());
        }
        var wheretime = createMallIdCriteria(request);
        var listtime = payOrderInfoRepository.count(
                wheretime.and("PayStatus").is(3).and("UserId").is(request.getUserId())
                        .orOperator(
                                Criteria.where("EffectTime").lte(order.getEffectTime()).and("InvalidTime").gte(order.getEffectTime()),
                                Criteria.where("EffectTime").lte(order.getInvalidTime()).and("InvalidTime").gte(order.getInvalidTime()),
                                Criteria.where("EffectTime").gte(order.getEffectTime()).lte(order.getInvalidTime()),
                                Criteria.where("InvalidTime").gte(order.getEffectTime()).lte(order.getInvalidTime())
                        ));
        if (listtime > 0) {
            throw new BizException(0, "请检查您的订单,订单时间冲突");
        }
        var orderWhere = Criteria.where("MallID").is(request.getMallID()).and("PayStatus").is(3).and("InvalidTime")
                .gte(now).and("UserId").is(request.getUserId());
        var orders = payOrderInfoRepository.query(orderWhere);

        if (orders.size() >= 2) {
            throw new BizException(0, "已存在待生效的订单");
        }
        if (orders.size() == 1) {
            if (orders.get(0).getEffectTime().isAfter(now)) {
                throw new BizException(0, "已存在待生效的订单");
            } else {
                if (!orders.get(0).getUsergroupId().equals(ydgUserType.getUsergroupId())) {
                    throw new BizException(0, "月租类型月租id变化,请重新申请月租车");
                }
            }
        }
        if (!StrUtil.isEmpty(request.getCarNumOne()) && StrUtil.isEmpty(TJD_carinfoId1)) {
            TJD_carinfoId1 = searandBindCard(request.getCarNumOne(), request.getMallID(), user);
        }
        if (!StrUtil.isEmpty(request.getCarNumTwo()) && StrUtil.isEmpty(TJD_carinfoId2)) {
            TJD_carinfoId2 = searandBindCard(request.getCarNumTwo(), request.getMallID(), user);
        }

        var orderNo = autoIncrementedRepository.getNextCode("YDGYZC", 1000000, PayOrderInfo.class.getName(),
                "OrderNum", "000000000000000");
        order.setPrice(BigDecimal.valueOf(ydgUserType.getPrice()));
        order.setPayStatus(0);
        order.setAgreementManager(ydgUserType.getAgreementManager());
        order.setUsergroupId(ydgUserType.getUsergroupId());
        order.setBuildName(user.getBuildName());
        order.setBuildId(user.getBuildId());
        order.setCompany(user.getCompany());
        if (ydgUserType.getWhite()) {
            if (ydgUserType.getToll()) {
                order.setPrice(BigDecimal.valueOf(ydgUserType.getPrice()));
            } else {
                order.setPrice(BigDecimal.valueOf(0));
                order.setPayStatus(PayStatusEnum.PAY_SUCCESS.getCode());
            }
        }
        order.setOrderNum(orderNo);
        order.setUnit(ydgUserType.getUnit());
        order.setPhone(user.getPhone());
        order.setMemberCard(carddata.getData().getCardNo());
        order.setPriceType(user.getUserType());
        order.setCarNumChangeTime(LocalDateTime.now());
//        order.sett1JD_cardId(user.gettJD_cardId());
        order = payOrderInfoRepository.saveEntity(order);
        DecimalFormat df = new DecimalFormat("0.00");
        if (ydgUserType.getToll()) {
            var payResult = clientPay
                    .createOrder(new PayOrderRequest(
                            order.getOrderNum(),
                            order.getTotalAmount(),
                            order.getMallid(),
                            String.format("颐堤港月租车，支付%s", df.format(order.getTotalAmount().doubleValue())),
                            order.getUserId(),
                            15,
                            25,
                            request.getCallbackUrl() + order.getId()));
            if (payResult.getCode() == 1) {
                order.setPayOrderID(payResult.getData().PayOrderId);
            } else {
                order.setPayStatus(2);
                order.setErrorMsg(payResult.getMessage());
            }
        } else {
            tjdCard(user, order, order);
            if (!StrUtil.isEmpty(order.getCarNumOne())) {
                CreateMonthCarInfo(order, user, TJD_carinfoId1, order.getCarNumOne());
            }
            if (!StrUtil.isEmpty(order.getCarNumTwo())) {
                CreateMonthCarInfo(order, user, TJD_carinfoId2, order.getCarNumTwo());
            }
        }
        var currUser = getCurrUser(request);
//        order.sett1JD_cardId(user.gettJD_cardId());

        List<DeleteCarInfoRequest> deleteCarInfoRequests = new ArrayList<>();

        for (QueryCarInfoResponse.CarList carList : qcResp.getCarList()) {
            if (!carList.getCarinfoId().equals(TJD_carinfoId1) && !carList.getCarinfoId().equals(TJD_carinfoId2)) {
                deleteCarInfoRequests.add(new DeleteCarInfoRequest() {{
                    setCarinfoId(carList.getCarinfoId());
                    setOperatorId(currUser.getID() + "");
                    setOperatorLogin(currUser.getID() + "");
                }});
            }
        }
        if (!deleteCarInfoRequests.isEmpty()) {
            thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("tcRentSetdeleteCarInfoV2");
                setArgs(new ArrayList<>() {{
                    add(JsonUtil.obj2String(deleteCarInfoRequests));
                    add(finalUser.gettJD_userinfoId());
                }});
            }});
        }

//        if (!Objects.equals(request.getCarNumOne(), finalUser.getCarNumOne()) && !Objects.equals(request.getCarNumTwo(), finalUser.getCarNumOne())) {
//            var delCard = monthCarInfoRepository.queryOne(createMallIdCriteria(request).and("CarNum").is(finalUser.getCarNumOne()).and("BindUser").is(finalUser.getUserId()));
//            if (delCard != null) {
//                DeleteCarInfoRequest req = new DeleteCarInfoRequest() {{
//                    setCarinfoId(delCard.getTJD_carinfoId());
//                    setOperatorId(currUser.getID() + "");
//                    setOperatorLogin(currUser.getID() + "");
//                }};
//                var delCardResp = thirdApi.AnyMallCard(new AnyRequest() {{
//                    setMallID(request.getMallID());
//                    setMethod("tcRentSetdeleteCarInfo");
//                    setArgs(new ArrayList<>() {{
//                        add(JsonUtil.obj2String(req));
//                        add(finalUser.gettJD_userinfoId());
//                    }});
//                }});
//            }
//        }
//        if (!Objects.equals(request.getCarNumOne(), finalUser.getCarNumTwo()) && !Objects.equals(request.getCarNumTwo(), finalUser.getCarNumTwo())) {
//            var delCard = monthCarInfoRepository.queryOne(createMallIdCriteria(request).and("CarNum").is(finalUser.getCarNumTwo()).and("BindUser").is(finalUser.getUserId()));
//            if (delCard != null) {
//                DeleteCarInfoRequest req = new DeleteCarInfoRequest() {{
//                    setCarinfoId(delCard.getTJD_carinfoId());
//                    setOperatorId(currUser.getID() + "");
//                    setOperatorLogin(currUser.getID() + "");
//                }};
//                var delCardResp = thirdApi.AnyMallCard(new AnyRequest() {{
//                    setMallID(request.getMallID());
//                    setMethod("tcRentSetdeleteCarInfo");
//                    setArgs(new ArrayList<>() {{
//                        add(JsonUtil.obj2String(req));
//                        add(finalUser.gettJD_userinfoId());
//                    }});
//                }});
//            }
//        }
        user = user.CreateEntity();
        user.setCarNumOne(request.getCarNumOne());
        user.setCarNumTwo(request.getCarNumTwo());
        monthCarUserRepository.saveEntity(user);
        payOrderInfoRepository.saveEntity(order);
        for (var temporder : orders) {
            PayOrderInfo hisOrder = temporder.CreateEntity();
            hisOrder.setCarNumOne(request.getCarNumOne());
            hisOrder.setCarNumTwo(request.getCarNumTwo());
            payOrderInfoRepository.saveEntity(hisOrder);
        }
        return new CreateOrderResponse(order.getId(), orderNo, order.getPayOrderID(), request.getTotalAmount());
    }


    /**
     * 支付成功通知
     *
     * @param request
     * @return
     */
    public PayNotifyResponse payOrderNotify(payOrderNotifyRequest request) {
        var order = payOrderInfoRepository.queryOne(Criteria.where("OrderNum").is(request.getOrderNo()));
        if (order == null) {
            return new PayNotifyResponse(0, "支付订单不存在");
        }
        if (order.getPayStatus() == 3) {
            return new PayNotifyResponse(1);
        }
        if (order.getPayStatus() != 0) {
            return new PayNotifyResponse(0, "订单状态有误");
        }
        var payState = clientPay.orderStateQuery(new OrderQueryRequest(order.getMallid(), order.getOrderNum()));
        if (payState.getCode() != 1) {
            return new PayNotifyResponse(0, String.format("支付单号:%s支付中心支付单不存在", request.getPayOrderId()));
        }
        if (payState.getData() == null || payState.getData().PayOrderState != 3) {
            return new PayNotifyResponse(0, String.format("支付单号:%s支付中心支付单未支付成功", request.getPayOrderId()));
        }

        PayOrderInfo order2 = order.CreateEntity();
        var user = gUser(new BaseUserIdRequest() {{
            setMallID(order.getMallid());
            setUserId(order.getUserId());
        }}, true);

//        try{
            tjdCard(user, order, order2);
//        }catch (BizException ex) {
//            payOrderInfoRepository.saveEntity(order2);
//            order2.setPayStatus(2);
//            var returnResp = clientPay.createRefund(new RefundRequest(order.getTotalAmount().doubleValue(), user.getUserId(), order.getOrderNum(), String.format("颐堤港月租车退款：%s", ex.getMessage()), order.getOrderNum() + "return"));
//            order2.setReturnTradeNo(returnResp.getValidateData().RefundId);
//            payOrderInfoRepository.saveEntity(order2);
//            throw ex;
//        }

//        order2.sett1JD_cardId(user.gettJD_cardId());
        order2.setPaymentPlatformTradeNo(payState.getData().TransactionId);
        order2.setPayStatus(3);
        DateTimeFormatter df = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        order2.setPayTime(LocalDateTime.parse(request.getPaymentTime().replace("T", " "), df));
        order2.setPayType(request.getPayChannel());
        payOrderInfoRepository.saveEntity(order2);


        QueryCarInfoRequest.QueryCarInfoRequestV2 q = new QueryCarInfoRequest.QueryCarInfoRequestV2() {{
            setUserinfoId(user.gettJD_userinfoId());
            setStart(0);
            setLimit(10);
        }};
        var queryRes = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(user.getMallid());
            setMethod("tcRentSetqueryCarInfo");
            setArgs(new ArrayList<>() {{
                add(JsonUtil.obj2String(q));
            }});
        }});
        if (queryRes.getCode() != 1) {
            throw new BizException(queryRes.getCode(), queryRes.getMessage());
        }
        var qcResp = queryRes.getFormatData(QueryCarInfoResponse.class);


        if (!StrUtil.isEmpty(order.getCarNumOne())) {
            var temp = qcResp.getCarList().stream().filter(x -> x.getCarNum().equals(order.getCarNumOne())).findFirst();
            CreateMonthCarInfo(order, user, temp.isEmpty() ? "" : temp.get().getCarinfoId(), order.getCarNumOne());
        }
        if (!StrUtil.isEmpty(order.getCarNumTwo())) {
            var temp = qcResp.getCarList().stream().filter(x -> x.getCarNum().equals(order.getCarNumTwo())).findFirst();
            CreateMonthCarInfo(order, user, temp.isEmpty() ? "" : temp.get().getCarinfoId(), order.getCarNumTwo());
        }
        return new PayNotifyResponse(1);
    }

    /**
     * 添加绑定车牌
     *
     * @param request
     * @return
     */
    public Boolean addbindCardNo(ChangebindCardNoRequest request) {
        var criteriaUser = Criteria.where("MallID")
                .is(request.getMallID()).and("UserStatus").is(1).and("UserId").ne(request.getUserId());
        criteriaUser.andOperator(Criteria.where("CarNumOne").is(request.getCardNo())
                .orOperator(Criteria.where("CarNumTwo").is(request.getCardNo())));

        var ulist = monthCarUserRepository.query(criteriaUser);
        if (!ulist.isEmpty()) {
            throw new BizException(0,
                    String.format("车牌%s已被其他用户绑定",
                            StrUtil.isEmpty(ulist.get(0).getCarNumOne()) ? ulist.get(0).getCarNumTwo()
                                    : ulist.get(0).getCarNumOne()));
        }
        var user = gUser(request, true);
        if (user == null) {
            throw new BizException(0, "未找到用户信息");
        }
        var orderWhere = createMallIdCriteria(request).and("InvalidTime").gt(LocalDateTime.now()).orOperator(
                Criteria.where("CarNumTwo").is(request.getCardNo()),
                Criteria.where("CarNumOne").is(request.getCardNo())).and("PayStatus").is(PayStatusEnum.PAY_SUCCESS.getCode());

        var ordersCount = payOrderInfoRepository.count(orderWhere);
        if (ordersCount > 0) {
            throw new BizException(0, "车牌已被其他有效或待生效订单绑定");
        }
        if (request.getOrderId() > 0) {
            var orderinfo = payOrderInfoRepository.queryById(request.getOrderId());
            if (orderinfo == null) {
                throw new BizException(0, "未找到订单信息");
            }
            if (orderinfo.getPayStatus() != 3 || orderinfo.getInvalidTime().isBefore(LocalDateTime.now())) {
                throw new BizException(0, "订单无效");
            }
            if (!StrUtil.isBlank(orderinfo.getCarNumOne()) && !StrUtil.isBlank(orderinfo.getCarNumTwo())) {
                throw new BizException(0, "不能继续添加车牌");
            }
            validateTJDCardNo(request.getMallID(), request.getCardNo(), user.gettJD_userinfoId());
            var TJD_cardId = searandBindCard(request.getCardNo(), request.getMallID(), user);
            var where = createMallIdCriteria(request);
            where.and("UserId").is(request.getUserId()).and("InvalidTime").gte(LocalDateTime.now()).and("PayStatus").is(PayStatusEnum.PAY_SUCCESS.getCode());
            var orders = payOrderInfoRepository.query(where);
            for (var itemOrder : orders) {
                PayOrderInfo orderinfo2 = itemOrder.CreateEntity();
                if (StrUtil.isBlank(orderinfo.getCarNumOne())) {
                    orderinfo2.setCarNumOne(request.getCardNo());
                } else if (StrUtil.isBlank(orderinfo.getCarNumTwo())) {
                    orderinfo2.setCarNumTwo(request.getCardNo());
                }

                MonthCarInfo cardinfo = MonthCarInfo.CreateEntity(MonthCarInfo.class);
                cardinfo.setBindUser(itemOrder.getUserId());
                cardinfo.setCarNum(request.getCardNo());
                cardinfo.setCompany(user.getCompany());
                cardinfo.setEffectTime(itemOrder.getEffectTime());
                cardinfo.setInvalidTime(itemOrder.getInvalidTime());
                cardinfo.setMallid(itemOrder.getMallid());
                cardinfo.setOrderNum(itemOrder.getOrderNum());
                cardinfo.setPhone(user.getPhone());
                cardinfo.setRelationTime(LocalDateTime.now());
                cardinfo.setUserName(user.getName());
                cardinfo.setUserType(user.getUserType());
                cardinfo.setBuildId(user.getBuildId());
                cardinfo.setBuildName(user.getBuildName());
                cardinfo.setTJD_carinfoId(TJD_cardId);
                monthCarInfoRepository.saveEntity(cardinfo);

                orderinfo2.setCarNumChangeTime(LocalDateTime.now());
                payOrderInfoRepository.saveEntity(orderinfo2);
            }

            user = user.CreateEntity();
            if (StrUtil.isBlank(orderinfo.getCarNumOne())) {
                user.setCarNumOne(request.getCardNo());
            } else if (StrUtil.isBlank(orderinfo.getCarNumTwo())) {
                user.setCarNumTwo(request.getCardNo());
            }
            monthCarUserRepository.saveEntity(user);
        } else {
            if (StrUtil.isEmpty(user.getCarNumOne())) {
                user = user.CreateEntity();
                user.setCarNumOne(request.getCardNo());
                monthCarUserRepository.saveEntity(user);
            } else if (StrUtil.isEmpty(user.getCarNumTwo())) {
                user = user.CreateEntity();
                user.setCarNumTwo(request.getCardNo());
                monthCarUserRepository.saveEntity(user);
            }

        }
        return true;

    }

    /**
     * 获取月租车申请记录
     *
     * @param request
     * @return
     */
    public Pager<ApplyRecordResponse> getApplyRecord(ApplyRecordRequest request) {
        var data = monthCarUserRepository.getPage(request.getPage(),
                Criteria.where("UserId").is(request.getUserId()).and("MallID").is(request.getMallID()),
                ApplyRecordResponse.class);
        if (data.getTotalCount() > 0) {
            var listUserType = getUserType(request.getMallID());
            for (ApplyRecordResponse datum : data.getData()) {
                var userType = listUserType.stream().filter(x -> x.getId() == datum.getUserType()).findFirst();
                userType.ifPresent(ydgUserType -> datum.setUserTypeName(ydgUserType.getTypeName()));
            }
        }

        return data;
    }

    /**
     * 获取月租车订单
     *
     * @param request
     * @return
     */
    public Pager<OrderResponse> orderList(OrderListRequest request) {
        var list = ydgUserTypeIRepository.query();
        var where = Criteria.where("UserId").is(request.getUserId()).and("MallID").is(request.getMallID());
        if (request.getIsInvoiceList()) {
            List<Integer> status = new ArrayList<>();
            status.add(3);
            where.and("InvaiceStatus").nin(status);
            where.and("PayStatus").is(3);
            where.and("Price").gt(0);
        }
        var data = payOrderInfoRepository.getPage(request.getPage(), where, OrderResponse.class);
        for (OrderResponse datum : data.getData()) {
            var temp = list.stream().filter(x -> x.getId() == datum.getPriceType()).findFirst();
            if (temp.isPresent()) {
                datum.setPriceTypeName(temp.get().getTypeName());
            }
        }
        return data;
    }

    /**
     * 月租车订单详情
     *
     * @param request
     * @return
     */
    public OrderResponse getOrder(IdRequest request) {
        var entity = payOrderInfoRepository.queryById(request.getId());
        if (entity == null || entity.getUserId() != LoginUtil.getUserId()) {
            throw new BizException(0, "无效的订单");
        }
        var type = ydgUserTypeIRepository.queryById(entity.getPriceType());
        OrderResponse result = new OrderResponse();
        BeanUtils.copyProperties(entity, result);
        if (type != null) {
            result.setPriceTypeName(type.getTypeName());
        }
        return result;
    }

    /**
     * 月租车申请开票
     *
     * @param request
     * @return
     */
    public InvoicingResponse invoicing(InvoicingRequest request) {
        var orders = payOrderInfoRepository.queryById(request.getMallID(), request.getOrderIds());
        if (orders.size() != request.getOrderIds().size()) {
            throw new BizException(0, "部分订单未找到");
        }

        if (orders.stream().filter(x -> x.getPayStatus() != 3).count() > 0) {
            throw new BizException(0, "部分订单支付成功");
        }
        var config = invoicingConfigRepository.queryOneByMallId(request.getMallID());
        if (config == null) {
            throw new BizException(0, "未找到开票配置");
        }
        if (!config.getSupport()) {
            throw new BizException(0, "不支持开票");
        }
        BigDecimal TotalAmount = new BigDecimal(0);
        List<BusinessOrderModel> ordermodels = new ArrayList<>();
        for (var x : orders) {
            if (!StrUtil.isEmpty(x.getInvoiceNo())) {
                var queryInvoiceResult = invoiceclient
                        .queryInvoiceOrder(new QueryInvoiceOrderRequest(x.getMallid(), x.getInvoiceNo()));
                if (queryInvoiceResult.getCode() == 1) {
                    if (queryInvoiceResult.getData().InvoiceStatus == 1
                            || queryInvoiceResult.getData().InvoiceStatus == 2
                            || queryInvoiceResult.getData().InvoiceStatus == 3) {
                        asyncService.asyncDo(() -> {
                            var invoiceOrders = payOrderInfoRepository
                                    .query(Criteria.where("InvoiceNo").is(x.getInvoiceNo()));
                            for (var orderinvoice : invoiceOrders) {
                                orderinvoice = orderinvoice.CreateEntity();
                                orderinvoice.setInvaiceStatus(queryInvoiceResult.getData().InvoiceStatus);
                                payOrderInfoRepository.saveEntity(orderinvoice);
                            }

                        });

                        throw new BizException(0, String.format("订单：%s已申请过开票", x.getOrderNum()));
                    }
                } else {
                    throw new BizException(0, String.format("订单：%s已申请过开票", x.getOrderNum()));

                }
            }
            TotalAmount = TotalAmount.add(x.getTotalAmount());
            ordermodels.add(new BusinessOrderModel(x.getOrderNum(), x.getPayOrderID(), ""));
        }
        List<InvoiceProjectModel> invoiceConfigs = new ArrayList<>();
        invoiceConfigs
                .add(new InvoiceProjectModel(config.getGoodsName(), config.getGoodsCode(), config.getGoodsClassCode(),
                        1, TotalAmount.doubleValue(), TotalAmount.doubleValue() * 100,
                        (double) config.getRate() / 100));
        var businessOrderNo = autoIncrementedRepository.getNextCode("YDGYZC", 1000000,
                PayOrderInfo.class.getName(),
                "BusinessOrderNo", "000000000000000");
        CreateInvoiceOrderRequest invoiceOrderRequest = new CreateInvoiceOrderRequest(request.getMallID(),
                orders.get(0).getUserId(), 4, orders.size(), (int) (TotalAmount.doubleValue() * 100), ordermodels,
                invoiceConfigs, request.getReturnUrl(), businessOrderNo, 20, LocalDateTime.now());
        var invoiceOrder = invoiceclient.createInvoiceOrder(invoiceOrderRequest);
        if (invoiceOrder.getCode() != 1) {
            throw new BizException(invoiceOrder.getCode(), invoiceOrder.getMessage());
        } else {
            for (var order : orders) {
                order = order.CreateEntity();
                order.setInvoiceNo(invoiceOrder.getData().InvoiceOrderNo);
                order.setInvaiceStatus(1);
                payOrderInfoRepository.saveEntity(order);
            }
        }
        return new InvoicingResponse(invoiceOrder.getData().InvoiceOrderNo, invoiceOrder.getData().BusinessOrderNo,
                invoiceOrder.getData().ReturnUrl);
        // invoiceclient.openInvoice(new
        // OpenInvoiceRequest(config.getMallid(),orders.get(0).getUserId(),invoiceOrder.getData().InvoiceOrderNo,
    }

    /**
     * 冻结用户
     *
     * @param request
     * @return
     */
    public Boolean frozenUser(BaseUserIdRequest request) {
        var user = monthCarUserRepository
                .queryOne(Criteria.where("UserId").is(request.getUserId()).and("MallID").is(request.getMallID())
                        .and("UserStatus").is(1));
        if (user == null) {
            throw new BizException(0, "未找到用户信息");
        }
        user = user.CreateEntity();
        user.setUserStatus(2);
        monthCarUserRepository.saveEntity(user);
        return true;

    }

    /**
     * 获取月租车车牌列表
     *
     * @param request
     * @return
     */
    public List<String> monthCardList(BaseMallIDRequest request) {
        var where = createMallIdCriteria(request);
//        where.and("InvalidTime").gt(LocalDateTime.now());
        var list = monthCarInfoRepository.query(where);
        return list.stream().map(x -> x.getCarNum()).collect(Collectors.toList());
    }

    /**
     * 更新月租车辆、月租用户数据(刷数据)
     *
     * @param request
     * @return
     */
    public Boolean updateCardandUser(UpdateCardandUserRequest request) {
        var where = createMallIdCriteria(request);
        where.and("CarNum").is(request.getCardNo());
//        where.and("InvalidTime").gt(LocalDateTime.now());
        var cards = monthCarInfoRepository.query(where);
        for (var card : cards) {
            var whereuser = createMallIdCriteria(request);
            whereuser.and("UserId").is(card.getBindUser()).and("UserStatus").is(UserStatusEnum.NORMAL.getCode());
            var user = monthCarUserRepository.queryOne(whereuser);
            card = card.CreateEntity();
            card.setTJD_carinfoId(request.getCarinfoId());
            card.setUserType(user.getUserType());
            card.setBuildId(user.getBuildId());
            card.setBuildName(user.getBuildName());
            card = monthCarInfoRepository.saveEntity(card);
            if (user != null) {
                user = user.CreateEntity();
                user.settJD_userinfoId(request.getUserinfoId());
                user.settJD_cardId(request.getCardId());
                monthCarUserRepository.saveEntity(user);
            }
            var whereorder = createMallIdCriteria(request);
            whereorder.and("OrderNum").is(card.getOrderNum());
            var order = payOrderInfoRepository.queryOne(whereorder);
            if (order != null) {
                order = order.CreateEntity();
                order.settJD_cardId(request.getCardId());
                payOrderInfoRepository.saveEntity(order);
            }

        }
        return true;

    }


    public Boolean updateMonthCardType(UpdateMonthCardTypeRequest request) {
        asyncService.asyncDo(() -> {
            switch (request.getType()) {
                case 0:
                    var list_moncard = monthCarInfoRepository.query(createMallIdCriteria(request).and("UserType").is(request.getYaunlai()));
                    for (MonthCarInfo monthCarInfo : list_moncard) {
                        MonthCarInfo dbmonthCarInfo = monthCarInfo.CreateEntity();
                        dbmonthCarInfo.setUserType(request.getXianzai());
                        monthCarInfoRepository.saveEntity(dbmonthCarInfo);
                    }

                    var list_PayOrderInfo = payOrderInfoRepository.query(createMallIdCriteria(request).and("PriceType").is(request.getYaunlai()));
                    for (PayOrderInfo payOrderInfo : list_PayOrderInfo) {
                        PayOrderInfo dbpayOrderInfo = payOrderInfo.CreateEntity();
                        dbpayOrderInfo.setPriceType(request.getXianzai());
                        payOrderInfoRepository.saveEntity(dbpayOrderInfo);
                    }


                    var list_moncardUser = monthCarUserRepository.query(createMallIdCriteria(request).and("UserType").is(request.getYaunlai()));
                    for (MonthCarUser monthCarUser : list_moncardUser) {
                        MonthCarUser dbmonthCarUser = monthCarUser.CreateEntity();
                        dbmonthCarUser.setUserType(request.getXianzai());
                        monthCarUserRepository.saveEntity(dbmonthCarUser);
                    }
                    break;
                case 1:
                    var list_whiteUser = ydgmcWhiteListRepository.query();
                    for (YDGMCWhiteList ydgmcWhiteList : list_whiteUser) {
                        YDGMCWhiteList dbydgmcWhiteList = ydgmcWhiteList.CreateEntity();
                        dbydgmcWhiteList.setEffective(ydgmcWhiteList.getBegin());
                        dbydgmcWhiteList.setExpiration(ydgmcWhiteList.getEnd());
                        dbydgmcWhiteList.setType(request.getXianzai());
                        ydgmcWhiteListRepository.saveEntity(dbydgmcWhiteList);
                    }
                    break;
                case 2:
                    var list_moncard2 = monthCarInfoRepository.query();
                    var list_PayOrderInfo2 = payOrderInfoRepository.query();
                    var list_moncardUser2 = monthCarUserRepository.query();
                    var list_company = ydgCompanyIRepository.query();
                    for (YDGCompany ydgCompany : list_company) {
                        YDGCompany dbydgCompany = ydgCompany.CreateEntity();
                        dbydgCompany.setBuildid(1);
                        ydgCompanyIRepository.saveEntity(dbydgCompany);
                    }
                    list_company = ydgCompanyIRepository.query();
                    var ydgEmployees = ydgEmployeeRepository.query();
                    for (MonthCarUser monthCarUser : list_moncardUser2) {
                        var employee = ydgEmployees.stream().filter(x -> x.getUserId().equals(monthCarUser.getUserId()) && x.getMallid().equals(monthCarUser.getMallid())).findFirst();
                        if (employee.isPresent()) {
                            var company = list_company.stream().filter(x -> x.getId() == employee.get().getCompanyId()).findFirst();
                            if (company.isPresent()) {
                                MonthCarUser dbmonthCarUser = monthCarUser.CreateEntity();
                                dbmonthCarUser.setBuildName(company.get().getBuildName());
                                dbmonthCarUser.setBuildId(company.get().getBuildid());
                                monthCarUserRepository.saveEntity(dbmonthCarUser);
                            }
                        }
                    }
                    for (PayOrderInfo payOrderInfo : list_PayOrderInfo2) {
                        var employee = ydgEmployees.stream().filter(x -> x.getUserId().equals(payOrderInfo.getUserId()) && x.getMallid().equals(payOrderInfo.getMallid())).findFirst();
                        if (employee.isPresent()) {
                            var company = list_company.stream().filter(x -> x.getId() == employee.get().getCompanyId()).findFirst();
                            if (company.isPresent()) {
                                PayOrderInfo dbpayOrderInfo = payOrderInfo.CreateEntity();
                                dbpayOrderInfo.setBuildName(company.get().getBuildName());
                                dbpayOrderInfo.setBuildId(company.get().getBuildid());
                                dbpayOrderInfo.setCompany(company.get().getCnName());
                                payOrderInfoRepository.saveEntity(dbpayOrderInfo);
                            }
                        }
                    }
                    for (MonthCarInfo monthCarInfo : list_moncard2) {
                        var employee = ydgEmployees.stream().filter(x -> x.getUserId().equals(monthCarInfo.getBindUser()) && x.getMallid().equals(monthCarInfo.getMallid())).findFirst();
                        if (employee.isPresent()) {
                            var company = list_company.stream().filter(x -> x.getId() == employee.get().getCompanyId()).findFirst();
                            if (company.isPresent()) {
                                MonthCarInfo dbmonthCarInfo = monthCarInfo.CreateEntity();
                                dbmonthCarInfo.setBuildName(company.get().getBuildName());
                                dbmonthCarInfo.setBuildId(company.get().getBuildid());
                                monthCarInfoRepository.saveEntity(dbmonthCarInfo);
                            }
                        }
                    }
                    break;
            }
        });
        return true;
    }

    /**
     * 月租车辆到期提醒
     *
     * @return
     */
    public Boolean renew_remind() {
        var where = Criteria.where("PayStatus").is(PayStatusEnum.PAY_SUCCESS.getCode());
        var fdate = LocalDateTime.now().plusDays(4).toLocalDate();
        var tdate = LocalDateTime.now().plusDays(2).toLocalDate();
//        where.and("InvalidTime").gte(LocalDateTime.of(fdate, LocalTime.MIN)).lt(LocalDateTime.of(fdate, LocalTime.MAX));
        where.orOperator(
                Criteria.where("InvalidTime").gte(LocalDateTime.of(fdate, LocalTime.MIN)).lte(LocalDateTime.of(fdate, LocalTime.MAX)),
                Criteria.where("InvalidTime").gte(LocalDateTime.of(tdate, LocalTime.MIN)).lte(LocalDateTime.of(tdate, LocalTime.MAX)));
        var list = payOrderInfoRepository.query(where);
        for (var order : list) {
            var mallidreq = new BaseMallIDRequest() {{
                setMallID(order.getMallid());
            }};
            var searorderwhere = createMallIdCriteria(mallidreq);
            searorderwhere.and("PayStatus").is(PayStatusEnum.PAY_SUCCESS.getCode()).and("UserId").is(order.getUserId()).and("_id").ne(order.getId()).and("EffectTime").gte(order.getInvalidTime());
            var user_order_count = payOrderInfoRepository.count(searorderwhere);
            if (user_order_count > 0) {
                continue;
            }
            var searchwhere = createMallIdCriteria(mallidreq);
            searchwhere.and("orderId").is(order.getId());
            var count = ydgRenewRemindRecordRepository.count(searchwhere);
            if (count > 1) {
                continue;
            }
            YDGRenewRemindRecord entity = YDGRenewRemindRecord.CreateEntity(YDGRenewRemindRecord.class);
            var p = new SendMessageRequest() {{
                Module = "custombusiness";
                Event = "monthCardRemindRenew";
                MallId = order.getMallid();
                Parameters = ObjToMapUtils.objToMap(order, null);
                UserAuth = new UserAuth() {{
                    UserId = order.getUserId();
                }};
            }};
            var msgres = messageCenterClient.sendMessage(p);
            entity.setRemindCode(msgres.getCode());
            entity.setRemindMsg(msgres.getMessage());
            entity.setRemindTime(LocalDateTime.now());
            entity.setMallid(order.getMallid());
            entity.setUserId(order.getUserId());
            entity.setOrderId(order.getId());
            ydgRenewRemindRecordRepository.saveEntity(entity);
        }
        return true;
    }

    /**
     * 删除月租用户(刷数据)
     *
     * @param request
     * @return
     */
    public Boolean delUser(IdRequest request) {
        var where = createMallIdCriteria(request);
        where.and("UserId").is(request.getId());
        var listuser = monthCarUserRepository.query(where);
        for (MonthCarUser monthCarUser : listuser) {
            monthCarUserRepository.delById(monthCarUser.getId());
        }
        return true;
    }

    /**
     * 更新月租车订单、月租车辆过期时间
     *
     * @param request
     * @return
     */
    public Boolean updateInvalidTime(updateInvalidTimeRequest request) {
        var where = createMallIdCriteria(request);
        where.and("OrderNum").is(request.getOtrderNo());
        var order = payOrderInfoRepository.queryOne(where);
        if (order != null) {
            order = order.CreateEntity();
            order.setInvalidTime(request.getDateTime());
            order.setEffectTime(request.getStartTime());
            payOrderInfoRepository.saveEntity(order);

            var where2 = createMallIdCriteria(request);
            where2.and("OrderNum").is(request.getOtrderNo());
            var cars = monthCarInfoRepository.query(where2);
            for (MonthCarInfo item : cars) {
                MonthCarInfo carinfo = item.CreateEntity();
                carinfo.setInvalidTime(request.getDateTime());
                carinfo.setEffectTime(request.getStartTime());
                monthCarInfoRepository.saveEntity(carinfo);
            }
            return true;
        }
        return false;
    }

    /**
     * 月租用户同步通知(停简单回调)
     *
     * @param request
     * @return
     */
    public Boolean syncUserResult(SyncUserResultRequest request) {
        var extraInfo = request.getExtraInfo().split("\\|");
        if (extraInfo.length != 3) {
            throw new BizException(0, "参数错误");
        }
        var mallid = Long.parseLong(extraInfo[0]);
        asyncService.asyncDo(() -> {
            var postTime = DateTimeUtil.getLocalDateTimeFromStr(extraInfo[2], "yyyy-MM-dd HH:mm:ss");
            if (postTime.isBefore(LocalDateTime.now().plusHours(1)) && (Objects.equals(request.getCode(), "11") || Objects.equals(request.getCode(), "13"))) {
                thirdApi.AnyMallCard(new AnyRequest() {{
                    setMallID(mallid);
                    setMethod("tcRentSetapisetsyncUser");
                    setArgs(new ArrayList<>() {{
                        add(request.getUserinfoId());
                        add(request.getExtraInfo());
                    }});
                }});
            }
        });
        var where = createMallIdCriteria(new BaseMallIDRequest() {{
            setMallID(mallid);
        }});
        where.and("TJD_UserinfoId").is(request.getUserinfoId());
        var userinfo = monthCarUserRepository.queryOne(where);
        if (userinfo == null) {
            throw new BizException(0, "无此用户信息");
        }
        var logs = userinfo.getLogs();
        if (logs == null) {
            logs = new ArrayList<>();
        }
        userinfo = userinfo.CreateEntity();
        logs.add(new SyncUserLog() {{
            setOperatorTime(LocalDateTime.now());
            setCode(request.getCode());
            setError(request.getError());
            setSyncStatus(request.getSyncStatus());
            setExtraInfo(extraInfo[1]);
            setMsg(request.getMsg());
            setUserinfoId(request.getUserinfoId());
        }});
        userinfo.setLogs(logs);
        monthCarUserRepository.saveEntity(userinfo);
        return true;
    }

    //endregion


    /**
     * 获取用户勋章任务进度
     *
     * @param request
     * @return
     */
    public List<UserMissionListResponse> userMission(UserMissionRequest request) {
        var res = medalClient.getUserMissionList(new GetUserMissionListRequest() {{
            setMallId(request.getMallID());
            setMissionIds(request.getTaskId());
            setUserId(request.getUserId());
        }});
        if (res.getCode() == 1) {
            if (res.getData() == null || res.getData().size() == 0) {
                return null;
            }
            return res.getData();
        } else {
            throw new BizException(res.getCode(), res.getMessage());
        }

    }


    public String GetStoreCode(GetStoreCodeRequest request) {
        var shopData = mallClient.GetShopInfo(new GetShopInfoRequest(request.getMallID(), request.getShopId()));
        if (shopData.getCode() == 1) {
            var data = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("GetStoreCode");
                setArgs(new ArrayList<>() {{
                    add(shopData.getData().ShopCode);
                }});
            }});
            if (data.getCode() == 1) {
                return data.getData();
            }
            throw new BizException(data.getCode(), data.getMessage());
        } else {
            throw new BizException(shopData.getCode(), shopData.getMessage());
        }

    }


    //region 精选商户API
    public Pager<SelectShopResponse> getShopList(GetShopListRequest request) {
        return shopRepository.qrySelectShopList(request);
    }

    public Pager<SelectShopResponse> getShopPage(GetShopListRequest request) {
        var shopResponsePager = shopRepository.qrySelectShopList(request);
        List<SelectShopResponse> shopList = new ArrayList<>();
        Long totalCount = 0L;
        List<Long> shopIDs = new ArrayList<>();
        if (shopResponsePager != null && shopResponsePager.getData() != null) {
            shopList = shopResponsePager.getData();
            totalCount = shopResponsePager.getTotalCount();
            shopIDs = shopList.stream().map(SelectShopResponse::getShopID).collect(Collectors.toList());
        }
        var allShop = shopRepository.qrySelectShopPage(request, shopIDs);
        if (allShop != null && allShop.getData() != null) {
            shopList.addAll(allShop.getData());
            totalCount += allShop.getTotalCount();
        }
        return new Pager<>(request.getPageIndex(), request.getPageSize(), totalCount, shopList);

    }

    public Pager<SelectShopResponse> getShopPageV2(GetShopListRequest request) {
        var allShop = shopRepository.qrySelectShopPageV2(request);
        return allShop;

    }

    public Pager<SelectProductResponse> getProductList(GetProductListRequest request) {
        return productRepository.qrySelectProductPage(request);
    }


    //endregion
    public QueryCleanupBonusResponse QueryCleanupBonus(BaseUserIdRequest request) {
        var mallcard = getCurrUserCard(request);
        var data = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("QueryCleanupBonusV2");
            setArgs(new ArrayList<>() {{
                add(mallcard.getRefID());
            }});
        }});
        return data.getFormatData(QueryCleanupBonusResponse.class);
    }

    //region 售票活动关联报名活动
    public List<GetAllActivityInfoResponse> GetAllActivityTicket(BaseMallIDRequest request) {
        Criteria whereConfig = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        List<YDGActivityTicketConfig> configList = ticketConfigRepository.query(whereConfig);
        if (!CollectionUtils.isEmpty(configList)) {
            return ModelConverterUtil.toVos(configList, GetAllActivityInfoResponse.class);
        }
        throw new BizException(0, "未查到相关售票活动配置");
    }

    public Long GetActivityTicketConfig(IdRequest request) {
        Criteria whereConfig = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("TicketEventID").is(request.getId());
        var config = ticketConfigRepository.queryOne(whereConfig);
        if (config != null) {
            return config.getSignEventID();
        }
        throw new BizException(0, "未查到相关售票活动配置");
    }

    public Boolean BindActivityTicketIDList(BindActivityTicketIDListRequest request) {

        if (CollectionUtils.isEmpty(request.getTicketOrderIDs()) || CollectionUtils.isEmpty(request.getSignOrderIDs()) || CollectionUtils.isEmpty(request.getSignIDs())) {
            throw new BizException(0, "参数异常");
        }
        if (request.getSignOrderIDs().stream().count() != request.getSignIDs().stream().count()) {
            throw new BizException(0, "参数异常");
        }
        Criteria whereSignRecord = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserID").is(request.getUserId()).and("SignOrderID").in(request.getSignOrderIDs());
        List<YDGActivityRewardPointRecord> signRecordList = pointRecordRepository.query(whereSignRecord);

        if (!CollectionUtils.isEmpty(signRecordList)) {
            if (signRecordList.stream().count() == request.getSignOrderIDs().stream().count()) {
                throw new BizException(0, "报名订单已关联");
            }
            throw new BizException(0, "部分报名订单已关联");
        }
        List<String> signIDList = request.getSignOrderIDs();
//        if(!CollectionUtils.isEmpty(signRecordList)){
//            signIDList  = request.getSignOrderIDs().stream()
//                    .filter(s -> signRecordList.stream().noneMatch(o -> o.getSignOrderID().equals(s)))
//                    .collect(Collectors.toList());
//        }

        Criteria whereRecord = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserID").is(request.getUserId()).and("TicketOrderID").in(request.getTicketOrderIDs()).and("SignOrderID").nin(signIDList);
        List<YDGActivityRewardPointRecord> recordList = pointRecordRepository.query(whereRecord);
        if (CollectionUtils.isEmpty(recordList)) {
            throw new BizException(0, "购票订单异常，请稍后再试！");
        }
        // 创建一个栈并将列表中的元素依次压入栈中
        Stack<String> signOrderIDStack = new Stack<>();
        signOrderIDStack.addAll(signIDList);

        // 创建一个栈并将列表中的元素依次压入栈中
        Stack<String> signIDStack = new Stack<>();
        signIDStack.addAll(request.getSignIDs());


        for (YDGActivityRewardPointRecord recordInfo : recordList) {
            if (StringUtils.isEmpty(recordInfo.getSignOrderID()) && !signOrderIDStack.isEmpty() && !signIDStack.isEmpty()) {
                // 使用pop()方法获取并移除栈顶元素
                String poppedOrderElement = signOrderIDStack.pop();
                String poppedIDElement = signIDStack.pop();

                YDGActivityRewardPointRecord dbEntity = recordInfo.CreateEntity();
                dbEntity.setSignOrderID(poppedOrderElement);
                dbEntity.setSignID(poppedIDElement);
                pointRecordRepository.saveEntity(dbEntity);
            }
        }
        return true;
    }

    public Boolean CancelBindActivityTicketID(CancelBindActivityTicketRequest request) {
        Criteria whereRecord = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserID").is(request.getUserId()).and("TicketOrderID").is(request.getTicketOrderID());
        YDGActivityRewardPointRecord record = pointRecordRepository.queryOne(whereRecord);
        if (record == null) {
            throw new BizException(0, "当前订单未绑定预约报名活动！");
        }
        YDGActivityRewardPointRecord entity = record.CreateEntity();
        entity.setSignOrderID("");
        entity.setSignID("");
        pointRecordRepository.saveEntity(entity);
        return true;
    }


    public GetActivityOrderInfoResponse GetActivityOrderInfo(GetActivityTicketOrderInfoRequest request) {
        Criteria whereConfig = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).orOperator(Criteria.where("TicketEventID").is(request.getPromotionID()), Criteria.where("SignEventID").is(request.getPromotionID()));
        var config = ticketConfigRepository.queryOne(whereConfig);
        if (config == null) {
            throw new BizException(0, "未查到相关活动配置");
        }
        GetActivityOrderInfoResponse response = new GetActivityOrderInfoResponse();

        if (config.getTicketEventID().equals(request.getPromotionID())) {
            response.setType(1);
        }
        if (config.getSignEventID() != null && config.getSignEventID().equals(request.getPromotionID())) {
            response.setType(2);
            return response;
        }
        Criteria whereRecord = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("PromotionID").is(request.getPromotionID()).and("UserID").is(request.getUserId()).and("TicketOrderID").is(request.getOrderID());
        var record = pointRecordRepository.queryOne(whereRecord);
        if (record == null) {
            throw new BizException(0, "未查到相关售票订单");
        }
        response.setSignOrderID(record.getSignOrderID());
        response.setTicketOrderID(record.getTicketOrderID());
        response.setPromotionID(record.getPromotionID());
        response.setSignPromotionID(record.getSignPromotionID());
        response.setSignID(record.getSignID());
        return response;

    }

    //endregion


    //region mq 活动通知
    public Boolean activitySignNotify(MQActivityTicketNotifyRequest request) {
        asyncService.asyncDo(() -> {

            String redisKey = String.format("ActivityTicketNotify:%d_%d_%d_%d", request.MallID, request.UID, request.PromotionID, request.OrderID);
            if (!redisTemplate.getLock(redisKey, request.UID, 3000L)) {
                throw new BizException(0, "操作频繁，稍后再试");
            }

            try {
                //先查 当前活动是不是 售票活动
                Criteria whereConfig = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("TicketEventID").is(request.PromotionID);
                YDGActivityTicketConfig dbConfig = ticketConfigRepository.queryOne(whereConfig);
                if (dbConfig != null) {
                    //查询当前订单，是否记录；
                    Criteria whereRecord = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("TicketOrderID").is(String.valueOf(request.OrderID)).and("UserID").is(request.UID);
                    YDGActivityRewardPointRecord record = pointRecordRepository.queryOne(whereRecord);
                    if (record == null) {
                        //增加 购票记录
                        YDGActivityRewardPointRecord entity = YDGActivityRewardPointRecord.CreateEntity(YDGActivityRewardPointRecord.class);
                        List<OperateLog> logs = new ArrayList<>();
                        logs.add(new OperateLog(request.UID, null, LocalDateTime.now(), "购票成功登记"));
                        entity.setId(0);
                        entity.setMallid(request.MallID);
                        entity.setTicketOrderID(String.valueOf(request.OrderID));
                        entity.setUserID(request.UID);
                        entity.setPromotionID(request.PromotionID);
                        entity.setSignPromotionID(dbConfig.getSignEventID() != null ? dbConfig.getSignEventID() : 0);
                        entity.setSignedCount(1);
                        entity.setLogs(logs);
                        entity.setShopID(dbConfig.getShopID());
                        entity.setShopCode(dbConfig.getShopCode());
                        var dbRecord = pointRecordRepository.saveEntity(entity);

                        //region V3 用户中心消费积分
                        if (dbConfig.getShopID() != null && StringUtils.isNotEmpty(dbConfig.getShopCode())) {
                            //配置虚拟商户，才进行积分
                            //查订单 获取 实付金额
                            GetOrderByOrderNoRequest orderByOrderNoRequest = new GetOrderByOrderNoRequest();
                            orderByOrderNoRequest.OrderID = request.OrderID;
                            orderByOrderNoRequest.UserID = request.UID;
                            var orderInfo = promotionClient.GetOrderDetailByOrderID(orderByOrderNoRequest);

                            if (orderInfo.getCode() == 1 && orderInfo.getData() != null && orderInfo.getData().Amount != null) {
                                var payAmount = orderInfo.getData().Amount;
                                if (orderInfo.getData().BenefitAmout != null && orderInfo.getData().BenefitAmout.compareTo(new BigDecimal("0")) > 0) {
                                    payAmount = orderInfo.getData().Amount.subtract(orderInfo.getData().BenefitAmout);
                                }
                                if (payAmount.compareTo(new BigDecimal("0")) > 0) {
                                    //实付金额大于0 加积分
                                    YDGActivityRewardPointRecord dbEntity = dbRecord.CreateEntity();
//                                    dbEntity.setLogs(entity.getLogs());
                                    List<OperateLog> recordLogs = entity.getLogs();
                                    dbEntity.setBonus(payAmount.doubleValue());
                                    dbEntity.setPointStatus(0);

                                    //region 增加积分
                                    SpendConsumeRequest spendConsumeRequest = new SpendConsumeRequest();
                                    spendConsumeRequest.MallID = request.MallID;
                                    spendConsumeRequest.UserID = request.UID;
                                    spendConsumeRequest.ShopID = dbConfig.getShopID();
                                    spendConsumeRequest.ShopCode = dbConfig.getShopCode();
                                    spendConsumeRequest.PayAmount = payAmount.doubleValue();
                                    spendConsumeRequest.TradeNO = String.format("%s_%d", orderInfo.getData().OrderNo, request.OrderID);
                                    spendConsumeRequest.TradeSerialNo = String.format("%s_%d", orderInfo.getData().OrderNo, request.OrderID);
                                    spendConsumeRequest.TradeTime = orderInfo.getData().PayTime.replaceAll("/", "-");//DateTimeUtil.getLocalDateTimeFromStr(orderInfo.getData().PayTime, DateTimeUtil.yyyy_MM_ddHHmmss);
                                    spendConsumeRequest.Channel = 2;// pos // 6;// 线下CRM
                                    spendConsumeRequest.BonusChannel = 7; // 用户中心 7：alipay； 3rd 6:alipay
                                    spendConsumeRequest.TotalAmount = orderInfo.getData().Amount.doubleValue();
                                    spendConsumeRequest.IsComplate = true;
                                    if (orderInfo.getData().BenefitAmout != null) {
                                        spendConsumeRequest.PromotionAmount = orderInfo.getData().BenefitAmout.doubleValue();
                                    }

                                    dbEntity.setRefID(spendConsumeRequest.TradeNO);
                                    dbEntity.setTradeNo(spendConsumeRequest.TradeNO);

                                    ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
                                    String reduceFeeMsg = "";
                                    try {
                                        var consumeRes = clientuser.SpendConsumeV2(spendConsumeRequest);
                                        if (consumeRes.getCode() != 1) {
                                            reduceFeeStatus = ReduceFeeStatusEnum.Failed;
                                            reduceFeeMsg = consumeRes.getMessage();
                                        } else {
                                            RequestModelConsume requestModelConsume = new RequestModelConsume();

                                            SerialNumberStrong serialNumberStrong = new SerialNumberStrong();
                                            serialNumberStrong.MallID = request.MallID;
                                            serialNumberStrong.ShopID = dbConfig.getShopID();//.getShopID();
                                            serialNumberStrong.ShopCode = dbConfig.getShopCode();
                                            serialNumberStrong.TradeNo = String.format("%s_%d", orderInfo.getData().OrderNo, request.OrderID);// record.getTradeNo();
                                            requestModelConsume.SerialNumberStrong = serialNumberStrong;

                                            var consumeInfo = clientuser.GetConsumeOrderDetail(requestModelConsume);
                                            if (consumeInfo.getCode() != 1) {
                                                reduceFeeStatus = ReduceFeeStatusEnum.UnReduce;
                                                reduceFeeMsg = consumeInfo.getMessage();
                                            } else {
                                                if (consumeInfo.getData() == null || consumeInfo.getData().Amount <= 0) {
                                                    reduceFeeStatus = ReduceFeeStatusEnum.UnReduce;
                                                    reduceFeeMsg = "未查到消费记录详情";
                                                }
                                            }
                                        }
                                    } catch (Exception ex) {
                                        reduceFeeStatus = ReduceFeeStatusEnum.Timeout;
                                        reduceFeeMsg = ex.getMessage();
                                    }
                                    if (reduceFeeStatus == ReduceFeeStatusEnum.Failed) {
                                        //奖励积分异常
                                        dbEntity.setPointStatus(-1);
                                        recordLogs.add(new OperateLog(request.UID, "", LocalDateTime.now(), "奖励积分失败:".concat(reduceFeeMsg)));

                                    } else if (reduceFeeStatus == ReduceFeeStatusEnum.Timeout) {
                                        dbEntity.setPointStatus(-2);
                                        recordLogs.add(new OperateLog(request.UID, "", LocalDateTime.now(), "奖励积分超时:".concat(reduceFeeMsg)));

                                    } else if (reduceFeeStatus == ReduceFeeStatusEnum.UnReduce) {
                                        dbEntity.setPointStatus(0);
                                        recordLogs.add(new OperateLog(request.UID, "", LocalDateTime.now(), "奖励积分操作异常:".concat(reduceFeeMsg)));
                                    } else {
                                        dbEntity.setPointStatus(1);
                                        recordLogs.add(new OperateLog(request.UID, "", LocalDateTime.now(), "积分奖励成功"));
                                    }
                                    //endregion
                                    dbEntity.setLogs(recordLogs);
                                    pointRecordRepository.saveEntity(dbEntity);

                                }
                            }
                        }

                        //endregion

                        //region V2 CRM消费积分
                        //查 会员外部编号
//                        var userCard = getMallcard(new BaseUserIdRequest(request.UID, request.MallID));
//                        if(userCard != null && StringUtils.isNotEmpty(userCard.getRefID())){
//                            //查订单 获取 实付金额
//                            GetOrderByOrderNoRequest orderByOrderNoRequest = new GetOrderByOrderNoRequest();
//                            orderByOrderNoRequest.OrderID = request.OrderID;
//                            orderByOrderNoRequest.UserID = request.UID;
//                            var orderInfo = promotionClient.GetOrderDetailByOrderID(orderByOrderNoRequest);
//                            if(orderInfo.getCode() == 1 && orderInfo.getData() != null && orderInfo.getData().Amount != null){
//                                var payAmount = orderInfo.getData().Amount;
//                                if(orderInfo.getData().BenefitAmout != null && orderInfo.getData().BenefitAmout.compareTo(new BigDecimal("0")) > 0){
//                                    payAmount = orderInfo.getData().Amount.subtract(orderInfo.getData().BenefitAmout);
//                                }
//                                if(payAmount.compareTo(new BigDecimal("0")) > 0){
//                                    //实付金额大于0 加积分
//                                    YDGActivityRewardPointRecord dbEntity = dbRecord.CreateEntity();
//                                    dbEntity.setLogs(entity.getLogs());
//                                    dbEntity.setBonus(payAmount.doubleValue());
//                                    dbEntity.setPointStatus(0);
//
//                                    //region 增加积分
//                                    var qrBonusRequest = new QrCodeBonusParam();
//                                    qrBonusRequest.MallID = request.MallID;
//                                    qrBonusRequest.ShopCode = dbConfig.getShopCode();
//                                    qrBonusRequest.Amount = payAmount.doubleValue();
//                                    qrBonusRequest.TotalAmount = orderInfo.getData().Amount.doubleValue();
//                                    qrBonusRequest.TranslateTime = DateTimeUtil.getLocalDateTimeFromStr(orderInfo.getData().PayTime, DateTimeUtil.yyyy_MM_ddHHmmss);
//                                    qrBonusRequest.Query = userCard.getRefID();
//                                    qrBonusRequest.QueryType = 1;
//                                    var queryModel = new QueryMode();
//                                    queryModel.setCardNo(userCard.getRefID());
//                                    qrBonusRequest.QueryMode = queryModel;
//                                    qrBonusRequest.Type = 5;
//                                    qrBonusRequest.CardNo = userCard.getRefID();
//                                    qrBonusRequest.SerialNo = String.format("%d_%s", request.OrderID, orderInfo.getData().OrderNo);
//
//                                    dbEntity.setRefID(qrBonusRequest.SerialNo);
//
//                                    ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
//                                    String reduceFeeMsg = "";
//                                    try {
//                                        var res = thirdApi.QRCodeBonus(qrBonusRequest);
//                                        if(res.getCode() != 1){
//                                            reduceFeeStatus = ReduceFeeStatusEnum.Failed;
//                                            reduceFeeMsg = res.getMessage();
//                                        }
//                                    } catch (Exception ex) {
//                                        reduceFeeStatus = ReduceFeeStatusEnum.Timeout;
//                                        reduceFeeMsg = ex.getMessage();
//                                    }
//                                    if (reduceFeeStatus == ReduceFeeStatusEnum.Failed) {
//                                        //奖励积分异常
//                                        dbEntity.setPointStatus(-1);
//                                        dbEntity.getLogs().add(new OperateLog(request.UID, "" , LocalDateTime.now(), "奖励积分失败:".concat(reduceFeeMsg)));
//
//                                    } else if (reduceFeeStatus == ReduceFeeStatusEnum.Timeout) {
//                                        dbEntity.setPointStatus(-2);
//                                        dbEntity.getLogs().add(new OperateLog(request.UID, "" , LocalDateTime.now(), "奖励积分超时:".concat(reduceFeeMsg)));
//
//                                    }else{
//                                        dbEntity.setPointStatus(1);
//                                        dbEntity.getLogs().add(new OperateLog(request.UID, "" , LocalDateTime.now(), "积分奖励成功"));
//                                    }
//                                    //endregion
//                                    pointRecordRepository.saveEntity(dbEntity);
//
//                                }
//                            }
//
//
//                        }
                        //endregion

                        //region V1 用户中心 增减积分

//                        if(dbConfig.getBonus() != null && dbConfig.getBonus() > 0){
//                            //加积分
//                            YDGActivityRewardPointRecord dbEntity = dbRecord.CreateEntity();
//                            dbEntity.setLogs(entity.getLogs());
//                            dbEntity.setBonus(dbConfig.getBonus());
//                            dbEntity.setPointStatus(0);
//
//                            //region 增加积分
//                            ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
//                            String reduceFeeMsg = "";
//                            BonusPostRequest bonusPost = new BonusPostRequest();
//                            bonusPost.setBonus(dbConfig.getBonus());
//                            bonusPost.setBonusAction(2000);
//                            bonusPost.setBonusTime(LocalDateTime.now());
//                            bonusPost.setCreatorID(request.UID);
//                            bonusPost.setCreator("");
//                            bonusPost.setMallID(request.MallID);
//                            bonusPost.setShopCode(dbConfig.getShopCode());
//                            bonusPost.setReason("购票消费积分-".concat(String.valueOf(request.PromotionID)).concat("-").concat(String.valueOf(request.OrderID)));
//                            bonusPost.setUserID(request.UID);
//                            bonusPost.setCost(0);
//                            bonusPost.setPwd("");
//                            bonusPost.setRefID(request.MallID + "_" + request.UID + "_" + request.PromotionID + "_" + request.OrderID);
//                            dbEntity.setRefID(bonusPost.getRefID());
//
//                            try {
//                                var bonusResult = clientuser.ModifyVipBonus(bonusPost);
//                                if (bonusResult.getCode() != 1) {
//                                    reduceFeeStatus = ReduceFeeStatusEnum.Failed;
//                                    reduceFeeMsg = bonusResult.getMessage();
//                                }
//                            } catch (Exception ex) {
//                                reduceFeeStatus = ReduceFeeStatusEnum.Timeout;
//                                reduceFeeMsg = ex.getMessage();
//                            }
//                            if (reduceFeeStatus == ReduceFeeStatusEnum.Failed) {
//                                //奖励积分异常
//                                dbEntity.setPointStatus(-1);
//                                dbEntity.getLogs().add(new OperateLog(request.UID, "" , LocalDateTime.now(), "积分扣减失败:".concat(reduceFeeMsg)));
//
//                            } else if (reduceFeeStatus == ReduceFeeStatusEnum.Timeout) {
//                                dbEntity.setPointStatus(-2);
//                                dbEntity.getLogs().add(new OperateLog(request.UID, "" , LocalDateTime.now(), "积分扣减超时:".concat(reduceFeeMsg)));
//
//                            }else{
//                                dbEntity.setPointStatus(1);
//                                dbEntity.getLogs().add(new OperateLog(request.UID, "" , LocalDateTime.now(), "积分奖励成功"));
//                            }
//                            //endregion
//                            pointRecordRepository.saveEntity(dbEntity);
//                        }
                        //endregion


                    }
                }

            } finally {
                redisTemplate.remove(redisKey);
            }

        });

        return true;
    }

    public Boolean activityCancelNotify(MQActivityTicketRefundNotifyRequest request) {
        asyncService.asyncDo(() -> {

            String redisKey = String.format("ActivityTicketRefundNotify:%d_%d_%d_%d", request.MallID, request.UserID, request.ActID, request.OrderID);
            if (!redisTemplate.getLock(redisKey, request.UserID, 3000L)) {
                throw new BizException(0, "操作频繁，稍后再试");
            }

            try {
                //先查 当前活动是不是 售票活动 or 报名活动

                Criteria whereConfig = Criteria.where(DBConsts.MAll_ID).is(request.MallID).orOperator(Criteria.where("TicketEventID").is(request.ActID), Criteria.where("SignEventID").is(request.ActID));
                YDGActivityTicketConfig dbConfig = ticketConfigRepository.queryOne(whereConfig);
                if (dbConfig != null) {

                    //查询当前订单，是否记录；
                    Criteria whereRecord = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("UserID").is(request.UserID)
                            .orOperator(Criteria.where("TicketOrderID").is(String.valueOf(request.OrderID)), Criteria.where("SignOrderID").is(String.valueOf(request.OrderID)));//and("TicketOrderID").is(String.valueOf(request.OrderID))
                    YDGActivityRewardPointRecord record = pointRecordRepository.queryOne(whereRecord);

                    if (record != null) {

                        //已绑定 报名订单
                        if (StringUtils.isNotEmpty(record.getSignOrderID())) {

                            //退订单
                            YDGActivityRewardPointRecord refundEntity = record.CreateEntity();
                            List<OperateLog> refundLogs = record.getLogs();
//                            refundEntity.setLogs(record.getLogs());

                            if (record.getSignOrderID().equals(String.valueOf(request.OrderID))) {
                                //报名订单 退订通知
                                refundLogs.add(new OperateLog(request.UserID, "", LocalDateTime.now(), "报名订单取消：".concat(record.getSignOrderID())));

                            } else {
                                //同步退订 报名订单
                                try {
                                    long orderID = Long.parseLong(record.getSignOrderID());

                                    ActivityRefundOrderRequest refundOrderRequest = new ActivityRefundOrderRequest();
                                    refundOrderRequest.OrderID = orderID;
                                    refundOrderRequest.MallID = record.getMallid();
                                    refundOrderRequest.UserID = record.getUserID();
                                    var refundOrder = promotionClient.ActivityRefundOrder(refundOrderRequest);
                                    if (refundOrder.getCode() == 1) {
                                        refundLogs.add(new OperateLog(request.UserID, "", LocalDateTime.now(), "售票订单退订同时取消报名订单：".concat(record.getSignOrderID())));
                                    }

                                } catch (NumberFormatException e) {
                                    refundLogs.add(new OperateLog(request.UserID, "", LocalDateTime.now(), "售票订单退订取消报名订单异常：".concat(e.getMessage())));
                                }
                            }

                            refundEntity.setLogs(refundLogs);
                            refundEntity.setSignOrderID("");
                            refundEntity.setSignID("");
                            pointRecordRepository.saveEntity(refundEntity);

                        }

                        if (record.getTicketOrderID().equals(String.valueOf(request.OrderID))) {
                            //售票订单 退订通知

                            if (record.getBonus() != null && record.getBonus() > 0 && record.getPointStatus() != null && (record.getPointStatus() == 0 || record.getPointStatus() == 1 || record.getPointStatus() == -3)) {
                                //有积分奖励，退积分
                                YDGActivityRewardPointRecord dbEntity = record.CreateEntity();
                                List<OperateLog> recordLogs = record.getLogs();
//                                dbEntity.setLogs(record.getLogs());

                                //region 回滚积分
                                try {
                                    //region V3 用户中心消费积分
                                    ReturnConsumeForOpenRequest returnRequest = new ReturnConsumeForOpenRequest();
                                    returnRequest.UID = record.getUserID();
                                    returnRequest.ReturnAmount = record.getBonus();
                                    returnRequest.ReturnDateTime = DateTimeUtil.getLocalDateTimeFromStr(request.RefundTime, "");
                                    returnRequest.Channel = 3;//支付宝口碑

                                    SerialNumberStrong serialNumberStrong = new SerialNumberStrong();
                                    serialNumberStrong.MallID = record.getMallid();
                                    serialNumberStrong.ShopID = record.getShopID();
                                    serialNumberStrong.ShopCode = record.getShopCode();
                                    serialNumberStrong.TradeNo = record.getTradeNo();
                                    returnRequest.SerialNumberStrong = serialNumberStrong;

                                    var refundRes = clientuser.ReturnConsumeForOpen(returnRequest);

                                    if (refundRes.getCode() == 1) {
                                        dbEntity.setPointStatus(2);
                                        dbEntity.setReturnTime(DateTimeUtil.getLocalDateTimeFromStr(request.RefundTime.replace("T", " ").replace("+08:00", ""), ""));
                                        recordLogs.add(new OperateLog(request.UserID, "", LocalDateTime.now(), "回滚积分成功"));
                                    } else {
                                        dbEntity.setPointStatus(-3);
                                        recordLogs.add(new OperateLog(request.UserID, "", LocalDateTime.now(), "回滚积分失败".concat(refundRes.getMessage())));
                                    }
                                    //endregion

                                    //region V2 CRM消费积分
                                    //查 会员外部编号
//                                    var userCard = getMallcard(new BaseUserIdRequest(request.UserID, request.MallID));
//                                    if(userCard != null && StringUtils.isNotEmpty(userCard.getRefID())){
//                                        //查订单 获取 实付金额
//                                        GetOrderByOrderNoRequest orderByOrderNoRequest = new GetOrderByOrderNoRequest();
//                                        orderByOrderNoRequest.OrderID = request.OrderID;
//                                        orderByOrderNoRequest.UserID = request.UserID;
//                                        var orderInfo = promotionClient.GetOrderDetailByOrderID(orderByOrderNoRequest);
//                                        if(orderInfo.getCode() == 1 && orderInfo.getData() != null){
//
//                                            ReturnConsumeParam returnConsumeParam = new ReturnConsumeParam();
//                                            returnConsumeParam.MallID = request.MallID;
//                                            var queryModel = new QueryMode();
//                                            queryModel.setCardNo(userCard.getRefID());
//                                            returnConsumeParam.QueryMode = queryModel;
//                                            returnConsumeParam.ShopCode = dbConfig.getShopCode();
//                                            returnConsumeParam.Amount = record.getBonus();
//                                            returnConsumeParam.TranslateTime = DateTimeUtil.getLocalDateTimeFromStr(orderInfo.getData().PayTime, DateTimeUtil.yyyy_MM_ddHHmmss);
//                                            returnConsumeParam.ReturnAmount = record.getBonus();
//                                            returnConsumeParam.SerialNo = record.getRefID();
//
//                                            var res = thirdApi.ReturnConsume(returnConsumeParam);
//                                            if(res.getCode() == 1){
//                                                dbEntity.setPointStatus(2);
//                                                dbEntity.setReturnTime(DateTimeUtil.getLocalDateTimeFromStr(request.RefundTime.replace("T", " ").replace("+08:00", ""), ""));
//                                                dbEntity.getLogs().add(new OperateLog(request.UserID, "" , LocalDateTime.now(), "回滚积分成功"));
//                                            }else{
//                                                dbEntity.setPointStatus(-3);
//                                                dbEntity.getLogs().add(new OperateLog(request.UserID, "" , LocalDateTime.now(), "回滚积分失败".concat(res.getMessage())));
//                                            }
//                                        }
//                                    }

                                    //endregion


                                    //region V1 用户中心积分增减
//                            //走 积分变更 退积分 -----》V1
//                            ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest=new ModifyVipBonusRevokeRequest();
//                            modifyVipBonusRevokeRequest.setMallID(record.getMallid());
//                            modifyVipBonusRevokeRequest.setUserID(record.getUserID());
//                            modifyVipBonusRevokeRequest.setBonusAction(2000);
//                            modifyVipBonusRevokeRequest.setBonus(-record.getBonus());
//                            modifyVipBonusRevokeRequest.setRollBackRefID(record.getRefID()+"_Revoke");
//                            modifyVipBonusRevokeRequest.setRefID(record.getRefID());
//
//                            var revokeResult= clientuser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
//
//                            if(revokeResult.getCode() == 1){
//                                dbEntity.setPointStatus(2);
//                                dbEntity.setReturnTime(DateTimeUtil.getLocalDateTimeFromStr(request.RefundTime.replace("T", " ").replace("+08:00", ""), ""));
//                                dbEntity.getLogs().add(new OperateLog(request.UserID, "" , LocalDateTime.now(), "回滚积分成功"));
//                            }else{
//                                dbEntity.setPointStatus(-3);
//                                dbEntity.getLogs().add(new OperateLog(request.UserID, "" , LocalDateTime.now(), "回滚积分失败"));
//                            }
                                    //endregion


                                } catch (Exception ex) {
                                    dbEntity.setPointStatus(-3);
                                    recordLogs.add(new OperateLog(request.UserID, "", LocalDateTime.now(), "回滚积分失败:".concat(ex.getMessage())));
                                }

                                //endregion
                                dbEntity.setLogs(recordLogs);
                                pointRecordRepository.saveEntity(dbEntity);
                            }

                        }


                    }
                }

            } finally {
                redisTemplate.remove(redisKey);
            }

        });

        return true;
    }
    //endregion


    //region 绿意值

    /**
     * 初始化绿意值记录
     *
     * @param mallcard 会员信息(getCurrUserCard)
     * @param taskId   任务id
     * @param taskName 任务名称
     * @param taskType 任务类型 1:写字楼认证 2:助力分享 3:绿色步数 4:绿色消费 5:打卡任务 6:报名活动 -1:兑换积分扣除 -2：兑换礼品扣除 -3：退货退积分扣除 -4：退活动订单扣除 7:兑换礼品回滚 8:每日5个任务奖励
     * @param status   发放状态 0:待领取 1：已领取 2:已过期
     * @return
     */
    private GreenValueRecord create_GreenValueRecord(GetMallCardResponse mallcard, Long taskId, String taskName, Integer taskType, Integer status) {
        var config = GreenValueGlobalConfigRepository.queryOne(createMallIdCriteria(new BaseMallIDRequest() {{
            setMallID(mallcard.getMallID());
        }}));
        if (config == null) {
            throw new BizException(0, "全局配置错误");
        }
        var record = GreenValueRecord.CreateEntity(GreenValueRecord.class);
        var user = getDbUserGreenValue(new BaseUserIdRequest() {{
            setUserId(mallcard.getUID());
            setMallID(mallcard.getMallID());
        }}, true);
        var now = LocalDateTime.now();
        record.setMallid(mallcard.getMallID());
        record.setUserId(mallcard.getUID());
        record.setUserName(user.getUserName());
        record.setCardNo(mallcard.getCardNo());
        record.setMobile(mallcard.getMobile());
        record.setCardTypeID(mallcard.getCardTypeID());
        record.setCardLevel(mallcard.getCardLevel());
        record.setCardTitle(mallcard.getCardTitle());
        record.setRecordTime(now);
        record.setStatus(status);
        record.setExpireTime(now.plusDays(config.getDaysLapsed()));
        if (status == 1) {
            record.setCollectionTime(now);
        }
        record.setTaskId(taskId);
        record.setTaskName(taskName);
        record.setTaskType(taskType);
        return record;
    }


    /**
     * @param task     任务信息
     * @param mallcard 会员信息
     * @param status   完成状态 0：未开始 1：进行中 2：已完成
     */
    private Integer CompletionTask(GreenValueTask task, GetMallCardResponse mallcard, Integer status) {
        try {
            var now = LocalDateTime.now();
            var basemallid = new BaseMallIDRequest() {{
                setMallID(task.getMallid());
            }};
            var greenValueRecords = GreenValueRecordRepository.query(Criteria.where("UserId").is(mallcard.getUID()).and("TaskId").is(task.getId()).and("Value").gt(0));
            var dbuserTaskRecord = UserTaskRecordRepository.queryOne(createMallIdCriteria(basemallid).and("UserId").is(mallcard.getUID()).and("TaskId").is(task.getId()));

            if (status > 0) {
                switch (task.getTaskType()) {
                    case 1://写字楼认证
//                        greenValueRecords = GreenValueRecordRepository.query(Criteria.where("UserId").is(mallcard.getUID()).and("TaskType").is(1));
//                        if (greenValueRecords.isEmpty()) {
//                            logger.info(String.format("任务id：%d,用户ID：%d,未找到绿意值明细",task.getId(), mallcard.getUID()));
//                            return -1;
//                        }
                        dbuserTaskRecord = UserTaskRecordRepository.queryOne(createMallIdCriteria(basemallid).and("UserId").is(mallcard.getUID()).and("TaskType").is(1));
                        if (dbuserTaskRecord != null && dbuserTaskRecord.getStatus() == 2) {
                            logger.info(String.format("任务id：%d,用户ID：%d,存在已完成的任务", task.getId(), mallcard.getUID()));
                            return -1;
                        }
                        break;
                    case 2://助力分享
                        if (greenValueRecords.stream().filter(x -> x.getShareTaskReward().getType().equals(1)).count() < task.getShareTask().getShareLimit()) {
                            status = 1;
                        } else {
                            status = 2;
                        }
                        break;
                    case 3://绿色步数
                    case 4: //绿色消费
                        dbuserTaskRecord = UserTaskRecordRepository.queryOne(
                                createMallIdCriteria(basemallid).and("UserId").is(mallcard.getUID()).and("TaskId").is(task.getId()).and("Status").is(0));
                        break;
                    case 5: // 打卡任务
                        if (task.getClockTask().getCheckType() == 1) {
                            //1：扫任意码完成任务，其他码继续发放码的奖励
                            status = 2;
                        }
                        if ((task.getClockTask().getCheckType() == 2 || task.getClockTask().getCheckType() == 3) && task.getClockTask().getCheckpoints().size() == greenValueRecords.size()) {
                            //2：无顺序全部完成扫码完成任务
                            //3：按顺序扫码完成
                            status = 2;
                        }
                        break;
                    case 6: // 活动报名

                        break;
                    case 100: // 浏览任务

                        break;
                }
            }
            UserTaskRecord userTaskRecord = UserTaskRecord.CreateEntity(UserTaskRecord.class);
            if (dbuserTaskRecord != null) {
                if (dbuserTaskRecord.getStatus().equals(status)) {
                    return 1;
                }
                userTaskRecord = dbuserTaskRecord.CreateEntity();
            }
            userTaskRecord.setTaskId(task.getId());
            userTaskRecord.setTaskName(task.getName());
            userTaskRecord.setUserId(mallcard.getUID());
            userTaskRecord.setCardNo(mallcard.getCardNo());
            userTaskRecord.setMobile(mallcard.getMobile());
            userTaskRecord.setMallid(mallcard.getMallID());
            userTaskRecord.setTaskType(task.getTaskType());
            userTaskRecord.setStatus(status);
            var globalConfig = GreenValueGlobalConfigRepository.queryOne(createMallIdCriteria(basemallid));
            if (status == 2) {
                userTaskRecord.setCompletionTime(now);
                var userMedals = medalClient.getUserMedalListByUserID(new UserMedalRequest(task.getMallid(), mallcard.getUID()));
                if (userMedals.getCode() == 1 && userMedals.getData().stream().noneMatch(x -> x.getMedalID() == globalConfig.getMedalId())) {
                    medalClient.grantMedalByMobileForOpen(new grantMedalByMobileForOpenRequest() {{
                        setMallID(task.getMallid());
                        setMobile(mallcard.getMobile());
                        setMedalID(globalConfig.getMedalId());
                    }});
                }
            }
            UserTaskRecordRepository.saveEntity(userTaskRecord);
            logger.info(String.format("任务id：%d,用户ID：%d,任务完成情况保存成功", task.getId(), mallcard.getUID()));
            taskFdraw(basemallid, now, mallcard, globalConfig);
            return 0;
        } catch (Exception exception) {
            logger.warn("发生异常", exception);
            throw exception;
        }
    }

    private void taskFdraw(BaseMallIDRequest basemallid, LocalDateTime now, GetMallCardResponse mallcard, GreenValueGlobalConfig globalConfig) {
        asyncService.asyncDo(() -> {
            try {
                long millis = (long) (new Random().nextDouble() * (3000L - 1000L)) + 1000L;
                Thread.sleep(millis);
            } catch (InterruptedException e) {
                throw new RuntimeException(e);
            }
            var tasks = GreenValueTaskRepository.query(createMallIdCriteria(basemallid).and("TaskType").in(new ArrayList<>() {{
                add(2);
                add(5);
                add(6);
            }}).and("BizStatus").is(1).and("Begin").lt(now).and("End").gt(now));
            var where = createMallIdCriteria(basemallid).and("UserId").is(mallcard.getUID()).and("Status").is(2);
            where.orOperator(
                    Criteria.where("CompletionTime").gt(LocalDateTime.of(now.toLocalDate(), LocalTime.MIN)).lt(LocalDateTime.of(now.toLocalDate(), LocalTime.MAX)),
                    Criteria.where("TaskType").is(1),
                    Criteria.where("TaskId").in(tasks.stream().map(BusinessLongEntity::getId).collect(Collectors.toList()))
            );
            var count = UserTaskRecordRepository.count(where);
            if (count >= 5) {
                if (GreenValueRecordRepository.count(createMallIdCriteria(basemallid).and("TaskType").is(8).and("UserId").is(mallcard.getUID()).and("RecordTime").gt(LocalDateTime.of(now.toLocalDate(), LocalTime.MIN)).lt(LocalDateTime.of(now.toLocalDate(), LocalTime.MAX))) == 0) {
                    var greenValueRecord = create_GreenValueRecord(mallcard, null, null, 8, 1);
                    greenValueRecord.setValue(globalConfig.getTaskFDayGreenValue());
                    greenValueRecord = GreenValueRecordRepository.saveEntity(greenValueRecord);
                    draw(greenValueRecord);
                }

            }

        });
    }

    /**
     * @param mallid   mallid
     * @param taskId   任务id
     * @param taskType 1:写字楼认证 2:助力分享 3:绿色步数 4:绿色消费 5:打卡任务 6:报名活动
     * @return
     */
    private GreenValueTask getTask(Long mallid, Long taskId, Integer taskType) {
        var task = getTask(mallid, taskId);
        if (!task.getTaskType().equals(taskType)) {
            throw new BizException(0, "任务信息错误");
        }
        return task;
    }

    /**
     * @param mallid mallid
     * @param taskId 任务id
     * @return
     */
    private GreenValueTask getTask(Long mallid, Long taskId) {
        var now = LocalDateTime.now();
        var task = GreenValueTaskRepository.queryOne(createMallIdCriteria(new BaseMallIDRequest() {{
            setMallID(mallid);
        }}).and("BizStatus").is(1).and("_id").is(taskId));
        if (task == null) {
            throw new BizException(0, "任务未启用");
        }
        if (!(task.getBegin().isBefore(now) && task.getEnd().isAfter(now))) {
            throw new BizException(0, "当前活动未开始或已结束");
        }
        return task;
    }

    private UserGreenValue getDbUserGreenValue(BaseUserIdRequest request, boolean add) {
        var dbuserGreenValue = UserGreenValueRepository.queryOne(createMallIdCriteria(request).and("UserId").is(request.getUserId()));
        if (dbuserGreenValue == null) {
            var user = getCurrUser(new BaseUserIdRequest(request.getUserId(), request.getMallID()));
            var mallcard = getCurrUserCard(new BaseUserIdRequest(request.getUserId(), request.getMallID()));
            if (add) {
                UserGreenValue userGreenValue = UserGreenValue.CreateEntity(UserGreenValue.class);
                userGreenValue.setUserId(request.getUserId());
                userGreenValue.setMallid(request.getMallID());
                userGreenValue.setValue(0L);
                userGreenValue.setMonthCumulativelyValue(0L);
                userGreenValue.setCumulativelyValue(0L);
                userGreenValue.setAvatar(user.getAvatar());
                userGreenValue.setUserName(user.getNickName());
                userGreenValue.setMobile(mallcard.getMobile());
                userGreenValue.setCardNo(mallcard.getCardNo());
                dbuserGreenValue = UserGreenValueRepository.saveEntity(userGreenValue);
            } else {
                dbuserGreenValue = new UserGreenValue() {{
                    setUserId(request.getUserId());
                    setMallid(request.getMallID());
                    setValue(0L);
                    setMonthCumulativelyValue(0L);
                    setCumulativelyValue(0L);
                    setAvatar(user.getAvatar());
                    setUserName(user.getNickName());
                    setMobile(mallcard.getMobile());
                    setCardNo(mallcard.getCardNo());
                }};
            }

        }
        return dbuserGreenValue;
    }


    /**
     * 发放绿意值
     *
     * @param greenValueRecord
     * @return
     */
    private Boolean draw(GreenValueRecord greenValueRecord) {
        String key = String.format("GreenValueRecord:ID_%d", greenValueRecord.getUserId());
        if (redisUtils.getLock(key, 1, 1000L)) {
            try {
                UserGreenValue dbuserGreenValue = getDbUserGreenValue(new BaseUserIdRequest(greenValueRecord.getUserId(), greenValueRecord.getMallid()), true);
                UserGreenValue userGreenValue = dbuserGreenValue.CreateEntity();
                userGreenValue.setValue(dbuserGreenValue.getValue() + greenValueRecord.getValue());
                if (greenValueRecord.getValue() > 0) {
                    userGreenValue.setCumulativelyValue(dbuserGreenValue.getCumulativelyValue() + greenValueRecord.getValue());
                    userGreenValue.setMonthCumulativelyValue(dbuserGreenValue.getMonthCumulativelyValue() + greenValueRecord.getValue());
                    String month = DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), "YYYYMM");
                    MonthUserGreenValue dbMonthUserGreenValue = MonthUserGreenValueRepository.queryOne(Criteria.where("MallID").is(greenValueRecord.getMallid()).and("Userid").is(greenValueRecord.getUserId()).and("Month").is(month));
                    if (dbMonthUserGreenValue == null) {
                        dbMonthUserGreenValue = MonthUserGreenValue.CreateEntity(MonthUserGreenValue.class);
                        dbMonthUserGreenValue.setMonthCumulativelyValue(0L);
                        dbMonthUserGreenValue.setMonth(month);
                        dbMonthUserGreenValue.setUserid(greenValueRecord.getUserId());
                        dbMonthUserGreenValue.setMallid(greenValueRecord.getMallid());
                        dbMonthUserGreenValue.setAvatar(dbuserGreenValue.getAvatar());
                        dbMonthUserGreenValue.setUserName(dbuserGreenValue.getUserName());
                    }
                    dbMonthUserGreenValue.setMonthCumulativelyValue(dbMonthUserGreenValue.getMonthCumulativelyValue() + greenValueRecord.getValue());
                    MonthUserGreenValueRepository.saveEntity(dbMonthUserGreenValue);
                }
                greenValueRecord.setUserCurrGreenValue(userGreenValue.getValue());
                if (greenValueRecord.getStatus() == null || greenValueRecord.getStatus() == 0) {
                    GreenValueRecord dbgreenValueRecord = greenValueRecord.CreateEntity();
                    dbgreenValueRecord.setUserCurrGreenValue(userGreenValue.getValue());
                    dbgreenValueRecord.setStatus(1);
                    dbgreenValueRecord.setCollectionTime(LocalDateTime.now());
                    GreenValueRecordRepository.saveEntity(dbgreenValueRecord);
                }
                UserGreenValueRepository.saveEntity(userGreenValue);
            } finally {
                redisUtils.releaseLock(key);
            }
            return true;
        }
        return false;
    }

    private TaskResponse initTaskResponse(TaskResponse taskResponse, List<GreenValueRecord> userGreenValueRecords) {
        var taskuserGreenValueRecords = userGreenValueRecords.stream().filter(x -> x.getTaskId().equals(taskResponse.getId())).collect(Collectors.toList());
        var now = LocalDateTime.now();
        taskResponse.getTask().setWaitGreenValue(taskuserGreenValueRecords.stream().filter(x -> x.getStatus() == 0).mapToLong(GreenValueRecord::getValue).sum());
        switch (taskResponse.getTaskType()) {
            case 1://写字楼认证
                com.jd.mallcoo.custom.contract.dto.yidigang.greentask.OfficeSpaceTask.OfficeSpaceReward officeSpaceReward = new com.jd.mallcoo.custom.contract.dto.yidigang.greentask.OfficeSpaceTask.OfficeSpaceReward() {{
                    setRecipient(taskuserGreenValueRecords.stream().filter(x -> x.getStatus() == 1).mapToLong(GreenValueRecord::getValue).sum());
                }};
                taskResponse.getOfficeSpaceTask().setReward(officeSpaceReward);
                if (!taskuserGreenValueRecords.isEmpty()) {
                    taskResponse.getOfficeSpaceTask().setStatus(2);
                }
                if (taskResponse.getBegin().isBefore(now) && taskResponse.getEnd().isAfter(now)) {
                    taskResponse.getOfficeSpaceTask().setOtherGreenValue(null);
                } else {
                    taskResponse.getOfficeSpaceTask().setGreenValue(Long.valueOf(taskResponse.getOfficeSpaceTask().getOtherGreenValue()));
                    taskResponse.getOfficeSpaceTask().setOtherGreenValue(null);
                }
                break;
            case 2://助力分享
                com.jd.mallcoo.custom.contract.dto.yidigang.greentask.ShareTask.ShareTaskReward shareTaskReward = new com.jd.mallcoo.custom.contract.dto.yidigang.greentask.ShareTask.ShareTaskReward() {{
                    setRecipient(taskuserGreenValueRecords.stream().filter(x -> x.getStatus() == 1).mapToLong(GreenValueRecord::getValue).sum());
                    setDone((int) taskuserGreenValueRecords.stream().filter(x -> x.getShareTaskReward() != null && x.getShareTaskReward().getType() == 1).count());
                    setToDayGreenValue(taskuserGreenValueRecords.stream().filter(x -> x.getCollectionTime() != null && x.getCollectionTime().isAfter(LocalDateTime.of(now.toLocalDate(), LocalTime.MIN)) && x.getCollectionTime().isBefore(LocalDateTime.of(now.toLocalDate(), LocalTime.MAX))).mapToLong(GreenValueRecord::getValue).sum());
                }};
                taskResponse.getShareTask().setReward(shareTaskReward);
                break;
            case 3://绿色步数
                com.jd.mallcoo.custom.contract.dto.yidigang.greentask.StepTask.StepTaskReward stepTaskReward = new com.jd.mallcoo.custom.contract.dto.yidigang.greentask.StepTask.StepTaskReward() {{
                    setRecipient(taskuserGreenValueRecords.stream().filter(x -> x.getStatus() == 1 && x.getRecordTime().isAfter(LocalDateTime.of(now.toLocalDate(), LocalTime.MIN)) && x.getRecordTime().isBefore(LocalDateTime.of(now.toLocalDate(), LocalTime.MAX))).mapToLong(GreenValueRecord::getValue).sum());
                }};
                taskResponse.getStepTask().setReward(stepTaskReward);
                break;
            case 4: //绿色消费
                com.jd.mallcoo.custom.contract.dto.yidigang.greentask.ConsumerTask.ConsumerTaskReward consumerTaskReward = new com.jd.mallcoo.custom.contract.dto.yidigang.greentask.ConsumerTask.ConsumerTaskReward() {{
                    setRecipient(taskuserGreenValueRecords.stream().filter(x -> x.getStatus() == 1 && x.getRecordTime().isAfter(LocalDateTime.of(now.toLocalDate(), LocalTime.MIN)) && x.getRecordTime().isBefore(LocalDateTime.of(now.toLocalDate(), LocalTime.MAX))).mapToLong(GreenValueRecord::getValue).sum());
                }};
                taskResponse.getConsumerTask().setReward(consumerTaskReward);
                break;
            case 5: // 打卡任务
                com.jd.mallcoo.custom.contract.dto.yidigang.greentask.ClockTask.ClockTaskReward clockTaskReward = new com.jd.mallcoo.custom.contract.dto.yidigang.greentask.ClockTask.ClockTaskReward() {{
                    setRecipient(taskuserGreenValueRecords.stream().filter(x -> x.getStatus() == 1).mapToLong(GreenValueRecord::getValue).sum());
                }};
                taskResponse.getClockTask().setReward(clockTaskReward);
                var pointSum = taskResponse.getClockTask().getCheckpoints().stream().mapToLong(com.jd.mallcoo.custom.contract.dto.yidigang.greentask.Checkpoint::getGreenValue).sum();
                taskResponse.getClockTask().setGreenValue(taskResponse.getClockTask().getGreenValue() + pointSum);
                break;
            case 6: // 活动报名
                com.jd.mallcoo.custom.contract.dto.yidigang.greentask.ActivityTask.ActivityTaskReward activityTaskReward = new com.jd.mallcoo.custom.contract.dto.yidigang.greentask.ActivityTask.ActivityTaskReward() {{
                    setRecipient(taskuserGreenValueRecords.stream().filter(x -> x.getStatus() == 1).mapToLong(GreenValueRecord::getValue).sum());
                }};
                taskResponse.getActivityTask().setReward(activityTaskReward);
                break;
            case 100:
                if(taskResponse.getTask().getWaitGreenValue()<=0){
                    com.jd.mallcoo.custom.contract.dto.yidigang.greentask.VisitTask.VisitTaskReward visitTaskReward
                            = new com.jd.mallcoo.custom.contract.dto.yidigang.greentask.VisitTask.VisitTaskReward() {{
                        setRecipient(taskuserGreenValueRecords.stream().filter(x -> x.getStatus() == 1&& x.getRecordTime().isAfter(LocalDateTime.of(now.toLocalDate(), LocalTime.MIN)) && x.getRecordTime().isBefore(LocalDateTime.of(now.toLocalDate(), LocalTime.MAX))).mapToLong(GreenValueRecord::getValue).sum());
                    }};
                    taskResponse.getVisitTask().setReward(visitTaskReward);
                }else{
                    com.jd.mallcoo.custom.contract.dto.yidigang.greentask.VisitTask.VisitTaskReward visitTaskReward
                            = new com.jd.mallcoo.custom.contract.dto.yidigang.greentask.VisitTask.VisitTaskReward() {{
                        setRecipient(taskuserGreenValueRecords.stream().filter(x -> x.getStatus() == 1).mapToLong(GreenValueRecord::getValue).sum());
                    }};
                    taskResponse.getVisitTask().setReward(visitTaskReward);
                }
                break;
        }
        return taskResponse;
    }

    /**
     * 任务列表
     *
     * @param request
     * @return
     */
    @BizLock(nameTemplate = {"request.userId", "request.mallID"})
    public List<TaskResponse> getTaskList(BaseUserIdRequest request) {
        var now = LocalDateTime.now();
        var mallcard = getCurrUserCard(request);
        var result = new ArrayList<TaskResponse>();
        var tasks = GreenValueTaskRepository.query(createMallIdCriteria(request).and("BizStatus").is(1).and("Begin").lt(now).and("End").gt(now));
        //region 写字楼认证任务
        var officeSpaceTask = tasks.stream().filter(x -> x.getTaskType() == 1).findAny();
        var userTaskRecord = UserTaskRecordRepository.queryOne(createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("TaskType").is(1).and("Status").is(2));
        if (officeSpaceTask.isPresent()) {
            if (userTaskRecord == null) {
                var ydgEmployee = ydgEmployeeRepository.queryOne(createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("IsEnable").is(true).and("AuditStatus").is(1));
                var Audit = YDGAuditRepository.queryOne(createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("AuditStatus").is(1));
                if (ydgEmployee != null && Audit != null) {
                    logger.info(String.format("员工身份和 审核信息不为空%d", request.getUserId()));
                    var list = GreenValueRecordRepository.query(createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("TaskType").is(1));
                    var record = create_GreenValueRecord(mallcard, officeSpaceTask.get().getId(), officeSpaceTask.get().getName(), officeSpaceTask.get().getTaskType(), 0);
                    if (Audit.getAuditTime().isAfter(officeSpaceTask.get().getBegin()) && Audit.getAuditTime().isBefore(officeSpaceTask.get().getEnd())) {
                        record.setValue(officeSpaceTask.get().getOfficeSpaceTask().getGreenValue());
                    } else {
                        record.setValue(officeSpaceTask.get().getOfficeSpaceTask().getOtherGreenValue());
                    }
                    record.setOfficeSpaceReward(new OfficeSpaceTask.OfficeSpaceReward() {{
                        setCompanyId(ydgEmployee.getCompanyId());
                        setCnName(ydgEmployee.getCnName());
                        setEnName(ydgEmployee.getEnName());
                        setEmail(ydgEmployee.getEmail());
                        setCompanyName(ydgEmployee.getCompanyName());
                        setReason(ydgEmployee.getReason());
                    }});
                    var status = CompletionTask(officeSpaceTask.get(), mallcard, 2);
                    logger.info(String.format("完成任务结果%d,%d", status, request.getUserId()));
                    if (list.isEmpty() && status >= 0) {
                        GreenValueRecordRepository.saveEntity(record);
                        logger.info(String.format("保存绿意值记录成功%d", request.getUserId()));
                    }
                }
            }
        }
        //endregion

        var where = createMallIdCriteria(request).and("TaskId").in(tasks.stream().map(GreenValueTask::getId).collect(Collectors.toList())).and("UserId").is(request.getUserId());
        var userGreenValueRecords = GreenValueRecordRepository.query(where);
        var userTaskRecords = UserTaskRecordRepository.query(createMallIdCriteria(request).and("TaskId").in(tasks.stream().map(GreenValueTask::getId).collect(Collectors.toList())).and("UserId").is(request.getUserId()));
        for (GreenValueTask task : tasks) {
            TaskResponse taskResponse = ModelConverterUtil.toVo(task, TaskResponse.class);
            if (task.getTaskType() == 1 && userTaskRecord != null) {
                taskResponse.getOfficeSpaceTask().setStatus(2);
            }
            initTaskResponse(taskResponse, userGreenValueRecords);
            if (taskResponse.getTask().getStatus() == null || taskResponse.getTask().getStatus() == 0) {
                Optional<UserTaskRecord> userTaskRecord2 = Optional.empty();
                if (taskResponse.getTaskType() == 3 || taskResponse.getTaskType() == 4) {
                    userTaskRecord2 = userTaskRecords.stream().filter(x -> x.getTaskId().equals(taskResponse.getId()) && x.getCompletionTime() != null && x.getCompletionTime().isAfter(LocalDateTime.of(now.toLocalDate(), LocalTime.MIN)) && x.getCompletionTime().isBefore(LocalDateTime.of(now.toLocalDate(), LocalTime.MAX))).findFirst();
                }else{
                    userTaskRecord2 = userTaskRecords.stream().filter(x -> x.getTaskId().equals(taskResponse.getId())).findFirst();
                }
                if (userTaskRecord2.isEmpty()) {
                    taskResponse.getTask().setStatus(0);
                    if (task.getTaskType() != 3) {
                        CompletionTask(task, mallcard, 0);
                    }
                } else {
                    if(task.getTaskType()==100){
                        var dayCount = userGreenValueRecords.stream()
                                .filter(obj -> {
                                    LocalDateTime recordTime = obj.getRecordTime();
                                    return recordTime != null && recordTime.toLocalDate().equals(LocalDate.now())&&obj.getTaskId().equals(task.getId());
                                })
                                .count();
                        if(dayCount<=0){
                            taskResponse.getTask().setStatus(0);
                        }else{
                            taskResponse.getTask().setStatus(userTaskRecord2.get().getStatus());
                        }
                    }else{
                        taskResponse.getTask().setStatus(userTaskRecord2.get().getStatus());
                    }
                }
            }
            result.add(taskResponse);
        }
        return result;
    }

    /**
     * 任务详情
     *
     * @param request
     * @return
     */
    @BizLock(nameTemplate = {"request.userId", "request.mallID"})
    public TaskResponse getTask(IdRequest request) {
        var now = LocalDateTime.now();
        var task = getTask(request.getMallID(), request.getId());
        var where = createMallIdCriteria(request).and("TaskId").is(task.getId()).and("UserId").is(request.getUserId());
        var userGreenValueRecords = GreenValueRecordRepository.query(where);
        var result = ModelConverterUtil.toVo(task, TaskResponse.class);

        if(task.getTaskType()==100){
            //前端能量球判断waitGreenValue==0&&reward.recipient==0&&task.status!=2 展示0并灰度
            //任务列表的点击需要展示Recipient
            //综上所属所以列表的数据处理跟详情不一样（历史遗留的判断处理，不适用页面浏览，所以通过单独处理数据往历史判断条件靠）
            result.getTask().setWaitGreenValue(userGreenValueRecords.stream().filter(x -> x.getStatus() == 0).mapToLong(GreenValueRecord::getValue).sum());
            com.jd.mallcoo.custom.contract.dto.yidigang.greentask.VisitTask.VisitTaskReward visitTaskReward
                    = new com.jd.mallcoo.custom.contract.dto.yidigang.greentask.VisitTask.VisitTaskReward() {{
                setRecipient(userGreenValueRecords.stream().filter(x -> x.getStatus() == 1).mapToLong(GreenValueRecord::getValue).sum());
            }};
            result.getVisitTask().setReward(visitTaskReward);
        }else{
            initTaskResponse(result, userGreenValueRecords);
        }
        if (result.getTask().getStatus() == null || result.getTask().getStatus() == 0) {
            var userTaskRecord = UserTaskRecordRepository.queryOne(createMallIdCriteria(request).and("TaskId").is(task.getId()).and("UserId").is(request.getUserId()));
            if (userTaskRecord != null && (userTaskRecord.getTaskType() == 3 || userTaskRecord.getTaskType() == 4)) {
                userTaskRecord = UserTaskRecordRepository.queryOne(
                        createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("TaskId").is(task.getId()).and("Status").is(0));
            }
            if (task.getTaskType() == 1) {
                userTaskRecord = UserTaskRecordRepository.queryOne(createMallIdCriteria(request).and("TaskType").is(1).and("UserId").is(request.getUserId()));
            }
            if (userTaskRecord == null) {
                asyncService.asyncDo(() -> {
                    var mallcard = getCurrUserCard(request);
                    UserTaskRecord userTaskRecord1 = UserTaskRecord.CreateEntity(UserTaskRecord.class);
                    userTaskRecord1.setTaskId(result.getId());
                    userTaskRecord1.setUserId(request.getUserId());
                    userTaskRecord1.setMallid(request.getMallID());
                    userTaskRecord1.setCardNo(mallcard.getCardNo());
                    userTaskRecord1.setMobile(mallcard.getMobile());
                    userTaskRecord1.setTaskName(task.getName());
                    userTaskRecord1.setTaskType(task.getTaskType());
                    userTaskRecord1.setStatus(0);
                    UserTaskRecordRepository.saveEntity(userTaskRecord1);
                });
                result.getTask().setStatus(0);
            } else {
                if(task.getTaskType()==100){
                    var dayCount = userGreenValueRecords.stream()
                            .filter(obj -> {
                                LocalDateTime recordTime = obj.getRecordTime();
                                return recordTime != null && recordTime.toLocalDate().equals(LocalDate.now());
                            })
                            .count();
                    if(dayCount<=0){
                        result.getTask().setStatus(0);
                    }else{
                        result.getTask().setStatus(userTaskRecord.getStatus());
                    }
                }else{
                    result.getTask().setStatus(userTaskRecord.getStatus());
                }

            }
        }
        return result;
    }

    /**
     * 获取用户的绿意值
     *
     * @param request
     * @return
     */
    public UserGreenValueResponse getUserGreenValue(BaseUserIdRequest request) {
        var entity = getDbUserGreenValue(request, false);
        var globalConfig = GreenValueGlobalConfigRepository.queryOne(createMallIdCriteria(request));
        if (globalConfig == null) {
            throw new BizException(0, "系统配置错误，请联系管理员");
        }
        Boolean canRedeemingPoint = true;
        if (entity.getValue() < globalConfig.getLeastGreenValue()) {
            canRedeemingPoint = false;
        }
        var now = LocalDateTime.now();
        var tasks = GreenValueTaskRepository.query(createMallIdCriteria(request).and("TaskType").in(new ArrayList<>() {{
            add(2);
            add(5);
            add(6);
        }}).and("BizStatus").is(1).and("Begin").lt(now).and("End").gt(now));
        var where = createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("Status").is(2);
        where.orOperator(
                Criteria.where("CompletionTime").gt(LocalDateTime.of(now.toLocalDate(), LocalTime.MIN)).lt(LocalDateTime.of(now.toLocalDate(), LocalTime.MAX)),
                Criteria.where("TaskType").is(1),
                Criteria.where("TaskId").in(tasks.stream().map(BusinessLongEntity::getId).collect(Collectors.toList()))
        );
        var userTodayTaskCount = UserTaskRecordRepository.count(where);
        var bonusData = GreenValueRecordRepository.query(createMallIdCriteria(request).and("TaskType").is(-1).and("RecordTime").gt(LocalDateTime.of(now.toLocalDate(), LocalTime.MIN)).lt(LocalDateTime.of(now.toLocalDate(), LocalTime.MAX)));
        if (bonusData.size() >= globalConfig.getMaxTimesDay()) {
            canRedeemingPoint = false;
        }
        if (bonusData.stream().mapToLong(x -> x.getBounsExpendableGreenValue().getBouns()).sum() >= globalConfig.getMaxBounsDay()) {
            canRedeemingPoint = false;
        }
        if (userTodayTaskCount >= 5) {
            userTodayTaskCount = 5;
            var mallcard = getCurrUserCard(request);
            taskFdraw(request, now, mallcard, globalConfig);
        }
        Boolean finalCanRedeemingPoint = canRedeemingPoint;
        long finalUserTodayTaskCount = userTodayTaskCount;
        return new UserGreenValueResponse() {{
            setValue(entity.getValue());
            setCumulativelyValue(entity.getCumulativelyValue());
            setUserId(entity.getUserId());
            setMonthCumulativelyValue(entity.getMonthCumulativelyValue());

            setToDayCompletionTaskTime((int) finalUserTodayTaskCount);
            setUserName(entity.getUserName());
            setAvatar(entity.getAvatar());
            setBounsRatios(globalConfig.getBounsRatios());
            setCanRedeemingPoint(finalCanRedeemingPoint);
            setTaskFDayGreenValue(globalConfig.getTaskFDayGreenValue());
            setAmountRatios(globalConfig.getAmountRatios());
            setMaxBounsDay(globalConfig.getMaxBounsDay());
            setMaxTimesDay(globalConfig.getMaxTimesDay());

        }};
    }

    /**
     * 助力用户
     *
     * @param request
     * @return
     */
    @BizLock(nameTemplate = {"request.userId", "request.mallID"})
    public Integer Assistance(AssistanceRequest request) {
        var task = getTask(request.getMallID(), request.getId(), 2);
        var list = GreenValueRecordRepository.query(createMallIdCriteria(request).
                and("UserId").in(new ArrayList<>() {{
                    add(request.getShareUserId());
                    add(request.getUserId());
                }}).
                and("TaskId").is(request.getId()));
        if (list.stream().anyMatch(x ->
                x.getShareTaskReward().getUserId().equals(request.getUserId())
                        && x.getShareTaskReward().getType().equals(1)
                        && x.getUserId().equals(request.getShareUserId()))) {
            throw new BizException(0, "请勿重复助力");
        }

        if (list.stream().filter(x -> x.getShareTaskReward().getType().equals(1) && x.getUserId().equals(request.getShareUserId())).count() >= task.getShareTask().getShareLimit()) {
            throw new BizException(0, "分享任务已达助力次数上限");
        }
        if (list.stream().filter(x -> x.getShareTaskReward().getType().equals(2) && x.getUserId().equals(request.getUserId())).count() >= task.getShareTask().getAssistanceLimit()) {
            throw new BizException(0, "已达到助力次数上限");
        }
        var AssistanceMallCard = getCurrUserCard(request);
        var ShareMallCard = getCurrUserCard(new BaseUserIdRequest() {{
            setMallID(request.getMallID());
            setUserId(request.getShareUserId());
        }});
        var AssistanceGreenValueRecord = create_GreenValueRecord(AssistanceMallCard, task.getId(), task.getName(), task.getTaskType(), 0);
        AssistanceGreenValueRecord.setValue(task.getShareTask().getAssistance());
        AssistanceGreenValueRecord.setShareTaskReward(new ShareTask.ShareTaskReward() {{
            setType(2);
            setUserId(ShareMallCard.getUID());
            setUserName(ShareMallCard.getUserName());
        }});
        GreenValueRecordRepository.saveEntity(AssistanceGreenValueRecord);


        var ShareGreenValueRecord = create_GreenValueRecord(ShareMallCard, task.getId(), task.getName(), task.getTaskType(), 0);
        ShareGreenValueRecord.setValue(task.getShareTask().getGreenValue());
        ShareGreenValueRecord.setShareTaskReward(new ShareTask.ShareTaskReward() {{
            setType(1);
            setUserId(AssistanceMallCard.getUID());
            setUserName(AssistanceMallCard.getUserName());
        }});
        GreenValueRecordRepository.saveEntity(ShareGreenValueRecord);
        CompletionTask(task, ShareMallCard, 1);
        list = GreenValueRecordRepository.query(createMallIdCriteria(request).
                and("UserId").is(request.getShareUserId()).
                and("TaskId").is(request.getId()));
        if (list.stream().filter(x -> x.getShareTaskReward().getType().equals(1) && x.getUserId().equals(request.getShareUserId())).count() >= task.getShareTask().getShareLimit()) {
            CompletionTask(task, ShareMallCard, 2);
        }
        return task.getShareTask().getAssistance();
    }

    /**
     * 微信步数
     *
     * @param request
     * @return
     */
    @BizLock(nameTemplate = {"request.userId", "request.mallID"})
    public WeChatStepResponse weChatStep(UpdateWeChatStepRequest request) {
        var task = getTask(request.getMallID(), request.getTaskId(), 3);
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
        var todaySteps = data.getStepInfoList().stream().filter(x -> x.DateLocal().equals(LocalDate.now())).findFirst();
        if (todaySteps.isEmpty()) {
            throw new BizException(0, "未获取到今日步数");
        }
        var _Step = todaySteps.get().getStep();

        var greenValueRecord = GreenValueRecordRepository.queryOne(
                Criteria.where("RecordTime").gt(LocalDateTime.of(LocalDate.now(), LocalTime.MIN)).lt(LocalDateTime.of(LocalDate.now(), LocalTime.MAX)).
                        and("UserId").is(request.getUserId()).
                        and("TaskId").is(task.getId()));
        var mallCard = getCurrUserCard(request);
        if (greenValueRecord == null) {
            greenValueRecord = create_GreenValueRecord(mallCard, task.getId(), task.getName(), task.getTaskType(), 0);
            greenValueRecord.setValue(0);
            greenValueRecord.setStepTaskReward(new StepTask.StepTaskReward() {{
                setStep(_Step);
            }});
            if (task.getStepTask().getStepLimit() <= todaySteps.get().getStep()) {
                greenValueRecord.setValue(task.getStepTask().getGreenValue());
                GreenValueRecordRepository.saveEntity(greenValueRecord);
                CompletionTask(task, mallCard, 2);
            }
        }
        GreenValueRecord finalGreenValueRecord = greenValueRecord;
        return new WeChatStepResponse() {{
            setAwaitGreenValue(finalGreenValueRecord.getStatus() == 0 ? finalGreenValueRecord.getValue() : 0L);
            setStep(todaySteps.get().getStep());
            setTodayGreenValue(finalGreenValueRecord.getStatus() == 1 ? finalGreenValueRecord.getValue() : 0L);
        }};
    }

    /**
     * 扫码打卡
     *
     * @param request
     * @return
     */
    @BizLock(nameTemplate = {"request.userId", "request.mallID"})
    public Integer qrCodeTask(QrCodeTaskRequest request) {
        var task = getTask(request.getMallID(), request.getTaskId(), 5);
        var point = task.getClockTask().getCheckpoints().stream().filter(x -> x.getPointId().equals(request.getPointId())).findFirst();
        if (point.isEmpty()) {
            throw new BizException(0, "打卡点位不存在");
        }
        var pointData = point.get();
        var list = GreenValueRecordRepository.query(createMallIdCriteria(request).
                and("UserId").is(request.getUserId()).
                and("TaskId").is(request.getTaskId()));
        var clockData = list.stream().filter(x -> x.getClockTaskReward().getCheckpoint() != null && x.getClockTaskReward().getCheckpoint().getPointId().equals(request.getPointId())).findFirst();
        if (clockData.isPresent()) {
            throw new BizException(0, "您已打卡过该点位");
        }
        var mallcard = getCurrUserCard(request);
        Integer status = 0;
        switch (task.getClockTask().getCheckType()) {
            case 1:
                status = 2;
                break;
            case 2:
                if (list.size() + 1 == task.getClockTask().getCheckpoints().size()) {
                    status = 2;
                } else {
                    status = 1;
                }
                break;
            case 3:
                for (Checkpoint checkpoint : task.getClockTask().getCheckpoints()) {
                    var userClockData = list.stream().filter(x -> x.getClockTaskReward().getCheckpoint().getPointId().equals(checkpoint.getPointId())).findFirst();
                    if (userClockData.isEmpty() && !request.getPointId().equals(checkpoint.getPointId())) {
                        throw new BizException(0, String.format("请先完成%s点位", checkpoint.getPointName()));
                    }
                    if (request.getPointId().equals(checkpoint.getPointId())) {
                        break;
                    }
                }
                if (list.size() + 1 == task.getClockTask().getCheckpoints().size()) {
                    status = 2;
                } else {
                    status = 1;
                }
                break;
        }
        CompletionTask(task, mallcard, status);
        var greenValueRecord = create_GreenValueRecord(mallcard, task.getId(), task.getName(), task.getTaskType(), 1);
        greenValueRecord.setValue(pointData.getGreenValue());
        greenValueRecord.setClockTaskReward(new ClockTask.ClockTaskReward() {{
            setCheckpoint(new Checkpoint() {{
                setGreenValue(pointData.getGreenValue());
                setPointId(pointData.getPointId());
                setPointName(pointData.getPointName());
            }});
        }});
        if (pointData.getRewardId() != null && pointData.getRewardId() > 0) {
            var rewardResult = rewardConfigService.distributeReward(new DistributeRewardRequest() {{
                setMallID(request.getMallID());
                setMobile(mallcard.getMobile());
                setUserId(request.getUserId());
                setCardNo(mallcard.getCardNo());
                setId(pointData.getRewardId());
            }});
            if (!rewardResult.getSuccess() || !rewardResult.getCouponRewardResult().getSuccess()) {
                throw new BizException(0, rewardResult.getMsg());
            }
        }
        draw(greenValueRecord);
        GreenValueRecordRepository.saveEntity(greenValueRecord);
        Integer taskGreenValue = 0;
        if (status == 2 && list.stream().noneMatch(x -> x.getClockTaskReward().getAllCheck() != null && x.getClockTaskReward().getAllCheck())) {
            if (task.getClockTask().getRewardId() != null && task.getClockTask().getRewardId() > 0) {
                var rewardResult = rewardConfigService.distributeReward(new DistributeRewardRequest() {{
                    setMallID(request.getMallID());
                    setMobile(mallcard.getMobile());
                    setUserId(request.getUserId());
                    setCardNo(mallcard.getCardNo());
                    setId(task.getClockTask().getRewardId());
                }});
                if (!rewardResult.getSuccess() || !rewardResult.getCouponRewardResult().getSuccess()) {
                    throw new BizException(0, rewardResult.getMsg());
                }
            }
            if (task.getClockTask().getGreenValue() != null && task.getClockTask().getGreenValue() > 0) {
                taskGreenValue = task.getClockTask().getGreenValue();
                var greenValueRecord2 = create_GreenValueRecord(mallcard, task.getId(), task.getName(), task.getTaskType(), 1);
                greenValueRecord2.setClockTaskReward(new ClockTask.ClockTaskReward() {{
                    setAllCheck(true);
                }});
                greenValueRecord2.setValue(task.getClockTask().getGreenValue());
                draw(greenValueRecord2);
                GreenValueRecordRepository.saveEntity(greenValueRecord2);
            }
        }
        return point.get().getGreenValue() + taskGreenValue;
    }

    /**
     * 领取绿意值
     *
     * @param request
     * @return
     */
    @BizLock(nameTemplate = {"request.userId", "request.mallID"})
    public Boolean drawOfTask(IdRequest request) {
        var list = GreenValueRecordRepository.query(createMallIdCriteria(request).and("ExpireTime").gt(LocalDateTime.now()).and("TaskId").is(request.getId()).and("UserId").is(request.getUserId()).and("Status").is(0));
        for (GreenValueRecord greenValueRecord : list) {
            draw(greenValueRecord);
        }
        return true;
    }


    /**
     * 兑换积分
     *
     * @param request
     * @return
     */
    @BizLock(nameTemplate = {"request.userId", "request.mallID"})
    public Boolean RedeemingPoint(RedeemingPointRequest request) {
        var globalConfig = GreenValueGlobalConfigRepository.queryOne(createMallIdCriteria(request));
        if (globalConfig == null) {
            throw new BizException(0, "系统配置错误，请联系管理员");
        }
        if (request.getPoints() % globalConfig.getBounsRatios() != 0) {
            throw new BizException(0, "能兑换的绿意值错误");
        }
        var Point = request.getPoints() / globalConfig.getBounsRatios();

        var userGreenValue = getDbUserGreenValue(request, true);
        if (userGreenValue == null) {
            throw new BizException(0, "您还没有绿意值哟");
        }
        if (request.getPoints() > userGreenValue.getValue()) {
            throw new BizException(0, String.format("您的绿意值最多兑换%d积分", userGreenValue.getValue()));
        }
        if (userGreenValue.getValue() < globalConfig.getLeastGreenValue()) {
            throw new BizException(0, "您的绿意值未达到兑换门槛");
        }
        var now = LocalDateTime.now();
        var bonusData = GreenValueRecordRepository.query(createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("TaskType").is(-1).and("RecordTime").gt(LocalDateTime.of(now.toLocalDate(), LocalTime.MIN)).lt(LocalDateTime.of(now.toLocalDate(), LocalTime.MAX)));
        if (bonusData.size() >= globalConfig.getMaxTimesDay()) {
            throw new BizException(0, "已达到今日兑换次数上限");
        }
        if (bonusData.stream().mapToLong(x -> x.getBounsExpendableGreenValue().getBouns()).sum() >= globalConfig.getMaxBounsDay()) {
            throw new BizException(0, "已达到今日兑换积分上限");
        }
        String refid = String.format("%d_%d_%s", request.getMallID(), request.getUserId(), DateTimeUtil.getTimeOfNow());
        var mallcard = getCurrUserCard(request);
        BonusPostRequest bonusPost = new BonusPostRequest();
        bonusPost.setBonus(Point);
        bonusPost.setBonusAction(2000);
        bonusPost.setBonusTime(LocalDateTime.now());
        bonusPost.setCreatorID(mallcard.getUID());
        bonusPost.setCreator(mallcard.getUserName());
        bonusPost.setMallID(request.getMallID());
        bonusPost.setReason(String.format("绿意值兑换积分-%d", -Point));
        bonusPost.setUserID(mallcard.getUID());
        bonusPost.setCost(0);
        bonusPost.setPwd("");
        bonusPost.setRefID(refid);
        var modifyResult = clientuser.ModifyVipBonus(bonusPost);
        if (modifyResult.success()) {
            var new_greenValueRecord = create_GreenValueRecord(mallcard, null, null, -1, 1);
            new_greenValueRecord.setValue((int) (-request.getPoints()));
            new_greenValueRecord.setBounsExpendableGreenValue(new ExpendableGreenValue.BounsExpendableGreenValue() {{
                setBouns(Point);
                setGreenValue((int) -request.getPoints());
                setRefid(refid);
            }});
            draw(new_greenValueRecord);
            GreenValueRecordRepository.saveEntity(new_greenValueRecord);
            return true;
        }
        return false;
    }

    /**
     * 用户绿意值记录
     *
     * @param request
     * @return
     */
    public com.jd.mallcoo.contract.Pager<MyGreenValueResponse> myGreenValue(MyGreenValueRequest request) {
        var where = createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("Status").is(1).and("Value").ne(0);
        return GreenValueRecordRepository.getPage(request.getPageModel().getPageIndex(), request.getPageModel().getPageSize(), where, MyGreenValueResponse.class);
    }

    /**
     * 绿意值排行榜
     *
     * @param request
     * @return
     */
    public RankingGreenValueResponse rankingGreenValue(BaseUserIdRequest request) {
        var result = new RankingGreenValueResponse();
        String month = DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), "YYYYMM");
        var where = createMallIdCriteria(request).and("Month").is(month);
        var query = new Query(where);
        query.limit(100);
        query.with(Sort.by(Sort.Direction.DESC, "Value"));
//        var list = UserGreenValueRepository.query(query);
        var list =  MonthUserGreenValueRepository.query(query);
        result.setRankingGreenValueList(ModelConverterUtil.toVos(list, RankingGreenValueResponse.RankingGreenValue.class));
        var my = MonthUserGreenValueRepository.queryOne(createMallIdCriteria(request).and("Month").is(month).and("Userid").is(request.getUserId()));
        if (my == null) {
            result.setMyIndex(0L);
        } else {
            result.setMyIndex(MonthUserGreenValueRepository.count(createMallIdCriteria(request).and("MonthCumulativelyValue").gt(my.getMonthCumulativelyValue())));
            result.setMy(new RankingGreenValueResponse.RankingGreenValue() {{
                setAvatar(my.getAvatar());
                setMonthCumulativelyValue(my.getMonthCumulativelyValue());
                setUserName(my.getUserName());
            }});
            if (my.getMonthCumulativelyValue() == 0 && list.stream().noneMatch(x -> x.getUserid().equals(request.getUserId()))) {
                result.setMyIndex(101L);
            }
            if (list.stream().anyMatch(x -> x.getUserid().equals(request.getUserId()))) {
                result.setMyIndex((long) list.indexOf(list.stream().filter(x -> x.getUserid().equals(request.getUserId())).findFirst().get()));
            }
        }
        return result;
    }

    /**
     *
     * @return
     */
    @BizLock(nameTemplate = {"request.userId", "request.mallID"})
    public Integer visitTask(VisitTaskRequest request) {
        var task = getTask(request.getMallID(), request.getId(), 100);
        if(task.getVisitTask().getLimitPerson()!=null&&task.getVisitTask().getLimitPerson()>0){
            var count = GreenValueRecordRepository.count(
                    Criteria.
                            where("UserId").is(request.getUserId()).
                            and("TaskId").is(task.getId()).and("Status").in(0,1));
            if(count>=task.getVisitTask().getLimitPerson()){
                throw new BizException(0, "已达每人奖励次数上限");
            }
        }
        if(task.getVisitTask().getLimitPersonByDay()!=null&&task.getVisitTask().getLimitPersonByDay()>0){
            var dayCount = GreenValueRecordRepository.count(
                    Criteria.where("RecordTime").gt(LocalDateTime.of(LocalDate.now(), LocalTime.MIN))
                            .lt(LocalDateTime.of(LocalDate.now(), LocalTime.MAX)).
                            and("UserId").is(request.getUserId()).
                            and("TaskId").is(task.getId()).and("Status").in(0,1));
            if(dayCount>=task.getVisitTask().getLimitPersonByDay()){
                throw new BizException(0, "已达每人每日奖励次数上限");
            }
        }
        var mallCard = getCurrUserCard(request);
        var greenValueRecord = create_GreenValueRecord(mallCard, task.getId(), task.getName(), task.getTaskType(), 0);
        greenValueRecord.setValue(task.getVisitTask().getGreenValue());
        //draw(greenValueRecord);
        GreenValueRecordRepository.saveEntity(greenValueRecord);
        CompletionTask(task, mallCard, 2);
        return task.getVisitTask().getGreenValue();
    }
    //region 服务

    /**
     * 消费积分任务
     *
     * @param request
     * @return
     */
    public Boolean consumeBonusNotify(YDGConsumeBonus request) {
        asyncService.asyncDo(() -> {
            if (!request.getActionType().contains(request.ConsBonusOrigin)) {
                return;
            }
            var mallcard = getCurrUserCard(new BaseUserIdRequest() {{
                setUserId(request.UserID);
                setMallID(request.MallID);
            }});
            var now = LocalDateTime.now();
            var tasks = GreenValueTaskRepository.query(createMallIdCriteria(new BaseMallIDRequest() {{
                setMallID(request.MallID);
            }}).and("BizStatus").is(1).and("Begin").lt(now).and("End").gt(now).and("TaskType").is(4));
            for (GreenValueTask task : tasks) {
                var shop = task.getConsumerTask().getShops().stream().filter(x -> x.getId() == request.ShopID).findFirst();
                if (shop.isPresent() && request.TimeTradeTime().isAfter(task.getBegin()) && request.TimeTradeTime().isBefore(task.getEnd())) {
                    var greenValueRecords = GreenValueRecordRepository.query(
                            Criteria.where("RecordTime").gt(LocalDateTime.of(now.toLocalDate(), LocalTime.MIN)).lt(LocalDateTime.of(now.toLocalDate(), LocalTime.MAX)).
                                    and("UserId").is(request.UserID).
                                    and("TaskId").is(task.getId()),
                            q -> {
                                q.fields().include("ConsumerTaskReward", "Value");
                                return q;
                            });
                    if (greenValueRecords.size() >= task.getConsumerTask().getTimesLimit()) {
                        continue;
                    }
                    if (greenValueRecords.stream().filter(x -> x.getConsumerTaskReward() != null && x.getConsumerTaskReward().getShopInfo().getId() == request.ShopID).count() >= task.getConsumerTask().getShopTimesLimit()) {
                        continue;
                    }
                    if (greenValueRecords.stream().mapToLong(GreenValueRecord::getValue).sum() >= task.getConsumerTask().getGreenValueLimitDay()) {
                        continue;
                    }
                    var value = 0L;// task.getConsumerTask().getGreenValueLimitDay() - greenValueRecords.stream().mapToLong(GreenValueRecord::getValue).sum();
                    var ydgEmployee = ydgEmployeeRepository.queryOne(createMallIdCriteria(new BaseMallIDRequest() {{
                        setMallID(request.MallID);
                    }}).and("UserId").is(request.UserID).and("IsEnable").is(true).and("AuditStatus").is(1));
                    if (ydgEmployee == null) {
                        value = task.getConsumerTask().getGreenValue();
                    } else {
                        value = task.getConsumerTask().getOfficeSpaceGreenValue();
                    }
                    if (value + greenValueRecords.stream().mapToLong(GreenValueRecord::getValue).sum() >= task.getConsumerTask().getGreenValueLimitDay()) {
                        value = task.getConsumerTask().getGreenValueLimitDay() - greenValueRecords.stream().mapToLong(GreenValueRecord::getValue).sum();
                    }
                    if (value >= 0) {
                        var greenValueRecord = create_GreenValueRecord(mallcard, task.getId(), task.getName(), task.getTaskType(), 0);
                        greenValueRecord.setValue((int) value);
                        greenValueRecord.setConsumerTaskReward(new ConsumerTask.ConsumerTaskReward() {{
                            setShopInfo(new ShopInfo() {{
                                setId(request.ShopID);
                                setName(request.ShopName);
                            }});
                            setAmount(request.Amount);
                            setTradeID(request.TradeID);
                            setTradeTime(request.TimeTradeTime());
                            setTradeSerialNo(request.TradeSerialNo);
                            setShopCode(request.ShopCode);
                        }});
                        GreenValueRecordRepository.saveEntity(greenValueRecord);
                        CompletionTask(task, mallcard, 2);
                    }
                }
            }
        });
        return true;
    }

    /**
     * 退货退积分处理退绿意值
     *
     * @param request
     * @return
     */
    public Boolean returnConsumeBonusNotify(MQReturnBonusHistoryBase request) {
        asyncService.asyncDo(() -> {
            var UserIdRequest = new BaseUserIdRequest() {{
                setUserId(request.UID);
                setMallID(request.MallID);
            }};
            var greenValueRecord = GreenValueRecordRepository.queryOne(
                    createMallIdCriteria(UserIdRequest).
                            and("UserId").is(request.UID).
                            and("TaskType").is(4).and("ConsumerTaskReward.TradeID").is(request.TradeID));
            if (greenValueRecord != null) {
                if (greenValueRecord.getStatus() == 0) {
                    greenValueRecord = greenValueRecord.CreateEntity();
                    greenValueRecord.setStatus(3);
                    GreenValueRecordRepository.saveEntity(greenValueRecord);
                }
                if (greenValueRecord.getStatus() == 1) {
                    if (GreenValueRecordRepository.count(createMallIdCriteria(UserIdRequest).
                            and("UserId").is(request.UID).
                            and("TaskType").is(-3).and("ReturnExpendableGreenValue.Refid").is(request.TradeID)) == 0) {
                        var mallcard = getCurrUserCard(UserIdRequest);
                        var task = GreenValueTaskRepository.queryById(greenValueRecord.getTaskId());
                        var new_greenValueRecord = create_GreenValueRecord(mallcard, task.getId(), task.getName(), -3, 1);
                        GreenValueRecord finalGreenValueRecord = greenValueRecord;
                        var dbuserGreenValue = getDbUserGreenValue(UserIdRequest, true);
                        if (dbuserGreenValue.getValue() > 0 && dbuserGreenValue.getValue() > greenValueRecord.getValue()) {
                            new_greenValueRecord.setValue(-greenValueRecord.getValue());
                        } else {
                            new_greenValueRecord.setValue((int) -dbuserGreenValue.getValue());
                        }
                        String TradeID = finalGreenValueRecord.getConsumerTaskReward().getTradeID();
                        Integer Value = new_greenValueRecord.getValue();
                        new_greenValueRecord.setReturnExpendableGreenValue(new ExpendableGreenValue.ReturnExpendableGreenValue() {{
                            setMsg(String.format("用户退消费积分%s", TradeID));
                            setGreenValue(Value);
                        }});
                        draw(new_greenValueRecord);
                        GreenValueRecordRepository.saveEntity(new_greenValueRecord);
                    }
                }
            }
        });
        return true;
    }

    /**
     * 活动报名成功发放绿意值
     *
     * @param request
     * @return
     */
//    @BizLock(nameTemplate = {"request.UID", "request.MallID"})
    public Boolean activitySignNotifyGreenValue(MQActivityTicketNotifyRequest request) {
        String key = String.format("activitySignNotifyGreenValue:mallid:%d,PromotionID:%d,UID:%d", request.MallID, request.PromotionID, request.UID);
        if (redisUtils.getLock(key, 1, 2000L)) {
            try {
                var UserIdRequest = new BaseUserIdRequest() {{
                    setUserId(request.UID);
                    setMallID(request.MallID);
                }};
                var dbuserGreenValue = getDbUserGreenValue(UserIdRequest, true);
                var now = LocalDateTime.now();
                var mallcard = getCurrUserCard(new BaseUserIdRequest() {{
                    setUserId(request.UID);
                    setMallID(request.MallID);
                }});
                var tasks = GreenValueTaskRepository.query(createMallIdCriteria(new BaseMallIDRequest() {{
                    setMallID(request.MallID);
                }}).and("BizStatus").is(1).and("Begin").lt(now).and("End").gt(now).and("TaskType").is(6));
                for (GreenValueTask task : tasks) {
                    if (task.getActivityTask().getActivity().getiD().equals(request.PromotionID)) {
                        var greenValueRecords = GreenValueRecordRepository.query(
                                createMallIdCriteria(new BaseMallIDRequest() {{
                                    setMallID(request.MallID);
                                }}).and("TaskId").is(task.getId()).
                                        and("UserId").is(request.UID).
                                        and("TaskType").is(6));
                        if (greenValueRecords.stream().anyMatch(x -> x.getTaskId().equals(task.getId()))) {
                            continue;
                        }
                        var greenValueRecord = create_GreenValueRecord(mallcard, task.getId(), task.getName(), task.getTaskType(), 1);
                        greenValueRecord.setValue(task.getActivityTask().getGreenValue());
                        greenValueRecord.setActivityTaskReward(new ActivityTask.ActivityTaskReward() {{
                            setActivity(task.getActivityTask().getActivity());
                        }});
                        draw(greenValueRecord);
                        GreenValueRecordRepository.saveEntity(greenValueRecord);
                        CompletionTask(task, mallcard, 2);
                    }
                }
            } finally {
                redisUtils.releaseLock(key);
            }
        } else {
            return false;
        }
        return true;
    }

    /**
     * 退活动订单退绿意值
     *
     * @param request
     * @return
     */
    public Boolean activityCancelNotifyGreenValue(MQActivityTicketRefundNotifyRequest request) {
        asyncService.asyncDo(() -> {
            var greenValueRecord = GreenValueRecordRepository.queryOne(
                    createMallIdCriteria(new BaseMallIDRequest() {{
                        setMallID(request.MallID);
                    }}).
                            and("UserId").is(request.UserID).
                            and("TaskType").is(6).and("ActivityTask.Activity.ID").is(request.ActID));

            if (greenValueRecord != null) {
                if (greenValueRecord.getStatus() == 0) {
                    greenValueRecord = greenValueRecord.CreateEntity();
                    greenValueRecord.setStatus(3);
                    GreenValueRecordRepository.saveEntity(greenValueRecord);
                }
                if (greenValueRecord.getStatus() == 1) {
                    var UserIdRequest = new BaseUserIdRequest() {{
                        setUserId(request.UserID);
                        setMallID(request.MallID);
                    }};
                    var mallcard = getCurrUserCard(UserIdRequest);
                    var task = GreenValueTaskRepository.queryById(greenValueRecord.getTaskId());
                    var new_greenValueRecord = create_GreenValueRecord(mallcard, task.getId(), task.getName(), -4, 1);
                    GreenValueRecord finalGreenValueRecord = greenValueRecord;

                    var dbuserGreenValue = getDbUserGreenValue(UserIdRequest, true);
                    if (dbuserGreenValue.getValue() > 0 && dbuserGreenValue.getValue() > greenValueRecord.getValue()) {
                        new_greenValueRecord.setValue(-greenValueRecord.getValue());
                    } else {
                        new_greenValueRecord.setValue((int) -dbuserGreenValue.getValue());
                    }
                    new_greenValueRecord.setReturnExpendableGreenValue(new ExpendableGreenValue.ReturnExpendableGreenValue() {{
                        setMsg(String.format("用户退活动(%s)订单", finalGreenValueRecord.getActivityTaskReward().getActivity().getName()));
                        setGreenValue(new_greenValueRecord.getValue());
                    }});
                    draw(new_greenValueRecord);
                    GreenValueRecordRepository.saveEntity(new_greenValueRecord);
                }
            }
        });
        return true;
    }


    /**
     * 获取优惠
     *
     * @param request
     * @return
     */
    public ResultVO<RightsRuleModel> getDiscounts(GetStandardRightsRequest request) {
        var baseMallIdReq = new BaseUserIdRequest() {{
            setUserId(request.UID);
            setMallID(request.MallID);
        }};
        //region 获取用户信息
        var greenUser = getDbUserGreenValue(baseMallIdReq, true);
        if (greenUser == null) {
            return new ResultVO(0, "该用户没有绿意值");
        }
        //endregion
        //region 获取兑换比例

        var globalConfig = GreenValueGlobalConfigRepository.queryOne(createMallIdCriteria(baseMallIdReq));
        if (globalConfig == null) {
            return new ResultVO(0, "没有配置绿意值兑换金额全局配置");
        }
        BigDecimal needPayAmount = new BigDecimal(Double.toString(request.NeedPayAmount));
        BigDecimal b2 = new BigDecimal(Double.toString(100L));
        BigDecimal payAmount = needPayAmount.divide(b2);
        BigDecimal proportion = new BigDecimal(Double.toString(globalConfig.getAmountRatios()));
        var greenIntegral = payAmount.multiply(proportion).longValue();
        if (greenIntegral <= 0) {
            return new ResultVO(0, "计算绿意值异常");
        }
        if ((greenUser.getValue() - greenIntegral) < 0) {
            return new ResultVO(0, "绿意值不够");
        }
        //endregion
        RightsRuleModel rightsRuleModel = new RightsRuleModel();
        rightsRuleModel.RuleName = request.DiscountName;
        rightsRuleModel.ShowType = 0;
        rightsRuleModel.Status = true;
        rightsRuleModel.IsIntellegent = true;
        rightsRuleModel.IsShow = true;
        rightsRuleModel.Checked = true;

        List<RightsRuleModel.RightsModel> rightsList = new ArrayList<>();
        RightsRuleModel.RightsModel rightsModel = new RightsRuleModel.RightsModel();
        rightsModel.OrderRecord = request.OrderRecord;
        rightsModel.RightsID = "YDG_GreenIntegral_" + greenIntegral;
        rightsModel.RightsType = 0;//必填 优惠类型 0|金额
        rightsModel.RightsName = "抵扣" + greenIntegral + "绿意值";//必填 优惠项名称 例：5元代金券

        rightsModel.Amount = payAmount.multiply(b2).intValue();//必填 优惠金额（分）
        rightsList.add(rightsModel);
        rightsRuleModel.RightsList = rightsList;
        return new ResultVO(rightsRuleModel);
    }

    /**
     * 核销礼品优惠
     *
     * @return
     */
    public ResultVO<DeductRightsModel> deductGiftDiscounts(DeductStandardRightsRequest request) {
        var baseUserIdReq = new BaseUserIdRequest() {{
            setMallID(request.MallID);
            setUserId(request.UID);
        }};
        //region 判断
        if (StringUtils.isEmpty(request.BusinessID)) {
            return new ResultVO(0, "订单ID不能为空");
        }
        String rightIds = request.RightID;
        List<String> rightsIdList = Arrays.asList(rightIds.split(",").clone());
        if (CollectionUtils.isEmpty(rightsIdList) || rightsIdList.size() != 1) {
            return new ResultVO(0, "优惠ID异常");
        }
        rightsIdList = Arrays.asList(rightIds.split("_").clone());
        if (CollectionUtils.isEmpty(rightsIdList) || rightsIdList.size() != 3) {
            return new ResultVO(0, "优惠ID错误");
        }
        long greenIntegral = 0;
        try {
            greenIntegral = Long.parseLong(rightsIdList.get(2));
        } catch (Exception ex) {
            return new ResultVO(0, "优惠绿意值异常");
        }
        if (greenIntegral <= 0) {
            return new ResultVO(0, "优惠绿意值不能为0");
        }
        //endregion
        //region 获取用户信息
        var greenUser = getDbUserGreenValue(baseUserIdReq, true);
        if (greenUser == null) {
            return new ResultVO(0, "该用户没有绿意值");
        }
        if ((greenUser.getValue() - greenIntegral) < 0) {
            return new ResultVO(0, "绿意值不够");
        }
        //endregion
        Map maps = null;
        if (!StringUtils.isEmpty(request.ExtendFields)) {
            maps = (Map) JSON.parse(request.ExtendFields);
        } else {
            throw new BizException(0, "参数缺失");
        }
        var mallcard = getCurrUserCard(baseUserIdReq);

        var GreenValueRecord = create_GreenValueRecord(mallcard, null, null, -2, 1);
        GreenValueRecord.setValue((int) -greenIntegral);
        long finalGreenIntegral = greenIntegral;
        Map finalMaps = maps;
        GreenValueRecord.setGiftExpendableGreenValue(new ExpendableGreenValue.GiftExpendableGreenValue() {{
            setName(finalMaps.get("Name").toString());
            setOrderNo(finalMaps.get("OrderNo").toString());
            setGiftId(Long.valueOf(finalMaps.get("GiftID").toString()));
            setCount((Integer) finalMaps.get("RealCount"));
            setGreenValue((int) -finalGreenIntegral);
            setBusinessID(Long.valueOf(request.BusinessID));
            setType(1);
        }});
        draw(GreenValueRecord);
        GreenValueRecordRepository.saveEntity(GreenValueRecord);
        //endregion
        var model = new DeductRightsModel();
        model.OrderRecord = request.OrderRecord;
        model.RightsID = request.RightID;
        model.DeductStates = 1;
        model.IsSuc = true;
        return new ResultVO(model);
    }

    /**
     * 回滚礼品权益
     *
     * @param request
     * @return
     */
    public ResultVO<RollbackRightsModel> rollbackGiftDiscounts(RollbackStandardRightsRequest request) {
        //region 判断
        if (StringUtils.isEmpty(request.BusinessID)) {
            return new ResultVO(0, "订单ID不能为空");
        }
        String rightIds = request.RightsID;
        List<String> rightsIdList = Arrays.asList(rightIds.split(",").clone());
        if (CollectionUtils.isEmpty(rightsIdList) || rightsIdList.size() != 1) {
            return new ResultVO(0, "优惠ID异常");
        }
        rightsIdList = Arrays.asList(rightIds.split("_").clone());
        if (CollectionUtils.isEmpty(rightsIdList) || rightsIdList.size() != 3) {
            return new ResultVO(0, "优惠ID错误");
        }
        long greenIntegral = 0;
        try {
            greenIntegral = Long.parseLong(rightsIdList.get(2));
        } catch (Exception ex) {
            return new ResultVO(0, "优惠绿意值异常");
        }
        if (greenIntegral <= 0) {
            return new ResultVO(0, "优惠绿意值不能为0");
        }
        //endregion

        var baseUserIdReq = new BaseUserIdRequest() {{
            setMallID(request.MallID);
            setUserId(request.UID);
        }};

        var record = GreenValueRecordRepository.queryOne(createMallIdCriteria(baseUserIdReq).and("TaskType").is(-2).and("GiftExpendableGreenValue.BusinessID").is(Long.valueOf(request.BusinessID)));

        if (record == null) {
            return new ResultVO(0, "未查询到扣减记录");
        }
        var mallcard = getCurrUserCard(baseUserIdReq);
        var GreenValueRecord = create_GreenValueRecord(mallcard, null, null, 7, 1);
        GreenValueRecord.setValue(-record.getValue());
        GreenValueRecord.setGiftExpendableGreenValue(record.getGiftExpendableGreenValue());
        GreenValueRecord.getGiftExpendableGreenValue().setType(-1);
        GreenValueRecord.getGiftExpendableGreenValue().setGreenValue(-record.getValue());

        draw(GreenValueRecord);
        GreenValueRecordRepository.saveEntity(GreenValueRecord);


        RollbackRightsModel rollbackRightsModel = new RollbackRightsModel();
        rollbackRightsModel.IsSuc = true;
        rollbackRightsModel.RightsID = request.RightsID;
        rollbackRightsModel.OrderRecord = request.OrderRecord;
        return new ResultVO(rollbackRightsModel);
    }

    public Boolean expireGreenValue() {
        asyncService.asyncDo(() -> {
            var now = LocalDateTime.now();
            var listConfig = GreenValueGlobalConfigRepository.query();
            for (GreenValueGlobalConfig config : listConfig) {
                GreenValueRecord greenValueRecord = GreenValueRecord.CreateEntity(GreenValueRecord.class);
                greenValueRecord.setStatus(2);
                GreenValueRecordRepository.updateBath(createMallIdCriteria(new BaseMallIDRequest() {{
                    setMallID(config.getMallid());
                }}).and("ExpireTime").gte(now).and("Status").is(0), greenValueRecord);
            }
        });
        return true;
    }

    public Boolean initMonthCumulativelyValue() {
        asyncService.asyncDo(() -> {
            UserGreenValue userGreenValue = UserGreenValue.CreateEntity(UserGreenValue.class);
            userGreenValue.setMonthCumulativelyValue(0L);
            UserGreenValueRepository.updateBath(new Criteria(), userGreenValue);
        });
        return true;
    }


    //endregion


    //region

    /**
     * 清除数据
     *
     * @param request
     * @return
     */
    public Boolean clearData(BaseMallIDRequest request) {
        var list = UserGreenValueRepository.query();
        for (UserGreenValue userGreenValue : list) {
            if (userGreenValue.getValue() == 0) {
                continue;
            }
            var delUserGreenValue = list.stream().filter(x -> Objects.equals(x.getUserId(), userGreenValue.getUserId()) && x.getValue() == 0).findFirst();
            delUserGreenValue.ifPresent(greenValue -> UserGreenValueRepository.remove(greenValue.getId()));
        }
        return true;
    }

    public Boolean delGreenValueRecord(IdRequest request) {
        return GreenValueRecordRepository.delById(request.getId());
    }

    public Boolean delUserTaskRecord(IdRequest request) {
        return UserTaskRecordRepository.delById(request.getId());
    }

    public Boolean updateUserGreenValue(updateUserGreenValueRequest request) {
        asyncService.asyncDo(() -> {
            var list = UserGreenValueRepository.query();
            var now = LocalDateTime.now();
            var currMonthBegin = LocalDateTime.of(now.getYear(), now.getMonth(), 1, 0, 0, 0);
            var currMonthEnd = LocalDateTime.of(now.plusMonths(1).getYear(), now.plusMonths(1).getMonth(), 1, 0, 0, 0);
            for (UserGreenValue userGreenValue : list) {
                var GreenValueRecordList = GreenValueRecordRepository.query(Criteria.where("UserId").is(userGreenValue.getUserId()));
                UserGreenValue dbuserGreenValue = userGreenValue.CreateEntity();
                var sum = GreenValueRecordList.stream().filter(x->x.getStatus() == 1).mapToLong(GreenValueRecord::getValue).sum();
                dbuserGreenValue.setValue(sum > 0 ? sum : 0L);
                dbuserGreenValue.setMonthCumulativelyValue(GreenValueRecordList.stream().filter(x -> x.getValue() > 0 && x.getStatus() == 1&&x.getCollectionTime()!=null && x.getCollectionTime().isAfter(currMonthBegin) && x.getCollectionTime().isBefore(currMonthEnd)).mapToLong(GreenValueRecord::getValue).sum());
                dbuserGreenValue.setCumulativelyValue(GreenValueRecordList.stream().filter(x -> x.getValue() > 0 && x.getStatus() == 1).mapToLong(GreenValueRecord::getValue).sum());
                UserGreenValueRepository.saveEntity(dbuserGreenValue);
            }
        });
//        var userGreenValue = UserGreenValueRepository.queryOne(createMallIdCriteria(request).and("UserId").is(request.getUid()));
//        UserGreenValue dbUserGreenValue = userGreenValue.CreateEntity();
//        dbUserGreenValue.setValue((userGreenValue.getValue() + request.getValue())<=0?0:(userGreenValue.getValue() + request.getValue()));
//        dbUserGreenValue.setCumulativelyValue((userGreenValue.getCumulativelyValue() + request.getValue())<=0?0:(userGreenValue.getCumulativelyValue() + request.getValue()));
//        dbUserGreenValue.setMonthCumulativelyValue((userGreenValue.getMonthCumulativelyValue() + request.getValue())<=0?0:(userGreenValue.getMonthCumulativelyValue() + request.getValue()));
//        UserGreenValueRepository.saveEntity(dbUserGreenValue);
        return true;
    }
    //endregion

    //endregion
}
