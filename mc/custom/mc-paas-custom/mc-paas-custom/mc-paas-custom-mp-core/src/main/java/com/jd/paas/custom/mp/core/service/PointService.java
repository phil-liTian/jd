package com.jd.paas.custom.mp.core.service;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.common.utils.RedisUtils;
import com.jd.paas.custom.mp.contract.request.point.*;
import com.jd.paas.custom.mp.contract.request.xadyc.BaseMallIDRequest;
import com.jd.paas.custom.mp.contract.request.xadyc.IdRequest;
import com.jd.paas.custom.mp.contract.response.dto.point.*;
import com.jd.paas.custom.mp.core.client.mall.MallClient;
import com.jd.paas.custom.mp.core.client.user.ClientUser;
import com.jd.paas.custom.mp.core.client.user.dto.GetMemberCardConfigRequest;
import com.jd.paas.custom.mp.core.client.user.dto.MemberCardConfigModel;
import com.jd.paas.custom.mp.core.client.user.dto.ModifyVipBonusRevokeRequest;
import com.jd.paas.custom.mp.core.client.vip.VipClient;
import com.jd.paas.custom.mp.core.client.vip.dto.GetConfigByMallIDRequest;
import com.jd.paas.custom.mp.core.repository.mongo.AutoIncrementedRepository;
import com.jd.paas.custom.mp.core.repository.mongo.point.IntegralDeductionGlobalConfigRepository;
import com.jd.paas.custom.mp.core.repository.mongo.point.IntegralDeductionRecordRepository;
import com.jd.paas.custom.mp.core.repository.mongo.point.IntegralDeductionRuleRepository;
import com.jd.paas.custom.mp.core.repository.mongo.point.IntegralDeductionStatisticsRepository;
import com.jd.paas.custom.pojo.mongo.base.OperateLog;
import com.jd.paas.custom.pojo.mongo.point.*;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.Map;
import java.util.function.Function;
import java.util.stream.Collectors;


@Service
public class PointService {

//    @Autowired
//    private ScrollMessageConfigRepository scrollMessageConfigRepository;
    @Autowired
    private IntegralDeductionRuleRepository integralDeductionRuleRepository;
    @Autowired
    private IntegralDeductionRecordRepository integralDeductionRecordRepository;
    @Autowired
    private IntegralDeductionGlobalConfigRepository globalConfigRepository;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private VipClient vipClient;
    @Autowired
    private AutoIncrementedRepository autoIncrementedStringRepository;
    @Autowired
    private IntegralDeductionStatisticsRepository statisticsRepository;

    @Value("${upload.service.url}")
    private String uploadServiceUrl;
    @Autowired
    private MallClient mallServiceClient;
    @Autowired
    private RedisUtils redisUtils;
    @Value("${dynamicImagePath:}")
    private String dynamicImagePath;


    //region 组件配置 MP 接口

    /**
     * 获取组件配置
     *
     * @param request
     * @return
     */
//    public BizResult<ScrollMessageConfigDto> getScrollMessageConfig(BaseMallIDRequest request) {
//        var config = scrollMessageConfigRepository.getConfigByMallId(request.getMallID());
//        if (config == null) {
//            return new BizResult();
//        } else {
//            return new BizResult(ModelConverterUtil.toVo(config, ScrollMessageConfigDto.class));
//        }
//    }

    /**
     * 更新组件内容
     *
     * @param request
     * @return
     */
//    public BizResult updateScrollMessageConfig(UpdateScrollMessageConfigRequest request) {
//        ScrollMessageConfig config = ModelConverterUtil.toVo(request, ScrollMessageConfig.class);
//        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
//        var oldConfig = scrollMessageConfigRepository.getConfigByMallId(request.getMallID());
//        if (oldConfig == null) {
//            //新增
//            config.setMallid(request.getMallID());
//            config.setCreateTime(LocalDateTime.now());
//            config.setCreator(currentUser.getName());
//            config.setCreatorId(currentUser.getId());
//            config.setUpdateTime(LocalDateTime.now());
//            config.setUpdator(currentUser.getName());
//            config.setUpdatorId(currentUser.getId());
//            config = scrollMessageConfigRepository.saveEntity(config);
//            if (config.getId() <= 0) {
//                return new BizResult(0, "操作失败");
//            }
//        } else {
//            config.setId(oldConfig.getId());
//            config = scrollMessageConfigRepository.UpdateConfig(config);
//            if (config == null) {
//                return new BizResult(0, "操作失败");
//            }
//        }
//        return new BizResult();
//    }
    //endregion 组件配置


