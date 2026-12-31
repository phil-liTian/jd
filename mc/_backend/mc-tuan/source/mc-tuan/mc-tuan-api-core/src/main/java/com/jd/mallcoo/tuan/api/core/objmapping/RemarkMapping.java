package com.jd.mallcoo.tuan.api.core.objmapping;

import com.jd.mallcoo.tuan.pojo.mongo.model.Remark;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface RemarkMapping {

    RemarkMapping INSTANCE = getMapper(RemarkMapping.class);

    com.jd.mallcoo.tuan.api.contract.dto.Remark toDto(Remark data);

    List<com.jd.mallcoo.tuan.api.contract.dto.Remark> toDto(List<Remark> data);

}
