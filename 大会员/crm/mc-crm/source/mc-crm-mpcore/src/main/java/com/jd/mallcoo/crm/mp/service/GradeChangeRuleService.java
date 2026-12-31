package com.jd.mallcoo.crm.mp.service;

import cn.hutool.core.collection.CollUtil;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.business.AutoFillBizService;
import com.jd.mallcoo.crm.mp.business.CheckValidBizService;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.repository.GradeChangeRuleRepository;
import com.jd.mallcoo.crm.mp.repository.GradeConditionRepository;
import com.jd.mallcoo.crm.mp.repository.MemberCardConfigRepository;
import com.jd.mallcoo.crm.mp.repository.MemberPreDeRetryTaskRepository;
import com.jd.mallcoo.crm.pojo.GradeChangeRule;
import com.jd.mallcoo.crm.pojo.GradeCondition;
import com.jd.mallcoo.crm.pojo.MemberCardConfig;
import com.jd.mallcoo.crm.pojo.MemberPreDeRetryTask;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.ShopSimple;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;
import java.util.*;
import java.util.function.Function;
import java.util.stream.Collectors;

/**
 * 会员升降级规则服务
 *
 * @author YUANCHENGMAN
 * @date 2020-08-31
 */
@Service
public class GradeChangeRuleService {

    @Resource
    private GradeChangeRuleRepository gradeChangeRuleRepository;

    @Resource
    private GradeConditionRepository gradeConditionRepository;

    @Resource
    private MemberCardConfigRepository memberCardConfigRepository;

    @Resource
    private MemberPreDeRetryTaskRepository memberPreDeRetryTaskRepository;

    @Resource
    private GradeChangeRuleService self;

    @Resource
    private AutoFillBizService autoFillBizService;

    @Resource
    private CheckValidBizService checkValidBizService;

    @Resource
    private GradeConditionShopRepository gradeConditionShopRepository;

    @Resource
    private ShopRepository shopRepository;

    /**
     * 通过会员池id查询会员池升降级规则
     *
     * @param memberPoolId 会员池id
     * @param projectId    项目id
     * @return
     */
    public List<GradeChangeRuleWrapper> listByMemberPoolId(@NotNull Long memberPoolId, Long projectId) {
        List<GradeChangeRuleWrapper> list = gradeChangeRuleRepository.selectByMemberPoolId(memberPoolId);
        if (CollUtil.isEmpty(list)) {
            return list;
        }

        List<Shop> shops = new ArrayList<>();
        if (projectId != null) {
            shops = shopRepository.getList(projectId);
            shops = shops.stream().filter(t -> t.getBizStatus() == BizStatusEnum.NORMAL.getCode()).collect(Collectors.toList());
        }

        List<GradeConditionShop> conditionShops = gradeConditionShopRepository.getByMemberPoolId(memberPoolId);
        for (GradeChangeRuleWrapper wrapper : list) {
            List<GradeConditionSimple> gradeConditions = wrapper.getGradeConditions();
            for (GradeConditionSimple gradeCondition : gradeConditions) {
                List<Long> shopIds = conditionShops.stream()
                        .filter(t -> Objects.equals(t.getGradeChangeRuleId(), gradeCondition.getGradeChangeRuleId()) && t.getShopId().longValue() > 0 && t.getProjectId().longValue() == 0 && t.getStatisticsType().intValue() == 1 && Objects.equals(t.getGradeConditionId(), gradeCondition.getId()))
                        .map(GradeConditionShop::getShopId)
                        .collect(Collectors.toList());
                gradeCondition.setShopIds(shopIds);

                List<Long> notShopIds = conditionShops.stream()
                        .filter(t -> Objects.equals(t.getGradeChangeRuleId(), gradeCondition.getGradeChangeRuleId()) && t.getShopId().longValue() > 0 && t.getProjectId().longValue() == 0 && t.getStatisticsType().intValue() == 2 && Objects.equals(t.getGradeConditionId(), gradeCondition.getId()))
                        .map(GradeConditionShop::getShopId)
                        .collect(Collectors.toList());
                gradeCondition.setNotShopIds(notShopIds);


                List<Long> projectIds = conditionShops.stream()
                        .filter(t -> Objects.equals(t.getGradeChangeRuleId(), gradeCondition.getGradeChangeRuleId()) && t.getShopId().longValue() == 0 && t.getProjectId().longValue() > 0 && t.getStatisticsType().intValue() == 1 && Objects.equals(t.getGradeConditionId(), gradeCondition.getId()))
                        .map(GradeConditionShop::getProjectId)
                        .collect(Collectors.toList());
                gradeCondition.setProjectIds(projectIds);


                List<Long> notProjectIds = conditionShops.stream()
                        .filter(t -> Objects.equals(t.getGradeChangeRuleId(), gradeCondition.getGradeChangeRuleId()) && t.getShopId().longValue() == 0 && t.getProjectId().longValue() > 0 && t.getStatisticsType().intValue() == 2 && Objects.equals(t.getGradeConditionId(), gradeCondition.getId()))
                        .map(GradeConditionShop::getProjectId)
                        .collect(Collectors.toList());
                gradeCondition.setNotProjectIds(notProjectIds);


                List<ShopSimple> shopSimples = shops.stream().filter(t -> shopIds.contains(t.getId())).map(t -> {
                    ShopSimple shopSimple = new ShopSimple();
                    shopSimple.setId(t.getId());
                    shopSimple.setName(t.getName());
                    return shopSimple;
                }).sorted(Comparator.comparing(ShopSimple::getId)).collect(Collectors.toList());
                gradeCondition.setCurrentShops(shopSimples);
            }
        }

        // 针对降级规则(变更为当前等级之日起)，转换成自定义年月日。
        List<GradeChangeRuleWrapper> deRules = list.stream().filter(t -> t.getGradeType() == GradeTypeEnum.DEGRADE.getCode()).collect(Collectors.toList());
        for (GradeChangeRuleWrapper wrapper : deRules) {
            List<GradeConditionSimple> gradeConditions = wrapper.getGradeConditions();
            for (GradeConditionSimple gradeCondition : gradeConditions) {
                if (gradeCondition.getDegradeTimeCondition() == DeGradeTimeConditionEnum.CURRENTTOTALYEAR.getCode()
                        && (gradeCondition.getCustomNumber() == null || gradeCondition.getCustomNumber() == 0)) {
                    switch (gradeCondition.getGradetimeYearCondition()) {
                        case 1:
                            gradeCondition.setCustomNumber(1);
                            gradeCondition.setGradetimeYearCondition(GradeYearConditionEnum.CUSTOM_YEAR.getCode());
                            break;
                        case 2:
                            gradeCondition.setCustomNumber(2);
                            gradeCondition.setGradetimeYearCondition(GradeYearConditionEnum.CUSTOM_YEAR.getCode());
                            break;
                        case 3:
                            gradeCondition.setCustomNumber(3);
                            gradeCondition.setGradetimeYearCondition(GradeYearConditionEnum.CUSTOM_YEAR.getCode());
                            break;
                        case 4:
                            gradeCondition.setCustomNumber(4);
                            gradeCondition.setGradetimeYearCondition(GradeYearConditionEnum.CUSTOM_YEAR.getCode());
                            break;
                        case 5:
                            gradeCondition.setCustomNumber(5);
                            gradeCondition.setGradetimeYearCondition(GradeYearConditionEnum.CUSTOM_YEAR.getCode());
                            break;
                        case 63:
                            gradeCondition.setCustomNumber(3);
                            gradeCondition.setGradetimeYearCondition(GradeYearConditionEnum.CUSTOM_MONTH.getCode());
                            break;
                        case 66:
                            gradeCondition.setCustomNumber(6);
                            gradeCondition.setGradetimeYearCondition(GradeYearConditionEnum.CUSTOM_MONTH.getCode());
                            break;
                        case 69:
                            gradeCondition.setCustomNumber(9);
                            gradeCondition.setGradetimeYearCondition(GradeYearConditionEnum.CUSTOM_MONTH.getCode());
                            break;
                        default:
                            break;
                    }
                }


            }
        }

        return list;
    }


