package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.enums.PayStatusEnum;
import com.jd.mallcoo.custom.common.enums.xtd.ProcessingStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.FileUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionCardRuleDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.RelegationDetailsExcelDto;
import com.jd.mallcoo.custom.mp.contract.request.jinguanghua.*;
import com.jd.mallcoo.custom.mp.contract.response.jinguanghua.*;
import com.jd.mallcoo.custom.mpcore.client.paycenter.ClientPay;
import com.jd.mallcoo.custom.mpcore.client.paycenter.dto.RefundRequest;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.AnyRequest;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.ThirdApi;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.AddProtectionRecordRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetMemberCardConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetUserRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.MemberCardConfigModel;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.jinguanghua.*;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.ExcelUtil;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfoV2;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.CardCategoryModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.TopImageModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDRelegationDetailed;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.io.File;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;
import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDateTime;
import java.time.Period;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class JGHMpService extends ServiceBase {
    @Autowired
    private ClientPay clientPay;
    @Autowired
    private JGHStoredConfigRepository jghStoredConfigRepository;
    @Autowired
    private JGHStoredValueCardRepository jghStoredValueCardRepository;
    @Autowired
    private JGHStoredValueCardLogRepository jghStoredValueCardLogRepository;
    @Autowired
    private JGHStoredOrderRepository jghStoredOrderRepository;
    @Autowired
    private JGHStoredRefundOrderRepository jghStoredRefundOrderRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;
    @Autowired
    private ThirdApi trdApiClient;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private ClientUser clientUser;

    //region 配置相关接口

    /**
     * 获取储值卡配置
     *
     * @param request
     * @return
     */
    public StoredCardConfigResponse getStoredCardConfig(BaseMallIDRequest request) {

        var config = jghStoredConfigRepository.queryOneByMallId(request.getMallID());
        if (config != null) {
            var result = ModelConverterUtil.toVo(config, StoredCardConfigResponse.class);
            return result;
        }
        throw new BizException(0, "请先完成储值卡基础配置！");

    }

    /**
     * 报存储值卡配置
     *
     * @param request
     * @return
     */
    public Boolean saveStoredCardConfig(SaveStoredCardConfigRequest request) {
        //实体构建
        JGHStoredConfig entity = JGHStoredConfig.CreateEntity(JGHStoredConfig.class);
        entity.setNotice(request.getNotice());
        entity.setAgreement(request.getAgreement());
        entity.setId(request.getId());
        entity.setImageList(new ArrayList<>());
        for (var img : request.getImageList()) {
            TopImageModel imgCopy = new TopImageModel();
            BeanUtils.copyProperties(img, imgCopy);
            entity.getImageList().add(imgCopy);
        }
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        //修改或新增
        JGHStoredConfig globalConfigSaveOrUpdate = jghStoredConfigRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return true;

    }

    /**
     * 报存储值卡分类配置
     *
     * @param request
     * @return
     */
    public Boolean saveStoredCardCategoryConfig(SaveStoredCardConfigRequest request) {
        //实体构建
        JGHStoredConfig entity = JGHStoredConfig.CreateEntity(JGHStoredConfig.class);
        entity.setCategoryList(new ArrayList<>());
        if (request.getCategoryList() != null && !request.getCategoryList().isEmpty()) {
            for (var category : request.getCategoryList()) {
                CardCategoryModel categoryCopy = new CardCategoryModel(category.getCategoryID(), category.getTitle());
                entity.getCategoryList().add(categoryCopy);
            }
        }
        entity.setMallid(request.getMallID());
        defaualVal(entity);
        //判断是否是修改
        JGHStoredConfig globalConfig = jghStoredConfigRepository.queryOneByMallId(request.getMallID());
        if (globalConfig != null) {
            entity.setId(globalConfig.getId());
        }
        //修改或新增
        JGHStoredConfig globalConfigSaveOrUpdate = jghStoredConfigRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return true;

    }

    //endregion

    //region 列表页 接口

    /**
     * 获取储值卡列表
     *
     * @param request
     * @return
     */
    public Pager<StoredCardResponse> getStoredCardList(GetStoredCardListRequest request) {
        Pager<StoredCardResponse> pageInfo = jghStoredValueCardRepository.qryStoredCardListPage(request);

        //查配置
        var config = jghStoredConfigRepository.queryOneByMallId(request.getMallID());
        for (StoredCardResponse info : pageInfo.getData()) {
            if (config != null && !config.getCategoryList().isEmpty()) {
                var cardCategoryModel = config.getCategoryList().stream().filter(item -> item.getCategoryID().equals(info.getcID())).findFirst().orElse(null);
                if (cardCategoryModel != null) {
                    info.setcTitle(cardCategoryModel.getTitle());
                }
            }
        }
        return pageInfo;
    }

    /* 更新权重值 */
    public Boolean updateStoredCardRank(UpdateStoredCardStatusRequest request) {
        JGHStoredValueCard entity = JGHStoredValueCard.CreateEntity(JGHStoredValueCard.class);
        entity.setId(request.getId());

        JGHStoredValueCard queryById = jghStoredValueCardRepository.queryById(entity);
        if (queryById == null) {
            throw new BizException(0, "此活动信息不存在！");
        }
        JGHStoredValueCardLog cardLog = jghStoredValueCardLogRepository.getCardLogByDBCard(queryById);

        entity.setRank(request.getRank());
        if(queryById.getVersion() != null){
            entity.setVersion(queryById.getVersion() + 1);
        }else{
            entity.setVersion(1);
        }
        defaualVal(entity);

        if(jghStoredValueCardRepository.updateById(entity)){
            var dbEntity = jghStoredValueCardRepository.queryById(request.getId(), true);
            jghStoredValueCardLogRepository.insertJGHStoredValueCardLog(cardLog, dbEntity);
            return true;
        }
        return false;
    }


    /**
     * 修改积分兑换活动 状态
     */
    public Boolean changeStoredCardStatus(UpdateStoredCardStatusRequest request) {
        JGHStoredValueCard entity = JGHStoredValueCard.CreateEntity(JGHStoredValueCard.class);
        if (request.getStatus() != null) {
            if (request.getStatus() == 1) {
                //上架
                entity.setStatus(1);
            } else if (request.getStatus() == 2) {
                //下架
                entity.setStatus(2);
            } else if (request.getStatus() == -1) {
                //删除
                entity.setIsDel(true);
            }
            entity.setId(request.getId());
            JGHStoredValueCard queryById = jghStoredValueCardRepository.queryById(entity);
            if (queryById == null) {
                throw new BizException(0, "此活动信息不存在！");
            }
            JGHStoredValueCardLog cardLog = jghStoredValueCardLogRepository.getCardLogByDBCard(queryById);

            defaualVal(entity);
            if(queryById.getVersion() != null){
                entity.setVersion(queryById.getVersion() + 1);
            }else{
                entity.setVersion(1);
            }
            if (jghStoredValueCardRepository.updateById(entity)) {
                var dbEntity = jghStoredValueCardRepository.queryById(entity.getId(), true);
                jghStoredValueCardLogRepository.insertJGHStoredValueCardLog(cardLog, dbEntity);
                return true;
            }
            throw new BizException(0, "操作失败！");
        }
        throw new BizException(0, "此操作不存在！");
    }


    /**
     * 获取储值卡详情
     *
     * @param request
     * @return
     */
    public StoredCardResponse getStoredCardDetail(BaseIdRequest request) {

        List<MemberCardConfigModel> cardList = new ArrayList<>();
        try{
            var cardData = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
            if (cardData.getCode() == 1) {
                cardList = cardData.getData();
            }
        }catch (Exception e){    }

        if(request.getId() > 0){
            var info = jghStoredValueCardRepository.queryById(request.getId());
            if(info == null){
                throw new BizException(0, "储值卡详情不存在！");
            }
            var result = ModelConverterUtil.toVo(info, StoredCardResponse.class);;
            //处理 卡级
            if(!CollectionUtils.isEmpty(cardList)){
                if(CollectionUtils.isEmpty(result.getCardLevelAmountList())){
                    List<CardLevelAmountModel> rules = cardList.stream().map(item -> {
                        CardLevelAmountModel cardRuleDto = new CardLevelAmountModel();
                        cardRuleDto.setCardID(item.getId());
                        cardRuleDto.setCardLevel(item.getCardLevel());
                        cardRuleDto.setTitle(item.getTitle());
                        cardRuleDto.setCardCode(item.getCode());
                        return cardRuleDto;
                    }).collect(Collectors.toList());
                    result.setCardLevelAmountList(rules);
                }else{
                    result.setCardLevelAmountList(new ArrayList<>());
                    for (MemberCardConfigModel cardModel : cardList) {
                        var cardRule = info.getCardLevelAmountList().stream().filter(x -> x.getCardCode().equals(cardModel.getCode())).findFirst().orElse(null);
                        CardLevelAmountModel cardRuleDto = new CardLevelAmountModel();
                        cardRuleDto.setCardID(cardModel.getId());
                        cardRuleDto.setCardLevel(cardModel.getCardLevel());
                        cardRuleDto.setTitle(cardModel.getTitle());
                        cardRuleDto.setCardCode(cardModel.getCode());
                        if(cardRule != null){
                            cardRuleDto.setAmount(cardRule.getAmount());
                        }
                        result.getCardLevelAmountList().add(cardRuleDto);
                    }
                }
            }
            return result;
        }
        //新活动
        if(!CollectionUtils.isEmpty(cardList)){
            StoredCardResponse result = new StoredCardResponse();
            List<CardLevelAmountModel> rules = cardList.stream().map(item -> {
                CardLevelAmountModel cardRuleDto = new CardLevelAmountModel();
                cardRuleDto.setCardID(item.getId());
                cardRuleDto.setCardLevel(item.getCardLevel());
                cardRuleDto.setTitle(item.getTitle());
                cardRuleDto.setCardCode(item.getCode());
                return cardRuleDto;
            }).collect(Collectors.toList());
//            rules = rules.stream().sorted((x,y) -> (int) (y.getCardLevel() - x.getCardLevel())).collect(Collectors.toList());
            result.setCardLevelAmountList(rules);
            result.setId(0L);
            return result;

        }
        throw new BizException(0, "未查询到储值卡详情！");

    }

    /**
     * 获取储值卡修改记录
     * @param request
     * @return
     */
    public List<StoredCardLogResponse> getStoredCardLog(IdRequest request) {
        var info = jghStoredValueCardLogRepository.qryStoredCardLogList(request.getMallID(), request.getId());
        return info;

//        List<StoredCardLogResponse> responseList = new ArrayList<>();
//        StoredCardLogResponse res = new StoredCardLogResponse();
//        List<StoredCardLogResponse.StoredCardLogModel> models = new ArrayList<>();
//        StoredCardLogResponse.StoredCardLogModel model = new StoredCardLogResponse.StoredCardLogModel();
//        model.setType(1);
//        model.setKey("储值卡名称");
//        model.setValue("测试积分卡");
//        models.add(model);
//
//        StoredCardLogResponse.StoredCardLogModel model1 = new StoredCardLogResponse.StoredCardLogModel();
//        model1.setType(1);
//        model1.setKey("储值卡名称1");
//        model1.setValue("测试积分卡1");
//        models.add(model1);
//
//        StoredCardLogResponse.StoredCardLogModel model2 = new StoredCardLogResponse.StoredCardLogModel();
//        model2.setType(2);
//        model2.setKey("卡样图片");
//        model2.setValue("sp_mall/62/ae/72/10-195d-4f57-bf12-9a496c4d5d03.jpg");
//        models.add(model2);
//
//        StoredCardLogResponse.StoredCardLogModel model3 = new StoredCardLogResponse.StoredCardLogModel();
//        model3.setType(1);
//        model3.setKey("储值卡名称2");
//        model3.setValue("测试积分卡3");
//        models.add(model3);
//
//        StoredCardLogResponse.StoredCardLogModel model4 = new StoredCardLogResponse.StoredCardLogModel();
//        model4.setType(3);
//        model4.setKey("规则说明");
//        model4.setValue("<img src=\"//i1.mallcoo.cn//mc/7217r038-59f1-490a-842f-9d1c0ce83ff3_800x1_3_0_0.jpg\" alt /><p>1.亲子游泳，水育早教，水育训练<strong>任选其一</strong>，需要<strong>提前1天预约</strong>。咨询电话13520171632</p><p>2.此券兑换成功后至北京荟聚<strong>2层童乐荟-优范儿</strong>店铺核销使用；</p><p>3.请在券有效期内完成兑换，逾期自动退款；</p><p>4.礼品/服务一经兑换，不退不换；</p><p>5.图片仅供参考，请以实物为准；</p><p>6.所兑换的礼品或服务不开具发票；</p><p>7.顾客理解并接受，店铺提供的产品或服务由相关店铺负责。</p>");
//        models.add(model4);
//
//        res.setLogModels(models);
//        res.setCreateTime(LocalDateTime.now());
//        res.setCreator("lp");
//        res.setCreatorId(33335L);
//
//        responseList.add(res);
//
//        StoredCardLogResponse res1 = new StoredCardLogResponse();
//        res1.setLogModels(models);
//        res1.setCreateTime(LocalDateTime.now());
//        res1.setCreator("lp_1");
//        res1.setCreatorId(222222L);
//
//        responseList.add(res1);
//

    }

    /**
     * 报存储值卡详情
     *
     * @param request
     * @return
     */
    public Boolean updateStoredCard(UpdateStoredCardRequest request) {
        //实体构建
        JGHStoredValueCard entity = JGHStoredValueCard.CreateEntity(JGHStoredValueCard.class);
        if(request.getId() == null){
            request.setId(0L);
        }
        BeanUtils.copyProperties(request, entity);
        entity.setId(request.getId());
        entity.setMallid(request.getMallID());
        defaualVal(entity);
        if (entity.getStartTime().compareTo(entity.getEndTime()) == 0) {
            throw new BizException(0, "操作失败，卡有效期异常！");
        }
        entity.setShopInfoList(new ArrayList<>());
        if(!CollectionUtils.isEmpty(request.getShopInfoList())){
            entity.setShopInfoList(ModelConverterUtil.toVos(request.getShopInfoList(), ShopInfoV2.class));
        }
        entity.setCardLevelAmountList(new ArrayList<>());
        if(!CollectionUtils.isEmpty(request.getCardLevelAmountList())){
            entity.setCardLevelAmountList(ModelConverterUtil.toVos(request.getCardLevelAmountList(), JGHStoredValueCard.CardLevelAmount.class));
        }
        if(entity.isHasForVIP() && CollectionUtils.isEmpty(entity.getCardLevelAmountList())){
            throw new BizException(0, "操作失败，卡级优惠金额配置异常！");
        }

        //默认截止时间 00：00：00 改为 23：59：59
        if (entity.getUseEndTime() != null) {
            String dayStr = DateTimeUtil.getLocalDateTimeToStr(entity.getUseEndTime(), "yyyy-MM-dd 00:00:00");
            LocalDateTime dayDate = DateTimeUtil.getLocalDateTimeFromStr(dayStr, null);
            entity.setUseEndTime(dayDate.plusDays(1).minusSeconds(1));
        }
        if (entity.getUseStartTime().compareTo(entity.getUseEndTime()) == 0) {
            throw new BizException(0, "操作失败，卡使用有效期异常！");
        }
        if (request.getId() <= 0) {
            var itemNo = autoIncrementedStringRepository.getNextCode("CZK"+request.getMallID(), request.getMallID(), JGHStoredValueCard.class.getName(),
                    "CardActivityNo", "00000");
            entity.setCardActivityNo(itemNo);
            entity.setSalesCount(0);//已售数量赋初值；
            entity.setVersion(0);
        }
        if(entity.getSalesCount() <= 0){
            entity.setSalesCount(0);
        }else{
            entity.delChange("SalesCount");
        }
        JGHStoredValueCardLog cardLog = null;
        if(request.getId() > 0){
            JGHStoredValueCard dbCard = jghStoredValueCardRepository.queryById(request.getId(), true);
            cardLog = jghStoredValueCardLogRepository.getCardLogByDBCard(dbCard);
            if(dbCard.getVersion() != null){
                entity.setVersion(dbCard.getVersion() + 1);
            }else{
                entity.setVersion(1);
            }
        }

        //修改或新增
        JGHStoredValueCard globalConfigSaveOrUpdate = jghStoredValueCardRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        if(cardLog == null){
            cardLog = jghStoredValueCardLogRepository.getCardLogByDBCard(globalConfigSaveOrUpdate);
        }
        var newEntity = jghStoredValueCardRepository.queryById(globalConfigSaveOrUpdate.getId(), true);
        jghStoredValueCardLogRepository.insertJGHStoredValueCardLog(cardLog, newEntity);

        return true;

    }

    //endregion

    //region 订单接口

    /**
     * 获取储值卡订单列表
     *
     * @param request
     * @return
     */
    public Pager<StoredCardOrderResponse> getStoredCardOrderList(GetStoredCardOrderListRequest request) {
        //校验购买时间
        if(request.getTimeStart() == null || request.getTimeEnd() == null){
            throw new BizException(0, "仅支持查询最近一年的订单");
        }
        Period period = Period.between(request.getTimeStart().toLocalDate(), request.getTimeEnd().toLocalDate());
        if(period.getYears() >= 1){
            throw new BizException(0, "仅支持查询最近一年内的订单");
        }

        Pager<StoredCardOrderResponse> pageInfo = jghStoredOrderRepository.qryStoredCardOrderListPage(request);
        return pageInfo;
    }

    /**
     * 获取订单日志
     *
     * @param request
     * @return
     */
    public List<OperateLogDto> getStoredCardOrderLogs(IdRequest request) {
        var record = jghStoredOrderRepository.getStoredCardOrderByID(request.getId());
        if (record == null) {
            throw new BizException(0, "订单不存在");
        }
        return ModelConverterUtil.toVos(record.getLogs(), OperateLogDto.class);
    }
    //endregion

    //region 管理员发起退款 //支付成功 制卡失败 //退款成功，退款失败 or 创建退款单失败

    /**
     * 管理员 操作 - 退款（订单退款、退款单退款）
     *
     * @param request
     * @return
     */
    public Boolean refundByAdmin(RefundByAdminRequest request) {

        //region 查询订单状态
        Criteria whereOrder = Criteria.where("MallID").is(request.getMallID()).and("OrderNo").is(request.getOrderNo());
        var orderModel = jghStoredOrderRepository.queryOne(whereOrder);
        if (orderModel == null) {
            throw new BizException(0, "未找到订单");
        }
        //endregion


        if (request.getType() != null && request.getType() == 1) {
            if (!orderModel.getOrderStatus().equals(4)) {
                //支付成功，制卡失败，才可以管理员退款
                throw new BizException(0, "订单状态异常，不可退卡");
            }
            if(orderModel.getCardType() == 1){
                throw new BizException(0, "积分购买订单不支持退款");
            }
            //制卡失败，整单退款
            JGHStoredOrder dbOrder = orderModel.CreateEntity();
            dbOrder.setLogs(orderModel.getLogs());
            //region 制卡失败，自动退款，发起退款
            LocalDateTime refundTime = LocalDateTime.now();
            var refundNo = autoIncrementedStringRepository.getNextCode("CZ_R"+orderModel.getMallid(), orderModel.getMallid(), JGHStoredRefundOrder.class.getName(), "RefundOrderNo", "0000000000");
            dbOrder.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("管理员发起手动退款")));
            //创建退款单
            JGHStoredRefundOrder refundOrder = JGHStoredRefundOrder.CreateEntity(JGHStoredRefundOrder.class);
            refundOrder.setMallid(orderModel.getMallid());
            refundOrder.setOrderNo(orderModel.getOrderNo());
            refundOrder.setRefundOrderNo(refundNo);
            refundOrder.setUserID(orderModel.getUserID());
            refundOrder.setCardNo(orderModel.getCardNo());
            refundOrder.setMobile(orderModel.getMobile());
            refundOrder.setDisplayAmount(orderModel.getDisplayAmount());
            refundOrder.setRefundTime(refundTime);
            List<OperateLog> refundOrderLog = new ArrayList<>() {{
                add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "管理员发起退款申请"));
            }};

            //计算 单张卡 实付金额
            if (orderModel.getPayAmount() == null || orderModel.getPayAmount().doubleValue() <= 0) {
                //处理 0 元订单，直接修改订单状态
                refundOrder.setRefundAmount(new BigDecimal("0"));
                refundOrder.setRefundStatus(1);//退款成功
                dbOrder.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "实付金额为零，退款成功"));
                refundOrderLog.add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "实付金额为零，退款成功"));

            } else {
                //整单退
                refundOrder.setRefundAmount(orderModel.getPayAmount());
                var refResult = clientPay.createRefund(new RefundRequest(orderModel.getPayAmount().doubleValue(), orderModel.getUserID(), orderModel.getOrderNo(), "定制储值卡，管理员发起退款操作", refundNo));
                if (refResult.getCode() == 1) {
                    refundOrder.setRefundStatus(2);//退款中
                    refundOrder.setRefundOrderID(refResult.getData().RefundId);
                    dbOrder.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "已受理退款，钱款将在1-7个工作日内返还您的账户"));
                    refundOrderLog.add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "已受理退款，钱款将在1-7个工作日内返还您的账户"));

                } else {
                    dbOrder.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));
                    refundOrderLog.add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));

                    refundOrder.setLogs(refundOrderLog);
                    jghStoredRefundOrderRepository.saveEntity(refundOrder);//退款单进表
                    jghStoredOrderRepository.saveEntity(dbOrder);//更新 订单日志及退款信息
                    //退款单失败 ，不调库存
                    throw new BizException(0, String.format("创建退款订单失败:%s", refResult.getMessage()));
                }
            }

            //处理库存 储值卡表 处理库存 调整库存，调整订单状态

            jghStoredValueCardRepository.changeSalesCount(orderModel.getCardActivityID(), -orderModel.getNum());
