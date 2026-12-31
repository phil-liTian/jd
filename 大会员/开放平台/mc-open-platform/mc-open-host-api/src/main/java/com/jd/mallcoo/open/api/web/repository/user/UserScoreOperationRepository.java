package com.jd.mallcoo.open.api.web.repository.user;

import com.jd.mallcoo.open.api.web.model.user.entity.UserScoreOperation;
import com.jd.mallcoo.open.repository.base.OpenExtBaseMongoRepository;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 用户积分操作记录表仓储
 * 转换自 C# Mc.OpenPlatform.ClientApp.Repository.User.UserScoreOperationRepositoryAsync
 */
@Repository
public class UserScoreOperationRepository extends OpenExtBaseMongoRepository<UserScoreOperation, String> {

    private static final Logger logger = LoggerFactory.getLogger(UserScoreOperationRepository.class);

    /**
     * 查询用户积分操作记录
     *
     * @param transID 事物ID
     * @param appID   应用ID
     * @return 操作记录
     */
    public UserScoreOperation getByTransIdAndAppId(String transID, String appID) {
        Query query = new Query(Criteria.where("TransID").is(transID).and("AppID").is(appID));
        return get(query);
    }

    /**
     * 新增记录
     */
    public void insert(UserScoreOperation entity) {
        try {
            insertAndReturn(entity);
        } catch (Exception e) {
            logger.error("insert UserScoreOperation error", e);
        }
    }

    /**
     * 修改用户积分操作状态为成功
     */
    public void updateStateById(String id) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update();
        update.set("IsSuccess", true);
        update.set("SuccessTime", LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
     * 修改用户积分操作状态为失败
     */
    public void updateStateByIdAndErrorDesc(String id, String errorDesc) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update();
        update.set("ErrorDesc", errorDesc);
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
     * 查询列表 分页
     *
     * @param appID     应用ID
     * @param shopID    商户ID（可空）
     * @param isSucc    是否成功（可空）
     * @param scoreEvent 积分事件值（可空）
     * @param pageIndex 页码
     * @param pageSize  每页条数
     * @return 记录列表
     */
    public List<UserScoreOperation> findListByAppIdAndShopIdAndIsSucc(String appID, Long shopID, Boolean isSucc,
                                            Integer scoreEvent, int pageIndex, int pageSize) {
        Criteria criteria = Criteria.where("AppID").is(appID);
        if (isSucc != null) {
            criteria = criteria.and("IsSuccess").is(isSucc);
        }
        if (scoreEvent != null) {
            criteria = criteria.and("ScoreEvent").is(scoreEvent);
        }
        if (shopID != null) {
            criteria = criteria.and("ShopID").is(shopID);
        }
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "SuccessTime"));
        // C# 分页：pageIndex 页，跳过 pageSize*(pageIndex-1)，取 pageSize
        int skip = pageSize * (pageIndex - 1);
        query.skip(skip);
        query.limit(pageSize);
        return getList(query);
    }
}
