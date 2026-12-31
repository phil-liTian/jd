package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityComment;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-16
 */
@Repository
public class CommunityCommentRepository extends BaseIDRepository<CommunityComment> {
    /**
     * 根据ID和帖子ID获取评论信息
     * @return
     */
    public CommunityComment getCommunityCommentById(long mallId, long id,Long articleId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).ne(true).and(DBConsts.ID).is(id);
          if(articleId!=null){
              where=where.and("ArticleId").is(articleId);
          }

        return  mongoTemplate.findOne(new Query(where),CommunityComment.class);
    }

    /**
     * 根据articleIds获取评论数量
     * @return
     */
    public long getCountByArticleIds(List<Long> articleIds)
    {
        var where= Criteria.where
                (DBConsts.IS_DEL).ne(true).and("ArticleId").in(articleIds);
        var query=new Query(where);
        return mongoTemplate.count(query, CommunityComment.class);
    }
    /**
     * 根据articleId和时间获取评论数量
     * @return
     */
    public long getCountByArticleId(long articleId,LocalDateTime startTime,LocalDateTime endTime)
    {
        var where= Criteria.where
                (DBConsts.IS_DEL).ne(true).and("ArticleId").is(articleId).and(DBConsts.CREATE_TIME).gte(startTime).lt(endTime);
        var query=new Query(where);
        return mongoTemplate.count(query, CommunityComment.class);
    }
    /**
     * 更新评论用户信息
     */
    public void updateCommentUserData(CommunityComment comment)
    {
        var where = Criteria.where(DBConsts.ID).is(comment.getId());
        Update update = new Update();
        update.set("NickName",comment.getNickName());
        update.set("Avatar",comment.getAvatar());
        update.set("UpdateUserInfoTime", LocalDateTime.now());
        mongoTemplate.findAndModify(new Query(where),update,CommunityComment.class);
    }

    /**
     * 获取分页信息
     * @param pageIndex
     * @param pageSize
     * @param criteria
     * @param sort
     * @return
     */
    public  Pager<CommunityComment> getPage(int pageIndex, int pageSize, Criteria criteria, ISortFunction sort) {
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, getClassT());
        if (pageIndex > 0) {
            query.skip((pageIndex - 1) * pageSize);
            query.limit(pageSize);
        }
        query=sort.result(query);
        var list = mongoTemplate.find(query, getClassT());
        return new Pager<>(pageIndex, pageSize, totalCount, list);
    }

    /**
     * 更新状态
     * @return
     */
    public CommunityComment updateStatus(long mallId, long id, int status, OperateLog log){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).is(id)
                .and(DBConsts.IS_DEL).ne(true);
        Update update = new Update();
        update.set("Status", status);
        update.push("Logs", log);
        update.set("ManualLog", log);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, CommunityComment.class);
    }

    /**
     * 获取置顶数量
     * @return
     */
    public long getToppingCount(long mallId,long articleId){
        var where= Criteria.where
              ("ArticleId").is(articleId).and(DBConsts.MAll_ID).is(mallId).and(DBConsts.STATUS).is(2).and(DBConsts.IS_DEL).ne(true);
        var query=new Query(where);
        return mongoTemplate.count(query, CommunityComment.class);
    }

    /**
     *更新帖子点赞量，收藏量，分享量，阅读量，
     * @param id
     * @param count
     * @return
     */
    public CommunityComment updateCount(long id, long count, String field){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.inc(field,count);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.upsert(true);
        return  mongoTemplate.findAndModify(new Query(where),update,options, CommunityComment.class);
    }
}