    /**
     * 更新会员池升降级规则
     *
     * @param params 升降级规则参数
     * @return
     */
    public boolean update(@NotNull Long groupId, Long projectId, @NotEmpty List<GradeChangeRuleUpdateParam> params) {
        checkValidBizService.checkOrganizeValid(groupId, projectId);

        List<MemberCardConfig> memberCardConfigs = memberCardConfigRepository.selectByBusinessPoolId(params.get(0).getMemberPoolId(), BizStatusEnum.NORMAL.getCode());
        if (memberCardConfigs.isEmpty()) {
            throw new BizException(MpBizCodeEnum.MEMBER_CARD_CONFIG_NOT_EXISTS);
        }

        // 正在进行降级预计算时，不能修改
        boolean existTask = memberPreDeRetryTaskRepository.isExistTask(memberCardConfigs.get(0).getGroupId(), memberCardConfigs.get(0).getMemberPoolId(), RunStatusEnum.FINISHED.getCode());
        if (existTask) {
            throw new BizException(MpBizCodeEnum.EXISTS_PRE_DE_TASK_CANNOT_CHANGE_GRADE_CHANGE_RULE);
        }

        // 降级时间条件必须一致
        List<GradeChangeRuleUpdateParam> degradeRules = params.stream()
                .filter(t -> t.getGradeType().equals(GradeTypeEnum.DEGRADE.getCode())).collect(Collectors.toList());
        if (!CollectionUtils.isEmpty(degradeRules)) {
            List<GradeConditionParam> conditionParams = new ArrayList<>();
            for (GradeChangeRuleUpdateParam degradeRule : degradeRules) {
                conditionParams.addAll(degradeRule.getConditions());

                if (!CollectionUtils.isEmpty(degradeRule.getConditions()) && degradeRule.getConditions().size() > 1) {
                    List<Integer> deConditionType = degradeRules.stream().filter(f -> f.getConditions() != null && f.getConditions().size() > 1
                            && f.getCurrentMccId().equals(degradeRule.getCurrentMccId())).map(m -> m.getConditionType()).distinct().collect(Collectors.toList());
                    if (deConditionType.size() > 1) {
                        // 当前等级卡
                        Optional<MemberCardConfig> myCrrentCardConfig = memberCardConfigs.stream().filter(t -> t.getId().equals(degradeRule.getCurrentMccId())).findFirst();
                        if (myCrrentCardConfig.isEmpty()) {
                            throw new BizException(MpBizCodeEnum.MEMBER_CARD_CONFIG_NOT_EXISTS);
                        }
                        throw new BizException(MpBizCodeEnum.GRADE_DE_REPEATED.getCode(), "当前卡等级【" + myCrrentCardConfig.get().getTitle() + "】降级条件关系只能选择一种类型");
                    }
                }
            }

            Collection<GradeConditionParam> newConditionParams = conditionParams.stream().collect(Collectors.toMap(GradeConditionParam::getTimeCondition, Function.identity(), (oldValue, newValue) -> oldValue)).values();
            if (newConditionParams.size() > 1) {
                throw new BizException(MpBizCodeEnum.GRADE_DE_TIME_YEAR_CONDITION_MUST_BE_SAME);
            }
        }

        for (GradeChangeRuleUpdateParam param : params) {
            // 判断升级条件是否重复
//            if (isUpConditionRepeated(params, param.getCurrentMccId(), param.getPositionMccId())) {
//                throw new BizException(MpBizCodeEnum.GRADE_UP_REPEATED);
//            }
            // 判断降级条件是否重复
            if (isDeConditionRepeated(params, param.getCurrentMccId(), param.getPositionMccId())) {
                throw new BizException(MpBizCodeEnum.GRADE_DE_REPEATED);
            }

            // 当前等级卡
            Optional<MemberCardConfig> currentCardConfig = memberCardConfigs.stream().filter(t -> t.getId().equals(param.getCurrentMccId())).findFirst();
            // 目标等级卡
            Optional<MemberCardConfig> positionCardConfig = memberCardConfigs.stream().filter(t -> t.getId().equals(param.getPositionMccId())).findFirst();


            // 当前等级是【不限】时 (只存在于升级情况中)
            if (param.getCurrentMccId().longValue() == -1) {
                if (positionCardConfig.isEmpty()) {
                    throw new BizException(MpBizCodeEnum.MEMBER_CARD_CONFIG_NOT_EXISTS);
                }

                MemberCardConfig minMemberCardConfig = memberCardConfigs.stream().sorted(Comparator.comparing(MemberCardConfig::getCardLevel)).findFirst().get();
                if (positionCardConfig.get().getCardLevel().equals(minMemberCardConfig.getCardLevel())) {
                    throw new BizException(MpBizCodeEnum.GRADE_UP_MUST_GREATER_THAN_MIN_CARD_LEVEL);
                }
            } else {
                // 当前等级不是【不限】时

                // 卡等级不存在
                if (currentCardConfig.isEmpty() || positionCardConfig.isEmpty()) {
                    throw new BizException(MpBizCodeEnum.MEMBER_CARD_CONFIG_NOT_EXISTS);
                }

                // 升级
                if (param.getGradeType().equals(GradeTypeEnum.UPGRADE.getCode())) {
                    // 目标等级必须大于当前等级
                    if (positionCardConfig.get().getCardLevel().longValue() <= currentCardConfig.get().getCardLevel().longValue()) {
                        throw new BizException(MpBizCodeEnum.GRADE_UP_PLEVEL_MUST_BE_GREATER_THAN_CLEVEL);
                    }
                } else {
                    // 降级

                    // 目标等级必须小于当前等级
                    if (positionCardConfig.get().getCardLevel().longValue() >= currentCardConfig.get().getCardLevel().longValue()) {
                        throw new BizException(MpBizCodeEnum.GRADE_DE_PLEVEL_MUST_BE_LESS_THAN_CLEVEL);
                    }

                    // 降级不能配置跨级降级
//                    Optional<MemberCardConfig> nextConfig = memberCardConfigs.stream().filter(t -> t.getCardLevel() < currentCardConfig.get().getCardLevel())
//                            .sorted(Comparator.comparing(MemberCardConfig::getCardLevel).reversed()).findFirst();
//                    if (nextConfig.isEmpty() || !nextConfig.get().getCardLevel().equals(positionCardConfig.get().getCardLevel())) {
//                        throw new BizException(MpBizCodeEnum.GRADE_DE_CANNOT_JUMP);
//                    }
                }

            }
        }

        // 更新数据
        return self.doUpdate(params);
    }

