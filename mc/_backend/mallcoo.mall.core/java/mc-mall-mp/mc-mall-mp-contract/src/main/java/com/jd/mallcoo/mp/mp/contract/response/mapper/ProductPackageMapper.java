package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.mp.contract.response.mall.ProductPackageDto;
import com.jd.mallcoo.mp.pojo.entity.ProductPackage;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * ProductPackage 实体转 DTO Mapper
 */
@Mapper
public interface ProductPackageMapper {

    ProductPackageMapper INSTANCE = Mappers.getMapper(ProductPackageMapper.class);

    /**
     * ProductPackage Entity 转 ProductPackageDto
     */
    ProductPackageDto toDto(ProductPackage pkg);

    /**
     * 批量转换 ProductPackage 列表到 ProductPackageDto 列表
     */
    List<ProductPackageDto> toDtoList(List<ProductPackage> packageList);
}