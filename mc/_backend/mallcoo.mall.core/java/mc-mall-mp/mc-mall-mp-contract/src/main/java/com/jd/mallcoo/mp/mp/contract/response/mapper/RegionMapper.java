package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.mp.contract.response.mall.RegionDto;
import com.jd.mallcoo.mp.pojo.entity.Region;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * Region 实体转 DTO Mapper
 * 使用 MapStruct 进行对象映射
 */
@Mapper
public interface RegionMapper {

    RegionMapper INSTANCE = Mappers.getMapper(RegionMapper.class);

    /**
     * Region Entity 转 RegionDto
     */
    RegionDto toDto(Region region);

    /**
     * 批量转换 Region 列表到 RegionDto 列表
     */
    List<RegionDto> toDtoList(List<Region> regionList);
}