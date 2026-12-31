package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.enums.WuYueEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.wuyue.*;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.MallInfosReq;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.QryWYApplicationFormInfoPageReq;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.QryWYCarOwnerInfoPageReq;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.QryWYMallManagerInfoPageReq;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.QryWYPayOrderInfoPageReq;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.SaveWYMallManagerInfoReq;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.UpdateWYApplicationFormInfoReq;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.UpdateWYCarOwnerInfoReq;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.UpdateWYMallManagerInfoReq;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.QryMonthlyRuleInfoRes;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.QryWYApplicationFormInfoRes;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.QryWYCarOwnerInfoRes;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.QryWYMallManagerInfoRes;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.QryWYPayOrderInfoRes;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.SelectedMallInfoRes;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.ThirdUserCarRuleRes;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.WYApplicationFormLogRes;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.WYParkInfoRes;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.AnyRequest;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.AnyResponse;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.SendSmsRequest;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.SmsClinet;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.ThirdApi;
import com.jd.mallcoo.custom.mpcore.repository.mongo.wuyue.*;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.Position;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.*;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.net.http.HttpRequest;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.Date;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;


/**
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：吾悦月租车业务实现
 */
@Service
public class WuYueService extends ServiceBase {

    private static final Logger log = LoggerFactory.getLogger(WuYueService.class);

    @Autowired
    private WYPayOrderInfoRepository wyPayOrderInfoRepository;

    @Autowired
    private WYApplicationFormInfoRepository wyApplicationFormInfoRepository;

    @Autowired
    private WYMallManagerInfoRepository wyMallManagerInfoRepository;

    @Autowired
    private WYCarOwnerInfoRepository wyCarOwnerInfoRepository;

    @Autowired
    private MongoTemplate mongoTemplate;

    @Autowired
    private ThirdApi thirdApi;

    @Autowired
    private SmsClinet smsClinet;
    @Autowired
    private MonthCarSyncRepository monthCarSyncRepository;

    @Resource
    private AsyncService asyncService;

    /**
     * 吾悦月租车商场列表分页查询
     */
    public BizResult<PagerV2<QryWYMallManagerInfoRes>> qryMallManagerInfoPage(QryWYMallManagerInfoPageReq req) {
        PagerV2<QryWYMallManagerInfoRes> pageInfo = wyMallManagerInfoRepository.qryMallManagerInfoPage(req);
        //查询所有已勾选商场信息
        List<SelectedMallInfoRes> selectedMallInfoResList = new ArrayList<>();
        QryWYMallManagerInfoPageReq infoPageReq = new QryWYMallManagerInfoPageReq();
        infoPageReq.setPageIndex(0);
        PagerV2<QryWYMallManagerInfoRes> selectMallAll = wyMallManagerInfoRepository.qryMallManagerInfoPage(infoPageReq);
        if (!CollectionUtils.isEmpty(selectMallAll.getData())) {
            for (QryWYMallManagerInfoRes datum : selectMallAll.getData()) {
                SelectedMallInfoRes selectedMallInfoRes = new SelectedMallInfoRes();
                selectedMallInfoRes.setMallId(datum.getMallid());
                selectedMallInfoRes.setMallName(datum.getMallName());
                selectedMallInfoRes.setMallPinyin(datum.getMallPinyin());
                selectedMallInfoResList.add(selectedMallInfoRes);
            }
        }
        pageInfo.setMallData(selectedMallInfoResList);
        for (QryWYMallManagerInfoRes infoDatum : pageInfo.getData()) {
            if (!CollectionUtils.isEmpty(infoDatum.getParkInfos())) {
                StringBuilder parkName = new StringBuilder();
                StringBuilder parkNum = new StringBuilder();
                StringBuilder positionStr = new StringBuilder();
                StringBuilder parkSupplier = new StringBuilder();
                for (WYParkInfoRes parkInfo : infoDatum.getParkInfos()) {
                    if (StringUtils.isNotBlank(parkInfo.getParkName())) {
                        if (StringUtils.isNotBlank(parkName)) {
                            parkName.append("; ").append(parkInfo.getParkName());
                        } else {
                            parkName.append(parkInfo.getParkName());
                        }
                    }
                    if (StringUtils.isNotBlank(parkInfo.getParkNum())) {
                        if (StringUtils.isNotBlank(parkNum)) {
                            parkNum.append("; ").append(parkInfo.getParkNum());
                        } else {
                            parkNum.append(parkInfo.getParkNum());
                        }
                    }
                    if (parkInfo.getPosition() != null) {
                        if (StringUtils.isNotBlank(positionStr)) {
                            positionStr.append("; ").append(parkInfo.getPosition().getLongitude()).append(",").append(parkInfo.getPosition().getLatitude());
                        } else {
                            positionStr.append(parkInfo.getPosition().getLongitude()).append(",").append(parkInfo.getPosition().getLatitude());
                        }
                    }
                    if (StringUtils.isNotBlank(parkInfo.getParkSupplier())) {
                        if (StringUtils.isNotBlank(parkSupplier)) {
                            parkSupplier.append("; ").append(parkInfo.getParkSupplier());
                        } else {
                            parkSupplier.append(parkInfo.getParkSupplier());
                        }
                    }
                }
                infoDatum.setParkName(parkName.toString());
                infoDatum.setParkNum(parkNum.toString());
                infoDatum.setPositionStr(positionStr.toString());
                infoDatum.setParkSupplier(parkSupplier.toString());
            }
        }
        return new BizResult<>(pageInfo);
    }

    public Boolean saveMallParkNum(saveMallParkNumRequest request) {
        var mallParkConfig = wyMallManagerInfoRepository.queryOneByMallId(request.getMallID());
        if (mallParkConfig == null) {
            throw new BizException(0, "未找到上车场配置");
        }
        List<WYParkInfo> pakinfoList= ModelConverterUtil.toVos(request.getWyParkInfoRes(),WYParkInfo.class);


//        var parks = mallParkConfig.getParkInfos();
//        for (WYParkInfo park : parks) {
//            var reqparkinfo = request.getWyParkInfoRes().stream().filter(x -> x.getParkId().equals(park.getParkId()) ).findFirst();
//            reqparkinfo.ifPresent(wyParkInfoRes -> {
//                park.setParkNum(wyParkInfoRes.getParkNum());
//                park.setParkName(wyParkInfoRes.getParkName());
//                park.setParkSupplier(wyParkInfoRes.getParkSupplier());
//            });
//        }
        mallParkConfig = mallParkConfig.CreateEntity();
        mallParkConfig.setParkInfos(pakinfoList);
        wyMallManagerInfoRepository.saveEntity(mallParkConfig);
        return true;
    }


