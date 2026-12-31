package com.jd.paas.custom.mp.core.service.page;

import cn.hutool.core.collection.CollUtil;
import cn.hutool.core.util.StrUtil;
import com.google.common.collect.Lists;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.AdviceConvert;
import com.jd.paas.custom.common.utils.JsonUtil;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.mp.contract.base.GetByIdAndMallIdRequest;
import com.jd.paas.custom.mp.contract.request.page.*;
import com.jd.paas.custom.mp.contract.response.page.PageListResponse;
import com.jd.paas.custom.mp.contract.response.page.TemplateDetailResponse;
import com.jd.paas.custom.mp.contract.response.page.TemplateListResponse;
import com.jd.paas.custom.mp.core.repository.mongo.page.PageModuleDraftRepository;
import com.jd.paas.custom.mp.core.repository.mongo.page.PageModuleRepository;
import com.jd.paas.custom.mp.core.repository.mongo.page.PageTemplateConfigRepository;
import com.jd.paas.custom.mp.core.repository.mongo.page.PageTemplateRepository;
import com.jd.paas.custom.mp.core.service.ServiceUtil;
import com.jd.paas.custom.pojo.mongo.page.PageModule;
import com.jd.paas.custom.pojo.mongo.page.PageModuleDraft;
import com.jd.paas.custom.pojo.mongo.page.PageTemplate;
import com.jd.paas.custom.pojo.mongo.page.PageTemplateConfig;
import io.swagger.models.auth.In;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.BooleanUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.redis.core.StringRedisTemplate;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.Comparator;
import java.util.Date;
import java.util.List;
import java.util.concurrent.TimeUnit;
import java.util.stream.Collectors;

@Service
@Slf4j
public class CustomPageService   {
    @Autowired
    private PageTemplateRepository pageTemplateRepository;
    @Autowired
    private PageTemplateConfigRepository pageTemplateConfigRepository;
    @Autowired
    private PageModuleRepository pageModuleRepository;
    @Autowired
    private PageModuleDraftRepository pageModuleDraftRepository;
    @Autowired
    private StringRedisTemplate stringRedisTemplate;

    private static final List<Integer> IGNORE_STATUS = Lists.newArrayList(1, 3);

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
        var result = pageTemplateRepository.getPageList(where,request, DBConst.ID, Sort.Direction.DESC,
                PageListResponse.class,null);
        return result;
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
        return pageTemplateConfigRepository.getPageList(where, request, DBConst.ID, Sort.Direction.DESC,
                TemplateListResponse.class, (entity, response) -> {
                    if (entity.getStatus() == 1 && BooleanUtils.isFalse(entity.getDraft())) {
                        response.setStatus(2);
                    }
                    if (BooleanUtils.isTrue(entity.getDraft())
                            && entity.getOnlineDate() != null
                            && entity.getOnlineDate().before(new Date())
                            && BooleanUtils.isFalse(entity.getOffline())
                            && !IGNORE_STATUS.contains(entity.getStatus())) {
                        response.setStatus(2);
                    }
                });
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
        entity.setStatus(3);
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

        // 查询现有的未删除的PageModule和PageModuleDraft
        Query moduleQuery = new Query(Criteria.where("ConfigId").is(entity.getId())
                .and("MallID").is(request.getMallId())
                .and(DBConst.IS_DEL).is(false));
        List<PageModule> existingModules = pageModuleRepository.getList(moduleQuery);
        List<PageModuleDraft> existingDrafts = pageModuleDraftRepository.getList(moduleQuery);

        // 计算现有的最大模块数量（取PageModule和PageModuleDraft中的最大值）
        int existingModuleCount = existingModules.size();
        int existingDraftCount = existingDrafts.size();
        int maxExistingCount = Math.max(existingModuleCount, existingDraftCount);

        // 如果请求的模块数量小于现有的模块数量，则报错
        if (request.getModuleNum() < maxExistingCount) {
            throw new BizException(0, String.format("模板数量不能低于现有模板数量%d", maxExistingCount));
        }

        PageTemplateConfig dbentity = entity.ProxyClass();
        BeanUtils.copyProperties(request, dbentity);
        dbentity.setMallid(request.getMallId());
        ServiceUtil.defaultVal(dbentity);
        final var entityId = entity.getId();

