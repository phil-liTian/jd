package com.jdd.mallcoo.crm.risk.control.mp.service;

import com.google.common.collect.Lists;

import java.time.LocalDateTime;

import com.jdd.mallcoo.crm.risk.control.code.BizCodeEnum;
import com.jdd.mallcoo.crm.risk.control.entity.Project;
import com.jdd.mallcoo.crm.risk.control.entity.RiskSetting;
import com.jdd.mallcoo.crm.risk.control.mp.objmapping.RiskSettingMapping;
import com.jdd.mallcoo.crm.risk.control.mp.repository.RiskSettingRepository;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.ProjectDataService;
import com.jdd.mallcoo.risk.control.common.exception.BizException;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskSettingInsertOrUpdateRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskSettingDTO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.validation.constraints.NotNull;
import java.util.Optional;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Service
public class RiskSettingService {
    @Autowired
    private RiskSettingRepository riskSettingRepository;

    @Autowired
    private ProjectDataService projectDataService;

    public RiskSettingDTO getByGroupIdProjectId(Long groupId, Long projectId) {
        if (groupId == null && projectId == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "集团Id和项目Id不能同时为空");
        }
        if (projectId != null && projectId > 0L) {
            Project project = projectDataService.getById(projectId);
            if (project == null) {
                throw new BizException(BizCodeEnum.PROJECT_NOT_EXIST);
            }
            groupId = project.getGroupId();
        }
        if (projectId == null) {
            projectId = 0L;
        }
        if (projectId > 0) { //当为项目层的时候，要判断集团层是否开启允许项目使用独立配置，如果允许着可以改，否则不能改；
            RiskSetting group_RiskSetting = riskSettingRepository.getByGroupId(groupId, 0L);
            RiskSetting riskSetting = riskSettingRepository.getByGroupId(groupId, projectId);
            var res = RiskSettingMapping.INSTANCE.toDTO(riskSetting);
            Integer group_projectAloneSetting = (group_RiskSetting == null || (group_RiskSetting != null && group_RiskSetting.getProjectAloneSetting().equals(1))) ? 1 : 0;
            Integer group_ProjectAddSubRules = (group_RiskSetting == null || (group_RiskSetting != null && group_RiskSetting.getProjectAddSubRules().equals(1))) ? 1 : 0;
            if (res == null) {
                res = new RiskSettingDTO();
                res.setGroupId(groupId);
                res.setBonusLimitSetting(0);
                res.setBonusRiskSetting(0);
                res.setBlackRuleList(Lists.newArrayList());
                res.setBlackRefuseRuleList(Lists.newArrayList());
                res.setWhiteRuleList(Lists.newArrayList());
                res.setProjectAloneSetting(0);
                res.setParentProjectAloneSetting(1);
                res.setParentBonusRiskSetting(0);
                res.setCreaterId(0L);
                res.setCreater("");
                res.setCreateTime(LocalDateTime.now());
                res.setUpdaterId(0L);
                res.setUpdater("");
                res.setUpdateTime(LocalDateTime.now());
                res.setBizStatus(1);
                res.setIsDelete(0);
                res.setConsBonusLimitSetting(0);
                //res.setProjectAddSubRules(1);
                res.setParentProjectAddSubRules(1);

                if (group_RiskSetting != null) {
                    // res.setProjectAddSubRules(group_RiskSetting.getProjectAddSubRules());
                    res.setBonusLimitSetting(group_RiskSetting.getBonusLimitSetting());
                    res.setBonusRiskSetting(group_RiskSetting.getBonusRiskSetting());
                    res.setBlackRuleList(group_RiskSetting.getBlackRuleList());
                    res.setBlackRefuseRuleList(group_RiskSetting.getBlackRefuseRuleList());
                    res.setWhiteRuleList(group_RiskSetting.getWhiteRuleList());
                }
                res.setProjectAddSubRules(group_projectAloneSetting);
            }

            res.setParentProjectAloneSetting(group_projectAloneSetting);
            res.setParentProjectAddSubRules(group_ProjectAddSubRules);
            res.setParentBonusRiskSetting(group_RiskSetting == null ? 0 : group_RiskSetting.getBonusRiskSetting());
            res.setParentConsBonusLimitSetting(group_RiskSetting == null ? 0 : group_RiskSetting.getConsBonusLimitSetting());
            return res;
        } else {
            RiskSetting riskSetting = riskSettingRepository.getByGroupId(groupId, 0L);
            var res = RiskSettingMapping.INSTANCE.toDTO(riskSetting);
            if (res == null) {
                res = new RiskSettingDTO();
                res.setGroupId(groupId);
                res.setBonusLimitSetting(0);
                res.setBonusRiskSetting(0);
                res.setBlackRuleList(Lists.newArrayList());
                res.setBlackRefuseRuleList(Lists.newArrayList());
                res.setWhiteRuleList(Lists.newArrayList());
                res.setProjectAloneSetting(1);
                res.setConsBonusLimitSetting(0);
                res.setParentProjectAloneSetting(1);
                res.setParentProjectAddSubRules(1);
                res.setParentBonusRiskSetting(0);
                res.setCreaterId(0L);
                res.setCreater("");
                res.setCreateTime(LocalDateTime.now());
                res.setUpdaterId(0L);
                res.setUpdater("");
                res.setUpdateTime(LocalDateTime.now());
                res.setBizStatus(1);
                res.setIsDelete(0);
                res.setProjectAddSubRules(1);
            }
            res.setParentProjectAddSubRules(1);
            res.setParentProjectAloneSetting(1);
            res.setParentBonusRiskSetting(0);
            res.setParentConsBonusLimitSetting(0);
            return res;
        }

    }

    /**
     * 新增或更新风控基础设置
     *
     * @param request
     * @return
     */
    public boolean insertOrUpdateRiskSetting(@NotNull RiskSettingInsertOrUpdateRequest request) {
        if (request.getGroupId() == null && request.getProjectId() == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "集团ID和项目ID不能同时为空");
        }
        if (request.getProjectId() != null && request.getProjectId() > 0L) {
            Project project = Optional.ofNullable(projectDataService.getById(request.getProjectId()))
                    .orElseThrow(() -> new BizException(BizCodeEnum.PROJECT_NOT_EXIST));
            request.setGroupId(project.getGroupId());
        }
        if (request.getProjectId() == null) {
            request.setProjectId(0L);
        }

        RiskSetting riskSetting = RiskSettingMapping.INSTANCE.toEntity(request);
        if (riskSetting.getConsBonusLimitSetting() == null) {
            riskSetting.setConsBonusLimitSetting(0);
        }

        if (request.getProjectId() > 0) {
            //当为项目层的时候，要判断集团层是否开启允许项目使用独立配置，如果允许着可以改，否则不能改；
            RiskSetting group_RiskSetting = riskSettingRepository.getByGroupId(request.getGroupId(), 0L);
//            Integer group_projectAloneSetting = (group_RiskSetting == null || (group_RiskSetting != null && group_RiskSetting.getProjectAloneSetting().equals(1))) ? 1 : 0;
//            Integer group_projectAddSubRules = (group_RiskSetting == null || (group_RiskSetting != null && group_RiskSetting.getProjectAddSubRules().equals(1))) ? 1 : 0;
            RiskSetting oldRiskSetting = riskSettingRepository.getByGroupId(request.getGroupId(), request.getProjectId());
//            if (group_projectAloneSetting.equals(1)) {
//
//            }
            if (group_RiskSetting == null) {
                riskSetting.setProjectAddSubRules(1);
            } else {
                riskSetting.setProjectAddSubRules(group_RiskSetting.getProjectAddSubRules());
            }

            // insert
            if (oldRiskSetting == null) {
                return riskSettingRepository.insert(riskSetting);
            }
            // update
            riskSetting.setId(oldRiskSetting.getId());
            return riskSettingRepository.updateById(riskSetting);
        } else {

            RiskSetting oldRiskSetting = riskSettingRepository.getByGroupId(request.getGroupId(), 0L);
            // insert
            if (oldRiskSetting == null) {
                return riskSettingRepository.insert(riskSetting);
            }

            // update
            riskSetting.setId(oldRiskSetting.getId());
            return riskSettingRepository.updateById(riskSetting);
        }
    }
}
