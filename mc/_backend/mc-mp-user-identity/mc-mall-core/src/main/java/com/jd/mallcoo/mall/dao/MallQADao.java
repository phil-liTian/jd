package com.jd.mallcoo.mall.dao;

import com.jd.mallcoo.mall.pojo.MallQA;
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
public class MallQADao {

    private static final String ID = "_id";
    private static final String MALL_ID = "MallID";
    private static final String UID = "UID";
    private static final String USER_PHOTO = "UserPhoto";
    private static final String USER_NICK_NAME = "UserNickName";
    private static final String USER_MOBILE = "UserMobile";
    private static final String USER_CARD_NO = "UserCardNo";
    private static final String CONTENT = "Content";
    private static final String CREATE_TIME = "CreateTime";
    private static final String PHOTO_LIST = "PhotoList";
    private static final String STATUS = "Status";
    private static final String IS_READ = "IsRead";
    private static final String IS_REPLY = "IsReply";
    private static final String RE_CONTENT = "ReContent";
    private static final String RE_PHOTO_LIST = "RePhotoList";
    private static final String RE_USER_NAME = "ReUserName";
    private static final String RE_USER_ID = "ReUserID";
    private static final String RE_TIME = "ReTime";
    private static final String UPDATE_TIME = "UpdateTime";
    private static final String UPDATOR_ID = "UpdatorID";
    private static final String UPDATOR = "Updator";
    private static final String LABLE_ID = "LableID";
    private static final String SOURCE_TYPE = "SourceType";
    private static final String USER_NAME = "UserName";

    @Autowired
    @Qualifier("mallMongoTemplate")
    private MongoTemplate mongoTemplate;

    public MallQA getById(Long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        return mongoTemplate.findOne(query, MallQA.class);
    }

    public MallQA getById(Long id, String[] includes) {
        Query query = new Query(Criteria.where(ID).is(id));
        if (includes != null && includes.length > 0) {
            for (String include : includes) {
                query.fields().include(include);
            }
        }
        return mongoTemplate.findOne(query, MallQA.class);
    }

    public List<MallQA> findListByMallId(Long mallId) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, MallQA.class);
    }

    public List<MallQA> findListByUid(Long uid) {
        Query query = new Query(Criteria.where(UID).is(uid));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, MallQA.class);
    }

    public List<MallQA> findListByMallIdAndStatus(Long mallId, Integer status) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId).and(STATUS).is(status));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, MallQA.class);
    }

    public List<MallQA> findListByMallIdAndIsRead(Long mallId, Boolean isRead) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId).and(IS_READ).is(isRead));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, MallQA.class);
    }

    public List<MallQA> findListByMallIdAndIsReply(Long mallId, Boolean isReply) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId).and(IS_REPLY).is(isReply));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, MallQA.class);
    }

    public List<MallQA> findListByIsRead(Boolean isRead) {
        Query query = new Query(Criteria.where(IS_READ).is(isRead));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, MallQA.class);
    }

    public List<MallQA> findListByIds(List<Long> ids) {
        Query query = new Query(Criteria.where(ID).in(ids));
        return mongoTemplate.find(query, MallQA.class);
    }

    public List<MallQA> listAll() {
        Query query = new Query();
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return mongoTemplate.find(query, MallQA.class);
    }


    public long countByMallIdAndStatus(Long mallId, Integer status) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId).and(STATUS).is(status));
        return mongoTemplate.count(query, MallQA.class);
    }

    public long countByMallIdAndIsRead(Long mallId, Boolean isRead) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId).and(IS_READ).is(isRead));
        return mongoTemplate.count(query, MallQA.class);
    }

    public long countByMallIdAndIsReply(Long mallId, Boolean isReply) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId).and(IS_REPLY).is(isReply));
        return mongoTemplate.count(query, MallQA.class);
    }

    public long countByIsRead(Boolean isRead) {
        Query query = new Query(Criteria.where(IS_READ).is(isRead));
        return mongoTemplate.count(query, MallQA.class);
    }

    public boolean existsById(Long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        return mongoTemplate.exists(query, MallQA.class);
    }

    public MallQA insert(MallQA mallQA) {
        return mongoTemplate.insert(mallQA);
    }

    public void insertBatch(List<MallQA> mallQAs) {
        mongoTemplate.insertAll(mallQAs);
    }

    public void update(MallQA mallQA, String updater, Long updaterId) {
        Query query = new Query(Criteria.where(ID).is(mallQA.getId()));
        Update update = new Update()
            .set(MALL_ID, mallQA.getMallID())
            .set(UID, mallQA.getUid())
            .set(USER_PHOTO, mallQA.getUserPhoto())
            .set(USER_NICK_NAME, mallQA.getUserNickName())
            .set(USER_MOBILE, mallQA.getUserMobile())
            .set(USER_CARD_NO, mallQA.getUserCardNo())
            .set(CONTENT, mallQA.getContent())
            .set(PHOTO_LIST, mallQA.getPhotoList())
            .set(STATUS, mallQA.getStatus())
            .set(IS_READ, mallQA.getIsRead())
            .set(IS_REPLY, mallQA.getIsReply())
            .set(RE_CONTENT, mallQA.getReContent())
            .set(RE_PHOTO_LIST, mallQA.getRePhotoList())
            .set(RE_USER_NAME, mallQA.getReUserName())
            .set(RE_USER_ID, mallQA.getReUserID())
            .set(RE_TIME, mallQA.getReTime())
            .set(LABLE_ID, mallQA.getLableID())
            .set(SOURCE_TYPE, mallQA.getSourceType())
            .set(USER_NAME, mallQA.getUserName())
            .set(UPDATOR, updater)
            .set(UPDATOR_ID, updaterId)
            .set(UPDATE_TIME, new Date());
        mongoTemplate.updateFirst(query, update, MallQA.class);
    }

    public void updateReply(Long id, String reContent, String reUserName, Long reUserId) {
        Query query = new Query(Criteria.where(ID).is(id));
        Update update = new Update()
            .set(RE_CONTENT, reContent)
            .set(RE_USER_NAME, reUserName)
            .set(RE_USER_ID, reUserId)
            .set(RE_TIME, new Date())
            .set(IS_REPLY, true)
            .set(UPDATE_TIME, new Date());
        mongoTemplate.updateFirst(query, update, MallQA.class);
    }

    public void updateIsRead(Long id, Boolean isRead) {
        Query query = new Query(Criteria.where(ID).is(id));
        Update update = new Update()
            .set(IS_READ, isRead)
            .set(UPDATE_TIME, new Date());
        mongoTemplate.updateFirst(query, update, MallQA.class);
    }

    public void deleteById(Long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        mongoTemplate.remove(query, MallQA.class);
    }

    public void deleteByMallId(Long mallId) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId));
        mongoTemplate.remove(query, MallQA.class);
    }

    public void deleteByUid(Long uid) {
        Query query = new Query(Criteria.where(UID).is(uid));
        mongoTemplate.remove(query, MallQA.class);
    }

    public long countByMallId(Long mallId) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId)
            .and(IS_REPLY).is(false)
            .and(STATUS).is(StatusEnum.NORMAL.getCode());
        Query query = new Query(criteria);
        return mongoTemplate.count(query, MallQA.class);
    }
}