    /**
     * 真正更新，外部不建议直接调用
     *
     * @param params 更新参数
     * @return
     */
    @Transactional(rollbackFor = Exception.class)
    public boolean doUpdate(@NotNull List<GradeChangeRuleUpdateParam> params) {
        // 新增
        List<GradeChangeRuleUpdateParam> insertParams = params.stream().filter(t -> t.getId() == 0).collect(Collectors.toList());
        if (!CollectionUtils.isEmpty(insertParams)) {
            for (GradeChangeRuleUpdateParam insertParam : insertParams) {
                GradeChangeRule rule = new GradeChangeRule();
                rule.setGroupId(insertParam.getGroupId());
                rule.setMemberPoolId(insertParam.getMemberPoolId());
                rule.setGradeType(insertParam.getGradeType());
                rule.setCurrentMccId(insertParam.getCurrentMccId());
                rule.setPositionMccId(insertParam.getPositionMccId());
                rule.setConditionType(insertParam.getConditionType());
                gradeChangeRuleRepository.save(rule);

                List<GradeConditionParam> conditionParams = insertParam.getConditions();
                for (GradeConditionParam conditionParam : conditionParams) {
                    GradeCondition condition = new GradeCondition();
                    condition.setGradeChangeRuleId(rule.getId());
                    condition.setGroupId(insertParam.getGroupId());
                    condition.setMemberPoolId(insertParam.getMemberPoolId());
                    condition.setConditionValue(conditionParam.getConditionValue());
                    condition.setGradetimeYearCondition(conditionParam.getGradetimeYearCondition() == null ? 0 : conditionParam.getGradetimeYearCondition());

                    if (insertParam.getGradeType().equals(GradeTypeEnum.DEGRADE.getCode())) {
                        condition.setDegradeTimeCondition(conditionParam.getTimeCondition());
                        condition.setDegradeCondition(conditionParam.getGradeCondition());
                        condition.setUpgradeTimeCondition(0);
                        condition.setUpgradeCondition(0);
                        condition.setCustomNumber(conditionParam.getCustomNumber());
                    } else {
                        condition.setUpgradeTimeCondition(conditionParam.getTimeCondition());
                        condition.setUpgradeCondition(conditionParam.getGradeCondition());
                        condition.setDegradeTimeCondition(0);
                        condition.setDegradeCondition(0);
                    }

                    gradeConditionRepository.insert(condition);

                    List<Long> shopIds = conditionParam.getShopIds();
                    if (CollUtil.isNotEmpty(shopIds)) {
                        List<GradeConditionShop> conditionShops = new ArrayList<>();
                        for (Long shopId : shopIds) {
                            GradeConditionShop conditionShop = new GradeConditionShop();
                            conditionShop.setGradeChangeRuleId(condition.getGradeChangeRuleId());
                            conditionShop.setGradeConditionId(condition.getId());
                            conditionShop.setGroupId(insertParam.getGroupId());
                            conditionShop.setMemberPoolId(insertParam.getMemberPoolId());
                            conditionShop.setShopId(shopId);
                            conditionShop.setStatisticsType(1);
                            conditionShop.setProjectId(0L);
                            conditionShops.add(conditionShop);
                        }
                        List<Shop> listByIds = shopRepository.getListByIds(shopIds);
                        var mypids = listByIds.stream().map(m -> m.getProjectId()).distinct().collect(Collectors.toList());

                        if (!CollectionUtils.isEmpty(conditionParam.getProjectIds())) {
                            var myProjectIds = conditionParam.getProjectIds();
                            List<Long> myProjectIds2 = myProjectIds.stream().filter(f -> !mypids.contains(f)).collect(Collectors.toList());
                            conditionParam.setProjectIds(myProjectIds2);
                        }

//                        if (!CollectionUtils.isEmpty(conditionParam.getNotProjectIds())) {
//                            var myNotProjectIds = conditionParam.getNotProjectIds();
//                            List<Long> myProjectIds2 = myNotProjectIds.stream().filter(f -> !mypids.contains(f)).collect(Collectors.toList());
//                            conditionParam.setNotProjectIds(myProjectIds2);
//                        }
                        gradeConditionShopRepository.insertBatch(conditionShops);
                    }
                    List<Long> notShopIds = conditionParam.getNotShopIds();
                    if (CollUtil.isNotEmpty(notShopIds)) {
                        List<GradeConditionShop> conditionShops = new ArrayList<>();
                        for (Long shopId : notShopIds) {
                            GradeConditionShop conditionShop = new GradeConditionShop();
                            conditionShop.setGradeChangeRuleId(condition.getGradeChangeRuleId());
                            conditionShop.setGradeConditionId(condition.getId());
                            conditionShop.setGroupId(insertParam.getGroupId());
                            conditionShop.setMemberPoolId(insertParam.getMemberPoolId());
                            conditionShop.setShopId(shopId);
                            conditionShop.setStatisticsType(2);
                            conditionShop.setProjectId(0L);
                            conditionShops.add(conditionShop);
                        }
                        List<Shop> listByIds = shopRepository.getListByIds(notShopIds);
                        var mypids = listByIds.stream().map(m -> m.getProjectId()).distinct().collect(Collectors.toList());

//                        if (!CollectionUtils.isEmpty(conditionParam.getProjectIds())) {
//                            var myProjectIds = conditionParam.getProjectIds();
//                            List<Long> myProjectIds2 = myProjectIds.stream().filter(f -> !mypids.contains(f)).collect(Collectors.toList());
//                            conditionParam.setProjectIds(myProjectIds2);
//                        }

                        if (!CollectionUtils.isEmpty(conditionParam.getNotProjectIds())) {
                            var myNotProjectIds = conditionParam.getNotProjectIds();
                            List<Long> myProjectIds2 = myNotProjectIds.stream().filter(f -> !mypids.contains(f)).collect(Collectors.toList());
                            conditionParam.setNotProjectIds(myProjectIds2);
                        }
                        gradeConditionShopRepository.insertBatch(conditionShops);
                    }

                    List<Long> projectIds = conditionParam.getProjectIds();
                    if (CollUtil.isNotEmpty(projectIds)) {
                        List<GradeConditionShop> conditionShops = new ArrayList<>();
                        for (Long project1 : projectIds) {
                            GradeConditionShop conditionShop = new GradeConditionShop();
                            conditionShop.setGradeChangeRuleId(condition.getGradeChangeRuleId());
                            conditionShop.setGradeConditionId(condition.getId());
                            conditionShop.setGroupId(insertParam.getGroupId());
                            conditionShop.setMemberPoolId(insertParam.getMemberPoolId());
                            conditionShop.setShopId(0L);
                            conditionShop.setStatisticsType(1);
                            conditionShop.setProjectId(project1);
                            conditionShops.add(conditionShop);
                        }
                        gradeConditionShopRepository.insertBatch(conditionShops);
                    }

                    List<Long> notProjectIds = conditionParam.getNotProjectIds();
                    if (CollUtil.isNotEmpty(notProjectIds)) {
                        List<GradeConditionShop> conditionShops = new ArrayList<>();
                        for (Long project1 : notProjectIds) {
                            GradeConditionShop conditionShop = new GradeConditionShop();
                            conditionShop.setGradeChangeRuleId(condition.getGradeChangeRuleId());
                            conditionShop.setGradeConditionId(condition.getId());
                            conditionShop.setGroupId(insertParam.getGroupId());
                            conditionShop.setMemberPoolId(insertParam.getMemberPoolId());
                            conditionShop.setShopId(0L);
                            conditionShop.setStatisticsType(2);
                            conditionShop.setProjectId(project1);
                            conditionShops.add(conditionShop);
                        }
                        gradeConditionShopRepository.insertBatch(conditionShops);
                    }
                }
            }
        }

        // 更新
        List<GradeChangeRuleUpdateParam> updateParams = params.stream().filter(t -> t.getId() > 0).collect(Collectors.toList());
        if (!CollectionUtils.isEmpty(updateParams)) {
            for (GradeChangeRuleUpdateParam updateParam : updateParams) {
                GradeChangeRule rule = new GradeChangeRule();
                rule.setId(updateParam.getId());
                rule.setGroupId(updateParam.getGroupId());
                rule.setMemberPoolId(updateParam.getMemberPoolId());
                rule.setGradeType(updateParam.getGradeType());
                rule.setCurrentMccId(updateParam.getCurrentMccId());
                rule.setPositionMccId(updateParam.getPositionMccId());
                rule.setConditionType(updateParam.getConditionType());
                gradeChangeRuleRepository.saveOrUpdate(rule);

                List<GradeConditionParam> conditionParams = updateParam.getConditions();
                for (GradeConditionParam conditionParam : conditionParams) {
                    GradeCondition condition = new GradeCondition();
                    condition.setId(conditionParam.getId());
                    condition.setGroupId(updateParam.getGroupId());
                    condition.setMemberPoolId(updateParam.getMemberPoolId());
                    condition.setGradeChangeRuleId(rule.getId());
                    condition.setConditionValue(conditionParam.getConditionValue());
                    condition.setGradetimeYearCondition(conditionParam.getGradetimeYearCondition());

                    if (updateParam.getGradeType().equals(GradeTypeEnum.DEGRADE.getCode())) {
                        condition.setDegradeTimeCondition(conditionParam.getTimeCondition());
                        condition.setDegradeCondition(conditionParam.getGradeCondition());
                        condition.setUpgradeTimeCondition(0);
                        condition.setUpgradeCondition(0);
                        condition.setCustomNumber(conditionParam.getCustomNumber());
                    } else {
                        condition.setUpgradeTimeCondition(conditionParam.getTimeCondition());
                        condition.setUpgradeCondition(conditionParam.getGradeCondition());
                        condition.setDegradeTimeCondition(0);
                        condition.setDegradeCondition(0);
                    }

                    gradeConditionRepository.saveOrUpdate(condition);

                    // 先删除 gradeConditionShop 记录
                    gradeConditionShopRepository.deleteByConditionId(condition.getId());

                    List<Long> shopIds = conditionParam.getShopIds();
                    if (CollUtil.isNotEmpty(shopIds)) {
                        List<GradeConditionShop> conditionShops = new ArrayList<>();
                        for (Long shopId : shopIds) {
                            GradeConditionShop conditionShop = new GradeConditionShop();
                            conditionShop.setGradeChangeRuleId(condition.getGradeChangeRuleId());
                            conditionShop.setGradeConditionId(condition.getId());
                            conditionShop.setGroupId(updateParam.getGroupId());
                            conditionShop.setMemberPoolId(updateParam.getMemberPoolId());
                            conditionShop.setShopId(shopId);
                            conditionShop.setStatisticsType(1);
                            conditionShop.setProjectId(0L);
                            conditionShops.add(conditionShop);
                        }
                        List<Shop> listByIds = shopRepository.getListByIds(shopIds);
                        var mypids = listByIds.stream().map(m -> m.getProjectId()).distinct().collect(Collectors.toList());

                        if (!CollectionUtils.isEmpty(conditionParam.getProjectIds())) {
                            var myProjectIds = conditionParam.getProjectIds();
                            List<Long> myProjectIds2 = myProjectIds.stream().filter(f -> !mypids.contains(f)).collect(Collectors.toList());
                            conditionParam.setProjectIds(myProjectIds2);
                        }

//                        if (!CollectionUtils.isEmpty(conditionParam.getNotProjectIds())) {
//                            var myNotProjectIds = conditionParam.getNotProjectIds();
//                            List<Long> myProjectIds2 = myNotProjectIds.stream().filter(f -> !mypids.contains(f)).collect(Collectors.toList());
//                            conditionParam.setNotProjectIds(myProjectIds2);
//                        }
                        gradeConditionShopRepository.insertBatch(conditionShops);
                    }
                    List<Long> notShopIds = conditionParam.getNotShopIds();
                    if (CollUtil.isNotEmpty(notShopIds)) {
                        List<GradeConditionShop> conditionShops = new ArrayList<>();
                        for (Long shopId : notShopIds) {
                            GradeConditionShop conditionShop = new GradeConditionShop();
                            conditionShop.setGradeChangeRuleId(condition.getGradeChangeRuleId());
                            conditionShop.setGradeConditionId(condition.getId());
                            conditionShop.setGroupId(updateParam.getGroupId());
                            conditionShop.setMemberPoolId(updateParam.getMemberPoolId());
                            conditionShop.setShopId(shopId);
                            conditionShop.setStatisticsType(2);
                            conditionShop.setProjectId(0L);
                            conditionShops.add(conditionShop);
                        }
                        List<Shop> listByIds = shopRepository.getListByIds(notShopIds);
                        var mypids = listByIds.stream().map(m -> m.getProjectId()).distinct().collect(Collectors.toList());

//                        if (!CollectionUtils.isEmpty(conditionParam.getProjectIds())) {
//                            var myProjectIds = conditionParam.getProjectIds();
//                            List<Long> myProjectIds2 = myProjectIds.stream().filter(f -> !mypids.contains(f)).collect(Collectors.toList());
//                            conditionParam.setProjectIds(myProjectIds2);
//                        }

                        if (!CollectionUtils.isEmpty(conditionParam.getNotProjectIds())) {
                            var myNotProjectIds = conditionParam.getNotProjectIds();
                            List<Long> myProjectIds2 = myNotProjectIds.stream().filter(f -> !mypids.contains(f)).collect(Collectors.toList());
                            conditionParam.setNotProjectIds(myProjectIds2);
                        }
                        gradeConditionShopRepository.insertBatch(conditionShops);
                    }

                    List<Long> projectIds = conditionParam.getProjectIds();
                    if (CollUtil.isNotEmpty(projectIds)) {
                        List<GradeConditionShop> conditionShops = new ArrayList<>();
                        for (Long project1 : projectIds) {
                            GradeConditionShop conditionShop = new GradeConditionShop();
                            conditionShop.setGradeChangeRuleId(condition.getGradeChangeRuleId());
                            conditionShop.setGradeConditionId(condition.getId());
                            conditionShop.setGroupId(updateParam.getGroupId());
                            conditionShop.setMemberPoolId(updateParam.getMemberPoolId());
                            conditionShop.setShopId(0L);
                            conditionShop.setStatisticsType(1);
                            conditionShop.setProjectId(project1);
                            conditionShops.add(conditionShop);
                        }
                        gradeConditionShopRepository.insertBatch(conditionShops);
                    }

                    List<Long> notProjectIds = conditionParam.getNotProjectIds();
                    if (CollUtil.isNotEmpty(notProjectIds)) {
                        List<GradeConditionShop> conditionShops = new ArrayList<>();
                        for (Long project1 : notProjectIds) {
                            GradeConditionShop conditionShop = new GradeConditionShop();
                            conditionShop.setGradeChangeRuleId(condition.getGradeChangeRuleId());
                            conditionShop.setGradeConditionId(condition.getId());
                            conditionShop.setGroupId(updateParam.getGroupId());
                            conditionShop.setMemberPoolId(updateParam.getMemberPoolId());
                            conditionShop.setShopId(0L);
                            conditionShop.setStatisticsType(2);
                            conditionShop.setProjectId(project1);
                            conditionShops.add(conditionShop);
                        }
                        gradeConditionShopRepository.insertBatch(conditionShops);
                    }
                }
            }
        }

        if (params.stream().anyMatch(t -> t.getGradeType().equals(GradeTypeEnum.DEGRADE.getCode()))) {
            MemberPreDeRetryTask memberPreDeRetryTask = memberPreDeRetryTaskRepository.selectOneByRunStatus(params.get(0).getGroupId(), params.get(0).getMemberPoolId(), RunStatusEnum.NONE.getCode());
            if (memberPreDeRetryTask == null) {
                memberPreDeRetryTask = new MemberPreDeRetryTask();
                memberPreDeRetryTask.setGroupId(params.get(0).getGroupId());
                memberPreDeRetryTask.setMemberPoolId(params.get(0).getMemberPoolId());
                memberPreDeRetryTask.setRunStatus(RunStatusEnum.NONE.getCode());
                memberPreDeRetryTaskRepository.insert(memberPreDeRetryTask);
            }
        }

        return true;
    }

