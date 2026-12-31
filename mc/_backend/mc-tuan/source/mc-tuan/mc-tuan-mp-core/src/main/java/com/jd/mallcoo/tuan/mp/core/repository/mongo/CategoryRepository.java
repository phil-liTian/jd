package com.jd.mallcoo.tuan.mp.core.repository.mongo;

import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.common.enums.BizStatusEnum;
import com.jd.mallcoo.tuan.mp.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.pojo.mongo.Category;
import com.mongodb.client.result.UpdateResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

@Repository
public class CategoryRepository extends TuanBaseRepository<Category, Long> {

    public List<Category> getList(long mallID, String keyword, Integer status, Long parentId) {
        Criteria criteria = new Criteria();
        criteria.and(MallId).is(mallID).and(Status).ne(BizStatusEnum.DELETED.getCode());

        if (StringUtils.isNotEmpty(keyword)) {
            Pattern pattern = Pattern.compile(Pattern.quote(keyword), Pattern.CASE_INSENSITIVE);
            criteria.and("Name").regex(pattern);
        }

        if (status != null) {
            criteria.and(Status).is(status);
        }

        if (parentId != null) {
            criteria.and("ParentId").is(parentId);
        }

        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return getList(query);
    }

    public List<Category> getByIds(List<Long> cids) {
        Criteria criteria = Criteria.where(ID).in(cids);
        Query query = new Query(criteria);
        query.fields()
                .include("Name")
                .include(ID);
        return getList(query);
    }

    public List<Category> getList(long mallID, Long parentId) {
        Criteria criteria = getCriteria(mallID, null, null, parentId);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return getList(query);
    }

    public Pager<Category> getPager(long mallID, String keyword, Integer pageIndex, Integer pageSize) {
        Criteria criteria = getCriteria(mallID, keyword, null, null);
        Query query = new Query(criteria);
        long count = count(query);
        List<Category> list = new ArrayList<>();
        if (count > 0) {
            query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
            query.with(Sort.by(Sort.Direction.DESC, ID));
            list = getList(query);
        }
        return new Pager<>(pageIndex, pageSize, count, list);
    }

    private Criteria getCriteria(long mallID, String keyword, Integer status, Long parentId) {
        Criteria criteria = Criteria.where(MallId).is(mallID)
                .and(Status).ne(BizStatusEnum.DELETED.getCode());

        if (org.springframework.util.StringUtils.hasText(keyword)) {
            Pattern pattern = Pattern.compile(Pattern.quote(keyword), Pattern.CASE_INSENSITIVE);
            criteria.and("Name").regex(pattern);
        }
        if (status != null) {
            criteria.and(Status).is(status);
        }
        if (parentId != null) {
            criteria.and("ParentId").is(parentId);
        }

        return criteria;
    }

    public boolean isExists(Long id, long mallId, String name) {
        Criteria criteria = Criteria.where(MallId).is(mallId)
                .and("Name").is(name)
                .and(Status).ne(BizStatusEnum.DELETED.getCode());
        if (id != null) {
            criteria = criteria.and(ID).ne(id);
        }
        Query query = new Query(criteria);
        return exist(query);
    }

    public boolean updateInList(long id, boolean inList) {
        Criteria criteria = Criteria.where(ID).is(id);
        Update update = Update.update("InList", inList);
        UpdateResult updateResult = updateOne(Query.query(criteria), update);
        return updateResult.getModifiedCount() > 0;
    }

    public boolean changeStatus(long id, Integer status, long uid, String uName) {
        Criteria criteria = Criteria.where(ID).is(id);
        Update update = Update.update(Status, status)
                .set(UpdatorID, uid)
                .set(Updator, uName)
                .set(UpdateTime, LocalDateTime.now());
        UpdateResult updateResult = updateOne(Query.query(criteria), update);
        return updateResult.getModifiedCount() > 0;
    }

    public boolean updateTuanCount(long id, int tuanCount) {
        Criteria criteria = Criteria.where(ID).is(id);
        Update update = new Update().inc("TuanCount", tuanCount);
        UpdateResult updateResult = updateOne(Query.query(criteria), update);
        return updateResult.getModifiedCount() > 0;
    }
}
