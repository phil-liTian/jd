package com.jd.mallcoo.custom.mpcore.service.comm;

import cn.hutool.core.util.StrUtil;
import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.auto.repository.BaseRepository;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.comm.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.IRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.common.PageModuleRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.common.PageTemplateConfigRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.common.PageTemplateRepository;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.CustomRequests;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLogExtend;
import com.jd.mallcoo.custom.pojo.mongo.common.*;
import com.jd.mallcoo.custom.pojo.mongo.common.PageTemplateConfigLog;
import com.jd.mallcoo.custom.pojo.mongo.common.TemplateDevConfig;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import org.springframework.web.reactive.function.client.WebClient;

import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class CustomPageService extends ServiceBase {
    @Autowired
    private PageTemplateRepository pageTemplateRepository;
    @Autowired
    private PageTemplateConfigRepository pageTemplateConfigRepository;
    @Autowired
    private PageModuleRepository pageModuleRepository;
    @Autowired
    private IRepository<OperateLogExtend> operateLogExtendIRepository;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;
    @Autowired
    private BaseRepository<CustomTemplateRequests> CustomTemplateRequestsRepository;
    @Autowired
    private BaseRepository<CustomRequests> CustomRequestsRepository;

    private Integer LOG_TYPE = 1;

    // region 页面配置接口

    /**
     * 页面列表
     *
     * @param request
     * @return
     */
    public Pager<PageListResponse> pageList(BasePageRequestV2 request) {
        var where = createMallIdCriteria(request);
        return pageTemplateRepository.getPage(request.getPageModel(), where, PageListResponse.class);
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
        defaualVal(entity, request);
        pageTemplateRepository.saveEntity(entity);
        return true;
    }

    /**
     * 页面配置下拉
     *
     * @param request
     * @return
     */
    public List<PageListResponse> pageListByMallid(BaseMallIDRequest request) {
        var where = createMallIdCriteria(request);
        return pageTemplateRepository.query(where, PageListResponse.class);
    }
    //endregion

    //region 模板配置

    /**
     * 初始化日志
     *
     * @param entity
     */
    private List<PageModule> initConifgLog(PageTemplateConfig entity) {
        if (entity.getLogs() == null) {
            var submodules = pageModuleRepository.query(createMallIdCriteria(new BaseIdRequest() {{
                setMallID(entity.getMallid());
            }}).and("ConfigId").is(entity.getId()));
            return submodules;
        }
        return entity.getLogs().get(0).getRecord().getPageModules();
    }

    /**
     * 模板列表
     *
     * @param request
     * @return
     */
    public Pager<TemplateListResponse> templateList(TemplateListRequest request) {
        var where = createMallIdCriteria(request);
        if (!StrUtil.isEmpty(request.getName())) {
            contain(where, "Name", request.getName());
        }
        if (request.getStatus() != null) {
            where.and("Status").is(request.getStatus());
        }
//        return pageTemplateConfigRepository.getPage(request.getPageModel(), where, TemplateListResponse.class, null, (x, y) -> {
//            y.setLogs(new ArrayList<>());
//            if (x.getLogs() != null) {
//
//                for (OperateLogExtend<PageTemplateConfigLog> log : x.getLogs()) {
//                    var record = ModelConverterUtil.toVo(log.getRecord(), com.jd.mallcoo.custom.mp.contract.dto.comm.PageTemplateConfigLog.class);
//                    y.getLogs().add(new com.jd.mallcoo.custom.mp.contract.dto.OperateLogExtend<>() {{
//                        setLogId(log.getLogId());
//                        setOperatorName(log.getOperatorName());
//                        setOperatorID(log.getOperatorID());
//                        setRemarks(log.getRemarks());
//                        setOperatorTime(log.getOperatorTime());
//                        setRecord(record);
//                    }});
//                }
//            }
//        });
        var result = pageTemplateConfigRepository.getPage(request.getPageModel(), where, TemplateListResponse.class);
//        var configIds = result.getData().stream().map(x -> x.getId()).collect(Collectors.toList());
//        List<OperateLogExtend> logs = operateLogExtendIRepository.query(Criteria.where("KeyId").in(configIds).and("Type").is(LOG_TYPE));
//        for (TemplateListResponse datum : result.getData()) {
//            datum.setLogs(
//                    logs.stream().filter(x -> x.getKeyId().equals(datum.getId())).map(log -> {
//                        var record = JSON.parseObject(JSON.toJSONString((log.getRecord())),com.jd.mallcoo.custom.mp.contract.dto.comm.PageTemplateConfigLog.class);
//                        return new com.jd.mallcoo.custom.mp.contract.dto.OperateLogExtend<com.jd.mallcoo.custom.mp.contract.dto.comm.PageTemplateConfigLog>() {{
//                            setLogId(log.getLogId());
//                            setOperatorName(log.getOperatorName());
//                            setOperatorID(log.getOperatorID());
//                            setRemarks(log.getRemarks());
//                            setOperatorTime(log.getOperatorTime());
//                            setRecord(record);
//                        }};
//                    }).collect(Collectors.toList()));
//        }
        return result;
    }

    public List<com.jd.mallcoo.custom.mp.contract.dto.OperateLogExtend<com.jd.mallcoo.custom.mp.contract.dto.comm.PageTemplateConfigLog>> gettempLogs(IdRequest request) {
        var logs = operateLogExtendIRepository.query(Criteria.where("KeyId").is(request.getId()).and("Type").is(LOG_TYPE));
        return logs.stream().map(log -> {
            var record = JSON.parseObject(JSON.toJSONString((log.getRecord())), com.jd.mallcoo.custom.mp.contract.dto.comm.PageTemplateConfigLog.class);
            return new com.jd.mallcoo.custom.mp.contract.dto.OperateLogExtend<com.jd.mallcoo.custom.mp.contract.dto.comm.PageTemplateConfigLog>() {{
                setLogId(log.getLogId());
                setOperatorName(log.getOperatorName());
                setOperatorID(log.getOperatorID());
                setRemarks(log.getRemarks());
                setOperatorTime(log.getOperatorTime());
                setRecord(record);
            }};
        }).collect(Collectors.toList());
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
//        wherecount.and("Name").is(request.getName());
        var count = pageTemplateConfigRepository.count(wherecount);
        if (count > 0) {
            throw new BizException(0, String.format("已存在名为：%s的模板或模板编号为：%s的模板", request.getName(), request.getConfigNo()));
        }
        PageTemplateConfig entity = PageTemplateConfig.CreateEntity(PageTemplateConfig.class);
        BeanUtils.copyProperties(request, entity);
        defaualVal(entity, request);
        entity.setStatus(0);
        entity = pageTemplateConfigRepository.saveEntity(entity);
        final PageTemplateConfig finalEntity = entity;
        asyncService.asyncDo(() -> {
            var logData = new PageTemplateConfigLog();
            BeanUtils.copyProperties(finalEntity, logData);
            defaualVal(logData, request);
            for (var i = 1; i <= request.getModuleNum(); i++) {
                String moduleId = "module" + i;
                PageModule pageModule = PageModule.CreateEntity(PageModule.class);
                pageModule.setModuleId(moduleId);
                pageModule.setConfigId(finalEntity.getId());
                pageModule.setName("模块" + i);
                pageModule.setElementList(new ArrayList<>());
                pageModule.setMallid(request.getMallID());
                defaualVal(pageModule, request);
                pageModule = pageModuleRepository.saveEntity(pageModule);
                logData.getPageModules().add(pageModule);
            }
            OperateLogExtend<PageTemplateConfigLog> log = OperateLogExtend.CreateEntity(OperateLogExtend.class);
            log.initData(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "添加页面配置", logData, finalEntity.getId(), "添加页面配置", LOG_TYPE);
            operateLogExtendIRepository.saveEntity(log);
        });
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
        var count = pageTemplateConfigRepository.count(createMallIdCriteria(request).and("Name").is(request.getName()).and("_id").ne(entity.getId()));
        if (count > 0) {
            throw new BizException(0, String.format("已存在名称为%s的模板", request.getName()));
        }
        if (request.getModuleNum() < entity.getModuleNum()) {
            throw new BizException(0, String.format("模板数量不能低于原始模板数量%d", entity.getModuleNum()));
        }
        var logData = new PageTemplateConfigLog();
        BeanUtils.copyProperties(entity, logData);
        BeanUtils.copyProperties(request, logData);
        List<PageModule> logPageModules = ModelConverterUtil.toVos(initConifgLog(entity), PageModule.class);
        PageTemplateConfig dbentity = entity.CreateEntity(true);
        BeanUtils.copyProperties(request, dbentity);
        defaualVal(dbentity, request);
        dbentity.delChange("MallID");
        final var entityId = entity.getId();
        if (entity.getModuleNum() < request.getModuleNum()) {
            for (var i = entity.getModuleNum() + 1; i <= request.getModuleNum(); i++) {
                String moduleId = "module" + i;
                PageModule pageModule = PageModule.CreateEntity(PageModule.class);
                pageModule.setModuleId(moduleId);
                pageModule.setConfigId(entityId);
                pageModule.setName("模块" + i);
                pageModule.setElementList(new ArrayList<>());
                pageModule.setMallid(request.getMallID());
                defaualVal(pageModule, request);
                pageModule = pageModuleRepository.saveEntity(pageModule);
                logPageModules.add(pageModule);
            }

        }
        logData.setPageModules(logPageModules);
        OperateLogExtend<PageTemplateConfigLog> log = OperateLogExtend.CreateEntity(OperateLogExtend.class);
        log.initData(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "修改页面配置", logData, request.getId(), "修改页面配置", LOG_TYPE);
        pageTemplateConfigRepository.saveEntity(dbentity);
        asyncService.asyncDo(() -> {
            operateLogExtendIRepository.saveEntity(log);
        });
        return true;
    }

    /**
     * 删除模板
     *
     * @param request
     * @return
     */
    public Boolean delTemplate(IdRequest request) {
        PageTemplateConfig entity = pageTemplateConfigRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "未找到对应的数据");
        }
        entity = entity.CreateEntity();
        entity.setIsDel(true);
        defaualVal(entity);
        pageTemplateConfigRepository.saveEntity(entity);
        return true;
    }

    /**
     * 复制模板
     *
     * @param request
     * @return
     */
    public Boolean copyTemplate(CopyTemplateRequest request) {
        PageTemplateConfig entity = pageTemplateConfigRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "未找到对应的数据");
        }
        var where = createMallIdCriteria(request);
        where.and("ConfigId").is(entity.getId());
        var modules = pageModuleRepository.query(where);
        for (Long mallid : request.getTargetMallId()) {
            var wherecount = createMallIdCriteria(new BaseIdRequest() {{
                setMallID(mallid);
            }});
            wherecount.and("Name").is(entity.getName());
            var count = pageTemplateConfigRepository.count(wherecount);
            if (count > 0) {
                throw new BizException(0, String.format("目标商场%d已存在%s模板", mallid, entity.getName()));
            }
            PageTemplateConfig targetTemplate = PageTemplateConfig.CreateEntity(PageTemplateConfig.class);
            BeanUtils.copyProperties(entity, targetTemplate);
            targetTemplate.setId(0);
            targetTemplate.setMallid(mallid);
            targetTemplate = pageTemplateConfigRepository.saveEntity(targetTemplate);
            var logData = new PageTemplateConfigLog();
            BeanUtils.copyProperties(targetTemplate, logData);
            for (PageModule module : modules) {
                PageModule moduleEntity = PageModule.CreateEntity(PageModule.class);
                BeanUtils.copyProperties(module, moduleEntity);
                moduleEntity.setId(0);
                moduleEntity.setConfigId(targetTemplate.getId());
                moduleEntity.setMallid(mallid);
                logData.getPageModules().add(moduleEntity);
                pageModuleRepository.saveEntity(moduleEntity);
            }
            PageTemplateConfig finalTargetTemplate = targetTemplate;
            asyncService.asyncDo(() -> {
                OperateLogExtend<PageTemplateConfigLog> log = OperateLogExtend.CreateEntity(OperateLogExtend.class);
                log.initData(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "创建配置", logData, finalTargetTemplate.getId(), String.format("从%d(Mallid)复制id为%d的配置", entity.getMallid(), entity.getId()), LOG_TYPE);
                operateLogExtendIRepository.saveEntity(log);
            });

        }
        return true;
    }

    /**
     * 保存开发配置
     *
     * @param request
     * @return
     */
    public Boolean saveDevConfig(SaveDevConfigRequest request) {
        PageTemplateConfig entity = pageTemplateConfigRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "未找到模板配置");
        }
        entity.setDevConfig(new TemplateDevConfig() {{
            setUpdatePushUrl(request.getUpdatePushUrl());
        }});
        var logData = new PageTemplateConfigLog();
        logData.setPageModules(initConifgLog(entity));
        BeanUtils.copyProperties(entity, logData);
        entity = entity.CreateEntity();
        entity.setDevConfig(new TemplateDevConfig() {{
            setUpdatePushUrl(request.getUpdatePushUrl());
        }});
        pageTemplateConfigRepository.saveEntity(entity);
        PageTemplateConfig finalEntity = entity;
        asyncService.asyncDo(() -> {
            OperateLogExtend<PageTemplateConfigLog> log = OperateLogExtend.CreateEntity(OperateLogExtend.class);
            log.initData(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "修改开发配置", logData, finalEntity.getId(), "修改开发配置", LOG_TYPE);
            operateLogExtendIRepository.saveEntity(log);
        });


        return true;
    }

    /**
     * 模板详情
     *
     * @param request
     * @return
     */
    public TemplateDetailResponse templateDetail(IdRequest request) {
        var templateConfig = pageTemplateConfigRepository.queryById(request.getId());
        var where = createMallIdCriteria(request);
        where.and("ConfigId").is(templateConfig.getId());
        var list = pageModuleRepository.query(where, SaveTemplateModuleRequest.Module.class, (x, y) -> {
            y.setMallID(x.getMallid());
        }, q -> q.with(Sort.by(Sort.Direction.ASC, "Index")));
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
        var templateConfig = pageTemplateConfigRepository.queryById(request.getId());
        if (templateConfig == null) {
            throw new BizException(0, "未找到模板");
        }
        var logData = new PageTemplateConfigLog();
        BeanUtils.copyProperties(templateConfig, logData);
        var devconfig = templateConfig.getDevConfig();
        WebClient client = null;
        for (SaveTemplateModuleRequest.Module itemModule : request.getModules()) {
            PageModule entity = ModelConverterUtil.toVo(itemModule, PageModule.class);
            entity.setConfigId(templateConfig.getId());
            entity = entity.CreateEntity(true);
            defaualVal(entity, request);
            var source = pageModuleRepository.queryById(itemModule.getId());
            pageModuleRepository.saveEntity(entity);
            if (devconfig != null && !StrUtil.isBlankIfStr(devconfig.getUpdatePushUrl())) {
                SaveTemplateModuleRequest.Module sourceModule = null;
                if (source != null) {
                    sourceModule = ModelConverterUtil.toVo(source, SaveTemplateModuleRequest.Module.class);
                }
                if (client == null) {
                    client = WebClient.create();
                }
                SaveTemplateModuleRequest.Module finalSourceModule = sourceModule;
                try {
                    var responseSpec = client.post().uri(devconfig.getUpdatePushUrl()).bodyValue(
                            new IdRequestExtendsRequest() {{
                                setId(templateConfig.getId());
                                setMallID(request.getMallID());
                                setSource(finalSourceModule);
                                setNewModule(itemModule);
                            }}).retrieve();
                    var mono = responseSpec.bodyToMono(String.class);
                    logger.info(mono.block());
                } catch (Exception ex) {
                    logger.warn(devconfig.getUpdatePushUrl());
                }
            }
            logData.getPageModules().add(entity);
            logger.info(entity.toString());
        }
        initConifgLog(templateConfig);
        PageTemplateConfig dbtemplateConfig = templateConfig.CreateEntity();
        defaualVal(dbtemplateConfig, request);
        if (templateConfig.getStatus() == 0) {
            dbtemplateConfig.setStatus(1);
            logData.setStatus(1);
        }
        pageTemplateConfigRepository.saveEntity(dbtemplateConfig);

        asyncService.asyncDo(() -> {
            OperateLogExtend<PageTemplateConfigLog> log = OperateLogExtend.CreateEntity(OperateLogExtend.class);
            log.initData(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "修改模块配置", logData, request.getId(), "修改模块配置", LOG_TYPE);
            operateLogExtendIRepository.saveEntity(log);
        });
        return true;
    }

    /**
     * 上线
     *
     * @param request
     * @return
     */
    public Boolean templateOnline(IdRequest request) {
        var templateConfig = pageTemplateConfigRepository.queryById(request.getId());
        if (templateConfig == null) {
            throw new BizException(0, "未找到模板配置");
        }
        if (templateConfig.getStatus() != 1) {
            throw new BizException(0, "模板无法上线");
        }
        var pagemodules = initConifgLog(templateConfig);
        var logData = new PageTemplateConfigLog();
        templateConfig.setStatus(2);
        BeanUtils.copyProperties(templateConfig, logData);
        logData.setPageModules(pagemodules);
        templateConfig = templateConfig.CreateEntity();
        templateConfig.setStatus(2);
        defaualVal(templateConfig);
        pageTemplateConfigRepository.saveEntity(templateConfig);
        asyncService.asyncDo(() -> {
            OperateLogExtend<PageTemplateConfigLog> log = OperateLogExtend.CreateEntity(OperateLogExtend.class);
            log.initData(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "操作上线", logData, request.getId(), "操作上线", LOG_TYPE);
            operateLogExtendIRepository.saveEntity(log);
        });
        return true;
    }

    public Boolean rollback(RollbackRequest request) {
        var templateConfig = pageTemplateConfigRepository.queryById(request.getId());
        if (templateConfig == null) {
            throw new BizException(0, "未找到模板配置");
        }
        List<OperateLogExtend> logs = operateLogExtendIRepository.query(Criteria.where("KeyId").is(request.getId()).and("Type").is(LOG_TYPE));
        if (logs.get(0).getLogId().equals(request.getLogId())) {
            throw new BizException(0, "退回的版本与当前版本一致");
        }
        if (logs.get(0).getPractical().contains(request.getLogId())) {
            throw new BizException(0, "当前版本与退回版本属于同一版本");
        }
        var logData = logs.stream().filter(x -> x.getLogId().equals(request.getLogId())).findFirst();
        if (logData.isEmpty()) {
            throw new BizException(0, String.format("当前模板中未找到日志id为%s的记录", request.getLogId()));
        }
        PageTemplateConfig entity = templateConfig.CreateEntity();
        PageTemplateConfigLog record = JSON.parseObject(JSON.toJSONString((logData.get().getRecord())), PageTemplateConfigLog.class);
        BeanUtils.copyProperties(record, entity);
        List<Long> moduleids = new ArrayList<>();
        var submodules = pageModuleRepository.query(createMallIdCriteria(new BaseIdRequest() {{
            setMallID(request.getMallID());
        }}).and("ConfigId").is(request.getId()));

        for (PageModule pageModule : record.getPageModules()) {
            PageModule moduleEntity = pageModule.CreateEntity(true);
            pageModuleRepository.saveEntity(moduleEntity);
            moduleids.add(moduleEntity.getId());
        }
        var delmoudles = submodules.stream().filter(x -> !moduleids.contains(x.getId())).collect(Collectors.toList());
        for (PageModule delmoudle : delmoudles) {
            delmoudle = delmoudle.CreateEntity();
            delmoudle.setIsDel(true);
            pageModuleRepository.saveEntity(delmoudle);
        }
        pageTemplateConfigRepository.saveEntity(entity);
        asyncService.asyncDo(() -> {
            OperateLogExtend<PageTemplateConfigLog> log = OperateLogExtend.CreateEntity(OperateLogExtend.class);
            log.initData(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "退回版本", record, request.getId(), String.format("退回%s版本", request.getLogId()), LOG_TYPE);
            operateLogExtendIRepository.saveEntity(log);
        });
        return true;
    }


    public Boolean refTemplateLog(BaseMallIDRequest request) {
        var logs = operateLogExtendIRepository.query(Criteria.where("Type").is(null));
        for (OperateLogExtend log : logs) {
            log = log.CreateEntity();
            log.setType(LOG_TYPE);
            operateLogExtendIRepository.saveEntity(log);
        }
//
//        var list = pageTemplateConfigRepository.query();
//        for (PageTemplateConfig pageTemplateConfig : list) {
//            if(pageTemplateConfig.getLogs()!=null){
//                for (OperateLogExtend<PageTemplateConfigLog> log : pageTemplateConfig.getLogs()) {
//                    log = log.CreateEntity(true);
//                    log.setKeyId(pageTemplateConfig.getId());
//                    operateLogExtendIRepository.saveEntity(log);
//                }
//                PageTemplateConfig dbpageTemplateConfig = pageTemplateConfig.CreateEntity();
//                dbpageTemplateConfig.setLogs(null);
//                pageTemplateConfigRepository.saveEntity(dbpageTemplateConfig);
//            }
//        }
        return true;
    }
    //endregion

    //region 模板流量统计
    public TemplateDemographicResponse TemplateDemographic(TemplateDemographicRequest request) {
        var where = Criteria.where("Day").is(request.getDay());
        if (request.getMallID() != null && request.getMallID() > 0) {
            where.and("Mallid").is(request.getMallID());
        }
        if (request.getConfigId() != null && request.getConfigId() > 0) {
            where.and("ConfigId").is(request.getConfigId());
        }
        TemplateDemographicResponse result = new TemplateDemographicResponse();
        var list = CustomTemplateRequestsRepository.query(where);
        for (CustomTemplateRequests customTemplateRequests : list) {
            result.getSource().add(new TemplateDemographicData() {{
                setDay(customTemplateRequests.getDay());
                setCount(customTemplateRequests.getCount());
                setConfigId(customTemplateRequests.getConfigId());
                setMallid(customTemplateRequests.getMallid());
                setConfigName(customTemplateRequests.getConfigName());
                setConfigNo(customTemplateRequests.getConfigNo());
                setId(customTemplateRequests.getId());
            }});
        }
        return result;
    }

    public List<String> getDays(BaseMallIDRequest request) {
        var query = new Query(new Criteria());
        query.limit(1).skip(0).with(Sort.by(Sort.Direction.ASC, "_id"));
        var data = CustomTemplateRequestsRepository.query(query);
        var time = LocalDateTime.of(data.get(0).getCreateTime().toLocalDate(), LocalTime.MIN);
        LocalDateTime now = LocalDateTime.now();
        List<String> result = new ArrayList<>();
        while (now.isAfter(time)) {
            result.add(DateTimeUtil.getLocalDateTimeToStr(time, DateTimeUtil.YEAR_MONTH_DAY_FORMAT));
            time = time.plusDays(1);
        }
        return result;
    }


    public TemplateDemographicResponse CustomGraphic(TemplateDemographicRequest request) {
        var where = Criteria.where("Day").is(request.getDay());
        TemplateDemographicResponse result = new TemplateDemographicResponse();
        var list = CustomRequestsRepository.query(where);
        for (CustomRequests customTemplateRequests : list) {
            result.getSource().add(new TemplateDemographicData() {{
                setDay(customTemplateRequests.getDay());
                setCount(customTemplateRequests.getCount());
                setConfigName(customTemplateRequests.getPath());
                setId(customTemplateRequests.getId());
            }});
        }
        return result;
    }
    public List<String> getCustomGraphicDays(BaseMallIDRequest request) {
        var query = new Query(new Criteria());
        query.limit(1).skip(0).with(Sort.by(Sort.Direction.ASC, "_id"));
        var data = CustomRequestsRepository.query(query);
        var time = LocalDateTime.of(data.get(0).getCreateTime().toLocalDate(), LocalTime.MIN);
        LocalDateTime now = LocalDateTime.now();
        List<String> result = new ArrayList<>();
        while (now.isAfter(time)) {
            result.add(DateTimeUtil.getLocalDateTimeToStr(time, DateTimeUtil.YEAR_MONTH_DAY_FORMAT));
            time = time.plusDays(1);
        }
        return result;
    }

    //endregion


}
