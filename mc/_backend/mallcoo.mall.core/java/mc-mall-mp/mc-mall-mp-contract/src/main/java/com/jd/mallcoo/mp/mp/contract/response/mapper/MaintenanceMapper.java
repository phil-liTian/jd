package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.mp.contract.response.mall.MaintenanceDto;
import com.jd.mallcoo.mp.pojo.entity.maintenance.Maintenance;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * Maintenance 实体转 DTO Mapper
 */
@Mapper
public interface MaintenanceMapper {

    MaintenanceMapper INSTANCE = Mappers.getMapper(MaintenanceMapper.class);

    MaintenanceDto toDto(Maintenance maintenance);

    List<MaintenanceDto> toDtoList(List<Maintenance> maintenanceList);
}