//            Criteria whereCard = Criteria.where("MallID").is(request.getMallID()).and("CardActivityNo").is(orderModel.getCardActivityNo());
//            var cardModel = jghStoredValueCardRepository.queryOne(whereCard);
//            JGHStoredValueCard dbCardModel = cardModel.CreateEntity();
//            dbCardModel.setSalesCount(cardModel.getSalesCount() - orderModel.getNum());//管理员退款，整单退
//            jghStoredValueCardRepository.saveEntity(dbCardModel);
            refundOrder.setLogs(refundOrderLog);
            jghStoredRefundOrderRepository.saveEntity(refundOrder);//退款单进表
            jghStoredOrderRepository.saveEntity(dbOrder);//更新 订单日志及退款信息

            //endregion

        } else {
            //退款单，重新发起退款 （PS：库存已处理）
            //region 查 退款单 状态
            var refundOrderModel = jghStoredRefundOrderRepository.queryById(request.getId());
            if (refundOrderModel == null) {
                throw new BizException(0, "未找到订单");
            }
            if (refundOrderModel.getRefundStatus() != 4) { //退卡成功
                throw new BizException(0, "订单状态异常，不可手动退款");
            }

            JGHStoredOrder dbOrder = orderModel.CreateEntity();
            dbOrder.setCardInfoList(orderModel.getCardInfoList());
            var dbStoredCard = dbOrder.getCardInfoList().stream().filter(x -> x.getStoreCardNo().equals(refundOrderModel.getStoreCardNo())).findFirst().orElse(null);
            if (dbStoredCard == null) {
                throw new BizException(0, "储值卡卡号异常");
            }
            dbOrder.setLogs(orderModel.getLogs());

            JGHStoredRefundOrder dbRefundOrder = refundOrderModel.CreateEntity();
            dbRefundOrder.setLogs(refundOrderModel.getLogs());
            LocalDateTime refundTime = LocalDateTime.now();
            dbRefundOrder.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), refundTime, "管理员发起手动退款"));

            var refResult = clientPay.createRefund(new RefundRequest(refundOrderModel.getRefundAmount().doubleValue(), refundOrderModel.getUserID(), refundOrderModel.getOrderNo(), "定制储值卡，管理员发起退款操作", refundOrderModel.getRefundOrderNo()));
            if (refResult.getCode() == 1) {
                dbStoredCard.setRefundStatus(2);//退款中 订单表 卡状态
                dbStoredCard.setRefundOrderID(refResult.getData().RefundId);
                dbOrder.getLogs().add(new OperateLog(refundOrderModel.getUserID(), refundOrderModel.getMobile(), LocalDateTime.now(), "已受理退款，钱款将在1-7个工作日内返还您的账户"));

                dbRefundOrder.setRefundStatus(2);//退款中  退款单表，退款状态
                dbRefundOrder.setRefundOrderID(refResult.getData().RefundId);
                dbRefundOrder.getLogs().add(new OperateLog(refundOrderModel.getUserID(), refundOrderModel.getMobile(), LocalDateTime.now(), "已受理退款，钱款将在1-7个工作日内返还您的账户"));
            } else {
                //已经退卡成功，二次管理员退款，后续失败（后台处理，重新创建退款单）
                dbOrder.getLogs().add(new OperateLog(refundOrderModel.getUserID(), refundOrderModel.getMobile(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));
                dbRefundOrder.getLogs().add(new OperateLog(refundOrderModel.getUserID(), refundOrderModel.getMobile(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));
            }
            jghStoredRefundOrderRepository.saveEntity(dbRefundOrder);//退款单更新
            jghStoredOrderRepository.saveEntity(dbOrder);//更新 订单日志及退款信息
            //endregion
        }

        return true;
    }


    //endregion

    //region 退款单

    /**
     * 获取储值卡订单列表
     *
     * @param request
     * @return
     */
    public Pager<StoredCardRefundOrderResponse> getStoredCardRefundOrderList(GetStoredCardRefundOrderListRequest request) {
        //校验购买时间
        if(request.getTimeStart() == null || request.getTimeEnd() == null){
            throw new BizException(0, "仅支持查询最近一年的订单");
        }
        Period period = Period.between(request.getTimeStart().toLocalDate(), request.getTimeEnd().toLocalDate());
        if(period.getYears() >= 1){
            throw new BizException(0, "仅支持查询最近一年内的订单");
        }

        Pager<StoredCardRefundOrderResponse> pageInfo = jghStoredRefundOrderRepository.qryStoredCardRefundOrderListPage(request);
        return pageInfo;
    }


    /**
     * 查询制卡进度 - 储值卡查询
     */
    public Boolean storeSaleQuery(IdRequest request){
        //1、查订单表，orderStatus == 4
        var order = jghStoredOrderRepository.queryById(request.getId());
        if (!order.getOrderStatus().equals(4)) {
            throw new BizException(0, "订单状态错误");
        }
        JGHStoredOrder dbOrder = order.CreateEntity();
        dbOrder.setLogs(order.getLogs());
        //2、查龙腾 saleQuery
        try {
            var thirdData = trdApiClient.AnyMallCard(new AnyRequest(
                    "StoreSaleQuery",
                    new ArrayList<>() {
                        {
                            add(order.getOrderNo());
                        }
                    }, request.getMallID()));

            dbOrder.getLogs().add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("管理员：查询制卡进度，状态：制卡中")));

            if(thirdData.getCode() == 1 && thirdData.getData() != null){
                var cardList = thirdData.getFormatData(StoreSaleResponse.class);
                //给订单卡信息，补充 储值卡卡号
                if(cardList != null && !cardList.getItems().isEmpty()){
                    dbOrder.setCardInfoList(new ArrayList<>());
                    for (var storeCard : cardList.getItems()) {
                        var sc = new JGHStoredOrder.CardInfoModel();
                        sc.setStoreCardNo(storeCard.getStorecardno());//活动储值卡号
                        sc.setStoreCardOrderNo(storeCard.getCardorderno());
                        dbOrder.getCardInfoList().add(sc);
                    }
                    dbOrder.setOrderStatus(PayStatusEnum.PAY_SUCCESS.getCode());
                    dbOrder.getLogs().add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("管理员：查询制卡进度成功，更新订单状态：缴费成功")));
                }
            }
            else{
                //查询失败
//            throw new BizException(0, thirdData.getMessage());
                dbOrder.getLogs().add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("管理员：查询制卡进度失败：%s", thirdData.getMessage())));
                //重新制卡 //处理制卡，获得储值卡信息
                List<Map<String, Object>> parameterList = new ArrayList<>();
                //查询 储值卡配置
                var cardModel = jghStoredValueCardRepository.queryById(order.getCardActivityID());
                List<String> shopCodes = new ArrayList<>();
                if(cardModel != null){
//                    if(order.getCardType() == 1 && !CollectionUtils.isEmpty(cardModel.getShopInfoList())){
//                        shopCodes = cardModel.getShopInfoList().stream().map(x -> x.getCode()).collect(Collectors.toList());
//                    }
                    if(!CollectionUtils.isEmpty(cardModel.getShopInfoList())){
                        shopCodes = cardModel.getShopInfoList().stream().map(x -> x.getCode()).collect(Collectors.toList());
                    }
                }

                for (int i = 1; i <= order.getNum(); i++) {
                    Map<String, Object> parameters = new HashMap<>();
                    parameters.put("cardorderno", String.format("%s_%d",order.getOrderNo(), i));
                    parameters.put("cardcode", String.valueOf(i));
                    parameters.put("tradetime", DateTimeUtil.getLocalDateTimeToStr(order.getCreateTime(), DateTimeUtil.DATETIME_LONG_FORMAT));
                    parameters.put("cardamount", order.getDisplayAmount());
                    parameters.put("saletype", order.getCardType()==1?"2":"1");
                    if(!CollectionUtils.isEmpty(shopCodes)){
                        parameters.put("merchants", shopCodes);
                    }
                    parameters.put("saleamount", order.getPayAmount().divide(new BigDecimal(order.getNum()))
                            .setScale(2, RoundingMode.FLOOR));
                    parameters.put("starttime", DateTimeUtil.getLocalDateTimeToStr(order.getUseStartTime(), DateTimeUtil.DATE_FORMAT));
                    parameters.put("endtime", DateTimeUtil.getLocalDateTimeToStr(order.getUseEndTime(), DateTimeUtil.DATE_FORMAT));
                    parameterList.add(parameters);
                }
                var trdResult = trdApiClient.AnyMallCard(new AnyRequest() {{
                    setMethod("StoreSale");//售卡
                    setMallID(order.getMallid());
                    setArgs(new ArrayList<>() {{
                        add(order.getCardNo());
                        add(order.getOrderNo());
                        add(JsonUtil.obj2String(parameterList));
                    }});
                }});

                if (trdResult.getCode() == 1 && trdResult.getData() != null) {
                    var cardList = trdResult.getFormatData(StoreSaleResponse.class);
                    //给订单卡信息，补充 储值卡卡号
                    if(cardList != null && !cardList.getItems().isEmpty()){
                        dbOrder.setCardInfoList(new ArrayList<>());
                        for (var storeCard : cardList.getItems()) {
                            var sc = new JGHStoredOrder.CardInfoModel();
                            sc.setStoreCardNo(storeCard.getStorecardno());//活动储值卡号
                            sc.setStoreCardOrderNo(storeCard.getCardorderno());
                            dbOrder.getCardInfoList().add(sc);
                        }
                        dbOrder.setOrderStatus(PayStatusEnum.PAY_SUCCESS.getCode());
                        dbOrder.getLogs().add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("管理员：重新制卡成功，更新订单状态：缴费成功")));
                    }

                }else{
                    dbOrder.getLogs().add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("管理员：重新制卡失败：%s", trdResult.getMessage())));
                }
            }

        } catch (Exception ex) {
            dbOrder.getLogs().add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("管理员：执行失败：%s", ex.getMessage())));
        }
        jghStoredOrderRepository.saveEntity(dbOrder);
        return true;
    }


    /**
     * 我的卡包 - 退卡
     * @param request
     * @return
     */
