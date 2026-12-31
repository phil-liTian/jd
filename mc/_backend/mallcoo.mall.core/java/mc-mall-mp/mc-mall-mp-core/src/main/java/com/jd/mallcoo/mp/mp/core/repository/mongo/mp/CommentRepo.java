package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.CommentType;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.other.Comment;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 评论 Repository (MP 管理后台)
 * 原 C#: CommentRepo
 * 继承: MallBase_OPLog_Repository_Mongo<Comment, long>
 * 数据库: SP_Mall (标准版)
 *
 * 注意：数据库字段名使用 @Field 注解值（PascalCase）
 * UID, UserName, UserMobile, UserCardNo, UserAvatar, MallID, MallName, CommentType, RID, RType, RName,
 * Score, Content, Photo, IP, MillisecondsTime, CommentTime, Source, Status, IsReply, ReplyContent, PerPay,
 * ReplyUserID, ReplyUser, ReplyTime, City, UpdateTime, UpdatorID, Updator
 */
@Repository
public class CommentRepo extends SPMallBaseRepository<Comment, Long> {

    /** 字段常量定义 */
    private static final String MALL_ID = "MallID";
    private static final String UID = "UID";
    private static final String COMMENT_TYPE = "CommentType";
    private static final String RID = "RID";
    private static final String STATUS = "Status";
    private static final String COMMENT_TIME = "CommentTime";
    private static final String IS_REPLY = "IsReply";
    private static final String UPDATE_TIME = "UpdateTime";
    private static final String UPDATOR_ID = "UpdatorID";
    private static final String UPDATOR = "Updator";

    /** 默认排序 */
    private static final Sort DEFAULT_SORT = Sort.by(Sort.Direction.DESC, COMMENT_TIME);

    /**
     * 分页查询评论列表
     *
     * @param mallId 商场ID
     * @param type 评论类型
     * @param rid 关联ID
     * @param uid 用户ID
     * @param status 状态
     * @param beginTime 开始时间
     * @param endTime 结束时间
     * @param isReply 是否回复
     * @param pageIndex 页码
     * @param pageSize 每页条数
     * @return 评论列表
     */
    public List<Comment> pageByConditions(Long mallId, CommentType type, Long rid, Long uid, Integer status,
                                           LocalDateTime beginTime, LocalDateTime endTime, Boolean isReply,
                                           Integer pageIndex, Integer pageSize) {
        Query query = buildQuery(mallId, type, rid, uid, status, beginTime, endTime, isReply);
        query.with(DEFAULT_SORT);
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);

