package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.date.DatePattern;
import cn.hutool.core.date.LocalDateTimeUtil;
import com.alibaba.fastjson.JSON;
import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.discount.*;
import com.jd.mallcoo.custom.contract.base.mq.*;
import com.jd.mallcoo.custom.contract.dto.ifs.*;
import com.jd.mallcoo.custom.core.client.cmx.ClientCmx;
import com.jd.mallcoo.custom.core.client.cmx.dto.GetAccountManagerByUserIdRequest;
import com.jd.mallcoo.custom.core.client.dto.McBaseResponse;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.core.client.medal.MedalClient;
import com.jd.mallcoo.custom.core.client.medal.dto.UserMedalRequest;
import com.jd.mallcoo.custom.core.client.open.OpenServiceClient;
import com.jd.mallcoo.custom.core.client.open.dto.GetThirdCodeByShopIDParam;
import com.jd.mallcoo.custom.core.client.open.dto.GetThirdCodeRes;
import com.jd.mallcoo.custom.core.client.park.ClientPark;
import com.jd.mallcoo.custom.core.client.park.dto.GetPlateNoByUIDRequest;
import com.jd.mallcoo.custom.core.client.park.dto.GetUserInfoByPlateNoRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.BonusPostRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetMemberCardConfigRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetUserRequest;
import com.jd.mallcoo.custom.core.repository.mongo.IRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ifs.*;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifs.*;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.validation.BindException;

