package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.*;
import com.jd.mallcoo.custom.mp.contract.dto.xinghe.point.*;
import com.jd.mallcoo.custom.mp.contract.request.xhj.*;
import com.jd.mallcoo.custom.mp.contract.request.xinghePoint.*;

import com.jd.mallcoo.custom.mp.contract.response.xhj.UpdateIntegralDeductionRuleResponse;
import com.jd.mallcoo.custom.mp.contract.response.xinghePoint.PointDeductionMallRuleDetail;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetShopListByIDsRequest;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.ModifyVipBonusRevokeRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.OrderConciseOperateLogRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xinghePoint.*;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfoV3;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease.HJLeaseOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.xhj.IntegralDeductionCardRule;
import com.jd.mallcoo.custom.pojo.mongo.custom.xhj.IntegralDeductionShop;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint.*;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.Period;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 */
@Service
public class XingHePointService extends ServiceBase {

    @Autowired
    private ClientUser clientUser;
    @Autowired
    private MallClient mallServiceClient;

    @Autowired
    private XHPointDeductionGroupRuleRepository groupRuleRepository;
    @Autowired
    private XHPointDeductionMallRuleRepository mallRuleRepository;
    @Autowired
    private XHPointDeductionRecordRepository recordRepository;
    @Autowired
    private XHMonthPointDeductionRecordRepository monthRecordRepository;
    @Autowired
    private OrderConciseOperateLogRepository operateLogRepository;

    /**
     * 获取集团积分抵现配置
     */
    public IntegralDeductionGroupRuleDto getIntegralDeductionGroupRule(BaseGroupIDRequest request) {
        //获取 商场会员卡级信息
        var result = new IntegralDeductionGroupRuleDto();
        var key = String.format("XingHe_CardLevelMappingConfig_%d", request.getGroupID());
        var cardLevelConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(
                key, 10000L));

        List<IntegralDeductionGroupCardRuleDto> cardList = new ArrayList<>();
        if (cardLevelConfig.getCode() == 1 && cardLevelConfig.getData() != null && StringUtils.isNotEmpty(cardLevelConfig.getData().getConfigValue())) {
            cardList = com.jd.mallcoo.framework.utils.JsonUtil.json2List(cardLevelConfig.getData().getConfigValue(), IntegralDeductionGroupCardRuleDto.class);
            if (cardList.isEmpty()) {
                throw new BizException(0, "集团全局配置异常！");
            }
        }
        if(CollectionUtils.isEmpty(cardList)){
            throw new BizException(0, "集团全局配置异常！");
        }

        var dbRule = groupRuleRepository.getConfigByGroupId(request.getGroupID());
        if(dbRule != null){
            result = ModelConverterUtil.toVo(dbRule, IntegralDeductionGroupRuleDto.class);
            //处理 卡级
            if(!CollectionUtils.isEmpty(cardList)){
                if(CollectionUtils.isEmpty(result.getGroupCardRules())){
                    List<IntegralDeductionGroupCardRuleDto> rules = cardList.stream().map(item -> {
                        IntegralDeductionGroupCardRuleDto cardRuleDto = new IntegralDeductionGroupCardRuleDto();
                        cardRuleDto.setCardLevel(item.getCardLevel());
                        cardRuleDto.setCardTitle(item.getCardTitle());
                        return cardRuleDto;
                    }).collect(Collectors.toList());
                    result.setGroupCardRules(rules);
                }else{
                    result.setGroupCardRules(new ArrayList<>());
                    //循环 处理 配置集团卡信息
                    for (IntegralDeductionGroupCardRuleDto cardModel : cardList) {
                        var cardRule = dbRule.getGroupCardRules().stream().filter(x -> x.getCardLevel().equals(cardModel.getCardLevel())).findFirst().orElse(null);
                        if(cardRule != null){
                            IntegralDeductionGroupCardRuleDto cardRuleDto = ModelConverterUtil.toVo(cardRule, IntegralDeductionGroupCardRuleDto.class);
                            cardRuleDto.setCardTitle(cardModel.getCardTitle());
                            result.getGroupCardRules().add(cardRuleDto);

                        }else{
                            IntegralDeductionGroupCardRuleDto cardRuleDto = new IntegralDeductionGroupCardRuleDto();
                            cardRuleDto.setCardLevel(cardModel.getCardLevel());
                            cardRuleDto.setCardTitle(cardModel.getCardTitle());
                            result.getGroupCardRules().add(cardRuleDto);
                        }
                    }
                }
                if(!CollectionUtils.isEmpty(result.getGroupCardRules())){
                    var rules = result.getGroupCardRules().stream().sorted((x,y) -> y.getCardLevel() - x.getCardLevel()).collect(Collectors.toList());
                    result.setGroupCardRules(rules);
                }
            }
            return result;
        }

