package com.jd.mallcoo.custom.mpcore.repository.mongo.advertise;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.advertise.AdvertiseProjectManagementLog;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @Description 广告投放项目管理修改记录表
 * @Author qianbingshun.1
 * @Date 2026/1/5 20:51
 **/
@Repository
public class AdvertisePMLogRepository extends BaseRepository<AdvertiseProjectManagementLog> {


    public List<AdvertiseProjectManagementLog> findByAdvertiseProjectManagementId(Long id) {
        Criteria criteria = Criteria.where("AdvertiseProjectManagementId").is(id)
                .and("IsDel").ne(true);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "CreateTime"));
        return mongoTemplate.find(query, getClassT());
    }


}
