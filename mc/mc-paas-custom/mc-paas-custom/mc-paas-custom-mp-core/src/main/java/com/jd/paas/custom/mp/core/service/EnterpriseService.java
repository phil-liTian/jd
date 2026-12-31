package com.jd.paas.custom.mp.core.service;

import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.CommonEnum;
import com.jd.paas.custom.common.enums.EnterpriseArchiveStatusEnum;
import com.jd.paas.custom.common.enums.EnterpriseBlackFlagEnum;
import com.jd.paas.custom.common.enums.EnterpriseLevelChangeSourceEnum;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.mp.core.client.mall2.MallApi;
import com.jd.paas.custom.mp.core.client.mall2.dto.GetMallInfoRequest;
import com.jd.paas.custom.mp.core.client.mall2.dto.GetMallListRequest;
import com.jd.paas.custom.mp.core.client.mall2.dto.MallDTO;
import com.jd.paas.custom.mp.core.repository.mongo.enterprise.EnterpriseEmployeeRelationRepository;
import com.jd.paas.custom.mp.core.repository.mongo.enterprise.EnterpriseLevelChangeLogRepository;
import com.jd.paas.custom.mp.core.repository.mongo.enterprise.EnterpriseRepository;
import com.jd.paas.custom.mp.contract.request.enterprise.EditEnterpriseBlackFlagRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseListRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseMallOptionsRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseOperateRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.EnterpriseLevelChangeLogListRequest;
import com.jd.paas.custom.mp.contract.request.enterprise.SaveEnterpriseRequest;
import com.jd.paas.custom.mp.contract.response.dto.enterprise.EnterpriseDTO;
import com.jd.paas.custom.mp.contract.response.dto.enterprise.EnterpriseLevelChangeLogDTO;
import com.jd.paas.custom.mp.contract.response.dto.enterprise.EnterpriseListDTO;
import com.jd.paas.custom.mp.contract.response.dto.enterprise.EnterpriseMallOptionDTO;
import com.jd.paas.custom.pojo.mongo.enterprise.Enterprise;
import com.jd.paas.custom.pojo.mongo.enterprise.EnterpriseLevelChangeLog;
import org.apache.commons.collections4.CollectionUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc B端企业管理-企业档案服务
 */
@Service
public class EnterpriseService {

    @Autowired
    private EnterpriseRepository enterpriseRepository;

    @Autowired
    private EnterpriseEmployeeRelationRepository employeeRelationRepository;

    @Autowired
    private EnterpriseLevelChangeLogRepository levelChangeLogRepository;

    @Autowired
    private MallApi mallApi;

    /**
     * 解析集团ID：集团层直取；项目层由 mallId 反查
     */
    public Long resolveGroupId(Long mallId, Long groupId) {
        if (groupId != null && groupId > 0) {
            return groupId;
        }
        if (mallId != null && mallId > 0) {
            GetMallInfoRequest req = new GetMallInfoRequest();
            req.setMallId(mallId);
            ResultVO<BizResult<MallDTO>> result = mallApi.getMallInfo(req);
            if (result != null && result.code == 1 && result.data != null
                    && result.data.getBizCode() == 1 && result.data.getData() != null) {
                Long gid = result.data.getData().getGroupID();
                if (gid != null && gid > 0) {
                    return gid;
                }
            }
            throw new BizException("无法获取项目所属集团信息");
        }
        throw new BizException("缺少集团/项目信息");
    }

    /**
     * 是否集团层（有 groupId 且无 mallId）
     */
    private boolean isGroupLayer(Long mallId, Long groupId) {
        return groupId != null && groupId > 0 && (mallId == null || mallId <= 0);
    }