    public Boolean updateUserId(UpdateUserIdRequest request) {
        asyncService.asyncDo(() -> {
            var wyCarOwnerInfos = wyCarOwnerInfoRepository.query(createMallIdCriteria(request).and("UserId").is(request.getoUserId()));
            if (!wyCarOwnerInfos.isEmpty()) {
                for (WYCarOwnerInfo wyCarOwnerInfo : wyCarOwnerInfos) {
                    WYCarOwnerInfo dbwyCarOwnerInfo = wyCarOwnerInfo.CreateEntity();
                    dbwyCarOwnerInfo.setUserId(request.getnUserId());
                    wyCarOwnerInfoRepository.saveEntity(dbwyCarOwnerInfo);
                }
            }


            var wyApplicationFormInfos = wyApplicationFormInfoRepository.query(createMallIdCriteria(request).and("UserId").is(request.getoUserId()));
            if (!wyApplicationFormInfos .isEmpty()) {
                for (WYApplicationFormInfo wyApplicationFormInfo : wyApplicationFormInfos) {
                    WYApplicationFormInfo dbwyApplicationFormInfo = wyApplicationFormInfo.CreateEntity();
                    dbwyApplicationFormInfo.setUserId(request.getnUserId());
                    wyApplicationFormInfoRepository.saveEntity(dbwyApplicationFormInfo);
                }
            }


            var wyPayOrderInfos = wyPayOrderInfoRepository.query(createMallIdCriteria(request).and("userId").is(request.getoUserId()));
            if (!wyPayOrderInfos .isEmpty()) {
                for (WYPayOrderInfo wyPayOrderInfo : wyPayOrderInfos) {
                    WYPayOrderInfo dbwyPayOrderInfo = wyPayOrderInfo.CreateEntity();
                    dbwyPayOrderInfo.setUserId(request.getnUserId());
                    wyPayOrderInfoRepository.saveEntity(dbwyPayOrderInfo);
                }
            }

        });
        return true;
    }

    public List<ParkMallListResponse> parkMallList(ICustomValidate request) {
        return wyMallManagerInfoRepository.query(Criteria.where("EnableMonthCar").is(true), ParkMallListResponse.class,(x,y)->{
            y.setMallID(x.getMallid());
            y.setParkPin(x.getMallPinyin());
            y.setMallName(x.getMallName());
        });
    }

    /**
     * 吾悦月租车商场管理新增商场
     */
    public BizResult<Boolean> saveMallManagerInfo(SaveWYMallManagerInfoReq req) {
        //赛选出数据库中已存在的
        List<WYMallManageInfo> wyMallManageInfoList = new ArrayList<>();
        if (!CollectionUtils.isEmpty(req.getSelectedMallsReq())) {
            //保险起见 去重处理
            Map<Long, MallInfosReq> collect = req.getSelectedMallsReq().stream().collect(Collectors.toMap(MallInfosReq::getId, a -> a, (k1, k2) -> k1));
            List<MallInfosReq> toSaveMallInfosReqs = new ArrayList<>(collect.values());
            //获取已新增的
            List<Long> allSavedMallids =
                    wyMallManagerInfoRepository.qryMallManagerInfoPage(new QryWYMallManagerInfoPageReq()).getData().stream().filter(data -> !data.getIsDel()).map(QryWYMallManagerInfoRes::getMallid).collect(Collectors.toList());
            //筛选处理
            for (MallInfosReq mallInfosReq : toSaveMallInfosReqs) {
                if (!allSavedMallids.contains(mallInfosReq.getId())) {
                    WYMallManageInfo wyMallManageInfo = WYMallManageInfo.CreateEntity(WYMallManageInfo.class);
                    wyMallManageInfo.setMallid(mallInfosReq.getId());
                    wyMallManageInfo.setMallName(mallInfosReq.getName());
                    wyMallManageInfo.setMallPinyin(mallInfosReq.getPin());
                    wyMallManageInfo.setEnableMonthCar(Boolean.FALSE);
                    //车场信息
                    List<WYParkInfo> wyParkInfoList = new ArrayList<>();
                    for (MallInfosReq.ParkInfos parkInfo : mallInfosReq.getParkInfos()) {
                        WYParkInfo wyParkInfo = WYParkInfo.CreateEntity(WYParkInfo.class);
                        wyParkInfo.setParkId(parkInfo.getParkId().toString());
                        wyParkInfo.setParkName(parkInfo.getParkName());
                        wyParkInfo.setParkNum(parkInfo.getParkCode());
                        wyParkInfo.setParkSupplier(parkInfo.getSupplierName());
                        Position position = new Position();
                        position.setLatitude(parkInfo.getLatitude());
                        position.setLongitude(parkInfo.getLongitude());
                        wyParkInfo.setPosition(position);
                        wyParkInfoList.add(wyParkInfo);
                        defaualVal(wyParkInfo);
                    }
                    wyMallManageInfo.setParkInfos(wyParkInfoList);
                    //初始化
                    defaualVal(wyMallManageInfo);
                    //                    wyMallManagerInfoRepository.saveXADYCMemberDiscount(wyMallManageInfo);
                    wyMallManageInfoList.add(wyMallManageInfo);
                }
            }
            if (CollectionUtils.isEmpty(wyMallManageInfoList)) {
                throw new BizException(-1, "请选择需要新增的商场");
            } else {
                mongoTemplate.insert(wyMallManageInfoList, WYMallManageInfo.class);
            }
        } else {
            throw new BizException(-1, "请选择需要新增的商场");
        }
        return new BizResult<>(true);
    }

    /**
     * 吾悦月租车商场管理详情
     */
    public BizResult<QryWYMallManagerInfoRes> qryMallManagerInfoDetail(QryWYMallManagerInfoPageReq req) {
        WYMallManageInfo wyMallManageInfo = WYMallManageInfo.CreateEntity(WYMallManageInfo.class);
        wyMallManageInfo.setId(req.getId());
        WYMallManageInfo mallManageInfo = wyMallManagerInfoRepository.queryById(wyMallManageInfo);
        if (mallManageInfo == null) {
            throw new BizException(-1, "该信息不存在");
        }
        QryWYMallManagerInfoRes qryWYMallManagerInfoRes = new QryWYMallManagerInfoRes();
        BeanUtils.copyProperties(mallManageInfo, qryWYMallManagerInfoRes);
        List<QryWYMallManagerInfoRes.Phones> notifyPhoneList = new ArrayList<>();
        if (!CollectionUtils.isEmpty(mallManageInfo.getNotifyPhones())) {
            for (String notifyPhone : mallManageInfo.getNotifyPhones()) {
                QryWYMallManagerInfoRes.Phones phones = new QryWYMallManagerInfoRes.Phones();
                phones.setValue(notifyPhone);
                notifyPhoneList.add(phones);
            }
        } else {
            QryWYMallManagerInfoRes.Phones phones = new QryWYMallManagerInfoRes.Phones();
            phones.setValue("");
            notifyPhoneList.add(phones);
        }
        qryWYMallManagerInfoRes.setNotifyPhonesEntity(notifyPhoneList);
        if (CollectionUtils.isEmpty(qryWYMallManagerInfoRes.getCarOwnerTypes())) {
            qryWYMallManagerInfoRes.setCarOwnerTypes(new ArrayList<>());
        }
        return new BizResult<>(qryWYMallManagerInfoRes);
    }

    /**
     * 吾悦月租车商场信息更新
     */
    public BizResult<Boolean> updateMallManagerInfo(UpdateWYMallManagerInfoReq req) {
        WYMallManageInfo wyMallManageInfo = WYMallManageInfo.CreateEntity(WYMallManageInfo.class);
        wyMallManageInfo.setId(req.getId());
        WYMallManageInfo mallManageInfoDetail = wyMallManagerInfoRepository.queryById(wyMallManageInfo);
        if (mallManageInfoDetail == null) {
            throw new BizException(-1, "该信息不存在！");
        }
        defaualVal(wyMallManageInfo);
        if (req.getUpdateType() == 1) {//删除操作
            return new BizResult<>(wyMallManagerInfoRepository.delById(wyMallManageInfo));
        } else if (req.getUpdateType() == 2) {//更新操作
            BeanUtils.copyProperties(req, wyMallManageInfo);
            wyMallManageInfo.setNotifyPhones(req.getNotifyPhonesEntity().stream().map(UpdateWYMallManagerInfoReq.Phones::getValue).filter(StringUtils::isNotBlank).collect(Collectors.toList()));
            return new BizResult<>(wyMallManagerInfoRepository.updateById(wyMallManageInfo));
        }
        throw new BizException(-1, "不存在此操作类型！");
    }

