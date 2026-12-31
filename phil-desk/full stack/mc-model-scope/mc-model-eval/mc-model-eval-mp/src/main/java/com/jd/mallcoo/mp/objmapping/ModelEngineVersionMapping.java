package com.jd.mallcoo.mp.objmapping;

import com.jd.mallcoo.mp.contract.response.ModelEngineVersionDto;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/** 模型引擎版本选择项映射。 */
@Mapper
public interface ModelEngineVersionMapping {
    ModelEngineVersionMapping INSTANCE = Mappers.getMapper(ModelEngineVersionMapping.class);

    List<ModelEngineVersionDto> toDtoList(List<ModelEngineVersion> source);
}
