package com.jd.mallcoo.custom.core.repository.mongo.advertise;

import com.jd.mallcoo.custom.contract.dto.advertise.AdvertiseProjectManagementQuery;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.advertise.AdvertiseProjectManagement;
import com.jd.mallcoo.custom.pojo.mongo.custom.bahq.CommunityBuilding;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * @Description 广告投放项目管理
 * @Author qianbingshun.1
 * @Date 2026/1/4 16:17
 **/
@Repository
public class AdvertiseProjectManagementRepository extends BaseRepository<AdvertiseProjectManagement> {

    public List<AdvertiseProjectManagement> find(AdvertiseProjectManagementQuery request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        criteria.and("IsDel").is(false);
        if (StringUtils.isNotBlank(request.getMiniProgramAppId())) {
            criteria.and("MiniProgramAppId").is(request.getMiniProgramAppId());
        }
        Query query = new Query(criteria);
        return mongoTemplate.find(query, AdvertiseProjectManagement.class);
    }

    public List<AdvertiseProjectManagement> findByMiniProgramAppIdIn(List<String> miniProgramAppIds) {
        if (miniProgramAppIds == null || miniProgramAppIds.isEmpty()) {
            return new ArrayList<>();
        }
        
        Criteria criteria = Criteria.where("MiniProgramAppId").in(miniProgramAppIds);
        criteria.and("IsDel").is(false);
        return query(criteria);
    }

}
