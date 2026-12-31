package com.jd.paas.custom.service.core.service;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.Year;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.enums.ReduceFeeStatusEnum;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.paas.custom.common.utils.RedisUtils;
import com.jd.paas.custom.pojo.mongo.base.OperateLog;
import com.jd.paas.custom.pojo.mongo.point.IntegralDeductionCardRule;
import com.jd.paas.custom.pojo.mongo.point.IntegralDeductionGlobalConfig;
import com.jd.paas.custom.pojo.mongo.point.IntegralDeductionStatistics;
import com.jd.paas.custom.pojo.mongo.point.IntegralDeductionRecord;
import com.jd.paas.custom.pojo.mongo.point.IntegralDeductionRule;
import com.jd.paas.custom.service.contract.request.point.*;
import com.jd.paas.custom.service.contract.response.point.*;
import com.jd.paas.custom.service.core.client.mall.MallClient;
import com.jd.paas.custom.service.core.client.mall.dto.*;
import com.jd.paas.custom.service.core.client.open.OpenServiceClient;
import com.jd.paas.custom.service.core.client.open.dto.GetShopIDByThirdCodeParam;
import com.jd.paas.custom.service.core.client.user.ClientUser;
import com.jd.paas.custom.service.core.client.user.dto.BonusPostRequest;
import com.jd.paas.custom.service.core.client.user.dto.GetMallCardRequest;
import com.jd.paas.custom.service.core.client.user.dto.GetMallCardResponse;
import com.jd.paas.custom.service.core.client.user.dto.ModifyVipBonusRevokeRequest;
import com.jd.paas.custom.service.core.client.vip.VipClient;
import com.jd.paas.custom.service.core.client.vip.dto.GetInfoByUIDRequest;
import com.jd.paas.custom.service.core.repository.mongo.AutoIncrementedRepository;
import com.jd.paas.custom.service.core.repository.mongo.point.*;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.ArrayList;
import java.util.List;


@Service
public class PointService {
    @Autowired
    private RedisUtils redisUtils;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private MallClient mallClient;
    @Autowired
    private VipClient vipClient;
    @Autowired
    private OpenServiceClient openServiceClient;
    @Autowired
    private AutoIncrementedRepository autoIncrementedStringRepository;
    @Autowired
    private IntegralDeductionRecordRepository recordRepository;
    @Autowired
    private IntegralDeductionRuleRepository ruleRepository;
    @Autowired
    private IntegralDeductionGlobalConfigRepository globalConfigRepository;
    @Autowired
    private IntegralDeductionStatisticsRepository statisticsRepository;


    //region service api