    /**
     * 逻辑删除升降级规则及条件
     *
     * @param groupId
     * @param projectId
     * @param id        升降级规则id
     * @return
     */
    @Transactional(rollbackFor = Exception.class)
    public boolean deleteBizById(@NotNull Long groupId, Long projectId, @NotNull Long id) {
        checkValidBizService.checkOrganizeValid(groupId, projectId);

        GradeChangeRule gradeChangeRule = gradeChangeRuleRepository.selectById(id);
        if (gradeChangeRule == null) {
            throw new BizException(MpBizCodeEnum.GRADE_CHANGE_RULE_NOT_EXISTS);
        }

        gradeChangeRule.setBizStatus(BizStatusEnum.DELETED.getCode());
        gradeChangeRuleRepository.updateById(gradeChangeRule);

        List<GradeCondition> conditions = gradeConditionRepository.selectByRuleId(id);
        if (!CollectionUtils.isEmpty(conditions)) {
            conditions.forEach(item -> item.setBizStatus(BizStatusEnum.DELETED.getCode()));
            gradeConditionRepository.updateBatch(conditions);
        }
        if (gradeChangeRule.getGradeType() == GradeTypeEnum.DEGRADE.getCode()) {
            MemberPreDeRetryTask memberPreDeRetryTask = memberPreDeRetryTaskRepository.selectOneByRunStatus(gradeChangeRule.getGroupId(), gradeChangeRule.getMemberPoolId(), RunStatusEnum.NONE.getCode());
            if (memberPreDeRetryTask == null) {
                memberPreDeRetryTask = new MemberPreDeRetryTask();

                memberPreDeRetryTask.setGroupId(gradeChangeRule.getGroupId());
                memberPreDeRetryTask.setMemberPoolId(gradeChangeRule.getMemberPoolId());
                memberPreDeRetryTask.setRunStatus(RunStatusEnum.NONE.getCode());

                autoFillBizService.insertFill(memberPreDeRetryTask);

                memberPreDeRetryTaskRepository.insert(memberPreDeRetryTask);
            }
        }

        return true;
    }

