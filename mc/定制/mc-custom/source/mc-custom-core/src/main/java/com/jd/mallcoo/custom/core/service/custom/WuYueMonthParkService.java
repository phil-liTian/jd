package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.enums.WuYueEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.exception.BizExceptionEx;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.wuyue.*;
import com.jd.mallcoo.custom.contract.dto.yidigang.PayNotifyResponse;
import com.jd.mallcoo.custom.contract.dto.yidigang.payOrderNotifyRequest;
import com.jd.mallcoo.custom.contract.response.InvoicingResponse;
import com.jd.mallcoo.custom.core.client.customserivceclient.CustomSerivceClient;
import com.jd.mallcoo.custom.core.client.invoice.InvoiceClient;
import com.jd.mallcoo.custom.core.client.invoice.dto.BusinessOrderModel;
import com.jd.mallcoo.custom.core.client.invoice.dto.CreateInvoiceOrderRequest;
import com.jd.mallcoo.custom.core.client.invoice.dto.InvoiceProjectModel;
import com.jd.mallcoo.custom.core.client.invoice.dto.QueryInvoiceOrderRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.SmsClinet;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.paycenter.ClientPay;
import com.jd.mallcoo.custom.core.client.paycenter.dto.OrderQueryRequest;
import com.jd.mallcoo.custom.core.client.paycenter.dto.PayOrderRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.SendSmsRequest;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.custom.core.repository.mongo.wuyue.*;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYApplicationFormInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYApplicationFormLogInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYCarOwnerInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYPayOrderInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.PayOrderInfo;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.text.DecimalFormat;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.Date;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 吾悦月租车服务
 *
 * @author yeshuaihui
 * @date 2022-01-14
 */
@Service
public class WuYueMonthParkService extends ServiceBase {
    @Autowired
    private WYMallManageInfoRepository wyMallManageInfoRepository;
    @Autowired
    private WYCarOwnerInfoRepository wyCarOwnerInfoRepository;
    @Autowired
    private WYApplicationFormInfoRepository wyApplicationFormInfoRepository;
    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;
    @Autowired
    private WYPayOrderInfoRepository wyPayOrderInfoRepository;
    @Autowired
    private ClientPay clientPay;

    @Autowired
    private ThirdApi thirdApi;
    @Autowired
    private InvoiceClient invoiceclient;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private SmsClinet smsClinet;

    @Autowired
    private CustomSerivceClient customSerivceClient;


    /**
     * 获取所有吾悦广场车场月租车配置
     *
     * @return
     */
    public List<WyMonthParkConfigResponse> getWyParkConfig() {
        return wyMallManageInfoRepository.query(Criteria.where("EnableMonthCar").is(true), WyMonthParkConfigResponse.class
                //                ,(a,b)->{
                //            Position position=new Position();
                //            if(a.getPosition()!=null){
                //                position.setLatitude(a.getPosition().getLatitude());
                //                position.setLongitude(a.getPosition().getLongitude());
                //            }
                //            b.setPosition(position);
                //        }

        );
    }

    /**
     * 获取所有吾悦广场车场月租车配置
     *
     * @return
     */
    public WyMonthParkConfigResponse getWyParkConfigByMallid(BaseMallIDRequest request) {
        WyMonthParkConfigResponse resp = new WyMonthParkConfigResponse();
        var entity = wyMallManageInfoRepository.queryOneByMallId(request.getMallID());
        BeanUtils.copyProperties(entity, resp);
        resp.setParkInfos(new ArrayList<>());
        for (var item : entity.getParkInfos()) {
            WYParkInfo info = new WYParkInfo();
            BeanUtils.copyProperties(item, info);
            resp.getParkInfos().add(info);
        }
        return resp;
    }


    /**
     * 根据id查询月租车场配置
     *
     * @param request
     * @return
     */
    public WyMonthParkConfigResponse getWyParkConfigById(IdRequest request) {
        WyMonthParkConfigResponse resp = new WyMonthParkConfigResponse();
        var entity = wyMallManageInfoRepository.queryById(request.getId());
        BeanUtils.copyProperties(entity, resp);
        return resp;
    }

    /**
     * 根据用户id查询用户绑定的车牌
     *
     * @param request
     * @return
     */
    public List<CardBindResponse> getUserBindCards(BaseUserIdRequest request) {
        List<CardBindResponse> result = new ArrayList<>();
        var userBindCards = wyCarOwnerInfoRepository.query(Criteria.where("UserId").is(request.getUserId()).and("MallID").is(request.getMallID()).and("BindStatus").is(WuYueEnum.WYCarBindStatusEnum.BINDER.getType()));
        var config = wyMallManageInfoRepository.queryOneByMallId(request.getMallID());

        var applyList = wyApplicationFormInfoRepository.query(Criteria.where("UserId").is(request.getUserId()).and("MallID").is(request.getMallID()));//.and("FormStatus").is(WuYueEnum.WYFormStatusEnum.PAY_SUCC.getType())
        for (var userCard : userBindCards) {
            for (var item : config.getParkInfos()) {
                var ninStatus = new ArrayList<>() {{
                    add(WuYueEnum.WYFormStatusEnum.STORAGE.getType());
                    add(WuYueEnum.WYFormStatusEnum.CANCEL.getType());
                    add(WuYueEnum.WYFormStatusEnum.REJECT.getType());
                    add(WuYueEnum.WYFormStatusEnum.AUTO_FAIL.getType());
                }};
                var applys =
                        applyList.stream().filter(x -> !ninStatus.contains(x.getFormStatus()) && userCard.getCarNum().equals(x.getCarOwnerInfo().getCarNum()) && item.getParkNum().equals(x.getParkInfo().getParkNum())).sorted(Comparator.comparing(WYApplicationFormInfo::getId)).collect(Collectors.toList());
                CardBindResponse resp = new CardBindResponse();
                resp.setId(userCard.getId());
                resp.setCarNum(userCard.getCarNum());
                resp.setOwnerName(userCard.getCarOwnerName());
                resp.setOwnerType(userCard.getCarOwnerType());
                resp.setHasParkInfo(false);
                resp.setPlateColor(userCard.getPlateColor());
                List<String> arr = new ArrayList<>() {{
                    add(item.getParkNum());
                    add(userCard.getCarNum());
                    add(userCard.getPlateColor()==null?"":userCard.getPlateColor()+"");
                }};
                var thrdResult = thirdApi.AnyMallCard(new AnyRequest("UserCarRService.userCarInfo", arr, userCard.getMallid()));
                if (thrdResult.getCode() == 1 && !StrUtil.isEmpty(thrdResult.getData())) {
                    List<MonCardInfo> monCardinfo = thrdResult.getFormatData(List.class, MonCardInfo.class);
                    if (!monCardinfo.isEmpty()) {
                        resp.setHasParkInfo(true);
                        var start = monCardinfo.get(monCardinfo.size() - 1).getValidstarttime();
                        var end = monCardinfo.get(monCardinfo.size() - 1).getValidendtime();
                        resp.setEffectiveDate(start);
                        resp.setInvalidDate(end);
                        if (!StrUtil.isEmpty(start) && !StrUtil.isEmpty(end)) {
                            String format = "yyyy-MM-dd HH:mm:ss";
                            var startTime = DateTimeUtil.getLocalDateTimeFromStr(start, format);
                            var endTime = DateTimeUtil.getLocalDateTimeFromStr(end, format);
                            if (endTime.isBefore(LocalDateTime.of(LocalDateTime.now().toLocalDate(), LocalTime.MIN))) {
                                resp.setEffectiveDate("");
                                resp.setInvalidDate("");
                            } else {
                                resp.setMonthlyTime(DateTimeUtil.monthDiff(startTime, endTime));
                            }
                        }
                    }
                } else {
                    throw new BizException(thrdResult.getCode(), thrdResult.getMessage());
                }
                if (!applys.isEmpty()) {
                    for (var x : applys) {
                        if (x.getFormStatus().equals(WuYueEnum.WYFormStatusEnum.CAN_PAY.getType())) {
                            if (DateTimeUtil.diffDate(x.getExamineTime(), LocalDateTime.now(), 1) >= 24) {
                                x = x.CreateEntity();
                                x.setFormStatus(WuYueEnum.WYFormStatusEnum.AUTO_FAIL.getType());
                                wyApplicationFormInfoRepository.saveEntity(x);
                                continue;
                            }
                        }

                        if (x.getExamineStatus().equals(WuYueEnum.WYExamineStatusEnum.EXAMINING.getType()) || x.getFormStatus().equals(WuYueEnum.WYFormStatusEnum.CAN_PAY.getType())) {
                            resp.setExaminingApplyId(x.getId());
                        }
                    }
                }
                if (applys.stream().filter(x -> x.getFormStatus().equals(WuYueEnum.WYFormStatusEnum.PAY_SUCC.getType())).count() > 0) {
                    resp.setHasOrder(true);
                    resp.setMonthlyRule(applys.get(applys.size() - 1).getMonthlyRule());
                    resp.setApplyId(applys.get(applys.size() - 1).getId());
                } else {
                    resp.setHasOrder(false);
                }
                result.add(resp);
            }
        }
        return result;
    }

