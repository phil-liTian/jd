package com.jd.mallcoo.custom.core.repository.mongo.tgl.vic;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic.VicNotification;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/10/10
 * @Desc 太古汇通知Repository
 */
@Repository
public class VicNotificationRepository extends BaseIDRepository<VicNotification> {

    /**
     * 根据用户ID查询通知
     * @param userId 用户ID
     * @param mallId 商场ID
     * @return 通知列表
     */
    public List<VicNotification> findByUserId(Long userId, String mallId) {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false)
                .and(DBConsts.MAll_ID).is(mallId)
                .and("userId").is(userId);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        return query(query);
    }

    /**
     * 根据通知类型查询通知
     * @param notificationType 通知类型
     * @param mallId 商场ID
     * @return 通知列表
     */
    public List<VicNotification> findByNotificationType(Integer notificationType, String mallId) {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false)
                .and(DBConsts.MAll_ID).is(mallId)
                .and("notificationType").is(notificationType);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC,"readStatus"));
        return query(query);
    }

    /**
     * 查询用户未读通知
     * @param userId 用户ID
     * @param mallId 商场ID
     * @return 未读通知列表
     */
    public List<VicNotification> findUnreadNotifications(Long userId, String mallId) {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false)
                .and(DBConsts.MAll_ID).is(mallId)
                .and("userId").is(userId)
                .and("readStatus").is(0);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        return query(query);
    }

    /**
     * 批量标记通知为已读
     * @param nids 通知ID集合
     * @param mallId 商场ID
     * @return 更新结果
     */
    public boolean markAllAsRead(List<Long> nids, String mallId) {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false)
                .and(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).in(nids)
                .and("readStatus").is(0);
        Update update = new Update().set("readStatus", 1).set("readTime", LocalDateTime.now());
        return this.mongoTemplate.updateMulti(new Query(criteria), update, VicNotification.class).getModifiedCount() > 0;
    }
}