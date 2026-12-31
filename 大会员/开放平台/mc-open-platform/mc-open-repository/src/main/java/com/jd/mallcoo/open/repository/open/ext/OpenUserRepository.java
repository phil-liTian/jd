package com.jd.mallcoo.open.repository.open.ext;

import com.jd.mallcoo.open.enums.UserType;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.OpenUser;
import com.jd.mallcoo.open.repository.base.OpenExtBaseMongoRepository;
import java.time.LocalDateTime;
import java.util.List;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class OpenUserRepository extends OpenExtBaseMongoRepository<OpenUser, String> {

    private static final String ID = "_id";
    private static final String OPEN_USER_ID = "OpenUserID";
    private static final String USER_ID = "UserID";
    private static final String TYPE = "Type";
    private static final String PROJECT_ID = "ProjectID";
    private static final String DEV_ID = "DevID";
    private static final String TPSTID = "TPSTID";
    private static final String CREATE_TIME = "CreateTime";

    /**
    * 根据 openUserId 查询 OpenUser
    */
    public OpenUser getByOpenUserId(String openUserId) {

        Criteria criteria = Criteria.where("OpenUserID").is(openUserId);

        Query query = new Query(criteria);
        return get(query);
    }

    /**
    * 根据 openUserId 查询 OpenUser
    */
    public List<OpenUser> findListByOpenUserIds(List<String> openUserIdList) {

        Criteria criteria = Criteria.where(OPEN_USER_ID).in(openUserIdList);
        Query query = new Query(criteria);
        return getList(query);
    }

    /**
    * 根据 userId 查询 OpenUser
    */
    public OpenUser getByUserId(Long userId) {

        Criteria criteria = Criteria.where("UserID").is(userId);

        Query query = new Query(criteria);
        return get(query);
    }

    /**
    * 根据UserID + UserType.SP_Lapp（默认） + DevID + ProjectID 获取其对应的OpenUser
    */
    public OpenUser getByUserIdAndDevIdAndProjectId(Long userId, Long devId, Long projectId) {

        Criteria criteria = Criteria.where(USER_ID).is(userId).and(DEV_ID).is(devId).and(PROJECT_ID).
        is(projectId).and(TYPE).is(UserType.SP_Lapp.getCode());
        Query query = new Query(criteria);
        return get(query);
    }

    /**
    * 获取用户信息（根据UserID + TPSTID + UserType.SP_Lapp（默认））
    */
    public OpenUser getByUserIdAndTpstId(Long userId, String tpstId) {

        Criteria criteria = Criteria.where(USER_ID).is(userId).and(TPSTID).is(tpstId).and(TYPE).is(UserType.SP_Lapp.getCode());
        Query query = new Query(criteria);
        return get(query);
    }

    /**
    * 根据UserID + UserType.SP_Lapp（默认） + DevID 获取其对应的OpenUser
    */
    public OpenUser getByUserIdAndDevId(Long userId, Long devId) {

        Criteria criteria = Criteria.where(USER_ID).is(userId).and(DEV_ID).is(devId).and(TYPE).is(UserType.SP_Lapp.getCode());
        Query query = new Query(criteria);
        return get(query);
    }

    /**
    * 根据UserID + UserType.SP_Lapp（默认） + DevID 获取其对应的OpenUser
    */
    public OpenUser getByOpenUserIdAndDevId(String openUserId, Long devId) {

        Criteria criteria = Criteria.where(OPEN_USER_ID).is(openUserId).and(DEV_ID).is(devId).and(TYPE).is(UserType.SP_Lapp.getCode());
        Query query = new Query(criteria);
        return get(query);
    }

    /**
    * 新增开放平台关联用户信息
    */
    public OpenUser addOpenUser(OpenUser openUser) {

        Criteria criteria = Criteria.where(DEV_ID).is(openUser.getUserId())
        .and(USER_ID).is(openUser.getUserId())
        .and(TYPE).is(openUser.getType())
        .and(PROJECT_ID).is(openUser.getProjectId())
        .and(TPSTID).is(openUser.getThirdPartySysTypeId());

        Query query = new Query(criteria);

        Update update = new Update();
        update.set(CREATE_TIME, LocalDateTime.now());
        update.set(ID, openUser.getId());
        update.set(OPEN_USER_ID, openUser.getOpenUserId());
        update.set(USER_ID, openUser.getUserId());
        update.set(TYPE, openUser.getType());
        update.set(PROJECT_ID, openUser.getProjectId());
        update.set(DEV_ID, openUser.getDevId());
        update.set(TPSTID, openUser.getThirdPartySysTypeId());

        FindAndModifyOptions findAndModifyOptions = FindAndModifyOptions.options().returnNew(true).upsert(true);
        return getMongoTemplate().findAndModify(query, update, findAndModifyOptions, getEntityClass());
    }

}
