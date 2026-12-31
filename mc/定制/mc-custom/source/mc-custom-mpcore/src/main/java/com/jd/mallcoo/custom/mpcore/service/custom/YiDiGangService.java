package com.jd.mallcoo.custom.mpcore.service.custom;

import java.io.InputStream;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.function.Consumer;
import java.util.function.Function;
import java.util.stream.Collectors;

import cn.hutool.core.util.StrUtil;
import com.alibaba.excel.util.CollectionUtils;
import com.google.common.base.Joiner;
import com.jd.mallcoo.auto.repository.BaseRepository;
import com.jd.mallcoo.custom.common.enums.*;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.common.utils.StatusUtil;
import com.jd.mallcoo.custom.contract.dto.yidigang.QueryCarInfoRequest;
import com.jd.mallcoo.custom.contract.dto.yidigang.QueryCarInfoResponse;
import com.jd.mallcoo.custom.mp.contract.dto.yidigang.SaveGlobalGreenValueRequest;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.ChangeStatusRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.yidigang.*;
import com.jd.mallcoo.custom.mp.contract.dto.yidigang.greentask.*;
import com.jd.mallcoo.custom.mp.contract.request.yidigang.*;
import com.jd.mallcoo.custom.mp.contract.request.yidigang.UserTypeManager;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.CarNumsRes;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.QryConfigRes;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.QryInvoicingConfigRes;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.QryMonthCarInfoPageRes;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.QryMonthCarUserPageRes;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.QryPayOrderInfoPageRes;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetShopInfoRequest;
import com.jd.mallcoo.custom.mpcore.client.shopping.ShoppingClient;
import com.jd.mallcoo.custom.mpcore.client.shopping.dto.GetDetailListRequest;
import com.jd.mallcoo.custom.mpcore.client.shopping.dto.GetProductListRequest;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.AnyRequest;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.ThirdApi;
import com.jd.mallcoo.custom.mpcore.repository.mongo.IRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.yidigang.*;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.service.middle.yidigang.ChangeOrderLogModel;
import com.jd.mallcoo.custom.mpcore.utils.EasyExcelUtils;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLogExtend;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;

import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;


@Service
public class YiDiGangService extends ServiceBase {

    @Autowired
    private GlobalConfigRepository configRepository;

    @Autowired
    private MonthCarUserRepository monthCarUserRepository;

    @Autowired
    private MonthCarInfoRepository monthCarInfoRepository;

    @Autowired
    private PayOrderInfoRepository payOrderInfoRepository;

    @Autowired
    private InvoicingConfigRepository invoicingConfigRepository;

    @Autowired
    private YDGMCWhiteListRepository ydgmcWhiteListRepository;

    @Autowired
    private YDGActivityTicketConfigRepository ticketConfigRepository;

    @Autowired
    private ThirdApi thirdApi;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private ShoppingClient shoppingClient;
    @Autowired
    private MallClient mallClient;

    @Autowired
    private YDGSelectShopRepository selectShopRepository;
    @Autowired
    private YDGSelectProductRepository selectProductRepository;

    @Resource
    private IRepository<YDGCompany> ydgCompanyIRepository;

    @Resource
    private IRepository<YDGUserType> ydgUserTypeIRepository;

    @Resource
    private IRepository<OperateLogExtend> operateLogExtendIRepository;

    @Resource
    private BaseRepository<GreenValueTask> GreenValueTaskRepository;
    @Resource
    private BaseRepository<GreenValueGlobalConfig> GreenValueGlobalConfigRepository;
    @Resource
    private BaseRepository<GreenValueRecord> GreenValueRecordRepository;
    @Resource
    private BaseRepository<UserGreenValue> UserGreenValueRepository;
    @Resource
    private BaseRepository<UserTaskRecord> UserTaskRecordRepository;

    //region 月租车

