package com.jd.mallcoo.mp.mp.contract.response.shop;

import com.jd.mallcoo.mp.pojo.entity.Shop;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * Shop 实体转 ShopSimpleDto Mapper
 */
@Mapper
public interface ShopSimpleMapper {

    ShopSimpleMapper INSTANCE = Mappers.getMapper(ShopSimpleMapper.class);

    ShopSimpleDto toDto(Shop shop);

    List<ShopSimpleDto> toDtoList(List<Shop> shops);
}
