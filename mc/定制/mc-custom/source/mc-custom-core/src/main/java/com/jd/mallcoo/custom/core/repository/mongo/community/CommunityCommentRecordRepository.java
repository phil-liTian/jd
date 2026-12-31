package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityCommentRecord;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-16
 */
@Repository
public class CommunityCommentRecordRepository extends BaseIDRepository<CommunityCommentRecord> {
    /**
     * 判断是否点赞过
     * @param mallId
     * @param userId
     * @param commentId
     * @return
     */
    public boolean hasCommentRecord(long mallId, long userId,long commentId){
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                    .and("UserId").is(userId)
                    .and(DBConsts.IS_DEL).ne(true)
                    .and("Type").is(1)
                    .and("CommentId").is(commentId);
            return mongoTemplate.exists(new Query(where), CommunityCommentRecord.class);
        }catch (Exception ex)
        {
            throw new BizException(0,"操作失败");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 取消点赞
     * @param mallId
     * @param userId
     * @param commentId
     * @return
     */
    public CommunityCommentRecord deleteCommentRecord(long mallId, long userId, long commentId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId)
                .and(DBConsts.IS_DEL).ne(true)
                .and("Type").is(1)
                .and("CommentId").is(commentId);
        Update update = new Update();
        update.set("IsDel", true);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options,CommunityCommentRecord.class);
    }

    /**
     * 根据userId获取点赞记录
     * @return
     */
    public List<CommunityCommentRecord> getCommentIdByUserId(long mallId, long userId, List<Long> commentIds)
    {
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId)
                .and(DBConsts.IS_DEL).ne(true).and("Type").is(1);
        if(!CollectionUtils.isEmpty(commentIds)){
            where=where.and("CommentId").in(commentIds);
        }
        var query=new Query(where);
        query.fields().include("CommentId");
        query.fields().include("Type");
        return mongoTemplate.find(new Query(where), CommunityCommentRecord.class);
    }
}
