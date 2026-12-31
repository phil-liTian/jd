package com.jd.mallcoo.mall.dao;

import com.jd.mallcoo.mall.pojo.Comment;
import com.jd.mallcoo.mp.user.enums.StatusEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;

import java.util.Date;
import java.util.List;

@Component
public class CommentDao {

    private static final String ID = "_id";
    private static final int SHOP_COMMENT = 1;
    private static final String UID = "UID";
    private static final String USER_NAME = "UserName";
    private static final String USER_MOBILE = "UserMobile";
    private static final String USER_CARD_NO = "UserCardNo";
    private static final String USER_AVATAR = "UserAvatar";
    private static final String MALL_ID = "MallID";
    private static final String MALL_NAME = "MallName";
    private static final String COMMENT_TYPE = "CommentType";
    private static final String RID = "RID";
    private static final String R_TYPE = "RType";
    private static final String R_NAME = "RName";
    private static final String SCORE = "Score";
    private static final String CONTENT = "Content";
    private static final String PHOTO = "Photo";
    private static final String IP = "IP";
    private static final String MILLISECONDS_TIME = "MillisecondsTime";
    private static final String COMMENT_TIME = "CommentTime";
    private static final String SOURCE = "Source";
    private static final String STATUS = "Status";
    private static final String IS_REPLY = "IsReply";
    private static final String REPLY_CONTENT = "ReplyContent";
    private static final String PER_PAY = "PerPay";
    private static final String REPLY_USER_ID = "ReplyUserID";
    private static final String REPLY_USER = "ReplyUser";
    private static final String REPLY_TIME = "ReplyTime";
    private static final String CITY = "City";
    private static final String UPDATE_TIME = "UpdateTime";
    private static final String UPDATOR_ID = "UpdatorID";
    private static final String UPDATOR = "Updator";

    @Autowired
    @Qualifier("mallMongoTemplate")
    private MongoTemplate mongoTemplate;

    public Comment getById(Long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        return mongoTemplate.findOne(query, Comment.class);
    }

    public Comment getById(Long id, String[] includes) {
        Query query = new Query(Criteria.where(ID).is(id));
        if (includes != null && includes.length > 0) {
            for (String include : includes) {
                query.fields().include(include);
            }
        }
        return mongoTemplate.findOne(query, Comment.class);
    }

