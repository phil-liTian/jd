package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSONArray;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ReduceFeeStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.request.xinghePoint.GetShopListRequest;
import com.jd.mallcoo.custom.contract.request.xinghePoint.PointDeductionCheckRequest;
import com.jd.mallcoo.custom.contract.request.xinghePoint.PointDeductionReturnRequest;
import com.jd.mallcoo.custom.contract.request.xinghePoint.PointDeductionUseRequest;
import com.jd.mallcoo.custom.contract.response.xingheCZK.GetShopListResponse;
import com.jd.mallcoo.custom.contract.response.xingheCZK.GetShopListV2Response;
import com.jd.mallcoo.custom.contract.response.xinghePoint.PointDeductionCheckResponse;
import com.jd.mallcoo.custom.contract.response.xinghePoint.PointDeductionReturnResponse;
import com.jd.mallcoo.custom.contract.response.xinghePoint.PointDeductionRuleResponse;
import com.jd.mallcoo.custom.contract.response.xinghePoint.PointDeductionUseResponse;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopInfoRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.ShopInfoModel;
import com.jd.mallcoo.custom.core.client.open.OpenServiceClient;
import com.jd.mallcoo.custom.core.client.open.dto.GetShopIDByThirdCodeParam;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.BonusPostRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardResponse;
import com.jd.mallcoo.custom.core.client.user.dto.ModifyVipBonusRevokeRequest;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.OrderConciseOperateLogRepository;
import com.jd.mallcoo.custom.core.repository.mongo.xinghePoint.XHMonthPointDeductionRecordRepository;
import com.jd.mallcoo.custom.core.repository.mongo.xinghePoint.XHPointDeductionMallRuleRepository;
import com.jd.mallcoo.custom.core.repository.mongo.xinghePoint.XHPointDeductionRecordRepository;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfoV3;
import com.jd.mallcoo.custom.pojo.mongo.custom.xhj.IntegralDeductionCardRule;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint.XHMonthPointDeductionRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint.XHPointDeductionMallRule;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint.XHPointDeductionRecord;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;


@Service
public class XingHePointService extends ServiceBase {
    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private MallClient mallClient;
    @Autowired
    private OpenServiceClient openServiceClient;
    @Autowired
    private XHPointDeductionMallRuleRepository mallRuleRepository;
    @Autowired
    private XHPointDeductionRecordRepository recordRepository;
    @Autowired
    private XHMonthPointDeductionRecordRepository monthRecordRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;
    @Autowired
    private OrderConciseOperateLogRepository operateLogRepository;


    //region api
    public PointDeductionRuleResponse getDeductionMallRule(IdRequest request) {
        var rule = mallRuleRepository.getConfigById(request.getId(), request.getMallID());
        if(rule == null){
            throw new BizException(0, "此积分抵现活动信息不存在！");
        }

        return ModelConverterUtil.toVo(rule, PointDeductionRuleResponse.class);
    }

    public GetShopListV2Response getShopList(GetShopListRequest request) {
        GetShopListV2Response response = new GetShopListV2Response();

        if(request.getId() <= 0 || request.getMallID() <= 0){
            throw new BizException(0, "参数异常！");
        }

        var mallRule = mallRuleRepository.getConfigById(request.getId(), request.getMallID());
        if(mallRule == null){
            throw new BizException(0, "此积分抵现活动信息不存在！");
        }

        if(CollectionUtils.isEmpty(mallRule.getShops())){
            throw new BizException(0, "未查到商户信息！");
        }

        List<ShopInfoV3> shopList = mallRule.getShops();
        List<GetShopListV2Response.GroupShopModel> groupShopModels = new ArrayList<>();

        // 根据 商户名 查询商户
        if(StringUtils.isNotEmpty(request.getKey())){
            shopList = mallRule.getShops().stream()
                    .filter(x -> (x.getName() != null && x.getName().toLowerCase().contains(request.getKey().toLowerCase())) || (x.getPinYin() != null && x.getPinYin().toLowerCase().contains(request.getKey().toLowerCase())))
                    .collect(Collectors.toList());
            if(CollectionUtils.isEmpty(shopList)){
                throw new BizException(0, "未查到商户信息");
            }
        }

        // 根据 搜索信息，查询list
        if(request.getType() != null){
            if(request.getType() == 1){
                //楼层 分类
                Map<Integer, List<ShopInfoV3>> groupedByFloorId = shopList.stream()
                        .filter(shopInfo -> shopInfo.getFloorID() != null)
                        .collect(Collectors.groupingBy(ShopInfoV3::getFloorID));

                for (Map.Entry<Integer, List<ShopInfoV3>> entry : groupedByFloorId.entrySet()) {
                    Integer floorID = entry.getKey();
                    String floorName = entry.getValue().get(0).getFloorName();
                    List<GetShopListResponse> shopInfoList = entry.getValue().stream()
                            .map(shopInfo -> new GetShopListResponse(shopInfo.getId(), shopInfo.getName(), shopInfo.getLogo(), floorID, floorName, shopInfo.getDoorNo()))
                            .collect(Collectors.toList());
                    var shopModel = new GetShopListV2Response.GroupShopModel();
                    shopModel.setFloorID(floorID);
                    shopModel.setFloorName(floorName);
                    shopModel.setShopList(shopInfoList);
                    groupShopModels.add(shopModel);
                }
                List<ShopInfoV3> nonFloor = shopList.stream()
                        .filter(shopInfo -> shopInfo.getFloorID() == null).collect(Collectors.toList());
                if(!CollectionUtils.isEmpty(nonFloor)){
                    List<GetShopListResponse> shopInfoList = nonFloor.stream()
                            .map(shopInfo -> new GetShopListResponse(shopInfo.getId(), shopInfo.getName(), shopInfo.getLogo()))
                            .collect(Collectors.toList());
                    var shopModel = new GetShopListV2Response.GroupShopModel();
                    shopModel.setFloorID(null);
                    shopModel.setFloorName("");
                    shopModel.setShopList(shopInfoList);
                    groupShopModels.add(shopModel);
                }
            }else {
                //业态 分类
                Map<Long, List<ShopInfoV3>> groupedByTypeID = shopList.stream()
                        .collect(Collectors.groupingBy(ShopInfoV3::getTypeID));

                for (Map.Entry<Long, List<ShopInfoV3>> entry : groupedByTypeID.entrySet()) {
                    Long typeID = entry.getKey();
                    String typeName = entry.getValue().get(0).getTypeName();
                    List<GetShopListResponse> shopInfoList = entry.getValue().stream()
                            .map(shopInfo -> new GetShopListResponse(shopInfo.getId(), shopInfo.getName(), shopInfo.getLogo(), shopInfo.getFloorID(),
                                    shopInfo.getFloorName(), shopInfo.getDoorNo()))
                            .collect(Collectors.toList());
                    var shopModel = new GetShopListV2Response.GroupShopModel();
                    shopModel.setTypeID(typeID);
                    shopModel.setTypeName(typeName);
                    shopModel.setShopList(shopInfoList);
                    groupShopModels.add(shopModel);
                }
            }
        }

        response.setShopModelList(groupShopModels);
        response.setTotalCount(shopList.size());

        return response;
    }
    //endregion


