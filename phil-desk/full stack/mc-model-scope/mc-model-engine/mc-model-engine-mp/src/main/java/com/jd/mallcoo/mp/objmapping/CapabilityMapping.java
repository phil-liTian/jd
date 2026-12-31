package com.jd.mallcoo.mp.objmapping;

import com.jd.mallcoo.mp.contract.CapabilitySaveRequest;
import com.jd.mallcoo.mp.contract.vo.CapabilityVo;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineCapability;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author mallcoo
 */
@Mapper
public interface CapabilityMapping {
    CapabilityMapping INSTANCE = Mappers.getMapper(CapabilityMapping.class);

    CapabilityVo toVo(ModelEngineCapability entity);
    List<CapabilityVo> toVoList(List<ModelEngineCapability> entities);
    ModelEngineCapability toEntity(CapabilitySaveRequest request);
}
