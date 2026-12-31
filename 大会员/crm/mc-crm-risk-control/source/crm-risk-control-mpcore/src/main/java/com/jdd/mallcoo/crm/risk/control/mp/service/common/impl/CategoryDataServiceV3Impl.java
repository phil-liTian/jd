package com.jdd.mallcoo.crm.risk.control.mp.service.common.impl;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.crm.risk.control.mp.client.CrmV3Api;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3.CategorySimpleVO;
import com.jdd.mallcoo.crm.risk.control.mp.domain.CategorySimple;
import com.jdd.mallcoo.crm.risk.control.mp.objmapping.CategoryMapping;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.CategoryDataService;
import com.jdd.mallcoo.risk.control.common.utils.ResultVOUtil;
import org.springframework.beans.factory.annotation.Autowired;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-03
 */
public class CategoryDataServiceV3Impl implements CategoryDataService {

    @Autowired
    private CrmV3Api crmV3Api;

    @Override
    public List<CategorySimple> listTopCategories(Long projectId) {
        ResultVO<BizResult<List<CategorySimpleVO>>> resultVO = crmV3Api.listTopCategory(projectId);

        ResultVOUtil.checkResultVOT(resultVO);

        return CategoryMapping.INSTANCE.toCategorySimpleList(resultVO.data.data);
    }
}
