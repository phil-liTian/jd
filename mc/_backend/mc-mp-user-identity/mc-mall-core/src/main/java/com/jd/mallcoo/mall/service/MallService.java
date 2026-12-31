package com.jd.mallcoo.mall.service;

import com.jd.mallcoo.mall.dao.MallDao;
import com.jd.mallcoo.mall.dao.MallGroupDao;
import com.jd.mallcoo.mall.dao.ShopDao;
import com.jd.mallcoo.mall.pojo.Mall;
import com.jd.mallcoo.mall.pojo.MallGroup;
import com.jd.mallcoo.mall.pojo.Shop;
import com.jd.mallcoo.mall.pojo.Todo;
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
public class MallService {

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
     * @return String
     */
    public String getNameById(Long mallId, Long shopId) {
        var name = "";
        if (shopId != null && shopId > 0) {
            Shop shop = shopDao.getShop(shopId, new String[]{"Name"});
            if (shop != null) {
                name = shop.getName();
            }
        } else if (mallId != null && mallId > 0) {
            Mall mall = spMallDao.getMall(mallId);
            if (mall != null) {
                name = mall.getName();
            }
        }
        return name;
    }

    /**
     * 根据id查询所有商场
     *
     * @param ids 商场id集合
     * @return List<Mall>
     */
    public List<Mall> getMallListByIds(List<Long> ids) {
        return spMallDao.getMallListByIds(ids);
    }

    /**
     * 根据id查询所有商场【含删除的】
     *
     * @param ids 商场id集合
     * @return List<Mall>
     */
    public List<Mall> getMallListByIds2(List<Long> ids) {
        return spMallDao.getMallListByIdsAllStatus(ids);
    }

    /**
     * 根据id查询所有正常状态的商场
     *
     * @param ids 商场id集合
     * @return List<Mall>
     */
    public List<Mall> getNormalMallListByIds(List<Long> ids) {
        return spMallDao.getNormalMallListByIds(ids);
    }

    /**
     * 根据id查询所有商场 返回MallSimpleDTO
     *
     * @param ids 商场id集合
     * @return List<MallSimpleDTO>
     */
    public List<MallSimpleDTO> getMallSimpleListByIds(List<Long> ids) {
        List<Mall> list = spMallDao.getMallSimpleListByIds(ids);
        return ModelConverter.toVos(list, MallSimpleDTO.class);
    }

    /**
     * 商场ID查询
     *
     * @param mallId 商场ID
     * @return 商场实体
     */
    public MallSimpleDTO getMallInfo(Long mallId) {
        var result = spMallDao.getMall(mallId);
        return ModelConverter.toVo(result, MallSimpleDTO.class);
    }


    /**
     * 商场待处理事项查询
     *
     * @param mallId 商场ID
     * @return 商场实体
     */
    public List<Todo> getMallTodoList(Long mallId) {
        return spMallDao.getMallTodoList();
    }


    /**
     * 查询所有项目
     */
    public List<MallSimpleDTO> getAllMallList() {
        var result = spMallDao.getAllMallList();
        return ModelConverter.toVos(result, MallSimpleDTO.class);
    }
}