    /**
     * 申请单分页查询
     */
    public BizResult<Pager<QryWYApplicationFormInfoRes>> qryApplicationFormInfoPage(QryWYApplicationFormInfoPageReq req) {
        Pager<QryWYApplicationFormInfoRes> pageInfo = wyApplicationFormInfoRepository.qryApplicationFormInfoPage(req);
        for (QryWYApplicationFormInfoRes infoDatum : pageInfo.getData()) {
            if (infoDatum.getMonthlyTime() != null) {
                infoDatum.setMonthlyTimeStr(infoDatum.getMonthlyTime() + "个月");
            }
            if (infoDatum.getMonthlyPrice() != null) {
                infoDatum.setMonthlyPriceStr(infoDatum.getMonthlyPrice() + "元");
            }
            infoDatum.setFormTypeStr(WuYueEnum.WYApplicationFormTypeEnum.getValue(infoDatum.getFormType()));
            if (infoDatum.getEffectiveDate() != null && infoDatum.getInvalidDate() != null) {
                infoDatum.setEffectiveDateStr(DateTimeUtil.getLocalDateTimeToStr(infoDatum.getEffectiveDate(), DateTimeUtil.DATE_FORMAT).concat(" -- " + DateTimeUtil.getLocalDateTimeToStr(infoDatum.getInvalidDate(),
                        DateTimeUtil.DATE_FORMAT)));
            }
            if (infoDatum.getExamineStatus() != null) {
                infoDatum.setExamineStatusStr(WuYueEnum.WYExamineStatusEnum.getValue(infoDatum.getExamineStatus()));
            }
            infoDatum.setFormStatusStr(WuYueEnum.WYFormStatusEnum.getValue(infoDatum.getFormStatus()));
            if (infoDatum.getPushStatus() != null) {
                infoDatum.setPushStatusStr(WuYueEnum.WYPushStatusEnum.getValue(infoDatum.getPushStatus()));
            }
            infoDatum.setUpdateTimeStr(DateTimeUtil.getLocalDateTimeToStr(infoDatum.getUpdateTime(), DateTimeUtil.DATETIME_FORMAT));
            if (infoDatum.getCarOwnerInfo() != null) {
                if (infoDatum.getCarOwnerInfo().getCarOwnerType() != null) {
                    infoDatum.setCarOwnerTypeStr(WuYueEnum.WYCarOwnerTypeEnum.getValue(infoDatum.getCarOwnerInfo().getCarOwnerType()));
                }
                infoDatum.setUserId(infoDatum.getCarOwnerInfo().getUserId());
                infoDatum.setCarOwnerName(infoDatum.getCarOwnerInfo().getCarOwnerName());
                infoDatum.setCarOwnerPhone(infoDatum.getCarOwnerInfo().getCarOwnerPhone());
                infoDatum.setCarNum(infoDatum.getCarOwnerInfo().getCarNum());
            }
            infoDatum.setUpdateTimeStr(DateTimeUtil.getLocalDateTimeToStr(infoDatum.getUpdateTime(), DateTimeUtil.DATETIME_FORMAT));
            infoDatum.setUpdateUser(infoDatum.getUpdator());
            if (!CollectionUtils.isEmpty(infoDatum.getPayOrderInfoList())) {
                List<QryWYPayOrderInfoRes> wyPayOrderInfoResList =
                        infoDatum.getPayOrderInfoList().stream().filter(s -> !s.getIsDel()).sorted(Comparator.comparing(QryWYPayOrderInfoRes::getPayOrderTime).reversed()).collect(Collectors.toList());
                if (!CollectionUtils.isEmpty(wyPayOrderInfoResList)) {
                    infoDatum.setPayOrderTime(wyPayOrderInfoResList.get(0).getPayOrderTime());
                    infoDatum.setPayOrderNum(wyPayOrderInfoResList.get(0).getPayOrderNum());
                    infoDatum.setPayTotalAmount(wyPayOrderInfoResList.get(0).getPayTotalAmount());
                    infoDatum.setPayStatusStr(WuYueEnum.WYPayStatusEnum.getValue(wyPayOrderInfoResList.get(0).getPayStatus()));
                    infoDatum.setPayTime(wyPayOrderInfoResList.get(0).getPayTime());
                    infoDatum.setPayTotalAmountStr(wyPayOrderInfoResList.get(0).getPayTotalAmount() + "元");
                }
            }
        }
        return new BizResult<>(pageInfo);
    }

    /**
     * 申请单详情
     */
    public BizResult<QryWYApplicationFormInfoRes> qryApplicationFormDetail(QryWYApplicationFormInfoPageReq req) {
        WYApplicationFormInfo wyApplicationFormInfo = WYApplicationFormInfo.CreateEntity(WYApplicationFormInfo.class);
        wyApplicationFormInfo.setId(req.getId());
        WYApplicationFormInfo wyApplicationFormInfoDO = wyApplicationFormInfoRepository.queryById(wyApplicationFormInfo);
        if (wyApplicationFormInfoDO == null) {
            throw new BizException(-1, "该信息不存在！");
        }
        QryWYApplicationFormInfoRes wyApplicationFormInfoResult = new QryWYApplicationFormInfoRes();
        BeanUtils.copyProperties(wyApplicationFormInfoDO, wyApplicationFormInfoResult);
        wyApplicationFormInfoResult.setFormTypeStr(WuYueEnum.WYApplicationFormTypeEnum.getValue(wyApplicationFormInfoDO.getFormType()));
        wyApplicationFormInfoResult.setEffectiveDateStr(DateTimeUtil.getLocalDateTimeToStr(wyApplicationFormInfoDO.getEffectiveDate(), DateTimeUtil.DATE_FORMAT).concat(" -- " + DateTimeUtil.getLocalDateTimeToStr(wyApplicationFormInfoDO.getInvalidDate(), DateTimeUtil.DATE_FORMAT)));
        wyApplicationFormInfoResult.setFormStatusStr(WuYueEnum.WYFormStatusEnum.getValue(wyApplicationFormInfoDO.getFormStatus()));
        QryWYCarOwnerInfoRes qryWYCarOwnerInfoRes = new QryWYCarOwnerInfoRes();
        BeanUtils.copyProperties(wyApplicationFormInfoDO.getCarOwnerInfo(), qryWYCarOwnerInfoRes);
        qryWYCarOwnerInfoRes.setCarOwnerTypeStr(WuYueEnum.WYCarOwnerTypeEnum.getValue(qryWYCarOwnerInfoRes.getCarOwnerType()));
        wyApplicationFormInfoResult.setCarOwnerInfo(qryWYCarOwnerInfoRes);
        wyApplicationFormInfoResult.setFormOrderTimeStr(DateTimeUtil.getLocalDateTimeToStr(wyApplicationFormInfoDO.getFormOrderTime(), DateTimeUtil.DATETIME_FORMAT));
        //日志信息
        List<WYApplicationFormLogRes> logResList = new ArrayList<>();
        if (!CollectionUtils.isEmpty(wyApplicationFormInfoDO.getLogInfoList())) {
            List<WYApplicationFormLogInfo> applicationFormLogInfos =
                    wyApplicationFormInfoDO.getLogInfoList().stream().filter(s -> !s.getIsDel()).sorted(Comparator.comparing(WYApplicationFormLogInfo::getCreateTime).reversed()).collect(Collectors.toList());
            for (WYApplicationFormLogInfo wyApplicationFormLogInfo : applicationFormLogInfos) {
                WYApplicationFormLogRes wyApplicationFormLogRes = new WYApplicationFormLogRes();
                BeanUtils.copyProperties(wyApplicationFormLogInfo, wyApplicationFormLogRes);
                logResList.add(wyApplicationFormLogRes);
            }
        }
        wyApplicationFormInfoResult.setLogInfoList(logResList);
        //支付订单
        List<QryWYPayOrderInfoRes> payOrderInfoResList = new ArrayList<>();
        if (!CollectionUtils.isEmpty(wyApplicationFormInfoDO.getPayOrderInfoList())) {
            List<WYPayOrderInfo> wyPayOrderInfos =
                    wyApplicationFormInfoDO.getPayOrderInfoList().stream().filter(s -> !s.getIsDel()).sorted(Comparator.comparing(WYPayOrderInfo::getPayOrderTime).reversed()).collect(Collectors.toList());
            for (WYPayOrderInfo wyPayOrderInfo : wyPayOrderInfos) {
                QryWYPayOrderInfoRes wyPayOrderInfoRes = new QryWYPayOrderInfoRes();
                BeanUtils.copyProperties(wyPayOrderInfo, wyPayOrderInfoRes);
                if (wyPayOrderInfo.getPayTime() != null) {
                    wyPayOrderInfoRes.setPayTimeStr(DateTimeUtil.getLocalDateTimeToStr(wyPayOrderInfo.getPayTime(), DateTimeUtil.DATETIME_FORMAT));
                }
                wyPayOrderInfoRes.setPayStatusStr(WuYueEnum.WYPayStatusEnum.getValue(wyPayOrderInfo.getPayStatus()));
                payOrderInfoResList.add(wyPayOrderInfoRes);
            }
        }
        wyApplicationFormInfoResult.setPayOrderInfoList(payOrderInfoResList);
        return new BizResult<>(wyApplicationFormInfoResult);
    }

