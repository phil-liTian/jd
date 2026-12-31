package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.index.News;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 新闻资讯 Repository (MP 管理后台)
 * 原 C#: NewsRepo
 * 继承: MallBase_OPLog_Repository_Mongo<News, long>
 * 数据库: SP_Mall (标准版)
 * 
 * 注意：数据库字段名使用 @Field 注解值（PascalCase）
 * Title, Content, MallID, Status, CreateTime, UpdateTime, CategoryID, Category, PlatformID, Platform,
 * CreatorID, Creator, UpdateUserID, UpdateUser, PubDateStart
 */
@Repository
public class NewsRepo extends SPMallBaseRepository<News, Long> {

    /**
     * 获取列表
     */
    public List<News> getList(String title, Integer categoryID, boolean isPubDate, Status status, int pageIndex, int pageSize) {
        Query query = buildQuery(title, categoryID, isPubDate, status);
        query.with(Sort.by(Sort.Direction.DESC, "PubDateStart")
                .and(Sort.by(Sort.Direction.DESC, "UpdateTime")));
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);

        return getList(query);
    }

    /**
     * 获取公告列表
     */
    public List<News> getNoticeList(String title, Integer categoryID, boolean isPubDate, Status status, int pageIndex, int pageSize, boolean mpIndex) {
        Query query = buildNoticeQuery(title, categoryID, isPubDate, status, mpIndex);
        query.with(Sort.by(Sort.Direction.DESC, "PubDateStart"));
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);

        return getList(query);
    }

    /**
     * 获取总数
     */
    public int getCount(String title, Integer categoryID, boolean isPubDate, Status status) {
        Query query = buildQuery(title, categoryID, isPubDate, status);
        List<News> list = getList(query);
        return list != null ? list.size() : 0;
    }

    /**
     * 获取公告总数
     */
    public long getNoticeCount(String title, Integer categoryID, boolean isPubDate, Status status) {
        Query query = buildNoticeQuery(title, categoryID, isPubDate, status, false);
        return count(query);
    }

    /**
     * 构建查询条件
     */
    private Query buildQuery(String title, Integer categoryID, boolean isPubDate, Status status) {
        Query query = new Query();
        List<Criteria> criteriaList = new ArrayList<>();

        criteriaList.add(Criteria.where("_id").gte(0));

        if (!isPubDate) {
            criteriaList.add(Criteria.where("PubDateStart").lt(LocalDateTime.now()));
        }

        if (title != null && !title.isEmpty()) {
            Pattern pattern = Pattern.compile(Pattern.quote(title), Pattern.CASE_INSENSITIVE);
            criteriaList.add(Criteria.where("Title").regex(pattern));
        }

        if (categoryID != null) {
            criteriaList.add(Criteria.where("CategoryID").is(categoryID));
        }

        if (status != null) {
            criteriaList.add(Criteria.where("Status").is(status.getCode()));
        }

        if (!criteriaList.isEmpty()) {
            query.addCriteria(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        }

        return query;
    }

    /**
     * 构建公告查询条件
     */
    private Query buildNoticeQuery(String title, Integer categoryID, boolean isPubDate, Status status, boolean mpIndex) {
        Query query = new Query();
        List<Criteria> criteriaList = new ArrayList<>();

        criteriaList.add(Criteria.where("_id").gte(0));

        if (!isPubDate) {
            criteriaList.add(Criteria.where("PubDateStart").lt(LocalDateTime.now()));
        }

        if (title != null && !title.isEmpty()) {
            criteriaList.add(Criteria.where("Title").is(title));
        }

        if (categoryID != null) {
            criteriaList.add(Criteria.where("CategoryID").is(categoryID));
        }

        if (status != null) {
            criteriaList.add(Criteria.where("Status").is(status.getCode()));
        }

        if (mpIndex) {
            // MP后台首页仅查询 1|运营平台 4|云CRM的公告
            criteriaList.add(new Criteria().orOperator(
                    Criteria.where("PlatformID").is(1),
                    Criteria.where("PlatformID").is(4),
                    Criteria.where("PlatformID").is(null)));
        }

        if (!criteriaList.isEmpty()) {
            query.addCriteria(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        }

        return query;
    }
}
