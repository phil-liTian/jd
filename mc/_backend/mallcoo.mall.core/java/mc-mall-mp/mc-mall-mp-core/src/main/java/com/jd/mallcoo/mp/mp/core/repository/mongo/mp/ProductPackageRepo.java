package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.ProductPackage;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 产品包 Repository
 * 对应 .NET: ProductPackageRepo
 */
@Repository
public class ProductPackageRepo extends SPMallBaseRepository<ProductPackage, Long> {

    /**
     * 查询所有产品包
     * @return 产品包列表
     */
    public List<ProductPackage> findAll() {
        return getMongoTemplate().findAll(getEntityClass());
    }
}