    //region service api

    /**
     * 预计算接口
     */
    public BizResult<PointDeductionCheckResponse> pointDeductionCheck(PointDeductionCheckRequest request) {

        //校验商户
        var shopInfo = getShopIDAnyStatus(request.getMallID(), request.getMcShopID(), request.getCrmShopID(), request.getDevShopID(), request.getAppId());
        if(shopInfo == null){
            return BizResultUtil.fail(-2, "参数异常：未找到相关商家");
        }
        var shopID = shopInfo.ShopID;

        //获取会员信息
        var mallCardReq = new GetMallCardRequest();
        mallCardReq.setMallID(request.getMallID());
        mallCardReq.setCardNO(request.getCardNo());
        mallCardReq.setiSRealBonus(true);
        var mallCardRes = clientUser.getMallCard(mallCardReq);
        if (mallCardRes == null || mallCardRes.getData() == null) {
            return BizResultUtil.fail(-1, "参数异常：未查询到相关会员信息");
        }
        if (mallCardRes.getCode() != 1 ) {
            return BizResultUtil.fail(mallCardRes.getCode(), mallCardRes.getMessage());
        }
        if (mallCardRes.getData().getBonus() <= 0)
        {
            return BizResultUtil.fail(0, "会员积分不足");
        }
        var mallCardData = mallCardRes.getData();

        var rulesConfig = mallRuleRepository.getConfig(request.getMallID(), shopID, mallCardRes.getData().getCardLevel());
        //未查询到对应可用抵扣规则
        if(CollectionUtils.isEmpty(rulesConfig)){
            throw new BizException(0, "很抱歉，今日抵现活动已结束。");
        }

        XHPointDeductionMallRule ruleConfig = null;
        IntegralDeductionCardRule cardRuleConfig = null;
        for (XHPointDeductionMallRule rConfig : rulesConfig) {
            var cardRule = rConfig.getCardRules().stream().filter(x -> x.getCardLevel().equals(mallCardRes.getData().getCardLevel())).findFirst().orElse(null);
            if(cardRule != null){
                ruleConfig = rConfig;
                cardRuleConfig = cardRule;
            }
        }
        if(ruleConfig == null || cardRuleConfig == null){
            throw new BizException(0, "很抱歉，当前会员等级未满足抵现条件。");
        }

        var response = new PointDeductionCheckResponse();
        response.setCardTitle(mallCardData.getCardTitle());
        response.setCardNo(mallCardData.getCardNo());
        response.setDynamicMallCardNo(request.getCardNo());
        response.setBonus(mallCardData.getBonus());

        response.setRuleID(ruleConfig.getId());
        response.setRuleTitle(ruleConfig.getActivityName());

        response.setCashInRatio(cardRuleConfig.getCashInRatio());
        response.setOrderDeductionRatio(ruleConfig.getOrderDeductionRatio());

        if(cardRuleConfig.getSingleMinDeductionAmount() != 0){
            response.setDeductionAmountMin(cardRuleConfig.getSingleMinDeductionAmount());
        }
        //当前规则下，当前卡级用户，单笔最低抵扣金额 * 积分抵现比例
        if(response.getDeductionAmountMin() != 0){
            response.setUseBonusMin(response.getDeductionAmountMin() * response.getCashInRatio());
        }

        //todo 检查 活动 规则 最低抵扣 限制
        var checkMallRule = checkActivityRule(ruleConfig, response.getDeductionAmountMin(), shopID, request.getAmount(), response.getDeductionAmountMin());
        if(checkMallRule.getBizCode() != 1){
            throw new BizException(checkMallRule.getBizCode(), checkMallRule.getMsg());
        }

        //todo 检查 用户卡级权限
        var checkMember = checkMemberCardLevel(ruleConfig, mallCardRes.getData(), shopID, response.getUseBonusMin(), response.getDeductionAmountMin());
        if(checkMember.getBizCode() != 1){
            throw new BizException(checkMember.getBizCode(), checkMember.getMsg());
        }
        Double dAmount = Math.min(checkMallRule.getData(), checkMember.getData());
        dAmount = Math.min(dAmount, Math.floor(response.getBonus() / cardRuleConfig.getCashInRatio()));

        //抵扣金额 四舍五入
        response.setDeductionAmount(Math.round(dAmount));
        //上述抵扣金额 所使用积分 ： 抵扣金额 * 积分抵现比例
        response.setUseBonus(Math.round(dAmount) * cardRuleConfig.getCashInRatio());

        return BizResultUtil.success(response);
    }

