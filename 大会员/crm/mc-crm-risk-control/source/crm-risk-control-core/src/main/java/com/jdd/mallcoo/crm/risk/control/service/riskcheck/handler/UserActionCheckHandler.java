package com.jdd.mallcoo.crm.risk.control.service.riskcheck.handler;

import com.alibaba.fastjson.JSON;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBlacklistRule;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBlacklistRuleBusiness;
import com.jdd.mallcoo.crm.risk.control.entity.RiskSetting;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserRecord;
import com.jdd.mallcoo.crm.risk.control.enums.BonusActionEnum;
import com.jdd.mallcoo.crm.risk.control.enums.UserActionEnum;
import com.jdd.mallcoo.crm.risk.control.enums.UserRiskTypeEnum;
import com.jdd.mallcoo.crm.risk.control.repository.RiskBlacklistRuleBusinessRepository;
import com.jdd.mallcoo.crm.risk.control.repository.RiskBlacklistRuleRepository;
import com.jdd.mallcoo.crm.risk.control.service.riskcheck.RiskCheckParam;
import com.jdd.mallcoo.crm.risk.control.service.riskcheck.RiskCheckResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.annotation.Order;
import org.springframework.stereotype.Component;
import org.springframework.util.CollectionUtils;

import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 用户行为检查 handler
 *
 * @author yuanchengman
 * @date 2020-12-11
 */
@Component
@Order(1)
public class UserActionCheckHandler extends AbstractRiskCheckHandler {

    @Autowired
    protected RiskBlacklistRuleRepository riskBlacklistRuleRepository;

