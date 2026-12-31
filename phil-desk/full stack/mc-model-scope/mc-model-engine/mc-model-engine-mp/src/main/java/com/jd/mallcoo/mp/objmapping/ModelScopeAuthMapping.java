package com.jd.mallcoo.mp.objmapping;

import com.jd.mallcoo.auth.ModelScopeAuthEntity;
import com.jd.mallcoo.mp.contract.vo.ModelScopeAuthVo;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/** ModelScope 权限对象映射。 */
@Mapper
public interface ModelScopeAuthMapping {
    ModelScopeAuthMapping INSTANCE = Mappers.getMapper(ModelScopeAuthMapping.class);

    ModelScopeAuthVo toVo(ModelScopeAuthEntity entity);

    List<ModelScopeAuthVo> toVoList(List<ModelScopeAuthEntity> entities);
}