    //region 积分抵现 mp 接口

    /**
     * 获取配置列表
     *
     * @param request
     * @return
     */
    public Pager<IntegralDeductionRuleDto> getIntegralDeductionRuleList(IntegralDeductionRuleRequest request) {
        System.out.println("=============="+request);
        Pager<IntegralDeductionRuleDto> pageInfo = integralDeductionRuleRepository.qryIntegralDeductionRulePage(request);
        for (IntegralDeductionRuleDto ruleConfig : pageInfo.getData()) {
            //检查抵扣规则的统计数据,及清零 当日统计数据
            if (ruleConfig.getLastOrderTime() != null && ruleConfig.getLastOrderTime().toLocalDate().isBefore(LocalDate.now()) && ruleConfig.getSingeTotalAmount() != 0 && ruleConfig.getSingeTotalCount() != 0) {
                //日期变更，最后订单日期，小于当前日期
                ruleConfig.setSingeTotalAmount(0);
                ruleConfig.setSingeTotalCount(0);
            }
        }
        return pageInfo;
    }

    /**
     * 获取积分抵现活动详情
     *
     * @param request
     * @return
     */
    public IntegralDeductionRuleDto getIntegralDeductionRuleDetail(IdRequest request) {
        //获取 商场会员卡级信息
        var result = new IntegralDeductionRuleDto();
        List<MemberCardConfigModel> cardList = new ArrayList<>();
        try {
            var cardData = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
            if (cardData.getCode() == 1) {
                cardList = cardData.getData();
            }
        } catch (Exception e) {
        }

        if (request.getId() > 0) {
            var rule = integralDeductionRuleRepository.getConfigById(request.getId(), request.getMallID());
            if (rule == null) {
                throw new BizException(0, "此活动信息不存在！");
            }
            result = ModelConverterUtil.toVo(rule, IntegralDeductionRuleDto.class);
            //处理 卡级
            if (!CollectionUtils.isEmpty(cardList)) {
                if (CollectionUtils.isEmpty(result.getCardRules())) {
                    List<IntegralDeductionCardRuleDto> rules = cardList.stream().map(item -> {
                        IntegralDeductionCardRuleDto cardRuleDto = new IntegralDeductionCardRuleDto();
                        cardRuleDto.setCardID(item.getId());
                        cardRuleDto.setCardLevel(item.getCardLevel());
                        cardRuleDto.setCardTitle(item.getTitle());
                        return cardRuleDto;
                    }).collect(Collectors.toList());
                    result.setCardRules(rules);
                } else {
                    result.setCardRules(new ArrayList<>());
                    for (MemberCardConfigModel cardModel : cardList) {
                        var cardRule = rule.getCardRules().stream().filter(x -> x.getCardLevel().equals(cardModel.getCardLevel())).findFirst().orElse(null);
                        if (cardRule != null) {
                            IntegralDeductionCardRuleDto cardRuleDto = ModelConverterUtil.toVo(cardRule, IntegralDeductionCardRuleDto.class);
                            cardRuleDto.setCardTitle(cardModel.getTitle());
                            result.getCardRules().add(cardRuleDto);

                        } else {
                            IntegralDeductionCardRuleDto cardRuleDto = new IntegralDeductionCardRuleDto();
                            cardRuleDto.setCardID(cardModel.getId());
                            cardRuleDto.setCardLevel(cardModel.getCardLevel());
                            cardRuleDto.setCardTitle(cardModel.getTitle());
                            result.getCardRules().add(cardRuleDto);
                        }
                    }
                }

                //查询商场是否付费会员配置
//                GetConfigByMallIDRequest vipRequest = new GetConfigByMallIDRequest();
//                vipRequest.MallID = request.getMallID();
//                var vipConfig = vipClient.getConfigByMallID(vipRequest);
//                if(vipConfig != null && vipConfig.getCode() == 1 && vipConfig.getData() != null){
//
//                    IntegralDeductionCardRuleDto limit = new IntegralDeductionCardRuleDto();
//                    if(result.getVipCardRule() != null){
//                        limit = result.getVipCardRule();
//                    }
//                    limit.setCardID(-1);
//                    limit.setCardTitle("付费会员");
//                    limit.setCardLevel(-1);
//
//                    if(vipConfig.getData().IsGranted){
//                        result.setPayingMember(true);
//                        result.getCardRules().add(limit);
//                    }else{
//                        result.setPayingMember(false);
//                    }
//                }

            }
            return result;

        }
        //新活动
        if (!CollectionUtils.isEmpty(cardList)) {
            List<IntegralDeductionCardRuleDto> rules = cardList.stream().map(item -> {
                IntegralDeductionCardRuleDto cardRuleDto = new IntegralDeductionCardRuleDto();
                cardRuleDto.setCardID(item.getId());
                cardRuleDto.setCardLevel(item.getCardLevel());
                cardRuleDto.setCardTitle(item.getTitle());
                return cardRuleDto;
            }).collect(Collectors.toList());
            rules = rules.stream().sorted((x, y) -> y.getCardLevel() - x.getCardLevel()).collect(Collectors.toList());
            result.setCardRules(rules);

            //查询商场是否付费会员配置
//            GetConfigByMallIDRequest vipRequest = new GetConfigByMallIDRequest();
//            vipRequest.MallID = request.getMallID();
//            var vipConfig = vipClient.getConfigByMallID(vipRequest);
//            if(vipConfig != null && vipConfig.getCode() == 1 && vipConfig.getData() != null){
//
//                IntegralDeductionCardRuleDto limit = new IntegralDeductionCardRuleDto();
//                if(result.getVipCardRule() != null){
//                    limit = result.getVipCardRule();
//                }
//                limit.setCardID(-1);
//                limit.setCardTitle("付费会员");
//                limit.setCardLevel(-1);
//
//                if(vipConfig.getData().IsGranted){
//                    result.setPayingMember(true);
//                    result.getCardRules().add(limit);
//                }else{
//                    result.setPayingMember(false);
//                }
//            }

        }
        return result;
    }

