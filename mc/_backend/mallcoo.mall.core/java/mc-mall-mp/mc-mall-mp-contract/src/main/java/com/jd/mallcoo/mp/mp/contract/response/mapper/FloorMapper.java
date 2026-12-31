package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.mp.contract.response.mall.FloorDto;
import com.jd.mallcoo.mp.pojo.entity.Floor;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Named;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * Floor 实体与 FloorDto 转换 Mapper
 */
@Mapper
public interface FloorMapper {

    FloorMapper INSTANCE = Mappers.getMapper(FloorMapper.class);

    /**
     * Floor Entity 转 FloorDto
     */
    @Mapping(target = "rank", ignore = true)
    FloorDto toDto(Floor floor);

    /**
     * FloorDto 转 Floor Entity
     */
    @Mapping(target = "id", source = "id")
    @Mapping(target = "name", source = "name")
    @Mapping(target = "tag", ignore = true)
    @Mapping(target = "isHavePark", ignore = true)
    @Mapping(target = "isHaveShop", ignore = true)
    @Mapping(target = "isEntrance", ignore = true)
    Floor toEntity(FloorDto dto);

    /**
     * 批量转换 FloorDto 列表到 Floor 列表
     */
    List<Floor> toEntityList(List<FloorDto> dtos);
}