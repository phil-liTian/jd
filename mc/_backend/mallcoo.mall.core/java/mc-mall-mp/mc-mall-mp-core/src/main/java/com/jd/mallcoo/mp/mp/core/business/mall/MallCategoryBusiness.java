package com.jd.mallcoo.mp.mp.core.business.mall;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallCategoryRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ShopRepo;
import com.jd.mallcoo.mp.pojo.entity.MallCategory;
import com.jd.mallcoo.mp.pojo.entity.Shop;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 商场分类业务服务
 * 对应C#: Mc.Mall.MP.Business.MallCategoryBusiness
 */
@Service
public class MallCategoryBusiness {

    @Autowired
    private MallCategoryRepo mallCategoryRepo;

    @Autowired
    private ShopRepo shopRepository;

    private final ObjectMapper objectMapper = new ObjectMapper();

    /**
     * 获取分类列表
     * @param mallId 商场ID
     * @param parentId 父分类ID
     * @return 分类列表
     */
    public List<MallCategory> getList(Long mallId, Integer parentId) {
        if (parentId == null) {
            parentId = 0;
        }
        return mallCategoryRepo.findListByMallIDAndParentID(mallId, parentId);
    }

    /**
     * 获取分类列表（带分页和筛选）
     * @param mallId 商场ID
     * @param name 名称
     * @param id1 ID1
     * @param level 层级
     * @param status 状
     * @param pageIndex 页码
     * @param pageSize 页大
     * @return 分类列表
     */
    public List<MallCategory> getList(Long mallId, String name, Integer id1, Integer level, Integer status, int pageIndex, int pageSize) {
        return mallCategoryRepo.findListByPage(mallId, name, id1, level,
                status, pageIndex, pageSize);
    }

    /**
     * 获取分类总数
     * @param mallId 商场ID
     * @param name 名称
     * @param id1 ID1
     * @param level 层级
     * @param status 状
     * @return 总数
     */
    public long getCount(Long mallId, String name, Integer id1, Integer level, Integer status) {
        return mallCategoryRepo.countByCondition(mallId, name, id1, level, status);
    }

    /**
     * 查业态是否存
     * @param parentID 父ID
     * @param id ID
     * @param code 编码
     * @param mallID 商场ID
     * @return 是否存在
     */
    public boolean exists(Integer parentID, Long id, Integer code, Long mallID) {
        MallCategory result = mallCategoryRepo.getExists(parentID, id, code, mallID, 3);
        return result != null;
    }

    /**
     * 更新商户业�名
     * @param mallID 商场ID
     * @param code 业�编
     * @param name 业�名
     * @param isParent 是否为父业
     */
    public void updateShopCategoryNames(Long mallID, Integer code, String name, boolean isParent) {
        List<Shop> shops = shopRepository.getNotDelShopList(mallID);
        if (shops != null && !shops.isEmpty()) {
            for (Shop shop : shops) {
                boolean updated = false;
                if (isParent) {
                    if (code.equals(shop.getCommercialTypeID())) {
                        shop.setCommercialTypeName(name);
                        updated = true;
                    }
                } else {
                    if (code.equals(shop.getSubCommercialTypeID())) {
                        shop.setSubCommercialTypeName(name);
                        updated = true;
                    }
                }
                if (updated) {
                    shopRepository.update(shop.getId(),shop);
                }
            }
        }
    }
}
