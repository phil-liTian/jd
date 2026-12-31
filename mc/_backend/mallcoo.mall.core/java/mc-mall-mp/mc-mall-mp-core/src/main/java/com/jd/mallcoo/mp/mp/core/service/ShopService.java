package com.jd.mallcoo.mp.mp.core.service;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.ShopQueryCondition;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.ShopRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ShopRepo;
import com.jd.mallcoo.mp.pojo.entity.Shop;
import org.springframework.data.domain.Pageable;
import org.springframework.stereotype.Service;

import jakarta.annotation.Resource;
import java.util.List;

/**
 * 商户服务
 * 对应三层架构：Controller → Service → Repository
 *
 * @author mallcoo
 */
@Service
public class ShopService {

    @Resource
    private ShopRepository shopRepository;

    @Resource
    private ShopRepo shopRepo;

    /** 判断非删除商户是否使用指定业态。 */
    public boolean hasShopUsingCategory(Long mallId, Integer code) {
        return shopRepo.existsByMallIdAndCategoryCode(mallId, code);
    }

    /** 批量同步商户中的业态名称。 */
    public void syncCategoryName(Long mallId, Integer code, String name, boolean parent,
                                 Long updaterId, String updater) {
        shopRepo.updateShopCategoryNames(mallId, code, name, parent, updaterId, updater);
    }

    /**
     * 根据查询条件分页查询商户列表
     */
    public Pager<Shop> pageByCondition(ShopQueryCondition condition) {
        return shopRepository.pageByCondition(condition);
    }

    /**
     * 根据查询条件查询商户列表
     */
    public List<Shop> findListByCondition(ShopQueryCondition condition) {
        return shopRepository.findListByCondition(condition);
    }

    /**
     * 根据条件分页查询商户列表
     */
    public Pager<Shop> pageByConditions(Long mallId, Integer shopType, Integer commercialTypeID, Integer status,
                                         Integer floorID, String doorNo, Integer infoID, Integer blockID,
                                         String shopCode, String keyword, String sortField, String sortDirection,
                                         Integer shelfOffStatus, Integer opStatus, int pageIndex, int pageSize) {
        return shopRepository.pageByConditions(mallId, shopType, commercialTypeID, status, floorID, doorNo,
                infoID, blockID, shopCode, keyword, sortField, sortDirection, shelfOffStatus, opStatus, pageIndex, pageSize);
    }

    /**
     * 根据条件查询商户列表
     */
    public List<Shop> getList(Long mallID, Integer shopType, Integer commercialTypeID, Integer status,
                              Integer floorID, String doorNo, Integer infoID, Integer blockID,
                              String shopCode, String keyword, String sf, String sd,
                              int pageIndex, int pageSize, Integer shelfOffStatus, Integer opStatus) {
        ShopQueryCondition condition = new ShopQueryCondition();
        condition.setMallId(mallID);
        condition.setShopType(shopType);
        condition.setCommercialTypeId(commercialTypeID);
        condition.setStatus(status);
        condition.setFloorId(floorID);
        condition.setDoorNo(doorNo);
        condition.setBlockId(blockID);
        condition.setShopCode(shopCode);
        condition.setKeyword(keyword);
        condition.setShelfOffStatus(shelfOffStatus);
        condition.setOpStatus(opStatus);
        condition.setSortField(sf);
        condition.setSortDirection(sd);
        condition.setPageIndex(pageIndex);
        condition.setPageSize(pageSize);
        return shopRepository.findListByCondition(condition);
    }

    /**
     * 根据条件查询商户列表（使用Pageable）
     */
    public List<Shop> getList(Long mallID, Integer shopType, Integer commercialTypeID, Integer status,
                              Integer floorID, String doorNo, Integer infoID, Integer blockID,
                              String shopCode, String keyword, Integer shelfOffStatus, Integer opStatus, Pageable pageable) {
        ShopQueryCondition condition = new ShopQueryCondition();
        condition.setMallId(mallID);
        condition.setShopType(shopType);
        condition.setCommercialTypeId(commercialTypeID);
        condition.setStatus(status);
        condition.setFloorId(floorID);
        condition.setDoorNo(doorNo);
        condition.setBlockId(blockID);
        condition.setShopCode(shopCode);
        condition.setKeyword(keyword);
        condition.setShelfOffStatus(shelfOffStatus);
        condition.setOpStatus(opStatus);
        
        if (pageable != null) {
            condition.setPageIndex(pageable.getPageNumber() + 1);
            condition.setPageSize(pageable.getPageSize());
        }
        
        return shopRepository.findListByCondition(condition);
    }

    /**
     * 根据商场ID和商户ID查询
     */
    public Shop findByMallIdAndId(Long mallId, Long shopId) {
        return shopRepository.findByMallIdAndId(mallId, shopId);
    }

    /**
     * 根据商场ID查询商户列表
     */
    public List<Shop> findByMallId(Long mallId) {
        return shopRepository.findByMallId(mallId);
    }

    /**
     * 根据商场ID和状态查询商户列表
     */
    public List<Shop> findByMallIdAndStatus(Long mallId, Integer status) {
        return shopRepository.findByMallIdAndStatus(mallId, status);
    }

    /**
     * 更新商户状态
     */
    public void updateStatus(Long shopId, Integer status, Long updatorId, String updator) {
        shopRepository.updateStatus(shopId, status, updatorId, updator);
    }

    /**
     * 更新商户权重
     */
    public void updateRank(Long shopId, Integer rank, Long updatorId, String updator) {
        shopRepository.updateRank(shopId, rank, updatorId, updator);
    }

    /**
     * 根据商场ID和状态查询非删除的商户列表
     */
    public List<Shop> findByMallIdAndStatusNot(Long mallId, Status status) {
        return shopRepository.findByMallIdAndStatusNot(mallId, status);
    }

    /**
     * 商户名称模糊查询
     */
    public List<Shop> findByMallIdAndNameLike(Long mallId, String name) {
        return shopRepository.findByMallIdAndNameLike(mallId, name);
    }

    /**
     * 带审核的更新商户信息
     */
    public void updateWithAudit(Long shopId, Shop shop, org.bson.Document oldShop) {
        shopRepository.updateWithAudit(shopId, shop);
    }

    /**
     * 更新商户展示状态（上架/下架）
     */
    public void updateShelfOff(Long shopId, Boolean shelfOff, Long updatorId, String updator) {
        shopRepository.updateShelfOff(shopId, shelfOff, updatorId, updator);
    }
}
