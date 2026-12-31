package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.henglong.BonusConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.SaveComponentConfigRequest;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.QryWYComponentConfigRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.wuyue.WYComponentConfigRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.BonusConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYComponentConfig;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

@Service
public class YBWYService extends ServiceBase {


    @Autowired
    private WYComponentConfigRepository wyComponentConfigRepository;

    public BizResult<Boolean> saveComponentConfig(SaveComponentConfigRequest request) {
        //实体构建
        WYComponentConfig entity = WYComponentConfig.CreateEntity(WYComponentConfig.class);
        BeanUtils.copyProperties(request, entity);
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        //判断是否是修改
        if(request.getId() <= 0){
            WYComponentConfig globalConfig = wyComponentConfigRepository.getComponentConfigByType(request.getMallID(), request.getComponentType());
            if (globalConfig != null) {
                entity.setId(globalConfig.getId());
            }
        }
        //修改或新增
        WYComponentConfig globalConfigSaveOrUpdate = wyComponentConfigRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>(true);
    }


    public BizResult<Boolean> deleteComponentConfig(IdRequest request) {
        //实体构建
        WYComponentConfig entity = WYComponentConfig.CreateEntity(WYComponentConfig.class);
        entity.setMallid(request.getMallID());
        entity.setId(request.getId());
        defaualVal(entity);
        return new BizResult<>(wyComponentConfigRepository.delById(entity));
    }



    /* 分页 获取 组件配置 内容 列表*/
    public BizResult<Pager<QryWYComponentConfigRes>> getComponentConfigList(BasePageRequest request){
        Pager<QryWYComponentConfigRes> pageInfo = wyComponentConfigRepository.qryComponentConfigPage(request);
        for (QryWYComponentConfigRes configRes : pageInfo.getData()) {
            if (configRes.getCreateTime() != null) {
                configRes.setCreateTimeStr(DateTimeUtil.getLocalDateTimeToStr(configRes.getCreateTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (configRes.getUpdateTime() != null) {
                configRes.setUpdateTimeStr(DateTimeUtil.getLocalDateTimeToStr(configRes.getUpdateTime(), DateTimeUtil.DATETIME_FORMAT));
            }
        }
        return new BizResult<>(pageInfo);
    }


    public BizResult<QryWYComponentConfigRes> getComponentConfig(IdRequest request) {
        WYComponentConfig  globalConfig = wyComponentConfigRepository.getComponentConfigByID(request.getId());
        QryWYComponentConfigRes qryConfigRes = new QryWYComponentConfigRes();
        if (globalConfig == null) {
            return new BizResult<>(qryConfigRes);
        }
        BeanUtils.copyProperties(globalConfig, qryConfigRes);
        return new BizResult<>(qryConfigRes);
    }

}