    /**
     * 查询停简单用户组
     *
     * @param request
     * @return
     */
    public List<QueryUsergroupResponse.UserGroup> queryUsergroup(BaseMallIDRequest request) {
        List<QueryUsergroupResponse.UserGroup> result = new ArrayList<>();
        Integer index = 0;
        Map<String, String> data = new HashMap<>();
        data.put("start", (index) + "");
        data.put("limit", "1000");
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("tcRentSetqueryUsergroup");
            setArgs(new ArrayList<>() {{
                add(JsonUtil.obj2String(data));
            }});
        }});
        if (resp.getCode() == 1) {
            var d = resp.getFormatData(QueryUsergroupResponse.class);
            if ("T".equals(d.getReturnCode())) {
                result.addAll(d.getUsergroupList());
                List<Map<String, String>> param = new ArrayList<>();
                do {
                    Map<String, String> tmpdata = new HashMap<>();
                    tmpdata.put("start", (++index) + "");
                    tmpdata.put("limit", "1000");
                    param.add(tmpdata);
                } while (index <= Long.parseLong(d.getTotalCount()));
                for (var item : param) {
                    asyncService.asyncDo(() -> {
                        var tmpResp = thirdApi.AnyMallCard(new AnyRequest() {{
                            setMallID(request.getMallID());
                            setMethod("tcRentSetqueryUsergroup");
                            setArgs(new ArrayList<>() {{
                                add(JsonUtil.obj2String(item));
                            }});
                        }});
                        if (tmpResp.getCode() == 1) {
                            var tmpd = resp.getFormatData(QueryUsergroupResponse.class);
                            if (tmpd.getUsergroupList() != null && "T".equals(tmpd.getReturnCode())) {
                                synchronized (result) {
                                    result.addAll(tmpd.getUsergroupList());
                                }
                            }
                        }
                    });
                }
            }
        }
        return result.stream().distinct().collect(Collectors.toList());
    }


    /**
     * 获取公司信息
     *
     * @param request
     * @return
     */
    public List<CompanyResponse> getydgCompanys(BaseMallIDRequest request) {
        var list = ydgCompanyIRepository.query(createMallIdCriteria(request).and("IsEnable").is(true));
        return list.stream().map(x -> new CompanyResponse() {{
            setCompanyName(x.getCnName());
            setId(x.getId());
            setBuildid(x.getBuildid());
            setBuildName(x.getBuildName());
        }}).collect(Collectors.toList());
    }

    /**
     * 获取月租车全局配置
     *
     * @param request
     * @return
     */
    public BizResult<QryConfigRes> qryGlobalConfig(QryConfigRequest request) {
        GlobalConfig globalConfig = configRepository.qryGlobalConfig(request);
        QryConfigRes qryConfigRes = new QryConfigRes();
        if (globalConfig == null) {
            return new BizResult<>(qryConfigRes);
        }
        BeanUtils.copyProperties(globalConfig, qryConfigRes);
        for (com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.UserTypeManager manager : globalConfig.getUserTypeManagerList()) {
            UserTypeManager userTypeManager = new UserTypeManager();
            BeanUtils.copyProperties(manager, userTypeManager);
//            if (CarUserEnum.ORDINARY_USER.getCode() == manager.getUserType()) {
//                qryConfigRes.setUserTypeManagerOne(userTypeManager);
//            } else if (CarUserEnum.INTERNAL_USER.getCode() == manager.getUserType()) {
//                qryConfigRes.setUserTypeManagerTwo(userTypeManager);
//                userTypeManager.setCompanyIdsResList();
//            } else {
//                qryConfigRes.setUserTypeManagerThree(userTypeManager);
//            }
        }
        return new BizResult<>(qryConfigRes);
    }

    /**
     * 保存月租车全局配置
     *
     * @param request
     * @return
     */
    public BizResult<Boolean> SaveConfig(SaveConfigRequest request) {
        //入参构建
//        request.doList();
        //实体构建
        GlobalConfig entity = GlobalConfig.CreateEntity(GlobalConfig.class);
        BeanUtils.copyProperties(request, entity);
        List<com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.UserTypeManager> userTypeManagers = new ArrayList<>();
//        for (UserTypeManager userTypeManager : request.getUserTypeManagerList()) {
//            com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.UserTypeManager manager = new com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.UserTypeManager();
//            BeanUtils.copyProperties(userTypeManager, manager);
//            userTypeManagers.add(manager);
//        }
        entity.setUserTypeManagerList(userTypeManagers);
        entity.setBizStatus(1);
        entity.setMallid(request.getMallID());
        defaualVal(entity);
        //判断是否是修改
        QryConfigRequest req = new QryConfigRequest();
        req.setMallID(request.getMallID());
        GlobalConfig globalConfig = configRepository.qryGlobalConfig(req);
        if (globalConfig != null) {
            entity.setId(globalConfig.getId());
        }
        //修改或新增
        GlobalConfig globalConfigSaveOrUpdate = configRepository.saveEntity(entity);
        //修改操作
        if (globalConfig != null && globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>(true);
    }

    /**
     * 查询月租车用户列表
     *
     * @param req
     * @return
     */
    public BizResult<Pager<QryMonthCarUserPageRes>> qryMonthCarUserPage(QryMonthCarUserPageReq req) {
        var list = ydgUserTypeIRepository.query(createMallIdCriteria(req));
        Pager<QryMonthCarUserPageRes> pageInfo = monthCarUserRepository.qryMonthCarUserPage(req);
        for (QryMonthCarUserPageRes datum : pageInfo.getData()) {
            var temp = list.stream().filter(x -> x.getId() == datum.getUserType()).findFirst();
            temp.ifPresent(ydgUserType -> datum.setUserTypeStr(ydgUserType.getTypeName()));
            datum.setUserStatusStr(UserStatusEnum.getDesc(datum.getUserStatus()));
            if (datum.getAuthTime() != null) {
                datum.setAuthTimeStr(DateTimeUtil.getLocalDateTimeToStr(datum.getAuthTime(), DateTimeUtil.DATETIME_FORMAT));
            }
        }
        return new BizResult<>(pageInfo);
    }

    /**
     * 解绑车牌
     *
     * @param request
     * @param TJD_carinfoId
     * @param monthCarUser
     * @return
     */
    private boolean unbindCardNO(UpdateMonthCarUserReq request, String TJD_carinfoId, MonthCarUser monthCarUser) {
        var curruser = getCurrUser();
        DeleteCarInfoRequest req = new DeleteCarInfoRequest() {{
            setCarinfoId(TJD_carinfoId);
            setOperatorId(curruser.getId() + "");
            setOperatorLogin(curruser.getName());
        }};
        var delCardResp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("tcRentSetdeleteCarInfo");
            setArgs(new ArrayList<>() {{
                add(JsonUtil.obj2String(req));
                add(monthCarUser.gettJD_userinfoId());
            }});
        }});
        if (delCardResp.getCode() == 1) {
            return true;
        } else {
            return false;
        }
    }

    /**
     * 冻结、解冻、解绑
     *
     * @param req
     * @return
     */
    public BizResult<Boolean> updateMonthCarUser(UpdateMonthCarUserReq req) {
        MonthCarUser queryById = monthCarUserRepository.queryById(req.getId());
        if (queryById == null) {
            throw new BizException(0, "此信息不存在！");
        }
        MonthCarUser monthCarUser = MonthCarUser.CreateEntity(MonthCarUser.class);

        QueryCarInfoRequest.QueryCarInfoRequestV2 q = new QueryCarInfoRequest.QueryCarInfoRequestV2() {{
            setUserinfoId(queryById.gettJD_userinfoId());
            setStart(0);
            setLimit(10);
        }};
        var queryRes = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(req.getMallID());
            setMethod("tcRentSetqueryCarInfo");
            setArgs(new ArrayList<>() {{
                add(JsonUtil.obj2String(q));
            }});
        }});

        if (queryRes.getCode() != 1) {
            throw new BizException(queryRes.getCode(), queryRes.getMessage());
        }
        var qcResp = queryRes.getFormatData(QueryCarInfoResponse.class);

        boolean noerror = true;
        switch (req.getUpdateType()) {
            case 1://冻结
                var orderCount = payOrderInfoRepository.count(Criteria.where("UserId").is(queryById.getUserId()).and("InvalidTime").gt(LocalDateTime.now()).and("PayStatus").is(PayStatusEnum.PAY_SUCCESS.getCode()));
                if (orderCount > 0) {
                    throw new BizException(0, "用户存在生效中或者待生效的订单");
                }
                monthCarUser.setUserStatus(UserStatusEnum.FREEZE.getCode());
                if (!StrUtil.isBlank(queryById.getCarNumOne())) {
                    var tjdCardInfo = qcResp.getCarList().stream().filter(x -> x.getCarNum().equals(queryById.getCarNumOne())).findFirst();
                    if (tjdCardInfo.isEmpty()) {
                        throw new BizException(0, String.format("停简单不存在%s车牌的绑定", queryById.getCarNumOne()));
                    }
                    unbindCardNO(req, tjdCardInfo.get().getCarinfoId(), queryById);
                }
                if (!StrUtil.isBlank(queryById.getCarNumTwo())) {
                    var tjdCardInfo = qcResp.getCarList().stream().filter(x -> x.getCarNum().equals(queryById.getCarNumOne())).findFirst();
                    if (tjdCardInfo.isEmpty()) {
                        throw new BizException(0, String.format("停简单不存在%s车牌的绑定", queryById.getCarNumOne()));
                    }
                    unbindCardNO(req, tjdCardInfo.get().getCarinfoId(), queryById);
                }
                break;
            case 2://解冻
                monthCarUser.setUserStatus(UserStatusEnum.NORMAL.getCode());
                break;
            case 3://解绑
                for (String s : req.getCarNumStr()) {
                    var orders = payOrderInfoRepository.query(Criteria.where("UserId").is(queryById.getUserId()).and("InvalidTime").gt(LocalDateTime.now()).and("PayStatus").is(PayStatusEnum.PAY_SUCCESS.getCode()));
                    String cardNom;
                    if ("1".equals(s)) {
                        cardNom = queryById.getCarNumOne();
                    } else if ("2".equals(s)) {
                        cardNom = queryById.getCarNumTwo();
                    } else {
                        cardNom = "";
                    }
                    var tjdCardInfo = qcResp.getCarList().stream().filter(x -> x.getCarNum().equals(cardNom)).findFirst();
                    if (tjdCardInfo.isEmpty()) {
                        throw new BizException(0, String.format("停简单不存在%s车牌的绑定", cardNom));
                    }
                    noerror = noerror && unbindCardNO(req, tjdCardInfo.get().getCarinfoId(), queryById);
                    if (noerror) {
                        if ("1".equals(s)) {
                            monthCarUser.setCarNumOne(null);
                        } else if ("2".equals(s)) {
                            monthCarUser.setCarNumTwo(null);
                        }
                        var where = createMallIdCriteria(req);
                        where.and("InvalidTime").gte(LocalDateTime.now()).and("CarNum").is(cardNom);
                        var cardlist = monthCarInfoRepository.query(where);
                        for (var car : cardlist) {
                            del(monthCarInfoRepository, car, new IdRequest() {{
                                setMallID(req.getMallID());
                                setId(car.getId());
                            }});
                        }
                        for (var order : orders) {
                            PayOrderInfo temporder = order.CreateEntity();
                            if ("1".equals(s)) {
                                temporder.setCarNumOne(null);
                            } else if ("2".equals(s)) {
                                temporder.setCarNumTwo(null);
                            }
                            payOrderInfoRepository.saveEntity(temporder);
                        }
                    }
//                    if ("1".equals(s)) {
//                        noerror = noerror && unbindCardNO(req, queryById.getCarNumOne(), queryById);
//                        if (noerror) {
//                            monthCarUser.setCarNumOne(null);
//                            var where = createMallIdCriteria(req);
//                            where.and("InvalidTime").gte(LocalDateTime.now()).and("CarNum").is(queryById.getCarNumOne());
//                            var cardlist = monthCarInfoRepository.query(where);
//                            for (var car : cardlist) {
//                                del(monthCarInfoRepository, car, new IdRequest() {{
//                                    setMallID(req.getMallID());
//                                    setId(car.getId());
//                                }});
//                            }
//                            for (var order : orders) {
//                                PayOrderInfo temporder = order.CreateEntity();
//                                temporder.setCarNumOne(null);
//                                payOrderInfoRepository.saveEntity(temporder);
//                            }
//
//                        }
//                    }
//                    if ("2".equals(s)) {
//                        noerror = noerror && unbindCardNO(req, queryById.getCarNumTwo(), queryById);
//                        if (noerror) {
//                            monthCarUser.setCarNumTwo(null);
//                            var where = createMallIdCriteria(req);
//                            where.and("InvalidTime").gte(LocalDateTime.now()).and("CarNum").is(queryById.getCarNumTwo());
//                            var cardlist = monthCarInfoRepository.query(where);
//                            for (var car : cardlist) {
//                                del(monthCarInfoRepository, car, new IdRequest() {{
//                                    setMallID(req.getMallID());
//                                    setId(car.getId());
//                                }});
//                            }
//                            for (var order : orders) {
//                                PayOrderInfo temporder = order.CreateEntity();
//                                temporder.setCarNumTwo(null);
//                                payOrderInfoRepository.saveEntity(temporder);
//                            }
//                        }
//                    }
                }
                break;
            default:
                throw new BizException(0, "此操作不存在！");
        }
        monthCarUser.setId(req.getId());
        defaualVal(monthCarUser);
        if (noerror && monthCarUserRepository.updateById(monthCarUser)) {
            return new BizResult<>(true);
        }
        throw new BizException(0, "操作失败！");

    }

    /**
     * 月租用户详情
     *
     * @param req
     * @return
     */
    public BizResult<QryMonthCarUserPageRes> qryMonthCarUserDetial(QryMonthCarUserReq req) {
        MonthCarUser monthCarUser = MonthCarUser.CreateEntity(MonthCarUser.class);
        monthCarUser.setId(req.getId());
        MonthCarUser monthCarUserDetail = monthCarUserRepository.queryById(monthCarUser);
        if (monthCarUserDetail == null) {
            throw new BizException(0, "该条信息不存在！");
        }
        QryMonthCarUserPageRes qryMonthCarUserPageRes = new QryMonthCarUserPageRes();
        BeanUtils.copyProperties(monthCarUserDetail, qryMonthCarUserPageRes);
        List<CarNumsRes> carNumsResList = new ArrayList<>();
        if (StringUtils.isNotEmpty(monthCarUserDetail.getCarNumOne())) {
            CarNumsRes carNumsRes = new CarNumsRes();
            carNumsRes.setLabel(monthCarUserDetail.getCarNumOne());
            carNumsRes.setValue("1");
            carNumsResList.add(carNumsRes);
        }
        if (StringUtils.isNotEmpty(monthCarUserDetail.getCarNumTwo())) {
            CarNumsRes carNumsRes = new CarNumsRes();
            carNumsRes.setLabel(monthCarUserDetail.getCarNumTwo());
            carNumsRes.setValue("2");
            carNumsResList.add(carNumsRes);
        }
        qryMonthCarUserPageRes.setCarNums(carNumsResList);
        return new BizResult<>(qryMonthCarUserPageRes);
    }

    /**
     * 月租车辆列表
     *
     * @param req
     * @return
     */
    public BizResult<Pager<QryMonthCarInfoPageRes>> qryMonthCarInfoPage(QryMonthCarInfoPageReq req) {
        Pager<QryMonthCarInfoPageRes> pageInfo = monthCarInfoRepository.qryMonthCarInfoPage(req);
        var list = ydgUserTypeIRepository.query(new Query());
        for (QryMonthCarInfoPageRes datum : pageInfo.getData()) {
            if (datum.getUserType() != null) {
                datum.setUserTypeStr(list.stream().filter(x -> x.getId() == datum.getUserType()).findFirst().get().getTypeName());
            }
            datum.setRightsStatusStr(StatusUtil.getRightsStatusStr(
                    LocalDateTime.now(), datum.getEffectTime(), datum.getInvalidTime()
            ));
            if (datum.getRelationTime() != null) {
                datum.setRelationTimeStr(DateTimeUtil.getLocalDateTimeToStr(datum.getRelationTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (datum.getEffectTime() != null) {
                datum.setEffectTimeStr(DateTimeUtil.getLocalDateTimeToStr(datum.getEffectTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (datum.getInvalidTime() != null) {
                datum.setInvalidTimeStr(DateTimeUtil.getLocalDateTimeToStr(datum.getInvalidTime(), DateTimeUtil.DATETIME_FORMAT));
            }

        }
        return new BizResult<>(pageInfo);
    }

    /**
     * 月租车订单列表
     *
     * @param req
     * @return
     */
    public BizResult<Pager<QryPayOrderInfoPageRes>> qryPayOrderInfoPage(QryPayOrderInfoPageReq req) {
        Pager<QryPayOrderInfoPageRes> pageInfo = payOrderInfoRepository.qryPayOrderInfoPage(req);
        var list = ydgUserTypeIRepository.query(new Query());
        for (QryPayOrderInfoPageRes datum : pageInfo.getData()) {
            datum.setPriceTypeStr(list.stream().filter(x -> x.getId() == datum.getPriceType()).findFirst().get().getTypeName());
            datum.setPayStatusStr(PayStatusEnum.getDesc(datum.getPayStatus()));
            if (datum.getPayType() != null) {
                datum.setPayTypeStr(PayTypeEnum.getDesc(datum.getPayType()));
            }
            datum.setPayOrderStatus(StatusUtil.getOrderStatusStr(LocalDateTime.now(), datum.getEffectTime(), datum.getInvalidTime()));
            if (datum.getEffectTime() != null) {
                datum.setEffectTimeStr(DateTimeUtil.getLocalDateTimeToStr(datum.getEffectTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (datum.getInvalidTime() != null) {
                datum.setInvalidTimeStr(DateTimeUtil.getLocalDateTimeToStr(datum.getInvalidTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (datum.getPayTime() != null) {
                datum.setPayTimeStr(DateTimeUtil.getLocalDateTimeToStr(datum.getPayTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (datum.getCarNumChangeTime() != null) {
                datum.setCarNumChangeTimeStr(DateTimeUtil.getLocalDateTimeToStr(datum.getCarNumChangeTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (datum.getUnit() == null) {
                datum.setUnit(1);
            }
            if (datum.getDuration() != null) {
                var txtUnit = "个月";
                switch (datum.getUnit()) {
                    case 0:
                        txtUnit = "天";
                        break;
                    case 1:
                        txtUnit = "个月";
                        break;
                    case 2:
                        txtUnit = "固定日期";
                        break;
                }
                datum.setDurationStr(datum.getDuration().toString() + txtUnit);
            }
            if (datum.getTotalAmount() != null) {

                datum.setTotalAmountStr(datum.getTotalAmount().toString() + "元");
            }
        }
        return new BizResult<>(pageInfo);
    }


    public Boolean changeOrderTime(ChangeOrderTimeRequest request) {

        var order = payOrderInfoRepository.queryOne(createMallIdCriteria(request).and("_id").is(request.getId()));
        if (order == null || 3 != order.getPayStatus()) {
            throw new BizException(0, "订单异常");
        }
        var monthUser = monthCarUserRepository.queryOne(createMallIdCriteria(request).and("UserId").is(order.getUserId()).and("UserStatus").is(1));
        if (monthUser == null) {
            throw new BizException(0, "月租用户异常");
        }
        var countWhere = createMallIdCriteria(request).and("UserId").is(order.getUserId()).and("PayStatus").is(3).and("_id").ne(request.getId());
        countWhere = timeconflict(countWhere, "EffectTime", "InvalidTime", request.getBegin(), request.getEnd());
        var count = payOrderInfoRepository.count(countWhere);
        if (count > 0) {
            throw new BizException(0, "调整的时间与现有订单冲突，请检查！");
        }
        var user = getCurrUser();
        //先删除订单关联的长租卡
        AddCardRequest.DeleteCardRequest delRequest=new AddCardRequest.DeleteCardRequest(){{
            setCardId(order.gettJD_cardId());
            setOperatorLogin(user.getId() + "");
            setOperatorId(user.getName() + "");
        }};
        var delRes= thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(order.getMallid());
            setMethod("tcRentSetdeleteCard");
            setArgs(new ArrayList<>() {{
                add(JsonUtil.obj2String(delRequest));
                add(monthUser.gettJD_userinfoId());
            }});
        }});
        if(delRes.getCode()!=1) {
            throw new BizException(delRes.getCode(), delRes.getMessage());
        }
        //新增一个时间段的长租卡
        AddCardRequest addrequest = new AddCardRequest() {{
            setEndDt(request.getEnd().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            setStartDt(request.getBegin().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            setOperatorLogin(user.getId() + "");
            setOperatorId(user.getName() + "");
            setUserinfoId(monthUser.gettJD_userinfoId());
        }};
        var addCardRes = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(order.getMallid());
            setMethod("tcRentSetaddCard");
            setArgs(new ArrayList<>() {{
                add(JsonUtil.obj2String(addrequest));
                add(monthUser.gettJD_userinfoId());
            }});
        }});
        if (addCardRes.getCode() == 1) {
            var addCard = addCardRes.getFormatData(AddCardRequest.AddCardResponse.class);
            var log = new OperateLogExtend<>(order.getId(), user.getId(), user.getName(), LocalDateTime.now(), "修改订单时间", new ChangeOrderLogModel(request, order), "修改订单时间", 2);
            log = log.CreateEntity(true);
            operateLogExtendIRepository.saveEntity(log);
            PayOrderInfo dborder = order.CreateEntity();
            dborder.setEffectTime(request.getBegin());
            dborder.setInvalidTime(request.getEnd());
            dborder.settJD_cardId(addCard.getCardId());
            payOrderInfoRepository.saveEntity(dborder);
            var cars = monthCarInfoRepository.query(createMallIdCriteria(request).and("OrderNum").is(order.getOrderNum()));
            for (MonthCarInfo car : cars) {
                MonthCarInfo dbcar = car.CreateEntity();
                dbcar.setEffectTime(request.getBegin());
                dbcar.setInvalidTime(request.getEnd());
                monthCarInfoRepository.saveEntity(dbcar);
            }

            return true;
        }
        throw new BizException(0, addCardRes.getMessage());
//        return false;
    }

    /**
     * 月租车开票配置
     *
     * @param request
     * @return
     */
    public BizResult<QryInvoicingConfigRes> qryInvoicingConfig(QryInvoicingConfigReq request) {
        QryInvoicingConfigRes qryInvoicingConfigRes = new QryInvoicingConfigRes();
        InvoicingConfig config = invoicingConfigRepository.qryInvoicingConfig(request);
        if (config == null) {
            return new BizResult<>(qryInvoicingConfigRes);
        }
        BeanUtils.copyProperties(config, qryInvoicingConfigRes);
        return new BizResult<>(qryInvoicingConfigRes);
    }

    /**
     * 保存月租车开票配置
     *
     * @param request
     * @return
     */
    public BizResult<Boolean> saveInvoicingConfig(SaveInvoicingConfigReq request) {
        InvoicingConfig invoicingConfig = InvoicingConfig.CreateEntity(InvoicingConfig.class);
        BeanUtils.copyProperties(request, invoicingConfig);
        invoicingConfig.setMallid(request.getMallID());
        invoicingConfig.setBusinessType(0);
        //判断是否是修改
        QryInvoicingConfigReq qryInvoicingConfigReq = new QryInvoicingConfigReq();
        qryInvoicingConfigReq.setMallID(request.getMallID());
        InvoicingConfig config = invoicingConfigRepository.qryInvoicingConfig(qryInvoicingConfigReq);
        if (config != null) {
            invoicingConfig.setId(config.getId());
        }
        defaualVal(invoicingConfig);
        //修改或新增
        invoicingConfigRepository.saveEntity(invoicingConfig);
        return new BizResult<>(true);
    }


    //region 白名单

    /**
     * 白名单列表
     *
     * @param request
     * @return
     */
    public Pager<GetWhiteListResponse> getWhiteList(GetWhiteListRequest request) {
        var where = createMallIdCriteria(request);
        if (!StrUtil.isEmpty(request.getMobile())) {
            contain(where, "Mobile", request.getMobile());
        }
        return ydgmcWhiteListRepository.getPage(request.getPageModel(), where, GetWhiteListResponse.class);
    }
    private void check(SaveWhiteUserRequest request){
        var where = createMallIdCriteria(request).and("Type").is(request.getType());
        var list = ydgmcWhiteListRepository.query(
                where.and("Mobile").is(request.getMobile())
                        .orOperator(
                                Criteria.where("Effective").lte(request.getEffective()).and("Expiration").gte(request.getEffective()),
                                Criteria.where("Effective").lte(request.getExpiration()).and("Expiration").gte(request.getExpiration()),
                                Criteria.where("Effective").gte(request.getExpiration()).lte(request.getExpiration()),
                                Criteria.where("Expiration").gte(request.getExpiration()).lte(request.getExpiration())
                        ));
        if (request.getId() == 0) {
            if (!list.isEmpty()) {
                throw new BizException(0, String.format("手机号%s在白名单上办理时间有冲突",request.getMobile()) );
            }
        } else {
            var count = list.stream().filter(x -> x.getId() != request.getId()).count();
            if (count > 0) {
                throw new BizException(0, String.format("手机号%s在白名单上办理时间有冲突",request.getMobile()) );
            }
        }
    }

    /**
     * 保存白名单用户
     *
     * @param request
     * @return
     */
    public synchronized Boolean saveWhiteUser(SaveWhiteUserRequest request) {
        check(request);
        YDGMCWhiteList entity = YDGMCWhiteList.CreateEntity(YDGMCWhiteList.class);
        BeanUtils.copyProperties(request, entity);
        defaualVal(entity, request);
        if (entity.getId() <= 0) {
            if (request.getStatus() == null) {
                entity.setStatus(1);
            }
        }
        ydgmcWhiteListRepository.saveEntity(entity);

        try {
            Thread.sleep(105);
        } catch (InterruptedException e) {
            e.printStackTrace();
        }
        return true;
    }

    /**
     * 删除白名单用户
     *
     * @param request
     * @return
     */
    public Boolean delWhiteUser(IdRequest request) {
        return del(ydgmcWhiteListRepository, new YDGMCWhiteList(), request);
    }

    /**
     * 更新状态
     *
     * @param request
     * @return
     */
    public Boolean changeWhiteUserStauts(ChangeStatusRequest request) {
        var entity = ydgmcWhiteListRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "未找到数据");
        }
        entity = entity.CreateEntity();
        entity.setStatus(request.getStatus());
        ydgmcWhiteListRepository.saveEntity(entity);
        return true;
    }

    private Consumer<List<ImportWhiteUserRequest>> bathsaveWhiteUser(Long mallid) {
        return list -> {
            var typeIds = list.stream().filter(ImportWhiteUserRequest::loadType).map(ImportWhiteUserRequest::getType).distinct().collect(Collectors.toList());
            var ydgUserTypes = ydgUserTypeIRepository.query(Criteria.where("_id").in(typeIds));
            for (var item : list) {
                SaveWhiteUserRequest request = new SaveWhiteUserRequest();
                BeanUtils.copyProperties(item, request);
                request.setMallID(mallid);
                var type = ydgUserTypes.stream().filter(x -> x.getId() == request.getType()).findFirst();
                if (type.isPresent()) {
                    if (request.getUnit() == null) {
                        request.setUnit(type.get().getUnit());
                    }
                    if (request.getPrice() == null) {
                        request.setPrice(type.get().getPrice());
                    }
                    if ((request.getUnit() <= 1 || request.getUnit() == 3) && request.getIntegerVal() == null) {
                        request.setIntegerVal(request.getIntegerVal());
                    }
                    if (request.getUnit() == 2 && (request.getBegin() == null || request.getEnd() == null)) {
                        request.setBegin(type.get().getBegin());
                        request.setEnd(type.get().getEnd());
                    }
                }
                saveWhiteUser(request);
            }
        };
    }

    private Function<List<ImportWhiteUserRequest>, Boolean> checkWhiteUser(Long mallid) {
        return list -> {
            if (CollectionUtils.isEmpty(list)) {
                return true;
            }
            // 错误信息列表
            ArrayList<String> errorMsgs = new ArrayList<>();
            for (var item : list) {
                String msg = item.validate();
                if (StringUtils.isNotEmpty(msg)) {
                    errorMsgs.add(String.format("第%d行%s", item.getRowIndex(), msg));
                }
                SaveWhiteUserRequest request = new SaveWhiteUserRequest();
                BeanUtils.copyProperties(item, request);
                request.setMallID(mallid);
                check(request);
            }
            if (!errorMsgs.isEmpty()) {
                throw new BizException(0, Joiner.on(",").join(errorMsgs));
            }
            return true;
        };
    }


    public Boolean importWhiteUser(InputStream inputStream, Long mallid) {
        EasyExcelUtils.handle(inputStream, 0, 1, bathsaveWhiteUser(mallid), checkWhiteUser(mallid), ImportWhiteUserRequest.class);
        return true;
    }
    //endregion

    //region 月租车分类管理

    public Pager<GetYDGUserTypeResponse> getYDGUserTypes(GetYDGUserTypeRequest request) {
        var where = createMallIdCriteria(request);
        if (request.getId() != null && request.getId() > 0) {
            where.and("_id").is(request.getId());
        } else {
            if (request.getWhite() != null) {
                where.and("White").is(request.getWhite());
            }
            if (request.getType() != null) {
                where.and("Type").is(request.getType());
            }
            if (request.getStatus() != null) {
                where.and("BizStatus").is(request.getStatus());
            }
            if (!StrUtil.isEmpty(request.getTypeName())) {
                contain(where, "TypeName", request.getTypeName());
            }
            if (!StrUtil.isEmpty(request.getGroupId())) {
                contain(where, "UsergroupId", request.getGroupId());
            }
        }
        return ydgUserTypeIRepository.getPage(request.getPageModel(), where, GetYDGUserTypeResponse.class, null, (x, y) -> {
            y.selectCompany = x.getSelectCompany().stream().map(k -> new GetYDGUserTypeResponse.SelectCompany() {{
                setCompanyId(k.getCompanyId());
                setCompanyName(k.getCompanyName());
            }}).collect(Collectors.toList());
        });
    }

    public Boolean saveYDGUserType(SaveYDGUserTypeRequest request) {
        YDGUserType entity = null;
        if (request.getId() > 0) {
            entity = ydgUserTypeIRepository.queryById(request.getId());
            if (entity == null) {
                throw new BizException(0, "月租车类型数据错误");
            }
            entity = entity.CreateEntity();
        } else {
            entity = YDGUserType.CreateEntity(YDGUserType.class);
        }
        BeanUtils.copyProperties(request, entity);
        defaualVal(entity, request);
        entity.setSelectCompany(request.getSelectCompany().stream().map(x -> new YDGUserType.SelectCompany() {{
            setCompanyId(x.getCompanyId());
            setCompanyName(x.getCompanyName());
        }}).collect(Collectors.toList()));
        ydgUserTypeIRepository.saveEntity(entity);
        return true;
    }

    public Boolean changeYDGUserTypeStatus(ChangeYDGUserTypeStatusRequest request) {
        var entity = ydgUserTypeIRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "月租车类型数据错误");
        }
        if (entity.getBizStatus() == request.getStatus()) {
            return true;
        }
        entity = entity.CreateEntity();
        entity.setBizStatus(request.getStatus());
        defaualVal(entity);
        ydgUserTypeIRepository.saveEntity(entity);
        return true;

    }


    //endregion
    //endregion

    //region 精选商户、商品
    public List<GetShopInfoModel> getShopList(GetShopListRequest request) {

        var shoppingRes = shoppingClient.GetShopList(new com.jd.mallcoo.custom.mpcore.client.shopping.dto.GetShopListRequest(
                request.getMallID(), request.getName()));
        if (shoppingRes.getCode() == 1 && !CollectionUtils.isEmpty(shoppingRes.getData())) {
            return ModelConverterUtil.toVos(shoppingRes.getData(), GetShopInfoModel.class);
        }
        throw new BizException(0, "未获取到商户列表");
    }

    public List<GetProductInfoModel> getProductList(GetProductRequest request) {

        var productRequest = new GetProductListRequest();
        productRequest.MallID = request.getMallID();
        productRequest.ShopID = request.getShopID();
        productRequest.ProductName = request.getProductName();
        productRequest.PageIndex = 0;

        var shoppingRes = shoppingClient.GetProductList(productRequest);
        if (shoppingRes.getCode() == 1 && shoppingRes.getData() != null && !CollectionUtils.isEmpty(shoppingRes.getData().Data)) {
            return ModelConverterUtil.toVos(shoppingRes.getData().Data, GetProductInfoModel.class);
        }
        throw new BizException(0, "未获取到商品列表");
    }

    public Pager<SelectShopDto> getSelectShopList(GetSelectShopListRequest request) {
        return selectShopRepository.qrySelectShopPage(request);
    }

    public Pager<SelectProductDto> getSelectProductList(GetSelectProductRequest request) {
        return selectProductRepository.qrySelectProductPage(request);
    }


    public Boolean updateSelectShop(UpdateShopInfoRequest request) {
        //查询商户
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        if (request.getShopID() != null) {
            criteria.and("ShopID").is(request.getShopID());
        }
        if (request.getId() > 0) {
            criteria.and(DBConsts.ID).ne(request.getId());
        }
        var shopList = selectShopRepository.query(criteria);
        if (!CollectionUtils.isEmpty(shopList)) {
            throw new BizException(0, "当前商户已有配置");
        }
        //实体构建
        YDGSelectShop entity = YDGSelectShop.CreateEntity(YDGSelectShop.class);
        BeanUtils.copyProperties(request, entity);
        entity.setId(request.getId());
        entity.setMallid(request.getMallID());
        defaualVal(entity);
        entity.setFloors(new ArrayList<>());
        if (!CollectionUtils.isEmpty(request.getFloors())) {
            entity.getFloors().addAll(ModelConverterUtil.toVos(request.getFloors(), YDGSelectShop.Floor.class));
        }
        //修改或新增
        YDGSelectShop shopSaveOrUpdate = selectShopRepository.saveEntity(entity);
        //修改操作
        if (shopSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return true;
    }

    public Boolean updateSelectProduct(UpdateProductInfoRequest request) {
        //查询商品
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        if (request.getProductID() != null) {
            criteria.and("ProductID").is(request.getProductID());
        }
        if (request.getId() > 0) {
            criteria.and(DBConsts.ID).ne(request.getId());
        }
        var shopList = selectProductRepository.query(criteria);
        if (!CollectionUtils.isEmpty(shopList)) {
            throw new BizException(0, "当前商品已有配置");
        }

        //实体构建
        YDGSelectProduct entity = YDGSelectProduct.CreateEntity(YDGSelectProduct.class);
        BeanUtils.copyProperties(request, entity);
        entity.setId(request.getId());
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        //先查询 商品
        //region 电商
        if (request.getProductID() != null) {
            var shoppingRes = shoppingClient.GetDetailList(new GetDetailListRequest(request.getMallID(), new ArrayList<>() {{
                add(request.getProductID());
            }}));
            if (shoppingRes.getCode() == 1 && !org.springframework.util.CollectionUtils.isEmpty(shoppingRes.getData())) {
                var productInfo = shoppingRes.getData().stream().findFirst().orElse(null);
                if (productInfo != null) {
                    entity.setProductName(productInfo.Name);
                    entity.setProductCode(productInfo.Code);
                    entity.setProductPhoto(productInfo.Photo);
                    entity.setMarketPrice(productInfo.MarketPrice);
                    entity.setSumPrice(productInfo.SumPrice);
                    entity.setPrice(productInfo.Price);
                    entity.setBonus(productInfo.Bonus);
                }
            }
        }
        //endregion
        //修改或新增
        YDGSelectProduct productSaveOrUpdate = selectProductRepository.saveEntity(entity);
        //修改操作
        if (productSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return true;

    }

    /**
     * 删除商户或商品 状态
     */
    public Boolean deleteShopOrProduct(DeleteShopOrProductRequest request) {
        if (request.getStatus() == 0 || request.getStatus() == 1 || request.getStatus() == -1) {
            if (request.getSelectID() != null && request.getType() != null) {
                if (request.getType().intValue() == 1) {
                    YDGSelectShop entity = YDGSelectShop.CreateEntity(YDGSelectShop.class);
                    entity.setStatus(request.getStatus());//上、下架
                    entity.setId(request.getSelectID());
                    if (request.getStatus() == -1) {
                        //删除
                        entity.setIsDel(true);
                    }
                    defaualVal(entity);
                    return selectShopRepository.updateById(entity);

                } else if (request.getType().intValue() == 2) {
                    YDGSelectProduct entity = YDGSelectProduct.CreateEntity(YDGSelectProduct.class);
                    entity.setStatus(request.getStatus());//上、下架
                    entity.setId(request.getSelectID());
                    if (request.getStatus() == -1) {
                        //删除
                        entity.setIsDel(true);
                    }
                    defaualVal(entity);
                    return selectProductRepository.updateById(entity);
                }
            }
        }
        throw new BizException(0, "此操作不存在！");
    }

    //endregion 精选商户、商品

    //region
    public Pager<GetActivityTicketResponse> getActivityTicketList(GetActivityTicketListRequest request) {
        var pageInfo = ticketConfigRepository.qryActivityTicketPage(request);
        return pageInfo;
    }

    public GetActivityTicketResponse getActivityTicketConfig(IdRequest request) {
        Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        var config = ticketConfigRepository.queryOne(whereCriteria);
        if (config != null) {
            return ModelConverterUtil.toVo(config, GetActivityTicketResponse.class);
        }
        throw new BizException(0, "此配置不存在！");
    }

    public Boolean saveActivityTicketConfig(SaveActivityTicketRequest request) {
        if (request.getTicketEventID() == null || request.getTicketEventID() <= 0) {
            throw new BizException(0, "参数异常");
        }
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).ne(request.getId());

        //查询活动 售票活动不能重复、报名活动不能重复 =》 报名活动可重复、报名活动ID 不能 配做售票订单；
        if (request.getSignEventID() == null || request.getSignEventID() <= 0) {
            criteria.andOperator(Criteria.where("TicketEventID").is(request.getTicketEventID()));
        } else {
            criteria.andOperator(new Criteria().orOperator(Criteria.where("TicketEventID").is(request.getTicketEventID()), Criteria.where("TicketEventID").is(request.getSignEventID())));
        }

        var configList = ticketConfigRepository.query(criteria);
        if (!CollectionUtils.isEmpty(configList)) {
            throw new BizException(0, String.format("当前配置ID:【%s】已有相同活动配置", configList.stream().map(x -> x.getId()).collect(Collectors.toList())).toString());
        }

        //实体构建
        YDGActivityTicketConfig entity = YDGActivityTicketConfig.CreateEntity(YDGActivityTicketConfig.class);
        BeanUtils.copyProperties(request, entity);
        entity.setId(request.getId());
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        if (StringUtils.isNotEmpty(request.getShopCode())) {
            //查 商户
            GetShopInfoRequest shopInfoRequest = new GetShopInfoRequest();
            shopInfoRequest.MallID = request.getMallID();
            shopInfoRequest.ShopCode = request.getShopCode();
            var shopInfoRes = mallClient.GetShopInfo(shopInfoRequest);

            if (shopInfoRes.getCode() == 1 && shopInfoRes.getData() != null) {
                entity.setShopID(shopInfoRes.getData().ShopID);
            } else {
                throw new BizException(0, "操作失败，商户外部编号未查询到商户信息！");
            }
        }

        //修改或新增
        YDGActivityTicketConfig productSaveOrUpdate = ticketConfigRepository.saveEntity(entity);
        //修改操作
        if (productSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return true;
    }


    /**
     * 删除配置
     */
    public Boolean deleteActivityTicketConfig(IdRequest request) {

        YDGActivityTicketConfig entity = YDGActivityTicketConfig.CreateEntity(YDGActivityTicketConfig.class);
        entity.setId(request.getId());
        entity.setIsDel(true);
        defaualVal(entity);
        return ticketConfigRepository.updateById(entity);

    }

    //endregion

    //region 绿意值

    /**
     * 保存绿意值全局配置
     *
     * @param request
     * @return
     */
    public Boolean SaveGlobalGreenValue(SaveGlobalGreenValueRequest request) {
        GreenValueGlobalConfig config = GreenValueGlobalConfig.CreateEntity(GreenValueGlobalConfig.class);
        if (request.getId() > 0) {
            config = GreenValueGlobalConfigRepository.queryById(request.getId());
            if (config == null) {
                throw new BizException(0, "参数错误");
            }
            config = config.CreateEntity();
        }
        BeanUtils.copyProperties(request, config);
        defaualVal(config, request);
        GreenValueGlobalConfigRepository.saveEntity(config);
        return true;

    }

    /**
     * 根据mallid查询绿意值全局配置
     *
     * @param request
     * @return
     */
    public GlobalGreenValueResponse getGlobalGreenValue(BaseMallIDRequest request) {
        var where = createMallIdCriteria(request);
        var config = GreenValueGlobalConfigRepository.queryOne(where);
        if (config == null) {
            config = new GreenValueGlobalConfig();
        }
        GlobalGreenValueResponse resp = new GlobalGreenValueResponse();
        BeanUtils.copyProperties(config, resp);
        return resp;
    }

    /**
     * 绿意值任务列表
     *
     * @param request
     * @return
     */
    public com.jd.mallcoo.contract.Pager<GreenValueTaskRespose> greenTasks(GreenTasksRequest request) {
        var where = createMallIdCriteria(request);
        if (!StrUtil.isEmpty(request.getName())) {
            where = contain(where, "Name", request.getName());
        }
        if (request.getTaskType() != null) {
            where.and("TaskType").is(request.getTaskType());
        }
        return GreenValueTaskRepository.getPage(request.getPageModel(), where, GreenValueTaskRespose.class);
    }

    public GreenValueTaskRespose getGreenTask(IdRequest request) {
        var task = GreenValueTaskRepository.queryById(request.getId());
        if (task == null) {
            throw new BizException(0, "未找到任务");
        }
        return ModelConverterUtil.toVo(task, GreenValueTaskRespose.class);
    }

    /**
     * 保存绿意值
     *
     * @param request
     * @return
     */
    public Boolean saveGreenTask(SaveGreenTaskRequest request) {
        GreenValueTask task = GreenValueTask.CreateEntity(GreenValueTask.class);
        if (request.getId() > 0) {
            task = GreenValueTaskRepository.queryById(request.getId());
            if (task == null) {
                throw new BizException(0, "数据错误");
            }
            task = task.CreateEntity();
        }

        if (request.getTaskType() == 1) {
            var where = createMallIdCriteria(request).
                    and("TaskType").is(1).
                    and("BizStatus").is(1).
                    and("_id").ne(request.getId());
            where = timeconflict(where, "Begin", "End", request.getBegin(), request.getEnd());
            var taskCount = GreenValueTaskRepository.count(where);
            if (taskCount > 0) {
                throw new BizException(0, "写字楼任务有效期不能重复");
            }
        }
        var reqModel = ModelConverterUtil.toVo(request, GreenValueTask.class);
        task.setTaskType(reqModel.getTaskType());
        task.setName(reqModel.getName());
        task.setBegin(reqModel.getBegin());
        task.setEnd(reqModel.getEnd());
        task.setOfficeSpaceTask(reqModel.getOfficeSpaceTask());
        task.setShareTask(reqModel.getShareTask());
        task.setStepTask(reqModel.getStepTask());
        task.setConsumerTask(reqModel.getConsumerTask());
        task.setClockTask(reqModel.getClockTask());
        task.setActivityTask(reqModel.getActivityTask());
        task.setVisitTask(reqModel.getVisitTask());
        defaualVal(task, request);
        GreenValueTaskRepository.saveEntity(task);
        return true;
    }

    /**
     * 调整绿意值任务状态
     *
     * @param request
     * @return
     */
    public Boolean changeStatus(ChangeStatusRequest request) {
        var task = GreenValueTaskRepository.queryById(request.getId());
        if (task == null) {
            throw new BizException(0, "id错误");
        }
        task = task.CreateEntity();
        task.setBizStatus(request.getStatus());
        GreenValueTaskRepository.saveEntity(task);
        return true;
    }

    /**
     * 绿意值产生记录
     *
     * @param request
     * @return
     */
    public com.jd.mallcoo.contract.Pager<getGreenValueRecordResponse> getGreenValueRecord(getGreenValueRecordRequest request) {
        var where = createMallIdCriteria(request);
        if (!StrUtil.isEmpty(request.getTaskName())) {
            where = contain(where, "TaskName", request.getTaskName());
        }
        if (request.getTaskType() != null) {
            where.and("TaskType").is(request.getTaskType());
        }
        if (!StrUtil.isEmpty(request.getMobile())) {
            where.and("Mobile").is(request.getMobile());
        }
        if (!StrUtil.isEmpty(request.getCardNo())) {
            where.and("CardNo").is(request.getCardNo());
        }
        if (request.getCardTypeID() != null && request.getCardTypeID() > 0) {
            where.and("CardTypeID").is(request.getCardTypeID());
        }
        if (request.getUserId() != null && request.getUserId() > 0) {
            where.and("UserId").is(request.getUserId());
        }

        if (request.getStatus() != null) {
            where.and("Status").is(request.getStatus());
        }
        if (request.getBegin() != null && request.getEnd() != null) {
            where.and("CollectionTime").gte(request.getBegin()).lt(request.getEnd());
        }
        if (request.getRecordTimeBegin() != null && request.getRecordTimeEnd() != null) {
            where.and("RecordTime").gte(request.getRecordTimeBegin()).lt(request.getRecordTimeEnd());
        }
        return GreenValueRecordRepository.getPage(request.getPageModel(), where, getGreenValueRecordResponse.class);
    }

    /**
     * 用户绿意值列表
     *
     * @param request
     * @return
     */
    public com.jd.mallcoo.contract.Pager<getUserGreenValueResponse> getUserGreenValue(getUserGreenValueRequest request) {
        var where = createMallIdCriteria(request);
        if (!StrUtil.isEmpty(request.getMobile())) {
            where.and("Mobile").is(request.getMobile());
        }
        if (!StrUtil.isEmpty(request.getCardNo())) {
            where.and("CardNo").is(request.getCardNo());
        }
        if (request.getUserId() != null && request.getUserId() > 0) {
            where.and("UserId").is(request.getUserId());
        }
        return UserGreenValueRepository.getPage(request.getPageModel(), where, getUserGreenValueResponse.class);
    }

    /**
     * 用户完成任务记录
     *
     * @param request
     * @return
     */
    public com.jd.mallcoo.contract.Pager<getUserTaskRecordResponse> getUserTaskRecord(getUserTaskRecordRequest request) {
        var where = createMallIdCriteria(request);
        if (!StrUtil.isEmpty(request.getTaskName())) {
            where = contain(where, "TaskName", request.getTaskName());
        }
        if (request.getTaskType() != null) {
            where.and("TaskType").is(request.getTaskType());
        }
        if (request.getStatus() != null) {
            where.and("Status").is(request.getStatus());
        }
        if (!StrUtil.isEmpty(request.getMobile())) {
            where.and("Mobile").is(request.getMobile());
        }
        if (!StrUtil.isEmpty(request.getCardNo())) {
            where.and("CardNo").is(request.getCardNo());
        }
        if (request.getUserId() != null && request.getUserId() > 0) {
            where.and("UserId").is(request.getUserId());
        }
        if (request.getBegin()!=null&&request.getEnd()!=null) {
            where.and("CompletionTime").gte(request.getBegin()).lt(request.getEnd());
        }

        return UserTaskRecordRepository.getPage(request.getPageModel(), where, getUserTaskRecordResponse.class);
    }


    //endregion
}