    /**
     * 支付订单分页查询
     */
    public BizResult<Pager<QryWYPayOrderInfoRes>> qryWYPayOrderInfoPage(QryWYPayOrderInfoPageReq req) {
        Pager<QryWYPayOrderInfoRes> pageInfo = wyPayOrderInfoRepository.qryWYPayOrderInfoPage(req);
        for (QryWYPayOrderInfoRes infoDatum : pageInfo.getData()) {
            if (infoDatum.getPayStatus() != null) {
                infoDatum.setPayStatusStr(WuYueEnum.WYPayStatusEnum.getValue(infoDatum.getPayStatus()));
            }
            if (infoDatum.getPushStatus() != null) {
                infoDatum.setPushStatusStr(WuYueEnum.WYPushStatusEnum.getValue(infoDatum.getPushStatus()));
            }
            if (infoDatum.getPayTotalAmount() != null) {
                infoDatum.setPayTotalAmountStr(infoDatum.getPayTotalAmount() + "元");
            }
            if (infoDatum.getMonthlyTime() != null) {
                infoDatum.setMonthlyTimeStr(infoDatum.getMonthlyTime() + "个月");
            }
            if (infoDatum.getMonthlyPrice() != null) {
                infoDatum.setMonthlyPriceStr(infoDatum.getMonthlyPrice() + "元");
            }
        }
        return new BizResult<>(pageInfo);
    }

    /**
     * 吾悦月租车车主车辆列表分页查询
     */
    public BizResult<Pager<QryWYCarOwnerInfoRes>> qryCarOwnerInfoPage(QryWYCarOwnerInfoPageReq req) {
        Pager<QryWYCarOwnerInfoRes> pageInfo = wyCarOwnerInfoRepository.qryCarOwnerInfoPage(req);
        for (QryWYCarOwnerInfoRes datum : pageInfo.getData()) {
            if (datum.getCarOwnerType() != null) {
                datum.setCarOwnerTypeStr(WuYueEnum.WYCarOwnerTypeEnum.getValue(datum.getCarOwnerType()));
            }
            if (datum.getBindStatus() != null) {
                datum.setBindStatusStr(WuYueEnum.WYCarBindStatusEnum.getValue(datum.getBindStatus()));
            }
            datum.setExportId(datum.getId());
        }
        return new BizResult<>(pageInfo);
    }

    /**
     * 吾悦月租车车主车辆信息更新修改
     */
    public BizResult<Boolean> updateCarOwnerInfo(UpdateWYCarOwnerInfoReq req) {
        WYCarOwnerInfo wyCarOwnerInfo = WYCarOwnerInfo.CreateEntity(WYCarOwnerInfo.class);
        wyCarOwnerInfo.setId(req.getId());
        WYCarOwnerInfo wyCarOwnerInfoDetail = wyCarOwnerInfoRepository.queryById(wyCarOwnerInfo);
        if (wyCarOwnerInfoDetail == null) {
            throw new BizException(-1, "该信息不存在！");
        }
        if (req.getUpdateType() == 1) {//解绑
            wyCarOwnerInfo.setBindStatus(WuYueEnum.WYCarBindStatusEnum.NO_BIND.getType());
            wyCarOwnerInfo.setUnBindTime(LocalDateTime.now());
            wyCarOwnerInfo.setUnBindName(AuthContextUtil.getCurrentUser().getName());
            defaualVal(wyCarOwnerInfo);
            return new BizResult<>(wyCarOwnerInfoRepository.updateById(wyCarOwnerInfo));
        } else {
            throw new BizException(-1, "更新类型不存在！");
        }
    }

    public BizResult<QryWYCarOwnerInfoRes> qryCarOwnerInfoDetail(QryWYCarOwnerInfoPageReq req) {
        WYCarOwnerInfo wyCarOwnerInfo = WYCarOwnerInfo.CreateEntity(WYCarOwnerInfo.class);
        wyCarOwnerInfo.setId(req.getId());
        defaualVal(wyCarOwnerInfo);
        WYCarOwnerInfo carOwnerInfo = wyCarOwnerInfoRepository.queryById(wyCarOwnerInfo);
        if (carOwnerInfo == null) {
            throw new BizException(-1, "该信息不存在！");
        }
        QryWYCarOwnerInfoRes qryWYCarOwnerInfoRes = new QryWYCarOwnerInfoRes();
        BeanUtils.copyProperties(carOwnerInfo, qryWYCarOwnerInfoRes);
        if (carOwnerInfo.getCarOwnerType() != null) {
            qryWYCarOwnerInfoRes.setCarOwnerTypeStr(WuYueEnum.WYCarOwnerTypeEnum.getValue(carOwnerInfo.getCarOwnerType()));
        }
        return new BizResult<>(qryWYCarOwnerInfoRes);
    }

