package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.mp.contract.response.mall.RegionSyncConfigDto;
import com.jd.mallcoo.mp.pojo.entity.basic.RegionSynchronization;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * RegionSynchronization 实体转 DTO Mapper
 * 使用 MapStruct 进行对象映射
 */
@Mapper
public interface RegionSyncConfigMapper {

    RegionSyncConfigMapper INSTANCE = Mappers.getMapper(RegionSyncConfigMapper.class);

    /**
     * RegionSynchronization Entity 转 RegionSyncConfigDto
     */
    RegionSyncConfigDto toDto(RegionSynchronization entity);
}