    /**
     * 修改活动状态
     *
     * @param request
     * @return
     */
    public UpdateIntegralDeductionRuleResponse updateIntegralDeductionRuleStatus(UpdateStatusRequest request) {
        IntegralDeductionRule entity = IntegralDeductionRule.CreateEntity(IntegralDeductionRule.class);
        if (request.getStatus() == 0 || request.getStatus() == 1 || request.getStatus() == -1) {
            entity.setStatus(request.getStatus());//上、下架
            if (request.getStatus() == -1) {
                //删除
                entity.setDel(true);
            }
            entity.setId(request.getId());
            IntegralDeductionRule dbEntity = integralDeductionRuleRepository.queryById(request.getId());
            if (dbEntity == null) {
                throw new BizException(0, "此活动信息不存在！");
            }
            if (request.getStatus() == 1) {
                //上架操作，需要验证是否有商户冲突 //检查商户规则是否冲突
                var shopIds = dbEntity.getShops().stream().map(IntegralDeductionShop::getShopId).collect(Collectors.toList());
                if (!CollectionUtils.isEmpty(shopIds)) {
                    SaveIntegralDeductionRuleRequest ruleRequest = new SaveIntegralDeductionRuleRequest();
                    ruleRequest.setMallID(dbEntity.getMallID());
                    ruleRequest.setId(dbEntity.getId());
                    ruleRequest.setActivityBegin(dbEntity.getActivityBegin());
                    ruleRequest.setActivityEnd(dbEntity.getActivityEnd());
                    //查询同一时间内上架的有效规则
                    var ruleList = integralDeductionRuleRepository.checkRuleShop(ruleRequest);

                    if (!CollectionUtils.isEmpty(ruleList)) {
                        for (IntegralDeductionRule item : ruleList) {
                            List<String> cardTitleList = new ArrayList<>();
                            List<String> shopNameList = new ArrayList<>();
                            List<String> errorMessageList = new ArrayList<>();

                            if (!CollectionUtils.isEmpty(item.getShops())) {
                                for (IntegralDeductionCardRule cardRule : item.getCardRules()) {
                                    if (cardRule.isHasSelect()) {
                                        var card = dbEntity.getCardRules().stream().filter(x -> x.getCardID() == cardRule.getCardID() && x.isHasSelect()).findFirst().orElse(null);
                                        if (card != null) {
                                            cardTitleList.add(card.getCardTitle());
                                        }
                                    }
                                }
                                for (IntegralDeductionShop shopItem : item.getShops()) {
                                    var shop = shopIds.stream().filter(x -> x.equals(shopItem.getShopId())).findFirst().orElse(null);
                                    if (shop != null) {
                                        shopNameList.add(shopItem.getShopName());
                                    }
                                }
                                //同一卡级规则，有相同商户
                                if (!CollectionUtils.isEmpty(shopNameList) && !CollectionUtils.isEmpty(cardTitleList)) {
                                    String errorMsg = String.format("ID【%d】,名称【%s】", item.getId(), item.getActivityName());
                                    errorMessageList.add(errorMsg);
                                }
                            }

                            if (!CollectionUtils.isEmpty(errorMessageList)) {
                                var result = new UpdateIntegralDeductionRuleResponse();
                                result.setSuccess(false);
                                result.setMessage(StringUtils.join(errorMessageList));
                                result.setCardTitles(StringUtils.join(cardTitleList));
                                result.setShopNames(StringUtils.join(shopNameList));
                                return result;
                            }

                        }

                    }
                }
            }
            ServiceUtil.defaultVal(entity);
            if (integralDeductionRuleRepository.updateById(entity)) {
                var result = new UpdateIntegralDeductionRuleResponse();
                result.setSuccess(true);
                return result;
            }
            throw new BizException(0, "操作失败！");
        }
        throw new BizException(0, "此操作不存在！");
    }

