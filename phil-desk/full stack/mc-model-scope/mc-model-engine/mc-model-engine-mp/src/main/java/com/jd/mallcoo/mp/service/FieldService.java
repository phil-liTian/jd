package com.jd.mallcoo.mp.service;

import cn.hutool.core.collection.CollUtil;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.model.ChangeTypeEnum;
import com.jd.mallcoo.common.enums.model.EntityTypeEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.mp.contract.FieldPageListRequest;
import com.jd.mallcoo.mp.contract.FieldSaveRequest;
import com.jd.mallcoo.mp.contract.vo.FieldVo;
import com.jd.mallcoo.mp.objmapping.FieldMapping;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineField;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineRoute;
import com.jd.mallcoo.mp.repository.FieldRepository;
import com.jd.mallcoo.mp.repository.RouteRepository;
import com.jd.mallcoo.mp.utils.AuthRepUtil;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.Objects;

/**
 * 字段服务
 *
 * @author mallcoo
 */
@Service
public class FieldService {
    private static final Logger logger = LoggerFactory.getLogger(FieldService.class);

    @Autowired
    private FieldRepository fieldRepository;
    @Autowired
    private RouteRepository routeRepository;
    @Autowired
    private ChangeLogService changeLogService;
    @Autowired
    private CacheInvalidationService cacheInvalidationService;

    /**
     * 分页查询字段列表
     */
    public Pager<FieldVo> getPageList(FieldPageListRequest request) {
        Pager<FieldVo> voPager = new Pager<>(request.getPageIndex(), request.getPageSize());
        Pager<ModelEngineField> pager = fieldRepository.getPageList(
                request.getCode(), request.getName(), request.getDataType(),
                request.getPageIndex(), request.getPageSize());
        if (pager.getTotalCount() > 0) {
            List<FieldVo> voList = FieldMapping.INSTANCE.toVoList(pager.getData());
            voPager.setData(voList);
            voPager.setTotalCount(pager.getTotalCount());
        }
        return voPager;
    }

    /**
     * 保存字段（新增或更新），含 code 唯一校验 + 变更日志
     */
    public void save(FieldSaveRequest request) {
        // 1. code 唯一校验
        if (fieldRepository.existsByCode(request.getCode(), request.getId())) {
            throw new BizException(CodeEnum.MODEL_FIELD_CODE_DUPLICATE);
        }
        // 2. 新增
        if (request.getId() == null || request.getId() == 0L) {
            ModelEngineField entity = AuthRepUtil.initializeCreate(() -> FieldMapping.INSTANCE.toEntity(request));
            fieldRepository.insert(entity);
            changeLogService.record(EntityTypeEnum.FIELD.getCode(), entity.getId(),
                    ChangeTypeEnum.CREATE.getCode(), null, entity, null);
            return;
        }
        // 3. 更新
        ModelEngineField before = fieldRepository.getById(request.getId());
        if (before == null) { throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST); }
        // 字段 code 被路由引用时不可修改
        if (!Objects.equals(before.getCode(), request.getCode())) {
            List<ModelEngineRoute> refRoutes = routeRepository.getRoutesReferencingFieldCode(before.getCode());
            if (CollUtil.isNotEmpty(refRoutes)) {
                throw new BizException(CodeEnum.MODEL_FIELD_CODE_IN_USE);
            }
        }
        // 更新操作通过 Repository 方法（Service 不构建 Update）
        fieldRepository.updateField(request.getId(), request.getCode(), request.getName(),
                request.getDataType(), request.getOutField(), request.getMappingField(), request.getDescription(), request.getSaveOnly());
        ModelEngineField after = fieldRepository.getById(request.getId());
        changeLogService.record(EntityTypeEnum.FIELD.getCode(), request.getId(),
                ChangeTypeEnum.UPDATE.getCode(), before, after, null);
        cacheInvalidationService.evictPlansByFieldCode(request.getCode());
    }
}
