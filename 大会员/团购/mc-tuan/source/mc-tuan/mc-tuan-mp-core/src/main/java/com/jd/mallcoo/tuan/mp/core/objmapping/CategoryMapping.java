package com.jd.mallcoo.tuan.mp.core.objmapping;

import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.mp.contract.request.EditCategoryModel;
import com.jd.mallcoo.tuan.mp.contract.response.CategoryDto;
import com.jd.mallcoo.tuan.pojo.mongo.Category;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface CategoryMapping {
    CategoryMapping INSTANCE = getMapper(CategoryMapping.class);

    CategoryDto toDto(Category data);

    List<CategoryDto> toDto(List<Category> data);

    Pager<CategoryDto> toDto(Pager<Category> data);

    Category toPojo(EditCategoryModel data);
}