    /**
     * 逻辑删除会员升降级条件
     *
     * @param groupId
     * @param projectId
     * @param gradeConditionId 会员升降级条件id
     * @return
     */
    public BizResult deleteGradeConditionBizById(@NotNull Long groupId, Long projectId, @NotNull Long gradeConditionId) {
        checkValidBizService.checkOrganizeValid(groupId, projectId);

        GradeCondition gradeCondition = gradeConditionRepository.getById(gradeConditionId);
        if (gradeCondition != null) {
            gradeCondition.setBizStatus(BizStatusEnum.DELETED.getCode());
            gradeConditionRepository.updateById(gradeCondition);
        }
        return new BizResult();
    }

    /**
     * 查询升降级时间条件
     *
     * @param gradeChangeType 升降级类型，0-升级，1-降级。
     * @return
     */
    public List<GradeChangeAvailableCondition> listGradeChangeTimeCondition(int gradeChangeType) {
        List<GradeChangeAvailableCondition> list = new ArrayList<>();

        List<GradeChangeAvailableCondition> innerList = new ArrayList<>();
        innerList.add(new GradeChangeAvailableCondition("一年内", GradeYearConditionEnum.ONE_YEAR.getCode(), null));
        innerList.add(new GradeChangeAvailableCondition("两年内", GradeYearConditionEnum.TWO_YEAR.getCode(), null));
        innerList.add(new GradeChangeAvailableCondition("三年内", GradeYearConditionEnum.THREE_YEAR.getCode(), null));
        innerList.add(new GradeChangeAvailableCondition("四年内", GradeYearConditionEnum.FOUR_YEAR.getCode(), null));
        innerList.add(new GradeChangeAvailableCondition("五年内", GradeYearConditionEnum.FIVE_YEAR.getCode(), null));
        innerList.add(new GradeChangeAvailableCondition("3个月内", GradeYearConditionEnum.THREE_MONTH.getCode(), null));
        innerList.add(new GradeChangeAvailableCondition("6个月内", GradeYearConditionEnum.SIX_MONTH.getCode(), null));
        innerList.add(new GradeChangeAvailableCondition("9个月内", GradeYearConditionEnum.NINE_MONTH.getCode(), null));

        // 升级条件
        if (gradeChangeType == GradeTypeEnum.UPGRADE.getCode()) {
            list.add(new GradeChangeAvailableCondition("无时间限制", UpGradeTimeConditionEnum.ALLTIME.getCode(), null));
            list.add(new GradeChangeAvailableCondition("最近一年", UpGradeTimeConditionEnum.RECENTLYONEYEAR.getCode(), null));
            list.add(new GradeChangeAvailableCondition("当天", UpGradeTimeConditionEnum.CURRENTDAY.getCode(), null));
            list.add(new GradeChangeAvailableCondition("当月", UpGradeTimeConditionEnum.CURRENTMONTH.getCode(), null));
            list.add(new GradeChangeAvailableCondition("连续三个月", UpGradeTimeConditionEnum.FORTHREEMONTH.getCode(), null));
            list.add(new GradeChangeAvailableCondition("本财年", UpGradeTimeConditionEnum.FISCALYEAR.getCode(), null));
            list.add(new GradeChangeAvailableCondition("办卡之日起", UpGradeTimeConditionEnum.TOTALYEAR.getCode(), innerList));
            list.add(new GradeChangeAvailableCondition("变为当前等级之日起", UpGradeTimeConditionEnum.CURRENTTOTALYEAR.getCode(), innerList));
            list.add(new GradeChangeAvailableCondition("最近30天", UpGradeTimeConditionEnum.RECENTLYONETHIRTYDAYS.getCode(), null));
            list.add(new GradeChangeAvailableCondition("最近90天", UpGradeTimeConditionEnum.RECENTLYONENINETYDAYS.getCode(), null));
            list.add(new GradeChangeAvailableCondition("最近180天", UpGradeTimeConditionEnum.RECENTLYONE180DAYS.getCode(), null));

            return list;
        }

        // 降级条件
        if (gradeChangeType == GradeTypeEnum.DEGRADE.getCode()) {
            List<GradeChangeAvailableCondition> deInnerList = new ArrayList<>();

            deInnerList.add(new GradeChangeAvailableCondition("日", GradeYearConditionEnum.CUSTOM_DAY.getCode(), null));
            deInnerList.add(new GradeChangeAvailableCondition("月", GradeYearConditionEnum.CUSTOM_MONTH.getCode(), null));
            deInnerList.add(new GradeChangeAvailableCondition("年", GradeYearConditionEnum.CUSTOM_YEAR.getCode(), null));

            list.add(new GradeChangeAvailableCondition("本财年", DeGradeTimeConditionEnum.FISCALYEAR.getCode(), null));
            list.add(new GradeChangeAvailableCondition("变为当前等级之日起", DeGradeTimeConditionEnum.CURRENTTOTALYEAR.getCode(), deInnerList));

            return list;
        }

        return list;
    }

