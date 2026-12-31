package com.jd.paas.custom.mp.core.service.page;

import cn.hutool.core.util.StrUtil;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.AdviceConvert;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.mp.contract.base.GetByIdAndMallIdRequest;
import com.jd.paas.custom.mp.contract.request.page.*;
import com.jd.paas.custom.mp.contract.response.page.PageListResponse;
import com.jd.paas.custom.mp.contract.response.page.TemplateDetailResponse;
import com.jd.paas.custom.mp.contract.response.page.TemplateListResponse;
import com.jd.paas.custom.mp.core.repository.mongo.AutoIncrementedRepository;
import com.jd.paas.custom.mp.core.repository.mongo.page.PageModuleRepository;
import com.jd.paas.custom.mp.core.repository.mongo.page.PageTemplateConfigRepository;
import com.jd.paas.custom.mp.core.repository.mongo.page.PageTemplateRepository;
import com.jd.paas.custom.mp.core.service.ServiceUtil;
import com.jd.paas.custom.pojo.mongo.page.PageModule;
import com.jd.paas.custom.pojo.mongo.page.PageTemplate;
import com.jd.paas.custom.pojo.mongo.page.PageTemplateConfig;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;

@Service
public class CustomPageService   {
    @Autowired
    private PageTemplateRepository pageTemplateRepository;
    @Autowired
    private PageTemplateConfigRepository pageTemplateConfigRepository;
    @Autowired
    private PageModuleRepository pageModuleRepository;
    // region 页面配置接口
    /**
     * 页面列表
     *
     * @param request
     * @return
     */
    public Pager<PageListResponse> pageList(BasePageRequestV2 request) {
        var where = createMallIdCriteria(request);
        request.setPageIndex(request.getPageModel().getPageIndex());
        request.setPageSize(request.getPageModel().getPageSize());
        return pageTemplateRepository.getPageList(where,request, DBConst.ID, Sort.Direction.DESC,
                PageListResponse.class,null);
    }

    protected Criteria createMallIdCriteria(BaseMallIdRequest request){
        return  Criteria.where("MallID").is(request.getMallId()).and(DBConst.IS_DEL).is(false);
    }

    /**
     * 保存页面配置
     *
     * @param request
     * @return
     */
    public Boolean savePage(SavePageRequest request) {
        PageTemplate entity = PageTemplate.CreateEntity(PageTemplate.class);
        BeanUtils.copyProperties(request, entity);
        ServiceUtil.defaultVal(entity);
        entity.setMallid(request.getMallId());
        pageTemplateRepository.saveEntity(entity);
        return true;
    }

    /**
     * 页面配置下拉
     *
     * @param request
     * @return
     */
    public List<PageListResponse> pageListByMallid(BaseMallIdRequest request) {
        var where = createMallIdCriteria(request);
        return pageTemplateRepository.getByPageListMallId(where, PageListResponse.class);
    }
    //endregion

    //region 模板配置

    /**
     * 模板列表
     *
     * @param request
     * @return
     */
    public Pager<TemplateListResponse> templateList(TemplateListRequest request) {
        var where = createMallIdCriteria(request);
        if (!StrUtil.isEmpty(request.getName())) {
            where.and("Name").is(request.getName());
        }
        if (request.getStatus() != null) {
            where.and("Status").is(request.getStatus());
        }
        var result = pageTemplateConfigRepository.getPageList(where,request, DBConst.ID, Sort.Direction.DESC,
                TemplateListResponse.class,null);
        return result;
    }

    /**
     * 保存模板
     *
     * @param request
     * @return
     */
    public Boolean saveTemplate(SaveTemplateRequest request) {
        var wherecount = createMallIdCriteria(request);
        wherecount.orOperator(Criteria.where("Name").is(request.getName()), Criteria.where("ConfigNo").is(request.getConfigNo()));
        var count = pageTemplateConfigRepository.count(new Query(wherecount));
        if (count > 0) {
            throw new BizException(0, String.format("已存在名为：%s的模板或模板编号为：%s的模板", request.getName(), request.getConfigNo()));
        }
        PageTemplateConfig entity = PageTemplateConfig.CreateEntity(PageTemplateConfig.class);
        if(request.getId() == null)
            request.setId(0L);
        BeanUtils.copyProperties(request, entity);
        entity.setMallid(request.getMallId());
        ServiceUtil.defaultVal(entity);
        entity.setStatus(0);
        entity = pageTemplateConfigRepository.saveEntity(entity);
        final PageTemplateConfig finalEntity = entity;
        for (var i = 1; i <= request.getModuleNum(); i++) {
            String moduleId = "module" + i;
            PageModule pageModule = PageModule.CreateEntity(PageModule.class);
            pageModule.setModuleId(moduleId);
            pageModule.setConfigId(finalEntity.getId());
            pageModule.setName("模块" + i);
            pageModule.setElementList(new ArrayList<>());
            pageModule.setMallid(request.getMallId());
            ServiceUtil.defaultVal(pageModule);
            pageModuleRepository.saveEntity(pageModule);
        }
        return true;
    }

