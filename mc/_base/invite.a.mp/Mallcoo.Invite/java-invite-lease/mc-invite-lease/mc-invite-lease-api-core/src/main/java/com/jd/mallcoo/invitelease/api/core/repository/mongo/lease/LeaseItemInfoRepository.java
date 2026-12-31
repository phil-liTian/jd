package com.jd.mallcoo.invitelease.api.core.repository.mongo.lease;

import com.jd.mallcoo.invitelease.api.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseItemStatus;
import com.jd.mallcoo.invitelease.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.invitelease.pojo.mongo.lease.LeaseItemInfo;
import com.jd.mallcoo.invitelease.pojo.mongo.lease.StockAddress;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 物品租借物品仓储
 */
@Repository
public class LeaseItemInfoRepository extends BaseRepository<LeaseItemInfo, Long> {
    
    /**
     * 减库存
     * 对应 C# 代码：DecInventory
     *
     * @param lid 物品ID
     * @param count 数量
     * @param addressId 地址ID
     * @return 物品信息
     */
    public LeaseItemInfo DecInventory(Long lid, Integer count, String addressId) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(lid).and("Status").is(LeaseItemStatus.OnShelves.getValue()); // OnShelves = 1

        LeaseItemInfo result = queryOne(criteria);
        if (result == null) {
            return null;
        }

        // 查找对应的库存地址
        StockAddress stock = null;
        if (result.getStockAddressList() != null) {
            for (StockAddress sa : result.getStockAddressList()) {
                if (sa.getAddressId().equals(addressId)) {
                    stock = sa;
                    break;
                }
            }
        }

        if (stock == null || stock.getCount() < count) {
            return null;
        }

        stock.setCount(stock.getCount() - count);

        Update update = new Update()
                .inc("Inventory", -count)
                .inc("ReservationCount", count)
                .set("StockAddressList", result.getStockAddressList());

        Query query = new Query(criteria);
        return getMongoTemplate().findAndModify(query, update, LeaseItemInfo.class);
    }

    /**
     * 增库存 - 使用 StockAddress 对象
     * 对应 C# 代码：IncInventory(StockAddress stockAddress)
     *
     * @param lid 物品ID
     * @param count 数量
     * @param stockAddress 库存地址
     * @return 物品信息
     */
    public LeaseItemInfo IncInventory(Long lid, Integer count, StockAddress stockAddress) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(lid);

        LeaseItemInfo result = queryOne(criteria);

        // 查找或添加库存地址
        boolean found = false;
        if (result.getStockAddressList() != null) {
            for (StockAddress sa : result.getStockAddressList()) {
                if (sa.getAddressId().equals(stockAddress.getAddressId())) {
                    sa.setCount(sa.getCount() + count);
                    found = true;
                    break;
                }
            }
        }

        if (!found) {
            stockAddress.setCount(1);
            result.getStockAddressList().add(stockAddress);
        }

        Update update = new Update()
                .inc("Inventory", count)
                .inc("ReservationCount", -count)
                .set("StockAddressList", result.getStockAddressList());

        Query query = new Query(criteria);
        return getMongoTemplate().findAndModify(query, update, LeaseItemInfo.class);
    }

    /**
     * 增库存 - 租借流程恢复库存
     * 对应 C# 代码：IncInventory(String addressId)
     *
     * @param lid 物品ID
     * @param count 数量
     * @param addressId 地址ID
     * @return 物品信息
     */
    public LeaseItemInfo IncInventory(Long lid, Integer count, String addressId) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(lid);

        LeaseItemInfo result = queryOne(criteria);

        // 查找库存地址
        if (result.getStockAddressList() != null) {
            for (StockAddress sa : result.getStockAddressList()) {
                if (sa.getAddressId().equals(addressId)) {
                    sa.setCount(sa.getCount() + count);
                    break;
                }
            }
        }

        Update update = new Update()
                .inc("Inventory", count)
                .inc("ReservationCount", -count)
                .set("StockAddressList", result.getStockAddressList());

        Query query = new Query(criteria);
        return getMongoTemplate().findAndModify(query, update, LeaseItemInfo.class);
    }

    /**
     * 根据条件查询单个物品
     * 对应 C# 代码：GetAsync
     *
     * @param criteria 查询条件
     * @return 物品信息
     */
    public LeaseItemInfo GetAsync(Criteria criteria) {
        return queryOne(criteria);
    }

    /**
     * 根据条件获取物品列表
     * 对应 C# 代码：GetListAsync
     *
     * @param criteria 查询条件
     * @return 物品信息列表
     */
    public List<LeaseItemInfo> GetListAsync(Criteria criteria) {
        Query query = new Query(criteria);
        return getMongoTemplate().find(query, LeaseItemInfo.class);
    }

    /**
     * 根据条件获取物品列表（带分页和排序）
     * 对应 C# 代码：GetListAsync with sort, limit, skip
     *
     * @param criteria 查询条件
     * @param pageIndex 页码
     * @param pageSize 每页大小
     * @return 物品信息列表
     */
    public List<LeaseItemInfo> GetListAsync(Criteria criteria, int pageIndex, int pageSize) {
        Query query = new Query(criteria);
        
        // 按Rank降序，然后按ID降序
        query.with(Sort.by(Sort.Direction.DESC, "Rank", DBConsts.ID));
        
        // 分页
        if (pageIndex > 0 && pageSize > 0) {
            query.skip((long) (pageIndex - 1) * pageSize);
            query.limit(pageSize);
        }
        
        return getMongoTemplate().find(query, LeaseItemInfo.class);
    }

    /**
     * 根据条件获取物品列表（带分页和排序）
     * 对应 C# 代码：GetListAsync with sort, limit, skip
     *
     * @param criteria 查询条件
     * @param pageIndex 页码
     * @param pageSize 每页大小
     * @return 物品信息列表
     */
    public List<LeaseItemInfo> GetListAsync(Criteria criteria, Integer pageIndex, Integer pageSize) {
        return GetListAsync(criteria, pageIndex != null ? pageIndex : 1, pageSize != null ? pageSize : 20);
    }

    /**
     * 根据条件统计物品数量
     * 对应 C# 代码：CountAsync
     *
     * @param criteria 查询条件
     * @return 物品数量
     */
    public long CountAsync(Criteria criteria) {
        Query query = new Query(criteria);
        return getMongoTemplate().count(query, LeaseItemInfo.class);
    }
}
