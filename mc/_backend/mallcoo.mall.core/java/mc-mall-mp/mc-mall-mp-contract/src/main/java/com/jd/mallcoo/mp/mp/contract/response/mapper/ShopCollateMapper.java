package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.mp.contract.response.mall.ShopCollateDTO;
import com.jd.mallcoo.mp.pojo.entity.ShopCollate;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * ShopCollate 实体转 DTO Mapper
 * 使用 MapStruct 进行对象映射
 */
@Mapper
public interface ShopCollateMapper {

    ShopCollateMapper INSTANCE = Mappers.getMapper(ShopCollateMapper.class);

    /**
     * ShopCollate Entity 转 ShopCollateDTO
     * 由于DTO字段名与Entity完全一致，可自动映射
     */
    ShopCollateDTO toDto(ShopCollate shopCollate);

    /**
     * 批量转换 ShopCollate 列表到 ShopCollateDTO 列表
     */
    List<ShopCollateDTO> toDtoList(List<ShopCollate> shopCollateList);
}