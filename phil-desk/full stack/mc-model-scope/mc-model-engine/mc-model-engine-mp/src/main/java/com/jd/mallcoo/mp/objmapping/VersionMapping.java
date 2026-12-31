package com.jd.mallcoo.mp.objmapping;

import com.jd.mallcoo.mp.contract.VersionSaveRequest;
import com.jd.mallcoo.mp.contract.vo.VersionVo;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author mallcoo
 */
@Mapper
public interface VersionMapping {
    VersionMapping INSTANCE = Mappers.getMapper(VersionMapping.class);

    VersionVo toVo(ModelEngineVersion entity);
    List<VersionVo> toVoList(List<ModelEngineVersion> entities);
    ModelEngineVersion toEntity(VersionSaveRequest request);
}
