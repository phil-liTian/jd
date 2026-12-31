package com.jd.mallcoo.custom.core.repository.mongo.bahq;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.bahq.CommunityBuilding;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.aggregation.Aggregation;
import org.springframework.data.mongodb.core.aggregation.AggregationResults;
import org.springframework.data.mongodb.core.aggregation.GroupOperation;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @Description 宝安华强api数据库操作
 * @Author qianbingshun.1
 * @Date 2025/10/17 14:39
 **/
@Repository
public class BAHQOwnerApiRepository extends BaseRepository<CommunityBuilding> {

    /**
     * 根据商场ID查询所有小区楼栋信息
     * @param mallId 商场ID
     * @return 小区楼栋信息列表
     */
    public List<CommunityBuilding> findByMallId(Long mallId) {
        Criteria criteria = Criteria.where("MallID").is(mallId);
        criteria.and("IsDel").is(false);
        Query query = new Query(criteria);
        return mongoTemplate.find(query, CommunityBuilding.class);
    }

}
