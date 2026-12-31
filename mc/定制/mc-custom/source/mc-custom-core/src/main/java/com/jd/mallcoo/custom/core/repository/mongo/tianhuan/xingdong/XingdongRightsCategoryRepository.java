package com.jd.mallcoo.custom.core.repository.mongo.tianhuan.xingdong;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.xingdong.XingdongRightsCategory;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2026-01-14
 */
@Repository
public class XingdongRightsCategoryRepository extends BaseRepository<XingdongRightsCategory> {

    /**
     * 根据活动ID和等级获取分类列表
     *
     * @param activityId 活动ID
     * @param level 等级
     * @return 分类列表
     */
    public List<XingdongRightsCategory> getCategoryList(long activityId, int level) {
        Criteria criteria = Criteria.where("ActivityId").is(activityId).and("Level").is(level).and("Status").is(1);
        Query query=new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "Rank")).with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        return query(query);
    }
}