    /**
     * 修改模板
     *
     * @param request
     * @return
     */
    public Boolean updateTemplate(SaveTemplateRequest request) {
        if (request.getId() <= 0) {
            throw new BizException(0, "更新时id错误");
        }
        PageTemplateConfig entity = pageTemplateConfigRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "未找到模板配置");
        }
        var count = pageTemplateConfigRepository.count(new Query(createMallIdCriteria(request).and("Name").is(request.getName()).and("_id").ne(entity.getId())));
        if (count > 0) {
            throw new BizException(0, String.format("已存在名称为%s的模板", request.getName()));
        }
        if (request.getModuleNum() < entity.getModuleNum()) {
            throw new BizException(0, String.format("模板数量不能低于原始模板数量%d", entity.getModuleNum()));
        }
        PageTemplateConfig dbentity = entity.ProxyClass();
        BeanUtils.copyProperties(request, dbentity);
        dbentity.setMallid(request.getMallId());
        ServiceUtil.defaultVal(dbentity);
        final var entityId = entity.getId();
        if (entity.getModuleNum() < request.getModuleNum()) {
            for (var i = entity.getModuleNum() + 1; i <= request.getModuleNum(); i++) {
                String moduleId = "module" + i;
                PageModule pageModule = PageModule.CreateEntity(PageModule.class);
                pageModule.setModuleId(moduleId);
                pageModule.setConfigId(entityId);
                pageModule.setName("模块" + i);
                pageModule.setElementList(new ArrayList<>());
                pageModule.setMallid(request.getMallId());
                ServiceUtil.defaultVal(pageModule);
                pageModuleRepository.saveEntity(pageModule);
            }
        }
        pageTemplateConfigRepository.saveEntity(dbentity);
        return true;
    }

    /**
     * 删除模板
     *
     * @param request
     * @return
     */
    public Boolean delTemplate(GetByIdAndMallIdRequest request) {
        PageTemplateConfig entity = pageTemplateConfigRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "未找到对应的数据");
        }
        entity = entity.ProxyClass();
        entity.setDel(true);
        ServiceUtil.defaultVal(entity);
        pageTemplateConfigRepository.saveEntity(entity);
        return true;
    }

    /**
     * 模板详情
     *
     * @param request
     * @return
     */
    public TemplateDetailResponse templateDetail(GetByIdAndMallIdRequest request) {
        PageTemplateConfig templateConfig = pageTemplateConfigRepository.queryById(request.getId());
        var where = createMallIdCriteria(request);
        where.and("ConfigId").is(templateConfig.getId());
        List<PageModule> modules = pageModuleRepository.getList(new Query(where));
        List<SaveTemplateModuleRequest.Module> list = ModelConverterUtil.toVos(modules,
                SaveTemplateModuleRequest.Module.class, new AdviceConvert<PageModule,SaveTemplateModuleRequest.Module>() {
                    @Override
                    public void adviceConvert(PageModule o1, SaveTemplateModuleRequest.Module o2) {
                        o2.setShow(o1.getIsShow());
                    }
                });
        list.stream().forEach(e->e.setMallId(request.getMallId()));
        list.stream().sorted(Comparator.comparing(SaveTemplateModuleRequest.Module::getIndex));
        return new TemplateDetailResponse() {{
            setModules(list);
            setId(templateConfig.getId());
            setName(templateConfig.getName());
            setTemplateImg(templateConfig.getTemplateImg());
            setDefaultTemplateImg(templateConfig.getDefaultTemplateImg());
        }};
    }

    /**
     * 保存模板模块
     *
     * @return
     */
    public Boolean saveTemplateModule(SaveTemplateModuleRequest request) {
        PageTemplateConfig templateConfig = pageTemplateConfigRepository.queryById(request.getId());
        if (templateConfig == null) {
            throw new BizException(0, "未找到模板");
        }
        for (SaveTemplateModuleRequest.Module itemModule : request.getModules()) {
            PageModule entity = ModelConverterUtil.toVo(itemModule, PageModule.class);
            entity.setIsShow(itemModule.getShow());
            entity.setConfigId(templateConfig.getId());
            entity.setMallid(request.getMallId());
            entity = entity.ProxyClass(true);
            ServiceUtil.defaultVal(entity);
            pageModuleRepository.saveEntity(entity);
        }
        PageTemplateConfig dbtemplateConfig = templateConfig.ProxyClass();
        ServiceUtil.defaultVal(dbtemplateConfig);
        if (templateConfig.getStatus() == 0) {
            dbtemplateConfig.setStatus(1);
        }
        pageTemplateConfigRepository.saveEntity(dbtemplateConfig);
        return true;
    }

    /**
     * 上线
     *
     * @param request
     * @return
     */
    public Boolean templateOnline(GetByIdAndMallIdRequest request) {
        PageTemplateConfig templateConfig = pageTemplateConfigRepository.queryById(request.getId());
        if (templateConfig == null) {
            throw new BizException(0, "未找到模板配置");
        }
        if (templateConfig.getStatus() != 1) {
            throw new BizException(0, "模板无法上线");
        }
        templateConfig = templateConfig.ProxyClass();
        templateConfig.setStatus(2);
        ServiceUtil.defaultVal(templateConfig);
        pageTemplateConfigRepository.saveEntity(templateConfig);
        return true;
    }
    //endregion
}
