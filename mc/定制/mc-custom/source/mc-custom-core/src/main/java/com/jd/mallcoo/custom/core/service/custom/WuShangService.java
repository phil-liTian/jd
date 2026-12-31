package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.StatusRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQBonusChangeModel;
import com.jd.mallcoo.custom.contract.base.mq.MQSendCouponRequest;
import com.jd.mallcoo.custom.contract.dto.wushang.*;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.ByBusinessIDRequest;
import com.jd.mallcoo.custom.core.client.coupon.dto.GetMyCouponListParam;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.gift.GiftClient;
import com.jd.mallcoo.custom.core.client.gift.dto.GiftOrderDetailByRefIDRequest;
import com.jd.mallcoo.custom.core.client.park.ClientPark;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.tuan.ClientTuan;
import com.jd.mallcoo.custom.core.client.tuan.dto.QueryOrderRequest;
import com.jd.mallcoo.custom.core.client.tuan.dto.QueryRefundOrderRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.core.client.user.dto.PostUserRequest;
import com.jd.mallcoo.custom.core.client.user.dto.ProvincialAreasModel;
import com.jd.mallcoo.custom.core.client.user.dto.UserPostCModel;
import com.jd.mallcoo.custom.core.repository.mongo.wushang.*;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.wushang.WSActivityCode;
import com.jd.mallcoo.custom.pojo.mongo.custom.wushang.WSBonusChange;
import com.jd.mallcoo.custom.pojo.mongo.custom.wushang.WSMISCouponRecord;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@Service
public class WuShangService extends ServiceBase {

    @Autowired
    private WSMISCouponConfigRepository wsmisCouponConfigRepository;

    @Autowired
    private WSBonusChangeRepository wsBonusChangeRepository;

    @Autowired
    private ThirdApi thirdApi;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private ClientTuan clientTuan;
    @Autowired
    private ClientCoupon clientCoupon;
    @Autowired
    private ClientPark clientPark;
    @Autowired
    private GiftClient giftClient;
    @Autowired
    private WSMISCouponRecordRepository wsmisCouponRecordRepository;
    @Autowired
    private AsyncService asyncService;

    @Autowired
    private WSCardScheduleConfigRepository wsCardScheduleConfigRepository;
    @Autowired
    private WSActivityCodeRepository wsActivityCodeRepository;
    @Autowired
    private RedisUtils redisTemplate;

