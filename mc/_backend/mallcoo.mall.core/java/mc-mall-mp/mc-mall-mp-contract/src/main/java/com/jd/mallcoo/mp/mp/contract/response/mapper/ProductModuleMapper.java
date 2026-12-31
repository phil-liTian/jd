package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.mp.contract.response.mall.ProductModuleDTO;
import com.jd.mallcoo.mp.pojo.entity.ProductModule;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * ProductModule 实体转 DTO Mapper
 */
@Mapper
public interface ProductModuleMapper {

    ProductModuleMapper INSTANCE = Mappers.getMapper(ProductModuleMapper.class);

    /**
     * ProductModule Entity 转 ProductModuleDto
     */
    ProductModuleDTO toDto(ProductModule module);

    /**
     * 批量转换 ProductModule 列表到 ProductModuleDto 列表
     */
    List<ProductModuleDTO> toDtoList(List<ProductModule> moduleList);
}