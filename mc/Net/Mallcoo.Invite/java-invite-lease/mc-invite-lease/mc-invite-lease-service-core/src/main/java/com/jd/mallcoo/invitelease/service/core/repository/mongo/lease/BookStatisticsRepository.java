package com.jd.mallcoo.invitelease.service.core.repository.mongo.lease;

import com.jd.mallcoo.invitelease.pojo.mongo.lease.BookStatistics;
import com.jd.mallcoo.invitelease.service.core.repository.mongo.BaseStringRepository;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 预约统计仓储
 */
@Repository
public class BookStatisticsRepository extends BaseStringRepository<BookStatistics> {

    /**
     * 获取基础仓储
     *
     * @return 基础仓储
     */
    public BaseStringRepository<BookStatistics> Repository() {
        return this;
    }

    /**
     * 物品兑换数目控制
     * 对应 C# 代码：UpdateBookCount
     *
     * @param mid 商城ID
     * @param lid 物品ID
     * @param uid 用户ID
     * @param count 数量
     * @param maxCount 最大数量
     * @return 统计信息
     */
    public BookStatistics UpdateBookCount(Long mid, Long lid, Long uid, Integer count, Integer maxCount) {
        Criteria criteria = Criteria.where("LID").is(lid).and("UID").is(uid);

        BookStatistics statistics = queryOne(criteria);
        if (statistics != null) {
            // 记录已存在：使用带限制条件的更新
            Criteria limitCriteria = Criteria.where("LID").is(lid).and("UID").is(uid)
                    .and("Count").lte(maxCount - count);

            Update update = new Update()
                    .inc("Count", count)
                    .set("BookTime", LocalDateTime.now());

            FindAndModifyOptions options = FindAndModifyOptions.options().returnNew(true);
            statistics = getMongoTemplate().findAndModify(
                    new Query(limitCriteria),
                    update,
                    options,
                    BookStatistics.class
            );
            return statistics;
        } else {
            // 记录不存在：upsert 插入新记录，然后检查是否超出限制
            Update insert = new Update()
                    .set("UID", uid)
                    .set("LID", lid)
                    .set("MallID", mid)
                    .inc("Count", count)
                    .set("BookTime", LocalDateTime.now());

            FindAndModifyOptions options = FindAndModifyOptions.options().upsert(true).returnNew(true);
            statistics = getMongoTemplate().findAndModify(
                    new Query(criteria),
                    insert,
                    options,
                    BookStatistics.class
            );

            if (statistics != null && statistics.getCount() > maxCount) {
                // 还原库存（回滚）
                UpdateBookCount(mid, lid, uid, -count);
                return null;
            }
            return statistics;
        }
    }

    /**
     * 总数兑换控制
     * 对应 C# 代码：UpdateAllBookCount
     *
     * @param mid 商城ID
     * @param uid 用户ID
     * @param count 数量
     * @param maxCount 最大数量
     * @return 统计信息
     */
    public BookStatistics UpdateAllBookCount(Long mid, Long uid, Integer count, Integer maxCount) {
        Criteria criteria = Criteria.where("MallID").is(mid).and("UID").is(uid).and("LID").is(0L);

        BookStatistics statistics = queryOne(criteria);
        if (statistics != null) {
            // 记录已存在：使用带限制条件的更新
            Criteria limitCriteria = Criteria.where("MallID").is(mid).and("UID").is(uid).and("LID").is(0L)
                    .and("Count").lte(maxCount - count);

            Update update = new Update()
                    .inc("Count", count)
                    .set("BookTime", LocalDateTime.now());

            FindAndModifyOptions options = FindAndModifyOptions.options().returnNew(true);
            statistics = getMongoTemplate().findAndModify(
                    new Query(limitCriteria),
                    update,
                    options,
                    BookStatistics.class
            );
            return statistics;
        } else {
            // 记录不存在：upsert 插入新记录，然后检查是否超出限制
            Update insert = new Update()
                    .set("UID", uid)
                    .set("LID", 0L)
                    .set("MallID", mid)
                    .inc("Count", count)
                    .set("BookTime", LocalDateTime.now());

            FindAndModifyOptions options = FindAndModifyOptions.options().upsert(true).returnNew(true);
            statistics = getMongoTemplate().findAndModify(
                    new Query(criteria),
                    insert,
                    options,
                    BookStatistics.class
            );

            if (statistics != null && statistics.getCount() > maxCount) {
                // 还原库存（回滚）
                UpdateAllBookCount(mid, uid, -count);
                return null;
            }
            return statistics;
        }
    }

    /**
     * 更新总租借数量（无限制）
     * 对应 C# 代码：UpdateAllBookCount(Long mid, Long uid, int count)
     *
     * @param mid 商城ID
     * @param uid 用户ID
     * @param count 数量
     */
    public void UpdateAllBookCount(Long mid, Long uid, Integer count) {
        Criteria criteria = Criteria.where("MallID").is(mid).and("UID").is(uid).and("LID").is(0L);

        Update update = new Update()
                .inc("Count", count)
                .set("BookTime", LocalDateTime.now());

        getMongoTemplate().findAndModify(new Query(criteria), update, BookStatistics.class);
    }

    /**
     * 更新物品租借数量（无限制）
     * 对应 C# 代码：UpdateBookCount(Long mid, Long lid, Long uid, int count)
     *
     * @param mid 商城ID
     * @param lid 物品ID
     * @param uid 用户ID
     * @param count 数量
     */
    public void UpdateBookCount(Long mid, Long lid, Long uid, Integer count) {
        Criteria criteria = Criteria.where("MallID").is(mid).and("UID").is(uid).and("LID").is(lid);

        Update update = new Update()
                .inc("Count", count)
                .set("BookTime", LocalDateTime.now());

        getMongoTemplate().findAndModify(new Query(criteria), update, BookStatistics.class);
    }

    /**
     * 获取总租借数量
     * 对应 C# 代码：GetAllBookCount
     *
     * @param mid 商城ID
     * @param uid 用户ID
     * @return 租借数量
     */
    public Integer GetAllBookCount(Long mid, Long uid) {
        Criteria criteria = Criteria.where("MallID").is(mid).and("UID").is(uid).and("LID").is(0L);

        BookStatistics bookStatistics = queryOne(criteria);
        if (bookStatistics != null) {
            return bookStatistics.getCount();
        }
        return 0;
    }

    /**
     * 获取物品租借数量
     * 对应 C# 代码：getBoookCount (注意 C# 原代码拼写错误)
     *
     * @param mid 商城ID
     * @param uid 用户ID
     * @param lid 物品ID
     * @return 租借数量
     */
    public Integer getBoookCount(Long mid, Long uid, Long lid) {
        Criteria criteria = Criteria.where("MallID").is(mid).and("UID").is(uid).and("LID").is(lid);

        BookStatistics bookStatistics = queryOne(criteria);
        if (bookStatistics != null) {
            return bookStatistics.getCount();
        }
        return 0;
    }
}