    public Boolean sendMISCoupon(MQSendCouponRequest request) {
        var hasDeal =  redisTemplate.getLock("CustomMQSwitchWS:"+request.MallID+"_"+request.VCode,request.VCode,1000*60*5L);
        if(!hasDeal){
            return true;
        }

        var mappingConfig = wsmisCouponConfigRepository.queryOne(Criteria.where("RuleNo").is(request.RuleNo).and("MallID").is(request.MallID));
        if (mappingConfig != null) {
            var mallcard = clientUser.getMallCard(new GetMallCardRequest(request.MallID, request.UserID, null, null));
            if (mallcard.getCode() == 1) {
                WSMISCouponRecord couponRecord = WSMISCouponRecord.CreateEntity(WSMISCouponRecord.class);
                couponRecord.setMallCouponName(request.Name);
                couponRecord.setRuleNo(request.RuleNo);
                couponRecord.setvCode(request.VCode);
                couponRecord.setMobile(mallcard.getData().getMobile());
                couponRecord.setRefId(mallcard.getData().getRefID());
                couponRecord.setMisCouponName(mappingConfig.getMisCouponName());
                couponRecord.setMisCouponCode(mappingConfig.getMisCouponCode());
                couponRecord.setSendTime(LocalDateTime.now());
                couponRecord.setStatus(0);
                couponRecord.setTraceID(request.TraceID);
                couponRecord.setMallid(request.MallID);
                try {
                    var WS_FromOrgIdConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest("WS_FromOrgId", request.MallID));
                    String WS_FromOrgId = "102";
                    if (WS_FromOrgIdConfig.getCode() == 1) {
                        WS_FromOrgId = WS_FromOrgIdConfig.getData().getConfigValue();
                    }
                    CouponIssueVTDTO sendRequest = new CouponIssueVTDTO();
                    sendRequest.setMemberId(mallcard.getData().getRefID());
                    sendRequest.setOccuredAt(WS_FromOrgId);
                    sendRequest.setOccuredTime(LocalDateTime.now());
                    sendRequest.setOrgCode(WS_FromOrgId);
                    sendRequest.setOwnerActivity("猫酷触发发券");
                    sendRequest.setTerminal("猫酷");
                    sendRequest.setTransId(request.TraceID);
                    sendRequest.setLines(new ArrayList<>() {
                        {
                            add(new CouponIssueVTDTO.IssueLine() {
                                {
                                    setAmount(mappingConfig.getAmount());
                                    setCode(request.VCode);
                                    setCategoryCode(mappingConfig.getMisCouponCode());
                                    setCount(1);
                                }
                            });
                        }
                    });
                    var sendResp = thirdApi.AnyMallCard(new AnyRequest("CouponIssue", new ArrayList<>() {
                        {
                            add(JsonUtil.obj2String(sendRequest));
                        }
                    }, request.MallID));
                    if (sendResp.getCode() == 1) {
                        couponRecord.setStatus(1);
                        return true;
                    } else {
                        couponRecord.setStatus(2);
                        throw new BizException(sendResp.getCode(), sendResp.getMessage());
                    }
                } finally {
                    wsmisCouponRecordRepository.saveEntity(couponRecord);
                }
            } else {
                return false;
            }
        }
        return true;
    }

    protected int trcode(Integer BonusAction) {
        int trcode = 4;
        switch (BonusAction) {
            case 9:
                trcode = 18;
                break;
            case 15:
                trcode = 17;
                break;
            case 18:
                trcode = 19;
                break;
            case 6:
            case 8:
                trcode = 7;
                break;
            case 13:
                trcode = 8;
                break;
            case 7:
                trcode = 9;
                break;
            case 12:
                trcode = 23;
                break;
            default:
                break;
        }
        return trcode;
    }

    public Boolean wsMQBonusChange(MQBonusChangeModel request) {
        var hasDeal =  redisTemplate.getLock("CustomMQSwitchWS:"+request.MallID+"_"+request.EventID,request.EventID,1000*60*5L);
        if(!hasDeal){
            throw  new BizException(0,"请勿重复提交了");
        }
        var WS_MQBonusChange = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest("WS_MQBonusChange", request.MallID));
        if (WS_MQBonusChange.getCode() == 1 && "1".equals(WS_MQBonusChange.getData().getConfigValue())) {
            WSBonusChange entity = WSBonusChange.CreateEntity(WSBonusChange.class);
            entity.setBonusAction(request.BonusAction);
            DateTimeFormatter simpleDateFormat = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
            var time = request.CreateTime;
            time = time.replaceAll("T", " ").replaceAll("\\.\\d+", "").replaceAll("\\+08:00", "");
            entity.setBonusTime(LocalDateTime.parse(time, simpleDateFormat));
            entity.setAfterBonus(request.AfterBonus);
            entity.setCardNo(request.CardNo);
            entity.setDesc(request.Desc);
            entity.setEventID(request.EventID);
            entity.setGetBonus(request.GetBonus);
            entity.setStatus(0);
            entity.setRefID(request.RefID);
            entity.setUserID(request.UserID);
            entity.setMallid(request.MallID);
            wsBonusChangeRepository.saveEntity(entity);
        }
        return true;
    }

    public Boolean updatePointExchange() {
        asyncService.asyncDo(() -> {
            var list = wsBonusChangeRepository.query(
                    Criteria.where("Status").is(0)
                            .and("UpdateTime").gt(LocalDateTime.now().minusDays(3))
                            .lt(LocalDateTime.now()));
            for (var item : list) {
                var mallcardData = clientUser.getMallCard(new GetMallCardRequest() {
                    {
                        setMallID(item.getMallid());
                        setUserID(item.getUserID());
                    }
                });
                // 更新时间(不论处理结果)
                try {
                    HashMap<String, Object> updateFields = new HashMap<>();
                    updateFields.put("UpdateTime",LocalDateTime.now());
                    wsBonusChangeRepository.updateFieldsById(item.getId(), updateFields);
                } catch (Exception e) {
                    // 异常不做处理
                    // logger.warn("武商积分回流",e);
                }

                WSBonusChange temp = item.CreateEntity();
                String errormsg = "";
                Integer errorcode = 0;
                if (mallcardData.getCode() != 1) {
                    errormsg = mallcardData.getMessage();
                    errorcode = mallcardData.getCode();
                }
                String otherno = mallcardData.getData().getRefID();
                String othernotype = "5";
                String billdate = item.getBonusTime().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"));
                String type = trcode(item.getBonusAction()) + "";
                String point = item.getGetBonus() + "";
                String saleid = item.getRefID();
                String cno = item.getMallid() + item.getRefID().replace("tde_park0", "") + item.getBonusAction();
                String posno = "mallcoo";
                String billno = "mallcoo";
                String actCode = "";
                String actName = "";
                String actType = "";
                String cashamt = "0";
                List<HashMap<String, String>> objList = new ArrayList<>();
                //            String starttime = "";
                //            String endtime = "";
                //            String exchangecode = "";
                //            String exchangename = "";
                //            String exchangeamt = "";
                String status = "1";
                if (item.getGetBonus() > 0) {
                    status = "2";
                }
                var where = createMallIdCriteria(new BaseMallIDRequest() {
                    {
                        setMallID(item.getMallid());
                    }
                });
                WSActivityCode wsActivityCodeMapping = null;
                switch (item.getBonusAction()) {
                    case 1010:// 积分抵团购
                    case 2023:// 积分抵团购退货
                        where.and("Type").is(1);
                        if (item.getGetBonus() > 0) {
                            var tuanOrderInfo = clientTuan.QueryRefundOrder(new QueryRefundOrderRequest() {{
                                setMallId(item.getMallid());
                                setUserId(item.getUserID());
                                setRefundOrderId(item.getRefID());
                            }});
                            if (tuanOrderInfo.getCode() == 1) {
                                cashamt = tuanOrderInfo.getData().getCash() + "";
                                where.and("MpActivityId").is(tuanOrderInfo.getData().getTuanId());
                                wsActivityCodeMapping = wsActivityCodeRepository.queryOne(where);
                                if (wsActivityCodeMapping == null) {
                                    errormsg = String.format("未配置团购:%s", tuanOrderInfo.getData().getTuanId());
                                    errorcode = 0;
                                } else {
                                    if (wsActivityCodeMapping.getCouponConfig() == null) {
                                        errormsg = String.format("未配置团购:%s未配置券价值", tuanOrderInfo.getData().getTuanId());
                                        errorcode = 0;
                                    }
                                    var couponData = clientCoupon.ByBusinessIDs(new ByBusinessIDRequest() {{
                                        setMallid(item.getMallid());
                                        setBusinessIDList(tuanOrderInfo.getData().getRefundOrderItemList().stream().map(x -> x.getOrderItemId()).collect(Collectors.toList()));
                                    }});
                                    if (couponData.getCode() == 1) {
                                        for (var ignored : couponData.getData().getGetCouponListByBusinessIDsDic().keySet()) {
                                            for (var couponinfo : couponData.getData().getGetCouponListByBusinessIDsDic().get(ignored)) {
                                                var config = wsActivityCodeMapping.getCouponConfig().stream().filter(x -> x.getCouponId().equals(couponinfo.getCouponRuleID())).findFirst();
                                                if (config.isEmpty()) {
                                                    errormsg += String.format("团购未配置券【%s】价值\n", couponinfo.getName());
                                                    errorcode = 0;
                                                } else {
                                                    HashMap<String, String> dic = new HashMap<>();
                                                    String exchangecode = config.get().getRuleNo();
                                                    if (exchangecode.startsWith("WSMZ") || exchangecode.startsWith("WSYE")) {
                                                        exchangecode = config.get().getRuleNo().substring(2).substring(0, config.get().getRuleNo().length() - 14);
                                                    }
                                                    dic.put("exchangecode", exchangecode);
                                                    dic.put("exchangename", couponinfo.getName());
                                                    dic.put("exchangeamt", config.get().getPrice() + "");
                                                    dic.put("exchangeid", couponinfo.getvCode());
                                                    objList.add(dic);
                                                }
                                            }
                                        }
                                    } else {
                                        errormsg = couponData.getMessage();
                                        errorcode = couponData.getCode();
                                    }
                                }
                            }
                        } else {
                            var tuanOrderInfo = clientTuan.QueryOrder(new QueryOrderRequest() {{
                                setOrderId(item.getRefID());
                                setMallId(item.getMallid());
                                setUserId(item.getUserID());
                            }});
                            if (tuanOrderInfo.getCode() == 1) {
                                cashamt = tuanOrderInfo.getData().getPayCash() + "";
                                where.and("MpActivityId").is(tuanOrderInfo.getData().getTuanId());
                                wsActivityCodeMapping = wsActivityCodeRepository.queryOne(where);
                                if (wsActivityCodeMapping == null) {
                                    errormsg = String.format("未配置团购:%s", tuanOrderInfo.getData().getTuanName());
                                    errorcode = 0;
                                } else {
                                    if (wsActivityCodeMapping.getCouponConfig() == null) {
                                        errormsg = String.format("未配置团购:%s未配置券价值", tuanOrderInfo.getData().getTuanName());
                                        errorcode = 0;
                                    }
                                    var couponData = clientCoupon.ByBusinessIDs(new ByBusinessIDRequest() {{
                                        setMallid(item.getMallid());
                                        setBusinessIDList(tuanOrderInfo.getData().getOrderDetailList().stream().map(x -> x.getOrderDetailId()).collect(Collectors.toList()));
                                    }});
                                    if (couponData.getCode() == 1) {
                                        for (var ignored : couponData.getData().getGetCouponListByBusinessIDsDic().keySet()) {
                                            for (var couponinfo : couponData.getData().getGetCouponListByBusinessIDsDic().get(ignored)) {
                                                var config = wsActivityCodeMapping.getCouponConfig().stream().filter(x -> x.getCouponId().equals(couponinfo.getCouponRuleID())).findFirst();
                                                if (config.isEmpty()) {
                                                    errormsg += String.format("团购未配置券【%s】价值\n", couponinfo.getName());
                                                    errorcode = 0;
                                                } else {
                                                    HashMap<String, String> dic = new HashMap<>();
                                                    String exchangecode = config.get().getRuleNo();
                                                    if (exchangecode.startsWith("WSMZ") || exchangecode.startsWith("WSYE")) {
                                                        exchangecode = config.get().getRuleNo().substring(2).substring(0, config.get().getRuleNo().length() - 14);
                                                    }
                                                    dic.put("exchangecode", exchangecode);
                                                    dic.put("exchangename", couponinfo.getName());
                                                    dic.put("exchangeamt", config.get().getPrice() + "");
                                                    dic.put("exchangeid", couponinfo.getvCode());
                                                    objList.add(dic);
                                                }
                                            }
                                        }
                                    } else {
                                        errormsg = couponData.getMessage();
                                        errorcode = couponData.getCode();
                                    }
                                }
                            } else {
                                errormsg = tuanOrderInfo.getMessage();
                                errorcode = tuanOrderInfo.getCode();
                            }
                        }
                        break;
                    case 1009:// 积分抵停车费
                        where.and("Type").is(3);
                        where.and("End").gte(LocalDateTime.now()).and("Begin").lte(LocalDateTime.now());
                        wsActivityCodeMapping = wsActivityCodeRepository.queryOne(where);
                        if (wsActivityCodeMapping == null) {
                            errormsg = String.format("未找到当前时间的车场配置");
                            errorcode = 0;
                        } else {
                            HashMap<String, String> dic = new HashMap<>();
                            dic.put("exchangecode", item.getRefID().substring(0, item.getRefID().length() - 1));
                            dic.put("exchangename", item.getDesc());
                            dic.put("exchangeamt", wsActivityCodeMapping.getWorth() * item.getGetBonus() + "");
                            dic.put("exchangeid", item.getRefID().substring(0, item.getRefID().length() - 1));
                            objList.add(dic);
                            //                         clientPark.GetOrderInfo(new GetOrderInfoRequest(){{
                            //                             setMallID(item.getMallid());
                            //                             setOrderTradeNo(item.getRefID().substring(0,item.getRefID().length()-1));
                            //                         }});
                        }
                        break;
                    case 1000:// 礼品兑换
                    case 21:// 礼品兑换退还
                        where.and("Type").is(2);
                        var giftdata = giftClient.GiftOrderDetailByRefID(new GiftOrderDetailByRefIDRequest() {{
                            setMallid(item.getMallid());
                            setUserId(item.getUserID());
                            setRefId(item.getRefID());
                            setType(1);
                        }});
                        if (giftdata.Code == 1) {
                            cashamt = giftdata.Data.getPayMoney() + "";
                            where.and("MpActivityId").is(giftdata.Data.getGiftID());
                            wsActivityCodeMapping = wsActivityCodeRepository.queryOne(where);
                            if (wsActivityCodeMapping == null) {
                                errormsg = String.format("未配置礼品:%s", giftdata.Data.getGiftName());
                                errorcode = 0;
                            } else {
                                if (!StrUtil.isEmpty(wsActivityCodeMapping.getCrmactcode())) {
                                    type = "14";
                                }
                                if (giftdata.Data.getCouponList() == null || giftdata.Data.getCouponList().size() == 0) {
                                    errormsg = String.format("礼品订单中未获取到券信息:%s", giftdata.Data.getGiftName());
                                    errorcode = 0;
                                } else {

                                    var giftCoupons = clientCoupon.getMyCouponList(new GetMyCouponListParam() {{
                                        MallID = item.getMallid();
                                        UserID = item.getUserID();
                                        VCodeList = giftdata.Data.getCouponList().stream().map(x -> x.getvCode()).collect(Collectors.toList());
                                        MinID = 0L;
                                        PageSize = 100;
                                        PlatformTypeList = new ArrayList<>() {{
                                            add(1);
                                            add(3);
                                            add(5);
                                            add(6);
                                        }};
                                    }});
                                    if (giftCoupons.getCode() == 1 && giftCoupons.getData() != null) {
                                        for (var giftcoupon : giftCoupons.getData()) {
                                            var config = wsActivityCodeMapping.getCouponConfig().stream().filter(x -> giftcoupon.RuleNo.equals(x.getRuleNo())).findFirst();
                                            if (config.isEmpty()) {
                                                errormsg += String.format("积分换礼未配置券【%s】价值\n", giftcoupon.VCode);
                                                errorcode = 0;
                                            } else {
                                                HashMap<String, String> dic = new HashMap<>();

                                                String exchangecode = config.get().getRuleNo();
                                                if (exchangecode.startsWith("WSMZ") || exchangecode.startsWith("WSYE")) {
                                                    exchangecode = config.get().getRuleNo().substring(2).substring(0, config.get().getRuleNo().length() - 14);
                                                }
                                                dic.put("exchangecode", exchangecode);
                                                dic.put("exchangename", config.get().getRuleName());
                                                dic.put("exchangeamt", config.get().getPrice() + "");
                                                dic.put("exchangeid", giftcoupon.VCode);
                                                objList.add(dic);
                                            }
                                        }
                                    } else {
                                        errormsg += String.format("查询券列表异常【%s】", giftCoupons.getMessage());
                                        errorcode = 0;
                                    }
                                }


                            }
                        } else {
                            errormsg = giftdata.Message;
                            errorcode = giftdata.Code;
                        }
                        break;
                    default:
                        break;
                }
                if (wsActivityCodeMapping != null) {
                    actCode = wsActivityCodeMapping.getCrmactcode();
                    actName = wsActivityCodeMapping.getCrmactname();
                    actType = wsActivityCodeMapping.getCrmacttype();
                    //                starttime = wsActivityCodeMapping.getCrmstartdate() + wsActivityCodeMapping.getCrmstarttime();
                    //                endtime = wsActivityCodeMapping.getCrmenddate() + wsActivityCodeMapping.getCrmendtime();
                }
                String finalActCode = actCode;
                String finalActName = actName;
                String finalActType = actType;
                String finalStatus = status;
                String finalCashamt = cashamt;
                String finalType = type;
                //            String finalStarttime = starttime;
                //            String finalEndtime = endtime;

                if (!StrUtil.isBlank(errormsg)) {
                    temp.setErrorMsg(errormsg);
                    temp.setCode(errorcode);
                    wsBonusChangeRepository.saveEntity(temp);
                    continue;
                }
                var res = thirdApi.AnyMallCard(new AnyRequest() {
                    {
                        setMallID(item.getMallid());
                        setMethod("updatePointExchange");
                        setArgs(new ArrayList<>() {
                            {
                                add(otherno);
                                add(othernotype);
                                add(billdate);
                                add(finalType);
                                add(point);
                                add(cno);
                                add(saleid);
                                add(posno);
                                add(billno);
                                add(finalActCode);
                                add(finalActName);
                                add(finalActType);
                                add(JsonUtil.obj2String(objList));
                                add(finalStatus);
                                add(finalCashamt);
                                //                            add(finalStarttime);
                                //                            add(finalEndtime);
                                //                            add(exchangecode);
                                //                            add(exchangename);
                                //                            add(exchangeamt);
                            }
                        });
                    }
                });
                if (res.getCode() != 1) {
                    temp.setErrorMsg(res.getMessage());
                    temp.setCode(res.getCode());
                    wsBonusChangeRepository.saveEntity(temp);
                } else {
                    temp.setStatus(1);
                    temp.setErrorMsg(res.getMessage());
                    temp.setCode(res.getCode());
                    wsBonusChangeRepository.saveEntity(temp);
                }
            }
        });
        return true;
    }

    public Boolean changeWSBonusChange(StatusRequest request) {
        var entity = wsBonusChangeRepository.queryById(request.getId());
        if (entity != null) {
            entity = entity.CreateEntity();
            entity.setStatus(request.getStatus());
            wsBonusChangeRepository.saveEntity(entity);
            return true;
        }
        return false;
    }

    public MemRebateListResponse getMemRebateList(BaseUserIdRequest request) {
        var user = getMallcard(request);
        var thrdData = thirdApi.AnyMallCard(new AnyRequest() {
            {
                setMallID(request.getMallID());
                setMethod("getMemRebateList");
                setArgs(new ArrayList<>() {
                    {
                        add(user.getMobile());
                        add("3");
                    }
                });
            }
        });
        if (thrdData.getCode() != 1) {
            throw new BizException(thrdData.getCode(), thrdData.getMessage());
        }
        return thrdData.getFormatData(MemRebateListResponse.class);
    }

    public MemBranchListResponse getMemBranchList(BaseUserIdRequest request) {
        var user = getMallcard(request);
        var thrdData = thirdApi.AnyMallCard(new AnyRequest() {
            {
                setMallID(request.getMallID());
                setMethod("getMemBranchList");
                setArgs(new ArrayList<>() {
                    {
                        add(user.getMobile());
                        add("3");
                    }
                });
            }
        });
        if (thrdData.getCode() != 1) {
            throw new BizException(thrdData.getCode(), thrdData.getMessage());
        }
        return thrdData.getFormatData(MemBranchListResponse.class);
    }

    public SaleInfoListResponse getSaleInfo(SaleInfoRequest request) {
        var user = getMallcard(request);
        var thrdData = thirdApi.AnyMallCard(new AnyRequest() {
            {
                setMallID(request.getMallID());
                setMethod("getSaleInfo");
                setArgs(new ArrayList<>() {
                    {
                        add(user.getMobile());
                        add("3");
                        add(request.getBegin().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")));
                        add(request.getEnd().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")));
                        add(request.getPageModel().getPageIndex() + "");
                        add(request.getPageModel().getPageSize() + "");
                    }
                });
            }
        });
        if (thrdData.getCode() != 1) {
            throw new BizException(thrdData.getCode(), thrdData.getMessage());
        }
        return thrdData.getFormatData(SaleInfoListResponse.class);
    }

    public String groupamt(BaseUserIdRequest request) {
        var user = getMallcard(request);
        var thrdData = thirdApi.AnyMallCard(new AnyRequest() {
            {
                setMallID(request.getMallID());
                setMethod("groupamt");
                setArgs(new ArrayList<>() {
                    {
                        add(user.getRefID());
                    }
                });
            }
        });
        if (thrdData.getCode() != 1) {
            throw new BizException(thrdData.getCode(), thrdData.getMessage());
        }
        return thrdData.getData();
    }

    public Integer getBoundCode(GetMemberByMobileOpenRequest request) {
        var thrdData = thirdApi.AnyMallCard(new AnyRequest() {
            {
                setMallID(request.getMallID());
                setMethod("GetMemberByMobileOpen");
                setArgs(new ArrayList<>() {
                    {
                        add(request.getMobile());
                    }
                });
            }
        });
        if (thrdData.getCode() != 1) {
            throw new BizException(thrdData.getCode(), thrdData.getMessage());
        }
        var data = JsonUtil.string2Obj(thrdData.getData(), GetMemberByMobileOpenResponse.class);
        return data.getBound();
    }

    public Boolean bindCardOpen(BindCardOpenRequest request) {
        Map<String, String> map = new HashMap<>();
        map.put("Remark1", request.getMobile());
        map.put("UserName", request.getUserName());
        map.put("Remark2", "身份证");
        map.put("Remark3", request.getIdCard());
        map.put("Gender", "" + request.getGender());
        map.put("Birthday", request.getBirthday());
        map.put("Address", request.getAddress());
        map.put("ProvincialAreas", JsonUtil.obj2String(new ProvincialAreasModel() {{
            Province = request.getProvince();
            City = request.getCity();
            Districts = request.getDistricts();
        }}));
        var updateResp = clientUser.postUser(new PostUserRequest() {{
            setUserPostCModel(new UserPostCModel() {{
                setMallID(request.getMallID());
                setMobile(request.getMobile());
                setOpenID(request.getOpenId());
            }});
            setUserInfo(JsonUtil.obj2String(map));
        }});

        if (updateResp.getCode() != 1) {
            throw new BizException(updateResp.getCode(), updateResp.getMessage());
        }
        return true;
    }

    public ScheduleConfigResponse getCardScheduleConfig(IdRequest request) {
        var config = wsCardScheduleConfigRepository.queryOneByMallId(request.getMallID());
        if (config == null) {
            throw new BizException(0, "未添加配置");
        }
        var cardConfig = config.getScheduleConfigs().stream().filter(x -> x.getCardId() == request.getId()).findFirst();
        if (cardConfig.isEmpty()) {
            throw new BizException(0, "传入的卡等级id未匹配到");
        }
        ScheduleConfigResponse resp = new ScheduleConfigResponse();

        BeanUtils.copyProperties(cardConfig.get(), resp);
        return resp;
    }


    public CouponChangeResponse CouponChange_angjie(CouponChangeRequest request) {
        var resp = thirdApi.AnyMallCard(new AnyRequest("CouponChange_new", new ArrayList<>() {
            {
                add(JsonUtil.obj2String(request.getCoupon()));
            }
        }, request.getMallID()));
        return resp.getFormatData(CouponChangeResponse.class);
    }

    public AJQueryCarResponse AJQueryCar(BaseUserIdRequest request) {
        var mallcard = getCurrUserCard(request);
        var resp = thirdApi.AnyMallCard(new AnyRequest("AJQueryCar", new ArrayList<>() {
            {
                add(mallcard.getRefID());
            }
        }, request.getMallID()));
        return resp.getFormatData(AJQueryCarResponse.class);
    }

    public AJUpdateCarResponse AJUpdateCar(AJUpdateCarRequest request) {
        var mallcard = getCurrUserCard(request);
        var resp = thirdApi.AnyMallCard(new AnyRequest("AJUpdateCar", new ArrayList<>() {
            {
                add(mallcard.getRefID());
                add(request.getStrType());
                add(request.getStrOriCarNo());
                add(request.getStrNewCarNo());
            }
        }, request.getMallID()));
        if (resp.getCode() != 1) {
            throw new BizException(0, resp.getMessage());
        }
        return resp.getFormatData(AJUpdateCarResponse.class);
    }

}