    /**
     * 验证车牌是否被绑定
     *
     * @param request
     * @return
     */
    public ValidateBindData getValidateBindData(CardValidateRequest request) {
        var bind = wyCarOwnerInfoRepository.queryOne(Criteria.where("MallID").is(request.getMallID()).and("CarNum").is(request.getCarNum()).and("BindStatus").is(WuYueEnum.WYCarBindStatusEnum.BINDER.getType()));
        if (bind != null) {
            var apply =
                    wyApplicationFormInfoRepository.queryOne(Criteria.where("CarOwnerInfo.CarNum").is(request.getCarNum()).and("MallID").is(request.getMallID()).and("ExamineStatus").is(WuYueEnum.WYExamineStatusEnum.EXAMINE_SUCC.getValue()));
            var bindResult = new ValidateBindData(true, bind.getCarOwnerName());
            if (apply != null) {
                bindResult.setBegin(apply.getEffectiveDate());
                bindResult.setEnd(apply.getInvalidDate());
            }
            return bindResult;
        }
        return null;
    }

    /**
     * 绑定车牌
     *
     * @param request
     * @return
     */
    public BindCardNoResponse bindCardNo(BindCardNoRequest request) {
        BindCardNoResponse result = new BindCardNoResponse();
        var validateRequest = new CardValidateRequest();
        BeanUtils.copyProperties(request, validateRequest);
        var validata = getValidateBindData(validateRequest);
        if (validata != null) {
            throw new BizExceptionEx(-1, "车牌已被绑定", validata);
        }
        var CarOwnerPhonelength =
                wyCarOwnerInfoRepository.count(Criteria.where("CarOwnerPhone").is(request.getCarOwnerPhone()).and("MallID").is(request.getMallID()).and("BindStatus").is(WuYueEnum.WYCarBindStatusEnum.BINDER.getType()));
        if (CarOwnerPhonelength > 0) {
            throw new BizException(0, "手机号已经使用过，请更换手机号");
        }
        var mallConfig = wyMallManageInfoRepository.queryOneByMallId(request.getMallID());
        if (mallConfig == null) {
            throw new BizException(0, "未找到车场配置");
        }
        if (!mallConfig.getEnableMonthCar()) {
            throw new BizException(0, "商场未启用月租车功能");
        }
        var count = wyCarOwnerInfoRepository.count(Criteria.where("MallID").is(request.getMallID()).and("BindStatus").is(WuYueEnum.WYCarBindStatusEnum.BINDER.getType()).and("UserId").is(request.getUserId()));
        if (mallConfig.getMaxBindCarOwner() <= count) {
            throw new BizException(0, "已超过商场配置绑定最大数量");
        }
        var userData = getCurrUser(request);
        WYCarOwnerInfo entity = WYCarOwnerInfo.CreateEntity(WYCarOwnerInfo.class);
        copyProperties(request, entity);
        entity.setCarNum(request.getCarNum());
        entity.setUserNickName(userData.getNickName());
        entity.setPhone(userData.getMobile());
        entity.setUserId(userData.getID());
        entity.setBindStatus(WuYueEnum.WYCarBindStatusEnum.BINDER.getType());
        entity.setBindTime(LocalDateTime.now());
        entity.setPlateColor(request.getPlateColor());
        entity = wyCarOwnerInfoRepository.saveEntity(entity);
        result.setId(entity.getId());
        result.setOk(true);
        return result;
    }