    /**
     * 企业列表
     */
    public BizResult<Pager<EnterpriseListDTO>> list(EnterpriseListRequest request) {
        Long groupId = resolveGroupId(request.getMallId(), request.getGroupId());
        Pager<Enterprise> page = enterpriseRepository.findPage(request, groupId);
        List<Enterprise> enterprises = page.getData();
        List<EnterpriseListDTO> dtoList = ModelConverterUtil.toVos(enterprises, EnterpriseListDTO.class);
        if (CollectionUtils.isNotEmpty(enterprises)) {
            List<Long> ids = enterprises.stream().map(Enterprise::getId).collect(Collectors.toList());
            Map<Long, Long> activeMap = employeeRelationRepository.countActiveByEnterpriseIds(ids);
            boolean groupLayer = isGroupLayer(request.getMallId(), request.getGroupId());
            Long mallId = request.getMallId();
            // 行级编辑权：集团层恒可编辑；项目层仅当关联项目包含本 mallId
            Map<Long, Boolean> editableMap = new HashMap<>();
            for (Enterprise e : enterprises) {
                editableMap.put(e.getId(), groupLayer || (mallId != null && mallId > 0
                        && CollectionUtils.isNotEmpty(e.getRelatedMallIds())
                        && e.getRelatedMallIds().contains(mallId)));
            }
            for (EnterpriseListDTO dto : dtoList) {
                Long cnt = activeMap.get(dto.getId());
                dto.setActiveEmployeeCount(cnt != null ? cnt.intValue() : 0);
                dto.setEditable(editableMap.getOrDefault(dto.getId(), false));
            }
        }
        Pager<EnterpriseListDTO> result = new Pager<>(page.getPageIndex(), page.getPageSize(), page.getTotalCount(), dtoList);
        return BizResultUtil.success(result);
    }

    /**
     * 企业详情
     */
    public BizResult<EnterpriseDTO> detail(EnterpriseOperateRequest request) {
        Enterprise enterprise = enterpriseRepository.findById(request.getId());
        if (enterprise == null) {
            throw new BizException("企业档案不存在");
        }
        EnterpriseDTO dto = ModelConverterUtil.toVo(enterprise, EnterpriseDTO.class);
        // 在职员工数
        dto.setActiveEmployeeCount((int) employeeRelationRepository.countActiveByEnterpriseId(enterprise.getId()));
        // 关联项目名称
        dto.setRelatedMallNames(buildMallNames(enterprise.getRelatedMallIds()));
        // 编辑权限：集团层可编辑；项目层仅当关联项目包含本 mallId 时可编辑
        Long mallId = request.getMallId();
        if (isGroupLayer(mallId, request.getGroupId())) {
            dto.setEditable(true);
        } else {
            dto.setEditable(mallId != null && mallId > 0
                    && CollectionUtils.isNotEmpty(enterprise.getRelatedMallIds())
                    && enterprise.getRelatedMallIds().contains(mallId));
        }
        return BizResultUtil.success(dto);
    }

    /**
     * 停用前预览：返回在职员工数（用于二次确认弹窗）
     */
    public BizResult<Integer> disablePreview(EnterpriseOperateRequest request) {
        Enterprise enterprise = enterpriseRepository.findById(request.getId());
        if (enterprise == null) {
            throw new BizException("企业档案不存在");
        }
        long count = employeeRelationRepository.countActiveByEnterpriseId(enterprise.getId());
        return BizResultUtil.success((int) count);
    }

