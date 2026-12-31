package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.request.MemberFreezeReasonConfigCreateRequest;
import com.jd.mallcoo.crm.mp.contract.request.MemberFreezeReasonConfigUpdateBizStatusRequest;
import com.jd.mallcoo.crm.mp.contract.request.MemberFreezeReasonConfigUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberFreezeReasonConfigDTO;
import com.jd.mallcoo.crm.mp.objmapping.MemberFreezeReasonConfigMapping;
import com.jd.mallcoo.crm.mp.repository.MemberFreezeReasonConfigRepository;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.crm.pojo.MemberFreezeReasonConfig;
import com.jd.mallcoo.crm.pojo.Project;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-12-02
 */
@Service
public class MemberFreezeReasonConfigService {
    @Autowired
    private ProjectRepository projectRepository;
    @Autowired
    private MemberFreezeReasonConfigRepository memberFreezeReasonConfigRepository;

    public void insert(MemberFreezeReasonConfigCreateRequest request) {
        Project project = checkProject(request.getProjectId());

        //按冻结原因判重
        MemberFreezeReasonConfig entity = memberFreezeReasonConfigRepository.getByReason(request.getProjectId(), request.getReason());
        if (entity != null) {
            throw new BizException(MpBizCodeEnum.MEMBER_FREEZE_REASON_CONFIG_ALREADY_EXIST);
        }

        entity = new MemberFreezeReasonConfig();
        entity.setGroupId(project.getGroupId());
        entity.setProjectId(project.getId());
        entity.setReason(request.getReason());

        memberFreezeReasonConfigRepository.insert(entity);
    }

    public void update(MemberFreezeReasonConfigUpdateRequest request) {
        MemberFreezeReasonConfig entity = memberFreezeReasonConfigRepository.getById(request.getId());
        if (entity == null || entity.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            throw new BizException(MpBizCodeEnum.MEMBER_FREEZE_REASON_CONFIG_NOT_EXIST);
        }

        //按冻结原因判重
        MemberFreezeReasonConfig oldEntity = memberFreezeReasonConfigRepository.getByReason(entity.getProjectId(), request.getReason());
        if (oldEntity != null && !entity.getReason().equals(oldEntity.getReason())) {
            throw new BizException(MpBizCodeEnum.MEMBER_FREEZE_REASON_CONFIG_ALREADY_EXIST);
        }

        entity.setReason(request.getReason());
        memberFreezeReasonConfigRepository.updateById(entity);
    }

    public void updateBizStatus(MemberFreezeReasonConfigUpdateBizStatusRequest request) {
        MemberFreezeReasonConfig entity = memberFreezeReasonConfigRepository.getById(request.getId());
        if (entity == null) {
            throw new BizException(MpBizCodeEnum.MEMBER_FREEZE_REASON_CONFIG_NOT_EXIST);
        }

        entity.setBizStatus(request.getBizStatus());
        memberFreezeReasonConfigRepository.updateById(entity);
    }

    public List<MemberFreezeReasonConfigDTO> getList(Long projectId) {
        checkProject(projectId);
        List<MemberFreezeReasonConfig> list = memberFreezeReasonConfigRepository.getList(projectId);
        return MemberFreezeReasonConfigMapping.INSTANCE.toDTOList(list);
    }

    private Project checkProject(Long projectId) {
        Project project = projectRepository.getById(projectId);
        if (project == null || project.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            throw new BizException(BizCodeEnum.PROJECT_NOT_EXIST);
        }
        return project;
    }
}
