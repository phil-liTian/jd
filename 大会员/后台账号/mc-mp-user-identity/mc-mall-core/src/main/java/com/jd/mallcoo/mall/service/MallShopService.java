package com.jd.mallcoo.mall.service;

import com.jd.mallcoo.mall.dao.MallDao;
import com.jd.mallcoo.mall.dao.MallGroupDao;
import com.jd.mallcoo.mall.dao.ShopDao;
import com.jd.mallcoo.mall.pojo.Mall;
import com.jd.mallcoo.mall.pojo.MallGroup;
import com.jd.mallcoo.mall.pojo.Shop;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.contract.dto.PlatformDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.MallSimpleDTO;
import com.jd.mallcoo.mp.user.enums.StatusEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/24 14:59
 */
@Service
public class MallShopService {

    @Autowired
    private MallDao spMallDao;

    @Autowired
    private ShopDao shopDao;

    @Autowired
    private MallGroupDao mallGroupDao;

    /**
     * 查询商户、商场、集团信息
     *
     * @param shopId   商场ID
     * @param mallId   商家ID
     * @param mGroupId 集团ID
     * @return
     */
    public PlatformDTO getPlatform(Long shopId, Long mallId, Long mGroupId) {
        PlatformDTO dto = new PlatformDTO();
        if (shopId != null && shopId > 0) {
            Shop shop = shopDao.getShop(shopId, new String[]{"Name", "MallID", "Status"});
            if (shop != null) {
                dto.setShopName(shop.getName());
                dto.setShopID(shopId);
                dto.setMallID(shop.getMallId());

                Mall mall = spMallDao.getMall(shop.getMallId());
                if (mall != null) {
                    dto.setMallName(mall.getName());
                }

                dto.setMallEffective(true);
                dto.setShopEffective(shop.getStatus() == StatusEnum.NORMAL.getCode());
            } else {
                dto.setMallEffective(true);
                dto.setShopEffective(false);
            }
        } else if (mallId != null && mallId > 0) {
            Mall mall = spMallDao.getMall(mallId);
            if (mall != null) {
                dto.setMallName(mall.getName());
                dto.setMallID(mallId);


                dto.setShopEffective(true);
                dto.setMallEffective(mall.getStatus() == StatusEnum.NORMAL.getCode());
            } else {
                dto.setMallEffective(false);
                dto.setShopEffective(false);
            }
        } else if (mGroupId != null && mGroupId > 0) {
            MallGroup mallGroup = mallGroupDao.getMallGroup(mGroupId);
            if (mallGroup != null) {
                dto.setGroupID(mallGroup.getId());
                dto.setGroupName(mallGroup.getName());
                dto.setMallEffective(true);
                dto.setShopEffective(true);
            } else {
                dto.setMallEffective(false);
                dto.setShopEffective(false);
            }
        }

        return dto;
    }

    /**
     * 查询商场或商户名称
     *
     * @param mallId 商场ID
     * @param shopId 商家ID
     * @return
     */
    public String getNameById(Long mallId, Long shopId) {
        boolean isMallIdNotNullAndShopIdNull = mallId != null && mallId > 0 && (shopId == null || shopId <= 0);
        if (shopId != null && shopId > 0) {
            Shop shop = shopDao.getShop(shopId, new String[]{"Name"});
            if (shop != null) {
                return shop.getName();
            }
        } else if (isMallIdNotNullAndShopIdNull) {
            Mall mall = spMallDao.getMall(mallId);
            if (mall != null) {
                return mall.getName();
            }
        }
        return null;
    }

    /**
     * 查询非删除的商场集合
     *
     * @param ids
     * @return
     */
    public List<Mall> getMallListByIds(List<Long> ids) {
        return spMallDao.getMallListByIds(ids);
    }

    /**
     * 查询当前用户的商场集合
     *
     * @param ids
     * @return
     */
    public List<MallSimpleDTO> getMallsByIds(List<Long> ids) {
        List<Mall> list = spMallDao.getMallsByIds(ids);
        return ModelConverter.toVos(list,MallSimpleDTO.class);
    }

    /**
     * 查询非删除的商户集合
     *
     * @param ids
     * @return
     */
    public List<Shop> getShopListByIds(List<Long> ids) {
        return shopDao.getShopListByIds(ids);
    }
}