    /**
     * 新增/编辑企业
     */
    public BizResult save(SaveEnterpriseRequest request) {
        Long groupId = resolveGroupId(request.getMallId(), request.getGroupId());
        boolean groupLayer = isGroupLayer(request.getMallId(), request.getGroupId());
        CMSUserDTO currentUser = ServiceUtil.currentUser();

        // 统一社会信用代码集团内唯一校验
        Enterprise exists = enterpriseRepository.findByCreditCode(groupId, request.getCreditCode(),
                request.getId() != null ? request.getId() : 0L);
        if (exists != null) {
            throw new BizException("统一社会信用代码已存在");
        }

        if (request.getId() != null && request.getId() > 0) {
            // 编辑
            Enterprise enterprise = enterpriseRepository.findById(request.getId());
            if (enterprise == null) {
                throw new BizException("企业档案不存在");
            }
            Integer oldLevel = enterprise.getEnterpriseLevel();
            Integer newLevel = request.getEnterpriseLevel();

            Map<String, Object> fields = new HashMap<>();
            fields.put("groupId", groupId);
            fields.put("enterpriseName", request.getEnterpriseName());
            fields.put("creditCode", request.getCreditCode());
            fields.put("industryType", request.getIndustryType());
            fields.put("contactName", request.getContactName());
            fields.put("contactPhone", request.getContactPhone());
            fields.put("signStatus", request.getSignStatus());
            fields.put("contractStartTime", request.getContractStartTime());
            fields.put("contractEndTime", request.getContractEndTime());
            fields.put("enterpriseLevel", newLevel);
            // 关联项目仅集团层可修改
            if (groupLayer) {
                fields.put("relatedMallIds", request.getRelatedMallIds());
            }
            enterpriseRepository.updateFields(request.getId(), fields, currentUser.getId(), currentUser.getName());

            // 企业等级变更记录
            if (newLevel != null && !newLevel.equals(oldLevel)) {
                writeLevelChangeLog(enterprise, oldLevel, newLevel,
                        EnterpriseLevelChangeSourceEnum.MANUAL, currentUser, request.getLevelChangeRemark());
            }
            return BizResultUtil.success();
        }

        // 新增
        Enterprise enterprise = new Enterprise();
        enterprise.setGroupId(groupId);
        enterprise.setEnterpriseName(request.getEnterpriseName());
        enterprise.setCreditCode(request.getCreditCode());
        enterprise.setIndustryType(request.getIndustryType());
        enterprise.setContactName(request.getContactName());
        enterprise.setContactPhone(request.getContactPhone());
        enterprise.setSignStatus(request.getSignStatus());
        enterprise.setContractStartTime(request.getContractStartTime());
        enterprise.setContractEndTime(request.getContractEndTime());
        enterprise.setEnterpriseLevel(request.getEnterpriseLevel());
        enterprise.setRelatedMallIds(groupLayer ? request.getRelatedMallIds() : null);
        enterprise.setArchiveStatus(EnterpriseArchiveStatusEnum.ACTIVE.getCode());
        ServiceUtil.defaultVal(enterprise);
        Enterprise saved = enterpriseRepository.saveEntity(enterprise);
        if (saved == null) {
            throw new BizException("新增企业失败");
        }
        return BizResultUtil.success(saved.getId());
    }

    /**
     * 停用企业（联动在职员工关系变更为非企业员工）
     */
    public BizResult disable(EnterpriseOperateRequest request) {
        Enterprise enterprise = enterpriseRepository.findById(request.getId());
        if (enterprise == null) {
            throw new BizException("企业档案不存在");
        }
        if (enterprise.getArchiveStatus() != null
                && enterprise.getArchiveStatus() == EnterpriseArchiveStatusEnum.INACTIVE.getCode()) {
            throw new BizException("企业档案已为失效状态");
        }
        CMSUserDTO currentUser = ServiceUtil.currentUser();
        // 联动：在职员工关系变更为非企业员工
        long affected = employeeRelationRepository.batchMarkResignedByEnterprise(
                enterprise.getId(), currentUser.getId(), currentUser.getName());
        enterpriseRepository.updateArchiveStatus(enterprise.getId(),
                EnterpriseArchiveStatusEnum.INACTIVE.getCode(), currentUser.getId(), currentUser.getName());
        return BizResultUtil.success(affected);
    }

    /**
     * 启用企业（不自动恢复员工关系）
     */
    public BizResult enable(EnterpriseOperateRequest request) {
        Enterprise enterprise = enterpriseRepository.findById(request.getId());
        if (enterprise == null) {
            throw new BizException("企业档案不存在");
        }
        if (enterprise.getArchiveStatus() != null
                && enterprise.getArchiveStatus() == EnterpriseArchiveStatusEnum.ACTIVE.getCode()) {
            throw new BizException("企业档案已为有效状态");
        }
        CMSUserDTO currentUser = ServiceUtil.currentUser();
        enterpriseRepository.updateArchiveStatus(enterprise.getId(),
                EnterpriseArchiveStatusEnum.ACTIVE.getCode(), currentUser.getId(), currentUser.getName());
        return BizResultUtil.success();
    }

    /**
     * 编辑黑名单：将指定企业标记为黑名单/取消黑名单（0:非黑名单 1:黑名单）
     */
    public BizResult editBlack(EditEnterpriseBlackFlagRequest request) {
        EnterpriseBlackFlagEnum flagEnum =
                CommonEnum.getEnumNoThrow(request.getBlackFlag(), EnterpriseBlackFlagEnum.class);
        if (flagEnum == null) {
            throw new BizException("黑名单标识非法");
        }
        Enterprise enterprise = enterpriseRepository.findById(request.getId());
        if (enterprise == null) {
            throw new BizException("企业档案不存在");
        }
        CMSUserDTO currentUser = ServiceUtil.currentUser();
        boolean changed = enterpriseRepository.updateBlackFlag(enterprise.getId(), flagEnum.getCode(),
                currentUser.getId(), currentUser.getName());
        if (!changed) {
            throw new BizException("编辑黑名单失败");
        }
        return BizResultUtil.success();
    }