    @Override
    public RiskCheckResult handle(@NotNull RiskCheckResult result, @NotNull RiskCheckParam param, RiskUserRecord riskUserRecord, List<RiskBlacklistRule> userRiskBlacklistRuleList) {
        if (UserRiskTypeEnum.BLACK.getCode() == getUserRiskType(riskUserRecord).getCode()) {
            // 查询风控基础设置
            RiskSetting riskSetting = getRiskSetting(param.getGroupId(), 0L);

            Integer group_projectAloneSetting = (riskSetting == null || (riskSetting != null && riskSetting.getProjectAloneSetting().equals(1))) ? 1 : 0;
            Integer group_ProjectAddSubRules = (riskSetting == null || (riskSetting != null && riskSetting.getProjectAddSubRules().equals(1))) ? 1 : 0;
            if (riskSetting != null) {
                result.setConsBonusLimitSetting(riskSetting.getConsBonusLimitSetting());
            } else {
                result.setConsBonusLimitSetting(0);
            }

            RiskSetting riskSetting_project = getRiskSetting(param.getGroupId(), param.getProjectId());

            //region 赋值项目层setConsBonusLimitSetting
            if (group_projectAloneSetting.equals(1)) {
                //riskSetting_project = getRiskSetting(param.getGroupId(), param.getProjectId());
                if (riskSetting_project != null) {
                    if (riskSetting_project.getProjectAloneSetting().equals(1)) {
                        //riskSetting = riskSetting_project;
                        if (param.getLimitBonusRiskSetting() != null && param.getLimitBonusRiskSetting() != 0) {
                            result.setConsBonusLimitSetting(param.getConsBonusLimitSetting());
                        } else {
                            result.setConsBonusLimitSetting(riskSetting_project.getConsBonusLimitSetting());
                        }
                    }
                }
            }
            //endregion

            userRiskBlacklistRuleList = new ArrayList<>();

            List<RiskBlacklistRule> groupBlackList = riskBlacklistRuleRepository.getRiskBlacklistRuleByIds(param.getGroupId());
            if (!CollectionUtils.isEmpty(groupBlackList)) {
                userRiskBlacklistRuleList.addAll(groupBlackList);
            }
            if (group_ProjectAddSubRules == 1) {
                var projectBlackListIds = riskBlacklistRuleRepository.getRiskBlacklistRuleByIds(param.getGroupId(), param.getProjectId(), riskUserRecord.getRuleIds());
                if (!CollectionUtils.isEmpty(projectBlackListIds)) {
                    userRiskBlacklistRuleList.addAll(projectBlackListIds);
                }
            }


//            if (group_ProjectAddSubRules == 1) {
//                if (riskSetting_project == null) {
//                    riskSetting_project = getRiskSetting(param.getGroupId(), param.getProjectId());
//                }
//                if (riskSetting_project != null) {
//                    if (riskSetting_project.getProjectAddSubRules().equals(1)) {
//                        riskSetting = riskSetting_project;
//                    }
//                }
//            }
            LocalDateTime now = LocalDateTime.now();
            //RiskUserRecord riskUserRecord = geRiskUserRecord(param.getGroupId(), param.getUserId(), param.getMobile());
            boolean isBLACK = false;//是否需要黑名单判断
            if (riskUserRecord != null) {
                //判断是否在当前期内
                if (riskUserRecord.getStartTime() == null || riskUserRecord.getEndTime() == null) {
                    isBLACK = true;
                } else {
                    isBLACK = riskUserRecord.getStartTime().isBefore(now) && riskUserRecord.getEndTime().isAfter(now);
                }
            }
            boolean passed = true;
            if (isBLACK) {
                // 判断是否支持当前行为 （手动调整积分 不受黑名单规则限制）
                passed = riskSetting == null || !riskSetting.getBlackRuleList().contains(param.getUserAction().getCode()) || (param.getBonusAction() != null && BonusActionEnum.MANUAL.getCode() == param.getBonusAction());
                //允许项目单独配置
                if (group_ProjectAddSubRules == 1) {
                    if (passed) {
                        passed = riskSetting_project == null || !riskSetting_project.getBlackRuleList().contains(param.getUserAction().getCode()) || (param.getBonusAction() != null && BonusActionEnum.MANUAL.getCode() == param.getBonusAction());
                    }
                }
                //if (riskSetting_project != null && riskSetting_project.getProjectAddSubRules().intValue() == 1) {

                if (passed) {
                    if (!CollectionUtils.isEmpty(userRiskBlacklistRuleList)) {
                        if (param.getUserAction() == UserActionEnum.CONSUME) {
                            if (param.getBonusAction() != null) {
                                passed = checkConsume(riskUserRecord, param, userRiskBlacklistRuleList);
                            }
                        } else if (param.getUserAction() == UserActionEnum.BONUS_OTHER) {
                            if (param.getBonusAction() != null && BonusActionEnum.MANUAL.getCode() != param.getBonusAction()) {
                                passed = checkBonus(riskUserRecord, param, userRiskBlacklistRuleList);
                            }

                        } else if (param.getUserAction() == UserActionEnum.BONUS_USE) {
                            if (param.getBonusAction() != null && BonusActionEnum.MANUAL.getCode() != param.getBonusAction()) {
                                passed = checkBonus_use(riskUserRecord, param, userRiskBlacklistRuleList);
                            }
                        } else if (param.getUserAction() == UserActionEnum.REGISTER) {
                            passed = checkREGISTER(riskUserRecord, param, userRiskBlacklistRuleList);
                        }
                    }
                }

                //}

                result.setUserActionPassed(passed);

            } else {
                result.setUserActionPassed(true);
            }

            // 不支持当前行为，直接返回
            if (!passed) {
                result.setDesc("黑名单用户不允许" + param.getUserAction().getDesc());
                return handleNext(result, param, true, riskUserRecord, userRiskBlacklistRuleList);
            }
        } else {
            result.setUserActionPassed(true);
        }
        return handleNext(result, param, riskUserRecord, userRiskBlacklistRuleList);
    }

