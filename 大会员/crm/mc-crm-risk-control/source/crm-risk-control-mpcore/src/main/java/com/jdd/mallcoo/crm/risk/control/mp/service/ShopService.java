package com.jdd.mallcoo.crm.risk.control.mp.service;

import com.jdd.mallcoo.crm.risk.control.mp.domain.CategoryShopSimple;
import com.jdd.mallcoo.crm.risk.control.mp.domain.ShopSimple;
import com.jdd.mallcoo.crm.risk.control.mp.objmapping.ShopMapping;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.ShopDataService;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.CategoryShopSimpleDTO;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.ShopSimpleDTO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-16
 */
@Service
public class ShopService {

    @Autowired
    private ShopDataService shopDataService;

    /**
     * 查询有效商户列表
     *
     * @param projectId 项目id
     * @return
     */
    public List<ShopSimpleDTO> listShops(Long projectId) {
        List<ShopSimple> shops = shopDataService.listShops(projectId);
        return ShopMapping.INSTANCE.toSimpleDTOList(shops);
    }

    /**
     * 查询有效商户列表（业态商户层级结构）
     *
     * @param projectId 项目id
     * @return
     */
    public List<CategoryShopSimpleDTO> listCategoryShop(Long projectId) {
        List<CategoryShopSimple> list = shopDataService.listCategoryShop(projectId);
        return ShopMapping.INSTANCE.toCategoryShopSimpleDTOList(list);
    }
}