    /**
     * 查询升降级判断条件
     *
     * @param gradeChangeType 升降级类型，0-升级，1-降级。
     * @return
     */
    public List<GradeChangeAvailableCondition> listGradeChangeContentCondition(int gradeChangeType) {
        List<GradeChangeAvailableCondition> list = new ArrayList<>();

        // 升级条件
        if (gradeChangeType == GradeTypeEnum.UPGRADE.getCode()) {
            list.add(new GradeChangeAvailableCondition("消费金额大于等于", UpGradeConditionEnum.MONEYGREATER.getCode(), null));
            list.add(new GradeChangeAvailableCondition("获得积分值大于等于", UpGradeConditionEnum.BONUSGREATER.getCode(), null));
            list.add(new GradeChangeAvailableCondition("消费积分大于等于", UpGradeConditionEnum.CONSUMEBONUSGREATER.getCode(), null));
            return list;
        }

        // 降级条件
        if (gradeChangeType == GradeTypeEnum.DEGRADE.getCode()) {
            list.add(new GradeChangeAvailableCondition("获得积分值小于", DeGradeConditionEnum.BONUSLESS.getCode(), null));
            list.add(new GradeChangeAvailableCondition("消费金额小于", DeGradeConditionEnum.MONEYLESS.getCode(), null));
            list.add(new GradeChangeAvailableCondition("消费次数小于", DeGradeConditionEnum.CONSUMETIMELESS.getCode(), null));
            list.add(new GradeChangeAvailableCondition("消费积分小于", DeGradeConditionEnum.CONSUMEBONUSLESS.getCode(), null));
            list.add(new GradeChangeAvailableCondition("每日消费金额小于", DeGradeConditionEnum.DAYCONSUMELESS.getCode(), null));

            return list;
        }

        return list;
    }

