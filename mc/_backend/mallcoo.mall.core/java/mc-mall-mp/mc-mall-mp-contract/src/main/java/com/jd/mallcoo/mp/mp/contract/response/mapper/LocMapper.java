package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.mp.contract.response.mall.LocationDto;
import com.jd.mallcoo.mp.pojo.entity.Loc;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Named;
import org.mapstruct.factory.Mappers;

/**
 * Loc 实体与 LocationDto 转换 Mapper
 */
@Mapper
public interface LocMapper {

    LocMapper INSTANCE = Mappers.getMapper(LocMapper.class);

    /**
     * Loc Entity 转 LocationDto
     */
    @Named("locToLocationDto")
    LocationDto toDto(Loc loc);

    /**
     * LocationDto 转 Loc Entity
     */
    @Mapping(target = "longitude", source = "longitude")
    @Mapping(target = "latitude", source = "latitude")
    Loc toEntity(LocationDto locationDto);
}