    public BizResult<Boolean> updateApplicationFormInfo(UpdateWYApplicationFormInfoReq req) {
        WYApplicationFormInfo wyApplicationFormInfo = WYApplicationFormInfo.CreateEntity(WYApplicationFormInfo.class);
        wyApplicationFormInfo.setId(req.getId());
        WYApplicationFormInfo wyApplicationFormInfoDetail = wyApplicationFormInfoRepository.queryById(wyApplicationFormInfo);
        if (wyApplicationFormInfoDetail == null) {
            throw new BizException(-1, "该信息不存在！");
        }
        defaualVal(wyApplicationFormInfo);
        List<WYApplicationFormLogInfo> logInfoList = wyApplicationFormInfoDetail.getLogInfoList();
        WYApplicationFormLogInfo wyApplicationFormLogInfo = WYApplicationFormLogInfo.CreateEntity(WYApplicationFormLogInfo.class);
        defaualVal(wyApplicationFormLogInfo);
        wyApplicationFormLogInfo.setFormId(wyApplicationFormInfoDetail.getFormId());
        if (req.getUpdateType() == 1) {
            //驳回
            wyApplicationFormInfo.setExamineStatus(WuYueEnum.WYExamineStatusEnum.REJECT.getType());
            wyApplicationFormInfo.setRejectReason(req.getRejectReason());
            wyApplicationFormInfo.setExamineTime(LocalDateTime.now());
            wyApplicationFormInfo.setExaminePerson(AuthContextUtil.getCurrentUser().getName());
            wyApplicationFormInfo.setFormStatus(WuYueEnum.WYFormStatusEnum.REJECT.getType());
            //设置日志信息
            wyApplicationFormLogInfo.setProcess("申请单审核驳回");
        } else if (req.getUpdateType() == 2) {
            //通过
            wyApplicationFormInfo.setExamineStatus(WuYueEnum.WYExamineStatusEnum.EXAMINE_SUCC.getType());
            wyApplicationFormInfo.setExamineTime(LocalDateTime.now());
            wyApplicationFormInfo.setExaminePerson(AuthContextUtil.getCurrentUser().getName());
            wyApplicationFormInfo.setFormStatus(WuYueEnum.WYFormStatusEnum.CAN_PAY.getType());
            String[] userGroupInfo = req.getUserGroup().split(",");
            wyApplicationFormInfo.setUserGroup(userGroupInfo[0]);
            wyApplicationFormInfo.setUserGroupId(Long.valueOf(userGroupInfo[1]));
            String[] monthRuleInfo = req.getMonthlyRule().split(",");
            wyApplicationFormInfo.setMonthlyRule(monthRuleInfo[0]);
            wyApplicationFormInfo.setMonthlyRuleId(Long.valueOf(monthRuleInfo[1]));
            wyApplicationFormInfo.setMonthlyPrice(new BigDecimal(monthRuleInfo[2]));
            wyApplicationFormInfo.setTotalMonthlyPrice(req.getTotalMonthlyPrice());
            //设置日志信息
            wyApplicationFormLogInfo.setProcess("申请单审核通过");
        } else if (req.getUpdateType() == 3) {
            //变更支付状态
            WYApplicationFormInfo formInfo = wyApplicationFormInfoRepository.queryById(wyApplicationFormInfo);
            List<WYPayOrderInfo> collect = formInfo.getPayOrderInfoList().stream().sorted(Comparator.comparing(WYPayOrderInfo::getPayOrderTime).reversed()).collect(Collectors.toList());
            if (CollectionUtils.isEmpty(collect)) {
                throw new BizException(-1, "支付信息不存在");
            }
            if (WuYueEnum.WYPayStatusEnum.PAY_SUCC.getType() == collect.get(0).getPayStatus()) {
                throw new BizException(-1, "支付状态已为支付成功！");
            }
            collect.get(0).setPayStatus(WuYueEnum.WYPayStatusEnum.PAY_SUCC.getType());
            collect.get(0).setPayTime(LocalDateTime.now());
            collect.get(0).setUpdateTime(LocalDateTime.now());
            collect.get(0).setUpdatorId(AuthContextUtil.getCurrentUser().getId());
            collect.get(0).setUpdator(AuthContextUtil.getCurrentUser().getName());
            wyApplicationFormInfo.setPayOrderInfoList(collect);
            //设置日志信息
            wyApplicationFormLogInfo.setProcess("变更支付状态");
            //变更申请单状态
            wyApplicationFormInfo.setFormStatus(WuYueEnum.WYFormStatusEnum.PAY_SUCC.getType());
            //更新支付订单信息
            WYPayOrderInfo payOrderInfo = WYPayOrderInfo.CreateEntity(WYPayOrderInfo.class);
            payOrderInfo.setId(collect.get(0).getId());
            payOrderInfo.setPayStatus(WuYueEnum.WYPayStatusEnum.PAY_SUCC.getType());
            payOrderInfo.setPayTime(LocalDateTime.now());
            defaualVal(payOrderInfo);
            Boolean flag = wyPayOrderInfoRepository.updateById(payOrderInfo);
            if (!flag) {
                throw new BizException(-1, "更新支付订单信息失败");
            }
        } else if (req.getUpdateType() == 4) {
            //变更推送状态
            if (wyApplicationFormInfoDetail.getPushStatus() != null && WuYueEnum.WYPushStatusEnum.PUSH_SUCC.getType() == wyApplicationFormInfoDetail.getPushStatus()) {
                throw new BizException(-1, "推送状态已为推送成功！");
            }
            if (!CollectionUtils.isEmpty(wyApplicationFormInfoDetail.getPayOrderInfoList())) {
                List<WYPayOrderInfo> collect = wyApplicationFormInfoDetail.getPayOrderInfoList().stream().sorted(Comparator.comparing(WYPayOrderInfo::getPayOrderTime).reversed()).collect(Collectors.toList());
                if (CollectionUtils.isEmpty(collect)) {
                    throw new BizException(-1, "支付信息不存在，不支持变更");
                }
                if (WuYueEnum.WYPayStatusEnum.PAY_SUCC.getType() != collect.get(0).getPayStatus()) {
                    throw new BizException(-1, "请先变更支付状态为支付成功！");
                }
                //更新支付订单信息
                WYPayOrderInfo payOrderInfo = WYPayOrderInfo.CreateEntity(WYPayOrderInfo.class);
                payOrderInfo.setId(collect.get(0).getId());
                payOrderInfo.setPushStatus(WuYueEnum.WYPushStatusEnum.PUSH_SUCC.getType());
                defaualVal(payOrderInfo);
                Boolean flag = wyPayOrderInfoRepository.updateById(payOrderInfo);
                if (!flag) {
                    throw new BizException(-1, "更新支付订单推送信息失败");
                }
            }
            wyApplicationFormInfo.setPushStatus(WuYueEnum.WYPushStatusEnum.PUSH_SUCC.getType());
            //设置日志信息
            wyApplicationFormLogInfo.setProcess("变更推送状态");
        } else {
            throw new BizException(-1, "更新类型不存在！");
        }
        logInfoList.add(wyApplicationFormLogInfo);
        wyApplicationFormInfo.setLogInfoList(logInfoList);
        Boolean flag = wyApplicationFormInfoRepository.updateById(wyApplicationFormInfo);
        if (flag && (req.getUpdateType() == 2 || req.getUpdateType() == 1)) {
            String smsMessage = "";
            if (req.getUpdateType() == 1) {
                //驳回通知短信内容
                smsMessage = "尊敬的" + wyApplicationFormInfoDetail.getCarOwnerInfo().getCarNum() + "车主，您的包月申请已被驳回，请进入小程序查看原因后重新提交申请。";
            }
            if (req.getUpdateType() == 2) {
                //计算时间
                Date examineTime = DateTimeUtil.LocalDateTimeToDate(wyApplicationFormInfo.getExamineTime());
                String finishTime = DateTimeUtil.getDateToStr(DateTimeUtil.getNextDay(examineTime), DateTimeUtil.DATETIME_FORMAT);
                //通过通知短信内容
                smsMessage = "尊敬的" + wyApplicationFormInfoDetail.getCarOwnerInfo().getCarNum() + "车主，您的包月申请已审核通过，请在" + finishTime + "前进入小程序完成支付，过期申请将自动取消。";
            }
            //审核通过或驳回发短信给车主
            AnyResponse smsResult = smsClinet.Send(new SendSmsRequest(wyApplicationFormInfoDetail.getMallid(), wyApplicationFormInfoDetail.getCarOwnerInfo().getCarOwnerPhone(), new ArrayList<>(), smsMessage, 0, "w3wp"
                    , 1));
            if (smsResult == null || smsResult.getCode() != 1) {
                log.warn("申请单审核完成，发送通知用户短信失败！ 结果为：" + JsonUtil.obj2String(smsResult));
                throw new BizException(-2, "申请单审核完成，发送通知用户短信失败！");
            }
        }
        return new BizResult<>(flag);
    }

