package com.jd.mallcoo.mp.objmapping;

import com.jd.mallcoo.mp.contract.vo.ChangeLogVo;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineChangeLog;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author mallcoo
 */
@Mapper
public interface ChangeLogMapping {
    ChangeLogMapping INSTANCE = Mappers.getMapper(ChangeLogMapping.class);

    ChangeLogVo toVo(ModelEngineChangeLog entity);
    List<ChangeLogVo> toVoList(List<ModelEngineChangeLog> entities);
}