    /**
     * 新增，编辑积分抵现规则
     *
     * @param request
     * @return
     */
    public UpdateIntegralDeductionRuleResponse updateIntegralDeductionRule(SaveIntegralDeductionRuleRequest request) {
        //检查商户规则是否冲突
        if (CollectionUtils.isEmpty(request.getShops())) {
            throw new BizException(0, "规则适用商户不能为空");
        }
        try {
            var shopIds = request.getShops().stream().map(IntegralDeductionShopDto::getShopId).collect(Collectors.toList());
            if (!CollectionUtils.isEmpty(shopIds)) {
                var ruleList = integralDeductionRuleRepository.checkRuleShop(request);
                List<String> cardTitleList = new ArrayList<>();
                List<String> shopNameList = new ArrayList<>();
                List<String> errorMessageList = new ArrayList<>();
                if (!CollectionUtils.isEmpty(ruleList)) {
                    for (IntegralDeductionRule item : ruleList) {
                        if (!CollectionUtils.isEmpty(item.getShops())) {
                            for (IntegralDeductionCardRule cardRule : item.getCardRules()) {
                                var card = request.getCardRules().stream().filter(x -> x.getCardID() == cardRule.getCardID() && x.isHasSelect()).findFirst().orElse(null);
                                if (card != null) {
                                    cardTitleList.add(card.getCardTitle());
                                }
                            }
                            for (IntegralDeductionShop shopItem : item.getShops()) {
                                var shop = shopIds.stream().filter(x -> x.equals(shopItem.getShopId())).findFirst().orElse(null);
                                if (shop != null) {
                                    shopNameList.add(shopItem.getShopName());
                                }
                            }
                            if (!CollectionUtils.isEmpty(shopNameList)) {
                                String errorMsg = String.format("编号【%d】,名称【%s】", item.getId(), item.getActivityName());
                                errorMessageList.add(errorMsg);
                            }

                        }
                    }
                    if (!CollectionUtils.isEmpty(errorMessageList)) {
                        var result = new UpdateIntegralDeductionRuleResponse();
                        result.setSuccess(false);
                        result.setMessage(StringUtils.join(errorMessageList));
                        result.setCardTitles(StringUtils.join(cardTitleList));
                        result.setShopNames(StringUtils.join(shopNameList));
                        return result;
                    }
                }
            }

            //没有 重复shopId
            IntegralDeductionRule entity = IntegralDeductionRule.CreateEntity(IntegralDeductionRule.class);
            BeanUtils.copyProperties(request, entity);
            entity.setMallID(request.getMallID());
            entity.setCardRules(new ArrayList<>());
            if (!CollectionUtils.isEmpty(request.getCardRules())) {
                // 更新年度抵扣限额
                entity.setCardRules(request.getCardRules().stream()
                        .filter(dto -> dto.getCardID() != -1 && dto.getCardLevel() != -1) // 先过滤无效数据
                        .map(dto -> {
                            var limit = ModelConverterUtil.toVo(dto, IntegralDeductionCardRule.class);
                            return limit;
                        })
                        .collect(Collectors.toList()));
//                entity.setCardRules(ModelConverterUtil.toVos(request.getCardRules(), IntegralDeductionCardRule.class));
            }
            // 更新付费会员配置
            entity.setPayingMember(request.isPayingMember());
            var vipConfig = request.getCardRules().stream().filter(dto -> dto.getCardID() == -1 && dto.getCardLevel() == -1).findFirst().orElse(null);
            if(vipConfig != null){
                entity.setVipCardRule(ModelConverterUtil.toVo(vipConfig, IntegralDeductionCardRule.class));
            }

            entity.setShops(new ArrayList<>());
            if (!CollectionUtils.isEmpty(request.getShops())) {
                entity.setShops(ModelConverterUtil.toVos(request.getShops(), IntegralDeductionShop.class));
            }
            ServiceUtil.defaultVal(entity);

            if (request.getId() > 0) {
                IntegralDeductionRule dbEntity = integralDeductionRuleRepository.queryById(request.getId());
                if (dbEntity == null) {
                    throw new BizException(0, "未找到当前活动信息");

                }
                //统计值不更新
                entity.setOrderTotalAmount(dbEntity.getOrderTotalAmount());
                entity.setOrderTotalCount(dbEntity.getOrderTotalCount());
                entity.setSingeTotalAmount(dbEntity.getSingeTotalAmount());
                entity.setSingeTotalCount(dbEntity.getSingeTotalCount());
            }

            var nEntity = integralDeductionRuleRepository.saveEntity(entity);
            //修改操作
            if (nEntity == null) {
                throw new BizException(0, "操作失败，请稍后重试！");
            }

            var result = new UpdateIntegralDeductionRuleResponse();
            result.setSuccess(true);
            return result;
        } catch (Exception ex) {
            throw new BizException(0, ex.getMessage());
        }
    }


