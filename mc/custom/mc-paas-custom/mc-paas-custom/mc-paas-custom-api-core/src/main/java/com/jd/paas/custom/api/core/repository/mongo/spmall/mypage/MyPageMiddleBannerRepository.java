package com.jd.paas.custom.api.core.repository.mongo.spmall.mypage;

import com.jd.paas.custom.api.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.mypage.MyPageMiddleBanner;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * "我的"页腰部轮播图数据访问层
 */
@Repository
public class MyPageMiddleBannerRepository extends GrandJoyBaseRepository<MyPageMiddleBanner, Long> {

    /**
     * 查询所有有效的轮播图
     */
    public List<MyPageMiddleBanner> findAllValid() {
        Criteria criteria = Criteria.where("IsDel").is(false).and("Status").is(1);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, "SortOrder"));
        return this.query(query);
    }
}
