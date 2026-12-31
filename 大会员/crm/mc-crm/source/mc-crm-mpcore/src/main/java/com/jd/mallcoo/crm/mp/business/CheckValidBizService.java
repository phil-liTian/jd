package com.jd.mallcoo.crm.mp.business;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.OrganizeTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.repository.OrganizeRepository;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.crm.pojo.Organize;
import com.jd.mallcoo.crm.pojo.Project;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;

/**
 * @author YUANCHENGMAN
 * @date 2020-11-03
 */
@Service
public class CheckValidBizService {

    @Resource
    private OrganizeRepository organizeRepository;

    @Resource
    private ProjectRepository projectRepository;

    public void checkOrganizeValid(@NotNull Long groupId, Long projectId) {
        if (projectId == null) {
            return;
        }

        Organize organize = organizeRepository.selectById(groupId);
        if (organize == null || organize.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS);
        }

        Project project = projectRepository.selectById(projectId);
        if (project == null || project.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS);
        }

        // OrganizeTypeEnum.MEMBER_OR_BONUS 的集团在项目层不支持编辑
        if (organize.getBusinessPoolType().equals(OrganizeTypeEnum.MEMBER_OR_BONUS.getCode())) {
            throw new BizException(MpBizCodeEnum.CANNOT_UPDATE_ON_PROJECT_LEVEL);
        }
    }
}