    /**
     * 企业等级变更记录列表
     */
    public BizResult<Pager<EnterpriseLevelChangeLogDTO>> levelChangeLogList(EnterpriseLevelChangeLogListRequest request) {
        Long groupId = resolveGroupId(request.getMallId(), request.getGroupId());
        request.setGroupId(groupId);
        Pager<EnterpriseLevelChangeLogDTO> page = levelChangeLogRepository.findPage(request);
        return BizResultUtil.success(page);
    }

    /**
     * 写入等级变更记录
     */
    private void writeLevelChangeLog(Enterprise enterprise, Integer fromLevel, Integer toLevel,
                                     EnterpriseLevelChangeSourceEnum source, CMSUserDTO operator, String remark) {
        EnterpriseLevelChangeLog log = new EnterpriseLevelChangeLog();
        log.setGroupId(enterprise.getGroupId());
        log.setEnterpriseId(enterprise.getId());
        log.setFromLevel(fromLevel);
        log.setToLevel(toLevel);
        log.setChangeSource(source.getCode());
        log.setOperator(operator != null ? operator.getName() : "系统");
        log.setRemark(remark);
        ServiceUtil.defaultVal(log);
        levelChangeLogRepository.saveEntity(log);
    }

    /**
     * 集团下项目下拉数据（关联项目多选数据源）
     */
    public BizResult<List<EnterpriseMallOptionDTO>> mallOptions(EnterpriseMallOptionsRequest request) {
        Long groupId = resolveGroupId(request.getMallId(), request.getGroupId());
        List<EnterpriseMallOptionDTO> result = new ArrayList<>();
        try {
            GetMallListRequest req = new GetMallListRequest();
            req.setGroupIdList(Collections.singletonList(groupId));
            req.setPageIndex(1);
            req.setPageSize(1000);
            req.setStatusList(Collections.singletonList(1));
            ResultVO<BizResult<Pager<MallDTO>>> resp = mallApi.getMallList(req);
            if (resp != null && resp.code == 1 && resp.data != null
                    && resp.data.getBizCode() == 1 && resp.data.getData() != null
                    && resp.data.getData().getData() != null) {
                for (MallDTO m : resp.data.getData().getData()) {
                    EnterpriseMallOptionDTO o = new EnterpriseMallOptionDTO();
                    o.setId(m.getId());
                    o.setName(m.getName());
                    result.add(o);
                }
            }
        } catch (Exception e) {
            throw new BizException("获取项目列表失败");
        }
        return BizResultUtil.success(result);
    }

    /**
     * 批量查询项目名称（用于详情关联项目展示）
     */
    private List<String> buildMallNames(List<Long> mallIds) {
        if (CollectionUtils.isEmpty(mallIds)) {
            return new ArrayList<>();
        }
        List<String> names = new ArrayList<>();
        try {
            GetMallListRequest req = new GetMallListRequest();
            req.setMallIdList(mallIds);
            req.setPageIndex(1);
            req.setPageSize(mallIds.size());
            ResultVO<BizResult<Pager<MallDTO>>> result = mallApi.getMallList(req);
            if (result != null && result.code == 1 && result.data != null
                    && result.data.getBizCode() == 1 && result.data.getData() != null
                    && result.data.getData().getData() != null) {
                Map<Long, String> idName = result.data.getData().getData().stream()
                        .collect(Collectors.toMap(MallDTO::getId, m -> m.getName() == null ? "" : m.getName(), (a, b) -> a));
                for (Long id : mallIds) {
                    names.add(idName.getOrDefault(id, String.valueOf(id)));
                }
            }
        } catch (Exception ignored) {
            // 项目名称查询失败不阻塞详情展示，降级为 id
        }
        if (names.isEmpty()) {
            for (Long id : mallIds) {
                names.add(String.valueOf(id));
            }
        }
        return names;
    }
}
