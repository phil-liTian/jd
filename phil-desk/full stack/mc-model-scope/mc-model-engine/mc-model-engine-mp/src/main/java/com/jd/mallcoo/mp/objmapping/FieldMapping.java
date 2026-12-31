package com.jd.mallcoo.mp.objmapping;

import com.jd.mallcoo.mp.contract.FieldSaveRequest;
import com.jd.mallcoo.mp.contract.vo.FieldVo;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineField;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author mallcoo
 */
@Mapper
public interface FieldMapping {
    FieldMapping INSTANCE = Mappers.getMapper(FieldMapping.class);

    FieldVo toVo(ModelEngineField entity);
    List<FieldVo> toVoList(List<ModelEngineField> entities);
    ModelEngineField toEntity(FieldSaveRequest request);
}
