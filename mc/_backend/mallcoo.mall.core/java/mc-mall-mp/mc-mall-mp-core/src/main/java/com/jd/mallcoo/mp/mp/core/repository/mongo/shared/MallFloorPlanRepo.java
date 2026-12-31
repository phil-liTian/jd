package com.jd.mallcoo.mp.mp.core.repository.mongo.shared;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.MallFloorPlan;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 商场楼层平面图仓储
 * 对应 .NET: Mc.Mall.SharedRepository.MallFloorPlanRepo
 *
 * @author mallcoo
 */
@Repository
public class MallFloorPlanRepo extends SPMallBaseRepository<MallFloorPlan, String> {

    // ==================== MongoDB 字段常量 ====================
    private static final String MALL_ID = "MallID";
    private static final String FLOOR_ID = "FloorID";

    /**
     * 根据商场ID和楼层ID获取楼层平面图
     *
     * @param mallId 商场ID
     * @param floorId 楼层ID
     * @return 楼层平面图
     */
    public MallFloorPlan findByMallIdAndFloorId(Long mallId, Integer floorId) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId)
                .and(FLOOR_ID).is(floorId));
        return getMongoTemplate().findOne(query, getEntityClass());
    }

}
