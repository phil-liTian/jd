package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.domain.OrganizeProjectSetting;
import com.jd.mallcoo.crm.mp.repository.BusinessPoolRepository;
import com.jd.mallcoo.crm.mp.repository.OrganizeRepository;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.crm.pojo.BusinessPool;
import com.jd.mallcoo.crm.pojo.Organize;
import com.jd.mallcoo.crm.pojo.Project;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;

/**
 * 基础配置
 *
 * @author YUANCHENGMAN
 * @date 2020-09-08
 */
@Service
public class SettingService {

    @Resource
    private OrganizeRepository organizeRepository;

    @Resource
    private ProjectRepository projectRepository;

    @Resource
    private BusinessPoolRepository businessPoolRepository;

    /**
     * 查询集团和项目的基础信息
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @return
     */
    public OrganizeProjectSetting getOrganizeProjectSetting(Long groupId, Long projectId) {
        if (groupId == null && projectId == null) {
            return null;
        }

        OrganizeProjectSetting setting = new OrganizeProjectSetting();

        if (projectId != null) {
            Project project = projectRepository.selectById(projectId);
            if (project == null) {
                throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS.getCode(), MpBizCodeEnum.PROJECT_NOT_EXISTS.getDesc());
            }

            groupId = project.getGroupId();

            setting.setProjectId(projectId);
            setting.setProjectName(project.getPjName());
            setting.setIsTest(project.getIsTest());
            setting.setProjectType(project.getProjectType());
            setting.setMemberPoolId(project.getMemberPoolId());
            setting.setBonusPoolId(project.getBonusPoolId());

            if (project.getMemberPoolId() > 0) {
                BusinessPool businessPool = businessPoolRepository.selectById(project.getMemberPoolId());
                setting.setMemberPoolName(businessPool == null ? null : businessPool.getName());
            }
            if (project.getBonusPoolId() > 0) {
                BusinessPool businessPool = businessPoolRepository.selectById(project.getBonusPoolId());
                setting.setBonusPoolName(businessPool == null ? null : businessPool.getName());
            }
        }

        if (groupId != null) {
            Organize organize = organizeRepository.selectById(groupId);
            if (organize == null) {
                throw new BizException(MpBizCodeEnum.GROUP_NOT_EXIST.getCode(), MpBizCodeEnum.GROUP_NOT_EXIST.getDesc());
            }

            setting.setGroupId(groupId);
            setting.setGroupName(organize.getName());
            setting.setBusinessPoolType(organize.getBusinessPoolType());
            setting.setIsEmpty(organize.getIsEmpty());
            setting.setIsMultiProject(organize.getIsMultiProject());
        }

        return setting;
    }

}