    /**
     * 创建申请单
     *
     * @param request
     * @return
     */
    public Long createApply(CreateApplyRequest request) {
        var userData = getCurrUser(request);
        var bindCard = wyCarOwnerInfoRepository.queryById(request.getBindCardId());
        if (bindCard == null) {
            throw new BizException(0, "未找到绑定信息");
        }
        var oldentity = wyApplicationFormInfoRepository.queryOne(Criteria.where("MallID").is(request.getMallID()).
                and("CarOwnerInfo._id").is(bindCard.getId()).
                and("UserId").is(request.getUserId()).
                and("FormType").is(request.getApplyType()).
                and("ExamineStatus").is(WuYueEnum.WYExamineStatusEnum.STORAGE.getType()));
        if (oldentity != null && oldentity.getCarOwnerInfo().getId() == bindCard.getId()) {
            WYApplicationFormInfo entitiy = oldentity.CreateEntity();
            entitiy.setHasParkInfo(request.getHasParkInfo());
            entitiy.setCarOwnerInfo(bindCard);
            wyApplicationFormInfoRepository.saveEntity(entitiy);
            return oldentity.getId();
        }
        WYApplicationFormInfo entity = WYApplicationFormInfo.CreateEntity(WYApplicationFormInfo.class);
        entity.setHasParkInfo(request.getHasParkInfo());
        entity.initCurr(request.getMallID());
        entity.setCarOwnerInfo(bindCard);
        entity.setUserId(request.getUserId());
        var formId = autoIncrementedRepository.getNextCode("XCWY", 100000, "WYApplicationFormInfo", "FormId", "000000000000");
        entity.setFormId(formId);
        if (request.getForce()) {
            entity.setFormType(0);
        } else {
            entity.setFormType(request.getApplyType());
        }
        entity.setFormStatus(WuYueEnum.WYFormStatusEnum.STORAGE.getType());
        var logs = entity.getLogInfoList();
        logs.add(new WYApplicationFormLogInfo(formId, "用户创建申请单", userData.getUserName(), request.getUserId()));
        entity.setLogInfoList(logs);
        entity = wyApplicationFormInfoRepository.saveEntity(entity);
        return entity.getId();
    }

    /**
     * 提交申请单
     *
     * @param request
     * @return
     */
    public Boolean submitApply(SubmitApplyRequest request) {
        var apply = wyApplicationFormInfoRepository.queryById(request.getId());
        if (apply == null) {
            throw new BizException(0, "未找到申请单");
        }
        if (!apply.getUserId().equals(request.getUserId())) {
            throw new BizException(0, "当前用户与申请单不匹配");
        }
        var config = wyMallManageInfoRepository.queryOneByMallId(request.getMallID());
        if (config == null) {
            throw new BizException(0, "商场配置信息");
        }
        var parkInfo = config.getParkInfos().stream().filter(x -> request.getParkId().equals(x.getParkId())).findFirst().get();
        if (parkInfo == null) {
            throw new BizException(0, "未找到车场信息");
        }
        List<Integer> status = new ArrayList<>();
        status.add(WuYueEnum.WYFormStatusEnum.STORAGE.getType());
        status.add(WuYueEnum.WYFormStatusEnum.AUTO_FAIL.getType());
        status.add(WuYueEnum.WYFormStatusEnum.CANCEL.getType());
        status.add(WuYueEnum.WYFormStatusEnum.REJECT.getType());
        status.add(WuYueEnum.WYFormStatusEnum.PAYSUCC_NOPUSH.getType());
        var EXAMININGCount = wyApplicationFormInfoRepository.count(Criteria.where("CarOwnerInfo._id").is(apply.getCarOwnerInfo()).and("ExamineStatus").in(new ArrayList<>() {{
            add(WuYueEnum.WYExamineStatusEnum.EXAMINING.getType());
            add(WuYueEnum.WYFormStatusEnum.CAN_PAY.getType());
        }}));
        if (EXAMININGCount > 0) {
            throw new BizException(0, "当前已存在未完成的申请单");
        }
        var userApply = wyApplicationFormInfoRepository.query(Criteria.where("CarOwnerInfo._id").is(apply.getCarOwnerInfo().getId()).and("FormStatus").nin(status));
        for (var x : userApply) {
            if (x.getFormStatus().equals(WuYueEnum.WYFormStatusEnum.CAN_PAY.getType())) {
                if (DateTimeUtil.diffDate(x.getExamineTime(), LocalDateTime.now(), 1) >= 24) {
                    x = x.CreateEntity();
                    x.setFormStatus(WuYueEnum.WYFormStatusEnum.AUTO_FAIL.getType());
                    wyApplicationFormInfoRepository.saveEntity(x);
                    continue;
                }
            }
            if ((x.getInvalidDate().isAfter(request.getEffectiveDate()) || x.getInvalidDate().isAfter(request.getInvalidDate())) && x.getParkInfo().getParkId().equals(request.getParkId())) {
                throw new BizException(0, "当前已存在生效申请");
            }
        }

        //
        //        if (userApply.stream().filter(x -> (x.getInvalidDate().isAfter(request.getEffectiveDate()) || x.getInvalidDate().isAfter(request.getInvalidDate()))&&x.getParkInfo().getParkId().equals(request
        //        .getParkId())).count() > 0) {
        //            throw new BizException(0, "当前已存在生效申请");
        //        }

        var userData = getCurrUser(request);
        WYApplicationFormInfo entity = apply.CreateEntity();
        BeanUtils.copyProperties(request, entity);
        entity.setParkInfo(parkInfo);
        entity.setRemark(request.getRemark());
        apply.getLogInfoList().add(new WYApplicationFormLogInfo(apply.getFormId(), "用户提交申请单", userData.getUserName(), userData.getID()));
        entity.setLogInfoList(apply.getLogInfoList());
        entity.setFormOrderTime(LocalDateTime.now());
        entity.setExamineStatus(WuYueEnum.WYExamineStatusEnum.EXAMINING.getType());
        entity.setFormStatus(WuYueEnum.WYFormStatusEnum.EXAMINING.getType());
        wyApplicationFormInfoRepository.saveEntity(entity);
        return true;
    }

    /**
     * 申请记录
     *
     * @param request
     * @return
     */
    public Pager<GetApplyRecordResponse> getApplyRecord(GetApplyRecordRequest request) {
        List<Integer> statuss = new ArrayList<>();
        statuss.add(-1);
        var where = Criteria.where("UserId").is(request.getUserId()).and("MallID").is(request.getMallID());
        if (!StrUtil.isEmpty(request.getCardNo())) {
            where.and("CarOwnerInfo.CarNum").is(request.getCardNo());
        }
        if (request.getStatus() > -1) {
            where.and("ExamineStatus").is(request.getStatus());
        } else {
            if (request.getStatus() == -3) {
                statuss.add(0);
            }
            where.and("ExamineStatus").nin(statuss);
        }
        return wyApplicationFormInfoRepository.getPage(request.getPageModel(), where, GetApplyRecordResponse.class, "", (x, y) -> {
            y.setCarNum(x.getCarOwnerInfo().getCarNum());
            if (x.getPayOrderInfoList() != null && x.getPayOrderInfoList().stream().filter(k -> k.getPayStatus().equals(WuYueEnum.WYPayStatusEnum.PAY_SUCC.getType())).count() > 0) {
                y.setPay(true);
            } else {
                y.setPay(false);
            }
        });
    }