    /**
     * 抵现扣除接口
     */
    public BizResult<PointDeductionUseResponse> pointDeductionUse(PointDeductionUseRequest request) {

        //校验商户
        var shopInfo = getShopIDAnyStatus(request.getMallID(), request.getMcShopID(), request.getCrmShopID(), request.getDevShopID(), request.getAppId());
        if(shopInfo == null){
            return BizResultUtil.fail(-2, "参数异常：未找到相关商家");
        }
        var shopID = shopInfo.ShopID;

        //获取会员信息
        var mallCardReq = new GetMallCardRequest();
        mallCardReq.setMallID(request.getMallID());
        mallCardReq.setCardNO(request.getCardNo());
        mallCardReq.setiSRealBonus(true);
        var mallCardRes = clientUser.getMallCard(mallCardReq);
        if (mallCardRes == null || mallCardRes.getData() == null) {
            return BizResultUtil.fail(-1, "参数异常：未查询到相关会员信息");
        }
        if (mallCardRes.getCode() != 1 ) {
            return BizResultUtil.fail(mallCardRes.getCode(), mallCardRes.getMessage());
        }
        if (mallCardRes.getData().getBonus() <= 0)
        {
            return BizResultUtil.fail(0, "会员积分不足");
        }
        var mallCardData = mallCardRes.getData();


        //todo 验证消费单号 + shopID + CardNo + MallID  //判重元素：订单号+店铺+会员+金额
        Criteria recordWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ShopID").is(shopID).and("CardNo").is(request.getCardNo())
                .and("TradeSerialNo").is(request.getTradeSerialNo()).and("Amount").is(request.getAmount());
        var dbRecord = recordRepository.queryOne(recordWhere);
        if(dbRecord != null){

            var result = new BizResult<PointDeductionUseResponse>();
            result.setBizCode(10001);
            result.setMsg("重复抵扣");
            var response = new PointDeductionUseResponse();
            response.setCardTitle(mallCardData.getCardTitle());
            response.setCardNo(mallCardData.getCardNo());
            response.setDynamicMallCardNo(request.getCardNo());
            response.setBonus(mallCardData.getBonus());
            response.setTradeSerialNo(dbRecord.getTradeSerialNo());
            response.setRuleID(dbRecord.getRuleID());
            response.setRuleTitle(dbRecord.getRuleName());
            response.setDeductionNo(dbRecord.getOrderNo());
            response.setDeductionAmount(dbRecord.getDeductionAmount());
            response.setUseBonus(dbRecord.getUseBonus());

            result.setData(response);
            return result;
        }


        var key = "XH_Point_ConsumptionDeduction:" + request.getMallID() + "_" + request.getRuleID() + "_" + shopID + "_" + request.getCardNo();
        if (!redisUtils.getLock(key, 1, 2000L)) {
            throw new BizException(0, "当前繁忙中，请稍后重试");
        }

        var rulesConfig = mallRuleRepository.getConfig(request.getMallID(), shopID, mallCardRes.getData().getCardLevel());
        //未查询到对应可用抵扣规则
        if(CollectionUtils.isEmpty(rulesConfig)){
            throw new BizException(0, "很抱歉，今日抵现活动已结束。");
        }

        XHPointDeductionMallRule ruleConfig = null;
        IntegralDeductionCardRule cardRuleConfig = null;
        for (XHPointDeductionMallRule rConfig : rulesConfig) {
            var cardRule = rConfig.getCardRules().stream().filter(x -> x.getCardLevel().equals(mallCardRes.getData().getCardLevel())).findFirst().orElse(null);
            if(cardRule != null){
                ruleConfig = rConfig;
                cardRuleConfig = cardRule;
            }
        }
        if(ruleConfig == null || cardRuleConfig == null){
            throw new BizException(0, "很抱歉，当前会员等级未满足抵现条件。");
        }

        var response = new PointDeductionUseResponse();
        response.setCardTitle(mallCardData.getCardTitle());
        response.setCardNo(mallCardData.getCardNo());
        response.setDynamicMallCardNo(request.getCardNo());
        response.setBonus(mallCardData.getBonus());
        response.setTradeSerialNo(request.getTradeSerialNo());

        response.setRuleID(ruleConfig.getId());
        response.setRuleTitle(ruleConfig.getActivityName());

        try {

            //todo 检查 活动 规则 最低抵扣 限制
            var checkMallRule = checkActivityRule(ruleConfig, cardRuleConfig.getSingleMinDeductionAmount(), shopID, request.getAmount(), request.getDeductionAmount());
            if(checkMallRule.getBizCode() != 1){
                throw new BizException(checkMallRule.getBizCode(), checkMallRule.getMsg());
            }

            //todo 检查 用户卡级权限
            var useBonus = request.getDeductionAmount() * cardRuleConfig.getCashInRatio();
            var dAmount =  Math.floor(useBonus / cardRuleConfig.getCashInRatio());
            if(dAmount != request.getDeductionAmount()){
                return BizResultUtil.fail(0, "抵扣金额异常");
            }

            var checkMember = checkMemberCardLevel(ruleConfig, mallCardRes.getData(), shopID, useBonus, request.getDeductionAmount());
            if(checkMember.getBizCode() != 1){
                throw new BizException(checkMember.getBizCode(), checkMember.getMsg());
            }

            response.setDeductionAmount(request.getDeductionAmount());
            response.setUseBonus(useBonus);

            //扣减库存
            var dbRule = mallRuleRepository.changeRuleStatisticsData(ruleConfig.getId(), request.getDeductionAmount(), 1);
            if(dbRule == null){
                return BizResultUtil.fail(0, "抵扣失败，活动已结束");
            }
            //region 扣减库存后校验 总金额 总次数

            //校验活动金额限制
            if(dbRule.getActivityTotalAmount() > 0 && dbRule.getActivityTotalAmount() < dbRule.getOrderTotalAmount()){
                //还原库存
                mallRuleRepository.changeRuleStatisticsData(ruleConfig.getId(), -request.getDeductionAmount(), -1);

                if(dbRule.getActivityTotalAmount() - dbRule.getOrderTotalAmount() <= 0){
                    return BizResultUtil.fail(0, "活动抵扣额度已用完,活动结束");
                }
                return BizResultUtil.fail(-1, String.format("活动剩余额度[%.2f元],本次抵扣超出额度抵扣失败", dbRule.getActivityTotalAmount()-dbRule.getOrderTotalAmount()));
            }

            //校验单日金额限制
            if(dbRule.isHasSingeTotalAmountLimit() && dbRule.getSingeTotalAmountLimit() > 0 && dbRule.getSingeTotalAmountLimit() < dbRule.getSingeTotalAmount()){
                //还原库存
                mallRuleRepository.changeRuleStatisticsData(ruleConfig.getId(), -request.getDeductionAmount(), -1);

                if(dbRule.getActivityTotalAmount() - dbRule.getOrderTotalAmount() <= 0){
                    return BizResultUtil.fail(0, "活动今日抵扣额度已用完,活动结束");
                }
                return BizResultUtil.fail(-1, String.format("活动今日剩余额度[%.2f元],本次抵扣超出额度抵扣失败", dbRule.getSingeTotalAmountLimit()-dbRule.getSingeTotalAmount()));
            }

            //校验活动笔数限制
            if(dbRule.getActivitiesTotalNumber() > 0 && dbRule.getActivitiesTotalNumber() < dbRule.getOrderTotalCount()){
                //还原库存
                mallRuleRepository.changeRuleStatisticsData(ruleConfig.getId(), -request.getDeductionAmount(), -1);
                return BizResultUtil.fail(0, "活动笔数已用完,活动结束");
            }
            //校验单日活动笔数
            if(dbRule.isHasSingeTotalNumberLimit() && dbRule.getSingeTotalNumberLimit() > 0 && dbRule.getSingeTotalNumberLimit() < dbRule.getSingeTotalCount()){
                //还原库存
                mallRuleRepository.changeRuleStatisticsData(ruleConfig.getId(), -request.getDeductionAmount(), -1);
                return BizResultUtil.fail(0, "活动今日笔数已用完,活动结束");
            }
            //endregion

            //region 创建抵扣单
            XHPointDeductionRecord order = XHPointDeductionRecord.CreateEntity(XHPointDeductionRecord.class);
            var orderNo = autoIncrementedStringRepository.getNextCode(""+request.getMallID(), request.getMallID(), XHPointDeductionRecord.class.getName(),
                    "OrderNo", 0L, "0000000000");

            var log = new ConciseOperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(), "创建抵扣单");
            operateLogRepository.save(request.getMallID(), orderNo, XHPointDeductionRecord.class.getName(), log);

            order.setGroupID(ruleConfig.getGroupID());
            order.setMallid(request.getMallID());
            order.setOrderNo(orderNo);
            order.setTradeSerialNo(request.getTradeSerialNo());
            order.setShopID(shopID);
            order.setShopName(shopInfo.ShopName);
            order.setUserID(mallCardData.getUID());
            order.setNickName(mallCardData.getUserName());
            order.setMobile(mallCardData.getMobile());
            order.setCardNo(mallCardData.getCardNo());
            order.setMallCardTypeID(mallCardData.getCardTypeID());
            order.setMallCardTitle(mallCardData.getCardTitle());
            order.setRuleID(ruleConfig.getId());
            order.setRuleName(ruleConfig.getActivityName());
            order.setAmount(request.getAmount());
            order.setDeductionAmount(request.getDeductionAmount());
            order.setUseBonus(useBonus);
            order.setCashInRatio(cardRuleConfig.getCashInRatio());
            order.setRefundType(0);
            order.setHasReturn(false);
            order.setRollBackRefIDList(new ArrayList<>());
            order.setStatus(0);//默认失败
            recordRepository.saveEntity(order);
            //endregion

            //region 扣减积分
            ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
            String reduceFeeMsg = "";
            BonusPostRequest bonusPost = new BonusPostRequest();
            bonusPost.setBonus(-useBonus); // 扣减积分 传 负值
            bonusPost.setBonusAction(2000);
            bonusPost.setBonusTime(LocalDateTime.now());
            bonusPost.setCreatorID(mallCardData.getUID());
            bonusPost.setCreator(mallCardData.getUserName());
            bonusPost.setMallID(request.getMallID());
            bonusPost.setReason("积分抵现-".concat(ruleConfig.getActivityName()));
            bonusPost.setUserID(mallCardData.getUID());
            bonusPost.setCost(0);
            bonusPost.setPwd("");
            String refID = request.getMallID() + "_" + ruleConfig.getId() + "_" + mallCardData.getUID() + "_" + orderNo;
            bonusPost.setRefID(refID);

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

            if(reduceFeeStatus == ReduceFeeStatusEnum.Reduced){
                var log2 = new ConciseOperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
                        StringUtils.join("uid:",mallCardData.getUID(),";name:",mallCardData.getUserName(),";积分扣减成功:",String.valueOf(useBonus)));
                operateLogRepository.save(request.getMallID(), orderNo, XHPointDeductionRecord.class.getName(), log2);
            }

