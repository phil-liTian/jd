package com.jd.mallcoo.mp.objmapping;

import com.jd.mallcoo.mp.contract.SubscriptionSaveRequest;
import com.jd.mallcoo.mp.contract.SubscriptionSwitchRequest;
import com.jd.mallcoo.mp.contract.vo.SubscriptionVo;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineSubscription;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author mallcoo
 */
@Mapper
public interface SubscriptionMapping {
    SubscriptionMapping INSTANCE = Mappers.getMapper(SubscriptionMapping.class);

    SubscriptionVo toVo(ModelEngineSubscription entity);
    List<SubscriptionVo> toVoList(List<ModelEngineSubscription> entities);
    ModelEngineSubscription toEntity(SubscriptionSaveRequest request);
    ModelEngineSubscription toEntity(SubscriptionSwitchRequest request);
}
