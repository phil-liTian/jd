package com.jd.mallcoo.mp.contract.response.map;

import com.jd.mallcoo.mp.pojo.entity.MapFacility;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * MapFacility 实体转 MapFacilityDto Mapper
 */
@Mapper
public interface MapFacilityMapper {

    MapFacilityMapper INSTANCE = Mappers.getMapper(MapFacilityMapper.class);

    MapFacilityDto toDto(MapFacility facility);

    List<MapFacilityDto> toDtoList(List<MapFacility> facilities);
}