package com.jd.paas.custom.service.core.service.comm;

import cn.hutool.core.util.StrUtil;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.DateTimeUtil;
import com.jd.paas.custom.common.utils.RedisUtils;
import com.jd.paas.custom.pojo.mongo.page.CustomTemplateRequests;
import com.jd.paas.custom.pojo.mongo.page.PageTemplateConfig;
import com.jd.paas.custom.service.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.service.contract.request.ModulsByNameRequest;
import com.jd.paas.custom.service.contract.response.ModuleResponse;
import com.jd.paas.custom.service.core.repository.mongo.page.CustomTemplateRequestsRepository;
import com.jd.paas.custom.service.core.repository.mongo.page.PageModuleRepository;
import com.jd.paas.custom.service.core.repository.mongo.page.PageTemplateConfigRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.List;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.ExecutorService;

@Service
public class CustomPageService{
    @Autowired
    private PageTemplateConfigRepository pageTemplateConfigRepository;
    @Autowired
    private PageModuleRepository pageModuleRepository;

    @Autowired
    private CustomTemplateRequestsRepository customTemplateRequestsRepository;
    @Autowired
    private ExecutorService threadPoolExecutor;

    @Autowired
    protected RedisUtils redisUtils;

    public List<ModuleResponse> getModulsByName(ModulsByNameRequest request) {
        PageTemplateConfig config = getTemplateByName(request);
        return pageModuleRepository.queryListByConfigId(config.getId(),config.getMallid());
    }

    protected Criteria createMallIdCriteria(BaseMallIdRequest request) {
        return Criteria.where("MallID").is(request.getMallId());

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
        CompletableFuture.runAsync(()->{
            var now = DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), DateTimeUtil.YEAR_MONTH_DAY_FORMAT);
            String key=String.format("CustomPage_%d_%d_%s",config.getMallid(),config.getId(), now);
            try {
                if (redisUtils.getLock(key, 1000, 1000L)) {
                    var requestData = customTemplateRequestsRepository.queryOne(Criteria.where("Mallid").is(config.getMallid()).and("ConfigId").is(config.getId()).and("Day").is(now));
                    var count = 0L;
                    if (requestData == null) {
                        requestData = new CustomTemplateRequests();
                        requestData.setDay(now);
                        requestData.setConfigName(config.getName());
                        requestData.setMallid(request.getMallId());
                        requestData.setConfigNo(config.getConfigNo());
                        requestData.setConfigId(config.getId());
                    } else {
                        count = requestData.getCount();
                        requestData = requestData.CreateEntity();
                    }
                    count += 1;
                    requestData.setCount(count);
                    customTemplateRequestsRepository.insert(requestData);
                }
            } finally {
                redisUtils.releaseLock(key);
            }
            },threadPoolExecutor);
        return config;
    }


}