//    public Boolean getStoredFallByRefundOrderID(IdRequest request) {
//
//        //region 查 订单 状态
//        var orderModel = jghStoredRefundOrderRepository.queryById(request.getId());
//        if(orderModel == null){
//            throw new BizException(0, "未找到订单");
//        }
//        if(orderModel.getRefundStatus() != 4){
//            throw new BizException(0, "订单状态异常，不可手动退卡");
//        }
//        JGHStoredRefundOrder dbRefundOrder = orderModel.CreateEntity();
//        dbRefundOrder.setLogs(orderModel.getLogs());
//        LocalDateTime refundTime = LocalDateTime.now();
//        dbRefundOrder.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), refundTime, "管理员发起手动退卡"));
//
//        // 退卡
//        var thirdData = trdApiClient.AnyMallCard(new AnyRequest(
//                "StoreFall",
//                new ArrayList<>() {
//                    {
//                        add(orderModel.getStoreCardNo());
//                        add(orderModel.getRefundOrderNo());
//                    }
//                }, request.getMallID()));
//
//        if (thirdData.getCode() != 1) {
//            dbRefundOrder.setRefundStatus(4);
//            dbRefundOrder.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("储值卡：%s,退卡失败:%s", orderModel.getStoreCardNo(), thirdData.getMessage())));
//            jghStoredRefundOrderRepository.saveXADYCMemberDiscount(dbRefundOrder);//退款单进表
//            throw new BizException(0, String.format("储值卡：%s,退卡失败:%s", orderModel.getStoreCardNo(), thirdData.getMessage()));
//        }else{
//            dbRefundOrder.setRefundStatus(1);
//            dbRefundOrder.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("储值卡：%s,退卡成功", orderModel.getStoreCardNo())));
//            jghStoredRefundOrderRepository.saveXADYCMemberDiscount(dbRefundOrder);//退款单进表
//            return true;
//        }
//    }


    /**
     * 获取订单日志
     *
     * @param request
     * @return
     */
    public List<OperateLogDto> getStoredCardRefundOrderLogs(IdRequest request) {
        var record = jghStoredRefundOrderRepository.getStoredCardRefundOrderByID(request.getId());
        if (record == null) {
            throw new BizException(0, "订单不存在");
        }
        return ModelConverterUtil.toVos(record.getLogs(), OperateLogDto.class);
    }

    /**
     * 退款单号，状态修改
     *
     * @param request
     * @return
     */
    public List<OperateLogDto> updateStoredCardRefundOrderStatus(RefundAuditByAdminRequest request) {
        var record = jghStoredRefundOrderRepository.getStoredCardRefundOrderByID(request.getId());
        if (record == null) {
            throw new BizException(0, "退款单不存在");
        }
        JGHStoredRefundOrder dbRefundOrder = record.CreateEntity();
        dbRefundOrder.setRefundStatus(request.getAuditStatus());
        jghStoredRefundOrderRepository.saveEntity(dbRefundOrder);//退款单状态更新

        var order = jghStoredOrderRepository.getStoredCardOrderByOrderNo(record.getMallid() , record.getOrderNo());
        if (order == null) {
            throw new BizException(0, "订单不存在");
        }
        JGHStoredOrder dbOrder = order.CreateEntity();
        dbOrder.setCardInfoList(order.getCardInfoList());
        var dbStoredCard = dbOrder.getCardInfoList().stream().filter(x -> x.getStoreCardNo().equals(record.getStoreCardNo())).findFirst().orElse(null);
        dbStoredCard.setRefundStatus(1);//退款成功
        jghStoredOrderRepository.saveEntity(dbOrder);

        return ModelConverterUtil.toVos(record.getLogs(), OperateLogDto.class);
    }

    /**
     * 退款审核
     *
     * @param request
     * @return
     */
    public Boolean refundAuditByAdmin(RefundAuditByAdminRequest request) {
        // 退款单
        var refundOrder = jghStoredRefundOrderRepository.getStoredCardRefundOrderByID(request.getId());
        if (refundOrder == null || refundOrder.getRefundStatus() != 2) {
            throw new BizException(0, "当前退款单状态非退款中");
        }
        var orderModel = jghStoredOrderRepository.getStoredCardOrderByOrderNo(refundOrder.getMallid(), refundOrder.getOrderNo());
        if (orderModel == null)
            throw new BizException(0, "当前退款单异常");

        var dbStoredCard = orderModel.getCardInfoList().stream().filter(x -> x.getStoreCardNo().equals(refundOrder.getStoreCardNo())).findFirst().orElse(null);
        dbStoredCard.setRefundOrderNo(refundOrder.getRefundOrderNo());
        if (request.getAuditStatus() == 1) {
            // 审核通过
            orderModel.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(),
                    LocalDateTime.now(),
                    String.format("储值卡：%s,退卡审核%s", refundOrder.getStoreCardNo(), (request.getAuditStatus() == 1 ? "通过" : "驳回"))));
            refundOrder.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(),
                    LocalDateTime.now(),
                    String.format("储值卡：%s,退卡审核%s", refundOrder.getStoreCardNo(), (request.getAuditStatus() == 1 ? "通过" : "驳回"))));
            // 发起退卡
            var thirdData = trdApiClient.AnyMallCard(new AnyRequest(
                    "StoreFall",
                    new ArrayList<>() {
                        {
                            add(refundOrder.getStoreCardNo());
                            add(refundOrder.getRefundOrderNo());
                        }
                    }, request.getMallID()));
            String remarks = "";
            if (thirdData.getCode() != 1) {
                //退卡失败
                throw new BizException(0, "当前储值卡退卡失败");
            }

            //退卡 成功 直接 储值卡表 处理库存 调整库存，调整订单状态
            jghStoredValueCardRepository.changeSalesCount(orderModel.getCardActivityID(), -1);
