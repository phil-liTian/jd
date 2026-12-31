package com.jd.mallcoo.open.repository.open.ext;

import com.jd.mallcoo.open.enums.UserType;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.MpOpenUser;
import com.jd.mallcoo.open.repository.base.OpenExtBaseMongoRepository;
import java.time.LocalDateTime;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @author zhangzhiheng19
 */
@Repository
public class MpOpenUserRepository extends OpenExtBaseMongoRepository<MpOpenUser, String> {

    private static final String ID = "_id";
    private static final String OPEN_USER_ID = "OpenUserID";
    private static final String USER_ID = "UserID";
    private static final String TYPE = "Type";
    private static final String PROJECT_ID = "ProjectID";
    private static final String DEV_ID = "DevID";
    private static final String TPSTID = "TPSTID";
    private static final String CREATE_TIME = "CreateTime";

    /**
    * 查询用户信息
    * 根据UserID + UserType.SP_MP（默认） + DevID + ProjectID 获取其对应的用户信息
    */
    public MpOpenUser getByUserIdAndDevIdAndProjectId(Long userId, Long devId, Long projectId) {

        Criteria criteria = Criteria.where(USER_ID).is(userId).and(DEV_ID).is(devId).and(PROJECT_ID).
        is(projectId).and(TYPE).is(UserType.SP_MP.getCode());
        Query query = new Query(criteria);
        return get(query);
    }

    /**
    * 新增开放平台关联用户信息
    */
    public MpOpenUser addMpOpenUser(MpOpenUser openUser) {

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

    /**
    * 查询用户信息
    *
    * @param openUserId 用户在当前【开发者账号+项目（集团）】下的唯一标识(相当于用户ID)
    */
    public MpOpenUser getByOpenUserId(String openUserId) {

        Criteria criteria = Criteria.where(OPEN_USER_ID).is(openUserId);
        Query query = new Query(criteria);
        return get(query);
    }

}
