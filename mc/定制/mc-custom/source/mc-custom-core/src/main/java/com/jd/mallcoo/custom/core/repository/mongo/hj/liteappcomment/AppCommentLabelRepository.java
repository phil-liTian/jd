package com.jd.mallcoo.custom.core.repository.mongo.hj.liteappcomment;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.LiteAppComment.AppCommentLabel;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-07-26
 */
@Repository
public class AppCommentLabelRepository extends BaseRepository<AppCommentLabel>
{
    /**
     * 获取商场标签
     * @return
     */
    public List<AppCommentLabel> getLabels(long mallId){
        var criteria= Criteria.where(DBConsts.MAll_ID).is(mallId).and("Status").is(1).and("IsDel").ne(true);
        Query query = new Query(criteria);
        query.skip(0);
        query.limit(10);
        query.with(Sort.by(Sort.Direction.DESC, "Rank")).with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        return mongoTemplate.find(query, AppCommentLabel.class);
    }

    /**
     * 获取标签
     * @return
     */
    public AppCommentLabel getLabel(long id)
    {
        var criteria= Criteria.where(DBConsts.ID).is(id);
        return mongoTemplate.findOne(new Query(criteria), AppCommentLabel.class);
    }
}