    //region 禁止消费积分
    private boolean checkConsume(RiskUserRecord riskUserRecord, RiskCheckParam param, List<RiskBlacklistRule> userRiskBlacklistRuleList) {
        if (param.getUserAction().getCode() != UserActionEnum.CONSUME.getCode()) {
            return true;
        }
        //List<Long> ruleIds = JSON.parseArray(riskUserRecord.getRuleIds(), Long.class);
        if (CollectionUtils.isEmpty(userRiskBlacklistRuleList)) {
            return true;
        }
        List<RiskBlacklistRule> riskBlacklistRuleByIdsList = userRiskBlacklistRuleList.stream().filter(f -> f.getBlackRuleList() == 2).collect(Collectors.toList());
        //riskBlacklistRuleRepository.getRiskBlacklistRuleByIdsList(riskUserRecord.getGroupId(), param.getProjectId(), ruleIds, 2);
        if (!CollectionUtils.isEmpty(riskBlacklistRuleByIdsList)) {
            for (var item : riskBlacklistRuleByIdsList) {
                if (item.getRuleType() == 1) {
                    RiskBlacklistRuleBusiness riskBlacklistRuleBusiness = riskBlacklistRuleBusinessRepository.getRiskBlacklistRuleBusiness(param.getGroupId(), param.getProjectId(), item.getId(), 1);
                    if (riskBlacklistRuleBusiness != null) {
                        return false;
                    }
                } else {
                    if (item.getProjectId() == null) {
                        item.setProjectId(0L);
                    }
                    if (param.getProjectId() == null) {
                        param.setProjectId(0L);
                    }
                    if (item.getProjectId().longValue() == param.getProjectId().longValue()) {
                        if (item.getApplyShop() == 1) {
                            if (StringUtils.isBlank(item.getCboList())) {
                                return false;
                            } else {
                                List<Integer> myCboList = JSON.parseArray(item.getCboList(), Integer.class);
                                if (CollectionUtils.isEmpty(myCboList)) {
                                    return false;
                                } else {
                                    if (myCboList.contains(param.getConsBonusOrigin())) {
                                        return false;
                                    }
                                }

                            }
                        } else if (item.getApplyShop() == 2) {
                            RiskBlacklistRuleBusiness riskBlacklistRuleBusiness = riskBlacklistRuleBusinessRepository.getRiskBlacklistRuleBusiness(param.getGroupId(), param.getCategoryId(), item.getId(), 2);
                            if (riskBlacklistRuleBusiness != (null)) {
                                if (StringUtils.isBlank(item.getCboList())) {
                                    return false;
                                } else {
                                    List<Integer> myCboList = JSON.parseArray(item.getCboList(), Integer.class);
                                    if (CollectionUtils.isEmpty(myCboList)) {
                                        return false;
                                    } else {
                                        if (myCboList.contains(param.getConsBonusOrigin())) {
                                            return false;
                                        }
                                    }
                                }
                            }
                        } else if (item.getApplyShop() == 3) {
                            RiskBlacklistRuleBusiness riskBlacklistRuleBusiness = riskBlacklistRuleBusinessRepository.getRiskBlacklistRuleBusiness(param.getGroupId(), param.getShopId(), item.getId(), 3);
                            if (riskBlacklistRuleBusiness != (null)) {
                                if (StringUtils.isBlank(item.getCboList())) {
                                    return false;
                                } else {
                                    List<Integer> myCboList = JSON.parseArray(item.getCboList(), Integer.class);
                                    if (CollectionUtils.isEmpty(myCboList)) {
                                        return false;
                                    } else {
                                        if (myCboList.contains(param.getConsBonusOrigin())) {
                                            return false;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        return true;
    }
    //endregion

    //region 禁止积分
    private boolean checkBonus(RiskUserRecord riskUserRecord, RiskCheckParam param, List<RiskBlacklistRule> userRiskBlacklistRuleList) {
        if (param.getUserAction().getCode() == UserActionEnum.CONSUME.getCode()) {
            return true;
        }
        if ((param.getBonus().compareTo(BigDecimal.ZERO) <= 0)) {
            return true;
        }

        //List<Long> ruleIds = JSON.parseArray(riskUserRecord.getRuleIds(), Long.class);
        if (CollectionUtils.isEmpty(userRiskBlacklistRuleList)) {
            return true;
        }
        List<RiskBlacklistRule> riskBlacklistRuleByIdsList = userRiskBlacklistRuleList.stream().filter(f -> f.getBlackRuleList() == 3).collect(Collectors.toList());
        //riskBlacklistRuleRepository.getRiskBlacklistRuleByIdsList(riskUserRecord.getGroupId(), param.getProjectId(), ruleIds, 3);
        if (!CollectionUtils.isEmpty(riskBlacklistRuleByIdsList)) {
            for (var item : riskBlacklistRuleByIdsList) {
                if (item.getRuleType() == 1) {
                    RiskBlacklistRuleBusiness riskBlacklistRuleBusiness = riskBlacklistRuleBusinessRepository.getRiskBlacklistRuleBusiness(param.getGroupId(), param.getProjectId(), item.getId(), 1);
                    if (riskBlacklistRuleBusiness != null) {
                        return false;
                    }
                } else {
                    if (item.getApplyRangeAddbonus() == 1) {
                        if (ADD_BONUS_ACTIVE.containsKey(param.getBonusAction())) {
                            return false;
                        }

                    } else if (item.getApplyRangeAddbonus() == 2) {
                        RiskBlacklistRuleBusiness riskBlacklistRuleBusiness = riskBlacklistRuleBusinessRepository.getRiskBlacklistRuleBusiness(param.getGroupId(), (long) param.getBonusAction(), item.getId(), 4);
                        if (riskBlacklistRuleBusiness != null) {
                            return false;
                        }
                    }
                }
            }
        }
        return true;
    }
    //endregion

    //region 禁止使用积分
    private boolean checkBonus_use(RiskUserRecord riskUserRecord, RiskCheckParam param, List<RiskBlacklistRule> userRiskBlacklistRuleList) {
        if (param.getUserAction().getCode() == UserActionEnum.CONSUME.getCode()) {
            return true;
        }
        if (param.getBonus().compareTo(BigDecimal.ZERO) > 0) {
            return true;
        }

        //List<Long> ruleIds = JSON.parseArray(riskUserRecord.getRuleIds(), Long.class);
        if (CollectionUtils.isEmpty(userRiskBlacklistRuleList)) {
            return true;
        }
        List<RiskBlacklistRule> riskBlacklistRuleByIdsList = userRiskBlacklistRuleList.stream().filter(f -> f.getBlackRuleList() == 4).collect(Collectors.toList());
        //riskBlacklistRuleRepository.getRiskBlacklistRuleByIdsList(riskUserRecord.getGroupId(), param.getProjectId(), ruleIds, 4);
        if (!CollectionUtils.isEmpty(riskBlacklistRuleByIdsList)) {
            for (var item : riskBlacklistRuleByIdsList) {
                if (item.getRuleType() == 1) {
                    RiskBlacklistRuleBusiness riskBlacklistRuleBusiness = riskBlacklistRuleBusinessRepository.getRiskBlacklistRuleBusiness(param.getGroupId(), param.getProjectId(), item.getId(), 1);
                    if (riskBlacklistRuleBusiness != null) {
                        return false;
                    }
                } else {
                    if (item.getApplyRangeUsebonus() == 1) {
                        if (USE_BONUS_ACTIVE.containsKey(param.getBonusAction())) {
                            return false;
                        }
                    } else if (item.getApplyRangeUsebonus() == 2) {
                        RiskBlacklistRuleBusiness riskBlacklistRuleBusiness = riskBlacklistRuleBusinessRepository.getRiskBlacklistRuleBusiness(param.getGroupId(), (long) param.getBonusAction(), item.getId(), 4);
                        if (riskBlacklistRuleBusiness != null) {
                            return false;
                        }
                    }
                }
            }
        }
        return true;
    }

    //endregion

    private boolean checkREGISTER(RiskUserRecord riskUserRecord, RiskCheckParam param, List<RiskBlacklistRule> userRiskBlacklistRuleList) {
        if (param.getUserId() == null) {
            param.setUserId(0L);
        }
        int limitMark = 1;
        if (param.getUserId().longValue() > 0 && StringUtils.isNotBlank(param.getMobile())) {
            limitMark = 3;
        } else if (param.getUserId().longValue() == 0 && StringUtils.isNotBlank(param.getMobile())) {
            limitMark = 2;
        } else if (param.getUserId().longValue() > 0 && StringUtils.isBlank(param.getMobile())) {
            limitMark = 1;
        } else {
            return true;
        }

//        List<Long> ruleIds = JSON.parseArray(riskUserRecord.getRuleIds(), Long.class);
        if (CollectionUtils.isEmpty(userRiskBlacklistRuleList)) {
            return true;
        }
        List<RiskBlacklistRule> riskBlacklistRuleByIdsList = userRiskBlacklistRuleList.stream().filter(f -> f.getBlackRuleList() == 1).collect(Collectors.toList());

        //riskBlacklistRuleRepository.getRiskBlacklistRuleByIdsList(riskUserRecord.getGroupId(), param.getProjectId(), ruleIds, 1);
        if (!CollectionUtils.isEmpty(riskBlacklistRuleByIdsList)) {
            for (var item : riskBlacklistRuleByIdsList) {
                if (StringUtils.isNotBlank(item.getLimitMark())) {
                    List<Integer> myLimitMark = JSON.parseArray(item.getLimitMark(), Integer.class);
                    if (!CollectionUtils.isEmpty(myLimitMark)) {
                        if (limitMark == 3) {
                            return false;
                        } else {
                            if (myLimitMark.contains(limitMark)) {
                                return false;
                            }
                        }
                    }
                }

            }
        }
        return true;
    }
}