    public BizResult<Boolean> pushApplicationFormInfo(UpdateWYApplicationFormInfoReq req) {
        WYApplicationFormInfo wyApplicationFormInfo = WYApplicationFormInfo.CreateEntity(WYApplicationFormInfo.class);
        wyApplicationFormInfo.setId(req.getId());
        WYApplicationFormInfo wyApplicationFormInfoDetail = wyApplicationFormInfoRepository.queryById(wyApplicationFormInfo);
        if (wyApplicationFormInfoDetail == null) {
            throw new BizException(-1, "该信息不存在！");
        }
        if (wyApplicationFormInfoDetail.getParkInfo() == null) {
            throw new BizException(-1, "车场信息不存在！");
        }
        if (wyApplicationFormInfoDetail.getCarOwnerInfo() == null) {
            throw new BizException(-1, "车主信息不存在！");
        }
        if (CollectionUtils.isEmpty(wyApplicationFormInfoDetail.getPayOrderInfoList())) {
            throw new BizException(-1, "支付订单信息不存在！");
        }
        if (WuYueEnum.WYExamineStatusEnum.EXAMINE_SUCC.getType() != wyApplicationFormInfoDetail.getExamineStatus()) {
            throw new BizException(-1, "申请单未审核通过！");
        }
        if (wyApplicationFormInfoDetail.getPushStatus() != null && WuYueEnum.WYPushStatusEnum.PUSH_SUCC.getType() == wyApplicationFormInfoDetail.getPushStatus()) {
            throw new BizException(-1, "推送状态已为推送成功！");
        }
        List<WYPayOrderInfo> collect = wyApplicationFormInfoDetail.getPayOrderInfoList().stream().sorted(Comparator.comparing(WYPayOrderInfo::getPayOrderTime).reversed()).collect(Collectors.toList());
        if (WuYueEnum.WYPayStatusEnum.PAY_SUCC.getType() != collect.get(0).getPayStatus()) {
            throw new BizException(-1, "支付状态不为支付成功！");
        }
        AnyResponse response = new AnyResponse();
        if (!wyApplicationFormInfoDetail.getHasParkInfo()) {
            List<String> arr = new ArrayList<>() {{
                add(wyApplicationFormInfoDetail.getParkInfo().getParkNum());
                add(wyApplicationFormInfoDetail.getCarOwnerInfo().getCarOwnerName());
                add(wyApplicationFormInfoDetail.getCarOwnerInfo().getCarNum());
                add(wyApplicationFormInfoDetail.getCarOwnerInfo().getCarOwnerPhone());
                add(wyApplicationFormInfoDetail.getEffectiveDate().format(DateTimeFormatter.ofPattern("yyyy-MM-dd")));
                add(wyApplicationFormInfoDetail.getInvalidDate().format(DateTimeFormatter.ofPattern("yyyy-MM-dd")));
                add(wyApplicationFormInfoDetail.getUserGroupId() + "");
                add(wyApplicationFormInfoDetail.getMonthlyRuleId() + "");
                add(wyApplicationFormInfoDetail.getTotalMonthlyPrice() + "");
                add(wyApplicationFormInfoDetail.getTotalMonthlyPrice() + "");
                add(wyApplicationFormInfoDetail.getCarOwnerInfo().getPlateColor()==null?"":wyApplicationFormInfoDetail.getCarOwnerInfo().getPlateColor()+"");
            }};
            response = thirdApi.AnyMallCard(new AnyRequest("UserCarRService.addUserCar0", arr, wyApplicationFormInfoDetail.getMallid()));
        }
        if (wyApplicationFormInfoDetail.getHasParkInfo()) {
            List<String> arr = new ArrayList<>() {{
                add(wyApplicationFormInfoDetail.getParkInfo().getParkNum());
                add(wyApplicationFormInfoDetail.getCarOwnerInfo().getCarNum());
                add(wyApplicationFormInfoDetail.getCarOwnerInfo().getCarOwnerPhone());
                add(wyApplicationFormInfoDetail.getEffectiveDate().format(DateTimeFormatter.ofPattern("yyyy-MM-dd")));
                add(wyApplicationFormInfoDetail.getInvalidDate().format(DateTimeFormatter.ofPattern("yyyy-MM-dd")));
                add(wyApplicationFormInfoDetail.getTotalMonthlyPrice() + "");
                add(wyApplicationFormInfoDetail.getTotalMonthlyPrice() + "");
            }};
            if (wyApplicationFormInfoDetail.getEffectiveMode() == WuYueEnum.WYEffectiveMode.PRO_MONTH.getType()) {
                arr = new ArrayList<>() {{
                    add(wyApplicationFormInfoDetail.getParkInfo().getParkNum());
                    add(wyApplicationFormInfoDetail.getCarOwnerInfo().getCarNum());
                    add(wyApplicationFormInfoDetail.getCarOwnerInfo().getCarOwnerPhone());
                    add("");
                    add(wyApplicationFormInfoDetail.getInvalidDate().format(DateTimeFormatter.ofPattern("yyyy-MM-dd")));
                    add(wyApplicationFormInfoDetail.getTotalMonthlyPrice() + "");
                    add(wyApplicationFormInfoDetail.getTotalMonthlyPrice() + "");
                }};
            }
            arr.add(wyApplicationFormInfoDetail.getCarOwnerInfo().getPlateColor()==null?"":wyApplicationFormInfoDetail.getCarOwnerInfo().getPlateColor()+"");
            response = thirdApi.AnyMallCard(new AnyRequest("UserCarRService.upUserCar", arr, wyApplicationFormInfoDetail.getMallid()));
        }
        if (response == null) {
            throw new BizException(-1, "重新推送失败！");
        }
        if (response.getCode() == 1) {
            defaualVal(wyApplicationFormInfo);
            List<WYApplicationFormLogInfo> logInfoList = wyApplicationFormInfoDetail.getLogInfoList();
            WYApplicationFormLogInfo wyApplicationFormLogInfo = WYApplicationFormLogInfo.CreateEntity(WYApplicationFormLogInfo.class);
            defaualVal(wyApplicationFormLogInfo);
            wyApplicationFormLogInfo.setFormId(wyApplicationFormInfoDetail.getFormId());
            wyApplicationFormLogInfo.setProcess("重新推送成功");
            logInfoList.add(wyApplicationFormLogInfo);
            wyApplicationFormInfo.setLogInfoList(logInfoList);
            wyApplicationFormInfo.setPushStatus(WuYueEnum.WYPushStatusEnum.PUSH_SUCC.getType());
            Boolean flag = wyApplicationFormInfoRepository.updateById(wyApplicationFormInfo);
            if (!flag) {
                throw new BizException(-1, "推送成功，申请单信息更新失败！");
            }
            //更新支付订单信息
            WYPayOrderInfo payOrderInfo = WYPayOrderInfo.CreateEntity(WYPayOrderInfo.class);
            payOrderInfo.setId(collect.get(0).getId());
            payOrderInfo.setPushStatus(WuYueEnum.WYPushStatusEnum.PUSH_SUCC.getType());
            defaualVal(payOrderInfo);
            Boolean pushFlag = wyPayOrderInfoRepository.updateById(payOrderInfo);
            if (!pushFlag) {
                throw new BizException(-1, "推送成功，更新订单推送状态失败！");
            }
            return new BizResult<>(Boolean.TRUE);
        } else {
            log.info("重新推送失败：" + response.getMessage());
            defaualVal(wyApplicationFormInfo);
            List<WYApplicationFormLogInfo> logInfoList = wyApplicationFormInfoDetail.getLogInfoList();
            WYApplicationFormLogInfo wyApplicationFormLogInfo = WYApplicationFormLogInfo.CreateEntity(WYApplicationFormLogInfo.class);
            defaualVal(wyApplicationFormLogInfo);
            wyApplicationFormLogInfo.setFormId(wyApplicationFormInfoDetail.getFormId());
            wyApplicationFormLogInfo.setProcess("重新推送失败：" + response.getMessage());
            logInfoList.add(wyApplicationFormLogInfo);
            wyApplicationFormInfo.setLogInfoList(logInfoList);
            Boolean flag = wyApplicationFormInfoRepository.updateById(wyApplicationFormInfo);
            return new BizResult<>(Boolean.FALSE);
        }
    }