        // 处理PageModule：如果需要新增模块
        if (existingModuleCount < request.getModuleNum()) {
            for (var i = existingModuleCount + 1; i <= request.getModuleNum(); i++) {
                String moduleId = "module" + i;
                PageModule pageModule = PageModule.CreateEntity(PageModule.class);
                pageModule.setModuleId(moduleId);
                pageModule.setConfigId(entityId);
                pageModule.setName("模块" + i);
                pageModule.setIndex(i);
                pageModule.setElementList(new ArrayList<>());
                pageModule.setIsShow(false);
                pageModule.setShowLink(true);
                pageModule.setShowDelEle(true);
                pageModule.setShowAddEle(true);
                pageModule.setMallid(request.getMallId());
                ServiceUtil.defaultVal(pageModule);
                pageModuleRepository.insert(pageModule);
            }
        }

        // 处理PageModuleDraft：如果需要新增模块
        if (existingDraftCount > 0 && existingDraftCount < request.getModuleNum()) {
            for (var i = existingDraftCount + 1; i <= request.getModuleNum(); i++) {
                String moduleId = "module" + i;
                PageModuleDraft pageModuleDraft = PageModuleDraft.CreateEntity(PageModuleDraft.class);
                pageModuleDraft.setModuleId(moduleId);
                pageModuleDraft.setConfigId(entityId);
                pageModuleDraft.setName("模块" + i);
                pageModuleDraft.setIndex(i);
                pageModuleDraft.setElementList(new ArrayList<>());
                pageModuleDraft.setIsShow(false);
                pageModuleDraft.setShowLink(true);
                pageModuleDraft.setShowDelEle(true);
                pageModuleDraft.setShowAddEle(true);
                pageModuleDraft.setMallid(request.getMallId());
                ServiceUtil.defaultVal(pageModuleDraft);
                pageModuleDraftRepository.insert(pageModuleDraft);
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
        List<SaveTemplateModuleRequest.Module> list;
        // 优先查看草稿, 草稿不存在时查看已发布模块
        List<PageModuleDraft> drafts = pageModuleDraftRepository.getList(new Query(where));
        if (CollUtil.isNotEmpty(drafts)) {
            list = ModelConverterUtil.toVos(drafts,
                    SaveTemplateModuleRequest.Module.class, new AdviceConvert<PageModuleDraft,SaveTemplateModuleRequest.Module>() {
                        @Override
                        public void adviceConvert(PageModuleDraft o1, SaveTemplateModuleRequest.Module o2) {
                            o2.setShow(o1.getIsShow());
                        }
                    });
        } else {
            List<PageModule> modules = pageModuleRepository.getList(new Query(where));
            list = ModelConverterUtil.toVos(modules,
                    SaveTemplateModuleRequest.Module.class, new AdviceConvert<PageModule,SaveTemplateModuleRequest.Module>() {
                        @Override
                        public void adviceConvert(PageModule o1, SaveTemplateModuleRequest.Module o2) {
                            o2.setShow(o1.getIsShow());
                        }
                    });
        }

        List<SaveTemplateModuleRequest.Module> sortedList = list.stream()
                .peek(e -> e.setIndex(e.getIndex() == null ? 99 : e.getIndex()))
                .sorted(Comparator.comparing(SaveTemplateModuleRequest.Module::getIndex)).collect(Collectors.toList());
        for (SaveTemplateModuleRequest.Module module : list) {
            module.setMallId(request.getMallId());
            module.getElementList().sort(Comparator.comparingInt(SaveTemplateModuleRequest.Element::getWeight));
        }
        return new TemplateDetailResponse() {{
            setModules(sortedList);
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
        // 确保同一时间只有一个相同id的请求
        String lockKey = "template:module:save:lock:" + request.getId();
        String lockValue = String.valueOf(System.currentTimeMillis());
        Boolean lockAcquired = stringRedisTemplate.opsForValue().setIfAbsent(lockKey, lockValue, 30, TimeUnit.SECONDS);

        if (Boolean.FALSE.equals(lockAcquired)) {
            throw new BizException(0, "操作过于频繁，请稍后重试");
        }
        try {
            PageTemplateConfig templateConfig = pageTemplateConfigRepository.queryById(request.getId());
            if (templateConfig == null) {
                throw new BizException(0, "未找到模板");
            }
            // 清理旧的草稿
            pageModuleDraftRepository.batchDel(templateConfig.getId(), request.getMallId());

            for (SaveTemplateModuleRequest.Module itemModule : request.getModules()) {
                PageModuleDraft entity = ModelConverterUtil.toVo(itemModule, PageModuleDraft.class);
                entity.setIsShow(itemModule.getShow());
                entity.setConfigId(templateConfig.getId());
                entity.setMallid(request.getMallId());
                entity = entity.ProxyClass(true);
                ServiceUtil.defaultVal(entity);
                pageModuleDraftRepository.insert(entity);
            }
            // 保存并发布
            if (BooleanUtils.isFalse(request.getIsSaveDraft())) {
                this.templateOnline(new TemplateOnlineRequest() {{
                    setId(request.getId());
                    setOnlineDate(request.getOnlineDate());
                }});
            } else {
                // 仅保存草稿，按当前状态设置为上线/下线草稿
                Integer currentStatus = templateConfig.getStatus();
                int afterStatus = 0;
                switch (currentStatus) {
                    case 1:
                    case 2:
                        afterStatus = 1;
                        break;
                    case 3:
                    case 4:
                        afterStatus = 4;
                        break;
                    default:
                }
                Update update = Update.update("Status", afterStatus);
                update.set("Draft", true);
                pageTemplateConfigRepository.updateOne(templateConfig.getId(), update);
            }
        } finally {
            // 释放锁
            stringRedisTemplate.delete(lockKey);
        }
        return true;
    }

    /**
     * 上线
     *
     * @param request
     * @return
     */
    public Boolean templateOnline(TemplateOnlineRequest request) {
        PageTemplateConfig templateConfig = pageTemplateConfigRepository.queryById(request.getId());
        if (templateConfig == null) {
            throw new BizException(0, "未找到模板配置");
        }
        Date now = new Date();
        // 默认立即上线
        if (request.getOnlineDate() == null) {
            templateConfig.setOnlineDate(now);
            this.copyDraftToOnline(templateConfig);
            return true;
        }
        if (request.getOnlineDate().before(now)) {
             // 允许1分钟的时间误差，避免前端传递当前时间时由于网络延迟导致的问题
             long timeTolerance = 60 * 1000; // 1分钟
             if (request.getOnlineDate().getTime() < System.currentTimeMillis() - timeTolerance) {
                  throw new BizException(0, "上线时间只能设置当前及未来时间");
             }
        }

        templateConfig = templateConfig.ProxyClass();
        templateConfig.setOnlineDate(request.getOnlineDate());
        templateConfig.setDraft(false);
        templateConfig.setStatus(2);
        templateConfig.setOffline(false);
        ServiceUtil.defaultVal(templateConfig);
        pageTemplateConfigRepository.saveEntity(templateConfig);
        return true;
    }

    /**
     * 将草稿模块复制到正式模块
     *
     * @param template
     */
    /**
     * 下线
     *
     * @param request
     * @return
     */
    public Boolean templateOffline(GetByIdAndMallIdRequest request) {
        PageTemplateConfig templateConfig = pageTemplateConfigRepository.queryById(request.getId());
        if (templateConfig == null) {
            throw new BizException(0, "未找到模板配置");
        }
        Update update = new Update();
        // 上线-草稿：直接操作下架是下架-草稿；其余状态直接下架
        if (templateConfig.getStatus() == 1) {
            update.set("Status", 4);
            update.set("Draft", true);
            update.set("Offline", true);
        } else {
            update.set("Status", 3);
            update.set("Draft", false);
            update.set("Offline", true);
        }

        pageTemplateConfigRepository.updateOne(templateConfig.getId(), update);
        return true;
    }

    private void copyDraftToOnline(PageTemplateConfig template) {
        Query draftQuery = new Query(Criteria.where("ConfigId").is(template.getId())
                .and("MallID").is(template.getMallid())
                .and(DBConst.IS_DEL).is(false));
        List<PageModuleDraft> drafts = pageModuleDraftRepository.getList(draftQuery);
        if (CollUtil.isEmpty(drafts)) {
            return;
        }

        // 删除旧的正式模块
        Query officialQuery = new Query(Criteria.where("ConfigId").is(template.getId())
                .and("MallID").is(template.getMallid()));
        Update update = Update.update("IsDel", true);
        pageModuleRepository.updateMany(officialQuery, update);
        // 删除草稿
        pageModuleDraftRepository.updateMany(officialQuery, update);

        // 创建新的正式模块
        for (PageModuleDraft draft : drafts) {
            PageModule official = ModelConverterUtil.toVo(draft,PageModule.class);
            official.setId(0);  // 重置id，让自增机制生成新的id，避免与软删除的记录冲突
            official.setDel(false);
            ServiceUtil.defaultVal(official);
            log.info("save"+ JsonUtil.obj2String(official));
            pageModuleRepository.insert(official);
        }

        // 更新模板状态为上线
        Update templateUpdate = Update.update("Status", 2);
        templateUpdate.set("Draft", false);
        pageTemplateConfigRepository.updateOne(template.getId(), templateUpdate);
    }

    //endregion
}
