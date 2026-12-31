package com.jd.paas.custom.mp.core.service;

import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.EmployeeRelationStatusEnum;
import com.jd.paas.custom.common.enums.EnterpriseArchiveStatusEnum;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.mp.core.repository.mongo.enterprise.EnterpriseEmployeeRelationRepository;
import com.jd.paas.custom.mp.core.repository.mongo.enterprise.EnterpriseRepository;
import com.jd.paas.custom.mp.contract.request.enterprise.AddEnterpriseEmployeeRelationRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EditEnterpriseEmployeeRelationRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseEmployeeRelationListRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.MarkEmployeeRelationResignRequest;
import com.jd.paas.custom.mp.contract.response.dto.enterprise.EnterpriseEmployeeRelationDTO;
import com.jd.paas.custom.pojo.mongo.enterprise.Enterprise;
import com.jd.paas.custom.pojo.mongo.enterprise.EnterpriseEmployeeRelation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.HashMap;
import java.util.Map;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc B端企业管理-企业员工关系服务
 */
@Service
public class EnterpriseEmployeeService {

    @Autowired
    private EnterpriseEmployeeRelationRepository employeeRelationRepository;

    @Autowired
    private EnterpriseRepository enterpriseRepository;

    @Autowired
    private EnterpriseService enterpriseService;

    /**
     * 员工关系列表
     */
    public BizResult<Pager<EnterpriseEmployeeRelationDTO>> list(EnterpriseEmployeeRelationListRequest request) {
        if (request.getEnterpriseId() == null || request.getEnterpriseId() <= 0) {
            throw new BizException("企业ID不能为空");
        }
        // 关系状态：未传默认在职；显式传 0 表示不限（在职+非企业员工）
        if (request.getRelationStatus() == null) {
            request.setRelationStatus(EmployeeRelationStatusEnum.ACTIVE.getCode());
        }
        Pager<EnterpriseEmployeeRelation> page = employeeRelationRepository.findPage(request, request.getEnterpriseId());
        Pager<EnterpriseEmployeeRelationDTO> result = new Pager<>(
                page.getPageIndex(), page.getPageSize(), page.getTotalCount(),
                ModelConverterUtil.toVos(page.getData(), EnterpriseEmployeeRelationDTO.class));
        return BizResultUtil.success(result);
    }

    /**
     * 新增员工关系（不匹配用户中心；同企业同手机号在职不可重复）
     */
    public BizResult add(AddEnterpriseEmployeeRelationRequest request) {
        Enterprise enterprise = enterpriseRepository.findById(request.getEnterpriseId());
        if (enterprise == null) {
            throw new BizException("企业档案不存在");
        }
        if (enterprise.getArchiveStatus() != null
                && enterprise.getArchiveStatus() == EnterpriseArchiveStatusEnum.INACTIVE.getCode()) {
            throw new BizException("企业档案已失效，不可新增员工关系");
        }
        Long groupId = enterpriseService.resolveGroupId(request.getMallId(), request.getGroupId());

        // 同企业同手机号在职校验
        EnterpriseEmployeeRelation dup = employeeRelationRepository.findActiveByEnterpriseAndMobile(
                enterprise.getId(), request.getMobile());
        if (dup != null) {
            throw new BizException("该用户已为本企业在职员工");
        }

        EnterpriseEmployeeRelation relation = new EnterpriseEmployeeRelation();
        relation.setGroupId(groupId);
        relation.setEnterpriseId(enterprise.getId());
        relation.setMobile(request.getMobile());
        relation.setUserName(request.getUserName());
        relation.setEmployeeNo(request.getEmployeeNo());
        relation.setPosition(request.getPosition());
        relation.setEntryTime(request.getEntryTime());
        relation.setRelationStatus(EmployeeRelationStatusEnum.ACTIVE.getCode());
        ServiceUtil.defaultVal(relation);
        EnterpriseEmployeeRelation saved = employeeRelationRepository.saveEntity(relation);
        if (saved == null) {
            throw new BizException("新增员工关系失败");
        }
        return BizResultUtil.success(saved.getId());
    }

    /**
     * 编辑员工关系（不可修改手机号）
     */
    public BizResult edit(EditEnterpriseEmployeeRelationRequest request) {
        EnterpriseEmployeeRelation relation = employeeRelationRepository.findById(request.getId());
        if (relation == null) {
            throw new BizException("员工关系不存在");
        }
        if (!relation.getEnterpriseId().equals(request.getEnterpriseId())) {
            throw new BizException("企业ID与员工关系不匹配");
        }
        CMSUserDTO currentUser = ServiceUtil.currentUser();
        Map<String, Object> fields = new HashMap<>();
        fields.put("userName", request.getUserName());
        fields.put("employeeNo", request.getEmployeeNo());
        fields.put("position", request.getPosition());
        fields.put("entryTime", request.getEntryTime());
        employeeRelationRepository.updateRelationFields(request.getId(), fields, currentUser.getId(), currentUser.getName());
        return BizResultUtil.success();
    }

    /**
     * 标记为非企业员工（二次确认；已是非企业员工不可重新启用）
     */
    public BizResult markResigned(MarkEmployeeRelationResignRequest request) {
        EnterpriseEmployeeRelation relation = employeeRelationRepository.findById(request.getId());
        if (relation == null) {
            throw new BizException("员工关系不存在");
        }
        if (!relation.getEnterpriseId().equals(request.getEnterpriseId())) {
            throw new BizException("企业ID与员工关系不匹配");
        }
        if (relation.getRelationStatus() != null
                && relation.getRelationStatus() == EmployeeRelationStatusEnum.RESIGNED.getCode()) {
            throw new BizException("该员工已为非企业员工，不可重复操作；如需重新绑定请新增员工关系");
        }
        CMSUserDTO currentUser = ServiceUtil.currentUser();
        boolean ok = employeeRelationRepository.markResigned(request.getId(), currentUser.getId(), currentUser.getName());
        if (!ok) {
            throw new BizException("标记离职失败");
        }
        return BizResultUtil.success();
    }
}
