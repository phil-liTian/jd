package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.GradeTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.business.CheckValidBizService;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberUpRemindRuleSubDTO;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.objmapping.MemberUpdeRemindSettingMapping;
import com.jd.mallcoo.crm.mp.repository.BusinessPoolRepository;
import com.jd.mallcoo.crm.mp.repository.GradeChangeRuleRepository;
import com.jd.mallcoo.crm.mp.repository.MemberCardConfigRepository;
import com.jd.mallcoo.crm.mp.repository.MemberUpdeRemindSettingRepository;
import com.jd.mallcoo.crm.pojo.BusinessPool;
import com.jd.mallcoo.crm.pojo.MemberCardConfig;
import com.jd.mallcoo.crm.pojo.MemberUpdeRemindSetting;
import com.jd.mallcoo.crm.pojo.json.MallCardUpRemindRuleSetting;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.util.*;
import java.util.stream.Collectors;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-09
 */
@Service
public class MemberUpdeRemindSettingService {

    @Resource
    private MemberUpdeRemindSettingRepository memberUpdeRemindSettingRepository;

    @Resource
    private GradeChangeRuleRepository gradeChangeRuleRepository;

    @Resource
    private MemberCardConfigRepository memberCardConfigRepository;

    @Resource
    private BusinessPoolRepository businessPoolRepository;

    @Resource
    private CheckValidBizService checkValidBizService;

    /**
     * 查询会员池的升降级预提醒设置
     *
     * @param memberPoolId 会员池id
     * @return
     */
    public MemberUpdeRemindSettingWrapper getByMemberPoolId(@NotNull Long memberPoolId) {
        BusinessPool memberPool = businessPoolRepository.selectById(memberPoolId);
        if (memberPool == null) {
            throw new BizException(MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS.getCode(), MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS.getDesc());
        }

        List<GradeChangeRuleWrapper> rules = gradeChangeRuleRepository.selectByMemberPoolId(memberPoolId);
        List<GradeChangeRuleWrapper> upRules = rules.stream().filter(t -> t.getGradeType().equals(GradeTypeEnum.UPGRADE.getCode())).collect(Collectors.toList());
        List<MemberCardConfig> memberCardConfigs = memberCardConfigRepository.selectByBusinessPoolId(memberPoolId, BizStatusEnum.NORMAL.getCode());

        MemberUpdeRemindSettingWrapper result = null;
        MemberUpdeRemindSetting setting = memberUpdeRemindSettingRepository.selectByBusinessPoolId(memberPoolId);
        if (setting == null) {
            setting = new MemberUpdeRemindSetting();
            setting.setGroupId(memberPool.getGroupId());
            setting.setMemberPoolId(memberPoolId);
            setting.setDeRemindRuleList(new ArrayList<>());
        }
        result = MemberUpdeRemindSettingMapping.INSTANCE.toWrapper(setting);

        List<MallCardUpRemindRuleSetting> upRemindRuleSettings = Optional.ofNullable(setting.getUpRemindRuleList()).orElse(new ArrayList<>());

        List<MallCardUpRemindRuleSettingWrapper> childs = new ArrayList<>();

        for (GradeChangeRuleWrapper rule : upRules) {
            List<GradeConditionSimple> gradeConditions = rule.getGradeConditions();
            if (gradeConditions.isEmpty()) {
                continue;
            }

            MemberCardConfig currentConfig = memberCardConfigs.stream().filter(t -> t.getId().equals(rule.getCurrentMccId())).findFirst().orElse(new MemberCardConfig());
            MemberCardConfig positionConfig = memberCardConfigs.stream().filter(t -> t.getId().equals(rule.getPositionMccId())).findFirst().orElse(new MemberCardConfig());

            MallCardUpRemindRuleSettingWrapper wrapper = new MallCardUpRemindRuleSettingWrapper();
            wrapper.setRuleId(rule.getId());
            wrapper.setCurrentMccId(rule.getCurrentMccId());
            wrapper.setCurrentMccTitle(currentConfig.getTitle());
            wrapper.setPositionMccId(rule.getPositionMccId());
            wrapper.setPositionMccTitle(positionConfig.getTitle());
            List<MemberUpRemindRuleSubDTO> subConditions = new ArrayList<>();
            for (GradeConditionSimple gradeCondition : gradeConditions) {
                MemberUpRemindRuleSubDTO subCondition = new MemberUpRemindRuleSubDTO();
                subCondition.setTimeCondition(gradeCondition.getUpgradeTimeCondition());
                subCondition.setGradeCondition(gradeCondition.getUpgradeCondition());
                subCondition.setConditionValue(gradeCondition.getConditionValue());
                subCondition.setGradetimeYearCondition(gradeCondition.getGradetimeYearCondition());

                Optional<MallCardUpRemindRuleSetting> currentUpRemindRuleSetting = upRemindRuleSettings.stream()
                        .filter(t -> rule.getId().equals(t.getRuleId())
                                && gradeCondition.getUpgradeTimeCondition().equals(t.getUpGradeTimeCondition())
                                && gradeCondition.getGradetimeYearCondition().equals(t.getGradeTimeYearCondition())
                                && gradeCondition.getConditionValue().compareTo(t.getConditionValue()) == 0
                                && gradeCondition.getUpgradeCondition().equals(t.getUpGradeCondition())).findFirst();

                subCondition.setPreRemindValue(currentUpRemindRuleSetting.isEmpty() ? null : currentUpRemindRuleSetting.get().getPreRemindValue());

                subConditions.add(subCondition);
            }
            wrapper.setSubConditions(subConditions);
            wrapper.setConditionType(rule.getConditionType());
            childs.add(wrapper);
        }

        result.setUpRemindRuleList(childs);
        return result;
    }