    /**
     * 预计算接口
     */
    public BizResult<PointDeductionCheckResponse> pointDeductionCheck(PointDeductionCheckRequest request)
    {

        //校验商户
        var shopInfo = getShopIDAnyStatus(request.getMallID(), request.getMcShopID(), request.getCrmShopID(), request.getDevShopID(), request.getAppId());
        if(shopInfo == null){
            return BizResultUtil.fail(-2, "参数异常：未找到相关商家");
        }
        var shopID = shopInfo.ShopID;

        //获取会员信息
        var mallCardReq = new GetMallCardRequest();
        mallCardReq.setMallID(request.getMallID());
        if(request.getUserID() != null && request.getUserID() > 0){
            mallCardReq.setUserID(request.getUserID());
        }else{
            mallCardReq.setCardNO(request.getCardNo());
        }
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
        boolean isVipMember = false;

        //查询商场是否付费会员配置
//        GetInfoByUIDRequest vipRequest = new GetInfoByUIDRequest();
//        vipRequest.MallID = request.getMallID();
//        vipRequest.UserID = mallCardData.getUID();
//        var vipConfig = vipClient.getInfoByUID(vipRequest);
//        if(vipConfig != null && vipConfig.getCode() == 1 && vipConfig.getData() != null){
//            //生效中
//            if(vipConfig.getData().MemberPlusStatus == 2){
//                isVipMember = true;
//            }
//        }

        var rulesConfig = ruleRepository.getConfig(request.getMallID(), shopID, mallCardRes.getData().getCardLevel());
        //未查询到对应可用抵扣规则
        if(CollectionUtils.isEmpty(rulesConfig)){
            return BizResultUtil.fail(0, "很抱歉，今日抵现活动已结束。");
        }

        IntegralDeductionRule ruleConfig = null;
        IntegralDeductionCardRule cardRuleConfig = null;

        for (IntegralDeductionRule rConfig : rulesConfig) {
            if(isVipMember){
                if(rConfig.isPayingMember() && rConfig.getVipCardRule() != null && rConfig.getVipCardRule().isHasSelect()){
                    ruleConfig = rConfig;
                    cardRuleConfig = rConfig.getVipCardRule();
                }
            }else{
                var cardRule = rConfig.getCardRules().stream().filter(x -> x.isHasSelect() && x.getCardLevel().equals(mallCardRes.getData().getCardLevel())).findFirst().orElse(null);
                if(cardRule != null){
                    ruleConfig = rConfig;
                    cardRuleConfig = cardRule;
                }
            }
        }

        if(ruleConfig == null || cardRuleConfig == null){
            return BizResultUtil.fail(0, "很抱歉，当前会员等级未满足抵现条件。");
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
            return BizResultUtil.fail(checkMallRule.getBizCode(), checkMallRule.getMsg());
        }

        //todo 检查 用户卡级权限
        //add 增加全局配置校验 用户卡级自然年次数限制、店铺自然月总额限制 20250717
        var checkMember = checkMemberCardLevel(ruleConfig, cardRuleConfig, mallCardRes.getData(), isVipMember, shopID, response.getUseBonusMin(), response.getDeductionAmountMin());
        if(checkMember.getBizCode() != 1){
            return BizResultUtil.fail(checkMember.getBizCode(), checkMember.getMsg());
        }
        Double dAmount = Math.min(checkMallRule.getData(), checkMember.getData());
        dAmount = Math.min(dAmount, Math.floor(response.getBonus() / cardRuleConfig.getCashInRatio()));

        //抵扣金额 向下取整
        response.setDeductionAmount(Math.floor(dAmount));
        //上述抵扣金额 所使用积分 ： 抵扣金额 * 积分抵现比例
        response.setUseBonus(Math.floor(dAmount) * cardRuleConfig.getCashInRatio());

        return BizResultUtil.success(response);
    }

