package com.jd.mallcoo.tuan.mp.core.repository.mongo;

import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.common.enums.BizStatusEnum;
import com.jd.mallcoo.tuan.common.enums.ShelfStatusType;
import com.jd.mallcoo.tuan.common.enums.TuanType;
import com.jd.mallcoo.tuan.mp.contract.request.GetTuanListRequest;
import com.jd.mallcoo.tuan.mp.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.mongodb.ReadPreference;
import com.mongodb.client.result.UpdateResult;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.util.Pair;
import org.springframework.stereotype.Repository;
import org.springframework.util.ObjectUtils;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.Collections;
import java.util.List;
import java.util.regex.Pattern;

@Repository
public class TuanRepository extends TuanBaseRepository<TuanOffer, Long> {

    public List<TuanOffer> getTuanListByIds(List<Long> tuanIds) {
        Criteria criteria = Criteria.where(ID).in(tuanIds);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return getList(query);
    }

    public List<TuanOffer> getByIds(List<Long> tids) {
        if (tids != null && !tids.isEmpty()) {
            Criteria criteria = Criteria.where(ID).in(tids);
            Query query = new Query(criteria);
            query.fields()
                    .include(ID)
                    .include("CategoryId")
                    .include("IsOpenMemberLevelDiscount");
            return getList(query);
        }
        return Collections.emptyList();
    }

    public List<TuanOffer> getTuanListByIds(long mallId, List<Long> tuanIds) {
        Query query = new Query(Criteria.where(MallId).is(mallId)
                .and(ID).in(tuanIds)
                .and(Status).ne(BizStatusEnum.DELETED.getCode()));

        query.fields()
                .include(ID)
                .include("CategoryId")
                .include("EndTime")
                .include("Name")
                .include("Price")
                .include("ShelfStatus")
                .include("Stock")
                .include("Type")
                .include(UpdateTime)
                .include(Status)
                .include(Updator);
        return getList(query);
    }

    public Pair<List<TuanOffer>, Long> getTuanListByName(long mallID, String name, boolean isFilter, Integer pageIndex, Integer pageSize) {
        Criteria criteria = Criteria.where(MallId).is(mallID)
                .and(Status).ne(BizStatusEnum.DELETED.getCode());

        if (isFilter) {
            criteria.and("ShowBeginTime").lte(LocalDateTime.now())
                    .and("ShowEndTime").gte(LocalDateTime.now())
                    .and("ShelfStatus").is(ShelfStatusType.ShelfOn.getCode());
        }

        if (StringUtils.hasText(name)) {
            Pattern pattern = Pattern.compile(Pattern.quote(name), Pattern.CASE_INSENSITIVE);
            criteria.and("Name").regex(pattern);
        }

        Query query = new Query(criteria);
        long count = count(query);
        if (count <= 0){
            return Pair.of(Collections.emptyList(), count);
        }

        query.with(Sort.by(Sort.Direction.DESC, ID));

        query.skip((long) (pageIndex - 1) * pageSize)
                .limit(pageSize);

        List<TuanOffer> list = getList(query);

        return Pair.of(list, count);
    }


    public List<TuanOffer> getListByMallId(long mallID) {
        Query query = new Query();
        query.addCriteria(Criteria.where(MallId).is(mallID));
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return getList(query);
    }

