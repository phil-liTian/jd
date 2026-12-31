package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.CategoryInsertRequest;
import com.jd.mallcoo.crm.mp.contract.request.CategoryPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.TelPhone;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.CategorySimple;
import com.jd.mallcoo.crm.mp.contract.response.dto.CategoryDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.CategoryLevelSimpleDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.CategoryWrapperDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.CategoryInsertParam;
import com.jd.mallcoo.crm.mp.domain.CategoryLevelSimple;
import com.jd.mallcoo.crm.mp.domain.CategoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.CategoryWrapper;
import com.jd.mallcoo.crm.pojo.Category;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author gelian
 * @date 2020/9/18 20:32
 */
@Mapper
public interface CategoryMapping {
    CategoryMapping INSTANCE = Mappers.getMapper(CategoryMapping.class);

    List<CategorySimple> toCategorySimples(List<Category> categoryList);

    CategoryInsertParam toInsertParam(CategoryInsertRequest request);

    Page<CategoryDTO> toPageDTO(Page<Category> data);

    CategoryPageQueryParam toPageParam(CategoryPageQueryRequest request);

    List<CategoryLevelSimpleDTO> toLevelSimpleDTOList(List<CategoryLevelSimple> list);

    List<CategoryLevelSimple> toLevelSimpleList(List<Category> secondCategories);

    CategoryLevelSimple toLevelSimple(Category firstCategory);

    Page<CategoryWrapperDTO> toWrapperPageDTO(Page<CategoryWrapper> data);

    CategoryWrapperDTO toWrapperDTO(CategoryWrapper category);

    CategoryWrapper toWrapper(Category category);

    TelPhone toTelPhone(com.jd.mallcoo.crm.pojo.json.TelPhone telPhone);
}
