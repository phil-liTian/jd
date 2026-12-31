package com.jd.mallcoo.mp.pojo.dto;

import com.jd.mallcoo.mp.pojo.entity.pqr.PQRLocationLog;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * PQRLocationLog Mapper
 */
@Mapper
public interface PQRLocationLogMapper {

    PQRLocationLogMapper INSTANCE = Mappers.getMapper(PQRLocationLogMapper.class);

    PQRLocationLogDto toDTO(PQRLocationLog log);

    List<PQRLocationLogDto> toDTOList(List<PQRLocationLog> logs);
}