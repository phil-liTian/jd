package com.jdd.mallcoo.crm.risk.control.mp.service.common.impl;

import cn.hutool.core.collection.ListUtil;
import com.jdd.mallcoo.crm.risk.control.mp.client.CrmV2Api;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.CategorySimple2QueryRequest;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.CategorySimple2VO;
import com.jdd.mallcoo.crm.risk.control.mp.domain.CategorySimple;
import com.jdd.mallcoo.crm.risk.control.mp.objmapping.CategoryMapping;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.CategoryDataService;
import com.jdd.mallcoo.risk.control.common.constant.BizConstant;
import com.jdd.mallcoo.risk.control.common.utils.CrmV2ResultUtil;
import com.jdd.mallcoo.risk.control.common.vo.CrmV2Result;
import org.springframework.beans.factory.annotation.Autowired;

import java.util.ArrayList;
import java.util.List;
import java.util.Optional;
import java.util.stream.Collectors;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-03
 */
public class CategoryDataServiceV2Impl implements CategoryDataService {

    @Autowired
    private CrmV2Api crmV2Api;

    @Override
    public List<CategorySimple> listTopCategories(Long projectId) {
        // 查询业态
        CategorySimple2QueryRequest categoryRequest = new CategorySimple2QueryRequest();
        categoryRequest.setProjectId(projectId);
        categoryRequest.setParentId(0L);

        CrmV2Result<List<CategorySimple2VO>> categoryResultVO = crmV2Api.getCategoryList(categoryRequest);
        CrmV2ResultUtil.checkResultVOT(categoryResultVO);
        List<CategorySimple2VO> list = Optional.ofNullable(categoryResultVO.getData()).orElse(new ArrayList<>())
                .stream()
                .filter(t -> BizConstant.CRM_V2_AVAILABLE_STATUS.contains(t.getStatus()))
                .collect(Collectors.toList());

        return CategoryMapping.INSTANCE.toCategorySimple2List(list);
    }
}
