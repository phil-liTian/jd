package com.jd.mallcoo.mp.service;

import cn.hutool.core.collection.CollUtil;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.model.ChangeTypeEnum;
import com.jd.mallcoo.common.enums.model.EntityTypeEnum;
import com.jd.mallcoo.common.enums.model.PlanStatusEnum;
import com.jd.mallcoo.common.enums.model.RouteStatusEnum;
import com.jd.mallcoo.common.enums.model.VersionStatusEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.mp.contract.RoutePageListRequest;
import com.jd.mallcoo.mp.contract.RouteSaveRequest;
import com.jd.mallcoo.mp.contract.vo.RouteVo;
import com.jd.mallcoo.mp.objmapping.RouteMapping;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineCapability;
import com.jd.mallcoo.pojo.mongo.model.ModelEnginePlan;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineRoute;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.pojo.mongo.model.RouteField;
import com.jd.mallcoo.mp.repository.CapabilityRepository;
import com.jd.mallcoo.mp.repository.PlanRepository;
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
 * 路由模板服务
 *
 * @author mallcoo
 */
@Service
public class RouteService {
    private static final Logger logger = LoggerFactory.getLogger(RouteService.class);

    @Autowired
    private RouteRepository routeRepository;
    @Autowired
    private VersionRepository versionRepository;
    @Autowired
    private CapabilityRepository capabilityRepository;
    @Autowired
    private PlanRepository planRepository;
    @Autowired
    private ChangeLogService changeLogService;
    @Autowired
    private CacheInvalidationService cacheInvalidationService;

    /**
     * 分页查询路由模板列表
     */
    public Pager<RouteVo> getPageList(RoutePageListRequest request) {
        Pager<RouteVo> voPager = new Pager<>(request.getPageIndex(), request.getPageSize());
        Pager<ModelEngineRoute> pager = routeRepository.getPageList(
                request.getCapabilityId(), request.getStatus(),
                request.getPageIndex(), request.getPageSize());
        if (pager.getTotalCount() > 0) {
            List<RouteVo> voList = RouteMapping.INSTANCE.toVoList(pager.getData());
            voPager.setData(voList);
            voPager.setTotalCount(pager.getTotalCount());
        }
        return voPager;
    }