    private boolean isUpConditionRepeated(@NotNull List<GradeChangeRuleUpdateParam> params, Long currentMccId, Long positionMccId) {
        List<GradeChangeRuleUpdateParam> upgradeRules = params.stream()
                .filter(t -> t.getGradeType().equals(GradeTypeEnum.UPGRADE.getCode())
                        && t.getCurrentMccId().equals(currentMccId)
                        && t.getPositionMccId().equals(positionMccId))
                .collect(Collectors.toList());

        List<GradeConditionParam> conditions = new ArrayList<>();
        for (GradeChangeRuleUpdateParam upgradeRule : upgradeRules) {
            conditions.addAll(upgradeRule.getConditions());
        }

        ArrayList<GradeConditionParam> disnictArray = conditions.stream().collect(
                Collectors.collectingAndThen(Collectors.toCollection(
                        () -> new TreeSet<>(Comparator.comparing(o -> o.getGradeCondition() + "," + o.getTimeCondition() + "," + o.getGradetimeYearCondition()))
                ), ArrayList::new)
        );

        return disnictArray.size() != conditions.size();
    }

    private boolean isDeConditionRepeated(@NotNull List<GradeChangeRuleUpdateParam> params, Long currentMccId, Long positionMccId) {
        List<GradeChangeRuleUpdateParam> degradeRules = params.stream()
                .filter(t -> t.getGradeType().equals(GradeTypeEnum.DEGRADE.getCode())
                        && t.getCurrentMccId().equals(currentMccId)
                        && t.getPositionMccId().equals(positionMccId))
                .collect(Collectors.toList());

        return degradeRules.size() > 1;
        //fix_20230625:【crm3.0】升降级规则配置问题：当前等级和目标等级可以重复配置问题
       /* List<GradeConditionParam> conditions = new ArrayList<>();
        for (GradeChangeRuleUpdateParam degradeRule : degradeRules) {
            conditions.addAll(degradeRule.getConditions());
        }

        ArrayList<GradeConditionParam> disnictArray = conditions.stream().collect(
                Collectors.collectingAndThen(Collectors.toCollection(
                        () -> new TreeSet<>(Comparator.comparing(o -> o.getGradeCondition() + "," + o.getTimeCondition() + "," + o.getGradetimeYearCondition()))
                ), ArrayList::new)
        );

        return disnictArray.size() != conditions.size();*/
    }

