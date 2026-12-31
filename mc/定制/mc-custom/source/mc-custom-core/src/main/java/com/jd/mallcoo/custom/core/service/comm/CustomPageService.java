package com.jd.mallcoo.custom.core.service.comm;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.auto.repository.BaseRepository;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.dto.comm.*;
import com.jd.mallcoo.custom.core.repository.mongo.comm.PageModuleRepository;
import com.jd.mallcoo.custom.core.repository.mongo.comm.PageTemplateConfigRepository;
import com.jd.mallcoo.custom.core.repository.mongo.comm.PageTemplateRepository;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.common.CustomTemplateRequests;
import com.jd.mallcoo.custom.pojo.mongo.common.Element;
import com.jd.mallcoo.custom.pojo.mongo.common.PageModule;
import com.jd.mallcoo.custom.pojo.mongo.common.PageTemplateConfig;
import com.jd.mallcoo.custom.pojo.mongo.test.TestEntity;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Service
public class CustomPageService extends ServiceBase {
    @Autowired
    private PageTemplateRepository pageTemplateRepository;
    @Autowired
    private PageTemplateConfigRepository pageTemplateConfigRepository;
    @Autowired
    private PageModuleRepository pageModuleRepository;

    @Autowired
    private BaseRepository<CustomTemplateRequests> CustomTemplateRequestsRepository;
    @Resource
    private AsyncService asyncService;

    public List<ModulResponse> getModuls(IdRequest request) {
        var config = pageTemplateConfigRepository.queryById(request.getId());
        if (config == null) {
            throw new BizException(0, "未找到对应的模板");
        }
        if (config.getStatus() != 2) {
            throw new BizException(0, "模板未上线");
        }
        return pageModuleRepository.query(Criteria.where("ConfigId").is(config.getId()), ModulResponse.class,null,q->q.with(Sort.by(Sort.Direction.ASC,"Index")));
    }

    public List<ModulResponse> getModulsByName(ModulsByNameRequest request) {
        var config = getTemplateByName(request);
        return pageModuleRepository.query(Criteria.where("ConfigId").is(config.getId()), ModulResponse.class,null,q->q.with(Sort.by(Sort.Direction.ASC,"Index")));
    }

    public ModulResponse getModule(ModuleRequest request) {
        var config = getTemplateByName(request);
        var where = createMallIdCriteria(request).and("ConfigId").is(config.getId()).and("ModuleId").is(request.getModuleId());
        var entity = pageModuleRepository.queryOne(where);
        if (entity == null) {
            throw new BizException(0, "未找到模块");
        }
        return ModelConverterUtil.toVo(entity, ModulResponse.class);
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
        if (config.getStatus() != 2) {
            throw new BizException(0, "模板未上线");
        }
        asyncService.asyncDo(() -> {
            var now = DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), DateTimeUtil.YEAR_MONTH_DAY_FORMAT);
            String key=String.format("CustomPage_%d_%d_%s",config.getMallid(),config.getId(), now);
            try {
                if (redisUtils.getLock(key, 1000, 1000L)) {
                    var requestData = CustomTemplateRequestsRepository.queryOne(Criteria.where("Mallid").is(config.getMallid()).and("ConfigId").is(config.getId()).and("Day").is(now));
                    var count = 0L;
                    if (requestData == null) {
                        requestData = CustomTemplateRequests.CreateEntity(CustomTemplateRequests.class);
                        requestData.setDay(now);
                        requestData.setConfigName(config.getName());
                        requestData.setMallid(request.getMallID());
                        requestData.setConfigNo(config.getConfigNo());
                        requestData.setConfigId(config.getId());
                    } else {
                        count = requestData.getCount();
                        requestData = requestData.CreateEntity();
                    }
                    count += 1;
                    requestData.setCount(count);
                    CustomTemplateRequestsRepository.saveEntity(requestData);
                }
            } finally {
                redisUtils.releaseLock(key);
            }
        });
        return config;
    }

    /**
     * 广告位查询
     * @param request
     * @return
     */
    public List<AdListModel> adList(AdListRequest request) {
        if(StringUtils.isBlank(request.getModuleId()))
            return new ArrayList<>();
        PageModule module = pageModuleRepository.queryOne(Criteria.where("moduleId")
                .is(request.getModuleId()).and("MallID").is(request.getMallID()));
        List<AdListModel> adList = new ArrayList<>();
        if(module!=null && !CollectionUtils.isEmpty(module.getElementList()))
        {
            for (Element element : module.getElementList()) {
                if(element.getProperty()!= null)
                {
                    AdListModel adListModel = new AdListModel();
                    if(element.getProperty().containsKey("ADID"))
                    {
                        adListModel.setAdId(element.getProperty().get("ADID").getValue());
                    }
                    if(element.getProperty().containsKey("ADPIC"))
                    {
                        adListModel.setAdPic(formatImgUrl(element.getProperty().get("ADPIC").getValue()));
                    }
                    if(element.getProperty().containsKey("ADTITLE"))
                    {
                        adListModel.setAdName(element.getProperty().get("ADTITLE").getValue());
                    }
                    if(element.getProperty().containsKey("ADURL"))
                    {
                        adListModel.setAdUrl(element.getProperty().get("ADURL").getValue());
                    }
                    adList.add(adListModel);
                }
            }
        }
        return adList;
    }
}
