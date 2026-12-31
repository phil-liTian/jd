package com.jd.mallcoo.mp.mp.core.repository.mongo.shared;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.Shop;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 标准版商户 Repository
 * 对应数据库: SP_Mall
 */
@Repository
public class SPShopRepository extends SPMallBaseRepository<Shop, Long> {

    /**
     * 根据商场ID和状态查询商户列表
     *
     * @param mallId 商场ID
     * @param status 状态
     * @return 商户列表
     */
    public List<Shop> findByMallIdAndStatus(Long mallId, Integer status) {
        Query query = Query.query(Criteria.where("MallID").is(mallId).and("Status").is(status));
        return getList(query);
    }

    /**
     * 根据商场ID查询所有商户
     *
     * @param mallId 商场ID
     * @return 商户列表
     */
    public List<Shop> findByMallId(Long mallId) {
        Query query = Query.query(Criteria.where("MallID").is(mallId));
        return getList(query);
    }

    /**
     * 根据商场ID和名称模糊查询商户
     *
     * @param mallId 商场ID
     * @param name   商户名称
     * @return 商户列表
     */
    public List<Shop> findByMallIdAndNameLike(Long mallId, String name) {
        Query query = Query.query(Criteria.where("MallID").is(mallId)
                .and("Name").regex(name, "i")
                .and("Status").ne(-1));
        return getList(query);
    }
}