    /**
     * 获取积分抵现记录列表
     *
     * @param request
     * @return
     */
    public Pager<IntegralDeductionRecordDto> getIntegralDeductionRecordList(IntegralDeductionRecordRequest request) {
        Pager<IntegralDeductionRecordDto> pageInfo = integralDeductionRecordRepository.qryIntegralDeductionRecordPage(request);
        if (pageInfo != null && pageInfo.getData() != null) {
            for (IntegralDeductionRecordDto recordDto : pageInfo.getData()) {
                if (!CollectionUtils.isEmpty(recordDto.getImageList())) {
                    List<String> imgStrs = new ArrayList<>();
                    for (String imgPath : recordDto.getImageList()) {
                        imgStrs.add(formatImgUrl(imgPath));
                    }
                    recordDto.setImageListStr(imgStrs);
                }
            }
        }
        return pageInfo;
    }

    /**
     * 查询抵扣记录操作日志
     *
     * @param request
     * @return
     */
    public List<OperateLogDto> getIntegralDeductionRecordLogs(IdRequest request) {
        IntegralDeductionRecord record = integralDeductionRecordRepository.queryById(request.getId());
        if (record == null) {
            throw new BizException(0, "订单不存在");
        }
        return ModelConverterUtil.toVos(record.getLogs(), OperateLogDto.class);
    }


