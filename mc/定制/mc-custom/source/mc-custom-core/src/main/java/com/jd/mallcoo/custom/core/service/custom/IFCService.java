package com.jd.mallcoo.custom.core.service.custom;

import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ReduceFeeStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.*;
import com.jd.mallcoo.custom.contract.dto.ifc.StafferCardDto;
import com.jd.mallcoo.custom.contract.dto.ifc.StafferInfoDto;
import com.jd.mallcoo.custom.contract.request.ifc.ConfirmVenueRequest;
import com.jd.mallcoo.custom.contract.request.ifc.GetVenueOrderRequest;
import com.jd.mallcoo.custom.contract.request.ifc.StafferResignRequest;
import com.jd.mallcoo.custom.contract.response.ifc.VenueDetailModelResponse;
import com.jd.mallcoo.custom.contract.response.ifc.VenueModelResponse;
import com.jd.mallcoo.custom.contract.response.ifc.VenueOrderModelResponse;
import com.jd.mallcoo.custom.core.client.thirdapi.SmsClinet;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.SendSmsRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.BonusPostRequest;
import com.jd.mallcoo.custom.core.client.user.dto.ModifyVipBonusRevokeRequest;
import com.jd.mallcoo.custom.core.client.user.dto.UpdateMallCardRequest;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ifc.IFCStafferRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ifc.IFCVenueManagementRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ifc.IFCVenueOrderRepository;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifc.IFCStaffer;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifc.IFCVenueManagement;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifc.IFCVenueOrder;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class IFCService extends ServiceBase {

    @Autowired
    private IFCVenueManagementRepository ifcVenueManagementRepository;

    @Autowired
    private IFCVenueOrderRepository ifcVenueOrderRepository;

    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    @Autowired
    private AsyncService asyncService;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private SmsClinet smsClinet;

    private static final Logger logger = LoggerFactory.getLogger(IFCService.class);

    private List<List<Long>> splitArr(List<Long> array, int num) {
        long count = array.stream().count() % num == 0 ? array.stream().count() / num : array.stream().count() / num + 1;
        List<List<Long>> arrayList = new ArrayList<>();
        for (int i = 0; i < count; i++) {
            int index = i * num;
            List<Long> list = new ArrayList<>();
            int j = 0;
            while (j < num && index < array.stream().count()) {
                list.add(array.get(index++));
                j++;
            }
            arrayList.add(list);
        }
        return arrayList;
    }

    public Pager<VenueModelResponse> getVenueList(BasePageRequest request) {

        Pager<VenueModelResponse> pageInfo = ifcVenueManagementRepository.qryVenueListPage(request);
        if (pageInfo != null && pageInfo.getData() != null) {
            for (VenueModelResponse item : pageInfo.getData()) {
                item.setVenueStatus(1);
                //当前时间
                LocalDateTime now = LocalDateTime.now();
                Long nowLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(now, "HHmm"));
                Long startTimeLong = Long.valueOf(item.getStartTime().replace(":", ""));
                Long endTimeLong = Long.valueOf(item.getEndTime().replace(":", ""));
                Long halfHourLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(now.plusMinutes(item.getUnits()), "HHmm"));
                if (halfHourLong.longValue() > endTimeLong.longValue()) {
                    //距离闭馆小于最小单位，不可预约
                    item.setVenueStatus(2);
                    continue;
                }
                //场馆配置营业时间
                List<VenueDetailModelResponse.EstimateRangeModel> appointmentRanges = new ArrayList<>();
                //查询当前场馆，预定人数
                List<IFCVenueOrder> orders = ifcVenueOrderRepository.qryVenueOrderList(request.getMallID(), item.getVenueNo());
                if (!orders.isEmpty()) {
                    List<Long> longRangs = new ArrayList<>();
                    longRangs.add(startTimeLong);
                    longRangs.add(endTimeLong);
                    for (IFCVenueOrder orderItem : orders) {
                        longRangs.add(orderItem.getAppointmentStartTime());
                        longRangs.add(orderItem.getAppointmentEndTime());
                    }
                    longRangs = longRangs.stream().sorted(Comparator.comparingLong(x -> x)).collect(Collectors.toList());
                    List<List<Long>> rangList = splitArr(longRangs, 2);

                    for (List<Long> ranges : rangList) {
                        VenueDetailModelResponse.EstimateRangeModel rangeModel = new VenueDetailModelResponse.EstimateRangeModel();
                        if (ranges.isEmpty() || ranges.stream().count() < 2) {
                            continue;
                        }
                        if (ranges.get(0).longValue() == ranges.get(1).longValue()) {
                            continue;
                        }
                        if (nowLong.longValue() >= ranges.get(1).longValue()) {
                            continue;
                        }
                        if (nowLong.longValue() <= ranges.get(0).longValue()) {
                            rangeModel.setStartTime(ranges.get(0));
                            rangeModel.setEndTime(ranges.get(1));
                        } else {
                            Long nowHourLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(now, "HH00"));
                            Long nowHalfHourLong = nowHourLong + item.getUnits();//当前时间，半点
                            //营业开始，排除过期时间
                            if (nowHalfHourLong.longValue() >= nowLong.longValue()) {
                                //上半小时
                                rangeModel.setStartTime(nowHalfHourLong);
                                rangeModel.setEndTime(ranges.get(1));
                            } else {
                                //下半小时
                                Long lastHourLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(now.plusHours(1), "HH00"));
                                if (lastHourLong.longValue() == ranges.get(1).longValue()) {
                                    continue;
                                }
                                rangeModel.setStartTime(lastHourLong);
                                rangeModel.setEndTime(ranges.get(1));
                            }
                        }
                        appointmentRanges.add(rangeModel);
                    }

                } else {
                    VenueDetailModelResponse.EstimateRangeModel rangeModel = new VenueDetailModelResponse.EstimateRangeModel();
                    Long nowHourLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(now, "HH00"));
                    Long nowHalfHourLong = nowHourLong + item.getUnits();//当前时间，半点
                    //营业开始，排除过期时间
                    if (nowHalfHourLong.longValue() >= nowLong.longValue()) {
                        //上半小时
                        rangeModel.setStartTime(nowHalfHourLong);
                        rangeModel.setEndTime(endTimeLong);
                    } else {
                        //下半小时
                        Long lastHourLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(now.plusHours(1), "HH00"));
                        if (lastHourLong.longValue() != endTimeLong.longValue()) {
                            rangeModel.setStartTime(lastHourLong);
                            rangeModel.setEndTime(endTimeLong);
                        }
                    }
                    appointmentRanges.add(rangeModel);
                }

                if (appointmentRanges.isEmpty()) {
                    item.setVenueStatus(2);
                }

            }
        }

        return pageInfo;
    }

    public VenueDetailModelResponse getVenueDetail(IdRequest request) {
        IFCVenueManagement management = ifcVenueManagementRepository.queryById(request.getId());
        if (management == null) {
            throw new BizException(-2, "参数错误");
        }
        VenueDetailModelResponse item = ModelConverterUtil.toVo(management, VenueDetailModelResponse.class);
        item.setVenueStatus(1);
        //场馆配置营业时间
        List<VenueDetailModelResponse.EstimateRangeModel> appointmentRanges = new ArrayList<>();

        //当前时间
        LocalDateTime now = LocalDateTime.now();
        Long nowLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(now, "HHmm"));
        Long startTimeLong = Long.valueOf(item.getStartTime().replace(":", ""));
        Long endTimeLong = Long.valueOf(item.getEndTime().replace(":", ""));
        Long halfHourLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(now.plusMinutes(item.getUnits()), "HHmm"));
        if (halfHourLong.longValue() > endTimeLong.longValue()) {
            //距离闭馆小于最小单位，不可预约
            item.setVenueStatus(2);
            return item;
        }

        //查询当前场馆，预定人数
        List<IFCVenueOrder> orders = ifcVenueOrderRepository.qryVenueOrderList(request.getMallID(), item.getVenueNo());
        if (!orders.isEmpty()) {
            List<Long> longRangs = new ArrayList<>();
            longRangs.add(startTimeLong);
            longRangs.add(endTimeLong);
            for (IFCVenueOrder orderItem : orders) {
                longRangs.add(orderItem.getAppointmentStartTime());
                longRangs.add(orderItem.getAppointmentEndTime());
            }
            longRangs = longRangs.stream().sorted(Comparator.comparingLong(x -> x)).collect(Collectors.toList());
            List<List<Long>> rangList = splitArr(longRangs, 2);
            for (List<Long> ranges : rangList) {
                VenueDetailModelResponse.EstimateRangeModel rangeModel = new VenueDetailModelResponse.EstimateRangeModel();
                if (ranges.isEmpty() || ranges.stream().count() < 2) {
                    continue;
                }
                if (ranges.get(0).longValue() == ranges.get(1).longValue()) {
                    continue;
                }
                if (nowLong.longValue() >= ranges.get(1).longValue()) {
                    continue;
                }
                if (nowLong.longValue() <= ranges.get(0).longValue()) {
                    rangeModel.setStartTime(ranges.get(0));
                    rangeModel.setEndTime(ranges.get(1));
                } else {
                    Long nowHourLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(now, "HH00"));
                    Long nowHalfHourLong = nowHourLong + item.getUnits();//当前时间，半点
                    //营业开始，排除过期时间
                    if (nowHalfHourLong.longValue() >= nowLong.longValue()) {
                        //上半小时
                        if (nowHalfHourLong.longValue() == ranges.get(1).longValue()) {
                            continue;
                        }
                        rangeModel.setStartTime(nowHalfHourLong);
                        rangeModel.setEndTime(ranges.get(1));
                    } else {
                        //下半小时
                        Long lastHourLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(now.plusHours(1), "HH00"));
                        if (lastHourLong.longValue() == ranges.get(1).longValue()) {
                            continue;
                        }
                        rangeModel.setStartTime(lastHourLong);
                        rangeModel.setEndTime(ranges.get(1));
                    }
                }
                appointmentRanges.add(rangeModel);
            }
        } else {
            VenueDetailModelResponse.EstimateRangeModel rangeModel = new VenueDetailModelResponse.EstimateRangeModel();
            Long nowHourLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(now, "HH00"));
            Long nowHalfHourLong = nowHourLong + item.getUnits();//当前时间，半点
            //营业开始，排除过期时间
            if (nowHalfHourLong.longValue() >= nowLong.longValue()) {
                //上半小时
                if (nowHalfHourLong.longValue() != endTimeLong.longValue()) {
                    rangeModel.setStartTime(nowHalfHourLong);
                    rangeModel.setEndTime(endTimeLong);
                }
            } else {
                //下半小时
                Long lastHourLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(now.plusHours(1), "HH00"));
                if (lastHourLong.longValue() != endTimeLong.longValue()) {
                    rangeModel.setStartTime(lastHourLong);
                    rangeModel.setEndTime(endTimeLong);
                }
            }
            appointmentRanges.add(rangeModel);
        }
        if (appointmentRanges.isEmpty()) {
            item.setVenueStatus(2);
        }
        item.setEstimateRange(appointmentRanges);
        return item;
    }


    public Pager<VenueOrderModelResponse> getVenueOrderPage(GetVenueOrderRequest request) {
        request.setUserId(LoginUtil.getUserId());
        Pager<VenueOrderModelResponse> pageInfo = ifcVenueOrderRepository.qryVenueOrderPage(request);
        return pageInfo;
    }


    //预约接口下单 发短信通知给审核员
    public Boolean confirmVenue(ConfirmVenueRequest request) {
        if (request.getUserId() == null || request.getUserId().longValue() <= 0) {
            throw new BizException(0, String.format("非法访问数据"));
        }
        //查询场馆配置
        Criteria venueCriteria = Criteria.where("MallID").is(request.getMallID()).and("VenueNo").is(request.getVenueNo());
        IFCVenueManagement venueManagement = ifcVenueManagementRepository.queryOne(venueCriteria);
        if (venueManagement == null) {
            throw new BizException(-2, "参数错误");
        }


        Long appointmentStartTimeLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(request.getAppointmentStartTime(), "HHmm"));
        Long appointmentEndTimeLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(request.getAppointmentEndTime(), "HHmm"));
        Long appointmentHalfHourLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(request.getAppointmentStartTime().plusMinutes(venueManagement.getUnits()), "HHmm"));
        if (appointmentStartTimeLong.longValue() % 100 > 0) {
            appointmentHalfHourLong = Long.valueOf(((appointmentStartTimeLong.longValue() / 100) + 1) * 100);
        }

        if (appointmentHalfHourLong.longValue() > appointmentEndTimeLong.longValue()) {
            throw new BizException(-2, "预约时间参数错误，小于最小单位");
        }

        //校验入参，积分、时间，是否正常
        Long time = appointmentEndTimeLong - appointmentStartTimeLong;
        Long bonus = ((time.longValue() / 100) * 2) * venueManagement.getIntegralRatio();
        if (time.longValue() % 100 > 0) {
            bonus = (((time.longValue() / 100) * 2) + 1) * venueManagement.getIntegralRatio();
        }
        if (bonus.longValue() != request.getBonus().longValue()) {
            throw new BizException(-2, "积分参数错误");
        }

        //当前时间
        LocalDateTime now = LocalDateTime.now();
        Long nowLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(now, "HHmm"));
        Long startTimeLong = Long.valueOf(venueManagement.getStartTime().replace(":", ""));
        Long endTimeLong = Long.valueOf(venueManagement.getEndTime().replace(":", ""));
        Long halfHourLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(now.plusMinutes(venueManagement.getUnits()), "HHmm"));
        if (halfHourLong.longValue() > endTimeLong.longValue()) {
            throw new BizException(-2, "预约时间参数错误");
        }
        //场馆配置营业时间
        List<VenueDetailModelResponse.EstimateRangeModel> appointmentRanges = new ArrayList<>();

        //校验预约时间，是否合法  //查询当前场馆，预定人数
        List<IFCVenueOrder> orders = ifcVenueOrderRepository.qryVenueOrderList(request.getMallID(), venueManagement.getVenueNo());
        if (!orders.isEmpty()) {
            List<Long> longRanges = new ArrayList<>();
            longRanges.add(startTimeLong);
            longRanges.add(endTimeLong);
            for (IFCVenueOrder orderItem : orders) {
                longRanges.add(orderItem.getAppointmentStartTime());
                longRanges.add(orderItem.getAppointmentEndTime());
            }
            longRanges = longRanges.stream().sorted(Comparator.comparingLong(x -> x)).collect(Collectors.toList());
            List<List<Long>> rangList = splitArr(longRanges, 2);

            for (List<Long> ranges : rangList) {
                VenueDetailModelResponse.EstimateRangeModel rangeModel = new VenueDetailModelResponse.EstimateRangeModel();
                if (ranges.isEmpty() || ranges.stream().count() < 2) {
                    continue;
                }
                if (ranges.get(0).longValue() == ranges.get(1).longValue()) {
                    continue;
                }
                if (nowLong.longValue() >= ranges.get(1).longValue()) {
                    continue;
                }
                if (nowLong.longValue() <= ranges.get(0).longValue()) {
                    rangeModel.setStartTime(ranges.get(0));
                    rangeModel.setEndTime(ranges.get(1));
                } else {
                    Long nowHourLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(now, "HH00"));
                    Long nowHalfHourLong = nowHourLong + venueManagement.getUnits();//当前时间，半点
                    //营业开始，排除过期时间
                    if (nowHalfHourLong.longValue() >= nowLong.longValue()) {
                        //上半小时
                        rangeModel.setStartTime(nowHalfHourLong);
                        rangeModel.setEndTime(ranges.get(1));
                    } else {
                        //下半小时
                        Long lastHourLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(now.plusHours(1), "HH00"));
                        if (lastHourLong.longValue() == ranges.get(1).longValue()) {
                            continue;
                        }
                        rangeModel.setStartTime(lastHourLong);
                        rangeModel.setEndTime(ranges.get(1));
                    }
                }
                appointmentRanges.add(rangeModel);
            }

        } else {
            VenueDetailModelResponse.EstimateRangeModel rangeModel = new VenueDetailModelResponse.EstimateRangeModel();
            Long nowHourLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(now, "HH00"));
            Long nowHalfHourLong = nowHourLong + venueManagement.getUnits();//当前时间，半点
            //营业开始，排除过期时间
            if (nowHalfHourLong.longValue() >= nowLong.longValue()) {
                //上半小时
                rangeModel.setStartTime(nowHalfHourLong);
                rangeModel.setEndTime(endTimeLong);
            } else {
                //下半小时
                Long lastHourLong = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(now.plusHours(1), "HH00"));
                if (lastHourLong.longValue() != endTimeLong.longValue()) {
                    rangeModel.setStartTime(lastHourLong);
                    rangeModel.setEndTime(endTimeLong);
                }
            }
            appointmentRanges.add(rangeModel);
        }

        if (appointmentRanges.isEmpty()) {
            throw new BizException(-2, "预约时间参数错误");
        }
        //预约时间是否合法
        boolean isNormal = false;
        for (VenueDetailModelResponse.EstimateRangeModel rModel : appointmentRanges) {
            if (rModel.getStartTime().longValue() <= appointmentStartTimeLong.longValue() && appointmentEndTimeLong.longValue() <= rModel.getEndTime().longValue()) {
                isNormal = true;
            }
        }
        if (!isNormal) {
            throw new BizException(-2, "预约时间参数错误");
        }

        //查询用户信息
        var user = getCurrUser(request);
        var userCard = getMallcard(request);
        if (userCard == null || user == null) {
            throw new BizException(-2, "获取用户信息异常");
        }
        //创建订单
        IFCVenueOrder record = IFCVenueOrder.CreateEntity(IFCVenueOrder.class);
        var recordNo = autoIncrementedStringRepository.getNextCode("" + request.getMallID(), request.getMallID(), "IFCVenueOrder", "RecordNo", "000000000");
        record.setRecordNo(recordNo);
        record.setMallid(request.getMallID());
        record.setVenueID(venueManagement.getId());
        record.setVenueNo(venueManagement.getVenueNo());
        record.setVenueTitle(venueManagement.getTitle());
        record.setCardNo(userCard.getCardNo());
        record.setMobile(userCard.getMobile());
        record.setUserID(userCard.getUID());
        record.setBonus(request.getBonus());
        record.setAppointmentDate(request.getAppointmentStartTime());
        record.setAppointmentStartTime(appointmentStartTimeLong);
        record.setAppointmentEndTime(appointmentEndTimeLong);
        record.setStatus(0);
        List<com.jd.mallcoo.custom.pojo.mongo.base.OperateLog> logs = new ArrayList<>();
        logs.add(new OperateLog(userCard.getUID(), user.getUserName(), LocalDateTime.now(), "用户发起预约场馆"));
        record.setLogs(logs);
        record.setCreateTime(LocalDateTime.now());
        record = ifcVenueOrderRepository.saveEntity(record);

        //region 扣减积分
        ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
        String reduceFeeMsg = "";
        BonusPostRequest bonusPost = new BonusPostRequest();
        bonusPost.setBonus(-request.getBonus());
        bonusPost.setBonusAction(2000);
        bonusPost.setBonusTime(LocalDateTime.now());
        bonusPost.setCreatorID(LoginUtil.getUserId());
        bonusPost.setCreator(user.getUserName());
        bonusPost.setMallID(request.getMallID());
        bonusPost.setReason("VIC场馆预约-".concat(venueManagement.getTitle()));
        bonusPost.setUserID(LoginUtil.getUserId());
        bonusPost.setCost(0);
        bonusPost.setPwd("");
        bonusPost.setRefID(request.getMallID() + "_" + venueManagement.getId() + "_" + LoginUtil.getUserId() + "_" + recordNo);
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
        if (reduceFeeStatus == ReduceFeeStatusEnum.Failed || reduceFeeStatus == ReduceFeeStatusEnum.Timeout) {
            //更新订单状态
            OperateLog log = new OperateLog(LoginUtil.getUserId(), user.getUserName(), LocalDateTime.now(), "积分扣减失败:".concat(reduceFeeMsg));
            ifcVenueOrderRepository.deleteOrder(record.getId(), log);
            throw new BizException(0, "积分扣减失败：".concat(reduceFeeMsg));
        }
        //endregion

        //积分扣减成功，预约下单成功，发消息给管理员
        asyncService.asyncDo(() -> {
            if (StringUtils.isNotEmpty(venueManagement.getMobile())) {
                smsClinet.Send(new SendSmsRequest(request.getMallID(), venueManagement.getMobile(), null,
                        String.format("用户：《%s》，预约场馆《%s》成功，请进入及时处理", user.NickName, venueManagement.getTitle()), 0, "w3wp", 1));
            }
        });


        return true;
    }

    public Boolean cancelVenue(IdRequest request) {
        //查询订单
        IFCVenueOrder order = ifcVenueOrderRepository.queryById(request.getId());
        if (order == null) {
            throw new BizException(0, "参数异常");
        }
        if (order.getStatus() != 0) {
            throw new BizException(0, "当前订单不可取消预约");
        }
        if (request.getUserId() == null || request.getUserId().longValue() <= 0 || request.getUserId().longValue() != order.getUserID()) {
            throw new BizException(0, String.format("非法访问数据"));
        }
        //查询场馆配置
        IFCVenueManagement venueManagement = ifcVenueManagementRepository.queryById(order.getVenueID());
        if (venueManagement == null) {
            throw new BizException(0, "参数异常");
        }
        //校验是否可取消预约
        Long startTimeLong = order.getAppointmentStartTime();
        Long timeLimitNear = Long.valueOf(DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now().plusMinutes(venueManagement.getTimeLimitNear()), "HHmm"));

        if (timeLimitNear.longValue() > startTimeLong.longValue()) {
            throw new BizException(0, "超出可取消预约时间");
        }
        //可取消，修改订单状态，退积分
        //region 回滚积分
        try {
            ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest = new ModifyVipBonusRevokeRequest();
            modifyVipBonusRevokeRequest.setMallID(order.getMallid());
            modifyVipBonusRevokeRequest.setUserID(order.getUserID());
            modifyVipBonusRevokeRequest.setBonusAction(2000);
            modifyVipBonusRevokeRequest.setBonus(order.getBonus());
            String refID = order.getMallid() + "_" + order.getVenueID() + "_" + LoginUtil.getUserId() + "_" + order.getRecordNo();
            modifyVipBonusRevokeRequest.setRollBackRefID(refID + "_Revoke");
            modifyVipBonusRevokeRequest.setRefID(refID);
            var revokeResult = clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
            if (revokeResult.getCode() == 1) {
                OperateLog log = new OperateLog(LoginUtil.getUserId(), "", LocalDateTime.now(), "用户取消预约，积分回滚");
                ifcVenueOrderRepository.updateStatus(order.getId(), 3, log);//订单取消
            } else {
//                OperateLog log = new OperateLog(LoginUtil.getUserId(), "", LocalDateTime.now(), "用户取消预约，积分回滚失败:".concat(revokeResult.getMessage()));
//                ifcVenueOrderRepository.updateStatus(order.getId(), null, log);
                throw new BizException(0, revokeResult.getMessage());
            }
        } catch (Exception ex) {
            OperateLog log = new OperateLog(LoginUtil.getUserId(), "", LocalDateTime.now(), "用户取消预约，积分回滚失败:".concat(ex.getMessage()));
            ifcVenueOrderRepository.updateStatus(order.getId(), null, log);
            throw new BizException(0, ex.getMessage());
        }
        //endregion

        return true;
    }

    //region 员工联名卡

    @Autowired
    private IFCStafferRepository ifcStafferRepository;

    /**
     * 获取联名卡
     *
     * @return
     */
    public BizResult<StafferCardDto> getStafferCard(BaseMallIDRequest request) {
        StafferCardDto result = new StafferCardDto();
        //region 获取会员卡
        var card = getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        //endregion
        //region 获取卡等级配置
        var extConfig = getExtConfig(request.getMallID(), "IFC_StafferCard_Config");
        if (StringUtils.isEmpty(extConfig)) {
            return new BizResult(1, "该商场未开通此功能");
        }
        var ext = extConfig.split("\\|");
        if (ext.length < 2) {
            return new BizResult(1, "该商场未开通此功能");
        }
        //endregion
        if (card.getCardTypeID().toString().equals(ext[0])) {
            var oldStaffer = ifcStafferRepository.getStafferByUserId(request.getMallID(), LoginUtil.getUserId());
            result.setHasStafferCard(true);
            if (oldStaffer != null) {
                result.setCompanyName(oldStaffer.getCompanyName());
                result.setStafferName(oldStaffer.getStafferName());
            }
        } else {
            //region 获取第三方职工信息
            var stafferListRes = thirdApi.AnyMallCard(new AnyRequest() {
                {
                    setMallID(request.getMallID());
                    setMethod("IFC_StafferList");
                    setArgs(Arrays.asList(card.getMobile()));
                }
            });
            //endregion
            if (stafferListRes.getCode() == 1) {
                var stafferList = stafferListRes.getFormatDataList(StafferInfoDto.class);
                if (!CollectionUtils.isEmpty(stafferList)) {
                    for (var stafferInfo : stafferList) {
                        result.setHasNeedAuth(true);
                        result.setCompanyName(stafferInfo.getDeptName());
                        result.setStafferName(stafferInfo.getXm());
                        return new BizResult(result);
                    }
                }
            }
        }
        return new BizResult(result);
    }


    /**
     * 员工认证
     *
     * @return
     */
    public BizResult stafferAuth(BaseMallIDRequest request) {
        //region 获取会员卡
        var card = getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        //endregion
        //region 获取卡等级配置
        var extConfig = getExtConfig(request.getMallID(), "IFC_StafferCard_Config");
        if (StringUtils.isEmpty(extConfig)) {
            return new BizResult(0, "该商场未开通此功能");
        }
        var ext = extConfig.split("\\|");
        if (ext.length < 2) {
            return new BizResult(0, "该商场未开通此功能");
        }
        //endregion
        if (card.getCardTypeID().toString().equals(ext[0])) {
            return new BizResult(0, "已认证，请勿重复认证");
        }
        //region 获取第三方职工信息
        var stafferListRes = thirdApi.AnyMallCard(new AnyRequest() {
            {
                setMallID(request.getMallID());
                setMethod("IFC_StafferList");
                setArgs(Arrays.asList(card.getMobile()));
            }
        });
        //endregion
        if (stafferListRes.getCode() == 1) {
            var stafferList = stafferListRes.getFormatDataList(StafferInfoDto.class);
            if (!CollectionUtils.isEmpty(stafferList)) {
                for (var stafferInfo : stafferList) {
                    //region 初始化数据
                    IFCStaffer staffer = new IFCStaffer();
                    staffer.setUserId(LoginUtil.getUserId());
                    staffer.setStafferNo(stafferInfo.getYgbh());
                    staffer.setStafferCardNo(stafferInfo.getKxlh());
                    staffer.setStafferName(stafferInfo.getXm());
                    staffer.setCompanyName(stafferInfo.getDeptName());
                    staffer.setDepartment(stafferInfo.getSsbmjg());
                    staffer.setGender(stafferInfo.getXb());
                    staffer.setPosition(stafferInfo.getZw());
                    staffer.setiDCard(stafferInfo.getZjhm());
                    staffer.setBirthday(stafferInfo.getCsrq());
                    staffer.setMobile(stafferInfo.getLxfs());
                    staffer.setAddress(stafferInfo.getLxdz());
                    staffer.setDutyStatus(1);
                    staffer.setAuthStatus(1);
                    staffer.setUpdateTime(LocalDateTime.now());
                    staffer.setCreateTime(LocalDateTime.now());
                    staffer.setMallid(request.getMallID());
                    staffer.setIsDel(false);
                    try {
                        List<String> arrList = new ArrayList<>();
                        arrList.add(stafferInfo.getLxfs());
                        arrList.add(stafferInfo.getZjhm());
                        var decryptListRes = thirdApi.AnyMallCard(new AnyRequest() {
                            {
                                setMallID(request.getMallID());
                                setMethod("IFC_Decrypt");
                                setArgs(Arrays.asList(JsonUtil.obj2String(arrList)));
                            }
                        });
                        if (decryptListRes.getCode() == 1) {
                            ObjectMapper objectMapper = new ObjectMapper();
                            List<String> stringList = objectMapper.readValue(decryptListRes.getData(), new TypeReference<List<String>>() {
                            });
                            staffer.setiDCard(stringList.get(1));
                            staffer.setMobile(stringList.get(0));
                        }
                    } catch (Exception EX) {

                    }
                    //endregion
                    ifcStafferRepository.saveEntity(staffer);
                    if (staffer.getId() > 0) {
                        //已认证，且就是当前用户，需要调整卡等级
                        UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
                        updateMallCardRequest.setMallId(staffer.getMallid());
                        updateMallCardRequest.setuId(staffer.getUserId());
                        Map<String, String> map = new HashMap<>();
                        map.put("MemberCardConfigID", ext[0]);
                        map.put("GraderecordRemark", "员工认证");
                        updateMallCardRequest.setUpdateDic(map);
                        var updateCardRes = clientuser.updateMallCard(updateMallCardRequest);
                        if (updateCardRes.getCode() == 1) {
                            return new BizResult();
                        } else {
                            ifcStafferRepository.delById(staffer.getId());
                        }
                    }
                }
            }
        }
        return new BizResult(0, "认证失败");
    }

    /**
     * 员工离职
     *
     * @param request
     * @return
     */
    public BizResult stafferResign(StafferResignRequest request) {
        //region 获取卡等级配置
        var extConfig = getExtConfig(request.getMallID(), "IFC_StafferCard_Config");
        if (StringUtils.isEmpty(extConfig)) {
            return new BizResult(0, "该商场未开通此功能");
        }
        var ext = extConfig.split("\\|");
        if (ext.length < 2) {
            return new BizResult(0, "该商场未开通此功能");
        }
        if (request.getStatus() != 0) {
            return new BizResult(0, "非离职员工不处理");
        }
        //endregion
        var list = ifcStafferRepository.getStafferListByStafferNo(request.getMallID(), request.getStafferNo());
        for (var item : list) {
            try {
                //region 获取会员卡
                var card = getMallcard(new BaseUserIdRequest(item.getUserId(), item.getMallid()));
                //endregion
                if (card.getCardTypeID().toString().equals(ext[0])) {
                    //已认证，且就是当前用户，需要调整卡等级
                    UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
                    updateMallCardRequest.setMallId(item.getMallid());
                    updateMallCardRequest.setuId(item.getUserId());
                    Map<String, String> map = new HashMap<>();
                    map.put("MemberCardConfigID", ext[1]);
                    map.put("GraderecordRemark", "员工离职");
                    updateMallCardRequest.setUpdateDic(map);
                    var updateCardRes = clientuser.updateMallCard(updateMallCardRequest);
                    if (updateCardRes.getCode() == 1) {
                        ifcStafferRepository.stafferResign(item.getId());
                    }
                }

            } catch (Exception ex) {
                logger.warn("异常：" + ex.getMessage());
            }
        }
        return new BizResult();
    }

    /**
     * 员工刷新
     *
     * @param request
     * @return
     */
    public BizResult stafferRefresh(BaseMallIDRequest request) throws JsonProcessingException {
        return stafferRefresh(request.getMallID(), LoginUtil.getUserId());
    }

    /**
     * 员工刷新
     *
     * @return
     */
    public BizResult batchStafferRefresh() {
        var list = ifcStafferRepository.getList();
        for (var item : list) {
            asyncService.asyncDo(() -> {
                stafferRefresh(item.getMallid(), item.getUserId());
                    }
            );
        }
        return new BizResult();
    }

    public BizResult stafferRefresh(long mallId, long userId) throws JsonProcessingException {
        //region 获取会员卡
        var card = getMallcard(new BaseUserIdRequest(userId, mallId));
        //endregion
        var oldStaffer = ifcStafferRepository.getStafferByUserId(mallId, userId);
        if (oldStaffer != null) {
            //region 获取第三方职工信息
            var stafferListRes = thirdApi.AnyMallCard(new AnyRequest() {
                {
                    setMallID(mallId);
                    setMethod("IFC_StafferList");
                    setArgs(Arrays.asList(card.getMobile()));
                }
            });
            //endregion
            if (stafferListRes.getCode() == 1) {
                var stafferList = stafferListRes.getFormatDataList(StafferInfoDto.class);
                if (!CollectionUtils.isEmpty(stafferList)) {
                    var stafferInfo = stafferList.stream().filter(x -> x.getYgbh().equals(oldStaffer.getStafferNo())).findFirst().orElse(null);
                    if (stafferInfo != null) {
                        //List<String> arrList=new ArrayList<>();
                        //arrList.add(stafferInfo.getLxfs());
                        //arrList.add(stafferInfo.getZjhm());
                        //if(!CollectionUtils.isEmpty(arrList)){
                        //    var decryptListRes = thirdApi.AnyMallCard(new AnyRequest() {
                        //        {
                        //            setMallID(mallId);
                        //            setMethod("IFC_Decrypt");
                        //            setArgs(Arrays.asList(JsonUtil.obj2String(arrList)));
                        //        }
                        //    });
                        //    if (stafferListRes.getCode() == 1) {
                        //        var list = stafferListRes.getFormatDataList(String.class);
                        //
                        //        ObjectMapper objectMapper = new ObjectMapper();
                        //        List<String> stringList = objectMapper.readValue(decryptListRes.getData(), new TypeReference<List<String>>() {});
                        oldStaffer.setStafferCardNo(stafferInfo.getKxlh());
                        oldStaffer.setStafferName(stafferInfo.getXm());
                        oldStaffer.setCompanyName(stafferInfo.getDeptName());
                        oldStaffer.setDepartment(stafferInfo.getSsbmjg());
                        oldStaffer.setGender(stafferInfo.getXb());
                        oldStaffer.setPosition(stafferInfo.getZw());
                        oldStaffer.setiDCard(stafferInfo.getZjhm());
                        oldStaffer.setBirthday(stafferInfo.getCsrq());
                        oldStaffer.setMobile(stafferInfo.getLxfs());
                        oldStaffer.setAddress(stafferInfo.getLxdz());
                        try {
                            List<String> arrList = new ArrayList<>();
                            arrList.add(stafferInfo.getLxfs());
                            arrList.add(stafferInfo.getZjhm());
                            var decryptListRes = thirdApi.AnyMallCard(new AnyRequest() {
                                {
                                    setMallID(mallId);
                                    setMethod("IFC_Decrypt");
                                    setArgs(Arrays.asList(JsonUtil.obj2String(arrList)));
                                }
                            });
                            if (decryptListRes.getCode() == 1) {
                                ObjectMapper objectMapper = new ObjectMapper();
                                List<String> stringList = objectMapper.readValue(decryptListRes.getData(), new TypeReference<List<String>>() {
                                });
                                oldStaffer.setiDCard(stringList.get(1));
                                oldStaffer.setMobile(stringList.get(0));
                            }
                        } catch (Exception EX) {

                        }
                        ifcStafferRepository.updateIFCStaffer(oldStaffer);
                        //    }
                        //}

                    } else {
                        return new BizResult(0, "未获取到员工信息");
                    }
                } else {
                    return new BizResult(0, "未获取到员工信息");
                }
            } else {
                return new BizResult(0, "未获取到员工信息");
            }
        }
        return new BizResult();
    }
    //endregion

}
