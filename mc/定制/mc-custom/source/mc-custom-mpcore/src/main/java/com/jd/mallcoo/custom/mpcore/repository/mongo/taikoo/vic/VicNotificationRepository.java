package com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo.vic;

import com.jd.mallcoo.auto.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.taikoo.vic.VicNotificationQueryRequest;
import com.jd.mallcoo.custom.mp.contract.response.taikoo.vic.VicNotificationResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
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
     * @param mallId 商场ID
     * @return 未读通知列表
     */
    public List<VicNotification> findUnreadNotifications(long mallId,LocalDateTime startTime,LocalDateTime endTime) {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false)
                .and(DBConsts.MAll_ID).is(mallId)
                .and("readStatus").is(0);
        if(startTime !=null)
        {
            criteria.and("notificationTime").gte(startTime)
                    .lt(endTime);
        }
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
    public boolean markAllAsRead(List<Long> nids, Long mallId) {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false)
                .and(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).in(nids)
                .and("readStatus").is(0);
        Update update = new Update().set("readStatus", 1)
                .set("readTime", LocalDateTime.now());
        return this.mongoTemplate.updateMulti(new Query(criteria), update, VicNotification.class).getModifiedCount() > 0;
    }

    /**
     * 分页查询通知
     * @param pageIndex 页码
     * @param pageSize 每页大小
     * @param mallId 商场ID
     * @param userId 用户ID（可选）
     * @param notificationType 通知类型（可选）
     * @param readStatus 是否已读（可选）
     * @return 分页结果
     */
    public Pager<VicNotificationResponse> pageQuery(int pageIndex, int pageSize, String mallId,
                                                    Long userId, Integer notificationType, Integer readStatus) {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false)
                .and(DBConsts.MAll_ID).is(mallId);
        
        if (userId != null) {
            criteria.and("userId").is(userId);
        }
        
        if (notificationType != null) {
            criteria.and("notificationType").is(notificationType);
        }
        
        if (readStatus != null) {
            criteria.and("readStatus").is(readStatus);
        }
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.ASC, "readStatus")).with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        return getPage(pageIndex, pageSize, criteria, VicNotificationResponse.class, sortFunction,null);
    }

    public List<VicNotificationResponse> getNotificationList(VicNotificationQueryRequest request) {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false)
                .and(DBConsts.MAll_ID).is(request.getMallID());

        if (request.getUserId() != null) {
            criteria.and("userId").is(request.getUserId());
        }

        if (request.getNotificationType() != null) {
            criteria.and("notificationType").is(request.getNotificationType());
        }

        if (request.getReadStatus() != null) {
            criteria.and("readStatus").is(request.getReadStatus());
        }
        if(request.getStartTime() !=null)
        {
            criteria.and("notificationTime").gte(request.getStartTime())
                    .lt(request.getEndTime());
        }

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.ASC, "readStatus")).with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        List<VicNotification> notificationList = query(new Query(criteria), sortFunction,false);
        return ModelConverterUtil.toVos(notificationList,VicNotificationResponse.class);
    }
}