    /**
     * 管理员发起撤销操作回滚积分
     *
     * @param request
     * @return
     */
    public Boolean rollbackIntegralByAdmin(RollbackIntegralByAdminRequest request) {
        if (request.getRefundType() == null || request.getRefundAmount() == null || request.getRefundAmount() <= 0) {
            throw new BizException(0, "参数异常");
        }
        IntegralDeductionRecord record = integralDeductionRecordRepository.queryById(request.getId());
        if (record == null) {
            throw new BizException(0, "订单不存在");
        }
        if (record.getStatus() == 0 || record.getStatus() == 2) {
            throw new BizException(0, "订单不可撤销");
        }
        //计算撤销积分
        double rBonus = request.getRefundAmount().doubleValue() * record.getCashInRatio();
        request.setRefundBonus(rBonus);
        if (record.getUseBonus() < request.getRefundBonus().doubleValue()) {
            throw new BizException(0, "撤销使用积分大于已抵扣积分");
        }
        if (record.getUseBonus() == request.getRefundBonus()) {
            //剩余 已使用积分 等于 撤销积分，默认为整单退
            request.setRefundType(2);
        }

        integralDeductionRecordRepository.updateLogs(record.getId(),
                new OperateLog(ServiceUtil.currentUser().getId(), ServiceUtil.currentUser().getName(), LocalDateTime.now(), "管理员-撤销积分: " + request.getRefundBonus() + "; 撤销金额: " + request.getRefundAmount()));

        //region 回滚积分
        try {
            ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest = new ModifyVipBonusRevokeRequest();
            modifyVipBonusRevokeRequest.setMallID(request.getMallID());
            modifyVipBonusRevokeRequest.setUserID(record.getUserID());
            modifyVipBonusRevokeRequest.setBonusAction(1025);//1025, "积分抵现"
            modifyVipBonusRevokeRequest.setBonus(request.getRefundBonus());
            var rollRefID = record.getModifyBonusRefID() + "_Revoke_0";//记录进 record 表
            if (!CollectionUtils.isEmpty(record.getRollBackRefIDList())) {
                long refCount = record.getRollBackRefIDList().stream().count();
                rollRefID = record.getModifyBonusRefID() + "_Revoke_" + refCount;
            }
            modifyVipBonusRevokeRequest.setRollBackRefID(rollRefID);
            modifyVipBonusRevokeRequest.setRefID(record.getModifyBonusRefID());
            var revokeResult = clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
            if (revokeResult.getCode() == 1) {
                //积分回滚 成功，修改 各项累计金额
                integralDeductionRecordRepository.updateDeductionAmount(record.getId(), request.getRefundAmount(), request.getRefundBonus());
                integralDeductionRecordRepository.updateLogs(record.getId(),
                        new OperateLog(ServiceUtil.currentUser().getId(), ServiceUtil.currentUser().getName(), LocalDateTime.now(), "管理员撤销抵扣积分成功")
                        , request.getRefundType(), rollRefID);
            } else {
                //积分回滚失败，进日志
//                integralDeductionRecordRepository.updateLogs(record.getId(), new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
//                        StringUtils.join("uid:",record.getUserID(),";name:",record.getNickName(),";回滚积分失败;请求参数：".concat(JSONArray.toJSON(modifyVipBonusRevokeRequest).toString()).concat(";返回值:")
//                                .concat(JSONArray.toJSON(revokeResult).toString()).concat(";"))));
                throw new BizException(0, revokeResult.getMessage());
            }
        } catch (Exception ex) {
            //积分回滚失败，进日志
            integralDeductionRecordRepository.updateLogs(record.getId(), new OperateLog(ServiceUtil.currentUser().getId(), ServiceUtil.currentUser().getName(), LocalDateTime.now(), "管理员撤销抵扣积分失败:".concat(ex.getMessage())));

            throw new BizException(0, "撤销积分失败:".concat(ex.getMessage()));
        }
        //endregion

        //修改积分规则，统计值
        var rule = integralDeductionRuleRepository.getConfigById(record.getRuleID(), record.getMallID());
        if (rule == null) {
            integralDeductionRecordRepository.updateLogs(record.getId(), new OperateLog(ServiceUtil.currentUser().getId(), ServiceUtil.currentUser().getName(), LocalDateTime.now(), "抵现活动规则异常"));
            return true;
        }
        //判断是否是当日订单
        var now = LocalDateTime.now();
        var startTime = LocalDateTime.of(now.getYear(), now.getMonth(), now.getDayOfMonth(), 0, 0, 0);
        var endTime = startTime.plusDays(1).minusSeconds(1);
        boolean isToday = false;
        if (record.getCreateTime().isAfter(startTime) && record.getCreateTime().isBefore(endTime)) {
            //当日订单
            isToday = true;
        }
        //更新统计值
        integralDeductionRuleRepository.updateActivityRule(record.getRuleID(), request.getRefundAmount(), request.getRefundType(), isToday);

        //更新全局 统计值
        updateStatistics(request.getMallID(), record.getUserID(), record.getShopID(), request.getRefundAmount(), record.getCreateTime(), request.getRefundType());

        return true;
    }

    /**
     * 更新统计数据
     */
    private void updateStatistics(Long mallID, Long userID, Long shopID, Double deductionAmount, LocalDateTime recordCreateTime, Integer refundType) {
        int currentYear = recordCreateTime.getYear();
        int currentMonth = recordCreateTime.getMonthValue();

        // 1. 更新用户年度统计 - 退还
        //整单退- 退回笔数
        if (refundType != null && refundType == 2) {
            statisticsRepository.incrementUserYearlyStatistics(mallID, userID, currentYear);
        }

        // 2. 更新店铺月度统计 - 退还
        long amountInCents = (long)(deductionAmount * 100); // 转换为分
        statisticsRepository.incrementShopMonthlyStatistics(mallID, shopID, currentYear, currentMonth, amountInCents);
    }
    //endregion mp 接口


