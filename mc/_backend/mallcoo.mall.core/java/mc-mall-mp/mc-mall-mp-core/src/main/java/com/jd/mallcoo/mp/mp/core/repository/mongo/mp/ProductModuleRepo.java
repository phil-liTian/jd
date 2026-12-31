package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.ProductModule;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 产品模块 Repository
 * 对应 .NET: ProductModuleRepo
 */
@Repository
public class ProductModuleRepo extends SPMallBaseRepository<ProductModule, Long> {

    /**
     * 查询所有产品模块
     * @return 产品模块列表
     */
    public List<ProductModule> findAll() {
        return getMongoTemplate().findAll(getEntityClass());
    }
}
