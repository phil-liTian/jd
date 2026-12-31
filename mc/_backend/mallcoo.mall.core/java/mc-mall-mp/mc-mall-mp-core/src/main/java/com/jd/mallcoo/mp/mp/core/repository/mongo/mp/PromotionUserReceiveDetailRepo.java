package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionUserReceiveDetail;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionExecuteStatus;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 优惠用户领取详情 Repository
 * 对应 .NET: PromotionUserReceiveDetailRepo
 */
@Repository
public class PromotionUserReceiveDetailRepo extends SPMallBaseRepository<PromotionUserReceiveDetail, Long> {

    /**
     * 查询领取记录
     */
    public List<PromotionUserReceiveDetail> getList(Long mallID, Long promotionID, String userName,
                                                     String userMobile, int receiveStatus, LocalDateTime receiveStartTime,
                                                     LocalDateTime receiveEndTime, int pageIndex, int pageSize) {
        Criteria criteria = getFilterCriteria(mallID, promotionID, userName, userMobile, receiveStatus, receiveStartTime, receiveEndTime);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc("ID")));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    public long getCount(Long mallID, Long promotionID, String userName, String userMobile,
                        int receiveStatus, LocalDateTime receiveStartTime, LocalDateTime receiveEndTime) {
        Criteria criteria = getFilterCriteria(mallID, promotionID, userName, userMobile, receiveStatus, receiveStartTime, receiveEndTime);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    private Criteria getFilterCriteria(Long mallID, Long promotionID, String userName, String userMobile,
                                      int receiveStatus, LocalDateTime receiveStartTime, LocalDateTime receiveEndTime) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where("MallID").is(mallID));
        criteriaList.add(Criteria.where("PromotionID").is(promotionID));
        if (userMobile != null && !userMobile.isEmpty()) {
            criteriaList.add(Criteria.where("UserMobile").is(userMobile));
        }
        if (userName != null && !userName.isEmpty()) {
            criteriaList.add(Criteria.where("UserName").is(userName));
        }
        if (receiveStatus > 0) {
            switch (receiveStatus) {
                case 1: // 领取中 包含排队中与处理中
                    criteriaList.add(new Criteria().orOperator(
                            Criteria.where("ReceiveStatus").is(PromotionExecuteStatus.Executing.getValue()),
                            Criteria.where("ReceiveStatus").is(PromotionExecuteStatus.Queue.getValue())
                    ));
                    break;
                case 2: // 成功
                    criteriaList.add(Criteria.where("ReceiveStatus").is(PromotionExecuteStatus.Success.getValue()));
                    break;
                default: // 失败
                    criteriaList.add(new Criteria().orOperator(
                            Criteria.where("ReceiveStatus").is(PromotionExecuteStatus.Failure.getValue()),
                            Criteria.where("ReceiveStatus").is(PromotionExecuteStatus.PartSuccess.getValue())
                    ));
                    break;
            }
        }
        if (receiveStartTime != null) {
            criteriaList.add(Criteria.where("ReceiveTime").gte(receiveStartTime));
        }
        if (receiveEndTime != null) {
            criteriaList.add(Criteria.where("ReceiveTime").lte(receiveEndTime));
        }
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }

    /**
     * 是否存在
     */
    public boolean isExists(Long mallID, Long promotionID, String userName, String userMobile,
                           int receiveStatus, LocalDateTime receiveStartTime, LocalDateTime receiveEndTime) {
        Criteria criteria = getFilterCriteria(mallID, promotionID, userName, userMobile, receiveStatus, receiveStartTime, receiveEndTime);
        Query query = Query.query(criteria);
        return getMongoTemplate().exists(query, getEntityClass());
    }
}