    /**
     * 格式化图片Url
     * @param value 图片地址
     */
    public String formatImgUrl(String value) {
        if(StringUtils.isEmpty(value)){
            return value;
        }
        if(value.indexOf("http") == 0 || value.indexOf("https") == 0){
            return value;
        }
        var $DynamicImagePath = dynamicImagePath;
        var _imgUrl = "";
        var arr = (value+"").toString().split("/");
        var folders = StringUtils.split(arr[arr.length - 1],'.');
        var _folder = folders[folders.length - 1];
        folders= Arrays.copyOf(folders, folders.length - 1);
        arr[arr.length - 1] = StringUtils.join(folders,"");

        for (var i = arr.length - 1; i >= 0; i--) {
            if (i >= arr.length - 4) {
                _imgUrl = arr[i] + _imgUrl;
            } else {
                _imgUrl = arr[i] + "/" + _imgUrl;
            }
        }
        _imgUrl=String.format("%s%s.%s", $DynamicImagePath ,_imgUrl, _folder);
        return _imgUrl;
    }
//    //region

    /**
     * 获取 商场卡级配置
     * @param request
     * @return
     */
    public BizResult<List<MemberCardReceiveModel>> getMemberCardConfig(BaseMallIDRequest request) {
        //region 获取用户信息
        var cardData = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
        if (cardData.getCode() != 1) {
            throw new BizException(cardData.getCode(), cardData.getMessage());
        }
        //endregion
        List<MemberCardReceiveModel> result = ModelConverterUtil.toVos(cardData.getData(), MemberCardReceiveModel.class);

        //查询商场是否付费会员配置
//        GetConfigByMallIDRequest vipRequest = new GetConfigByMallIDRequest();
//        vipRequest.MallID = request.getMallID();
//        var vipConfig = vipClient.getConfigByMallID(vipRequest);
//        if(vipConfig != null && vipConfig.getCode() == 1 && vipConfig.getData() != null){
//
//            MemberCardReceiveModel limit = new MemberCardReceiveModel();
//            limit.setId(-1L);
//            limit.setTitle("付费会员");
//            limit.setCardLevel(-1);
//            result.add(limit);
//        }

        return new BizResult<>(result);
    }
//    private String dynamicImagePath;
//
//    public String getDynamicImagePath() {
//        return this.dynamicImagePath;
//    }
//
//    @Value("${dynamicImagePath:}")
//    public void setDynamicImagePath(String dynamicImagePath) {
//        this.dynamicImagePath = dynamicImagePath;
//    }
//
//    /**
//     * 格式化图片Url
//     * @param value 图片地址
//     */
//    private String formatImgUrl(String value) {
//        if(StringUtils.isEmpty(value)){
//            return value;
//        }
//        if(value.indexOf("http") == 0 || value.indexOf("https") == 0){
//            return value;
//        }
//        var $DynamicImagePath = getDynamicImagePath();
//        var _imgUrl = "";
//        var arr = (value+"").toString().split("/");
//        var folders = StringUtils.split(arr[arr.length - 1],'.');
//        var _folder = folders[folders.length - 1];
//        folders= Arrays.copyOf(folders, folders.length - 1);
//        arr[arr.length - 1] = StringUtils.join(folders,"");
//
//        for (var i = arr.length - 1; i >= 0; i--) {
//            if (i >= arr.length - 4) {
//                _imgUrl = arr[i] + _imgUrl;
//            } else {
//                _imgUrl = arr[i] + "/" + _imgUrl;
//            }
//        }
//        _imgUrl=String.format("%s%s.%s", $DynamicImagePath ,_imgUrl, _folder);
//        return _imgUrl;
//    }
//    //endregion




    //region 全局配置

