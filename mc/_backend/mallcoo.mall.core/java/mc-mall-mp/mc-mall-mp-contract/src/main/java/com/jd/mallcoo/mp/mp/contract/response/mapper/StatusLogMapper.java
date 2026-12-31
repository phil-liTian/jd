package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.mp.contract.response.mall.StatusLogDto;
import com.jd.mallcoo.mp.pojo.entity.BzOperateLog;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * BzOperateLog 实体转 DTO Mapper
 */
@Mapper
public interface StatusLogMapper {

    StatusLogMapper INSTANCE = Mappers.getMapper(StatusLogMapper.class);

    /**
     * BzOperateLog Entity 转 StatusLogDto
     */
    StatusLogDto toDto(BzOperateLog log);

    /**
     * 批量转换 BzOperateLog 列表到 StatusLogDto 列表
     */
    List<StatusLogDto> toDtoList(List<BzOperateLog> logList);
}