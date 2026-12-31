package com.jd.mallcoo.mp.objmapping;

import com.jd.mallcoo.mp.contract.vo.ModelScopeAuthChangeLogVo;
import com.jd.mallcoo.pojo.mongo.auth.ModelScopeAuthChangeLog;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/** ModelScope 权限历史对象映射。 */
@Mapper
public interface ModelScopeAuthChangeLogMapping {
    ModelScopeAuthChangeLogMapping INSTANCE = Mappers.getMapper(ModelScopeAuthChangeLogMapping.class);

    List<ModelScopeAuthChangeLogVo> toVoList(List<ModelScopeAuthChangeLog> entities);
}
