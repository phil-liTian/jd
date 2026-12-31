package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.restaurant.BookStatus;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.restaurant.Book;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 预定 Repository (MP 管理后台)
 * 原 C#: BookRepo
 * 继承: MallBase_OPLog_Repository_Mongo<Book, long>
 * 数据库: SP_Mall (标准版)
 * 
 * 注意：数据库字段名使用 @Field 注解值（PascalCase）
 * ShopBookID, MallID, ShopID, ShopName, UID, ThirdPartyShopID, Status, Position, MillisecondsTime, BookingTime,
 * Name, Gender, PeopleNumber, Phone, APM, PrepayAmount, CreateTime, UpdateTime, UpdateParty, IsSuccess, BonusRecord,
 * PartyBookID, BookPlatForm, OnlineStatus
 */
@Repository
public class BookRepo extends SPMallBaseRepository<Book, Long> {

    /**
     * 获取列表
     */
    public List<Book> getList(Long mallID, Long shopID, String userId, LocalDateTime startDate, LocalDateTime endDate, 
                             BookStatus status, int pageIndex, int pageSize, Long id) {
        Query query = buildQuery(mallID, shopID, userId, startDate, endDate, status, id);
        query.with(Sort.by(Sort.Direction.DESC, "CreateTime"));
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);
        return getList(query);
    }

    /**
     * 获取数量
     */
    public long getCount(Long mallID, Long shopID, String userId, LocalDateTime startDate, LocalDateTime endDate, BookStatus status) {
        Query query = buildQuery(mallID, shopID, userId, startDate, endDate, status, 0L);
        return count(query);
    }

    /**
     * 构建查询条件
     */
    private Query buildQuery(Long mallID, Long shopID, String userId, LocalDateTime startDate, LocalDateTime endDate, 
                            BookStatus status, Long id) {
        Query query = new Query();
        List<Criteria> criteriaList = new ArrayList<>();

        criteriaList.add(Criteria.where("MallID").is(mallID));

        if (shopID != null && shopID != 0) {
            criteriaList.add(Criteria.where("ShopID").is(shopID));
        }

        if (userId != null && !userId.trim().isEmpty()) {
            try {
                Long uid = Long.parseLong(userId);
                criteriaList.add(Criteria.where("UID").is(uid));
            } catch (NumberFormatException e) {
                criteriaList.add(Criteria.where("UID").is(-1L));
            }
        }

        if (startDate != null) {
            criteriaList.add(Criteria.where("BookingTime").gte(startDate));
        }

        if (endDate != null) {
            criteriaList.add(Criteria.where("BookingTime").lte(endDate.plusDays(1)));
        }

        if (status != null) {
            criteriaList.add(Criteria.where("Status").is(status.getCode()));
        }

        if (id != null && id > 0) {
            criteriaList.add(Criteria.where("_id").lt(id));
        }

        if (!criteriaList.isEmpty()) {
            query.addCriteria(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        }

        return query;
    }
}
