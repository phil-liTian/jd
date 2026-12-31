package com.jd.mallcoo.mp.mp.core.business.mall;

import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallConfigRepo;
import com.jd.mallcoo.mp.pojo.entity.MallConfig;
import com.jd.mallcoo.mp.common.enums.ShopListDisplayType;
import com.jd.mallcoo.mp.pojo.entity.ShopCollate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

/**
 * 商场配置业务服务
 * 对应C#: Mc.Mall.MP.Business.MallConfigBusiness
 */
@Service
public class MallConfigBusiness {

    @Autowired
    private MallConfigRepo mallConfigRepo;

    /**
     * 修改商场配置
     * @param id 配置ID
     * @param dataList 商户整理列表
     * @param isBrandWallEnable 是否启用品牌     * @param recommendShopList 推荐商户列表
     * @param brandWallPhoto 品牌墙图     * @param shopListDisplayType 商户列表显示类型
     * @param cmsUserId CMS用户ID
     * @param cmsUserName CMS用户     */
    public void updateMallConfig(Long id, List<ShopCollate> dataList, Boolean isBrandWallEnable,
                                 List<Long> recommendShopList, String brandWallPhoto,
                                 ShopListDisplayType shopListDisplayType, Long cmsUserId, String cmsUserName) {
        MallConfig entity = new MallConfig();
        entity.setId(id);
        entity.setShopCollateList(dataList);
        entity.setIsBranWallEnable(isBrandWallEnable);
        entity.setRecommendShopList(isBrandWallEnable != null && isBrandWallEnable ? recommendShopList : new ArrayList<>());
        entity.setBranWallPhoto(isBrandWallEnable != null && isBrandWallEnable ? brandWallPhoto : "");
        entity.setShopListDisplayType(shopListDisplayType != null ? shopListDisplayType.getCode() : null);

        mallConfigRepo.updateMallConfig(entity, cmsUserName, cmsUserId);
    }
}
