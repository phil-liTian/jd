package com.jd.mallcoo.mp.service;

import cn.hutool.core.collection.CollUtil;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.model.CapabilityStatusEnum;
import com.jd.mallcoo.common.enums.model.ChangeTypeEnum;
import com.jd.mallcoo.common.enums.model.EntityTypeEnum;
import com.jd.mallcoo.common.enums.model.RouteStatusEnum;
import com.jd.mallcoo.common.enums.model.VersionStatusEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.mp.contract.CapabilityPageListRequest;
import com.jd.mallcoo.mp.contract.CapabilitySaveRequest;
import com.jd.mallcoo.mp.contract.DeleteByIdRequest;
import com.jd.mallcoo.mp.contract.vo.CapabilityVo;
import com.jd.mallcoo.mp.objmapping.CapabilityMapping;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineCapability;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineRoute;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.mp.repository.CapabilityRepository;
import com.jd.mallcoo.mp.repository.FieldRepository;
import com.jd.mallcoo.mp.repository.RouteRepository;
import com.jd.mallcoo.mp.repository.VersionRepository;
import com.jd.mallcoo.mp.utils.AuthRepUtil;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

/**
 * 能力域服务
 *
 * @author mallcoo
 */
@Service
public class CapabilityService {
    private static final Logger logger = LoggerFactory.getLogger(CapabilityService.class);

    @Autowired
    private CapabilityRepository capabilityRepository;
    @Autowired
    private FieldRepository fieldRepository;
    @Autowired
    private VersionRepository versionRepository;
    @Autowired
    private RouteRepository routeRepository;
    @Autowired
    private ChangeLogService changeLogService;
    @Autowired
    private CacheInvalidationService cacheInvalidationService;

    /**
     * 分页查询能力域列表
     */
    public Pager<CapabilityVo> getPageList(CapabilityPageListRequest request) {
        Pager<CapabilityVo> voPager = new Pager<>(request.getPageIndex(), request.getPageSize());
        Pager<ModelEngineCapability> pager = capabilityRepository.getPageList(
                request.getCode(), request.getStatus(),
                request.getPageIndex(), request.getPageSize());
        if (pager.getTotalCount() > 0) {
            List<CapabilityVo> voList = CapabilityMapping.INSTANCE.toVoList(pager.getData());
            voPager.setData(voList);
            voPager.setTotalCount(pager.getTotalCount());
        }
        return voPager;
    }

    /**
     * 保存能力域（新增或更新），含 code 唯一校验 + field_codes 引用校验 + 变更日志
     */
    public void save(CapabilitySaveRequest request) {
        // 1. code 唯一校验
        if (capabilityRepository.existsByCode(request.getCode(), request.getId())) {
            throw new BizException(CodeEnum.MODEL_CAPABILITY_CODE_DUPLICATE);
        }
        // 2. field_codes 引用校验
        if (CollUtil.isNotEmpty(request.getFieldCodes())) {
            for (Integer fieldCode : request.getFieldCodes()) {
                if (fieldRepository.getByCode(fieldCode) == null) {
                    throw new BizException(CodeEnum.MODEL_FIELD_NOT_EXIST);
                }
            }
        }
        // 3. 新增
        if (request.getId() == null || request.getId() == 0L) {
            ModelEngineCapability entity = AuthRepUtil.initializeCreate(() -> CapabilityMapping.INSTANCE.toEntity(request));
            capabilityRepository.insert(entity);
            cacheInvalidationService.evictCapability(request.getCode());
            changeLogService.record(EntityTypeEnum.CAPABILITY.getCode(), entity.getId(),
                    ChangeTypeEnum.CREATE.getCode(), null, entity, null);
            return;
        }
        // 4. 更新
        ModelEngineCapability before = capabilityRepository.getById(request.getId());
        if (before == null) { throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        capabilityRepository.updateCapability(request.getId(), request.getCode(), request.getName(),
                request.getFieldCodes(), request.getDescription());
        cacheInvalidationService.evictCapability(request.getCode());
        ModelEngineCapability after = capabilityRepository.getById(request.getId());
        changeLogService.record(EntityTypeEnum.CAPABILITY.getCode(), request.getId(),
                ChangeTypeEnum.UPDATE.getCode(), before, after, null);
    }

    /** 停用：status 须为启用；被上线版本/上线路由引用时不可停用 */
    public void disable(Long id) {
        ModelEngineCapability before = capabilityRepository.getById(id);
        if (before == null) { throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        if (before.getStatus() != CapabilityStatusEnum.ENABLED.getCode()) {
            throw new BizException(CodeEnum.MODEL_STATUS_TRANSITION_INVALID);
        }
        // 能力域被上线版本引用时不可停用
        List<ModelEngineVersion> refVersions = versionRepository.getByCapabilityId(id);
        boolean hasOnlineVersion = refVersions.stream()
                .anyMatch(v -> v.getStatus() == VersionStatusEnum.ONLINE.getCode());
        if (hasOnlineVersion) {
            throw new BizException(CodeEnum.MODEL_CAPABILITY_IN_USE);
        }
        // 能力域被上线路由引用时不可停用
        List<ModelEngineRoute> refRoutes = routeRepository.getRoutesByCapabilityId(id);
        boolean hasOnlineRoute = refRoutes.stream()
                .anyMatch(r -> r.getStatus() == RouteStatusEnum.ONLINE.getCode());
        if (hasOnlineRoute) {
            throw new BizException(CodeEnum.MODEL_CAPABILITY_IN_USE);
        }
        capabilityRepository.updateStatus(id, CapabilityStatusEnum.DISABLED.getCode());
        cacheInvalidationService.evictCapability(before.getCode());
        ModelEngineCapability after = capabilityRepository.getById(id);
        changeLogService.record(EntityTypeEnum.CAPABILITY.getCode(), id,
                ChangeTypeEnum.OFFLINE.getCode(), before, after, List.of("status"));
    }

    /**
     * 删除能力域（软删除：biz_status → DELETED）；被任意版本/路由引用时不可删除
     */
    public void delete(Long id) {
        ModelEngineCapability before = capabilityRepository.getById(id);
        if (before == null) { throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        // 能力域被任意版本引用时不可删除
        if (CollUtil.isNotEmpty(versionRepository.getByCapabilityId(id))) {
            throw new BizException(CodeEnum.MODEL_CAPABILITY_IN_USE);
        }
        // 能力域被任意路由引用时不可删除
        if (CollUtil.isNotEmpty(routeRepository.getRoutesByCapabilityId(id))) {
            throw new BizException(CodeEnum.MODEL_CAPABILITY_IN_USE);
        }
        capabilityRepository.deleteLogic(id);
        ModelEngineCapability after = new ModelEngineCapability();
        after.setId(id);
        after.setBizStatus(BizStatusEnum.DELETED.getCode());
        changeLogService.record(EntityTypeEnum.CAPABILITY.getCode(), id,
                ChangeTypeEnum.DELETE.getCode(), before, after, List.of("biz_status"));
        cacheInvalidationService.evictCapability(before.getCode());
    }
}
