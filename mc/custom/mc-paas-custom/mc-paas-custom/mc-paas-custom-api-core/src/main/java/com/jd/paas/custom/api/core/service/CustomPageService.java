package com.jd.paas.custom.api.core.service;

import cn.hutool.core.collection.CollUtil;
import cn.hutool.core.util.StrUtil;
import com.google.common.collect.Lists;
import com.jd.paas.custom.api.contract.base.BaseIdRequest;
import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.api.contract.request.page.ModuleRequest;
import com.jd.paas.custom.api.contract.request.page.ModulsByNameRequest;
import com.jd.paas.custom.api.contract.response.page.ModuleResponse;
import com.jd.paas.custom.api.core.repository.mongo.page.PageModuleDraftRepository;
import com.jd.paas.custom.api.core.repository.mongo.page.PageModuleRepository;
import com.jd.paas.custom.api.core.repository.mongo.page.PageTemplateConfigRepository;
import com.jd.paas.custom.api.core.repository.mongo.page.PageTemplateRepository;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.pojo.mongo.page.PageModule;
import com.jd.paas.custom.pojo.mongo.page.PageTemplateConfig;
import org.apache.commons.lang3.BooleanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.util.Date;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/3/11 10:55
 * @Desc 页面配置
 */
@Service
public class CustomPageService {
    @Autowired
    private PageTemplateRepository pageTemplateRepository;
    @Autowired
    private PageTemplateConfigRepository pageTemplateConfigRepository;
    @Autowired
    private PageModuleRepository pageModuleRepository;
    @Autowired
    private PageModuleDraftRepository pageModuleDraftRepository;

    private static final List<Integer> IGNORE_STATUS = Lists.newArrayList(1, 3, 4);

    public List<ModuleResponse> getModules(BaseIdRequest request) {
        var config = pageTemplateConfigRepository.queryById(request.getId(),request.getMallId());
        if (config == null) {
            throw new BizException(0, "未找到对应的模板");
        }
        if (config.getStatus() != 2 && config.getStatus() != 1) {
            throw new BizException(0, "模板未上线");
        }
        return this.getModuleResponses(config);
    }

    public List<ModuleResponse> getModulsByName(ModulsByNameRequest request) {
        PageTemplateConfig config = getTemplateByName(request);
        return this.getModuleResponses(config);
    }

    private List<ModuleResponse> getModuleResponses(PageTemplateConfig config) {
        // 当模板上线时间在当前时间之前时优先查看草稿, 草稿不存在时查看已发布模块
        if (BooleanUtils.isTrue(config.getDraft())
                && config.getOnlineDate() != null
                && config.getOnlineDate().before(new Date())
                && !IGNORE_STATUS.contains(config.getStatus())) {
            List<ModuleResponse> draftModules = pageModuleDraftRepository.queryListByConfigId(config.getId(), config.getMallid());
            if (CollUtil.isNotEmpty(draftModules)) {
                return draftModules;
            }
        }
        return pageModuleRepository.queryListByConfigId(config.getId(),config.getMallid());
    }

    public ModuleResponse getModule(ModuleRequest request) {
        var config = getTemplateByName(request);
        var where = createMallIdCriteria(request)
                .and("ConfigId").is(config.getId())
                .and("ModuleId").is(request.getModuleId());
        // 优先查询草稿
        if (config.getOnlineDate() != null && config.getOnlineDate().before(new Date())) {
            var draftEntity = pageModuleDraftRepository.queryOne(where);
            if (draftEntity != null) {
                ModuleResponse result = ModelConverterUtil.toVo(draftEntity, ModuleResponse.class);
                result.setIsShow(draftEntity.getIsShow());
                return result;
            }
        }
        var entity = pageModuleRepository.queryOne(where);
        if (entity == null) {
            throw new BizException(0, "未找到模块");
        }
        ModuleResponse result = ModelConverterUtil.toVo(entity, ModuleResponse.class);
        result.setIsShow(entity.getIsShow());
        return result;
    }

    public PageModule getModule(String moduleId) {
        var where = Criteria.where("ModuleId")
                .is(moduleId);
        var entity = pageModuleRepository.queryOne(where);
        if (entity == null) {
            throw new BizException(0, "未找到模块");
        }
        return entity;
    }

    protected Criteria createMallIdCriteria(BaseMallIdRequest request) {
        return Criteria.where("MallID").is(request.getMallId())
                .and(DBConst.IS_DEL).is(false);

    }

    private PageTemplateConfig getTemplateByName(ModulsByNameRequest request) {
        var where = createMallIdCriteria(request);
        if(!StrUtil.isEmpty(request.getConfigNo())){
            where.and("ConfigNo").is(request.getConfigNo());
        }else{
            where.and("Name").is(request.getTemplateName());
        }
        var config = pageTemplateConfigRepository.queryOne(where);
        if (config == null) {
            throw new BizException(0, "未找到对应的模板");
        }
        if (config.getStatus() != 2 && config.getStatus() != 1) {
            throw new BizException(0, "模板未上线");
        }
        return config;
    }
}