    public BizResult<QryMonthlyRuleInfoRes> qryMonthlyRuleInfo(QryWYApplicationFormInfoPageReq req) {
        WYApplicationFormInfo wyApplicationFormInfo = WYApplicationFormInfo.CreateEntity(WYApplicationFormInfo.class);
        wyApplicationFormInfo.setId(req.getId());
        WYApplicationFormInfo formDetail = wyApplicationFormInfoRepository.queryById(wyApplicationFormInfo);
        if (formDetail == null) {
            throw new BizException(-1, "申请单信息不存在！");
        }
        if (formDetail.getParkInfo() == null) {
            throw new BizException(-1, "车场信息不存在！");
        }
        //        HashMap<String, String> h = new HashMap<>();
        //        h.put("parkId", formDetail.getParkInfo().getParkId());
        //        List<String> arr = new ArrayList<>() {{
        //            add(JsonUtil.obj2String(h));
        //        }};
        List<String> arr = new ArrayList<>() {{
            add(formDetail.getParkInfo().getParkNum());
        }};
        AnyResponse anyResponse = thirdApi.AnyMallCard(new AnyRequest("UserCarRService.getRule", arr, formDetail.getMallid()));
        if (anyResponse == null) {
            throw new BizException(-1, "查询用户组、包月规则信息不存在！");
        }
        QryMonthlyRuleInfoRes qryMonthlyRuleInfoRes = new QryMonthlyRuleInfoRes();
        ArrayList<QryMonthlyRuleInfoRes.Rule> rules = new ArrayList<>();
        ArrayList<QryMonthlyRuleInfoRes.Group> groups = new ArrayList<>();
        if (anyResponse.getCode() == 1) {
            ThirdUserCarRuleRes thirdUserCarRuleRes = anyResponse.getFormatData(ThirdUserCarRuleRes.class);
            if (thirdUserCarRuleRes != null) {
                if (!CollectionUtils.isEmpty(thirdUserCarRuleRes.getRuleList())) {
                    for (ThirdUserCarRuleRes.Rule res : thirdUserCarRuleRes.getRuleList()) {
                        QryMonthlyRuleInfoRes.Rule rule = new QryMonthlyRuleInfoRes.Rule();
                        BeanUtils.copyProperties(res, rule);
                        String rulename = res.getRulename();
                        if (StringUtils.isBlank(rulename)) {
                            rulename = "-";
                        }
                        String ruleid = res.getRuleid();
                        if (ruleid == null) {
                            ruleid = "-1";
                        }
                        Double price = res.getPrice();
                        if (price == null) {
                            price = 0.00;
                        }
                        rule.setValue(rulename + "," + ruleid + "," + price);
                        rules.add(rule);
                    }
                }
                if (!CollectionUtils.isEmpty(thirdUserCarRuleRes.getGroupList())) {
                    for (ThirdUserCarRuleRes.Group res : thirdUserCarRuleRes.getGroupList()) {
                        QryMonthlyRuleInfoRes.Group group = new QryMonthlyRuleInfoRes.Group();
                        BeanUtils.copyProperties(res, group);
                        group.setValue(res.getUsergroupname() + "," + res.getUsergroupid());
                        groups.add(group);
                    }
                }
            }
        } else {
            throw new BizException(-1, anyResponse.getMessage());
        }
        qryMonthlyRuleInfoRes.setRuleList(rules);
        qryMonthlyRuleInfoRes.setGroupList(groups);
        return new BizResult<>(qryMonthlyRuleInfoRes);
    }

    public BizResult<QryMonthlyRuleInfoRes> qryMonthlyRuleInfoV2(BaseMallIDRequest req) {
        var mall = wyMallManagerInfoRepository.queryOneByMallId(req.getMallID());
        if (mall == null) {
            throw new BizException(0, "mallid错误");
        }
        QryMonthlyRuleInfoRes qryMonthlyRuleInfoRes = new QryMonthlyRuleInfoRes();
        ArrayList<QryMonthlyRuleInfoRes.Rule> rules = new ArrayList<>();
        ArrayList<QryMonthlyRuleInfoRes.Group> groups = new ArrayList<>();
        for (WYParkInfo parkInfo : mall.getParkInfos()) {
            List<String> arr = new ArrayList<>() {{
                add(parkInfo.getParkNum());
            }};
            AnyResponse anyResponse = thirdApi.AnyMallCard(new AnyRequest("UserCarRService.getRule", arr, req.getMallID()));
            if (anyResponse == null) {
                throw new BizException(-1, "查询用户组、包月规则信息不存在！");
            }
            if (anyResponse.getCode() == 1) {
                ThirdUserCarRuleRes thirdUserCarRuleRes = anyResponse.getFormatData(ThirdUserCarRuleRes.class);
                if (thirdUserCarRuleRes != null) {
                    if (!CollectionUtils.isEmpty(thirdUserCarRuleRes.getRuleList())) {
                        for (ThirdUserCarRuleRes.Rule res : thirdUserCarRuleRes.getRuleList()) {
                            QryMonthlyRuleInfoRes.Rule rule = new QryMonthlyRuleInfoRes.Rule();
                            BeanUtils.copyProperties(res, rule);
                            String rulename = res.getRulename();
                            if (StringUtils.isBlank(rulename)) {
                                rulename = "-";
                            }
                            String ruleid = res.getRuleid();
                            if (ruleid == null) {
                                ruleid = "-1";
                            }
                            Double price = res.getPrice();
                            if (price == null) {
                                price = 0.00;
                            }
                            rule.setValue(rulename + "," + ruleid + "," + price);
                            rules.add(rule);
                        }
                    }
                    if (!CollectionUtils.isEmpty(thirdUserCarRuleRes.getGroupList())) {
                        for (ThirdUserCarRuleRes.Group res : thirdUserCarRuleRes.getGroupList()) {
                            QryMonthlyRuleInfoRes.Group group = new QryMonthlyRuleInfoRes.Group();
                            BeanUtils.copyProperties(res, group);
                            group.setValue(res.getUsergroupname() + "," + res.getUsergroupid());
                            groups.add(group);
                        }
                    }
                }
            } else {
                throw new BizException(-1, anyResponse.getMessage());
            }
        }
        qryMonthlyRuleInfoRes.setRuleList(rules);
        qryMonthlyRuleInfoRes.setGroupList(groups);
        return new BizResult<>(qryMonthlyRuleInfoRes);
    }