    /**
     * 抵现扣除接口
     */
    public BizResult<PointDeductionUseResponse> pointDeductionUse(PointDeductionUseRequest request)
    {

        //校验商户
        var shopInfo = getShopIDAnyStatus(request.getMallID(), request.getMcShopID(), request.getCrmShopID(), request.getDevShopID(), request.getAppId());
        if(shopInfo == null){
            return BizResultUtil.fail(-2, "参数异常：未找到相关商家");
        }
        var shopID = shopInfo.ShopID;

        //获取会员信息
        var mallCardReq = new GetMallCardRequest();
        mallCardReq.setMallID(request.getMallID());
        if(request.getUserID() != null && request.getUserID() > 0){
            mallCardReq.setUserID(request.getUserID());
        }else{
            mallCardReq.setCardNO(request.getCardNo());
        }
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
        boolean isVipMember = false;

        //查询商场是否付费会员配置
//        GetInfoByUIDRequest vipRequest = new GetInfoByUIDRequest();
//        vipRequest.MallID = request.getMallID();
//        vipRequest.UserID = mallCardData.getUID();
//        var vipConfig = vipClient.getInfoByUID(vipRequest);
//        if(vipConfig != null && vipConfig.getCode() == 1 && vipConfig.getData() != null){
//            //生效中
//            if(vipConfig.getData().MemberPlusStatus == 2){
//                isVipMember = true;
//            }
//        }

        //todo 验证消费单号 + shopID + CardNo + MallID  //判重元素：订单号+店铺+会员+金额
//        Criteria recordWhere = Criteria.where(DBConst.MAll_ID).is(request.getMallID()).and("ShopID").is(shopID).and("CardNo").is(request.getCardNo())
//                .and("TradeSerialNo").is(request.getTradeSerialNo()).and("Amount").is(request.getAmount());
        Criteria recordWhere = Criteria.where(DBConst.MAll_ID).is(request.getMallID()).and("ShopID").is(shopID).and("TradeSerialNo").is(request.getTradeSerialNo());

        var dbRecord = recordRepository.get(new Query(recordWhere));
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


        var key = "Point_ConsumptionDeduction:" + request.getMallID() + "_" + request.getRuleID() + "_" + shopID + "_" + mallCardData.getCardNo();
        if (!redisUtils.getLock(key, 1, 2000L)) {
            return BizResultUtil.fail(0, "当前繁忙中，请稍后重试");
        }

        var rulesConfig = ruleRepository.getConfig(request.getMallID(), shopID, mallCardRes.getData().getCardLevel());
        //未查询到对应可用抵扣规则
        if(CollectionUtils.isEmpty(rulesConfig)){
            return BizResultUtil.fail(0, "很抱歉，今日抵现活动已结束。");
        }

        IntegralDeductionRule ruleConfig = null;
        IntegralDeductionCardRule cardRuleConfig = null;
        for (IntegralDeductionRule rConfig : rulesConfig) {
            if(isVipMember){
                if(rConfig.isPayingMember() && rConfig.getVipCardRule() != null && rConfig.getVipCardRule().isHasSelect()){
                    ruleConfig = rConfig;
                    cardRuleConfig = rConfig.getVipCardRule();
                }
            }else{
                var cardRule = rConfig.getCardRules().stream().filter(x -> x.isHasSelect() && x.getCardLevel().equals(mallCardRes.getData().getCardLevel())).findFirst().orElse(null);
                if(cardRule != null){
                    ruleConfig = rConfig;
                    cardRuleConfig = cardRule;
                }
            }
        }

        if(ruleConfig == null || cardRuleConfig == null){
            return BizResultUtil.fail(0, "很抱歉，当前会员等级未满足抵现条件。");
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
                return BizResultUtil.fail(checkMallRule.getBizCode(), checkMallRule.getMsg());
            }

            var useBonus = request.getDeductionAmount() * cardRuleConfig.getCashInRatio();
            var dAmount =  Math.floor(useBonus / cardRuleConfig.getCashInRatio());
            if(dAmount != request.getDeductionAmount()){
                return BizResultUtil.fail(0, "抵扣金额异常");
            }

            //todo 检查 用户卡级权限
            //add 增加全局配置校验 用户卡级自然年次数限制、店铺自然月总额限制 20250717
            var checkMember = checkMemberCardLevel(ruleConfig, cardRuleConfig, mallCardRes.getData(), isVipMember, shopID, useBonus, request.getDeductionAmount());
            if(checkMember.getBizCode() != 1){
                return BizResultUtil.fail(checkMember.getBizCode(), checkMember.getMsg());
            }

            response.setDeductionAmount(request.getDeductionAmount());
            response.setUseBonus(useBonus);

            //扣减库存
            var dbRule = ruleRepository.changeRuleStatisticsData(ruleConfig.getId(), request.getDeductionAmount(), 1);
            if(dbRule == null){
                return BizResultUtil.fail(0, "抵扣失败，活动已结束");
            }
            //region 扣减库存后校验 总金额 总次数

            //校验活动金额限制
            if(dbRule.getActivityTotalAmount() > 0 && dbRule.getActivityTotalAmount() < dbRule.getOrderTotalAmount()){
                //还原库存
                ruleRepository.changeRuleStatisticsData(ruleConfig.getId(), -request.getDeductionAmount(), -1);

                if(dbRule.getActivityTotalAmount() - dbRule.getOrderTotalAmount() <= 0){
                    return BizResultUtil.fail(0, "活动抵扣额度已用完,活动结束");
                }
                return BizResultUtil.fail(-1, String.format("活动剩余额度[%.2f元],本次抵扣超出额度抵扣失败", dbRule.getActivityTotalAmount()-dbRule.getOrderTotalAmount()));
            }

            //校验单日金额限制
            if(dbRule.isHasSingeTotalAmountLimit() && dbRule.getSingeTotalAmountLimit() > 0 && dbRule.getSingeTotalAmountLimit() < dbRule.getSingeTotalAmount()){
                //还原库存
                ruleRepository.changeRuleStatisticsData(ruleConfig.getId(), -request.getDeductionAmount(), -1);

                if(dbRule.getActivityTotalAmount() - dbRule.getOrderTotalAmount() <= 0){
                    return BizResultUtil.fail(0, "活动今日抵扣额度已用完,活动结束");
                }
                return BizResultUtil.fail(-1, String.format("活动今日剩余额度[%.2f元],本次抵扣超出额度抵扣失败", dbRule.getSingeTotalAmountLimit()-dbRule.getSingeTotalAmount()));
            }

            //校验活动笔数限制
            if(dbRule.getActivitiesTotalNumber() > 0 && dbRule.getActivitiesTotalNumber() < dbRule.getOrderTotalCount()){
                //还原库存
                ruleRepository.changeRuleStatisticsData(ruleConfig.getId(), -request.getDeductionAmount(), -1);
                return BizResultUtil.fail(0, "活动笔数已用完,活动结束");
            }
            //校验单日活动笔数
            if(dbRule.isHasSingeTotalNumberLimit() && dbRule.getSingeTotalNumberLimit() > 0 && dbRule.getSingeTotalNumberLimit() < dbRule.getSingeTotalCount()){
                //还原库存
                ruleRepository.changeRuleStatisticsData(ruleConfig.getId(), -request.getDeductionAmount(), -1);
                return BizResultUtil.fail(0, "活动今日笔数已用完,活动结束");
            }
            //endregion

            //region 创建抵扣单
            IntegralDeductionRecord order = new IntegralDeductionRecord();
            var orderNo = autoIncrementedStringRepository.getNextCode(""+request.getMallID(), IntegralDeductionRecord.class.getName(),
                    "OrderNo", "000000000");
            List<OperateLog> logList = new ArrayList<>();

            var log = new OperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(), "创建抵扣单");
            logList.add(log);
            order.setGroupID(ruleConfig.getGroupID());
            order.setMallID(request.getMallID());
            order.setOrderNo(orderNo);
            order.setTradeSerialNo(request.getTradeSerialNo());
            order.setShopID(shopID);
            order.setShopCode(shopInfo.ShopCode);
            order.setShopName(shopInfo.ShopName);
            order.setUserID(mallCardData.getUID());
            order.setNickName(mallCardData.getUserName());
            order.setMobile(mallCardData.getMobile());
            order.setCardNo(mallCardData.getCardNo());
            if(isVipMember){
                order.setMallCardTypeID(-1);
                order.setMallCardTitle("付费会员");
            }else{
                order.setMallCardTypeID(mallCardData.getCardTypeID());
                order.setMallCardTitle(mallCardData.getCardTitle());
            }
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
            order.setLogs(logList);
            recordRepository.save(order);
            //endregion

