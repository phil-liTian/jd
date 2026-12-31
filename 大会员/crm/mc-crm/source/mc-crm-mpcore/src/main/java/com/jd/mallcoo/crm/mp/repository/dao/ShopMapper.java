package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.ShopPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ShopWrapper;
import com.jd.mallcoo.crm.pojo.Shop;
import org.apache.ibatis.annotations.Param;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author gelian
 * @date 2020/9/9 18:31
 */
@Repository
public interface ShopMapper extends BaseMapper<Shop> {
    boolean isExistBySubCategoryCode(@Param("groupId") Long groupId, @Param("projectId") Long projectId, @Param("subCategoryCode") Integer subCategoryCode);

    long selectPageCount(ShopPageQueryParam param);

    List<Shop> selectPageList(ShopPageQueryParam param);

    int updateBizStatus(@Param("id") Long id, @Param("bizStatus") Integer bizStatus);

    Shop selectBySearchNum(@Param("groupId") Long groupId, @Param("projectId") Long projectId, @Param("searchNum") String searchNum);

    Shop selectByThirdShopId(@Param("groupId") Long groupId, @Param("projectId") Long projectId, @Param("thirdShopId") String thirdShopId);

    Shop selectByName(@Param("groupId") Long groupId, @Param("projectId") Long projectId, @Param("name") String name);

    List<Shop> getShopByShopNameOrSearchNum(@Param("groupId") Long groupId, @Param("projectId") Long projectId, @Param("shopNameOrSearchNum") String shopNameOrSearchNum);

    List<ShopWrapper> getWrapperShopsByMemberPoolId(@Param("memberPoolId") Long memberPoolId);

    List<ShopWrapper> getWrapperShopsByBonusPoolId(@Param("bonusPoolId") Long bonusPoolId);
}