        //新活动
        if(!CollectionUtils.isEmpty(cardList)){
            List<IntegralDeductionGroupCardRuleDto> rules = cardList.stream().map(item -> {
                IntegralDeductionGroupCardRuleDto cardRuleDto = new IntegralDeductionGroupCardRuleDto();
                cardRuleDto.setCardLevel(item.getCardLevel());
                cardRuleDto.setCardTitle(item.getCardTitle());
                return cardRuleDto;
            }).collect(Collectors.toList());
            rules = rules.stream().sorted((x,y) -> y.getCardLevel() - x.getCardLevel()).collect(Collectors.toList());
            result.setGroupCardRules(rules);
        }
        return result;
    }


    /**
     * 新增，编辑集团积分抵现规则
     */
    public Boolean updateIntegralDeductionGroupRule(SaveIntegralDeductionGroupRuleRequest request) {

        try
        {
            XHPointDeductionGroupRule entity = XHPointDeductionGroupRule.CreateEntity(XHPointDeductionGroupRule.class);
            BeanUtils.copyProperties(request, entity);
            entity.setGroupID(request.getGroupID());
            entity.setGroupCardRules(new ArrayList<>());
            if(!CollectionUtils.isEmpty(request.getGroupCardRules())){
                entity.setGroupCardRules(ModelConverterUtil.toVos(request.getGroupCardRules(), PointDeductionGroupCardRuleModel.class));
            }
            defaualVal(entity);

            Criteria ruleWhere = Criteria.where("GroupID").is(request.getGroupID());
            var dbEntity = groupRuleRepository.queryOne(ruleWhere);
            if(dbEntity != null){
                entity.setId(dbEntity.getId());
            }

            var nEntity  = groupRuleRepository.saveEntity(entity);
            //修改操作
            if (nEntity == null ) {
                throw new BizException(0, "操作失败，请稍后重试！");
            }
            //todo 同步所有 项目 配置
            Criteria mallRuleWhere = Criteria.where("GroupID").is(request.getGroupID());
            var mallRuleList = mallRuleRepository.query(mallRuleWhere);
            if(!CollectionUtils.isEmpty(mallRuleList)){
                List<Long> mallRuleIdList = mallRuleList.stream().map(XHPointDeductionMallRule::getId).collect(Collectors.toList());;
                mallRuleRepository.updateMallRuleByGroup(mallRuleIdList, nEntity.getGroupCardRules());
            }

            return true;
        }
        catch (Exception ex)
        {
            throw new BizException(0, ex.getMessage());
        }
    }


    /**
     * 获取配置列表
     */
    public Pager<IntegralDeductionRuleDto> getIntegralDeductionRuleList(IntegralDeductionRuleRequest request) {
        Pager<IntegralDeductionRuleDto> pageInfo = mallRuleRepository.qryIntegralDeductionRulePage(request);
        for (IntegralDeductionRuleDto ruleConfig : pageInfo.getData()) {
            //检查抵扣规则的统计数据,及清零 当日统计数据
            if(ruleConfig.getLastOrderTime() != null && ruleConfig.getLastOrderTime().toLocalDate().isBefore(LocalDate.now()) && ruleConfig.getSingeTotalAmount() != 0 && ruleConfig.getSingeTotalCount() != 0){
                //日期变更，最后订单日期，小于当前日期
                ruleConfig.setSingeTotalAmount(0);
                ruleConfig.setSingeTotalCount(0);
            }
        }
        return pageInfo;
    }


    /**
     * 获取积分抵现活动详情
     */
    public PointDeductionMallRuleDetail getIntegralDeductionMallRuleDetail(BaseIdRequest request) {
        //获取 商场会员卡级信息
        var result = new PointDeductionMallRuleDetail();

        //查询商场集团ID
        var mallInfo = mallServiceClient.GetMallInfo(new GetMallInfoRequest(){{
            setMallid(request.getMallID());
        }});
        if(mallInfo.getCode() != 1 || mallInfo.getData() == null){
            throw new BizException(mallInfo.getCode(), mallInfo.getMessage());
        }

        var groupRule = groupRuleRepository.getConfigByGroupId(mallInfo.getData().GroupID);
        if(groupRule == null || CollectionUtils.isEmpty(groupRule.getGroupCardRules())){
            throw new BizException(0, "集团配置不存在！");
        }

        if(request.getId() > 0){
            var rule = mallRuleRepository.getConfigById(request.getId(), request.getMallID());
            if(rule == null){
                throw new BizException(0, "此积分抵现活动信息不存在！");
            }
            result = ModelConverterUtil.toVo(rule, PointDeductionMallRuleDetail.class);
            //处理 卡级
            if(!CollectionUtils.isEmpty(groupRule.getGroupCardRules())){
                if(CollectionUtils.isEmpty(result.getCardRules())){
                    List<IntegralDeductionCardRuleDto> rules = groupRule.getGroupCardRules().stream().map(item -> {
                        IntegralDeductionCardRuleDto cardRuleDto = new IntegralDeductionCardRuleDto();
                        cardRuleDto.setCardLevel(item.getCardLevel());
                        cardRuleDto.setCardTitle(item.getCardTitle());
                        return cardRuleDto;
                    }).collect(Collectors.toList());
                    result.setCardRules(rules);
                }else{
                    result.setCardRules(new ArrayList<>());
                    for (PointDeductionGroupCardRuleModel cardModel : groupRule.getGroupCardRules()) {
                        var cardRule = rule.getCardRules().stream().filter(x -> x.getCardLevel().equals(cardModel.getCardLevel())).findFirst().orElse(null);
                        if(cardRule != null){
                            IntegralDeductionCardRuleDto cardRuleDto = ModelConverterUtil.toVo(cardRule, IntegralDeductionCardRuleDto.class);
                            cardRuleDto.setCardTitle(cardModel.getCardTitle());
                            cardRuleDto.setCashInRatio(cardModel.getCashInRatio());
                            result.getCardRules().add(cardRuleDto);

                        }else{
                            IntegralDeductionCardRuleDto cardRuleDto = new IntegralDeductionCardRuleDto();
                            cardRuleDto.setCardLevel(cardModel.getCardLevel());
                            cardRuleDto.setCardTitle(cardModel.getCardTitle());
                            cardRuleDto.setCashInRatio(cardModel.getCashInRatio());
                            result.getCardRules().add(cardRuleDto);
                        }
                    }
                }
                if(!CollectionUtils.isEmpty(result.getCardRules())){
                    var rules = result.getCardRules().stream().sorted((x,y) -> y.getCardLevel() - x.getCardLevel()).collect(Collectors.toList());
                    result.setCardRules(rules);
                }
            }
            result.setGroupMinOrderAmount(groupRule.getMinOrderAmount());
            result.setGroupOrderDeductionRatio(groupRule.getOrderDeductionRatio());
            return result;

        }
        //新活动
        if(!CollectionUtils.isEmpty(groupRule.getGroupCardRules())){
            List<IntegralDeductionCardRuleDto> rules = groupRule.getGroupCardRules().stream().map(item -> {
                IntegralDeductionCardRuleDto cardRuleDto = new IntegralDeductionCardRuleDto();
                cardRuleDto.setCardLevel(item.getCardLevel());
                cardRuleDto.setCardTitle(item.getCardTitle());
                cardRuleDto.setCashInRatio(item.getCashInRatio());
                return cardRuleDto;
            }).collect(Collectors.toList());
            rules = rules.stream().sorted((x,y) -> y.getCardLevel() - x.getCardLevel()).collect(Collectors.toList());
            result.setCardRules(rules);
        }
        result.setGroupMinOrderAmount(groupRule.getMinOrderAmount());
        result.setGroupOrderDeductionRatio(groupRule.getOrderDeductionRatio());
        return result;
    }


    /**
     * 修改活动状态
     */
    public UpdateIntegralDeductionRuleResponse updateIntegralDeductionMallRuleStatus(UpdateStatusRequest request) {

        XHPointDeductionMallRule entity = XHPointDeductionMallRule.CreateEntity(XHPointDeductionMallRule.class);

        if (request.getStatus() == 0 || request.getStatus() == 1 || request.getStatus() == -1) {
            entity.setStatus(request.getStatus());//上、下架
            if(request.getStatus() == -1){
                //删除
                entity.setIsDel(true);
            }
            entity.setId(request.getId());
            XHPointDeductionMallRule dbEntity = mallRuleRepository.queryById(request.getId());
            if (dbEntity == null) {
                throw new BizException(0, "此活动信息不存在！");
            }
            if(request.getStatus() == 1){
                //上架操作，需要验证是否有商户冲突 //检查商户规则是否冲突
                var shopIds = dbEntity.getShops().stream().map(ShopInfoV3::getId).collect(Collectors.toList());
                if(!CollectionUtils.isEmpty(shopIds)){
                    SavePointDeductionRuleRequest ruleRequest = new SavePointDeductionRuleRequest();
                    ruleRequest.setMallID(dbEntity.getMallid());
                    ruleRequest.setId(dbEntity.getId());
//                    ruleRequest.setActivityBegin(dbEntity.getActivityBegin());
//                    ruleRequest.setActivityEnd(dbEntity.getActivityEnd());
                    //查询同一时间内上架的有效规则
                    var ruleList = mallRuleRepository.checkRuleShop(ruleRequest);
                    List<String> shopMessageList = new ArrayList<>();
                    List<String> errorMessageList = new ArrayList<>();

                    if(!CollectionUtils.isEmpty(ruleList)){
                        for (XHPointDeductionMallRule item : ruleList) {
                            if(!CollectionUtils.isEmpty(item.getShops())){
                                List<String> shopNameList = new ArrayList<>();
                                for (ShopInfoV3 shopItem: item.getShops()) {
                                    var shop = shopIds.stream().filter(x -> x.equals(shopItem.getId())).findFirst().orElse(null);
                                    if(shop != null){
                                        shopNameList.add(shopItem.getName());
                                    }
                                }
                                if (!CollectionUtils.isEmpty(shopNameList))
                                {
                                    String errorMsg = String.format("抵现活动ID：【%d】,名称：【%s】", item.getId(), item.getActivityName());
                                    errorMessageList.add(errorMsg);
                                    shopMessageList.addAll(shopNameList);
                                }
                            }
                        }

                        if(!CollectionUtils.isEmpty(errorMessageList)){
                            var result = new UpdateIntegralDeductionRuleResponse();
                            result.setSuccess(false);
                            result.setMessage(StringUtils.join(errorMessageList));
                            result.setCardTitles("");
                            result.setShopNames(StringUtils.join(shopMessageList));
                            return result;
                        }

                    }
                }
            }
            defaualVal(entity);
            if (mallRuleRepository.updateById(entity)) {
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
     */
    public UpdateIntegralDeductionRuleResponse updateIntegralDeductionMallRule(SaveIntegralDeductionMallRuleRequest request) {
        //检查商户规则是否冲突
        if(CollectionUtils.isEmpty(request.getShops())){
            throw new BizException(0, "规则适用商户不能为空");
        }
        try
        {
            //查询商场集团ID
            var mallInfo = mallServiceClient.GetMallInfo(new GetMallInfoRequest(){{
                setMallid(request.getMallID());
            }});
            if(mallInfo.getCode() != 1 || mallInfo.getData() == null){
                throw new BizException(mallInfo.getCode(), mallInfo.getMessage());
            }

            var groupRule = groupRuleRepository.getConfigByGroupId(mallInfo.getData().GroupID);
            if(groupRule == null || CollectionUtils.isEmpty(groupRule.getGroupCardRules())){
                throw new BizException(0, "集团配置不存在！");
            }

            //todo 集团配置中积分抵现配置 替换 request
            if(!CollectionUtils.isEmpty(request.getCardRules())){
                for (var cardRule : request.getCardRules()) {
                    var groupCardRule = groupRule.getGroupCardRules().stream().filter(x -> x.getCardLevel().equals(cardRule.getCardLevel())).findFirst().orElse(null);
                    if(groupCardRule != null){
                        cardRule.setCardTitle(groupCardRule.getCardTitle());
                        cardRule.setCashInRatio(groupCardRule.getCashInRatio());
                    }
                }
            }

//            var shopIds = request.getShops().stream().map(ShopInfoV3Dto::getId).collect(Collectors.toList());
//            if(!CollectionUtils.isEmpty(shopIds)){
//                var ruleList = mallRuleRepository.checkRuleShop(request);
//                List<String> shopMessageList = new ArrayList<>();
//                List<String> errorMessageList = new ArrayList<>();
//                if(!CollectionUtils.isEmpty(ruleList)){
//                    for (XHPointDeductionMallRule item : ruleList) {
//                        if(!CollectionUtils.isEmpty(item.getShops())){
//                            List<String> shopNameList = new ArrayList<>();
//                            for (ShopInfoV3 shopItem: item.getShops()) {
//                                var shop = shopIds.stream().filter(x -> x.equals(shopItem.getId())).findFirst().orElse(null);
//                                if(shop != null){
//                                    shopNameList.add(shopItem.getName());
//                                }
//                            }
//                            if (!CollectionUtils.isEmpty(shopNameList))
//                            {
//                                String errorMsg = String.format("抵现活动ID：【%d】,名称：【%s】", item.getId(), item.getActivityName());
//                                errorMessageList.add(errorMsg);
//                                shopMessageList.addAll(shopNameList);
//                            }
//
//                        }
//                    }
//                    if(!CollectionUtils.isEmpty(errorMessageList)){
//                        var result = new UpdateIntegralDeductionRuleResponse();
//                        result.setSuccess(false);
//                        result.setMessage(StringUtils.join(errorMessageList));
//                        result.setCardTitles("");
//                        result.setShopNames(StringUtils.join(shopMessageList));
//                        return result;
//                    }
//                }
//            }

            //没有 重复shopId
            XHPointDeductionMallRule entity = XHPointDeductionMallRule.CreateEntity(XHPointDeductionMallRule.class);
            BeanUtils.copyProperties(request, entity);
            entity.setMallid(request.getMallID());
            entity.setGroupID(mallInfo.getData().GroupID);
            entity.setCardRules(new ArrayList<>());
            if(!CollectionUtils.isEmpty(request.getCardRules())){
                entity.setCardRules(ModelConverterUtil.toVos(request.getCardRules(), IntegralDeductionCardRule.class));
            }
            entity.setShops(new ArrayList<>());
            if(!CollectionUtils.isEmpty(request.getShops())){
                entity.setShops(ModelConverterUtil.toVos(request.getShops(), ShopInfoV3.class));
            }
            defaualVal(entity);

            if(request.getId() > 0){
                var dbEntity = mallRuleRepository.queryById(request.getId());
                if(dbEntity == null){
                    throw new BizException(0, "未找到当前活动信息");

                }
                //统计值不更新
//                entity.setOrderTotalAmount(dbEntity.getOrderTotalAmount());
//                entity.setOrderTotalCount(dbEntity.getOrderTotalCount());
//                entity.setSingeTotalAmount(dbEntity.getSingeTotalAmount());
//                entity.setSingeTotalCount(dbEntity.getSingeTotalCount());
                entity.delChange("OrderTotalAmount");
                entity.delChange("OrderTotalCount");
                entity.delChange("SingeTotalAmount");
                entity.delChange("SingeTotalCount");

            }

            //查 商户，存logo
            if(!CollectionUtils.isEmpty(entity.getShops())){
                var shopIDs = entity.getShops().stream().map(x -> x.getId()).collect(Collectors.toList());
                var shopRes = mallServiceClient.GetShopListByIDs(new GetShopListByIDsRequest(request.getMallID(), shopIDs));
                if(shopRes.getCode() == 1 && shopRes.getData() != null){
                    if (!CollectionUtils.isEmpty(shopRes.getData().ShopList)) {
                        entity.getShops().forEach(item -> {
                            var shop = shopRes.getData().ShopList.stream().filter(x -> x.ShopID == item.getId()).findFirst().orElse(null);
                            if (shop != null) {
                                item.setLogo(shop.Logo);
                                item.setPinYin(shop.PinYin);
                                item.setName(shop.Name);
                                item.setTypeID(shop.CommercialTypeID);
                                item.setTypeName(shop.CommercialTypeName);
                                if(shop.FloorID == 0 && StringUtils.isEmpty(shop.FloorName)){
                                    item.setFloorName(null);
                                    item.setFloorID(null);
                                    item.setDoorNo(null);
                                }else{
                                    item.setFloorID(shop.FloorID);
                                    item.setFloorName(shop.FloorName);
                                    item.setDoorNo(shop.DoorNo);
                                }

                            }
                        });
                    }
                }
            }

            var nEntity  = mallRuleRepository.saveEntity(entity);
            //修改操作
            if (nEntity == null ) {
                throw new BizException(0, "操作失败，请稍后重试！");
            }

            var result = new UpdateIntegralDeductionRuleResponse();
            result.setSuccess(true);
            return result;
        }
        catch (Exception ex)
        {
            throw new BizException(0, ex.getMessage());
        }
    }


    /**
     * 获取积分抵现记录列表
     */
    public Pager<PointDeductionRecordDto> getIntegralDeductionRecordList(PointDeductionRecordRequest request) {

        //校验购买时间
        if(request.getStartTime() == null || request.getEndTime() == null){
            throw new BizException(0, "仅支持查询最近一年的订单");
        }
        Period period = Period.between(request.getStartTime().toLocalDate(), request.getEndTime().toLocalDate());
        if(period.getYears() >= 1){
            throw new BizException(0, "仅支持查询最近一年内的订单");
        }

        Pager<PointDeductionRecordDto> pageInfo = recordRepository.qryIntegralDeductionRecordPage(request, false);

        if(pageInfo != null && !CollectionUtils.isEmpty(pageInfo.getData())){
            Map<Long, String> mallList = pageInfo.getData().stream()
                    .collect(Collectors.groupingBy(
                            PointDeductionRecordDto::getMallid,
                            Collectors.collectingAndThen(Collectors.toList(), list -> {
                                PointDeductionRecordDto model = list.get(0);
                                // 查询商场名称
                                var mallRequest = new GetMallInfoRequest();
                                mallRequest.setMallid(model.getMallid());
                                var mallInfo = mallServiceClient.GetMallInfo(mallRequest);
                                if (mallInfo == null || mallInfo.getData() == null) {
                                    throw new BizException(0, "未查询到当前商场信息");
                                }
                                return mallInfo.getData().MallName;
                            })
                    ));

            for (var recordInfo : pageInfo.getData()) {
                var mallName = mallList.getOrDefault(recordInfo.getMallid(), "");
                recordInfo.setMallName(mallName);
                recordInfo.setPayAmount(recordInfo.getAmount() - recordInfo.getDeductionAmount());
                recordInfo.setPayTypeStr("科传-pos");
            }
        }


        return pageInfo;
    }


    /**
     * 获取月度积分抵现记录列表
     */
    public Pager<MonthIntegralDeductionRecordDto> getMonthIntegralDeductionRecordList(MonthIntegralDeductionRecordRequest request) {
        Pager<MonthIntegralDeductionRecordDto> pageInfo = monthRecordRepository.qryMonthIntegralDeductionRecordPage(request, false);
        return pageInfo;
    }


    /**
     * 月度抵扣记录添加备注
     */
    public Boolean updateMonthRecordRemark(SaveMonthRecordRemarkRequest request) {
        //检查商户规则是否冲突
        if(StringUtils.isEmpty(request.getId()) || StringUtils.isEmpty(request.getRemark())){
            throw new BizException(0, "参数异常");
        }
        try
        {
            var record = monthRecordRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId()));
            if(record == null){
                throw new BizException(0, "记录不存在！");
            }

            XHMonthPointDeductionRecord dbRecord = record.CreateEntity();
            dbRecord.setRemark(request.getRemark());
            dbRecord.setUpdateTime(LocalDateTime.now());
            dbRecord.setUpdator(getCurrUser().getName());
            dbRecord.setUpdatorId(getCurrUser().getId());

            monthRecordRepository.updateRemark(dbRecord);

            return true;
        }
        catch (Exception ex)
        {
            throw new BizException(0, ex.getMessage());
        }
    }


    /**
     * 查询抵扣记录操作日志
     */
    public List<OperateLogDto> getIntegralDeductionRecordLogs(IdRequest request)
    {

        var orderByID = recordRepository.queryById(request.getId());
        if (orderByID == null) {
            throw new BizException(0, "订单不存在");
        }
        Criteria logWhere = Criteria.where(DBConsts.MAll_ID).is(orderByID.getMallid()).and("SourceTable").is(XHPointDeductionRecord.class.getName()).and("SourceNo").is(orderByID.getOrderNo());
        var logList = operateLogRepository.query(new Query(logWhere), q->q.with(Sort.by(Sort.Direction.ASC, DBConsts.ID)));
        return ModelConverterUtil.toVos(logList, OperateLogDto.class);

    }


    /**
     * 管理员发起撤销操作回滚积分
     */
    public Boolean rollbackIntegralByAdmin(RollbackIntegralByAdminRequest request){
        if(request.getRefundAmount() == null || request.getRefundAmount() <= 0){
            throw new BizException(0, "参数异常");
        }
        var record = recordRepository.queryById(request.getId());
        if (record == null) {
            throw new BizException(0, "订单不存在");
        }
        if(record.getStatus() == 0 || record.getStatus() == 2){
            throw new BizException(0, "订单不可撤销");
        }
        //计算撤销积分
        double rBonus = request.getRefundAmount().doubleValue() * record.getCashInRatio();
        request.setRefundBonus(rBonus);
        if(record.getUseBonus() < request.getRefundBonus().doubleValue()){
            throw new BizException(0, "撤销使用积分大于已抵扣积分");
        }
        if(record.getUseBonus() == request.getRefundBonus()){
            //剩余 已使用积分 等于 撤销积分，默认为整单退
            request.setRefundType(2);
        }

        var log1 = new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),"管理员-撤销积分: " + request.getRefundBonus() + "; 撤销金额: " + request.getRefundAmount());
        operateLogRepository.save(request.getMallID(), record.getOrderNo(), XHPointDeductionRecord.class.getName(), log1);

        recordRepository.updateLogs(record.getId(),log1);

        //region 回滚积分
        try {
            ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest=new ModifyVipBonusRevokeRequest();
            modifyVipBonusRevokeRequest.setMallID(request.getMallID());
            modifyVipBonusRevokeRequest.setUserID(record.getUserID());
            modifyVipBonusRevokeRequest.setBonusAction(2000);//定制
            modifyVipBonusRevokeRequest.setBonus(request.getRefundBonus());
            var rollRefID = record.getModifyBonusRefID() + "_Revoke_0";//记录进 record 表
            if(!CollectionUtils.isEmpty(record.getRollBackRefIDList())){
                long refCount = record.getRollBackRefIDList().stream().count();
                rollRefID = record.getModifyBonusRefID()+"_Revoke_" + refCount;
            }
            modifyVipBonusRevokeRequest.setRollBackRefID(rollRefID);
            modifyVipBonusRevokeRequest.setRefID(record.getModifyBonusRefID());
            var revokeResult=clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
            if(revokeResult.getCode()==1){
                //积分回滚 成功，修改 各项累计金额
                recordRepository.updateDeductionAmount(record.getId(), request.getRefundAmount(), request.getRefundBonus());

                var log2 = new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),"管理员撤销抵扣积分成功");
                operateLogRepository.save(request.getMallID(), record.getOrderNo(), XHPointDeductionRecord.class.getName(), log2);

                recordRepository.updateLogs(record.getId(), log2, request.getRefundType(), rollRefID);
            }else{
                throw new BizException(0, revokeResult.getMessage());
            }
        }catch (Exception ex){
            //积分回滚失败，进日志

            var log3 = new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),"管理员撤销抵扣积分失败:".concat(ex.getMessage()));
            operateLogRepository.save(request.getMallID(), record.getOrderNo(), XHPointDeductionRecord.class.getName(), log3);

            recordRepository.updateLogs(record.getId(), log3);
            throw new BizException(0, "撤销积分失败:".concat(ex.getMessage()));
        }
        //endregion

        //修改积分规则，统计值
        var rule = mallRuleRepository.getConfigById(record.getRuleID(), record.getMallid());
        if(rule == null){
            var log4 = new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),"抵现活动规则异常");
            operateLogRepository.save(request.getMallID(), record.getOrderNo(), XHPointDeductionRecord.class.getName(), log4);

            recordRepository.updateLogs(record.getId(), log4);
            return true;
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
        mallRuleRepository.updateActivityRule(record.getRuleID(), request.getRefundAmount(), request.getRefundType(), isToday);
        return true;
    }



    //region 手动处理

    /**
     * 月度报表全量处理
     */
    public Boolean monthRecordByAdmin(BaseGroupIDRequest request) {
        // 获取所有抵扣成功的记录
        var recordList = recordRepository.query(Criteria.where("Status").is(1));

        if (!CollectionUtils.isEmpty(recordList)) {
            // 使用Java Stream API进行分组和统计
            Map<Long, String> mallList = recordList.stream()
                    .collect(Collectors.groupingBy(
                            XHPointDeductionRecord::getMallid,
                            Collectors.collectingAndThen(Collectors.toList(), list -> {
                                XHPointDeductionRecord model = list.get(0);
                                // 查询商场名称
                                var mallRequest = new GetMallInfoRequest();
                                mallRequest.setMallid(model.getMallid());
                                var mallInfo = mallServiceClient.GetMallInfo(mallRequest);
                                if (mallInfo == null || mallInfo.getData() == null) {
                                    throw new BizException(0, "未查询到当前商场信息");
                                }
                                return mallInfo.getData().MallName;
                            })
                    ));

            // 使用Java Stream API进行分组和统计
            Map<String, XHMonthPointDeductionRecord> shopStatistics = recordList.stream()
                    .collect(Collectors.groupingBy(
                            record -> record.getShopID() + "-" + record.getCreateTime().getYear() + "-" + record.getCreateTime().getMonthValue(),
                            Collectors.collectingAndThen(Collectors.toList(), list -> {
                                XHPointDeductionRecord model = list.get(0);
                                XHMonthPointDeductionRecord monthRecord = new XHMonthPointDeductionRecord();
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

//                                double totalAmount = list.stream().mapToDouble(XHPointDeductionRecord::getAmount).sum();
//                                double totalUseBonus = list.stream().mapToDouble(XHPointDeductionRecord::getUseBonus).sum();
//                                double totalDeductionAmount = list.stream().mapToDouble(XHPointDeductionRecord::getDeductionAmount).sum();
                                if (!CollectionUtils.isEmpty(mallList)) {
                                    String mallName = mallList.getOrDefault(model.getMallid(), "");
                                    monthRecord.setMallName(mallName);
                                }
                                monthRecord.setGroupID(model.getGroupID());
                                monthRecord.setMallID(model.getMallid());
                                monthRecord.setYear(model.getCreateTime().getYear());
                                monthRecord.setMonth(model.getCreateTime().getMonthValue());
                                monthRecord.setShopID(model.getShopID());
                                monthRecord.setShopName(model.getShopName());
                                monthRecord.setAmount(totalAmount);
                                monthRecord.setUseBonus(totalUseBonus);
                                monthRecord.setDeductionAmount(totalDeductionAmount);
                                monthRecord.setPayAmount(totalAmount - totalDeductionAmount);

                                return monthRecord;
                            })
                    ));


            if (!CollectionUtils.isEmpty(shopStatistics)) {
                monthRecordRepository.upsertRecordList(new ArrayList<>(shopStatistics.values()));
            }
        }
        return true;
    }

    /**
     * 月度报表全量处理
     */
    public Boolean updateGroupIDByMallID(BaseIdRequest request) {
        // 获取所有抵扣成功的记录
        var recordList = recordRepository.query(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()));

        if (!CollectionUtils.isEmpty(recordList)) {
            recordRepository.batchUpdateGroupID(request.getMallID(), request.getId());
        }
        return true;
    }

    /**
     * 按月处理
     */
    public Boolean monthRecordByMonth(MonthRecordByMonthRequest request) {
        if(StringUtils.isEmpty(request.getYear()) || StringUtils.isEmpty(request.getMonth())){
            throw new BizException(0, "参数异常！");
        }
        // 获取指定商场、年、月的抵扣成功的记录
        var now = LocalDateTime.of(Integer.parseInt(request.getYear()), Integer.parseInt(request.getMonth()), 1, 0, 0, 0);
        var startTime = now;
        var endTime = now.plusMonths(1);
        var recordList = recordRepository.query(Criteria.where("Status").is(1).and(DBConsts.MAll_ID).is(request.getMallID()).and("CreateTime").gte(startTime).lt(endTime));

        if (!CollectionUtils.isEmpty(recordList)) {

            // 查询商场名称
            var mallRequest = new GetMallInfoRequest();
            mallRequest.setMallid(request.getMallID());
            var mallInfo = mallServiceClient.GetMallInfo(mallRequest);
            if (mallInfo == null || mallInfo.getData() == null) {
                throw new BizException(0, "未查询到当前商场信息");
            }
            // 使用Java Stream API进行分组和统计
            Map<Long, XHMonthPointDeductionRecord> shopStatistics = recordList.stream()
                    .collect(Collectors.groupingBy(
                            XHPointDeductionRecord::getShopID,
                            Collectors.collectingAndThen(Collectors.toList(), list -> {
                                XHPointDeductionRecord model = list.get(0);
                                XHMonthPointDeductionRecord monthRecord = new XHMonthPointDeductionRecord();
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

//                                double totalAmount = list.stream().mapToDouble(XHPointDeductionRecord::getAmount).sum();
//                                double totalUseBonus = list.stream().mapToDouble(XHPointDeductionRecord::getUseBonus).sum();
//                                double totalDeductionAmount = list.stream().mapToDouble(XHPointDeductionRecord::getDeductionAmount).sum();
                                monthRecord.setGroupID(model.getGroupID());
                                monthRecord.setMallID(request.getMallID());
                                monthRecord.setMallName(mallInfo.getData().MallName);
                                monthRecord.setYear(Integer.parseInt(request.getYear()));
                                monthRecord.setMonth(Integer.parseInt(request.getMonth()));
                                monthRecord.setShopID(model.getShopID());
                                monthRecord.setShopName(model.getShopName());
                                monthRecord.setAmount(totalAmount);
                                monthRecord.setUseBonus(totalUseBonus);
                                monthRecord.setDeductionAmount(totalDeductionAmount);
                                monthRecord.setPayAmount(totalAmount - totalDeductionAmount);

                                return monthRecord;
                            })
                    ));

            if (!CollectionUtils.isEmpty(shopStatistics)) {
                monthRecordRepository.upsertRecordList(new ArrayList<>(shopStatistics.values()));
            }
        }
        return true;
    }


    //endregion

}
