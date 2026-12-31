package com.jdd.mallcoo.crm.risk.control.mp.service;

import com.jdd.mallcoo.crm.risk.control.mp.domain.CategorySimple;
import com.jdd.mallcoo.crm.risk.control.mp.objmapping.CategoryMapping;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.CategoryDataService;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.CategorySimpleDTO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-16
 */
@Service
public class CategoryService {
    @Autowired
    private CategoryDataService categoryDataService;

    public List<CategorySimpleDTO> listTopCategories(Long projectId) {
        List<CategorySimple> list = categoryDataService.listTopCategories(projectId);
        return CategoryMapping.INSTANCE.toSimpleListDTO(list);
    }
}