        return getList(query);
    }

    /**
     * 统计评论数量
     *
     * @param mallId 商场ID
     * @param type 评论类型
     * @param rid 关联ID
     * @param uid 用户ID
     * @param status 状态
     * @param beginTime 开始时间
     * @param endTime 结束时间
     * @param isReply 是否回复
     * @return 评论数量
     */
    public long countByConditions(Long mallId, CommentType type, Long rid, Long uid, Integer status,
                                   LocalDateTime beginTime, LocalDateTime endTime, Boolean isReply) {
        Query query = buildQuery(mallId, type, rid, uid, status, beginTime, endTime, isReply);
        return count(query);
    }

    /**
     * 构建查询条件
     */
    private Query buildQuery(Long mallId, CommentType type, Long rid, Long uid, Integer status,
                            LocalDateTime beginTime, LocalDateTime endTime, Boolean isReply) {
        Query query = new Query();
        List<Criteria> criteriaList = new ArrayList<>();

        if (mallId != null) {
            criteriaList.add(Criteria.where(MALL_ID).is(mallId));
        }

        if (uid != null) {
            criteriaList.add(Criteria.where(UID).is(uid));
        }

        if (type != null) {
            criteriaList.add(Criteria.where(COMMENT_TYPE).gte(type.getCode()));
        }

        if (rid != null && rid != 0) {
            criteriaList.add(Criteria.where(RID).is(rid));
        }

        if (status != null && status != 0) {
            if (status == 1) {
                criteriaList.add(Criteria.where(STATUS).is(Status.Normal.getCode()));
            } else if (status == -1) {
                criteriaList.add(Criteria.where(STATUS).is(Status.Deleted.getCode()));
            }
        }

        if (beginTime != null) {
            criteriaList.add(Criteria.where(COMMENT_TIME).gte(beginTime));
        }

        if (endTime != null) {
            LocalDateTime endTimeAdjusted = endTime.plusDays(1).minusSeconds(1);
            criteriaList.add(Criteria.where(COMMENT_TIME).lte(endTimeAdjusted));
        }

        if (isReply != null) {
            criteriaList.add(Criteria.where(IS_REPLY).is(isReply));
        }

        if (!criteriaList.isEmpty()) {
            query.addCriteria(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        }

        return query;
    }

    /**
     * 统计新增商户评论数量
     *
     * @param mallId 商场ID
     * @return 新增商户评论数量
     */
    public long countNewShopCommentByMallId(Long mallId) {
        Query query = new Query();
        query.addCriteria(Criteria.where(MALL_ID).is(mallId));
        query.addCriteria(Criteria.where(COMMENT_TYPE).is(CommentType.ShopComment.getCode()));
        query.addCriteria(Criteria.where(IS_REPLY).is(false));
        query.addCriteria(Criteria.where(STATUS).is(Status.Normal.getCode()));

        return count(query);
    }

    /**
     * 根据ID获取评论
     *
     * @param id 评论ID
     * @return 评论
     */
    public Comment getById(Long id) {
        return getMongoTemplate().findById(id, getEntityClass());
    }

    /**
     * 插入评论
     *
     * @param comment 评论
     */
    public void insert(Comment comment) {
        comment.setUpdateTime(LocalDateTime.now());
        getMongoTemplate().save(comment);
    }

    /**
     * 更新评论
     *
     * @param comment 评论
     * @param updater 更新人
     * @param updaterId 更新人ID
     */
    public void update(Comment comment, String updater, Long updaterId) {
        comment.setUpdateTime(LocalDateTime.now());
        comment.setUpdator(updater);
        comment.setUpdatorID(updaterId);
        getMongoTemplate().save(comment);
    }

    /**
     * 删除评论（逻辑删除）
     *
     * @param id 评论ID
     * @param updater 更新人
     * @param updaterId 更新人ID
     */
    public void deleteById(Long id, String updater, Long updaterId) {
        Query query = new Query(Criteria.where("id").is(id));
        org.springframework.data.mongodb.core.query.Update update = new org.springframework.data.mongodb.core.query.Update()
                .set(STATUS, Status.Deleted.getCode())
                .set(UPDATE_TIME, LocalDateTime.now())
                .set(UPDATOR, updater)
                .set(UPDATOR_ID, updaterId);
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
     * 更新评论回复状态
     */
    public void updateReply(Long id, String replyContent, Long replyUserID, String replyUser) {
        Query query = new Query(Criteria.where("id").is(id));
        org.springframework.data.mongodb.core.query.Update update = new org.springframework.data.mongodb.core.query.Update()
                .set("IsReply", true)
                .set("ReplyContent", replyContent)
                .set("ReplyTime", LocalDateTime.now())
                .set("ReplyUserID", replyUserID)
                .set("ReplyUser", replyUser)
                .set(UPDATE_TIME, LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
     * 更新评论状态
     */
    public void updateStatus(Long id, Integer status, String updater, Long updaterId) {
        Query query = new Query(Criteria.where("id").is(id));
        org.springframework.data.mongodb.core.query.Update update = new org.springframework.data.mongodb.core.query.Update()
                .set(STATUS, status)
                .set(UPDATE_TIME, LocalDateTime.now())
                .set(UPDATOR, updater)
                .set(UPDATOR_ID, updaterId);
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }
}
