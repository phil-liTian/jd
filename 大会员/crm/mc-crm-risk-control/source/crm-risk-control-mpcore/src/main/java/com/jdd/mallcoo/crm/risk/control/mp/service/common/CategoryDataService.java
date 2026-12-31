package com.jdd.mallcoo.crm.risk.control.mp.service.common;

import com.jdd.mallcoo.crm.risk.control.mp.domain.CategorySimple;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-03
 */
public interface CategoryDataService {
    /**
     * 查询项目下的有效一级业态列表
     *
     * @param projectId 项目id
     * @return
     */
    List<CategorySimple> listTopCategories(Long projectId);
}