    public Pager<TuanOffer> getTuanList(GetTuanListRequest request) {
        Criteria criteria = Criteria.where(MallId).is(request.getMallId());
        criteria.and(Status).ne(BizStatusEnum.DELETED.getCode());

        if (!ObjectUtils.isEmpty(request.getBeginTime())) {
            LocalDateTime beginTime = LocalDateTime.parse(request.getBeginTime() + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria.and("BeginTime").gte(beginTime);
        }
        if (!ObjectUtils.isEmpty(request.getEndTime())) {
            LocalDateTime endTime = LocalDateTime.parse(request.getEndTime() + " 23:59:59", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria.and("EndTime").lte(endTime);
        }
        if (!ObjectUtils.isEmpty(request.getShowBeginTime())) {
            LocalDateTime showBeginTime = LocalDateTime.parse(request.getShowBeginTime() + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria.and("ShowBeginTime").gte(showBeginTime);
        }
        if (!ObjectUtils.isEmpty(request.getShowEndTime())) {
            LocalDateTime showEndTime = LocalDateTime.parse(request.getShowEndTime() + " 23:59:59", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria.and("ShowEndTime").lte(showEndTime);
        }
        if (!ObjectUtils.isEmpty(request.getKeyword())) {
            Pattern pattern = Pattern.compile(Pattern.quote(request.getKeyword()), Pattern.CASE_INSENSITIVE);
            criteria.and("Name").regex(pattern);
        }
        if (request.getId() != null && request.getId() > 0) {
            criteria.and(ID).is(request.getId());
        }
        if (request.getCategory() != null && request.getCategory() > 0) {
            criteria.and("CategoryId").is(request.getCategory());
        }
        if (request.getType() != null && request.getType() > 0) {
            criteria.and("Type").is(request.getType());
        }
        if (request.getEnableShareProfit() != null) {
            if (request.getEnableShareProfit()) {
                criteria.and("EnableShareProfit").is(request.getEnableShareProfit());
            } else {
                Criteria enableShareProfitCriteria = new Criteria().orOperator(
                        Criteria.where("EnableShareProfit").exists(false),
                        Criteria.where("EnableShareProfit").is(null),
                        Criteria.where("EnableShareProfit").is(request.getEnableShareProfit())
                );
                criteria.andOperator(enableShareProfitCriteria);
            }
        }
        Query query = new Query(criteria);
        long count = count(query);
        if (count <= 0){
            return new Pager<>(request.getPageIndex(), request.getPageSize(), count, Collections.emptyList());
        }

        query.with(Sort.by(Sort.Direction.DESC, ID));
        query.skip((long) (request.getPageIndex() - 1) * request.getPageSize()).limit(request.getPageSize());
        List<TuanOffer> list = getList(query);
        return new Pager<>(request.getPageIndex(), request.getPageSize(), count, list);
    }


    public Pager<TuanOffer> getTuanListByNameAndTids(long mallId, String keyword, List<Long> tids, Integer pageIndex, Integer pageSize) {
        Criteria criteria = Criteria.where(MallId).is(mallId);
        criteria = criteria.and(Status).ne(BizStatusEnum.DELETED.getCode());

        if (tids != null && !tids.isEmpty()) {
            criteria = criteria.and(ID).nin(tids);
        }

        if (StringUtils.hasText(keyword)) {
            Pattern pattern = Pattern.compile(Pattern.quote(keyword), Pattern.CASE_INSENSITIVE);
            criteria.and("Name").regex(pattern);
        }

        Query query = new Query(criteria);
        long count = count(query);
        if (count <= 0){
            return new Pager<>(pageIndex, pageSize, count, Collections.emptyList());
        }

        query.with(Sort.by(Sort.Direction.DESC, ID));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        List<TuanOffer> list = getList(query);
        return new Pager<>(pageIndex, pageSize, count, list);
    }

    public Pager<TuanOffer> getPopTuanList(long mallId, String tuanName, Integer categoryId, Integer type, int pageIndex, int pageSize) {

        Criteria criteria = Criteria.where(MallId).is(mallId);
        criteria.and(Status).is(BizStatusEnum.NORMAL.getCode()).and("ShelfStatus").is(ShelfStatusType.ShelfOn.getCode());

        if (StringUtils.hasText(tuanName)) {
            Pattern pattern = Pattern.compile(Pattern.quote(tuanName), Pattern.CASE_INSENSITIVE);
            criteria.and("Name").regex(pattern);
        }
        if (categoryId != null && categoryId > 0) {
            criteria.and("CategoryId").is(categoryId);
        }
        if (type != null && type > 0) {
            criteria.and("Type").is(type);
        }

        Query query = new Query(criteria);
        long count = count(query);
        if (count <= 0){
            return new Pager<>(pageIndex, pageSize, count, Collections.emptyList());
        }

        query.with(Sort.by(Sort.Direction.DESC, ID));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        List<TuanOffer> list = getList(query);
        return new Pager<>(pageIndex, pageSize, count, list);
    }

    public List<TuanOffer> getList(long mallId, long categoryId) {
        Criteria criteria = Criteria.where(MallId).is(mallId).and("CategoryId").is(categoryId).and("EndTime").gte(LocalDateTime.now());
        Query query = new Query(criteria);
        query.fields().include(ID);
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return getList(query);
    }

    public List<TuanOffer> getList(long categoryId, Integer type) {
        if (type == null) {
            type = ShelfStatusType.ShelfOn.getCode();
        }
        Criteria criteria = Criteria.where("CategoryId").is(categoryId).and("ShelfStatus").is(type);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return getList(query);
    }

    public boolean changeShelfStatus(long id, int status, long uid, String userName) {
        Criteria criteria = Criteria.where(ID).is(id);
        Update update = Update.update("ShelfStatus", status)
                .set(UpdatorID, uid)
                .set(Updator, userName)
                .set(UpdateTime, LocalDateTime.now());
        Query query = new Query(criteria);
        UpdateResult updateResult = updateOne(query, update);
        return updateResult.getModifiedCount() > 0;
    }

    public boolean updateTuanVersion(long id) {
        Criteria criteria = Criteria.where(ID).is(id);
        Update update = new Update().inc("Version", 1);
        Query query = new Query(criteria);
        UpdateResult updateResult = updateOne(query, update);
        return updateResult.getModifiedCount() > 0;
    }

    public boolean updateTuanStock(Long id, Integer stock) {
        Criteria criteria = Criteria.where(ID).is(id);
        Update update = Update.update(UpdateTime, LocalDateTime.now()).inc("Stock",stock);

        Query query = new Query(criteria);
        UpdateResult updateResult = updateOne(query, update);
        return updateResult.getModifiedCount() > 0;
    }

    public boolean changeStatus(long id, int status) {
        Criteria criteria = Criteria.where(ID).is(id);
        Update update = Update.update(Status, status);

        Query query = new Query(criteria);
        UpdateResult updateResult = updateOne(query, update);
        return updateResult.getModifiedCount() > 0;
    }

    public boolean changeStatus(long id, Integer status, long uid, String uname) {
        Criteria criteria = Criteria.where(ID).is(id);
        Update update = Update.update(Status, status)
                .set(UpdatorID, uid)
                .set(Updator, uname)
                .set(UpdateTime, LocalDateTime.now());

        Query query = new Query(criteria);
        UpdateResult updateResult = updateOne(query, update);
        return updateResult.getModifiedCount() > 0;
    }

    public boolean updateTuanWeight(long id, int weight) {
        Criteria criteria = Criteria.where(ID).is(id);
        Update update = Update.update("Weight", weight);

        Query query = new Query(criteria);
        UpdateResult updateResult = updateOne(query, update);
        return updateResult.getModifiedCount() > 0;
    }
}
