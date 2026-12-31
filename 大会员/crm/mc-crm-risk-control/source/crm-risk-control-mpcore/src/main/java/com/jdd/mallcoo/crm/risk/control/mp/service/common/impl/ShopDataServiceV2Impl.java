package com.jdd.mallcoo.crm.risk.control.mp.service.common.impl;

import com.jdd.mallcoo.crm.risk.control.mp.client.CrmV2Api;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.CategorySimple2QueryRequest;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.CategorySimple2VO;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.ShopSimple2VO;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.ShopSimpleQueryRequest;
import com.jdd.mallcoo.crm.risk.control.mp.domain.CategoryShopSimple;
import com.jdd.mallcoo.crm.risk.control.mp.domain.ShopSimple;
import com.jdd.mallcoo.crm.risk.control.mp.objmapping.ShopMapping;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.ShopDataService;
import com.jdd.mallcoo.risk.control.common.constant.BizConstant;
import com.jdd.mallcoo.risk.control.common.utils.CrmV2ResultUtil;
import com.jdd.mallcoo.risk.control.common.vo.CrmV2Result;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.Optional;
import java.util.stream.Collectors;

/**
 * crm2.0实现
 *
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
public class ShopDataServiceV2Impl implements ShopDataService {

    @Autowired
    private CrmV2Api crmV2Api;

    @Override
    public List<ShopSimple> listShops(Long projectId) {
        ShopSimpleQueryRequest request = new ShopSimpleQueryRequest();
        request.setProjectId(projectId);

        CrmV2Result<List<ShopSimple2VO>> resultVO = crmV2Api.getShopList(request);
        CrmV2ResultUtil.checkResultVOT(resultVO);

        if (CollectionUtils.isEmpty(resultVO.getData())) {
            return new ArrayList<>();
        }

        // 注意：crm2.0状态不一样，0：冻结，1：正常。
        List<ShopSimple2VO> list = resultVO.getData().stream()
                .filter(t -> t.getStatus().equals(BizConstant.CRM_V2_NORMAL_STATUS))
                .collect(Collectors.toList());
        return ShopMapping.INSTANCE.toShopSimple2List(list);
    }

    @Override
    public List<CategoryShopSimple> listCategoryShop(Long projectId) {
        // 查询商户
        List<ShopSimple> shops = listShops(projectId);

        // 查询业态
        List<CategorySimple2VO> categories = getCategorySimpleList(projectId);

        // 组装层级结构
        List<CategoryShopSimple> result = buildResult(shops, categories);

        return result;
    }

    private List<CategoryShopSimple> buildResult(List<ShopSimple> shops, List<CategorySimple2VO> categories) {
        List<CategoryShopSimple> result = new ArrayList<>();
        for (CategorySimple2VO category : categories) {
            CategoryShopSimple dto = new CategoryShopSimple();
            dto.setCategoryCode(category.getCode());
            dto.setCategoryName(category.getName());
            List<ShopSimple> currentShops = shops.stream().filter(t -> t.getCommercialTypeId().equals(category.getCode()))
                    .sorted(Comparator.comparing(ShopSimple::getId).reversed())
                    .collect(Collectors.toList());

            if (CollectionUtils.isEmpty(currentShops)) {
                continue;
            }

            dto.setShops(currentShops);
            result.add(dto);
        }
        return result;
    }

    private List<CategorySimple2VO> getCategorySimpleList(Long projectId) {
        CategorySimple2QueryRequest categoryRequest = new CategorySimple2QueryRequest();
        categoryRequest.setProjectId(projectId);
        categoryRequest.setParentId(0L);

        CrmV2Result<List<CategorySimple2VO>> categoryResultVO = crmV2Api.getCategoryList(categoryRequest);
        CrmV2ResultUtil.checkResultVOT(categoryResultVO);

        List<CategorySimple2VO> categories = Optional.ofNullable(categoryResultVO.getData()).orElse(new ArrayList<>());
        categories = categories.stream().sorted(Comparator.comparing(CategorySimple2VO::getId).reversed()).collect(Collectors.toList());

        return categories;
    }
}
