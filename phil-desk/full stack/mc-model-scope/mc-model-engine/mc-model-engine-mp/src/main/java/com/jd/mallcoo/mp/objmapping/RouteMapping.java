package com.jd.mallcoo.mp.objmapping;

import com.jd.mallcoo.mp.contract.RouteSaveRequest;
import com.jd.mallcoo.mp.contract.vo.RouteVo;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineRoute;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author mallcoo
 */
@Mapper
public interface RouteMapping {
    RouteMapping INSTANCE = Mappers.getMapper(RouteMapping.class);

    RouteVo toVo(ModelEngineRoute entity);
    List<RouteVo> toVoList(List<ModelEngineRoute> entities);
    ModelEngineRoute toEntity(RouteSaveRequest request);
}
