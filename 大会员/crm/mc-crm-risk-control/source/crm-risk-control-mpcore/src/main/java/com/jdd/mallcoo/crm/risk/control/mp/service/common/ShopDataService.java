package com.jdd.mallcoo.crm.risk.control.mp.service.common;

import com.jdd.mallcoo.crm.risk.control.mp.domain.CategoryShopSimple;
import com.jdd.mallcoo.crm.risk.control.mp.domain.ShopSimple;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
public interface ShopDataService {
    /**
     * 查询有效商户列表
     *
     * @param projectId 项目id
     * @return
     */
    List<ShopSimple> listShops(Long projectId);

    /**
     * 查询有效商户列表（业态商户层级结构）
     *
     * @param projectId 项目id
     * @return
     */
    List<CategoryShopSimple> listCategoryShop(Long projectId);
}
