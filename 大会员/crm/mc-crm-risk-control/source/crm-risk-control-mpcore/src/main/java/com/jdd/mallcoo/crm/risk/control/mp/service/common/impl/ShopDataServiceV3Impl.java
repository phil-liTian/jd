package com.jdd.mallcoo.crm.risk.control.mp.service.common.impl;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.crm.risk.control.mp.client.CrmV3Api;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3.CategorySimpleVO;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3.ShopSimpleVO;
import com.jdd.mallcoo.crm.risk.control.mp.domain.CategoryShopSimple;
import com.jdd.mallcoo.crm.risk.control.mp.domain.ShopSimple;
import com.jdd.mallcoo.crm.risk.control.mp.objmapping.ShopMapping;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.ShopDataService;
import com.jdd.mallcoo.risk.control.common.utils.ResultVOUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.Optional;
import java.util.stream.Collectors;

/**
 * crm3.0实现
 *
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
public class ShopDataServiceV3Impl implements ShopDataService {

    @Autowired
    private CrmV3Api crmV3Api;

    @Override
    public List<ShopSimple> listShops(Long projectId) {
        ResultVO<BizResult<List<ShopSimpleVO>>> resultVO = crmV3Api.listShops(projectId);
        ResultVOUtil.checkResultVOT(resultVO);

        if(CollectionUtils.isEmpty(resultVO.data.data)){
            return new ArrayList<>();
        }

        List<ShopSimple> shopSimpleDTOS = ShopMapping.INSTANCE.toShopSimpleList(resultVO.data.data);
        return shopSimpleDTOS.stream().sorted(Comparator.comparing(ShopSimple::getId).reversed()).collect(Collectors.toList());
    }

    @Override
    public List<CategoryShopSimple> listCategoryShop(Long projectId) {
        ResultVO<BizResult<List<CategorySimpleVO>>> categoryResultVO = crmV3Api.listTopCategory(projectId);
        ResultVOUtil.checkResultVOT(categoryResultVO);

        ResultVO<BizResult<List<ShopSimpleVO>>> shopResultVO = crmV3Api.listShops(projectId);
        ResultVOUtil.checkResultVOT(shopResultVO);

        List<CategorySimpleVO> categories = Optional.ofNullable(categoryResultVO.data.data).orElse(new ArrayList<>());
        categories = categories.stream().sorted(Comparator.comparing(CategorySimpleVO::getId).reversed()).collect(Collectors.toList());

        List<ShopSimpleVO> shops = Optional.ofNullable(shopResultVO.data.data).orElse(new ArrayList<>());

        List<CategoryShopSimple> result = new ArrayList<>();
        for (CategorySimpleVO category : categories) {
            CategoryShopSimple dto = new CategoryShopSimple();
            dto.setCategoryCode(category.getCode());
            dto.setCategoryName(category.getName());
            List<ShopSimpleVO> currentShops = shops.stream().filter(t -> t.getCommercialTypeId().equals(category.getCode()))
                    .sorted(Comparator.comparing(ShopSimpleVO::getId).reversed())
                    .collect(Collectors.toList());

            if (CollectionUtils.isEmpty(currentShops)) {
                continue;
            }

            dto.setShops(ShopMapping.INSTANCE.toShopSimpleList(currentShops));
            result.add(dto);
        }

        return result;
    }
}