    /**
     * 申请单详情
     *
     * @param request
     * @return
     */
    public GetApplyByIdResponse getApplyById(IdRequest request) {
        var entity = wyApplicationFormInfoRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "未找到申请单信息");
        }
        if (!entity.getUserId().equals(LoginUtil.getUserId())) {
            throw new BizException(0, "非法访问订单详情");
        }
        GetApplyByIdResponse result = new GetApplyByIdResponse();
        BeanUtils.copyProperties(entity, result);
        result.setPay(false);
        if (entity.getParkInfo() != null) {
            result.setParkName(entity.getParkInfo().getParkName());
            result.setParkId(entity.getParkInfo().getParkId());
        }
        if (entity.getPayOrderInfoList() != null && !entity.getPayOrderInfoList().isEmpty()) {
            boolean needUpdate = false;
            for (var info : entity.getPayOrderInfoList()) {
                if (info.getPayStatus().equals(WuYueEnum.WYPayStatusEnum.PAY_SUCC.getType())) {
                    result.setPay(true);
                }
                if (java.time.Duration.between(info.getCreateTime(), LocalDateTime.now()).toMinutes() >= 15 && info.getPayStatus().equals(WuYueEnum.WYPayStatusEnum.PAYING.getType())) {
                    info.setExpire(true);
                    info.setPayStatus(WuYueEnum.WYPayStatusEnum.INVALID.getType());
                    WYPayOrderInfo temp = info.CreateEntity();
                    temp.setExpire(true);
                    temp.setPayStatus(WuYueEnum.WYPayStatusEnum.INVALID.getType());
                    wyPayOrderInfoRepository.saveEntity(temp);
                    needUpdate = true;
                }
            }
            if (needUpdate) {
                WYApplicationFormInfo temp = entity.CreateEntity();
                temp.setPayOrderInfoList(entity.getPayOrderInfoList());
                wyApplicationFormInfoRepository.saveEntity(temp);
            }
            var payOrder = entity.getPayOrderInfoList().stream().filter(x -> !x.getExpire() && x.getPayStatus().equals(WuYueEnum.WYPayStatusEnum.PAYING.getType())).findFirst();
            if (!payOrder.isEmpty()) {
                if (payOrder.get() != null) {
                    result.setPayOrderInfo(new WYPayOrderInfoResponse());
                    BeanUtils.copyProperties(payOrder.get(), result.getPayOrderInfo());
                }
            }
        }
        WYCarOwnerInfoResponse card = new WYCarOwnerInfoResponse();
        BeanUtils.copyProperties(entity.getCarOwnerInfo(), card);
        result.setCarOwnerInfo(card);
        return result;
    }

    /**
     * 支付
     *
     * @param request
     * @return
     */
    public PayOfApplyResponse payOfApply(PayOfApplyRequest request) {
        var entity = wyApplicationFormInfoRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "未找到申请单信息");
        }
        if (!entity.getUserId().equals(LoginUtil.getUserId())) {
            throw new BizException(0, "非法访问订单详情");
        }
        var userData = getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        DecimalFormat df = new DecimalFormat("0.00");
        if (entity.getPayOrderInfoList() == null) {
            entity.setPayOrderInfoList(new ArrayList<>());
        }
        for (var info : entity.getPayOrderInfoList()) {
            if (java.time.Duration.between(info.getCreateTime(), LocalDateTime.now()).toMinutes() >= 15) {
                info.setExpire(true);
            }
        }
        var payinfo = entity.getPayOrderInfoList().stream().filter(x -> !x.getExpire() && x.getPayStatus().equals(WuYueEnum.WYPayStatusEnum.PAYING.getType())).findFirst();

        WYPayOrderInfo wyPayOrderInfo = WYPayOrderInfo.CreateEntity(WYPayOrderInfo.class);

        if (payinfo.isEmpty()) {
            var OrderNo = "";
            OrderNo = autoIncrementedRepository.getNextCode("XCWYYZC", 100000, "WYPayOrderInfo", "OrderNo", "000000000000");
            wyPayOrderInfo.setOrderNo(OrderNo);
            wyPayOrderInfo.setUserId(request.getUserId());
            wyPayOrderInfo.setApplyId(entity.getId());
            wyPayOrderInfo.setExpire(false);
            wyPayOrderInfo.setPayOrderTime(LocalDateTime.now());
            wyPayOrderInfo.setPayTotalAmount(entity.getTotalMonthlyPrice());
            wyPayOrderInfo.setPayStatus(WuYueEnum.WYPayStatusEnum.PAYING.getType());
            wyPayOrderInfo.setFormId(entity.getFormId());
            wyPayOrderInfo.setCarNum(entity.getCarOwnerInfo().getCarNum());
            wyPayOrderInfo.setMonthlyTime(entity.getMonthlyTime());
            wyPayOrderInfo.setMonthlyPrice(entity.getMonthlyPrice());
            wyPayOrderInfo.setMallid(entity.getMallid());
            wyPayOrderInfo = wyPayOrderInfoRepository.saveEntity(wyPayOrderInfo);
        } else {
            wyPayOrderInfo = payinfo.get();
        }
        if(entity.getTotalMonthlyPrice().doubleValue()<=0D) {
            throw new BizException(0, "不支持的支付金额,请联系商场调整规则。");
        }

        var payResult = clientPay.createOrder(new PayOrderRequest(wyPayOrderInfo.getOrderNo(), entity.getTotalMonthlyPrice(), entity.getMallid(), String.format("吾悦月租车-%s-支付%s", entity.getCarOwnerInfo().getCarNum(),
                df.format(entity.getTotalMonthlyPrice().doubleValue())), entity.getUserId(), 15, 26, request.getCallbackUrl().replace("{applyId}", entity.getId() + "").replace("{orderId}", wyPayOrderInfo.getId() + "")));


        WYApplicationFormInfo dbentity = entity.CreateEntity();
        entity.getLogInfoList().add(new WYApplicationFormLogInfo(entity.getFormId(), "用户发起支付", userData.getUserName(), userData.getID()));
        dbentity.setLogInfoList(entity.getLogInfoList());
        dbentity.setPayOrderInfoList(entity.getPayOrderInfoList());
        var dbwyPayOrderInfo = wyPayOrderInfo.CreateEntity(WYPayOrderInfo.class);
        dbwyPayOrderInfo.setId(wyPayOrderInfo.getId());
        dbwyPayOrderInfo.setPayOrderNum(payResult.getData().PayOrderId);
        dbwyPayOrderInfo = wyPayOrderInfoRepository.saveEntity(dbwyPayOrderInfo);
        if (payinfo.isEmpty()) {
            BeanUtils.copyProperties(wyPayOrderInfo, dbwyPayOrderInfo);
            dbwyPayOrderInfo.setPayOrderNum(payResult.getData().PayOrderId);
            entity.getPayOrderInfoList().add(dbwyPayOrderInfo);
        }
        wyApplicationFormInfoRepository.saveEntity(dbentity);
        return new PayOfApplyResponse(entity.getId(), dbwyPayOrderInfo.getOrderNo(), payResult.getData().PayOrderId, entity.getTotalMonthlyPrice());
    }

    /**
     * 推送线下车场失败时给商场管理员发短信消息
     * @param mallid
     * @param carNo
     * @param errorMsg
     */
    public void NotifyError(Long mallid,String carNo,String errorMsg){
        asyncService.asyncDo(() -> {
            var mall = wyMallManageInfoRepository.queryOneByMallId(mallid);
            for (String mobile : mall.getNotifyPhones()) {
                smsClinet.Send(new SendSmsRequest(mallid, mobile, null, String.format("%s的包月订单推送车场失败，原因为%s，请进入车场系统处理后重新推送", carNo, errorMsg), 0, "w3wp", 1));
            }
        });
    }
    /**
     * 支付通知
     *
     * @param request
     * @return
     */
    public PayNotifyResponse yzcPayOrderNotify(payOrderNotifyRequest request) {
        var Payorder = wyPayOrderInfoRepository.queryOne(Criteria.where("OrderNo").is(request.getOrderNo()));
        if (Payorder == null) {
            return new PayNotifyResponse(0, "支付订单不存在");
        }
        WYPayOrderInfo dbpayOrder = Payorder.CreateEntity();
        if (Payorder.getPayStatus().equals(WuYueEnum.WYPayStatusEnum.PAY_SUCC.getType())) {
            return new PayNotifyResponse(1);
        }
        if (!Payorder.getPayStatus().equals(WuYueEnum.WYPayStatusEnum.PAYING.getType())) {
            return new PayNotifyResponse(0, "订单状态有误");
        }
        var entity = wyApplicationFormInfoRepository.queryById(Payorder.getApplyId());

        var payState = clientPay.orderStateQuery(new OrderQueryRequest(entity.getMallid(), Payorder.getOrderNo()));
        if (payState.getCode() != 1) {
            WYApplicationFormInfo dbentity = entity.CreateEntity();
            var msg = String.format("支付单号:%s支付中心支付单不存在", request.getPayOrderId());
            entity.getLogInfoList().add(new WYApplicationFormLogInfo(entity.getFormId(), msg, "支付中心通知", 0L));
            dbentity.setLogInfoList(entity.getLogInfoList());
            entity.getPayOrderInfoList().forEach(x -> {
                if (x.getOrderNo().equals(payState.getData().PayOrderId)) {
                    x.setPayStatus(WuYueEnum.WYPayStatusEnum.PAY_FAIL.getType());
                }
            });
            dbentity.setPayOrderInfoList(entity.getPayOrderInfoList());

            wyApplicationFormInfoRepository.saveEntity(dbentity);
            return new PayNotifyResponse(0, msg);
        }
        if (payState.getData() == null || payState.getData().PayOrderState != 3) {
            var msg = String.format("支付单号:%s支付中心支付单未支付成功", request.getPayOrderId());
            entity.getLogInfoList().add(new WYApplicationFormLogInfo(entity.getFormId(), msg, "支付中心通知", 0L));
            entity.getPayOrderInfoList().forEach(x -> {
                if (x.getPayOrderNum().equals(payState.getData().PayOrderId)) {
                    x.setPayStatus(WuYueEnum.WYPayStatusEnum.PAY_FAIL.getType());
                }
            });
            WYApplicationFormInfo dbentity = entity.CreateEntity();
            dbentity.setLogInfoList(entity.getLogInfoList());
            dbentity.setPayOrderInfoList(entity.getPayOrderInfoList());
            wyApplicationFormInfoRepository.saveEntity(dbentity);
            return new PayNotifyResponse(0, msg);
        }
        Payorder.setPayStatus(WuYueEnum.WYPayStatusEnum.PAY_SUCC.getType());
        Payorder.setTransactionId(payState.getData().TransactionId);
        Payorder.setPayTime(DateTimeUtil.getLocalDateTimeFromStr(payState.getData().PaymentTime.replace("T", " ").replace("+08:00", ""), ""));
        dbpayOrder.setPayStatus(WuYueEnum.WYPayStatusEnum.PAY_SUCC.getType());
        dbpayOrder.setTransactionId(payState.getData().TransactionId);
        dbpayOrder.setPayTime(DateTimeUtil.getLocalDateTimeFromStr(payState.getData().PaymentTime.replace("T", " ").replace("+08:00", ""), ""));

        if (!entity.getHasParkInfo()) {
            entity.getLogInfoList().add(new WYApplicationFormLogInfo(entity.getFormId(), "新申请月租车支付成功", "支付中心通知", 0L));
            List<String> arr = new ArrayList<>() {{
                add(entity.getParkInfo().getParkNum());
                add(entity.getCarOwnerInfo().getCarOwnerName());
                add(entity.getCarOwnerInfo().getCarNum());
                add(entity.getCarOwnerInfo().getCarOwnerPhone());
                add(entity.getEffectiveDate().format(DateTimeFormatter.ofPattern("yyyy-MM-dd")));
                add(entity.getInvalidDate().format(DateTimeFormatter.ofPattern("yyyy-MM-dd")));
                add(entity.getUserGroupId() + "");
                add(entity.getMonthlyRuleId() + "");
                add(entity.getTotalMonthlyPrice() + "");
                add(entity.getTotalMonthlyPrice() + "");
                add(entity.getCarOwnerInfo().getPlateColor()==null?"":entity.getCarOwnerInfo().getPlateColor()+"");
            }};
            var thrdResult = thirdApi.AnyMallCard(new AnyRequest("UserCarRService.addUserCar0", arr, entity.getMallid()));
            entity.setFormStatus(WuYueEnum.WYFormStatusEnum.PAY_SUCC.getType());
            if (thrdResult.getCode() == 1) {
                entity.getLogInfoList().add(new WYApplicationFormLogInfo(entity.getFormId(), "通知车场成功", "支付中心通知", 0L));
                entity.setPushStatus(WuYueEnum.WYPushStatusEnum.PUSH_SUCC.getType());
                Payorder.setPushStatus(WuYueEnum.WYPushStatusEnum.PUSH_SUCC.getType());
                dbpayOrder.setPushStatus(WuYueEnum.WYPushStatusEnum.PUSH_SUCC.getType());
            } else {
                entity.getLogInfoList().add(new WYApplicationFormLogInfo(entity.getFormId(), "通知车场失败", "支付中心通知", 0L));
                entity.setFormStatus(WuYueEnum.WYFormStatusEnum.PAYSUCC_NOPUSH.getType());
                entity.setPushStatus(WuYueEnum.WYPushStatusEnum.PUSH_FAIL.getType());
                Payorder.setPushStatus(WuYueEnum.WYPushStatusEnum.PUSH_FAIL.getType());
                dbpayOrder.setPushStatus(WuYueEnum.WYPushStatusEnum.PUSH_FAIL.getType());
                NotifyError(Payorder.getMallid(),Payorder.getCarNum(),thrdResult.getMessage());
            }
        }
        if (entity.getHasParkInfo()) {
            entity.getLogInfoList().add(new WYApplicationFormLogInfo(entity.getFormId(), "续费月租车支付成功", "支付中心通知", 0L));
            List<String> arr = new ArrayList<>() {{
                add(entity.getParkInfo().getParkNum());
                add(entity.getCarOwnerInfo().getCarNum());
                add(entity.getCarOwnerInfo().getCarOwnerPhone());
                add(entity.getEffectiveDate().format(DateTimeFormatter.ofPattern("yyyy-MM-dd")));
                add(entity.getInvalidDate().format(DateTimeFormatter.ofPattern("yyyy-MM-dd")));
                add(entity.getTotalMonthlyPrice() + "");
                add(entity.getTotalMonthlyPrice() + "");
                add(entity.getCarOwnerInfo().getPlateColor()==null?"":entity.getCarOwnerInfo().getPlateColor()+"");
            }};
            if (entity.getEffectiveMode() == WuYueEnum.WYEffectiveMode.PRO_MONTH.getType()) {
                arr = new ArrayList<>() {{
                    add(entity.getParkInfo().getParkNum());
                    add(entity.getCarOwnerInfo().getCarNum());
                    add(entity.getCarOwnerInfo().getCarOwnerPhone());
                    add("");
                    add(entity.getInvalidDate().format(DateTimeFormatter.ofPattern("yyyy-MM-dd")));
                    add(entity.getTotalMonthlyPrice() + "");
                    add(entity.getTotalMonthlyPrice() + "");
                    add(entity.getCarOwnerInfo().getPlateColor()==null?"":entity.getCarOwnerInfo().getPlateColor()+"");
                }};
            }

            var thrdResult = thirdApi.AnyMallCard(new AnyRequest("UserCarRService.upUserCar", arr, entity.getMallid()));
            entity.setFormStatus(WuYueEnum.WYFormStatusEnum.PAY_SUCC.getType());
            if (thrdResult.getCode() == 1) {
                entity.getLogInfoList().add(new WYApplicationFormLogInfo(entity.getFormId(), "通知车场成功", "支付中心通知", 0L));
                entity.setPushStatus(WuYueEnum.WYPushStatusEnum.PUSH_SUCC.getType());
                Payorder.setPushStatus(WuYueEnum.WYPushStatusEnum.PUSH_SUCC.getType());
                dbpayOrder.setPushStatus(WuYueEnum.WYPushStatusEnum.PUSH_SUCC.getType());
            } else {
                entity.getLogInfoList().add(new WYApplicationFormLogInfo(entity.getFormId(), "通知车场失败", "支付中心通知", 0L));
                entity.setFormStatus(WuYueEnum.WYFormStatusEnum.PAYSUCC_NOPUSH.getType());
                entity.setPushStatus(WuYueEnum.WYPushStatusEnum.PUSH_FAIL.getType());
                Payorder.setPushStatus(WuYueEnum.WYPushStatusEnum.PUSH_FAIL.getType());
                dbpayOrder.setPushStatus(WuYueEnum.WYPushStatusEnum.PUSH_FAIL.getType());
                NotifyError(Payorder.getMallid(),Payorder.getCarNum(),thrdResult.getMessage());
            }

        }
        entity.getPayOrderInfoList().forEach(item -> {
            if (item.getId() == Payorder.getId()) {
                BeanUtils.copyProperties(Payorder, item);
            }
        });
        WYApplicationFormInfo dbentity = entity.CreateEntity();
        dbentity.setLogInfoList(entity.getLogInfoList());
        dbentity.setPayOrderInfoList(entity.getPayOrderInfoList());
        dbentity.setPushStatus(entity.getPushStatus());
        dbentity.setFormStatus(entity.getFormStatus());
        wyApplicationFormInfoRepository.saveEntity(dbentity);
        wyPayOrderInfoRepository.saveEntity(dbpayOrder);

        return new PayNotifyResponse(1);

    }

    /**
     * 取消支付订单
     *
     * @param request
     * @return
     */
    public Boolean cancelPay(IdRequest request) {
        var entity = wyApplicationFormInfoRepository.queryById(request.getId());
        if (entity.getPayOrderInfoList() != null && !entity.getPayOrderInfoList().isEmpty()) {
            var logs = entity.getLogInfoList();
            logs.add(new WYApplicationFormLogInfo(entity.getFormId(), "用户取消支付订单", "", request.getUserId()));
            for (var info : entity.getPayOrderInfoList()) {
                WYPayOrderInfo temp = info.CreateEntity();
                if (info.getPayStatus().equals(WuYueEnum.WYPayStatusEnum.PAYING.getType())) {
                    if (java.time.Duration.between(info.getCreateTime(), LocalDateTime.now()).toMinutes() >= 15) {
                        info.setExpire(true);
                        temp.setExpire(true);
                        info.setPayStatus(WuYueEnum.WYPayStatusEnum.INVALID.getType());
                        temp.setPayStatus(WuYueEnum.WYPayStatusEnum.INVALID.getType());
                    } else {
                        info.setPayStatus(WuYueEnum.WYPayStatusEnum.CANCEL.getType());
                        temp.setPayStatus(WuYueEnum.WYPayStatusEnum.CANCEL.getType());
                    }
                }
                wyPayOrderInfoRepository.saveEntity(temp);
            }
            WYApplicationFormInfo temp = entity.CreateEntity();
            temp.setPayOrderInfoList(entity.getPayOrderInfoList());
            temp.setLogInfoList(logs);
            wyApplicationFormInfoRepository.saveEntity(temp);
            return true;
        } else {
            throw new BizException(0, "未找到支付订单");
        }
    }

    /**
     * 取消订单
     *
     * @param request
     * @return
     */
    public Boolean cancelApply(IdRequest request) {
        var entity = wyApplicationFormInfoRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "未找到申请单信息");
        }
        if (entity.getFormStatus() != WuYueEnum.WYFormStatusEnum.EXAMINING.getType() && entity.getFormStatus() != WuYueEnum.WYFormStatusEnum.CAN_PAY.getType()) {
            throw new BizException(0, "当前申请单无法取消");
        }
        if (entity.getExamineStatus() != WuYueEnum.WYExamineStatusEnum.EXAMINING.getType() && entity.getExamineStatus() != WuYueEnum.WYExamineStatusEnum.EXAMINE_SUCC.getType()) {
            throw new BizException(0, "当前申请单已被处理");
        }
        if (!entity.getUserId().equals(LoginUtil.getUserId())) {
            throw new BizException(0, "非法访问订单详情");
        }
        var logs = entity.getLogInfoList();
        logs.add(new WYApplicationFormLogInfo(entity.getFormId(), "用户取消申请单", "", request.getUserId()));
        entity = entity.CreateEntity();
        entity.setExamineStatus(WuYueEnum.WYExamineStatusEnum.CANCEL.getType());
        entity.setFormStatus(WuYueEnum.WYFormStatusEnum.CANCEL.getType());
        entity.setLogInfoList(logs);
        wyApplicationFormInfoRepository.saveEntity(entity);
        return true;
    }

    /**
     * 重新申请
     *
     * @param request
     * @return
     */
    public Long reshApply(IdRequest request) {
        var entity = wyApplicationFormInfoRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "未找到申请单信息");
        }
        if (entity.getFormStatus() != WuYueEnum.WYFormStatusEnum.REJECT.getType()) {
            throw new BizException(0, "当前申请单无法重新申请");
        }
        if (entity.getExamineStatus() != WuYueEnum.WYExamineStatusEnum.REJECT.getType()) {
            throw new BizException(0, "当前申请单无法重新申请");
        }
        if (!entity.getUserId().equals(LoginUtil.getUserId())) {
            throw new BizException(0, "非法访问订单详情");
        }
        var oldentity =
                wyApplicationFormInfoRepository.queryOne(Criteria.where("MallID").is(request.getMallID()).and("CarOwnerInfo.CarNum").is(entity.getCarOwnerInfo().getCarNum()).and("UserId").is(request.getUserId()).and(
                        "ExamineStatus").is(WuYueEnum.WYExamineStatusEnum.STORAGE.getType()));
        if (oldentity != null) {
            return oldentity.getId();
        }
        var newEntity = WYApplicationFormInfo.CreateEntity(WYApplicationFormInfo.class);
        BeanUtils.copyProperties(entity, newEntity);
        newEntity.setUpdator(null);
        newEntity.setUpdatorId(0);
        newEntity.setUpdateTime(null);
        newEntity.setCreateTime(null);
        newEntity.setCreator(null);
        newEntity.setCreatorId(0);
        newEntity.setId(0);
        var formId = autoIncrementedRepository.getNextCode("XCWY", 100000, "WYApplicationFormInfo", "FormId", "000000000000");
        newEntity.setFormId(formId);
        newEntity.setExamineStatus(WuYueEnum.WYExamineStatusEnum.STORAGE.getType());
        newEntity.setExamineTime(null);
        newEntity.setRejectReason(null);
        newEntity.setExaminePerson(null);
        newEntity.setUserGroupId(null);
        newEntity.setUserGroup(null);
        newEntity.setMonthlyRuleId(null);
        newEntity.setMonthlyRule(null);
        newEntity.setMonthlyPrice(null);
        newEntity.setFormStatus(WuYueEnum.WYFormStatusEnum.STORAGE.getType());
        newEntity.setPayOrderInfoList(new ArrayList<>());
        newEntity.setPushStatus(null);
        newEntity.setLogInfoList(new ArrayList<>());
        newEntity.getLogInfoList().add(new WYApplicationFormLogInfo(formId, "用户基于" + entity.getFormId() + "申请单发起重新申请", getCurrUser(request).getUserName(), entity.getUserId()));
        newEntity = wyApplicationFormInfoRepository.saveEntity(newEntity);
        return newEntity.getId();
    }

    /**
     * 编辑申请单
     *
     * @param request
     * @return
     */
    public CreateApplyResponse editApply(IdRequest request) {
        var entity = wyApplicationFormInfoRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "未找到申请单信息");
        }
        if (entity.getExamineStatus() != null) {
            throw new BizException(0, "审批单无法修改");
        }
        if (entity.getFormStatus() != WuYueEnum.WYFormStatusEnum.STORAGE.getType()) {
            throw new BizException(0, "审批单无法修改");
        }
        if (!entity.getUserId().equals(LoginUtil.getUserId())) {
            throw new BizException(0, "非法访问订单详情");
        }
        CreateApplyResponse result = new CreateApplyResponse();
        BeanUtils.copyProperties(entity, result);
        return result;
    }

    /**
     * 支付记录
     *
     * @param request
     * @return
     */
    public List<ParkOrderResponse> payOrderbyApplyId(IdRequest request) {
        var entity = wyApplicationFormInfoRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "未找到申请单信息");
        }
        if (!entity.getExamineStatus().equals(WuYueEnum.WYExamineStatusEnum.EXAMINE_SUCC.getType())) {
            throw new BizException(0, "当前审批单未审核通过");
        }
        if (!entity.getUserId().equals(LoginUtil.getUserId())) {
            throw new BizException(0, "非法访问订单详情");
        }
        List<ParkOrderResponse> result = new ArrayList<>();
        for (var item : entity.getPayOrderInfoList()) {
            ParkOrderResponse r = new ParkOrderResponse();
            BeanUtils.copyProperties(item, r);
            result.add(r);
        }
        return result;
    }


    /**
     * 根据id查询绑定车辆信息
     *
     * @param request
     * @return
     */
    public CardDetailResponse cardDetail(IdRequest request) {
        WYCarOwnerInfo entity =
                wyCarOwnerInfoRepository.queryOne(Criteria.where("MallID").is(request.getMallID()).and(DBConsts.ID).is(request.getId()).and("UserId").is(request.getUserId()).and("BindStatus").is(WuYueEnum.WYCarBindStatusEnum.BINDER.getType()));
        if (entity == null) {
            throw new BizException(0, "未找到车主车辆信息");
        }
        CardDetailResponse result = new CardDetailResponse();
        BeanUtils.copyProperties(entity, result);
        return result;
    }

    /**
     * 编辑车辆信息
     *
     * @param request
     * @return
     */
    public Boolean editCard(EditCardRequest request) {
        WYCarOwnerInfo entity =
                wyCarOwnerInfoRepository.queryOne(Criteria.where("MallID").is(request.getMallID()).and(DBConsts.ID).is(request.getId()).and("UserId").is(request.getUserId()).and("BindStatus").is(WuYueEnum.WYCarBindStatusEnum.BINDER.getType()));
        if (entity == null) {
            throw new BizException(0, "未找到车主车辆信息");
        }
        entity = entity.CreateEntity();
        BeanUtils.copyProperties(request, entity);
        wyCarOwnerInfoRepository.saveEntity(entity);
        return true;
    }

    /**
     * 解绑车辆
     *
     * @param request
     * @return
     */
    public Boolean unbindCard(IdRequest request) {
        WYCarOwnerInfo entity =
                wyCarOwnerInfoRepository.queryOne(Criteria.where("MallID").is(request.getMallID()).and("UserId").is(request.getUserId()).and("BindStatus").is(WuYueEnum.WYCarBindStatusEnum.BINDER.getType()).and(DBConsts.ID).is(request.getId()));
        if (entity == null) {
            throw new BizException(0, "未找到车主车辆信息");
        }
        if (!entity.getUserId().equals(request.getUserId())) {
            throw new BizException(0, "非法修改车主信息");
        }
        entity = entity.CreateEntity();
        entity.setBindStatus(WuYueEnum.WYCarBindStatusEnum.NO_BIND.getType());
        entity.setUnBindName(getCurrUser(request).getUserName());
        entity.setUnBindTime(LocalDateTime.now());
        wyCarOwnerInfoRepository.saveEntity(entity);
        return true;
    }

    /**
     * 支付订单
     *
     * @param request
     * @return
     */
    public Pager<ParkOrderResponse> payOrderList(PayOrderListRequest request) {
        var where = Criteria.where("UserId").is(request.getUserId()).and("MallID").is(request.getMallID());
        if (request.getStatus() >= 0) {
            where.and("PayStatus").is(request.getStatus());
        }
        if (request.getStatus() == -1) {
            where.and("PayStatus").ne(WuYueEnum.WYPayStatusEnum.PAYING.getType());
        }
        return wyPayOrderInfoRepository.getPage(request.getPageModel(), where, ParkOrderResponse.class, "");
    }

    /**
     * 支付订单详情
     *
     * @param request
     * @return
     */
    public PayOrderDetailResponse payOrderDetail(IdRequest request) {
        var entity = wyPayOrderInfoRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "未找到支付订单");
        }
        var applyEntity = wyApplicationFormInfoRepository.queryOne(Criteria.where("FormId").is(entity.getFormId()));
        if (applyEntity == null) {
            throw new BizException(0, "未找到申请单信息");
        }
        PayOrderDetailResponse result = new PayOrderDetailResponse();
        BeanUtils.copyProperties(entity, result);
        BeanUtils.copyProperties(applyEntity, result);
        return result;
    }

    /**
     * 开票
     *
     * @param request
     * @return
     */
    public InvoicingResponse invoicing(InvoicingRequest request) {
        var orders = wyPayOrderInfoRepository.queryById(request.getMallID(), request.getOrderIds());
        if (orders.size() != request.getOrderIds().size()) {
            throw new BizException(0, "部分订单未找到");
        }
        if (orders.stream().filter(x -> x.getPayStatus() != WuYueEnum.WYPayStatusEnum.PAY_SUCC.getType()).count() > 0) {
            throw new BizException(0, "部分订单支付成功");
        }
        var config = wyMallManageInfoRepository.queryOneByMallId(request.getMallID());

        if (config == null) {
            throw new BizException(0, "未找到配置");
        }
        if (!config.getSupportInvoicing()) {
            throw new BizException(0, "不支持开票");
        }
        BigDecimal TotalAmount = new BigDecimal(0);
        List<BusinessOrderModel> ordermodels = new ArrayList<>();
        for (var x : orders) {
            if (!StrUtil.isEmpty(x.getInvoiceNo())) {
                var queryInvoiceResult = invoiceclient.queryInvoiceOrder(new QueryInvoiceOrderRequest(x.getMallid(), x.getInvoiceNo()));
                if (queryInvoiceResult.getCode() == 1) {
                    if (queryInvoiceResult.getData().InvoiceStatus == 1 || queryInvoiceResult.getData().InvoiceStatus == 2 || queryInvoiceResult.getData().InvoiceStatus == 3) {
                        asyncService.asyncDo(() -> {
                            var invoiceOrders = wyPayOrderInfoRepository.query(Criteria.where("InvoiceNo").is(x.getInvoiceNo()));
                            for (var orderinvoice : invoiceOrders) {
                                orderinvoice = orderinvoice.CreateEntity();
                                orderinvoice.setInvaiceStatus(queryInvoiceResult.getData().InvoiceStatus);
                                wyPayOrderInfoRepository.saveEntity(orderinvoice);
                            }

                        });

                        throw new BizException(0, String.format("订单:%s已申请", x.getFormId()));
                    }
                } else {
                    throw new BizException(0, String.format("订单：%s已申请", x.getFormId()));

                }
            }
            TotalAmount = TotalAmount.add(x.getPayTotalAmount());
            ordermodels.add(new BusinessOrderModel(x.getOrderNo(), x.getPayOrderNum(), ""));
        }
        List<InvoiceProjectModel> invoiceConfigs = new ArrayList<>();
        invoiceConfigs.add(new InvoiceProjectModel(config.getGoodsName(), config.getGoodsCode(), config.getGoodsClassCode(), 1, TotalAmount.doubleValue(), TotalAmount.doubleValue() * 100,
                (double) (Double.parseDouble(config.getRate()) / 100)));
        var businessOrderNo = autoIncrementedRepository.getNextCode("WUYUEYZC", 1000000, PayOrderInfo.class.getName(), "WYBusinessOrderNo", "000000000000000");

        CreateInvoiceOrderRequest invoiceOrderRequest = new CreateInvoiceOrderRequest(request.getMallID(), orders.get(0).getUserId(), 4, orders.size(), (int) (TotalAmount.doubleValue() * 100), ordermodels,
                invoiceConfigs, request.getReturnUrl(), businessOrderNo, 20, LocalDateTime.now());


        var invoiceOrder = invoiceclient.createInvoiceOrder(invoiceOrderRequest);
        if (invoiceOrder.getCode() != 1) {
            throw new BizException(invoiceOrder.getCode(), invoiceOrder.getMessage());
        } else {
            for (var order : orders) {
                order = order.CreateEntity();
                order.setInvoiceNo(invoiceOrder.getData().InvoiceOrderNo);
                order.setInvaiceStatus(1);
                wyPayOrderInfoRepository.saveEntity(order);
            }
        }
        return new InvoicingResponse(invoiceOrder.getData().InvoiceOrderNo, invoiceOrder.getData().BusinessOrderNo, invoiceOrder.getData().ReturnUrl);

    }


    public Boolean noticeReviewer() {
        asyncService.asyncDo(()->{
            var list = wyMallManageInfoRepository.query(Criteria.where("EnableMonthCar").is(true).and("EnableMessageNotify").is(true));
            for (var item : list) {
                var applyCount = wyApplicationFormInfoRepository.count(Criteria.where("MallID").is(item.getMallid()).and("ExamineStatus").is(WuYueEnum.WYExamineStatusEnum.EXAMINING.getType()));
                if (applyCount > 0) {
                    for (var mobile : item.getNotifyPhones()) {
                        smsClinet.Send(new SendSmsRequest(item.getMallid(), mobile, null, item.getNotifyContent().replace("${Count}", applyCount + ""), 0, "w3wp", 1));
                    }
                }
            }
        });
        return true;
    }

    public Boolean testnoticeReviewer() {
        var data = customSerivceClient.noticeReviewer();

        return data.getData();
    }

    public Boolean change() {
        return wyMallManageInfoRepository.changeKey(Criteria.where("BizStatus").is(1));
    }


}
