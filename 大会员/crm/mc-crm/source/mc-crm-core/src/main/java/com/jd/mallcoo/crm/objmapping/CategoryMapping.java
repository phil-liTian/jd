package com.jd.mallcoo.crm.objmapping;

import com.jd.mallcoo.crm.contract.response.dto.CategorySimpleDTO;
import com.jd.mallcoo.crm.pojo.Category;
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

    CategorySimpleDTO toSimpleCategory(Category category);

    List<CategorySimpleDTO> toSimpleCategoryList(List<Category> categories);
}
