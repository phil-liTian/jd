package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityArticleViewRecord;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class CommunityArticleViewRecordRepository extends BaseIDRepository<CommunityArticleViewRecord> {
    /**
     * 添加浏览记录
     * @param mallId 商场id
     * @param userId 用户id
     * @param articleId 文章id
     * @param circleId 塘id
     * @param tagId 标签id
     * @return
     */
    public CommunityArticleViewRecord addRecord(long mallId,long userId,long articleId,long circleId,long tagId){
        CommunityArticleViewRecord record=CommunityArticleViewRecord.CreateEntity(CommunityArticleViewRecord.class);
        record.setMallid(mallId);
        record.setUserId(userId);
        record.setArticleId(articleId);
        record.setCircleId(circleId);
        record.setTagId(tagId);
        return saveEntity(record);
    }
    /**
     * 根据userId获取点赞收藏记录
     * @return
     */
    public long getCountByArticleIds(List<Long> articleIds)
    {
        var where= Criteria.where
                (DBConsts.IS_DEL).ne(true).and("ArticleId").in(articleIds);
        var query=new Query(where);
        return mongoTemplate.count(query, CommunityArticleViewRecord.class);
    }
}