    /**
     * 保存路由模板（新增或更新），含版本上线校验 + 字段属能力域校验 + 变更日志
     */
    public void save(RouteSaveRequest request) {
        // 1. 校验每个 fields[].modelVersionId 对应 version status==上线
        if (CollUtil.isNotEmpty(request.getFields())) {
            for (RouteField fieldRef : request.getFields()) {
                ModelEngineVersion version = versionRepository.getById(fieldRef.getModelVersionId());
                if (version == null || version.getStatus() != VersionStatusEnum.ONLINE.getCode()) {
                    throw new BizException(CodeEnum.MODEL_VERSION_NOT_ONLINE);
                }
            }
        }
        // 2. 校验 fieldCode 属于 capability.fieldCodes
        ModelEngineCapability capability = capabilityRepository.getById(request.getCapabilityId());
        if (capability == null) { throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        if (CollUtil.isNotEmpty(request.getFields())) {
            for (RouteField fieldRef : request.getFields()) {
                if (!capability.getFieldCodes().contains(fieldRef.getFieldCode())) {
                    throw new BizException(CodeEnum.MODEL_ROUTE_FIELD_NOT_IN_CAPABILITY);
                }
            }
        }
        // 3. 新增
        if (request.getId() == null || request.getId() == 0L) {
            ModelEngineRoute entity = AuthRepUtil.initializeCreate(() -> {
                ModelEngineRoute e = RouteMapping.INSTANCE.toEntity(request);
                e.setStatus(RouteStatusEnum.DRAFT.getCode());
                return e;
            });
            routeRepository.insert(entity);
            changeLogService.record(EntityTypeEnum.ROUTE.getCode(), entity.getId(),
                    ChangeTypeEnum.CREATE.getCode(), null, entity, null);
            return;
        }
        // 4. 更新
        ModelEngineRoute before = routeRepository.getById(request.getId());
        if (before == null) { throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        routeRepository.updateRoute(request);
        ModelEngineRoute after = routeRepository.getById(request.getId());
        changeLogService.record(EntityTypeEnum.ROUTE.getCode(), request.getId(),
                ChangeTypeEnum.UPDATE.getCode(), before, after, null);
        cacheInvalidationService.evictPlansByRouteId(request.getId());
    }

    /** 上线：校验引用版本仍为上线 */
    public void online(Long id) {
        ModelEngineRoute route = routeRepository.getById(id);
        if (route == null) { throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        if (route.getStatus() != RouteStatusEnum.DRAFT.getCode()
                && route.getStatus() != RouteStatusEnum.OFFLINE.getCode()) {
            throw new BizException(CodeEnum.MODEL_STATUS_TRANSITION_INVALID);
        }
        // 路由上线时校验引用版本仍为上线
        if (CollUtil.isNotEmpty(route.getFields())) {
            for (RouteField fieldRef : route.getFields()) {
                ModelEngineVersion version = versionRepository.getById(fieldRef.getModelVersionId());
                if (version == null || version.getStatus() != VersionStatusEnum.ONLINE.getCode()) {
                    throw new BizException(CodeEnum.MODEL_VERSION_NOT_ONLINE);
                }
            }
        }
        routeRepository.updateStatus(id, RouteStatusEnum.ONLINE.getCode());
        ModelEngineRoute after = routeRepository.getById(id);
        changeLogService.record(EntityTypeEnum.ROUTE.getCode(), id,
                ChangeTypeEnum.ONLINE.getCode(), route, after, List.of("status"));
        cacheInvalidationService.evictPlansByRouteId(id);
    }

    /** 停用：status 须为上线；被上线方案引用时不可停用 */
    public void offline(Long id) {
        ModelEngineRoute route = routeRepository.getById(id);
        if (route == null) { throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        if (route.getStatus() != RouteStatusEnum.ONLINE.getCode()) {
            throw new BizException(CodeEnum.MODEL_STATUS_TRANSITION_INVALID);
        }
        // 路由被上线方案引用时不可停用
        List<ModelEnginePlan> refPlans = planRepository.getPlansReferencingRoute(id);
        boolean hasOnlinePlan = refPlans.stream()
                .anyMatch(p -> p.getStatus() == PlanStatusEnum.ONLINE.getCode());
        if (hasOnlinePlan) {
            throw new BizException(CodeEnum.MODEL_ROUTE_IN_USE);
        }
        routeRepository.updateStatus(id, RouteStatusEnum.OFFLINE.getCode());
        ModelEngineRoute after = routeRepository.getById(id);
        changeLogService.record(EntityTypeEnum.ROUTE.getCode(), id,
                ChangeTypeEnum.OFFLINE.getCode(), route, after, List.of("status"));
        cacheInvalidationService.evictPlansByRouteId(id);
    }

    /**
     * 删除路由模板（软删除：biz_status → DELETED）；被任意方案引用时不可删除
     */
    public void delete(Long id) {
        ModelEngineRoute before = routeRepository.getById(id);
        if (before == null) { throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        if (before.getStatus() == RouteStatusEnum.ONLINE.getCode()) {
            throw new BizException(CodeEnum.MODEL_ROUTE_ONLINE_DELETE_FORBIDDEN);
        }
        // 路由被任意方案引用时不可删除
        List<ModelEnginePlan> refPlans = planRepository.getPlansReferencingRoute(id);
        if (CollUtil.isNotEmpty(refPlans)) {
            throw new BizException(CodeEnum.MODEL_ROUTE_IN_USE);
        }
        routeRepository.deleteLogic(id);
        ModelEngineRoute after = new ModelEngineRoute();
        after.setId(id);
        after.setBizStatus(BizStatusEnum.DELETED.getCode());
        changeLogService.record(EntityTypeEnum.ROUTE.getCode(), id,
                ChangeTypeEnum.DELETE.getCode(), before, after, List.of("biz_status"));
        cacheInvalidationService.evictPlansByRouteId(id);
    }
}