//            Criteria whereCard = Criteria.where("MallID").is(request.getMallID()).and("CardActivityNo").is(orderModel.getCardActivityNo());
//            var cardModel = jghStoredValueCardRepository.queryOne(whereCard);
//            JGHStoredValueCard dbCardModel = cardModel.CreateEntity();
//            dbCardModel.setSalesCount(cardModel.getSalesCount() - 1);//手动退卡，一次一张
//            jghStoredValueCardRepository.saveEntity(dbCardModel);

            orderModel.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(),
                    LocalDateTime.now(), String.format("储值卡：%s,退卡成功", refundOrder.getStoreCardNo())));
            refundOrder.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(),
                    LocalDateTime.now(), String.format("储值卡：%s,退卡成功", refundOrder.getStoreCardNo())));

            // 创建退款单
            //计算 单张卡 实付金额
            if (orderModel.getPayAmount() == null || orderModel.getPayAmount().doubleValue() <= 0) {
                //处理 0 元订单，直接修改订单状态，退卡
                refundOrder.setRefundAmount(new BigDecimal("0"));
                refundOrder.setRefundStatus(1);//退款成功
                dbStoredCard.setRefundOrderID(refundOrder.getRefundOrderNo());
                dbStoredCard.setRefundStatus(1);//退款成功
                orderModel.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(),
                        LocalDateTime.now(), "储值卡：" + refundOrder.getStoreCardNo() + ",实付金额为零，退款成功"));
                refundOrder.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(),
                        LocalDateTime.now(), "实付金额为零，退款成功"));
            } else {
                var refResult = clientPay.createRefund(new RefundRequest(refundOrder.getRefundAmount()
                        .doubleValue(), orderModel.getUserID(), orderModel.getOrderNo(), "定制储值卡，退款审核通过，发起退款操作",
                        refundOrder.getRefundOrderNo()));
                if (refResult.getCode() == 1) {
                    dbStoredCard.setRefundStatus(2);//退款中 订单表 卡状态
                    dbStoredCard.setRefundOrderID(refResult.getData().RefundId);
                    orderModel.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(),
                            LocalDateTime.now(), "储值卡：" + refundOrder.getStoreCardNo() + ",已受理退款，钱款将在1-7个工作日内返还您的账户"));

                    refundOrder.setRefundStatus(2);//退款中  退款单表，退款状态
                    refundOrder.setRefundOrderID(refResult.getData().RefundId);
                    refundOrder.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(),
                            LocalDateTime.now(), "已受理退款，钱款将在1-7个工作日内返还您的账户"));
                } else {
                    //退卡成功，后续失败（后台处理，重新创建退款单）
                    orderModel.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(),
                            LocalDateTime.now(), String.format("储值卡：%s,创建退款订单失败:%s", refundOrder.getStoreCardNo(), refResult.getMessage())));
                    refundOrder.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(),
                            LocalDateTime.now(), String.format("储值卡：%s,创建退款订单失败:%s", refundOrder.getStoreCardNo(), refResult.getMessage())));
                }
            }
        } else {
            // 驳回
            refundOrder.setRefundStatus(3);//退款失败
            dbStoredCard.setRefundStatus(3);//退款失败
            orderModel.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(),
                    LocalDateTime.now(), String.format("储值卡：%s,退款申请驳回，原因：%s", refundOrder.getStoreCardNo(), request.getRemark())));
            refundOrder.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(),
                    LocalDateTime.now(), String.format("储值卡：%s,退款申请驳回，原因：%s", refundOrder.getStoreCardNo(), request.getRemark())));
        }
        RefundAuditor refundAuditor = new RefundAuditor();
        refundAuditor.setAuditTime(LocalDateTime.now());
        refundAuditor.setAuditorID(getCurrUser().getId());
        refundAuditor.setAuditor(getCurrUser().getName());
        refundAuditor.setRemark(request.getRemark());
        refundOrder.setRefundAuditor(refundAuditor);
        // 更新订单及退款单状态
        refundOrder.setRefundAuditStatus(request.getAuditStatus());
        jghStoredRefundOrderRepository.refundAuditPass(refundOrder);
        jghStoredOrderRepository.refundAuditPass(orderModel);
        return true;
    }

    //endregion



    //region 制卡失败重新制卡
    public List<String> updateOrderStoredCard(UpdateOrderStoreCardRequest request){

        if(StringUtils.isEmpty(request.getOrderNo())){
            throw new BizException(0, "订单不存在");
        }
        List<String> orderList = new ArrayList<>(Arrays.asList(request.getOrderNo().split(",")));

        asyncService.asyncDo(() -> {

            for (var orderNo : orderList) {
                var order = jghStoredOrderRepository.queryOne(Criteria.where("MallID").is(request.getMallID()).and("OrderNo").is(orderNo));
                if(order.getCardInfoList() == null || order.getCardInfoList().isEmpty()){
                    //重新发券
                    var logs = order.getLogs();
                    List<Map<String, Object>> parameterList = new ArrayList<>();
                    //查询 储值卡配置
                    var cardModel = jghStoredValueCardRepository.queryById(order.getCardActivityID());
                    List<String> shopCodes = new ArrayList<>();
                    if(cardModel != null){
//                        if(order.getCardType() == 1 && !CollectionUtils.isEmpty(cardModel.getShopInfoList())){
//                            shopCodes = cardModel.getShopInfoList().stream().map(x -> x.getCode()).collect(Collectors.toList());
//                        }
                        if( !CollectionUtils.isEmpty(cardModel.getShopInfoList())){
                            shopCodes = cardModel.getShopInfoList().stream().map(x -> x.getCode()).collect(Collectors.toList());
                        }
                    }
                    for (int i = 1; i <= order.getNum(); i++) {
                        Map<String, Object> parameters = new HashMap<>();
                        parameters.put("cardorderno", String.format("%s_%d",order.getOrderNo(), i));
                        parameters.put("cardcode", String.valueOf(i));
                        parameters.put("tradetime", DateTimeUtil.getLocalDateTimeToStr(order.getCreateTime(), DateTimeUtil.DATETIME_LONG_FORMAT));
                        parameters.put("cardamount", order.getDisplayAmount());
                        parameters.put("saletype", order.getCardType()==1?"2":"1");
                        if(!CollectionUtils.isEmpty(shopCodes)){
                            parameters.put("merchants", shopCodes);
                        }
                        parameters.put("saleamount", order.getPayAmount().divide(new BigDecimal(order.getNum()))
                                .setScale(2, RoundingMode.FLOOR));
                        parameters.put("starttime", DateTimeUtil.getLocalDateTimeToStr(order.getUseStartTime(), DateTimeUtil.DATE_FORMAT));
                        parameters.put("endtime", DateTimeUtil.getLocalDateTimeToStr(order.getUseEndTime(), DateTimeUtil.DATE_FORMAT));
                        parameterList.add(parameters);
                    }
                    var trdResult = trdApiClient.AnyMallCard(new AnyRequest() {{
                        setMethod("StoreSale");//售卡
                        setMallID(order.getMallid());
                        setArgs(new ArrayList<>() {{
                            add(order.getCardNo());
                            add(order.getOrderNo());
                            add(JsonUtil.obj2String(parameterList));
                        }});
                    }});
                    logs.add(new OperateLog(getCurrUser().getId(), "System", LocalDateTime.now(), String.format("管理员：重新发起制卡")));

                    JGHStoredOrder dbOrder = order.CreateEntity();

                    if (trdResult.getCode() != 1 && trdResult.getData() == null) {

                        logs.add(new OperateLog(getCurrUser().getId(), "System", LocalDateTime.now(), String.format("重新制卡失败:%s", trdResult.getMessage())));

                    }else{
                        var cardList = trdResult.getFormatData(StoreSaleResponse.class);
                        //给订单卡信息，补充 储值卡卡号
                        if(cardList != null && !cardList.getItems().isEmpty()){
                            dbOrder.setCardInfoList(new ArrayList<>());
                            for (var storeCard : cardList.getItems()) {
                                var sc = new JGHStoredOrder.CardInfoModel();
                                sc.setStoreCardNo(storeCard.getStorecardno());//活动储值卡号
                                sc.setStoreCardOrderNo(storeCard.getCardorderno());
                                dbOrder.getCardInfoList().add(sc);
                            }
                            dbOrder.setOrderStatus(PayStatusEnum.PAY_SUCCESS.getCode());
                            logs.add(new OperateLog(getCurrUser().getId(), "System", LocalDateTime.now(), String.format("管理员：重新发起制卡成功")));
                        }
                    }
                    dbOrder.setLogs(logs);
                    jghStoredOrderRepository.saveEntity(dbOrder);
                }
            }

        });

        return null;
    }

    public List<String> updateOrderStoredCardByFileUrl(UpdateOrderStoreCardByFileUrlRequest request){

        if(StringUtils.isEmpty(request.getFileUrl()) || StringUtils.isEmpty(request.getFileName())){
            throw new BizException(0, "参数异常");
        }

        asyncService.asyncDo(() -> {

            //region 下载
            try {
                FileUtil.downloadHttpUrl(request.getFileUrl(), "JGH_StoredCardTemp".concat(String.valueOf(request.getMallID())), request.getFileName());
            } catch (Exception ex) {
                throw new BizException(0, "执行失败：".concat(ex.getMessage()));
            }
            //endregion
            List<Object> data = null;
            //region 读取文件
            try {
                data = ExcelUtil.excelToObject(FileUtil.dirFilePath + "/JGH_StoredCardTemp".concat(String.valueOf(request.getMallID())) + "/" + request.getFileName(), null, 1, StoredCardExcelDto.class);
            } catch (Exception ex) {
                throw new BizException(0, "读取表格数据失败：".concat(ex.getMessage()));
            } finally {
                //region 删除文件
                try {
                    FileUtil.deleteDir(new File(FileUtil.dirFilePath + "/JGH_StoredCardTemp".concat(String.valueOf(request.getMallID()))));
                } catch (Exception ex) {

                }
                //endregion
            }
            //endregion
            if (CollectionUtils.isEmpty(data)) {
                throw new BizException(0, "读取表格数据失败：".concat("未读取到可用数据"));
            }
            long count = data.size();
            long successCount = 0L;
            for (var item : data) {
                StoredCardExcelDto storedCardDetailsItem = (StoredCardExcelDto) item;
                if (StringUtils.isEmpty(storedCardDetailsItem.getOrderNo()) || StringUtils.isEmpty(storedCardDetailsItem.getCardOrderNo()) || StringUtils.isEmpty(storedCardDetailsItem.getStoreCardNo())) {
                    count--;
                    continue;
                }
                //订单号查询
                var order = jghStoredOrderRepository.queryOne(Criteria.where("MallID").is(request.getMallID()).and("OrderNo").is(storedCardDetailsItem.getOrderNo()));
                if (order != null) {
                    JGHStoredOrder dbOrder = order.CreateEntity();
                    var logs = order.getLogs();
                    if (order.getCardInfoList() == null || order.getCardInfoList().isEmpty()) {

                        dbOrder.setCardInfoList(new ArrayList<>());

                        var sc = new JGHStoredOrder.CardInfoModel();
                        sc.setStoreCardNo(storedCardDetailsItem.getStoreCardNo());//活动储值卡号
                        sc.setStoreCardOrderNo(storedCardDetailsItem.getCardOrderNo());
                        dbOrder.getCardInfoList().add(sc);

                        dbOrder.setOrderStatus(PayStatusEnum.PAY_SUCCESS.getCode());
                        logs.add(new OperateLog(getCurrUser().getId(), "System", LocalDateTime.now(), String.format("管理员：同步储值卡信息")));

                        dbOrder.setLogs(logs);
                        jghStoredOrderRepository.saveEntity(dbOrder);

                    } else {
                        //验证 储值卡号，是否已添加

                        var cardInfo = order.getCardInfoList().stream().filter(x -> x.getStoreCardNo().equals(storedCardDetailsItem.getStoreCardNo()) || x.getStoreCardOrderNo().equals(storedCardDetailsItem.getCardOrderNo())).findFirst().orElse(null);
                        if(cardInfo == null){
                            dbOrder.setCardInfoList(order.getCardInfoList());
                            var sc = new JGHStoredOrder.CardInfoModel();
                            sc.setStoreCardNo(storedCardDetailsItem.getStoreCardNo());//活动储值卡号
                            sc.setStoreCardOrderNo(storedCardDetailsItem.getCardOrderNo());
                            dbOrder.getCardInfoList().add(sc);

                            dbOrder.setOrderStatus(PayStatusEnum.PAY_SUCCESS.getCode());
                            logs.add(new OperateLog(getCurrUser().getId(), "System", LocalDateTime.now(), String.format("管理员：同步储值卡信息")));
                            dbOrder.setLogs(logs);
                            jghStoredOrderRepository.saveEntity(dbOrder);
                        }

                    }
                }

            }

        });

        return null;
    }

    //endregion
}