    public List<Comment> findListByMallId(Long mallId) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, Comment.class);
    }

    public List<Comment> findListByUid(Long uid) {
        Query query = new Query(Criteria.where(UID).is(uid));
        query.with(Sort.by(Sort.Direction.DESC, COMMENT_TIME));
        return mongoTemplate.find(query, Comment.class);
    }

    public List<Comment> findListByMallIdAndStatus(Long mallId, Integer status) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId).and(STATUS).is(status));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, Comment.class);
    }

    public List<Comment> findListByMallIdAndIsReply(Long mallId, Boolean isReply) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId).and(IS_REPLY).is(isReply));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, Comment.class);
    }

    public List<Comment> findListByRid(Long rid) {
        Query query = new Query(Criteria.where(RID).is(rid));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, Comment.class);
    }

    public List<Comment> findListByRidAndRType(Long rid, Integer rType) {
        Query query = new Query(Criteria.where(RID).is(rid).and(R_TYPE).is(rType));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, Comment.class);
    }

    public List<Comment> findListByIds(List<Long> ids) {
        Query query = new Query(Criteria.where(ID).in(ids));
        return mongoTemplate.find(query, Comment.class);
    }

    public List<Comment> listAll() {
        Query query = new Query();
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, Comment.class);
    }

    public long countByMallIdAndStatus(Long mallId, Integer status) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId).and(STATUS).is(status));
        return mongoTemplate.count(query, Comment.class);
    }

    public long countByMallIdAndIsReply(Long mallId, Boolean isReply) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId).and(IS_REPLY).is(isReply));
        return mongoTemplate.count(query, Comment.class);
    }

    public long countByRid(Long rid) {
        Query query = new Query(Criteria.where(RID).is(rid));
        return mongoTemplate.count(query, Comment.class);
    }

    public long countByRidAndRType(Long rid, Integer rType) {
        Query query = new Query(Criteria.where(RID).is(rid).and(R_TYPE).is(rType));
        return mongoTemplate.count(query, Comment.class);
    }

    public boolean existsById(Long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        return mongoTemplate.exists(query, Comment.class);
    }

    public Comment insert(Comment comment) {
        return mongoTemplate.insert(comment);
    }

    public void insertBatch(List<Comment> comments) {
        mongoTemplate.insertAll(comments);
    }

    public void update(Comment comment, String updater, Long updaterId) {
        Query query = new Query(Criteria.where(ID).is(comment.getId()));
        Update update = new Update()
            .set(UID, comment.getUid())
            .set(USER_NAME, comment.getUserName())
            .set(USER_MOBILE, comment.getUserMobile())
            .set(USER_CARD_NO, comment.getUserCardNo())
            .set(USER_AVATAR, comment.getUserAvatar())
            .set(MALL_ID, comment.getMallID())
            .set(MALL_NAME, comment.getMallName())
            .set(COMMENT_TYPE, comment.getCommentType())
            .set(RID, comment.getRid())
            .set(R_TYPE, comment.getRType())
            .set(R_NAME, comment.getRName())
            .set(SCORE, comment.getScore())
            .set(CONTENT, comment.getContent())
            .set(PHOTO, comment.getPhoto())
            .set(IP, comment.getIp())
            .set(MILLISECONDS_TIME, comment.getMillisecondsTime())
            .set(COMMENT_TIME, comment.getCommentTime())
            .set(SOURCE, comment.getSource())
            .set(STATUS, comment.getStatus())
            .set(IS_REPLY, comment.getIsReply())
            .set(REPLY_CONTENT, comment.getReplyContent())
            .set(PER_PAY, comment.getPerPay())
            .set(REPLY_USER_ID, comment.getReplyUserID())
            .set(REPLY_USER, comment.getReplyUser())
            .set(REPLY_TIME, comment.getReplyTime())
            .set(CITY, comment.getCity())
            .set(UPDATOR, updater)
            .set(UPDATOR_ID, updaterId)
            .set(UPDATE_TIME, new Date());
        mongoTemplate.updateFirst(query, update, Comment.class);
    }

    public void updateReply(Long id, String replyContent, String replyUser, Long replyUserId) {
        Query query = new Query(Criteria.where(ID).is(id));
        Update update = new Update()
            .set(REPLY_CONTENT, replyContent)
            .set(REPLY_USER, replyUser)
            .set(REPLY_USER_ID, replyUserId)
            .set(REPLY_TIME, new Date())
            .set(IS_REPLY, true)
            .set(UPDATE_TIME, new Date());
        mongoTemplate.updateFirst(query, update, Comment.class);
    }

    public void deleteById(Long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        mongoTemplate.remove(query, Comment.class);
    }

    public void deleteByMallId(Long mallId) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId));
        mongoTemplate.remove(query, Comment.class);
    }

    public void deleteByUid(Long uid) {
        Query query = new Query(Criteria.where(UID).is(uid));
        mongoTemplate.remove(query, Comment.class);
    }

    public void deleteByRid(Long rid) {
        Query query = new Query(Criteria.where(RID).is(rid));
        mongoTemplate.remove(query, Comment.class);
    }

    public long countByMallId(Long mallId) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId)
            .and(COMMENT_TYPE).is(SHOP_COMMENT)
            .and(IS_REPLY).is(false)
            .and(STATUS).is(StatusEnum.NORMAL.getCode());
        Query query = new Query(criteria);
        return mongoTemplate.count(query, Comment.class);
    }
}