            //后续操作 更新订单
            var orderModel = recordRepository.getRecordByOrderNo(request.getMallID(), orderNo);
            if(orderModel == null){
                return BizResultUtil.fail(10001, "积分抵现下单失败");
            }
            //region 扣减积分
            ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
            String reduceFeeMsg = "";
            BonusPostRequest bonusPost = new BonusPostRequest();
            bonusPost.setBonus(-useBonus); // 扣减积分 传 负值
            bonusPost.setBonusAction(1025); // 1025, "积分抵现"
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
                var log2 = new OperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
                        StringUtils.join("uid:",mallCardData.getUID(),";name:",mallCardData.getUserName(),";积分扣减成功:",String.valueOf(useBonus)));
                logList.add(log2);
            }

//            //后续操作 更新订单
//            var orderModel = recordRepository.getRecordByOrderNo(request.getMallID(), orderNo);
//            if(orderModel == null){
//                var log3 = new OperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
//                        StringUtils.join("积分抵现下单失败","订单编号查询异常"));
//                logList.add(log3);
//
//                //还原库存
//                ruleRepository.changeRuleStatisticsData(ruleConfig.getId(), -request.getDeductionAmount(), -1);
//
//                if(reduceFeeStatus == ReduceFeeStatusEnum.Reduced){
//                    //返回积分
//                    ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest=new ModifyVipBonusRevokeRequest();
//                    modifyVipBonusRevokeRequest.setMallID(request.getMallID());
//                    modifyVipBonusRevokeRequest.setUserID(mallCardData.getUID());
//                    modifyVipBonusRevokeRequest.setBonusAction(2000);
//                    modifyVipBonusRevokeRequest.setBonus(useBonus); //已抵扣积分 回滚 传正
//                    var rollRefID = refID + "_Revoke_0";//记录进 record 表
//                    modifyVipBonusRevokeRequest.setRollBackRefID(rollRefID);
//                    modifyVipBonusRevokeRequest.setRefID(refID);
//                    var revokeResult = clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
//                    if(revokeResult.getCode()==1){
//                        //积分回滚 成功，修改 各项累计金额
//
//                        var log4 = new OperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
//                                StringUtils.join("返还积分成功"));
//                        logList.add(log4);
//
//                    }else{
//                        //积分回滚失败，进日志
//                        var log5 = new OperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
//                                StringUtils.join("回滚积分失败；请求参数：".concat(JSONArray.toJSON(modifyVipBonusRevokeRequest).toString()).concat(";返回值:")
//                                        .concat(JSONArray.toJSON(revokeResult).toString()).concat(";")));
//                        logList.add(log5);
//                    }
//                }
//                return BizResultUtil.fail(10001, "积分抵现下单失败");
//            }

            IntegralDeductionRecord dbOrder = new IntegralDeductionRecord();
            dbOrder.setId(orderModel.getId());
            dbOrder.setModifyBonusRefID(refID);

            if (reduceFeeStatus == ReduceFeeStatusEnum.Failed || reduceFeeStatus == ReduceFeeStatusEnum.Timeout) {
                //扣减积分异常
                var log6 = new OperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
                        StringUtils.join("uid:",mallCardData.getUID(),";name:",mallCardData.getUserName(),";积分扣减失败:",reduceFeeMsg));
                logList.add(log6);

                //还原库存
                ruleRepository.changeRuleStatisticsData(ruleConfig.getId(), -request.getDeductionAmount(), -1);

                dbOrder.setStatus(0);//失败
                dbOrder.setLogs(logList);
                recordRepository.updateRecordStatus(dbOrder);
                return BizResultUtil.fail(0, "积分抵现失败" + reduceFeeMsg);

            } else{
                dbOrder.setStatus(1);//成功
                dbOrder.setLogs(logList);
                recordRepository.updateRecordStatus(dbOrder);
                response.setDeductionNo(orderNo);
                response.setBonus(mallCardData.getBonus() - useBonus);
                
                // 更新统计数据
                updateStatistics(request.getMallID(), mallCardData.getUID(), shopID, request.getDeductionAmount());
            }
            //endregion

        }
        finally {
            redisUtils.releaseLock(key);
        }

        return BizResultUtil.success(response);

    }


    /**
     * 抵现查询接口
     */
    public BizResult<GetPointDeductionResponse> getPointDeduction(GetPointDeductionRequest request) {
        var response = new GetPointDeductionResponse();
        if(StringUtils.isEmpty(request.getTradeSerialNo())){
            return BizResultUtil.fail("参数异常");
        }

        Criteria recordWhere = Criteria.where(DBConst.MAll_ID).is(request.getMallID()).and("TradeSerialNo").is(request.getTradeSerialNo());
        var dbRecord = recordRepository.get(new Query(recordWhere));
        if(dbRecord != null){

            var result = new BizResult<GetPointDeductionResponse>();
            response.setCardTitle(dbRecord.getMallCardTitle());
            response.setCardNo(dbRecord.getCardNo());
            response.setTradeSerialNo(dbRecord.getTradeSerialNo());
            response.setRuleID(dbRecord.getRuleID());
            response.setRuleTitle(dbRecord.getRuleName());
            response.setDeductionNo(dbRecord.getOrderNo());
            response.setDeductionAmount(dbRecord.getDeductionAmount());
            response.setUseBonus(dbRecord.getUseBonus());

            result.setData(response);
            return result;
        }

        return BizResultUtil.fail("未查询到抵扣信息");
    }



    /**
     * 退回接口
     */
    public BizResult<PointDeductionReturnResponse> pointDeductionReturn(PointDeductionReturnRequest request)
    {

        //获取会员信息
        var mallCardReq = new GetMallCardRequest();
        mallCardReq.setMallID(request.getMallID());
        if(request.getUserID() != null && request.getUserID() > 0){
            mallCardReq.setUserID(request.getUserID());
        }else{
            mallCardReq.setCardNO(request.getCardNo());
        }
        mallCardReq.setiSRealBonus(true);
        var mallCardRes = clientUser.getMallCard(mallCardReq);
        if (mallCardRes == null || mallCardRes.getData() == null) {
            return BizResultUtil.fail(-1, "参数异常：未查询到相关会员信息");
        }
        if (mallCardRes.getCode() != 1 ) {
            return BizResultUtil.fail(mallCardRes.getCode(), mallCardRes.getMessage());
        }
        var mallCardData = mallCardRes.getData();

        Criteria returnWhere = Criteria.where(DBConst.MAll_ID).is(request.getMallID()).and("ReturnOrderNo").is(request.getReturnOrderNo());
        var returnRecord = recordRepository.get(new Query(returnWhere));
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


        Criteria recordWhere = Criteria.where(DBConst.MAll_ID).is(request.getMallID()).and("OrderNo").is(request.getDeductionNo())
                .and("TradeSerialNo").is(request.getTradeSerialNo()).and("CardNo").is(mallCardData.getCardNo());
        var record = recordRepository.get(new Query(recordWhere));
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

        var log = new OperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
                StringUtils.join("撤销抵扣积分: ", record.getUseBonus(),"; 撤销抵扣金额:",record.getDeductionAmount()));
        recordRepository.updateLogs(record.getId(), log);

        //region 回滚积分
        try {
            ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest=new ModifyVipBonusRevokeRequest();
            modifyVipBonusRevokeRequest.setMallID(request.getMallID());
            modifyVipBonusRevokeRequest.setUserID(record.getUserID());
            modifyVipBonusRevokeRequest.setBonusAction(1025); //1025, "积分抵现"
            modifyVipBonusRevokeRequest.setBonus(record.getUseBonus()); //已抵扣积分 回滚 传正

            if(StringUtils.isEmpty(record.getModifyBonusRefID())){
                record.setModifyBonusRefID(record.getMallID() + "_" + record.getRuleID() + "_" + mallCardData.getUID() + "_" + record.getOrderNo());
            }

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

                var log1 = new OperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
                        StringUtils.join("撤销抵扣积分成功"));
                recordRepository.updateLogs(record.getId(), log1, 2, rollRefID, request.getReturnOrderNo());

            }else{
                //积分回滚失败，进日志
                var log1 = new OperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
                        StringUtils.join("回滚积分失败；请求参数：".concat(rollRefID).concat(";返回信息:")
                                .concat(revokeResult.getMessage()).concat(";")));
                recordRepository.updateLogs(record.getId(), log1);

                return BizResultUtil.fail(0, revokeResult.getMessage());
            }
        }catch (Exception ex){
            //积分回滚失败，进日志
            var log1 = new OperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
                    StringUtils.join("撤销抵扣积分失败：", ex.getMessage()));
            recordRepository.updateLogs(record.getId(), log1);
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
        var rule = ruleRepository.getConfigById(record.getRuleID(), record.getMallID());
        if(rule == null){

            var log1 = new OperateLog(mallCardData.getUID(), mallCardData.getMobile(), LocalDateTime.now(),
                    StringUtils.join("抵现活动规则异常"));
            recordRepository.updateLogs(record.getId(), log1);

            return BizResultUtil.success(response);
        }
        response.setBonus(mallCardData.getBonus() + record.getUseBonus()); //归还后剩余可用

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
        ruleRepository.updateActivityRule(record.getRuleID(), record.getDeductionAmount(), 2, isToday);


        //更新全局 统计值[退款]
        updateReturnStatistics(request.getMallID(), record.getUserID(), record.getShopID(), record.getDeductionAmount(), record.getCreateTime());

        return BizResultUtil.success(response);
    }


    /**
     * 查询退回接口
     */
    public BizResult<GetPointDeductionReturnResponse> getPointDeductionReturn(GetPointDeductionReturnRequest request)
    {
        if(StringUtils.isEmpty(request.getTradeSerialNo()) && StringUtils.isEmpty(request.getDeductionNo())
            && StringUtils.isEmpty(request.getReturnOrderNo())){
            return BizResultUtil.fail("参数异常");
        }

        Criteria returnWhere = Criteria.where(DBConst.MAll_ID).is(request.getMallID());

        if(StringUtils.isNotEmpty(request.getReturnOrderNo())){
            returnWhere.and("ReturnOrderNo").is(request.getReturnOrderNo());
        }
        if(StringUtils.isNotEmpty(request.getDeductionNo())){
            returnWhere.and("OrderNo").is(request.getDeductionNo());
        }
        if(StringUtils.isNotEmpty(request.getTradeSerialNo())){
            returnWhere.and("TradeSerialNo").is(request.getTradeSerialNo());
        }

        var returnRecord = recordRepository.get(new Query(returnWhere));
        if (returnRecord != null) {
            var result = new BizResult<GetPointDeductionReturnResponse>();

            var response = new GetPointDeductionReturnResponse();
            response.setCardTitle(returnRecord.getMallCardTitle());
            response.setCardNo(returnRecord.getCardNo());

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
        return BizResultUtil.fail("抵扣订单不存在");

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
            shopRequest.ShopID = 0L;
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
    public BizResult<Double> checkActivityRule(IntegralDeductionRule ruleConfig, Double deductionAmountMinConfig, Long shopID, Double amount, Double deductionAmount)
    {
        //region 当前抵扣规则
        //检查抵扣规则的统计数据,及清零 当日统计数据
        if(ruleConfig.getLastOrderTime() != null && ruleConfig.getLastOrderTime().toLocalDate().isBefore(LocalDate.now())
                && ruleConfig.getSingeTotalAmount() != 0 && ruleConfig.getSingeTotalCount() != 0){
            //日期变更，最后订单日期，小于当前日期
            ruleRepository.updateRuleStatisticsData(ruleConfig.getId());
            ruleConfig.setSingeTotalAmount(0);
            ruleConfig.setSingeTotalCount(0);
        }
        var shopInfo = ruleConfig.getShops().stream().filter(x -> x.getShopId() == shopID).findFirst().orElse(null);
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
        double dAmount = Math.floor(amount * ruleConfig.getOrderDeductionRatio() / 100);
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
     * @param ruleConfig 规则配置
     * @param cardRule 卡级规则
     * @param mallCardInfoData 卡信息
     * @param isVipMember 是否付费会员
     * @param shopID 商户ID
     * @param useBonus 抵扣金额使用积分
     * @param deductionAmount 抵扣金额
     * @return 当前规则下 最大可抵扣金额
     */
    public BizResult<Double> checkMemberCardLevel(IntegralDeductionRule ruleConfig, IntegralDeductionCardRule cardRule, GetMallCardResponse mallCardInfoData, Boolean isVipMember, Long shopID, Double useBonus, Double deductionAmount )
    {
        // 1. 检查全局配置限制
        BizResult<Double> globalCheck = checkGlobalLimits(
            ruleConfig.getMallID(),
            mallCardInfoData.getCardLevel(),
            isVipMember,
            mallCardInfoData.getUID(),
            shopID,
            deductionAmount != null ? deductionAmount : Double.MAX_VALUE // 预计算时传入最大值以获取剩余可用额度
        );

        if (globalCheck.getBizCode() != 1) {
            return BizResultUtil.fail(globalCheck.getBizCode(), globalCheck.getMsg());
        }

        // 初始化最大可用金额为全局限制下的额度
        Double dAmount = Math.min(globalCheck.getData(), Double.MAX_VALUE);
        //region 卡级抵扣校验
        //校验积分
        if(useBonus != null && useBonus > mallCardInfoData.getBonus()){
            return BizResultUtil.fail(0, "当前会员可用积分不足");
        }

        //校验当前会员卡级是否符合
//        IntegralDeductionCardRule cardRule = ruleConfig.getCardRules().stream().filter(c -> c.getCardLevel().equals(mallCardInfoData.getCardLevel())).findFirst().orElse(null);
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
            //todo 额外处理 付费会员 抵扣记录
            var records = recordRepository.deductionAmountCount(ruleConfig.getMallID(), ruleConfig.getId(), isVipMember ? -1 : mallCardInfoData.getCardTypeID(), mallCardInfoData.getUID(), null);
            if (!CollectionUtils.isEmpty(records))
            {
                var count = records.stream().count();
                if(cardRule.getCashNumberLimit() > 0 && count >= cardRule.getCashNumberLimit()){
                    return BizResultUtil.fail(0, "抵扣次数已达到最大抵扣上限");
                }
                var amount = records.stream().mapToDouble(IntegralDeductionRecord::getDeductionAmount).sum();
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
            var records = recordRepository.deductionAmountCount(ruleConfig.getMallID(), ruleConfig.getId(),
                    isVipMember ? -1 : mallCardInfoData.getCardTypeID(), mallCardInfoData.getUID(), shopID);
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


    //endregion


    /**
     * 检查全局配置限制
     * @param mallID 商场ID
     * @param cardLevel 会员卡等级
     * @param isVipMember 当前会员是否为付费会员
     * @param userID 用户ID
     * @param shopID 店铺ID
     * @param deductionAmount 本次抵扣金额
     * @return 检查结果
     */
    private BizResult<Double> checkGlobalLimits(Long mallID, Integer cardLevel, Boolean isVipMember, Long userID, Long shopID, Double deductionAmount) {
        Double maxAllowedAmount = Double.MAX_VALUE;
        
        // 获取全局配置
        IntegralDeductionGlobalConfig config = globalConfigRepository.getConfig(mallID);
        if (config == null) {
            return BizResultUtil.success(maxAllowedAmount); // 无全局配置时不限制
        }

        // 1. 检查会员年度抵扣次数限制
        if(isVipMember && config.isPayingMember() && config.getVipLimit() != null && config.getVipLimit() > 0){

            // 获取用户当年统计数据
            int currentYear = Year.now().getValue();
            IntegralDeductionStatistics userStat = statisticsRepository.getUserYearlyStatistics(mallID, userID, currentYear);

            if (userStat != null && userStat.getDeductionTimes() >= config.getVipLimit()) {
                return BizResultUtil.fail(0, String.format("您的会员等级本年度可抵扣次数已达到上限%d次", config.getVipLimit()));
            }

        }else{
            if (!CollectionUtils.isEmpty(config.getYearlyDeductionLimits())) {
                IntegralDeductionGlobalConfig.IntegralDeductionCardLimit cardLimit = config.getYearlyDeductionLimits()
                        .stream()
                        .filter(limit -> limit.getCardLevel().equals(cardLevel))
                        .findFirst()
                        .orElse(null);

                if (cardLimit != null && cardLimit.getLimit() != null && cardLimit.getLimit() > 0) {
                    // 获取用户当年统计数据
                    int currentYear = Year.now().getValue();
                    IntegralDeductionStatistics userStat = statisticsRepository.getUserYearlyStatistics(mallID, userID, currentYear);

                    if (userStat != null && userStat.getDeductionTimes() >= cardLimit.getLimit()) {
                        return BizResultUtil.fail(0, String.format("您的会员等级本年度可抵扣次数已达到上限%d次", cardLimit.getLimit()));
                    }
                }
            }
        }


        // 2. 检查店铺月度抵扣金额限制
        if (!CollectionUtils.isEmpty(config.getShopMonthlyLimits())) {
            IntegralDeductionGlobalConfig.ShopMonthlyLimit shopLimit = config.getShopMonthlyLimits()
                    .stream()
                    .filter(limit -> limit.getShopId().equals(shopID))
                    .findFirst()
                    .orElse(null);

            if (shopLimit != null && shopLimit.getMaxMonthlyAmount() != null) {
                // 获取店铺当月统计数据
                LocalDate now = LocalDate.now();
                IntegralDeductionStatistics shopStat = statisticsRepository.getShopMonthlyStatistics(
                    mallID, shopID, now.getYear(), now.getMonthValue());
                
                BigDecimal currentAmount = BigDecimal.ZERO;
                if (shopStat != null) {
                    currentAmount = BigDecimal.valueOf(shopStat.getDeductionAmount()).divide(BigDecimal.valueOf(100)); // 转换为元
                }
                
                BigDecimal remainingAmount = shopLimit.getMaxMonthlyAmount().subtract(currentAmount);
                
                if (remainingAmount.compareTo(BigDecimal.ZERO) <= 0) {
                    return BizResultUtil.fail(0, String.format("该商户本月抵扣金额已达到上限%.2f元", shopLimit.getMaxMonthlyAmount()));
                }
                
                // 更新最大可用金额
                maxAllowedAmount = Math.min(maxAllowedAmount, remainingAmount.doubleValue());
                
                // 如果是实际抵扣（非预计算），检查具体金额
                if (deductionAmount != Double.MAX_VALUE && remainingAmount.compareTo(BigDecimal.valueOf(deductionAmount)) < 0) {
                    return BizResultUtil.fail(0, String.format("本次抵扣金额超过商户本月剩余可用额度%.2f元", remainingAmount.doubleValue()));
                }
            }
        }

        return BizResultUtil.success(maxAllowedAmount);
    }

    /**
     * 更新统计数据
     */
    private void updateStatistics(Long mallID, Long userID, Long shopID, Double deductionAmount) {
        LocalDate now = LocalDate.now();
        int currentYear = now.getYear();
        int currentMonth = now.getMonthValue();

        // 1. 更新用户年度统计
        statisticsRepository.incrementUserYearlyStatistics(mallID, userID, currentYear, 1);

        // 2. 更新店铺月度统计
        long amountInCents = (long)(deductionAmount * 100); // 转换为分
        statisticsRepository.incrementShopMonthlyStatistics(mallID, shopID, currentYear, currentMonth, amountInCents);
    }

    /**
     * 更新统计数据
     */
    private void updateReturnStatistics(Long mallID, Long userID, Long shopID, Double deductionAmount, LocalDateTime recordCreateTime) {
        int currentYear = recordCreateTime.getYear();
        int currentMonth = recordCreateTime.getMonthValue();

        // 1. 更新用户年度统计 - 退还
        //Service 整单退- 退回笔数
        statisticsRepository.incrementUserYearlyStatistics(mallID, userID, currentYear, -1);

        // 2. 更新店铺月度统计 - 退还
        long amountInCents = (long)(deductionAmount * 100); // 转换为分
        statisticsRepository.incrementShopMonthlyStatistics(mallID, shopID, currentYear, currentMonth, -amountInCents);
    }
}
