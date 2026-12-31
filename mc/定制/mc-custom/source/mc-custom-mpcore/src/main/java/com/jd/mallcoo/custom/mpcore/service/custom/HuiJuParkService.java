package com.jd.mallcoo.custom.mpcore.service.custom;


import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.park.UpdateParkPromotionConfigRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjpark.GetParkPromotionConfigResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.OrderConciseOperateLogRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.hj.park.HJParkPromotionConfigRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.park.HJParkPromotionConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.Collections;
import java.util.List;

@Service
public class HuiJuParkService extends ServiceBase {

    @Autowired
    private HJParkPromotionConfigRepository parkPromotionConfigRepository;
    @Autowired
    private OrderConciseOperateLogRepository operateLogRepository;


    public GetParkPromotionConfigResponse getPromotionConfig(BaseMallIDRequest request){

        Criteria carConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = parkPromotionConfigRepository.queryOne(carConfigWhere);
        if(baseConfig != null){
            return ModelConverterUtil.toVo(baseConfig, GetParkPromotionConfigResponse.class);
        }
        throw new BizException(0, "暂无配置");
    }

    public Boolean updatePromotionConfig(UpdateParkPromotionConfigRequest request){

        //实体构建
        HJParkPromotionConfig entity = ModelConverterUtil.toVo(request, HJParkPromotionConfig.class);
        entity = entity.CreateEntity(true);
        entity.setMallid(request.getMallID());

        Criteria carConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = parkPromotionConfigRepository.queryOne(carConfigWhere);
        if(baseConfig != null){
            entity.setId(baseConfig.getId());
        }
        defaualVal(entity);

        String message = getLogMessage(entity);
        var log = new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), message);
        operateLogRepository.save(request.getMallID(), DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), DateTimeUtil.yyyyMMddHHmmssSSS), HJParkPromotionConfig.class.getName(), log);

        //修改或新增
        HJParkPromotionConfig globalConfigSaveOrUpdate = parkPromotionConfigRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }

        return true;
    }

    private static String getLogMessage(HJParkPromotionConfig entity) {
        Integer validityType = entity.getValidityType() != null ? entity.getValidityType() : -1; // 默认值 -1 表示未设置
        Integer periodicRule = entity.getPeriodicRule() != null ? entity.getPeriodicRule() : -1; // 默认值 -1 表示未设置
        List<Integer> weekDays = entity.getWeekDays() != null ? entity.getWeekDays() : Collections.emptyList(); // 默认空列表
        Integer promotionAmount = entity.getPromotionAmount() != null ? entity.getPromotionAmount() : 0; // 默认值 0 表示未设置

        return String.format(
                "管理员操作:有效期类型[%d]_周期规则[%d]_可用时段[%s]_优惠金额[%d]",
                validityType,
                periodicRule,
                weekDays,
                promotionAmount
        );
    }

}
