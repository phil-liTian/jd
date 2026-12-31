package com.jd.mallcoo.tuan.mp.core.objmapping;

import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.mp.contract.response.TuanActivityDto;
import com.jd.mallcoo.tuan.pojo.mongo.TuanActivity;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface TuanActivityMapping {
    TuanActivityMapping INSTANCE = getMapper(TuanActivityMapping.class);

    TuanActivityDto toDto(TuanActivity data);

    List<TuanActivityDto> toDto(List<TuanActivity> data);

    Pager<TuanActivityDto> toDto(Pager<TuanActivity> data);

    TuanActivity toPojo(TuanActivityDto data);
}
