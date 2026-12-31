package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.BaseStringRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.AutoIncrementedString;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityArticleDayData;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityArticleRecord;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing
 * @date 2022-12-25
 * @description
 */
@Repository
public class CommunityArticleDayDataRepository extends BaseStringRepository<CommunityArticleDayData> {
    /**
     * 添加天数据
     * @param data
     * @return
     */
    public  CommunityArticleDayData addDayData(CommunityArticleDayData data)
    {
        Criteria criteria = Criteria.where(DBConsts.ID)
                .is(data.getId());
        Update update = new Update();
        update.set("MallID",data.mallId);
        update.set("ArticleId", data.getArticleId());
        update.set("CollectionCount", data.getCollectionCount());
        update.set("LikeCount", data.getLikeCount());
        update.set("ReadCount", data.getReadCount());
        update.set("ShareCount", data.getShareCount());
        update.set("CommentCount", data.getCommentCount());
        update.set("Time",data.getTime());
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.upsert(true);
        options.returnNew(true);
        CommunityArticleDayData communityArticleDayData = mongoTemplate.findAndModify(new Query(criteria), update, options, CommunityArticleDayData.class);
        return communityArticleDayData;
    }

    /**
     * 获取阶段数据
     * @return
     */
    public List<CommunityArticleDayData> getDayDataList(long mallId, long articleId, LocalDate startTime, LocalDate endTime){
        var where= Criteria.where
                (DBConsts.IS_DEL).ne(true).and("ArticleId").is(articleId)
                .and(DBConsts.MAll_ID).is(mallId)
                .and("Time").gte(startTime).lte(endTime);
        var query=new Query(where);
        return mongoTemplate.find(query,CommunityArticleDayData.class);
    }

}
