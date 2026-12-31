package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.ShopInsertOrUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.request.ShopPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.ShopSimple;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.ShopDTO;
import com.jd.mallcoo.crm.mp.domain.ShopPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ShopWrapper;
import com.jd.mallcoo.crm.pojo.Shop;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author gelian
 * @date 2020/9/18 20:26
 */
@Mapper
public interface ShopMapping {
    ShopMapping INSTANCE = Mappers.getMapper(ShopMapping.class);

    List<ShopSimple> toShopSimples(List<Shop> shopList);

    Page<ShopDTO> toPageDTO(Page<Shop> data);

    ShopPageQueryParam toPageParam(ShopPageQueryRequest request);

    Shop toShop(ShopInsertOrUpdateRequest request);

    ShopDTO toDTO(Shop shop);

    List<ShopDTO> toListDTO(List<Shop> shops);
    List<ShopDTO> toListDTO2(List<ShopWrapper> shops);
}