    /**
     * 新增或更新升降级预提醒规则设置
     *
     * @param groupId
     * @param projectId
     * @param param     新增或更新参数
     * @return
     */
    public boolean insertOrUpdate(@NotNull Long groupId, Long projectId, MemberUpdeRemindSettingUpdateParam param) {
        checkValidBizService.checkOrganizeValid(groupId, projectId);
        checkParam(param);

        MemberUpdeRemindSetting setting = MemberUpdeRemindSettingMapping.INSTANCE.toEntity(param);

        // 更新
        if (setting.getId() != null && setting.getId() > 0) {
            MemberUpdeRemindSetting originSetting = memberUpdeRemindSettingRepository.selectById(param.getId());
            if (originSetting == null || originSetting.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
                throw new BizException(MpBizCodeEnum.MEMBER_UPDE_REMIND_SETTING_NOT_EXISTS);
            }

            memberUpdeRemindSettingRepository.updateById(setting);
            return true;
        }

        // 新增
        MemberUpdeRemindSetting originSetting = memberUpdeRemindSettingRepository.selectByBusinessPoolId(setting.getMemberPoolId());
        if (originSetting != null && originSetting.getBizStatus().equals(BizStatusEnum.NORMAL.getCode())) {
            throw new BizException(MpBizCodeEnum.MEMBER_UPDE_REMIND_SETTING_ALREADY_EXISTS);
        }

        memberUpdeRemindSettingRepository.insert(setting);

        return true;
    }

    private void checkParam(MemberUpdeRemindSettingUpdateParam param) {
        if (param.getUpRemindSwitch().equals(1)) {
            if (CollectionUtils.isEmpty(param.getUpRemindRuleList()) ||
                    param.getUpRemindRuleList().stream().allMatch(t -> t.getPreRemindValue() == null || t.getPreRemindValue().compareTo(BigDecimal.ZERO) < 1)) {
                throw new BizException(MpBizCodeEnum.MEMBER_UP_REMIND_PRE_REMIND_VALUE_CANNOT_BE_NULL);
            }

            List<MemberUpRemindRule> rules = param.getUpRemindRuleList();
            // getPreRemindValue 必须小于 getConditionValue
            if (rules.stream().anyMatch(t -> t.getPreRemindValue() != null && t.getConditionValue() != null
                    && t.getPreRemindValue().compareTo(t.getConditionValue()) >= 0)) {
                throw new BizException(MpBizCodeEnum.MEMBER_UP_REMIND_PRE_REMIND_VALUE_MUST_BE_LESS_THAN_REAL_VALUE);
            }
        }

        if (param.getDeRemindSwitch().equals(1)) {
            if (CollectionUtils.isEmpty(param.getDeRemindRuleList()) ||
                    param.getDeRemindRuleList().stream().anyMatch(t -> t.getDayNum() == null || t.getDayNum() == 0)) {
                throw new BizException(MpBizCodeEnum.MEMBER_DE_REMIND_RULE_CANNOT_BE_NULL);
            }

            int size = param.getDeRemindRuleList().stream().collect(
                    Collectors.collectingAndThen(Collectors.toCollection(() -> new TreeSet<>(Comparator.comparing(o -> o.getDayNum() + ";" + o.getTimes().toString()))), ArrayList::new)).size();
            if (size != param.getDeRemindRuleList().size()) {
                throw new BizException(MpBizCodeEnum.MEMBER_DE_REMIND_RULE_REPEATED);
            }
        }
    }
}