            //后续操作 更新订单
            var orderModel = recordRepository.getRecordByOrderNo(request.getMallID(), orderNo);
            if(orderModel == null){
                var log1 = new ConciseOperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
                        StringUtils.join("积分抵现下单失败","订单编号查询异常"));
                operateLogRepository.save(request.getMallID(), orderNo, XHPointDeductionRecord.class.getName(), log1);

                //还原库存
                mallRuleRepository.changeRuleStatisticsData(ruleConfig.getId(), -request.getDeductionAmount(), -1);

                if(reduceFeeStatus == ReduceFeeStatusEnum.Reduced){
                    //返回积分
                    ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest=new ModifyVipBonusRevokeRequest();
                    modifyVipBonusRevokeRequest.setMallID(request.getMallID());
                    modifyVipBonusRevokeRequest.setUserID(mallCardData.getUID());
                    modifyVipBonusRevokeRequest.setBonusAction(2000);
                    modifyVipBonusRevokeRequest.setBonus(useBonus); //已抵扣积分 回滚 传正
                    var rollRefID = refID + "_Revoke_0";//记录进 record 表
                    modifyVipBonusRevokeRequest.setRollBackRefID(rollRefID);
                    modifyVipBonusRevokeRequest.setRefID(refID);
                    var revokeResult = clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
                    if(revokeResult.getCode()==1){
                        //积分回滚 成功，修改 各项累计金额

                        var log3 = new ConciseOperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
                                StringUtils.join("返还积分成功"));
                        operateLogRepository.save(request.getMallID(), orderNo, XHPointDeductionRecord.class.getName(), log3);

                    }else{
                        //积分回滚失败，进日志
                        var log4 = new ConciseOperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
                                StringUtils.join("回滚积分失败；请求参数：".concat(JSONArray.toJSON(modifyVipBonusRevokeRequest).toString()).concat(";返回值:")
                                        .concat(JSONArray.toJSON(revokeResult).toString()).concat(";")));
                        operateLogRepository.save(request.getMallID(), orderNo, XHPointDeductionRecord.class.getName(), log4);
                    }
                }
                return BizResultUtil.fail(10001, "积分抵现下单失败");
            }
            XHPointDeductionRecord dbOrder = orderModel.CreateEntity();
            dbOrder.setModifyBonusRefID(refID);

            if (reduceFeeStatus == ReduceFeeStatusEnum.Failed || reduceFeeStatus == ReduceFeeStatusEnum.Timeout) {
                //扣减积分异常
                var log1 = new ConciseOperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
                        StringUtils.join("uid:",mallCardData.getUID(),";name:",mallCardData.getUserName(),";积分扣减失败:",reduceFeeMsg));
                operateLogRepository.save(request.getMallID(), orderNo, XHPointDeductionRecord.class.getName(), log1);

                //还原库存
                mallRuleRepository.changeRuleStatisticsData(ruleConfig.getId(), -request.getDeductionAmount(), -1);

                dbOrder.setStatus(0);//失败
                recordRepository.saveEntity(dbOrder);
                return BizResultUtil.fail(0, "积分抵现失败" + reduceFeeMsg);

            } else{
                dbOrder.setStatus(1);//成功
                recordRepository.saveEntity(dbOrder);
                response.setDeductionNo(orderNo);
            }
            //endregion

        }
        finally {
            redisUtils.releaseLock(key);
        }

        return BizResultUtil.success(response);

    }

    /**
     * 退回接口
     */
    public BizResult<PointDeductionReturnResponse> pointDeductionReturn(PointDeductionReturnRequest request) {

        //获取会员信息
        var mallCardReq = new GetMallCardRequest();
        mallCardReq.setMallID(request.getMallID());
        mallCardReq.setCardNO(request.getCardNo());
        mallCardReq.setiSRealBonus(true);
        var mallCardRes = clientUser.getMallCard(mallCardReq);
        if (mallCardRes == null || mallCardRes.getData() == null) {
            return BizResultUtil.fail(-1, "参数异常：未查询到相关会员信息");
        }
        if (mallCardRes.getCode() != 1 ) {
            return BizResultUtil.fail(mallCardRes.getCode(), mallCardRes.getMessage());
        }
        var mallCardData = mallCardRes.getData();

        Criteria returnWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ReturnOrderNo").is(request.getReturnOrderNo());
        var returnRecord = recordRepository.queryOne(returnWhere);
        if (returnRecord != null) {
            var result = new BizResult<PointDeductionReturnResponse>();
            result.setBizCode(10001);
            result.setMsg("重复退回");

            var response = new PointDeductionReturnResponse();
            response.setCardTitle(returnRecord.getMallCardTitle());
            response.setCardNo(returnRecord.getCardNo());
            response.setDynamicMallCardNo(request.getCardNo());
            response.setBonus(mallCardData.getBonus());

            response.setRuleID(returnRecord.getRuleID());
            response.setRuleTitle(returnRecord.getRuleName());

            response.setDeductionNo(returnRecord.getOrderNo());
            response.setReturnOrderNo(returnRecord.getReturnOrderNo());
            response.setTradeSerialNo(returnRecord.getTradeSerialNo());

            response.setDeductionAmount(returnRecord.getReturnDeductionAmount());
            response.setUseBonus(returnRecord.getReturnUseBonus());

            result.setData(response);
            return result;
        }


        Criteria recordWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("OrderNo").is(request.getDeductionNo())
                .and("TradeSerialNo").is(request.getTradeSerialNo()).and("CardNo").is(request.getCardNo());
        var record = recordRepository.queryOne(recordWhere);
        if (record == null) {
            return BizResultUtil.fail(0, "抵扣订单不存在");
        }
        if(record.getStatus() == 0){
            return BizResultUtil.fail(0, "当前订单不可撤销");
        }

        if(record.getStatus() == 2){
            var result = new BizResult<PointDeductionReturnResponse>();
            result.setBizCode(10001);
            result.setMsg("重复退回");

            var response = new PointDeductionReturnResponse();
            response.setCardTitle(record.getMallCardTitle());
            response.setCardNo(record.getCardNo());
            response.setDynamicMallCardNo(request.getCardNo());
            response.setBonus(mallCardData.getBonus());

            response.setRuleID(record.getRuleID());
            response.setRuleTitle(record.getRuleName());

            response.setDeductionNo(record.getOrderNo());
            response.setReturnOrderNo(record.getReturnOrderNo());
            response.setTradeSerialNo(record.getTradeSerialNo());

            response.setDeductionAmount(record.getReturnDeductionAmount());
            response.setUseBonus(record.getReturnUseBonus());

            result.setData(response);
            return result;
        }

        var log = new ConciseOperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
                StringUtils.join("撤销抵扣积分: ", record.getUseBonus(),"; 撤销抵扣金额:",record.getDeductionAmount()));
        operateLogRepository.save(request.getMallID(), record.getOrderNo(), XHPointDeductionRecord.class.getName(), log);

        //region 回滚积分
        try {
            ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest=new ModifyVipBonusRevokeRequest();
            modifyVipBonusRevokeRequest.setMallID(request.getMallID());
            modifyVipBonusRevokeRequest.setUserID(record.getUserID());
            modifyVipBonusRevokeRequest.setBonusAction(2000);
            modifyVipBonusRevokeRequest.setBonus(record.getUseBonus()); //已抵扣积分 回滚 传正
            var rollRefID = record.getModifyBonusRefID() + "_Revoke_0";//记录进 record 表
            if(!CollectionUtils.isEmpty(record.getRollBackRefIDList())){
                long refCount = record.getRollBackRefIDList().stream().count();
                rollRefID = record.getModifyBonusRefID()+"_Revoke_" + refCount;
            }
            modifyVipBonusRevokeRequest.setRollBackRefID(rollRefID);
            modifyVipBonusRevokeRequest.setRefID(record.getModifyBonusRefID());
            var revokeResult = clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
            if(revokeResult.getCode()==1){
                //积分回滚 成功，修改 各项累计金额
                recordRepository.updateDeductionAmount(record.getId(), record.getDeductionAmount(), record.getUseBonus());

                var log1 = new ConciseOperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
                        StringUtils.join("撤销抵扣积分成功"));
                operateLogRepository.save(request.getMallID(), record.getOrderNo(), XHPointDeductionRecord.class.getName(), log1);

                recordRepository.updateLogs(record.getId(), 2, rollRefID, request.getReturnOrderNo());

            }else{
                //积分回滚失败，进日志
                var log1 = new ConciseOperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
                        StringUtils.join("回滚积分失败；请求参数：".concat(JSONArray.toJSON(modifyVipBonusRevokeRequest).toString()).concat(";返回值:")
                                .concat(JSONArray.toJSON(revokeResult).toString()).concat(";")));
                operateLogRepository.save(request.getMallID(), record.getOrderNo(), XHPointDeductionRecord.class.getName(), log1);

                return BizResultUtil.fail(0, revokeResult.getMessage());
            }
        }catch (Exception ex){
            //积分回滚失败，进日志
            var log1 = new ConciseOperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
                    StringUtils.join("撤销抵扣积分失败：", ex.getMessage()));
            operateLogRepository.save(request.getMallID(), record.getOrderNo(), XHPointDeductionRecord.class.getName(), log1);

            return BizResultUtil.fail(0, "撤销积分失败:".concat(ex.getMessage()));
        }
        //endregion

        var response = new PointDeductionReturnResponse();
        response.setCardTitle(record.getMallCardTitle());
        response.setCardNo(record.getCardNo());
        response.setDynamicMallCardNo(request.getCardNo());
        response.setBonus(mallCardData.getBonus());

        response.setRuleID(record.getRuleID());
        response.setRuleTitle(record.getRuleName());

        response.setReturnOrderNo(request.getReturnOrderNo());

        response.setDeductionNo(record.getOrderNo());
        response.setTradeSerialNo(record.getTradeSerialNo());

        response.setDeductionAmount(record.getDeductionAmount());
        response.setUseBonus(record.getUseBonus());


        //修改积分规则，统计值
        var rule = mallRuleRepository.getConfigById(record.getRuleID(), record.getMallid());
        if(rule == null){

            var log1 = new ConciseOperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
                    StringUtils.join("抵现活动规则异常"));
            operateLogRepository.save(request.getMallID(), record.getOrderNo(), XHPointDeductionRecord.class.getName(), log1);

            return BizResultUtil.success(response);
        }
        //判断是否是当日订单
        var now=LocalDateTime.now();
        var startTime=LocalDateTime.of(now.getYear(),now.getMonth(),now.getDayOfMonth(),0,0,0);
        var endTime=startTime.plusDays(1).minusSeconds(1);
        boolean isToday = false;
        if (record.getCreateTime().isAfter(startTime) && record.getCreateTime().isBefore(endTime)) {
            //当日订单
            isToday = true;
        }
        //更新统计值
        mallRuleRepository.updateActivityRule(record.getRuleID(), record.getDeductionAmount(), 2, isToday);

        return BizResultUtil.success(response);
    }


    /**
     * 获取商户-不论状态
     * @param mallID mid
     * @param shopID 该商户在猫酷系统中的唯一编号
     * @param crmShopID 该商户在商场CRM系统中的唯一编号
     * @param devShopID 该商户在本开发者中的唯一编号，若使用此编号，则需提前将商户对应编号导入猫酷系统
     * @param devAppID 开发者ID
     * @return 商户信息
     */
    public ShopInfoModel getShopIDAnyStatus(long mallID, Long shopID, String crmShopID, String devShopID, String devAppID)
    {
        if (shopID != null)
        {
            var shopRequest = new GetShopInfoRequest();
            shopRequest.MallID = mallID;
            shopRequest.ShopID = shopID;
            shopRequest.IsIgoredStatus = true;
            var shopRes = mallClient.GetShopInfo(shopRequest);
            if (shopRes.getCode() == 1 && shopRes.getData() != null) {
                return shopRes.getData();
            }

            return null;
        }
        if (StringUtils.isNotEmpty(crmShopID))
        {
            var shopRequest = new GetShopInfoRequest();
            shopRequest.MallID = mallID;
            shopRequest.ShopCode = crmShopID;
            shopRequest.IsIgoredStatus = true;
            var shopRes = mallClient.GetShopInfo(shopRequest);
            if (shopRes.getCode() == 1 && shopRes.getData() != null) {
                return shopRes.getData();
            }

            return null;
        }
        if (StringUtils.isNotEmpty(devShopID) && StringUtils.isNotEmpty(devAppID))
        {
            GetShopIDByThirdCodeParam getShopIDByThirdCodeParam = new GetShopIDByThirdCodeParam();
            getShopIDByThirdCodeParam.MallID = mallID;
            getShopIDByThirdCodeParam.AppID = devAppID;
            getShopIDByThirdCodeParam.TPSCCode = devShopID;
            var shopId_res = openServiceClient.GetShopIDByThirdCode(getShopIDByThirdCodeParam);
            ShopInfoModel shopInfo = null;
            if (shopId_res.getCode() == 1 && shopId_res.getData() != null) {
                var shop_res = mallClient.GetShopInfo(new GetShopInfoRequest(mallID, shopId_res.getData()));
                if (shop_res.getCode() == 1 && shop_res.getData() != null){
                    return shop_res.getData();
                }

                return null;
            }
        }
        return null;
    }

    /**
     * 校验活动规则
     */
    public BizResult<Double> checkActivityRule(XHPointDeductionMallRule ruleConfig, Double deductionAmountMinConfig, Long shopID, Double amount, Double deductionAmount){
        //region 当前抵扣规则
        if(ruleConfig.getMinOrderAmount() != 0 && amount < ruleConfig.getMinOrderAmount()){
            //当前规则下，单笔最低订单金额
            return BizResultUtil.fail(0, "订单金额不足最低订单金额配置");
        }

        //检查抵扣规则的统计数据,及清零 当日统计数据
        if(ruleConfig.getLastOrderTime() != null && ruleConfig.getLastOrderTime().toLocalDate().isBefore(LocalDate.now())
                && ruleConfig.getSingeTotalAmount() != 0 && ruleConfig.getSingeTotalCount() != 0){
            //日期变更，最后订单日期，小于当前日期
            mallRuleRepository.updateRuleStatisticsData(ruleConfig.getId());
            ruleConfig.setSingeTotalAmount(0);
            ruleConfig.setSingeTotalCount(0);
        }
        var shopInfo = ruleConfig.getShops().stream().filter(x -> x.getId() == shopID).findFirst().orElse(null);
        if(shopInfo == null){
            return BizResultUtil.fail(0, "当前抵扣活动不包含当前商户");
        }
        //校验活动有效期
        var now = LocalDateTime.now();
        if(now.isBefore(ruleConfig.getActivityBegin()) || now.isAfter(ruleConfig.getActivityEnd())){
            return BizResultUtil.fail(0, "很抱歉，今日抵现活动已结束。");//"当前抵扣活动不在有效期");
        }
        //校验活动有效时段
        if(ruleConfig.isHasAvailableWeek()){
//            Integer week = ruleConfig.getWeekDays().stream().filter(w -> w.intValue() == now.getDayOfWeek().getValue()).findFirst().orElse(null);
            if(!ruleConfig.getWeekDays().contains(now.getDayOfWeek().getValue())){
                return BizResultUtil.fail(0, "当前日期不在活动可用时段");
            }
        }
        if(ruleConfig.isHasAvailableTime() && StringUtils.isNotEmpty(ruleConfig.getAvailableTimeBegin()) && StringUtils.isNotEmpty(ruleConfig.getAvailableTimeEnd())){
            LocalTime nowTime = now.toLocalTime();
            LocalTime startTime = LocalTime.parse(ruleConfig.getAvailableTimeBegin());
            LocalTime endTime = LocalTime.parse(ruleConfig.getAvailableTimeEnd());
            if(startTime.isAfter(nowTime) || endTime.isBefore(nowTime)){
                return BizResultUtil.fail(0, "当前时间不在活动可用时段");
            }
        }
        //整单折扣比例 计算 四舍五入
        double dAmount = Math.round(amount * ruleConfig.getOrderDeductionRatio() / 100);
        if(deductionAmountMinConfig != null && deductionAmountMinConfig > 0){
            if(dAmount < deductionAmountMinConfig){
                return BizResultUtil.fail(0, "订单金额不满足最低折扣金额要求");
            }
        }
        if(deductionAmount != null){
            if(dAmount < deductionAmount){
                return BizResultUtil.fail(0, "折扣金额超过整单可用最大折扣");
            }

            //校验活动金额限制
            if(ruleConfig.getActivityTotalAmount() > 0){
                if(ruleConfig.getActivityTotalAmount() < ruleConfig.getOrderTotalAmount() + deductionAmount){
                    if(ruleConfig.getActivityTotalAmount()-ruleConfig.getOrderTotalAmount() <= 0){
                        return BizResultUtil.fail(0, "活动抵扣额度已用完,活动结束");
                    }
                    return BizResultUtil.fail(-1, String.format("活动剩余额度[%.2f元],本次抵扣超出额度抵扣失败", ruleConfig.getActivityTotalAmount()-ruleConfig.getOrderTotalAmount()));
                }else{
                    //剩余可用 金额
                    var tAmount = ruleConfig.getActivityTotalAmount() - ruleConfig.getOrderTotalAmount();
                    dAmount = Math.min(dAmount, tAmount);
                }
            }
            //校验单日金额限制
            if(ruleConfig.isHasSingeTotalAmountLimit() && ruleConfig.getSingeTotalAmountLimit() > 0){
                if(ruleConfig.getSingeTotalAmountLimit() < ruleConfig.getSingeTotalAmount() + deductionAmount){
                    if(ruleConfig.getActivityTotalAmount()-ruleConfig.getOrderTotalAmount() <= 0){
                        return BizResultUtil.fail(0, "活动今日抵扣额度已用完,活动结束");
                    }
                    return BizResultUtil.fail(-1, String.format("活动今日剩余额度[%.2f元],本次抵扣超出额度抵扣失败", ruleConfig.getSingeTotalAmountLimit()-ruleConfig.getSingeTotalAmount()));
                }else {
                    //剩余可用 金额
                    var sAmount = ruleConfig.getSingeTotalAmountLimit() - ruleConfig.getSingeTotalAmount();
                    dAmount = Math.min(dAmount, sAmount);
                }
            }
        }

        //校验活动笔数限制
        if(ruleConfig.getActivitiesTotalNumber() > 0 && ruleConfig.getActivitiesTotalNumber() < ruleConfig.getOrderTotalCount() + 1){
            return BizResultUtil.fail(0, "活动笔数已用完,活动结束");
        }
        //校验单日活动笔数
        if(ruleConfig.isHasSingeTotalNumberLimit() && ruleConfig.getSingeTotalNumberLimit() > 0 && ruleConfig.getSingeTotalNumberLimit() < ruleConfig.getSingeTotalCount() + 1){
            return BizResultUtil.fail(0, "活动今日笔数已用完,活动结束");
        }
        //endregion
        return BizResultUtil.success(dAmount);
    }

    /**
     * 校验卡级规则 限制
     * @param useBonus 最小抵扣金额使用积分
     * @param deductionAmount 最小抵扣金额
     * @return 当前规则下 最大可抵扣金额
     */
    public BizResult<Double> checkMemberCardLevel(XHPointDeductionMallRule ruleConfig, GetMallCardResponse mallCardInfoData, Long shopID, Double useBonus, Double deductionAmount ){
        Double dAmount = Double.MAX_VALUE;
        //region 卡级抵扣校验
        //校验积分
        if(useBonus != null && useBonus > mallCardInfoData.getBonus()){
            return BizResultUtil.fail(0, "当前会员可用积分不足");
        }

        //校验当前会员卡级是否符合
        IntegralDeductionCardRule cardRule = ruleConfig.getCardRules().stream().filter(c -> c.getCardLevel().equals(mallCardInfoData.getCardLevel())).findFirst().orElse(null);
        if(cardRule == null){
            return BizResultUtil.fail(0, "当前会员卡级没有对应抵扣优惠");
        }
        //todo 校验积分 抵扣金额 比例
        if(deductionAmount != null){
            if(useBonus != null && useBonus != deductionAmount * cardRule.getCashInRatio()){
                return BizResultUtil.fail(0, "当前会员积分抵扣金额异常");
            }
            //校验 单笔最低抵扣金额，单笔最高抵扣金额
            if(cardRule.getSingleMinDeductionAmount() > 0){
                if(deductionAmount < cardRule.getSingleMinDeductionAmount()){
                    return BizResultUtil.fail(0, "当前抵扣金额不符合当前卡级单笔最低抵扣额度限制");
                }
            }
            if(cardRule.getSingleMaxDeductionAmount() > 0){
                if(deductionAmount > cardRule.getSingleMaxDeductionAmount()){
                    return BizResultUtil.fail(0, "当前抵扣金额不符合当前卡级单笔最高抵扣额度限制");
                }
            }
        }

        //todo 校验 卡级规则 剩余次数,/ 剩余金额
        if(cardRule.getCashNumberLimit() > 0 || cardRule.getCreditLimit() > 0){
            var records = recordRepository.deductionAmountCount(ruleConfig.getMallid(), ruleConfig.getId(), mallCardInfoData.getCardTypeID(), mallCardInfoData.getUID(), null);
            if (!CollectionUtils.isEmpty(records))
            {
                var count = records.stream().count();
                if(cardRule.getCashNumberLimit() > 0 && count >= cardRule.getCashNumberLimit()){
                    return BizResultUtil.fail(0, "抵扣次数已达到最大抵扣上限");
                }
                var amount = records.stream().mapToDouble(XHPointDeductionRecord::getDeductionAmount).sum();
                if(cardRule.getCreditLimit() > 0){
                    if(amount >= cardRule.getCreditLimit()){
                        return BizResultUtil.fail(0, "抵扣金额已达到最大抵扣上限");
                    }
                    if( deductionAmount != null){
                        //历史抵扣金额 + 本单抵扣金额 > 单店最大抵现金额限制
                        if(amount + deductionAmount > cardRule.getCreditLimit()){
                            return BizResultUtil.fail(-1, String.format("卡级今日剩余额度[%.2f元],本次抵扣超出额度抵扣失败", cardRule.getCreditLimit() - amount));
                        }else{
                            //当前卡等级  剩余可用抵扣金额
                            var cardAmount = cardRule.getCreditLimit() - amount;
                            dAmount = Math.min(dAmount, cardAmount);
                        }
                    }
                }
            }else{
                if(deductionAmount != null && cardRule.getCreditLimit() > 0){
                    if(deductionAmount > cardRule.getCreditLimit()){
                        return BizResultUtil.fail(-1, String.format("卡级今日剩余额度[%.2f元],本次抵扣超出额度抵扣失败", cardRule.getCreditLimit()));
                    }else {
                        var cardAmount = cardRule.getCreditLimit();
                        dAmount = Math.min(dAmount, cardAmount);
                    }
                }
            }
        }

        //todo 校验 卡级规则  单店剩余次数 / 单店剩余金额
        if(cardRule.getSingleShopNumberLimit() > 0 || cardRule.getSingleShopCreditLimit() > 0){
            var records = recordRepository.deductionAmountCount(ruleConfig.getMallid(), ruleConfig.getId(),
                    mallCardInfoData.getCardTypeID(), mallCardInfoData.getUID(), shopID);
            if (!CollectionUtils.isEmpty(records))
            {
                var count = records.stream().count();
                if(cardRule.getSingleShopNumberLimit() > 0 && count >= cardRule.getSingleShopNumberLimit()){
                    return BizResultUtil.fail(0, "该店抵扣次数已达到最大抵扣上限");
                }
                var amount = records.stream().mapToDouble(o -> o.getDeductionAmount()).sum();//入表 已抵扣金额
                if(cardRule.getSingleShopCreditLimit() > 0){
                    if(amount >= cardRule.getSingleShopCreditLimit()){
                        return BizResultUtil.fail(0, "该店抵扣金额已达到最大抵扣上限");
                    }
                    if(deductionAmount != null){
                        if(amount + deductionAmount > cardRule.getSingleShopCreditLimit()){
                            return BizResultUtil.fail(-1, String.format("该店今日剩余额度[%.2f元],本次抵扣超出额度抵扣失败", cardRule.getSingleShopCreditLimit() - amount));
                        }else{
                            var shopAmount = cardRule.getSingleShopCreditLimit() - amount;
                            dAmount = Math.min(dAmount, shopAmount);
                        }
                    }
                }
            }else{
                if(deductionAmount != null && cardRule.getSingleShopCreditLimit() > 0){
                    if(deductionAmount > cardRule.getSingleShopCreditLimit()){
                        return BizResultUtil.fail(-1, String.format("该店今日剩余额度[%.2f元],本次抵扣超出额度抵扣失败", cardRule.getSingleShopCreditLimit()));
                    }else{
                        var shopAmount = cardRule.getSingleShopCreditLimit();
                        dAmount = Math.min(dAmount, shopAmount);
                    }
                }
            }
        }
        //endregion
        return BizResultUtil.success(dAmount);
    }



    /**
     * 充值购卡订单-处理中状态 定时任务
     * @return
     */


    //region 定时任务
    public Boolean monthDeductionRecordJob() {
        CompletableFuture.runAsync(() -> {

            var now = LocalDateTime.now().minusMonths(1);//上个月
            var startTime = LocalDateTime.of(now.getYear(),now.getMonth(),1,0,0,0);//上月1号
            var endTime = startTime.plusMonths(1);//上月底
            //抵扣成功的记录
            var recordList = recordRepository.query(Criteria.where("Status").is(1).and("CreateTime").gte(startTime).lt(endTime));

            if(!CollectionUtils.isEmpty(recordList)){

                // 使用Java Stream API进行分组和统计
                Map<Long, String> mallList = recordList.stream()
                        .collect(Collectors.groupingBy(
                                XHPointDeductionRecord::getMallid,
                                Collectors.collectingAndThen(Collectors.toList(), list -> {
                                    XHPointDeductionRecord model = list.get(0);
                                    // 查询商场名称
                                    var mallRequest = new GetMallInfoRequest();
                                    mallRequest.setMallid(model.getMallid());
                                    var mallInfo = mallClient.GetMallInfo(mallRequest);
                                    if(mallInfo == null || mallInfo.getData() == null){
                                        throw new BizException(0, "未查询到当前商场信息");
                                    }
                                    return mallInfo.getData().MallName;
                                })
                        ));

                // 使用Java Stream API进行分组和统计
                Map<Long, XHMonthPointDeductionRecord> shopStatistics = recordList.stream()
                        .collect(Collectors.groupingBy(
                                XHPointDeductionRecord::getShopID,
                                Collectors.collectingAndThen(Collectors.toList(), list -> {
                                    XHPointDeductionRecord model = list.get(0);
                                    XHMonthPointDeductionRecord monthRecord = XHMonthPointDeductionRecord.CreateEntity(XHMonthPointDeductionRecord.class);

                                    double totalAmount = list.stream()
                                            .map(record -> BigDecimal.valueOf(record.getAmount()))
                                            .reduce(BigDecimal.ZERO, BigDecimal::add)
                                            .setScale(2, RoundingMode.HALF_UP)
                                            .doubleValue();
                                    double totalUseBonus = list.stream()
                                            .map(record -> BigDecimal.valueOf(record.getUseBonus()))
                                            .reduce(BigDecimal.ZERO, BigDecimal::add)
                                            .setScale(2, RoundingMode.HALF_UP)
                                            .doubleValue();
                                    double totalDeductionAmount = list.stream()
                                            .map(record -> BigDecimal.valueOf(record.getDeductionAmount()))
                                            .reduce(BigDecimal.ZERO, BigDecimal::add)
                                            .setScale(2, RoundingMode.HALF_UP)
                                            .doubleValue();

//                                    double totalAmount = list.stream().mapToDouble(XHPointDeductionRecord::getAmount).sum();
//                                    double totalUseBonus = list.stream().mapToDouble(XHPointDeductionRecord::getUseBonus).sum();
//                                    double totalDeductionAmount = list.stream().mapToDouble(XHPointDeductionRecord::getDeductionAmount).sum();
                                    if(!CollectionUtils.isEmpty(mallList)){
                                        String mallName = mallList.getOrDefault(model.getMallid(), "");
                                        monthRecord.setMallName(mallName);
                                    }
                                    monthRecord.setGroupID(model.getGroupID());
                                    monthRecord.setMallID(model.getMallid());
                                    monthRecord.setYear(now.getYear());
                                    monthRecord.setMonth(now.getMonthValue());
                                    monthRecord.setShopID(model.getShopID());
                                    monthRecord.setShopName(model.getShopName());
                                    monthRecord.setAmount(totalAmount);
                                    monthRecord.setUseBonus(totalUseBonus);
                                    monthRecord.setDeductionAmount(totalDeductionAmount);
                                    monthRecord.setPayAmount(totalAmount - totalDeductionAmount);

                                    return monthRecord;
                                })
                        ));

                if(!CollectionUtils.isEmpty(shopStatistics)){
                    monthRecordRepository.upsertRecordList(new ArrayList<>(shopStatistics.values()));
                }

            }

        });

        return true;
    }

    //endregion
    //endregion


}