    public Boolean applicationCopy(ApplicationCopyRequest request) {
        var result = false;
        var prototype = wyApplicationFormInfoRepository.queryById(request.getApplicationId());
        if (prototype == null) {
            throw new BizException(0, "未找到申请单");
        }
        if (prototype.getMallid() == request.getMallID()) {
            throw new BizException(0, "同步的商场不能与申请单的商场一致");
        }
        if (prototype.getExamineStatus() != WuYueEnum.WYExamineStatusEnum.EXAMINE_SUCC.getType() && (prototype.getFormStatus() != WuYueEnum.WYFormStatusEnum.PAY_SUCC.getType() || prototype.getFormStatus() != WuYueEnum.WYFormStatusEnum.PAYSUCC_NOPUSH.getType())) {
            throw new BizException(0, "当前申请单状态异常");
        }
        WYMallManageInfo mallParks = wyMallManagerInfoRepository.queryOneByMallId(request.getMallID());
        WYMallManageInfo prototypemallParks = wyMallManagerInfoRepository.queryOneByMallId(prototype.getMallid());
        boolean isup=false;
        for (WYParkInfo parkInfo : mallParks.getParkInfos()) {
            List<String> arr = new ArrayList<>() {{
                add(parkInfo.getParkNum());
                add(prototype.getCarOwnerInfo().getCarNum());
                add(prototype.getCarOwnerInfo().getPlateColor()==null?"":prototype.getCarOwnerInfo().getPlateColor()+"");
            }};
            var thrdResult = thirdApi.AnyMallCard(new AnyRequest("UserCarRService.userCarInfo", arr, mallParks.getMallid()));
            if (thrdResult.getCode() == 1 && !StrUtil.isEmpty(thrdResult.getData())) {
                List<MonCardInfo> monCardinfo = thrdResult.getFormatData(List.class, MonCardInfo.class);
                if (!monCardinfo.isEmpty()) {
                    if (monCardinfo.stream().filter(x -> DateTimeUtil.getLocalDateTimeFromStr(x.getValidendtime(), "yyyy-MM-dd HH:mm:ss").isAfter(prototype.getInvalidDate())).count() > 0) {
                        throw new BizException(0, "目标商场月租结束日期超过当前申请单结束日期");
                    }
                    isup = true;
                }
            }
        }
        MonthCarSync entity = new MonthCarSync();
        entity.setMallid(prototype.getMallid());
        entity.setMallName(prototypemallParks.getMallName());
        entity.setFormId(prototype.getFormId());
        entity.setTargetMallId(request.getMallID());
        entity.setTargetMallName(mallParks.getMallName());
        entity.setMonthlyRule(request.getMonthlyRule());
        entity.setUserGroup(request.getUserGroup());
        entity.setMonthlyRuleId(request.getMonthlyRuleId());
        entity.setUserGroupId(request.getUserGroupId());
        entity.setWyCarOwnerInfo(prototype.getCarOwnerInfo());
        entity.setEffectiveDate(prototype.getEffectiveDate());
        entity.setInvalidDate(prototype.getInvalidDate());
        for (WYParkInfo parkInfo : mallParks.getParkInfos()) {
            List<String> arr = new ArrayList<>() {{
                add(parkInfo.getParkNum());
                add(entity.getWyCarOwnerInfo().getCarOwnerName());
                add(entity.getWyCarOwnerInfo().getCarNum());
                add(entity.getWyCarOwnerInfo().getCarOwnerPhone());
                add(entity.getEffectiveDate().format(DateTimeFormatter.ofPattern("yyyy-MM-dd")));
                add(entity.getInvalidDate().format(DateTimeFormatter.ofPattern("yyyy-MM-dd")));
                add(entity.getUserGroupId() + "");
                add(entity.getMonthlyRuleId() + "");
                add("0");
                add("0");
                add(entity.getWyCarOwnerInfo().getPlateColor()==null?"":entity.getWyCarOwnerInfo().getPlateColor()+"");
            }};
            AnyResponse thrdResult;
            if(isup){
                arr=new ArrayList<>(){{
                    add(parkInfo.getParkNum());
                    add(entity.getWyCarOwnerInfo().getCarNum());
                    add(entity.getWyCarOwnerInfo().getCarOwnerPhone());
                    add("");
                    add(entity.getInvalidDate().format(DateTimeFormatter.ofPattern("yyyy-MM-dd")));
                    add("0");
                    add("0");
                    add(entity.getWyCarOwnerInfo().getPlateColor()==null?"":entity.getWyCarOwnerInfo().getPlateColor()+"");
                }};
                thrdResult = thirdApi.AnyMallCard(new AnyRequest("UserCarRService.upUserCar", arr, request.getMallID()));
            }else {
                thrdResult = thirdApi.AnyMallCard(new AnyRequest("UserCarRService.addUserCar0", arr, request.getMallID()));
            }
            entity.setSyncMsg(thrdResult.getMessage());
            if (thrdResult.getCode() == 1) {
                result = true;
            }else {
                result=false;
                break;
            }
        }
        entity.setSyncResult(result);
        defaualVal(entity);
        monthCarSyncRepository.saveEntity(entity);
        if(!result){
            throw new BizException(0,entity.getSyncMsg());
        }
        return result;
    }

    public Pager<ApplicationCopyListResponse> applicationCopyList(ApplicationCopyListRequest request) {
        Criteria where = Criteria.where("_id").gt(0);
        if(request.getMallID()!=null){
            where=where.orOperator(Criteria.where("TargetMallId").is(request.getMallID()),Criteria.where("MallID").is(request.getMallID()));
        }
        if (!StrUtil.isBlank(request.getCarNum())) {
            where = contain(where, "WYCarOwnerInfo.CarNum", request.getCarNum());
        }
        if (!StrUtil.isBlank(request.getUserName())) {
            where = contain(where, "WYCarOwnerInfo.CarOwnerName", request.getUserName());
        }
        if(!StrUtil.isBlank(request.getFormId())){
            where = contain(where, "FormId", request.getFormId());
        }
        if(!StrUtil.isBlank(request.getUserGroup())){
            where = contain(where, "UserGroup", request.getUserGroup());
        }
        if(!StrUtil.isBlank(request.getMonthlyRule())){
            where = contain(where, "MonthlyRule", request.getMonthlyRule());
        }
        return monthCarSyncRepository.getPage(request.getPageModel(), where, ApplicationCopyListResponse.class);
    }

}