    private void buildUpdateGradeChangeRulesAndGradeConditions(List<GradeChangeRuleUpdateParam> updateParams, List<GradeChangeRule> updateRules, List<GradeCondition> updateConditions, List<GradeCondition> insertConditions) {
        for (GradeChangeRuleUpdateParam updateParam : updateParams) {
            GradeChangeRule rule = new GradeChangeRule();
            rule.setId(updateParam.getId());
            rule.setGroupId(updateParam.getGroupId());
            rule.setMemberPoolId(updateParam.getMemberPoolId());
            rule.setGradeType(updateParam.getGradeType());
            rule.setCurrentMccId(updateParam.getCurrentMccId());
            rule.setPositionMccId(updateParam.getPositionMccId());

            updateRules.add(rule);

            List<GradeConditionParam> conditionParams = updateParam.getConditions();
            for (GradeConditionParam conditionParam : conditionParams) {
                GradeCondition condition = new GradeCondition();
                condition.setId(conditionParam.getId());
                condition.setGroupId(updateParam.getGroupId());
                condition.setMemberPoolId(updateParam.getMemberPoolId());
                condition.setGradeChangeRuleId(rule.getId());
                condition.setConditionValue(conditionParam.getConditionValue());
                condition.setGradetimeYearCondition(conditionParam.getGradetimeYearCondition());

                if (updateParam.getGradeType().equals(GradeTypeEnum.DEGRADE.getCode())) {
                    condition.setDegradeTimeCondition(conditionParam.getTimeCondition());
                    condition.setDegradeCondition(conditionParam.getGradeCondition());
                    condition.setUpgradeTimeCondition(0);
                    condition.setUpgradeCondition(0);
                    condition.setCustomNumber(conditionParam.getCustomNumber());
                } else {
                    condition.setUpgradeTimeCondition(conditionParam.getTimeCondition());
                    condition.setUpgradeCondition(conditionParam.getGradeCondition());
                    condition.setDegradeTimeCondition(0);
                    condition.setDegradeCondition(0);
                }

                // 更新会员升降级规则里面，可能包含新增的升降级条件
                if (condition.getId() == 0) {
                    insertConditions.add(condition);
                } else {
                    updateConditions.add(condition);
                }
            }
        }
    }

    private void buildInsertGradeChangeRulesAndInsertGradeConditions(List<GradeChangeRuleUpdateParam> insertParams, List<GradeChangeRule> insertRules, Map<Integer, List<GradeCondition>> maps) {
        for (int i = 0; i < insertParams.size(); i++) {
            GradeChangeRule rule = new GradeChangeRule();
            rule.setGroupId(insertParams.get(i).getGroupId());
            rule.setMemberPoolId(insertParams.get(i).getMemberPoolId());
            rule.setGradeType(insertParams.get(i).getGradeType());
            rule.setCurrentMccId(insertParams.get(i).getCurrentMccId());
            rule.setPositionMccId(insertParams.get(i).getPositionMccId());

            insertRules.add(rule);

            List<GradeConditionParam> conditionParams = insertParams.get(i).getConditions();
            List<GradeCondition> insertConditions = new ArrayList<>();
            for (GradeConditionParam conditionParam : conditionParams) {
                GradeCondition condition = new GradeCondition();
                condition.setGroupId(insertParams.get(i).getGroupId());
                condition.setMemberPoolId(insertParams.get(i).getMemberPoolId());
                condition.setConditionValue(conditionParam.getConditionValue());
                condition.setGradetimeYearCondition(conditionParam.getGradetimeYearCondition() == null ? 0 : conditionParam.getGradetimeYearCondition());

                if (insertParams.get(i).getGradeType().equals(GradeTypeEnum.DEGRADE.getCode())) {
                    condition.setDegradeTimeCondition(conditionParam.getTimeCondition());
                    condition.setDegradeCondition(conditionParam.getGradeCondition());

                    condition.setUpgradeTimeCondition(0);
                    condition.setUpgradeCondition(0);
                } else {
                    condition.setUpgradeTimeCondition(conditionParam.getTimeCondition());
                    condition.setUpgradeCondition(conditionParam.getGradeCondition());

                    condition.setDegradeTimeCondition(0);
                    condition.setDegradeCondition(0);
                }

                insertConditions.add(condition);
            }
            maps.put(i, insertConditions);
        }
    }

}
