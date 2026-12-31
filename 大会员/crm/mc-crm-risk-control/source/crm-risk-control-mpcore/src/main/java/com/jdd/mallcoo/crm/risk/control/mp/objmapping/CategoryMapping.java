package com.jdd.mallcoo.crm.risk.control.mp.objmapping;

import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.CategorySimple2VO;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3.CategorySimpleVO;
import com.jdd.mallcoo.crm.risk.control.mp.domain.CategorySimple;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.CategorySimpleDTO;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-03
 */
@Mapper
public interface CategoryMapping {
    CategoryMapping INSTANCE = Mappers.getMapper(CategoryMapping.class);

    CategorySimple toCategorySimple(CategorySimpleVO data);

    List<CategorySimpleDTO> toSimpleListDTO(List<CategorySimple> categories);

    List<CategorySimple> toCategorySimpleList(List<CategorySimpleVO> data);

    List<CategorySimple> toCategorySimple2List(List<CategorySimple2VO> data);
}