    public BizResult<IntegralDeductionGlobalConfigDto> getDeductionConfig(BaseMallIDRequest request) {

        var result = new IntegralDeductionGlobalConfigDto();

        //查询全局配置
        IntegralDeductionGlobalConfig config = globalConfigRepository.getConfig(request.getMallID());
        if(config != null){
            result = ModelConverterUtil.toVo(config, IntegralDeductionGlobalConfigDto.class);
        }

        //查询商场卡级配置
        List<MemberCardConfigModel> cardList = new ArrayList<>();
        try {
            var cardData = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
            if (cardData.getCode() == 1) {
                cardList = cardData.getData();
                if(!CollectionUtils.isEmpty(result.getYearlyDeductionLimits())){
                    Map<Long, IntegralDeductionGlobalConfigDto.IntegralDeductionCardLimitDto> existingLimits = result.getYearlyDeductionLimits().stream()
                            .collect(Collectors.toMap(IntegralDeductionGlobalConfigDto.IntegralDeductionCardLimitDto::getCardID, Function.identity()));

                    for (MemberCardConfigModel card : cardList) {
                        if (!existingLimits.containsKey(card.getId())) {
                            IntegralDeductionGlobalConfigDto.IntegralDeductionCardLimitDto newLimit = new IntegralDeductionGlobalConfigDto.IntegralDeductionCardLimitDto();
                            newLimit.setCardID(card.getId());
                            newLimit.setCardTitle(card.getTitle());
                            newLimit.setCardLevel(card.getCardLevel());
                            newLimit.setLimit(null);
                            result.getYearlyDeductionLimits().add(newLimit);
                        } else {
                            IntegralDeductionGlobalConfigDto.IntegralDeductionCardLimitDto existingLimit = existingLimits.get(card.getId());
                            existingLimit.setCardTitle(card.getTitle());
                        }
                    }
                } else {
                    result.setYearlyDeductionLimits(cardList.stream().map(card -> {
                        IntegralDeductionGlobalConfigDto.IntegralDeductionCardLimitDto limit = new IntegralDeductionGlobalConfigDto.IntegralDeductionCardLimitDto();
                        limit.setCardID(card.getId());
                        limit.setCardTitle(card.getTitle());
                        limit.setCardLevel(card.getCardLevel());
                        limit.setLimit(null);
                        return limit;
                    }).collect(Collectors.toList()));
                }
            }
        } catch (Exception e) {
            // 处理异常
        }

        //查询商场是否付费会员配置
//        GetConfigByMallIDRequest vipRequest = new GetConfigByMallIDRequest();
//        vipRequest.MallID = request.getMallID();
//        var vipConfig = vipClient.getConfigByMallID(vipRequest);
//        if(vipConfig != null && vipConfig.getCode() == 1 && vipConfig.getData() != null){
//
//            IntegralDeductionGlobalConfigDto.IntegralDeductionCardLimitDto limit = new IntegralDeductionGlobalConfigDto.IntegralDeductionCardLimitDto();
//            limit.setCardID(-1);
//            limit.setCardTitle("付费会员");
//            limit.setCardLevel(-1);
//
//            if(vipConfig.getData().IsGranted){
//                result.setPayingMember(true);
//                limit.setLimit(result.getVipLimit());
//                result.getYearlyDeductionLimits().add(limit);
//            }else{
//                result.setPayingMember(false);
//                result.setVipLimit(null);
//            }
//        }

        return BizResultUtil.success(result);
    }

    public BizResult<IntegralDeductionGlobalConfigDto> updateDeductionConfig(SaveDeductionConfigRequest request) {
        if (request == null || request.getMallID() == null) {
            return BizResultUtil.fail("无效的请求参数");
        }

        IntegralDeductionGlobalConfig entity = IntegralDeductionGlobalConfig.CreateEntity(IntegralDeductionGlobalConfig.class);

        IntegralDeductionGlobalConfig config = globalConfigRepository.getConfig(request.getMallID());
        if (config != null) {
            BeanUtils.copyProperties(config, entity);
        }else{
            entity.setId(0);
            entity.setMallID(request.getMallID());
        }

        // 更新基本配置
        entity.setShopMonthlyLimits(ModelConverterUtil.toVos(request.getShopMonthlyLimits(), IntegralDeductionGlobalConfig.ShopMonthlyLimit.class));

        // 更新年度抵扣限额
        if (request.getYearlyDeductionLimits() != null) {
            entity.setYearlyDeductionLimits(request.getYearlyDeductionLimits().stream()
                    .filter(dto -> dto.getCardID() != -1 && dto.getCardLevel() != -1) // 先过滤无效数据
                    .map(dto -> {
                        IntegralDeductionGlobalConfig.IntegralDeductionCardLimit limit = new IntegralDeductionGlobalConfig.IntegralDeductionCardLimit();
                        limit.setCardID(dto.getCardID());
                        limit.setCardTitle(dto.getCardTitle());
                        limit.setCardLevel(dto.getCardLevel());
                        limit.setLimit(dto.getLimit());
                        return limit;
                    })
                    .collect(Collectors.toList()));
        }

        // 更新付费会员配置
        entity.setPayingMember(request.isPayingMember());
        entity.setVipLimit(request.getVipLimit());
        ServiceUtil.defaultVal(entity);

        // 保存配置
        config = globalConfigRepository.saveEntity(entity);

        // 转换为DTO并返回
        IntegralDeductionGlobalConfigDto resultDto = ModelConverterUtil.toVo(config, IntegralDeductionGlobalConfigDto.class);
        return BizResultUtil.success(resultDto);
    }

    //endregion
}
