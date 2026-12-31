package com.jd.mallcoo.mp.objmapping;

import com.jd.mallcoo.mp.contract.PlanSaveRequest;
import com.jd.mallcoo.mp.contract.vo.PlanVo;
import com.jd.mallcoo.pojo.mongo.model.ModelEnginePlan;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author mallcoo
 */
@Mapper
public interface PlanMapping {
    PlanMapping INSTANCE = Mappers.getMapper(PlanMapping.class);

    PlanVo toVo(ModelEnginePlan entity);
    List<PlanVo> toVoList(List<ModelEnginePlan> entities);
    ModelEnginePlan toEntity(PlanSaveRequest request);
}
