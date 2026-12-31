package com.jd.mallcoo.tuan.mp.core.objmapping;


import com.jd.mallcoo.tuan.mp.contract.response.TuanDetailDto;
import com.jd.mallcoo.tuan.pojo.mongo.TuanDetail;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface TuanDetailMapping {
    TuanDetailMapping INSTANCE = getMapper(TuanDetailMapping.class);

    TuanDetailDto toDto(TuanDetail data);

    List<TuanDetailDto> toDto(List<TuanDetail> data);

    TuanDetail toPojo(TuanDetailDto data);
}
