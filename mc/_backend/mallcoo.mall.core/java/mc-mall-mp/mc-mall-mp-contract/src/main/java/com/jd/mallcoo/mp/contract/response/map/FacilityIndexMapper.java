package com.jd.mallcoo.mp.contract.response.map;

import com.jd.mallcoo.mp.pojo.entity.MapFacility;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * MapFacility 实体转 FacilityIndexDto Mapper
 */
@Mapper
public interface FacilityIndexMapper {

    FacilityIndexMapper INSTANCE = Mappers.getMapper(FacilityIndexMapper.class);

    @Mapping(source = "sortNum", target = "sort")
    @Mapping(expression = "java(entity.getClassId() != null ? 1 : 0)", target = "type")
    FacilityIndexDto toDto(MapFacility entity);

    List<FacilityIndexDto> toDtoList(List<MapFacility> facilities);
}