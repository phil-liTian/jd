package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.contract.request.BonusRule.GetBonusRuleSettingRequest;
import com.jd.mallcoo.crm.mp.contract.request.BonusRule.UpdateRuleSettingRequest;
import com.jd.mallcoo.crm.mp.contract.request.BonusRule.UpgradeBonusRuleSettingRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.BonusRuleSettingDTO;
import com.jd.mallcoo.crm.mp.objmapping.BonusRuleMapping;
import com.jd.mallcoo.crm.mp.repository.BonusRuleSettingRepository;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.crm.pojo.BonusRuleSetting;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.math.BigDecimal;

/**
 * 消费积分全局配置
 *
 * @author gelian
 * @date 2020/9/16 16:18
 */
@Service
public class BonusRuleSettingService {

    @Resource
    private BonusRuleSettingRepository bonusRuleSettingRepository;

    @Resource
    private ProjectRepository projectRepository;

    /**
     * 获取指定项目对应的消费积分全局配置
     *
     * @param request
     * @return
     */
    public BizResult<BonusRuleSettingDTO> getDetail(GetBonusRuleSettingRequest request) {
        BonusRuleSetting ruleSetting = bonusRuleSettingRepository.selectByProject(request.getGroupId(), request.getProjectId());
        BonusRuleSettingDTO ruleSettingDTO = BonusRuleMapping.INSTANCE.toBonusRuleSettingDTO(ruleSetting);
        return new BizResult<>(ruleSettingDTO);
    }

    /**
     * 编辑全局配置
     *
     * @param request
     * @return
     */
    public BizResult updateRuleSetting(UpdateRuleSettingRequest request) {
        BizResult result = new BizResult();

        if (request.getMaxMultple() == null) {
            request.setMaxMultple(0);
        }
        if (request.getExtraMaxBonus() == null) {
            request.setExtraMaxBonus(new BigDecimal(0));
        }

        boolean dataResult = false;
        BonusRuleSetting ruleSetting = bonusRuleSettingRepository.selectByProject(request.getGroupId(), request.getProjectId());
        if (ruleSetting != null) {
            dataResult = update(request, ruleSetting.getId());
        } else {
            dataResult = insert(request);
        }

        if (!dataResult) {
            result.setBizCode(BizCodeEnum.FAIL.getCode());
        }
        ;
        return result;
    }

    /**
     * 新增全局配置
     *
     * @param request
     * @return
     */
    private boolean insert(UpdateRuleSettingRequest request) {
        BonusRuleSetting ruleSetting = new BonusRuleSetting();
        ruleSetting.setGroupId(request.getGroupId());
        ruleSetting.setBonusPoolId(projectRepository.selectBonusPoolIdByProjectId(request.getProjectId()));
        ruleSetting.setProjectId(request.getProjectId());
        ruleSetting.setExtraMaxBonus(request.getExtraMaxBonus());
        ruleSetting.setMaxMultple(request.getMaxMultple());

        return bonusRuleSettingRepository.insert(ruleSetting);
    }

    private boolean update(UpdateRuleSettingRequest request, Long id) {
        BonusRuleSetting ruleSetting = new BonusRuleSetting();
        ruleSetting.setId(id);
        ruleSetting.setExtraMaxBonus(request.getExtraMaxBonus());
        ruleSetting.setMaxMultple(request.getMaxMultple());

        return bonusRuleSettingRepository.updateById(ruleSetting);
    }

    public BizResult<?> upgradeBonusRuleSetting(UpgradeBonusRuleSettingRequest request) {
        Project project = projectRepository.getById(request.getProjectId());
        if (project == null || project.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
            return new BizResult<>(MpBizCodeEnum.PROJECT_NOT_EXISTS);
        }

        BonusRuleSetting bonusRuleSetting = bonusRuleSettingRepository.selectByProject(project.getGroupId(), project.getId());
        if (bonusRuleSetting == null) {
            bonusRuleSetting = new BonusRuleSetting();
            bonusRuleSetting.setGroupId(project.getGroupId());
            bonusRuleSetting.setBonusPoolId(project.getBonusPoolId());
            bonusRuleSetting.setProjectId(project.getId());
        }
        bonusRuleSetting.setActivityRulesVersion(2);

        bonusRuleSettingRepository.saveOrUpdate(bonusRuleSetting);
        return new BizResult<>();
    }
}
