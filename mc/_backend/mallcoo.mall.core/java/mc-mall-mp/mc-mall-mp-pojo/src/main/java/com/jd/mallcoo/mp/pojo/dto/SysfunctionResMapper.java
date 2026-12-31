package com.jd.mallcoo.mp.pojo.dto;

import com.jd.mallcoo.mp.common.client.mall.dto.response.SysfunctionResModel;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * 系统功能资源 Mapper
 * 对应 C#: GetSysfunctionResList 直接返回 List<SysfunctionResModel>（不转DTO）。
 * 此处保留 DTO 转换以兼容现有接口签名，字段一一映射。
 */
@Mapper
public interface SysfunctionResMapper {

    SysfunctionResMapper INSTANCE = Mappers.getMapper(SysfunctionResMapper.class);

    SysfunctionResDTO toDTO(SysfunctionResModel entity);

    List<SysfunctionResDTO> toDTOList(List<SysfunctionResModel> entityList);
}
