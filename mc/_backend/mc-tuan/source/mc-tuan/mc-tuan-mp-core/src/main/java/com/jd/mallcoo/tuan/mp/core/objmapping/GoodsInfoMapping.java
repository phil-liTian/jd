package com.jd.mallcoo.tuan.mp.core.objmapping;

import com.jd.mallcoo.tuan.mp.contract.response.GoodsInfoDto;
import com.jd.mallcoo.tuan.pojo.mongo.GoodsInfo;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface GoodsInfoMapping {
    GoodsInfoMapping INSTANCE = getMapper(GoodsInfoMapping.class);

    GoodsInfoDto toDto(GoodsInfo data);

    List<GoodsInfoDto> toDto(List<GoodsInfo> data);

    GoodsInfo toPojo(GoodsInfoDto data);

    List<GoodsInfo> toPojo(List<GoodsInfoDto> data);
}
