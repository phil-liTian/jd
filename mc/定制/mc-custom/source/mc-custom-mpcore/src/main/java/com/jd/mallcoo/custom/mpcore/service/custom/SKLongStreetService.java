package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.sklongstreet.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.IRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.sklongstreet.SKLongReceiveRecords;
import com.jd.mallcoo.custom.pojo.mongo.custom.sklongstreet.SKMarketingActivitiesConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.sklongstreet.SKMarketingRuleConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

@Service
public class SKLongStreetService extends ServiceBase {
    @Autowired
    private IRepository<SKMarketingActivitiesConfig> skMarketingActivitiesConfigIRepository;
    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;
    @Autowired
    private IRepository<SKLongReceiveRecords> skLongReceiveRecordsIRepository;

    public Boolean saveSKMarketingActivitiesConfig(SaveSKMarketingActivitiesConfigRequest request) {
        SKMarketingActivitiesConfig entity = ModelConverterUtil.toVo(request, SKMarketingActivitiesConfig.class);
        entity.setStatus(0);
        entity.setOperationStatus(1);
        for (SKMarketingRuleConfig skMarketingRuleConfig : entity.getSkMarketingRuleConfigs()) {
            if (StrUtil.isEmpty(skMarketingRuleConfig.getRuleId())) {
                var index = entity.getSkMarketingRuleConfigs().indexOf(skMarketingRuleConfig);
                skMarketingRuleConfig.setRuleId("100" + index);
            }
        }
        entity = entity.CreateEntity(true);
        defaualVal(entity, request);
        skMarketingActivitiesConfigIRepository.saveEntity(entity);
        return true;
    }
    public Boolean changeStartTime(ChangeStartTimeRequest request){
       var config= skMarketingActivitiesConfigIRepository.queryById(request.getId());
       if(config!=null){
           config= config.CreateEntity();
           config.setStartTime(request.getStartTime());
           config.setOperationStatus(1);
           skMarketingActivitiesConfigIRepository.saveEntity(config);
           return  true;
       }
       throw new BizException(0,"配置不存在");
    }

    public Boolean changeStatus(ChangeStatusRequest request) {
        var config = skMarketingActivitiesConfigIRepository.queryById(request.getId());
        if (config != null) {
            config = config.CreateEntity();
            config.setOperationStatus(request.getStatus());
            skMarketingActivitiesConfigIRepository.saveEntity(config);
            return true;
        }
        throw new BizException(0, "配置不存在");
    }

    public Boolean delSKMarketingActivitiesConfig(IdRequest request) {
        return del(skMarketingActivitiesConfigIRepository, SKMarketingActivitiesConfig.class, request);
    }

    public Pager<SKMarketingActivitiesConfigList> sKMarketingActivitiesConfigList(SKMarketingActivitiesConfigListRequest request) {
        var wehre = createMallIdCriteria(request);
        if (request.getType() != null) {
            wehre.and("Type").is(request.getType());
        }
        if (request.getStatus() != null) {
            wehre.and("Status").is(request.getStatus());
        }
        return skMarketingActivitiesConfigIRepository.getPage(request.getPageModel(), wehre, SKMarketingActivitiesConfigList.class);
    }


    public Pager<SKLongReceiveRecordsList> sKLongReceiveRecordsList(SKLongReceiveRecordsListRequest request) {
        var where = createMallIdCriteria(request);
        if (request.getConfigId() != null) {
            where.and("ConfigId").is(request.getConfigId());
        }
        if (request.getBegin() != null && request.getEnd() != null) {
            where.and("CreateTime").gte(request.getBegin()).lte(request.getEnd());
        }
        if (request.getType() != null) {
            where.and("Type").is(request.getType());
        }
        if (!StrUtil.isEmpty(request.getRuleId())) {
            where.and("RuleId").is(request.getRuleId());
        }
        return skLongReceiveRecordsIRepository.getPage(request.getPageModel(), where, SKLongReceiveRecordsList.class);
    }
}