import java.math.BigDecimal;
import java.text.DecimalFormat;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class IFSService extends ServiceBase {
    @Autowired
    private IRepository<IFSBabyInfo> ifsBabyInfoIRepository;

    @Autowired
    private AsyncService asyncService;

    @Autowired
    private MallClient mallClient;

    public Boolean saveBabyInfo(BathSaveBabyInfoRequest request) {
        var user = getCurrUser(request, true);
        for (SaveBabyInfoRequest babyInfo : request.getBabyInfos()) {
            IFSBabyInfo entity = IFSBabyInfo.CreateEntity(IFSBabyInfo.class);
            BeanUtils.copyProperties(babyInfo, entity);
            entity.setUserId(user.getID());
            entity.setMobile(user.getMobile());
            entity.setMallid(request.getMallID());
            ifsBabyInfoIRepository.saveEntity(entity);
        }
        return true;

    }


    public List<BabyInfoResponse> queryBabyinfoList(BaseUserIdRequest request) {
        return ifsBabyInfoIRepository.query(createMallIdCriteria(request).and("UserId").is(request.getUserId()), BabyInfoResponse.class);

    }

    //region 勋章优惠
    @Autowired
    private MedalDiscountOrderRepository medalDiscountOrderRepository;

    @Autowired
    private MedalDiscountRuleRepository medalDiscountRuleRepository;

    @Autowired
    private MedalClient medalClient;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private OpenServiceClient openServiceClient;

    @Autowired
    private ThirdApi thirdApi;

    @Autowired
    private IFSConsumeRecordRepository ifsConsumeRecordRepository;
    @Autowired
    private ClientCmx clientCmx;
    @Autowired
    private IFSConsumeRefundRecordRepository ifsConsumeRefundRecordRepository;

    /**
     * 获取优惠
     *
     * @param request
     * @return
     */
    public ResultVO<MedalDiscountsDto> getMedalDiscounts(MedalDiscountsRequest request) {
        var mallCardRes = getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallId()));
        MedalDiscountsDto result = new MedalDiscountsDto();
        if (request.getBusiType() != 3 && request.getBusiType() != 4) {
            return new ResultVO<>(0, "无折扣优惠");
        }
        Long businessId = null;
        try {
            if (!StringUtils.isEmpty(request.getExtendFields())) {
                Map maps = (Map) JSON.parse(request.getExtendFields());
                if (request.getBusiType() == 4) {
                    if (maps.containsKey("GiftID")) {
                        businessId = Long.parseLong(maps.get("GiftID").toString());
                    }
                } else {
                    if (maps.containsKey("PromotionID")) {
                        businessId = Long.parseLong(maps.get("PromotionID").toString());
                    }
                }
            }
        } catch (Exception ex) {
            return new ResultVO<>(0, "业务参数异常");
        }
        var rule = medalDiscountRuleRepository.getDiscountRule(request.getMallId(), request.getBusiType(), businessId);
        if (rule == null) {
            return new ResultVO<>(0, "无折扣优惠");
        }
        result.setRuleName(rule.getRuleName());
        result.setHasDiscountOverlay(rule.isHasDiscountOverlay());
        List<RightsDto> rightsList = new ArrayList<>();
        rule.setMedalDiscounts(getCanUserMedalDiscounts(rule.getMedalDiscounts(), rule.getMallid(), LoginUtil.getUserId()));
        if (!CollectionUtils.isEmpty(rule.getMedalDiscounts())) {
            for (MedalDiscount item : rule.getMedalDiscounts()) {
                RightsDto rightsModel = new RightsDto();
                rightsModel.setOrderRecord("20");
                rightsModel.setRightsId(item.getId());
                rightsModel.setRightsType(0);//必填 优惠类型 0|金额
                rightsModel.setRightsName(item.getMedalName());//必填 优惠项名称 例：5元代金券
                rightsModel.setAmount(Integer.parseInt(String.valueOf(item.getBonus())));//必填 优惠金额（分）
                rightsList.add(rightsModel);
            }
        }
        //region 处理积分
        RightsDto rightsModel = new RightsDto();
        rightsModel.setOrderRecord("20");
        rightsModel.setRightsId("custom_medalDiscount_bonus");
        rightsModel.setRightsType(0);//必填 优惠类型 0|金额
        rightsModel.setRightsName(String.valueOf(mallCardRes.getBonus()));//必填 优惠项名称 例：5元代金券
        rightsList.add(rightsModel);
        //endregion
        result.setRightsList(rightsList);
        return new ResultVO<>(result);
    }

    /**
     * 获取优惠
     *
     * @param request
     * @return
     */
    public ResultVO<RightsRuleDto> getMedalDiscounts(GetStandardRightsRequest request) {
        RightsRuleDto result = new RightsRuleDto();
        if (request.getBusiType() != 3 && request.getBusiType() != 4) {
            return new ResultVO<>(0, "无折扣优惠");
        }
        Long businessId = null;
        try {
            if (!StringUtils.isEmpty(request.getExtendFields())) {
                Map maps = (Map) JSON.parse(request.getExtendFields());
                if (request.getBusiType() == 4) {
                    if (maps.containsKey("GiftID")) {
                        businessId = Long.parseLong(maps.get("GiftID").toString());
                    }
                } else {
                    if (maps.containsKey("PromotionID")) {
                        businessId = Long.parseLong(maps.get("PromotionID").toString());
                    }
                }
            }
        } catch (Exception ex) {
            return new ResultVO<>(0, "业务参数异常");
        }
        var rule = medalDiscountRuleRepository.getDiscountRule(request.getMallId(), request.getBusiType(), businessId);
        if (rule == null) {
            return new ResultVO<>(0, "无折扣优惠");
        }
        result.setRuleName(rule.getRuleName());
        result.setShowType(0);
        result.setStatus(true);
        result.setHasIntellegent(true);
        result.setHasShow(true);
        result.setChecked(true);
        List<RightsDto> rightsList = new ArrayList<>();
        rule.setMedalDiscounts(getCanUserMedalDiscounts(rule.getMedalDiscounts(), rule.getMallid(), request.getUserId()));
        if (!CollectionUtils.isEmpty(rule.getMedalDiscounts())) {
            for (MedalDiscount item : rule.getMedalDiscounts()) {
                RightsDto rightsModel = new RightsDto();
                rightsModel.setOrderRecord("20");
                rightsModel.setRightsId(item.getId());
                rightsModel.setRightsType(0);//必填 优惠类型 0|金额
                rightsModel.setRightsName(item.getMedalName());//必填 优惠项名称 例：5元代金券
                rightsModel.setAmount(Integer.parseInt(String.valueOf(item.getBonus())));//必填 优惠金额（分）
                rightsList.add(rightsModel);
            }
        }
        //region 处理积分
        RightsDto rightsModel = new RightsDto();
        rightsModel.setOrderRecord(request.getOrderRecord());
        rightsModel.setRightsId("custom_medalDiscount_bonus");
        rightsModel.setRightsType(0);//必填 优惠类型 0|金额
        rightsModel.setRightsName(String.valueOf(request.getBonus()));//必填 优惠项名称 例：5元代金券
        rightsList.add(rightsModel);
        //endregion
        result.setRightsList(rightsList);
        return new ResultVO<>(result);
    }

    /**
     * 返回可使用的勋章
     *
     * @param medalDiscounts
     * @return
     */
    public List<MedalDiscount> getCanUserMedalDiscounts(List<MedalDiscount> medalDiscounts, long mallId, long userId) {
        var now = LocalDateTime.now();
        var medalRes = medalClient.getUserMedalListByUserID(new UserMedalRequest(mallId, userId));
        if (medalRes.getCode() != 1 || CollectionUtils.isEmpty(medalRes.getData())) {
            return new ArrayList<>();
        }
        List<MedalDiscount> result = new ArrayList<>();
        for (var disCount : medalDiscounts) {
            if (medalRes.getData().stream().filter(x -> x.getMedalID() == disCount.getMedalId() && !x.isDel() && (x.getExpireDateTime() == null || !x.getExpireDateTime().isBefore(now))).findAny().isPresent()) {
                result.add(disCount);
            }
        }
        return result;
    }

    /**
     * 核销优惠
     *
     * @param request
     * @return
     */
    public ResultVO<DeductRightsDto> deductMedalDiscounts(DeductStandardRightsRequest request, int busiType) {
        var userRes = getCurrUser(new BaseUserIdRequest(request.getUserId(), request.getMallId()));
        DeductRightsDto result = new DeductRightsDto();
        if (StringUtils.isEmpty(request.getRightId())) {
            return new ResultVO<>(0, "参数异常");
        }
        List<String> rightsIdList = Arrays.stream(request.getRightId().split(",")).distinct().collect(Collectors.toList());
        if (CollectionUtils.isEmpty(rightsIdList)) {
            return new ResultVO<>(0, "参数异常");
        }
        //region 获取权益配置
        String name = "";
        String orderNo = "";
        Long businessId = null;
        try {
            if (!StringUtils.isEmpty(request.getExtendFields())) {
                Map maps = (Map) JSON.parse(request.getExtendFields());
                if (busiType == 4) {
                    if (maps.containsKey("GiftID")) {
                        businessId = Long.parseLong(maps.get("GiftID").toString());
                    }
                } else {
                    if (maps.containsKey("ActID")) {
                        businessId = Long.parseLong(maps.get("ActID").toString());
                    }
                }
                name = maps.get("Name").toString();
                orderNo = maps.get("OrderNo").toString();
            }
        } catch (Exception ex) {
        }
        var rule = medalDiscountRuleRepository.getDiscountRule(request.getMallId(), busiType, businessId);
        if (rule == null) {
            return new ResultVO<>(0, "无折扣优惠");
        }
        rule.setMedalDiscounts(getCanUserMedalDiscounts(rule.getMedalDiscounts(), rule.getMallid(), request.getUserId()));
        //endregion
        //region 初始化订单
        MedalDiscountOrder order = MedalDiscountOrder.CreateEntity(MedalDiscountOrder.class);
        order.setBusinessOrderNo(orderNo);
        order.setOrderNo(UUID.randomUUID().toString());
        order.setBusinessTitle(name);
        order.setBusinessId(rule.getBusinessId());
        order.setModule(rule.getModule());
        order.setRuleId(rule.getId());
        order.setRuleName(rule.getRuleName());
        order.setMallid(request.getMallId());
        order.setUserId(request.getUserId());
        order.setCardNo(request.getCardNo());
        order.setMobile(request.getMobile());
        order.setCreateTime(LocalDateTime.now());
        order.setUpdateTime(LocalDateTime.now());
        order.setIsDel(false);
        order.setStatus(1);
        order.setRefId(request.getBusinessId());
        order.setRightId(request.getRightId());
        order.setLogs(new ArrayList<>());
        order.setAllBonus(new BigDecimal(request.getAmount()).longValue());
        //endregion
        List<MedalDiscount> medalDiscounts = new ArrayList<>();
        for (var rightId : rightsIdList) {
            if (rightId.startsWith("custom_medalDiscount_bonus")) {
                continue;
            }
            var discount = rule.getMedalDiscounts().stream().filter(x -> x.getId().equals(rightId)).findFirst().orElse(null);
            if (discount == null) {
                return new ResultVO<>(0, "优惠不存在");
            }
            medalDiscounts.add(discount);
        }
        order.setMedalDiscounts(medalDiscounts);
        long bonus = new BigDecimal(request.getAmount()).longValue();
        if (!CollectionUtils.isEmpty(medalDiscounts)) {
            order.setDisCountBonus(medalDiscounts.stream().mapToLong(x -> x.getBonus()).sum());
            bonus = bonus - order.getDisCountBonus();
        }
        if (rightsIdList.stream().filter(x -> x.equals("custom_medalDiscount_bonus")).findAny().isPresent() && bonus > 0) {
            MedalDiscount discount = new MedalDiscount();
            discount.setBonus(bonus);
            discount.setId("custom_medalDiscount_bonus");
            discount.setMedalId(0);
            discount.setMedalName("积分抵扣");
            medalDiscounts.add(discount);
            order.setMedalDiscounts(medalDiscounts);
            order.setBonus(discount.getBonus());
            //region 增减积分
            BonusPostRequest bonusPost = new BonusPostRequest();
            bonusPost.setBonus(-order.getBonus());
            bonusPost.setBonusAction(busiType == 4 ? 1000 : (busiType == 3 ? 1002 : 2000));
            bonusPost.setBonusTime(order.getCreateTime());
            bonusPost.setCreatorID(order.getUserId());
            bonusPost.setMallID(order.getMallid());
            bonusPost.setReason(order.getBusinessTitle());
            bonusPost.setUserID(order.getUserId());
            bonusPost.setCost(0);
            bonusPost.setPwd("");
            bonusPost.setRefID("ifs_disCount_" + order.getOrderNo());
            try {
                var bonusResult = clientUser.ModifyVipBonus(bonusPost);
                if (bonusResult.getCode() != 1) {
                    return new ResultVO<>(0, "积分扣减失败");
                }
            } catch (Exception ex) {
                return new ResultVO<>(0, "积分扣减失败");
            }
            //endregion
        }
        medalDiscountOrderRepository.saveEntity(order);
        result.setHasSuc(true);
        return new ResultVO<>(result);
    }

    /**
     * 回滚优惠
     *
     * @param request
     * @return
     */
    public ResultVO<RollbackRightsDto> RollbackMedalDiscounts(RollbackStandardRightsRequest request) {
        RollbackRightsDto result = new RollbackRightsDto();
        if (StringUtils.isEmpty(request.getBusinessId())) {
            return new ResultVO(0, "参数异常");
        }
        if (StringUtils.isEmpty(request.getRightsId())) {
            return new ResultVO(0, "参数异常");
        }

        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId()).and("UserId").is(request.getUserId()).and("RefId").is(request.getBusinessId())
                .and("RightId").is(request.getRightsId());
        var order = medalDiscountOrderRepository.queryOne(criteria);
        if (order == null) {
            return new ResultVO(0, "未匹配到抵扣记录");
        }
        if (order.getStatus() != 1) {
            return new ResultVO(0, "抵扣记录状态异常");
        }
        //region 增减积分
        if (order.getMedalDiscounts().stream().filter(x -> x.getId().equals("custom_medalDiscount_bonus")).findAny().isPresent()) {
            BonusPostRequest bonusPost = new BonusPostRequest();
            bonusPost.setBonus(order.getBonus());
            bonusPost.setBonusAction(2000);
            bonusPost.setBonusTime(order.getCreateTime());
            bonusPost.setCreatorID(order.getUserId());
            bonusPost.setMallID(order.getMallid());
            bonusPost.setReason(order.getBusinessTitle());
            bonusPost.setUserID(order.getUserId());
            bonusPost.setCost(0);
            bonusPost.setPwd("");
            bonusPost.setRefID("ref_ifs_disCount_" + order.getOrderNo());
            try {
                var bonusResult = clientUser.ModifyVipBonus(bonusPost);
                if (bonusResult.getCode() != 1) {
                    medalDiscountOrderRepository.addLog(order.getId(), new OperateLog(request.getUserId(), "", LocalDateTime.now(), "积分回滚失败:" + bonusResult.getMessage()));
                    return new ResultVO<>(0, "积分回滚失败");
                }
            } catch (Exception ex) {
                medalDiscountOrderRepository.addLog(order.getId(), new OperateLog(request.getUserId(), "", LocalDateTime.now(), "积分回滚异常"));
                return new ResultVO<>(0, "积分回滚异常");
            }
        }
        //endregion
        medalDiscountOrderRepository.updateStatus(order.getId(), -1, new OperateLog(request.getUserId(), "", LocalDateTime.now(), "撤销成功"));
        result.setHasSuc(true);
        return new ResultVO<>(result);
    }

    /**
     * 获取优惠抵扣订单
     *
     * @return
     */
    public ResultVO getMedalDiscountOrder(MedalDiscountOrderRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId()).and("Module")
                .is(request.getBusiType()).and("BusinessId").is(request.getBusinessId()).and("BusinessOrderNo").is(request.getBusinessOrderNo());
        var order = medalDiscountOrderRepository.queryOne(criteria);
        if (order == null) {
            return new ResultVO(0, "未使用勋章优惠");
        }
        MedalDiscountOrderDto result = new MedalDiscountOrderDto();
        result.setBonus(order.getBonus());
        result.setDisCountBonus(order.getDisCountBonus());
        return new ResultVO(result);
    }

    /**
     * 销售数据上报同步
     *
     * @param requests
     * @return
     */
    public ResultVO salesReport(List<MQSalesReportRequest> requests) {
        if (CollectionUtils.isEmpty(requests)) {
            return new ResultVO(0, "无效上报数据");
        }
        // DevId查询
        String devId = getExtConfig(requests.get(0).getMallId(), "ThirdShopDevID");
        if (StringUtils.isBlank(devId)) {
            return new ResultVO(0, "商场未开通");
        }
        // 根据上报商户进行数据分组
        Map<Long, List<MQSalesReportRequest>> shopSales = requests.stream().collect(Collectors.groupingBy(MQSalesReportRequest::getShopId));
        shopSales.forEach((shopId, v) -> {
            // 获取商户外部编号
            GetThirdCodeByShopIDParam getThirdCodeByShopIDParam = new GetThirdCodeByShopIDParam();
            getThirdCodeByShopIDParam.MallID = requests.get(0).getMallId();
            getThirdCodeByShopIDParam.ShopID = shopId;
            getThirdCodeByShopIDParam.DevID = Integer.parseInt(devId);
            getThirdCodeByShopIDParam.ThirdType =1;
            MQSalesReportRequest request = v.get(0);
            // 转换获取商户外部编号
            McBaseResponse<List<GetThirdCodeRes>> thirdShopResponse = openServiceClient.GetThirdCodeByShopID(getThirdCodeByShopIDParam);
            if (thirdShopResponse.getCode() != 1 || CollectionUtils.isEmpty(thirdShopResponse.getData()))
                throw new BizException("未配置商户外部编号");
            var shopCode = thirdShopResponse.getData().get(0).ShopCode;
            SalesDataDto salesDataDto = new SalesDataDto();
            salesDataDto.setIncomeDate(DateTimeUtil.parseManyTypeDateTime(request.getIncomeDate()));
            // 生成单号
            String orderNo = LocalDateTimeUtil.format(salesDataDto.getIncomeDate(), DatePattern.PURE_DATE_PATTERN)
                    + new DecimalFormat("000000").format(shopId);
            if (!CollectionUtils.isEmpty(request.getPhotos())) {
                // 转化成内部地址
                List<String> collect = request.getPhotos().stream().map(e -> formatImgUrl(e)).collect(Collectors.toList());
                salesDataDto.setPhotos(collect);
            }
            salesDataDto.setOrderId(orderNo);
            salesDataDto.setStoreCode(shopCode);
            salesDataDto.setNote(request.getRemark());
            salesDataDto.setSalesDataItemDtoList(new ArrayList<>());
            // 支付编码转化
            String payCodeTranslate = getExtConfig(request.getMallId(), "PayCodeTranslate");
            Map payCodeTranslateMap = JsonUtil.parseObject(payCodeTranslate, Map.class);

            v.forEach(e -> {
                SalesDataDto.SalesDataItemDto salesDataItemDto = new SalesDataDto.SalesDataItemDto();
                salesDataItemDto.setIncomeAmount(e.getIncomeAmount());
                salesDataItemDto.setIncomeCount(e.getIncomeCount());
                if (payCodeTranslateMap != null && payCodeTranslateMap.containsKey(e.getCashType()))
                    salesDataItemDto.setCashType(payCodeTranslateMap.get(e.getCashType()).toString());
                else
                    salesDataItemDto.setCashType("CH");
                salesDataDto.getSalesDataItemDtoList().add(salesDataItemDto);
            });
            asyncService.asyncDo(()->{
                sendSalesReportWithRetry(request.getMallId(),JsonUtil.serialize(salesDataDto));
            });
        });
        return new ResultVO();
    }


    private void sendSalesReportWithRetry(long mallId, String salesData) {
        int maxRetries = 4;
        int retryCount = 0;
        while (retryCount < maxRetries) {
            try {
                var response = thirdApi.AnyMallCard(new AnyRequest() {{
                    setMallID(mallId);
                    setMethod("SalesReport");
                    setArgs(new ArrayList<>() {{
                        add(salesData);
                    }});
                }});

                if (response.getCode() != -1) {
                    // 如果返回码不是-1，说明请求成功，直接返回
                    return;
                }
                // 如果返回码是-1，增加重试次数
                retryCount++;
            }  catch (Exception e) {
                // 处理其他可能的异常
                retryCount++;
            }
        }
    }

    //endregion

    //region 绑定车牌
    @Autowired
    private FixedCarRepository fixedCarRepository;

    @Autowired
    private ClientPark clientPark;


    public boolean checkSeniorCarType(Map<String,String> carTypes,String carType){
        boolean exists=false;
        for (String value : carTypes.values()) {
            if (value.equals(carType)) {
                exists = true;
                break;
            }
        }
        return exists;
    };

    public Map<String,String> getExtConfig(long mallId){
        var extConfig = getExtConfig(mallId, "IFS_KeTuo_FixedCar");
        if(StringUtils.isEmpty(extConfig)){
            throw new BizException(0,"未开通此功能");
        }
        try {
            ObjectMapper objectMapper = new ObjectMapper();
           return  objectMapper.readValue(extConfig, new TypeReference<Map<String,String>>() {});
        }catch (Exception ex){
            throw new BizException(0,"配置错误");
        }
    }
    protected   String getUUID(){
        String s = UUID.randomUUID().toString();
        //去掉“-”符号
        return s.substring(0,8)+s.substring(9,13)+s.substring(14,18)+s.substring(19,23)+s.substring(24);
    }
    /**
     * 绑定车牌和解绑车牌推送
     * @param request
     * @return
     */
    public ResultVO MQBindAndUnBindCar(MQBindAndUnBindCarRequest request){
        var extConfig=getExtConfig(request.getMallId());
        //等于null,固定车新增和固定车充值
        FixedCar newFixedCar =new FixedCar();
        newFixedCar.setMallid(request.getMallId());
        newFixedCar.setCreateTime(LocalDateTime.now());
        newFixedCar.setUpdateTime(LocalDateTime.now());
        newFixedCar.setIsDel(false);
        newFixedCar.setUserId(request.getUserId());
        newFixedCar.setPlateNo(request.getPlateNo());
        var mallCard=getMallcard(new BaseUserIdRequest(request.getUserId(), request.getMallId()));
        newFixedCar.setCardNo(mallCard.getCardNo());
        newFixedCar.setCardTypeId(mallCard.getCardTypeID());
        newFixedCar.setUserName(mallCard.getUserName());
        newFixedCar.setMobile(mallCard.getMobile());
        newFixedCar.setOrderNo(getUUID());
        if(StringUtils.isEmpty(newFixedCar.getUserName())){//用户名为空，则获取昵称
            var user=getCurrUser(new BaseUserIdRequest(request.getUserId(),request.getMallId()));
            newFixedCar.setUserName(user.getNickName());
        }
        if(request.getAction()==1){//添加固定车
            if(!extConfig.containsKey(String.valueOf(newFixedCar.getCardTypeId()))){
                newFixedCar.setStatus(-1);
                fixedCarRepository.saveEntity(newFixedCar);
                return new ResultVO(1,"当前卡等级不支持此活动");
            }
            newFixedCar.setLogs(Arrays.asList(new ConciseOperateLog(0,"绑车牌推送",LocalDateTime.now(),"")));
            newFixedCar.setCarType(extConfig.get(String.valueOf(newFixedCar.getCardTypeId())));
            newFixedCar.setStatus(0); //新增

        }else if(request.getAction()==2){//解绑
            newFixedCar.setLogs(Arrays.asList(new ConciseOperateLog(0,"绑车牌推送",LocalDateTime.now(),"")));
            newFixedCar.setCarType(extConfig.get(String.valueOf(newFixedCar.getCardTypeId())));
            newFixedCar.setStatus(1); //删除
        }
        fixedCarRepository.saveEntity(newFixedCar);
        return new ResultVO();
    }

    /**
     * 卡等级变更事件
     */
    public ResultVO MQGradeChange(MQGradeChangeModel request){
        var extConfig=getExtConfig(request.MallID);
        GetPlateNoByUIDRequest plateNoByUIDRequest=new GetPlateNoByUIDRequest();
        plateNoByUIDRequest.setMallId(request.MallID);
        plateNoByUIDRequest.setUserId(request.UserID);
        var plateRes= clientPark.GetPlateNoByUID(plateNoByUIDRequest);
        if(plateRes.getCode()!=1){
            return new ResultVO(2,"获取车牌失败");
        }
        var plateNoList=plateRes.getData();
        if(CollectionUtils.isEmpty(plateNoList)){
            return new ResultVO(1,"未查询到绑定车牌");
        }
        for (var plateNo:plateNoList) {
            FixedCar newFixedCar =new FixedCar();
            newFixedCar.setMallid(request.MallID);
            newFixedCar.setCreateTime(LocalDateTime.now());
            newFixedCar.setUpdateTime(LocalDateTime.now());
            newFixedCar.setIsDel(false);
            newFixedCar.setUserId(request.UserID);
            newFixedCar.setPlateNo(plateNo.getPlateNo());
            var mallCard=getMallcard(new BaseUserIdRequest(request.UserID, request.MallID));
            newFixedCar.setCardNo(mallCard.getCardNo());
            newFixedCar.setCardTypeId(mallCard.getCardTypeID());
            newFixedCar.setUserName(mallCard.getUserName());
            newFixedCar.setMobile(mallCard.getMobile());
            newFixedCar.setOrderNo(getUUID());
            if(StringUtils.isEmpty(newFixedCar.getUserName())){//用户名为空，则获取昵称
                var user=getCurrUser(new BaseUserIdRequest(request.UserID,request.MallID));
                newFixedCar.setUserName(user.getNickName());
            }
            newFixedCar.setLogs(Arrays.asList(new ConciseOperateLog(0,"等级变更推送",LocalDateTime.now(),"")));
            newFixedCar.setCarType(extConfig.get(String.valueOf(newFixedCar.getCardTypeId())));
            newFixedCar.setStatus(2); //删除
            fixedCarRepository.saveEntity(newFixedCar);
        }
        return  new ResultVO();
    }

    /**
     * 执行科拓固定车
     * @return
     */
    public BizResult executeFixedCar()  {
        var carCardInfo= fixedCarRepository.getExecuteFirst();
        if(carCardInfo==null){
             return new BizResult(0,"没有可执行的数据");
        }
        var extConfig=getExtConfig(carCardInfo.getMallid());
        if(carCardInfo.getStatus()==0){
            //新增
            AddCarCardNo(carCardInfo);
        }
        else {//解绑或者升降级
            //region 查询是否有固定车
            var cardId = "";
            var carType = "";
            ObjectMapper objectMapper = new ObjectMapper();
            try {
                var getResp = thirdApi.AnyMallCard(new AnyRequest() {{
                    setMethod("GetCarCardInfo");
                    setMallID(carCardInfo.getMallid());
                    setArgs(Arrays.asList(carCardInfo.getPlateNo()));
                }});
                if (getResp.getCode() == 1) {
                    var getInfo = objectMapper.readValue(getResp.getData(), new TypeReference<Map<String, String>>() {
                    });
                    if (getInfo.containsKey("cardId")) {
                        cardId = getInfo.get("cardId");
                    } else {
                        throw new BindException(0, "获取cardId失败");
                    }
                    if (getInfo.containsKey("carLotList")) {
                        var carLotList = getInfo.get("carLotList");
                        List<Map<String, String>> list = objectMapper.readValue(carLotList, new TypeReference<List<Map<String, String>>>() {
                        });
                        var carLot = list.get(0);
                        if (carLot.containsKey("carType")) {
                            carType = carLot.get("carType");
                        } else {
                            throw new BindException(0, "获取carType失败");
                        }
                    } else {
                        throw new BindException(0, "获取carLotList失败");
                    }
                    fixedCarRepository.updateStatus(carCardInfo.getId(), null, carCardInfo.getThirdCardId(),"",
                            new ConciseOperateLog(0, "", LocalDateTime.now(), "查询固定车成功:cardId=" + cardId + ",carType=" + carType));
                } else {
                    fixedCarRepository.updateStatus(carCardInfo.getId(), null, "","", new ConciseOperateLog(0, "", LocalDateTime.now(), "失败" + getResp.getMessage()));
                }
            } catch (Exception ex) {
                fixedCarRepository.updateStatus(carCardInfo.getId(), null, "","", new ConciseOperateLog(0, "", LocalDateTime.now(), "失败" + ex.getMessage()));
            }

            //endregion
            //region 判断查到的数据是否是高级卡
            if(!StringUtils.isEmpty(cardId)&&!checkSeniorCarType(extConfig,carType)){
                fixedCarRepository.updateStatus(carCardInfo.getId(), 3, "", "",new ConciseOperateLog(0, "", LocalDateTime.now(), "查询到的数据不是高级卡，无需处理"));
                return new BizResult(1,"查询到的数据不是高级卡，无需处理");
            }
            //endregion
            if (carCardInfo.getStatus() == 1){//解绑
                if(StringUtils.isEmpty(cardId)){  //未查询到无需处理
                    fixedCarRepository.updateStatus(carCardInfo.getId(), 3, "", "",new ConciseOperateLog(0, "解绑执行", LocalDateTime.now(), "未查询到数据，无需处理"));
                }else  //查询到了解绑
                {
                    carCardInfo.setThirdCardId(cardId);
                    DelCarCardNo(carCardInfo);
                }

            }else if(carCardInfo.getStatus() == 2){ //升降级
                if(StringUtils.isEmpty(cardId)){ //未查询到
                    if(!extConfig.containsKey(String.valueOf(carCardInfo.getCardTypeId()))){ //判断不在卡等级范围内，不处理
                        fixedCarRepository.updateStatus(carCardInfo.getId(),5,null,"",new ConciseOperateLog(0,"升降级执行",LocalDateTime.now(),"无需处理"));
                        return new BizResult();
                    }
                    //在卡登记范围内执行新增操作
                    var newCarType=extConfig.get(String.valueOf(carCardInfo.getCardTypeId()));
                    carCardInfo.setCarType(newCarType);
                    AddCarCardNo(carCardInfo);
                }else{
                    //判断不在卡等级范围内，删除操作
                    if(!extConfig.containsKey(String.valueOf(carCardInfo.getCardTypeId()))){
                        carCardInfo.setThirdCardId(cardId);
                        return DelCarCardNo(carCardInfo);
                    }
                    var newCarType=extConfig.get(String.valueOf(carCardInfo.getCardTypeId()));
                    if(newCarType.equals(carType)){//carType相同，无需处理
                        fixedCarRepository.updateStatus(carCardInfo.getId(),5,null,newCarType,new ConciseOperateLog(0,"升降级执行",LocalDateTime.now(),"无需处理"));
                    }else{//carType不同，删除旧卡，新增新卡
                        carCardInfo.setCarType(newCarType);
                        carCardInfo.setThirdCardId(cardId);
                        DelCarCardNo(carCardInfo);
                        AddCarCardNo(carCardInfo);
                    }
                }

            }
        }
        return new BizResult();
    }

    /**
     * 解绑
     * @param carCardInfo
     * @return
     */
    public  BizResult DelCarCardNo(FixedCar carCardInfo){
        try {
            var delResp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMethod("DelCarCardInfo");
                setMallID(carCardInfo.getMallid());
                setArgs(Arrays.asList(carCardInfo.getThirdCardId()));
            }});
            if(delResp.getCode()==1){
                fixedCarRepository.updateStatus(carCardInfo.getId(),3,carCardInfo.getThirdCardId(),"",new ConciseOperateLog(0,"固定车删除",LocalDateTime.now(),"成功"));
            }else{
                fixedCarRepository.updateStatus(carCardInfo.getId(),4,carCardInfo.getThirdCardId(),"",new ConciseOperateLog(0,"固定车删除",LocalDateTime.now(),"失败"+delResp.getMessage()));
            }
        }catch (Exception ex){
            fixedCarRepository.updateStatus(carCardInfo.getId(), 4, carCardInfo.getThirdCardId(),"", new ConciseOperateLog(0, "固定车删除", LocalDateTime.now(), "失败:"+ex.getMessage()));
        }
        return new BizResult();
    }
    /**
     * 新增固定车
     */
    public BizResult AddCarCardNo(FixedCar carCardInfo){
        //region  固定车新增
        try {
            Map<String,String> cardInfo=new HashMap<>(){
                {
                    put("cardName",carCardInfo.getCardNo());
                    put("useName",carCardInfo.getUserName());
                    put("tel",carCardInfo.getMobile());
                }
            };
            List<Map<String,Object>> carLotList=Arrays.asList(new HashMap<>(){
                {
                    put("lotName",carCardInfo.getPlateNo());
                    put("carType",carCardInfo.getCarType());
                    put("sequence",1);
                    put("areaName",Arrays.asList("B1MVIP区域","IFS普车"));
                    put("areaId",Arrays.asList("15","1"));
                    put("lotCount",1);
                }
            });
            List<Map<String,Object>>  plateNoInfo=Arrays.asList(new HashMap<>(){
                {
                    put("plateNo",carCardInfo.getPlateNo());
                }
            });
            var addResp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMethod("AddCarCardNo");
                setMallID(carCardInfo.getMallid());
                setArgs(Arrays.asList(JsonUtil.serialize(cardInfo),JsonUtil.serialize(carLotList),JsonUtil.serialize(plateNoInfo)));
            }});
            if(addResp.getCode()==1){
                carCardInfo.setThirdCardId(addResp.getData());
                fixedCarRepository.updateStatus(carCardInfo.getId(),3,carCardInfo.getThirdCardId(),"",new ConciseOperateLog(0,"固定车新增",LocalDateTime.now(),"成功"));
            }else{
                fixedCarRepository.updateStatus(carCardInfo.getId(),4,null,"",new ConciseOperateLog(0,"固定车新增",LocalDateTime.now(),"失败"+addResp.getMessage()));
                return new BizResult(0,"固定车新增失败");
            }
        }catch (Exception ex){
            fixedCarRepository.updateStatus(carCardInfo.getId(),4,null,"",new ConciseOperateLog(0,"固定车新增",LocalDateTime.now(),"异常"+ex.getMessage()));
            return new BizResult(0,"固定车新增异常");
        }
        //endregion

        //region 固定车充值
        if(!StringUtils.isEmpty(carCardInfo.getThirdCardId())){
            try {
                var payResp = thirdApi.AnyMallCard(new AnyRequest() {{
                    setMethod("PayCarCardFee");
                    setMallID(carCardInfo.getMallid());
                    setArgs(Arrays.asList(carCardInfo.getThirdCardId(),carCardInfo.getOrderNo(),String.valueOf(carCardInfo.getCarType())));
                }});
                if(payResp.getCode()==1){
                    carCardInfo.setThirdCardId(payResp.getData());
                    fixedCarRepository.updatePayStatus(carCardInfo.getId(),1,new ConciseOperateLog(0,"固定车充值",LocalDateTime.now(),"成功"));
                }else{
                    fixedCarRepository.updatePayStatus(carCardInfo.getId(),2,new ConciseOperateLog(0,"固定车充值",LocalDateTime.now(),"失败："+payResp.getMessage()));
                    return new BizResult(0,"固定车充值失败");
                }
            }catch (Exception ex){
                fixedCarRepository.updatePayStatus(carCardInfo.getId(),2,new ConciseOperateLog(0,"固定车充值",LocalDateTime.now(),"异常："+ex.getMessage()));
                return new BizResult(0,"固定车充值异常");
            }
        }
        //endregion
        return new BizResult();
    }

    public BizResult retryPlateNo(long mallId,String plateNo){
        var extConfig=getExtConfig(mallId);
        //region 初始化数据
        //等于null,固定车新增和固定车充值
        FixedCar newFixedCar =new FixedCar();
        newFixedCar.setMallid(mallId);
        newFixedCar.setCreateTime(LocalDateTime.now());
        newFixedCar.setUpdateTime(LocalDateTime.now());
        newFixedCar.setIsDel(false);
        newFixedCar.setPlateNo(plateNo);
        newFixedCar.setStatus(6);
        newFixedCar.setOrderNo(getUUID());
        fixedCarRepository.saveEntity(newFixedCar);
        //endregion
        //region 获取车牌号绑定的用户
        long userId=0l;
        GetUserInfoByPlateNoRequest getUserInfoByPlateNoRequest=new GetUserInfoByPlateNoRequest();
        getUserInfoByPlateNoRequest.setPlateNo(plateNo);
        getUserInfoByPlateNoRequest.setMallId(mallId);
        var  userInfoByPlateNoRes=clientPark.getUserInfoByPlateNo(getUserInfoByPlateNoRequest);
        if(userInfoByPlateNoRes.getCode()==1){
            userId=userInfoByPlateNoRes.getData().getUserId();
        }
        if(userId>0){
            var mallCard=getMallcard(new BaseUserIdRequest(userId, mallId));
            newFixedCar.setCardNo(mallCard.getCardNo());
            newFixedCar.setCardTypeId(mallCard.getCardTypeID());
            newFixedCar.setUserName(mallCard.getUserName());
            newFixedCar.setMobile(mallCard.getMobile());
            newFixedCar.setOrderNo(getUUID());
            if(StringUtils.isEmpty(newFixedCar.getUserName())){//用户名为空，则获取昵称
                var user=getCurrUser(new BaseUserIdRequest(userId,mallId));
                newFixedCar.setUserName(user.getNickName());
            }
            fixedCarRepository.updateMallCard(newFixedCar);
        }
        //endregion
        //region 查询第三方
        var cardId = "";
        var carType = "";
        ObjectMapper objectMapper = new ObjectMapper();
        try {
            var getResp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMethod("GetCarCardInfo");
                setMallID(mallId);
                setArgs(Arrays.asList(plateNo));
            }});
            if (getResp.getCode() == 1) {
                var getInfo = objectMapper.readValue(getResp.getData(), new TypeReference<Map<String, String>>() {
                });
                if (getInfo.containsKey("cardId")) {
                    cardId = getInfo.get("cardId");
                } else {
                    throw new BindException(0, "获取cardId失败");
                }
                if (getInfo.containsKey("carLotList")) {
                    var carLotList = getInfo.get("carLotList");
                    List<Map<String, String>> list = objectMapper.readValue(carLotList, new TypeReference<List<Map<String, String>>>() {
                    });
                    var carLot = list.get(0);
                    if (carLot.containsKey("carType")) {
                        carType = carLot.get("carType");
                    } else {
                        throw new BindException(0, "获取carType失败");
                    }
                } else {
                    throw new BindException(0, "获取carLotList失败");
                }
                fixedCarRepository.updateStatus(newFixedCar.getId(), null, "","",
                        new ConciseOperateLog(0, "", LocalDateTime.now(), "查询固定车成功:cardId=" + cardId + ",carType=" + carType));
            } else {
                fixedCarRepository.updateStatus(newFixedCar.getId(), null, "","", new ConciseOperateLog(0, "", LocalDateTime.now(), "失败" + getResp.getMessage()));
            }
        } catch (Exception ex) {
            fixedCarRepository.updateStatus(newFixedCar.getId(), null, "","", new ConciseOperateLog(0, "", LocalDateTime.now(), "失败" + ex.getMessage()));
        }
        //endregion
        //region 判断查到的数据是否是高级卡
        if(!StringUtils.isEmpty(cardId)&&!checkSeniorCarType(extConfig,carType)){
            fixedCarRepository.updateStatus(newFixedCar.getId(), 3, "", "",new ConciseOperateLog(0, "", LocalDateTime.now(), "查询到的数据不是高级卡，无需处理"));
            return new BizResult(1,"查询到的数据不是高级卡，无需处理");
        }
        //endregion
        //region userId不存在cardId存在   删除
        if(userId<=0&&!StringUtils.isEmpty(cardId)){
            newFixedCar.setThirdCardId(cardId);
            return DelCarCardNo(newFixedCar);
        }else if(userId>0&&StringUtils.isEmpty(cardId)){
            //判断卡等级是否符合，不符合无需处理
            if(!extConfig.containsKey(String.valueOf(newFixedCar.getCardTypeId()))){ //判断不在卡等级范围内，不处理
                return new BizResult(1,"卡等级不在范围内，不处理");
            }
            //符合需要新增
            var newCarType=extConfig.get(String.valueOf(newFixedCar.getCardTypeId()));
            newFixedCar.setCarType(newCarType);
            return AddCarCardNo(newFixedCar);
        }else if(userId>0&&!StringUtils.isEmpty(cardId)){
            //判断卡等级是否符合，不符合无需处理
            if(!extConfig.containsKey(String.valueOf(newFixedCar.getCardTypeId()))){ //判断不在卡等级范围内，删除
                newFixedCar.setThirdCardId(cardId);
                return DelCarCardNo(newFixedCar);
            }else{
                //符合需要新增
                var newCarType=extConfig.get(String.valueOf(newFixedCar.getCardTypeId()));
                if(newCarType.equals(carType)){//carType相同，无需处理
                    return new BizResult(1,"carType相同，无需处理");
                }else{//carType不同，删除旧卡，新增新卡
                    newFixedCar.setCarType(newCarType);
                    newFixedCar.setThirdCardId(cardId);
                    DelCarCardNo(newFixedCar);
                    return AddCarCardNo(newFixedCar);
                }
            }
        }else{
            return new BizResult(1,"未查到userId，也未查到cardId，无需处理");
        }
        //endregion
    }
    //endregion


    //region ifs 消费积分
    public BizResult MQConsumeBonus(MQConsumeBonusRequest request) {
        var result = new BizResult();
        var cardConfig = getExtConfig(request.getMallId(), "IFS_Consume");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(0, "未开通此功能");
        }
        var model = new IFSConsumeRecord();
        boolean isContinue = false;
        try {
            var managerResult = clientCmx.GetUserManager(new GetAccountManagerByUserIdRequest(request.getMallId(), request.getUserId()));
            if (managerResult.getCode() == 1 && managerResult.getData() != null) {
                model.setManagerId(managerResult.getData().getCmsUserID());
                model.setCmsUserName(managerResult.getData().getManagerName());
                model.setManagerRealName(managerResult.getData().getManagerRealName());
                if (managerResult.getData().getCmsUserID() != null && managerResult.getData().getCmsUserID().compareTo(Long.valueOf(0)) > 0) {
                    isContinue = true;
                }
            }
        } catch (Exception exception) {

        }
        if (!isContinue) {
            return new BizResult(0, "】没有客户经理【" + request.getUserId() + "】");
        }
        model.setMallid(request.getMallId());
        model.setIsDel(false);
        model.setUserId(request.getUserId());
        model.setCardNo(request.getCardNo());
        model.setMobile(request.getMobile());
        model.setUserName(request.getUserName());
        model.setCardTypeId(request.getCardTypeId());
        try{
            // 获取用户姓名
            var userMallCardResult = clientUser.getMallCard(new GetMallCardRequest(request.getMallId(),request.getUserId()));
            if(userMallCardResult.getCode() == 1 && userMallCardResult.getData() != null){
                model.setUserName(userMallCardResult.getData().getUserName());
            }
        }catch (Exception exception){

        }
        try {
            var userResult = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallId()));
            if (userResult.getCode() == 1 && userResult.getData() != null) {
                var cardList = userResult.getData().stream().filter(x -> x.getId() == request.getCardTypeId()).collect(Collectors.toList());
                if (cardList != null && cardList.size() > 0) {
                    model.setCardTypeName(cardList.get(0).getTitle());
                }
            }
        } catch (Exception exception) {

        }
        try {
            var mallRes = mallClient.GetMallInfo(new GetMallInfoRequest() {
                {
                    setMallid(request.getMallId());
                }
            });
            if(mallRes.getCode()==1&&mallRes.getData()!=null){
                model.setMallName(mallRes.getData().MallName);
            }
        } catch (Exception exception) {

        }
        model.setShopName(request.getShopName());
        model.setCommercialTypeName(request.getCommercialTypeName());
        model.setTradeTime(request.TimeTradeTime());
        model.setAmount(request.getAmount());
        model.setBonus(request.getBonus());
        model.setConsBonusOrigin(request.getConsBonusOrigin());
        model.setEnterTime(request.TimeCreateTime());
        model.setTradeSerialNo(request.getTradeSerialNo());
        model.setShopId(request.getShopId());
        model.setCommercialTypeID(request.getCommercialTypeId());
        model.setTradeNo(request.getTradeNo());

        ifsConsumeRecordRepository.saveEntity(model);


        return result;
    }

    //endregion

    //region ifs退货退积分
    public BizResult MQReturnBonus(MQReturnBonusHistoryRequest request){
        var result = new BizResult<>();
        var cardConfig = getExtConfig(request.getMallId(), "IFS_Consume");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(0, "未开通此功能");
        }
        boolean isContinue = false;
        var model = new IFSConsumeRefundRecord();
        try {
            var managerResult = clientCmx.GetUserManager(new GetAccountManagerByUserIdRequest(request.getMallId(), request.getUid()));
            if(managerResult.getCode()==1 && managerResult.getData() != null){
                model.setManagerId(managerResult.getData().getCmsUserID());
                model.setCmsUserName(managerResult.getData().getManagerName());
                model.setManagerRealName(managerResult.getData().getManagerRealName());
                if(managerResult.getData().getCmsUserID() != null && managerResult.getData().getCmsUserID().compareTo(Long.valueOf(0))>0){
                    isContinue = true;
                }
            }
        }catch (Exception exception){

        }
        if(!isContinue){
            return new BizResult(0, "】没有客户经理【"+request.getUid()+"】");
        }
        try{
            // 获取用户姓名
            var userMallCardResult = clientUser.getMallCard(new GetMallCardRequest(request.getMallId(),request.getUid()));
            if(userMallCardResult.getCode() == 1 && userMallCardResult.getData() != null){
                model.setUserName(userMallCardResult.getData().getUserName());
            }
        }catch (Exception exception){

        }
        try {
            var mallRes = mallClient.GetMallInfo(new GetMallInfoRequest() {
                {
                    setMallid(request.getMallId());
                }
            });
            if(mallRes.getCode()==1&&mallRes.getData()!=null){
                model.setMallName(mallRes.getData().MallName);
            }
        } catch (Exception exception) {

        }
        model.setMallid(request.getMallId());
        model.setIsDel(false);
        model.setRefundNo(request.getId());
        model.setUserId(request.getUid());
        model.setCardNo(request.getCardNo());
        model.setMobile(request.getMobile());

        model.setShopName(request.getShopName());
        //model.setCommercialTypeName(request.getCommercialTypeName());
        model.setTradeTime(request.TimeTradeTime());
        model.setTradeSerialNo(request.getTradeSerialNo());
        model.setConsumeAmount(request.getConsumeAmount());
        model.setRefundTime(request.TimeCreateTime());
        model.setReturnAmount(request.getReturnAmount());
        model.setComsumeBonus(request.getComsumeBonus());
        model.setRealBonus(request.getRealBonus());
        model.setChannel(request.getChannel());

        ifsConsumeRefundRecordRepository.saveEntity(model);

        return result;
    }
    //endregion

}
