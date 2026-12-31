package com.jd.mallcoo.crm.objmapping;

import com.jd.mallcoo.crm.contract.response.dto.ShopDTO;
import com.jd.mallcoo.crm.contract.response.dto.ShopSimpleDTO;
import com.jd.mallcoo.crm.pojo.Shop;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.factory.Mappers;

import java.util.List;

@Mapper
public interface ShopMapping {
    ShopMapping INSTANCE = Mappers.getMapper(ShopMapping.class);

    @Mapping(target = "shopId", source = "id")
    ShopDTO toDTO(Shop entity);

    List<ShopDTO> toDTO(List<Shop> list);

    List<ShopSimpleDTO> toSimpleDTO(List<Shop> shops);
}
