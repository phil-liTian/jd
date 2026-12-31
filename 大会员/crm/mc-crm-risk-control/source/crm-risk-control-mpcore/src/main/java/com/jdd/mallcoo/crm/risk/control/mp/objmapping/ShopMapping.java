package com.jdd.mallcoo.crm.risk.control.mp.objmapping;

import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.ShopSimple2VO;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3.ShopSimpleVO;
import com.jdd.mallcoo.crm.risk.control.mp.domain.CategoryShopSimple;
import com.jdd.mallcoo.crm.risk.control.mp.domain.ShopSimple;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.CategoryShopSimpleDTO;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.ShopSimpleDTO;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Mapper
public interface ShopMapping {
    ShopMapping INSTANCE = Mappers.getMapper(ShopMapping.class);

    List<ShopSimpleDTO> toSimpleDTOList(List<ShopSimple> shops);

    List<ShopSimple> toShopSimpleList(List<ShopSimpleVO> data);

    List<CategoryShopSimpleDTO> toCategoryShopSimpleDTOList(List<CategoryShopSimple> list);

    List<ShopSimple> toShopSimple2List(List<ShopSimple2VO> data);
}
