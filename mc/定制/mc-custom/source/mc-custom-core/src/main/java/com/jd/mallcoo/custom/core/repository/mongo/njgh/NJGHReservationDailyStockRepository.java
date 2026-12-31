package com.jd.mallcoo.custom.core.repository.mongo.njgh;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.njgh.NJGHReservationDailyStock;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * 南京光环来宾楼 - 参观预约每日库存 Repository（按「时段 + 日期」维度）
 *
 * @author liuxiaoqing45
 */
@Repository
public class NJGHReservationDailyStockRepository extends BaseIDRepository<NJGHReservationDailyStock> {

    private static final Logger logger = LoggerFactory.getLogger(NJGHReservationDailyStockRepository.class);

    /**
     * 查询指定时段某日的库存记录（不存在返回 null）
     */
    public NJGHReservationDailyStock queryBySlotAndDate(Long slotId, String reserveDate) {
        if (slotId == null || reserveDate == null || reserveDate.isEmpty()) {
            return null;
        }
        return queryOne(Criteria.where("SlotId").is(slotId).and("ReserveDate").is(reserveDate));
    }

    /**
     * 确保「时段 + 日期」库存记录存在（不存在则创建，BookedCount=0），返回该记录。
     *
     * 依赖 BaseIDEntity 的自增主键机制，故走 saveEntity 而非 upsert。
     * 存在并发插入可能，此处捕获后重查兜底。
     */
    private NJGHReservationDailyStock ensureExists(Long mallId, Long ticketId, Long slotId, String reserveDate) {
        NJGHReservationDailyStock exist = queryBySlotAndDate(slotId, reserveDate);
        if (exist != null) {
            logger.info("NJGH ensureExists 已存在, SlotId={}, ReserveDate={}, BookedCount={}", slotId, reserveDate, exist.getBookedCount());
            return exist;
        }
        try {
            NJGHReservationDailyStock stock = new NJGHReservationDailyStock();
            stock.setMallid(mallId);
            stock.setTicketId(ticketId);
            stock.setSlotId(slotId);
            stock.setReserveDate(reserveDate);
            stock.setBookedCount(0);
            saveEntity(stock);
            logger.info("NJGH ensureExists 新建库存记录, SlotId={}, ReserveDate={}, Id={}", slotId, reserveDate, stock.getId());
            return stock;
        } catch (Exception e) {
            // 并发下唯一插入冲突，重查兜底
            logger.warn("NJGH ensureExists 创建库存记录异常, SlotId={}, ReserveDate={}, Err={}", slotId, reserveDate, e.getMessage());
            NJGHReservationDailyStock retry = queryBySlotAndDate(slotId, reserveDate);
            if (retry == null) {
                logger.error("NJGH ensureExists 重查仍为null, SlotId={}, ReserveDate={}", slotId, reserveDate);
            }
            return retry;
        }
    }

    /**
     * 原子扣减「时段 + 日期」已预约名额（限量场景）
     *
     * 先确保记录存在，再以 (BookedCount <= maxCapacity - quantity) 条件原子递增，防止并发超卖。
     *
     * @return true=扣减成功；false=名额不足
     */
    public boolean deductLimited(Long mallId, Long ticketId, Long slotId, String reserveDate,
                                 Integer quantity, Integer maxCapacity) {
        if (slotId == null || reserveDate == null || reserveDate.isEmpty()
                || quantity == null || quantity <= 0 || maxCapacity == null) {
            return false;
        }
        NJGHReservationDailyStock stock = ensureExists(mallId, ticketId, slotId, reserveDate);
        if (stock == null) {
            return false;
        }
        Criteria criteria = Criteria.where("SlotId").is(slotId)
                .and("ReserveDate").is(reserveDate)
                .and("BookedCount").lte(maxCapacity - quantity);
        Update update = new Update().inc("BookedCount", quantity);
        NJGHReservationDailyStock result = mongoTemplate.findAndModify(
                new Query(criteria),
                update,
                new FindAndModifyOptions().returnNew(true),
                NJGHReservationDailyStock.class
        );
        if (result != null) {
            logger.info("NJGH deductLimited 扣减成功, SlotId={}, ReserveDate={}, Qty={}, NewBookedCount={}, MaxCapacity={}",
                    slotId, reserveDate, quantity, result.getBookedCount(), maxCapacity);
        } else {
            logger.warn("NJGH deductLimited 扣减失败(名额不足), SlotId={}, ReserveDate={}, Qty={}, MaxCapacity={}",
                    slotId, reserveDate, quantity, maxCapacity);
        }
        return result != null;
    }

    /**
     * 原子递增「时段 + 日期」已预约名额（不限量场景），恒成功。
     */
    public boolean deductUnlimited(Long mallId, Long ticketId, Long slotId, String reserveDate, Integer quantity) {
        if (slotId == null || reserveDate == null || reserveDate.isEmpty()
                || quantity == null || quantity <= 0) {
            return false;
        }
        NJGHReservationDailyStock stock = ensureExists(mallId, ticketId, slotId, reserveDate);
        if (stock == null) {
            return false;
        }
        Criteria criteria = Criteria.where("SlotId").is(slotId).and("ReserveDate").is(reserveDate);
        Update update = new Update().inc("BookedCount", quantity);
        NJGHReservationDailyStock result = mongoTemplate.findAndModify(
                new Query(criteria),
                update,
                new FindAndModifyOptions().returnNew(true),
                NJGHReservationDailyStock.class
        );
        if (result != null) {
            logger.info("NJGH deductUnlimited 递增成功, SlotId={}, ReserveDate={}, Qty={}, NewBookedCount={}",
                    slotId, reserveDate, quantity, result.getBookedCount());
        } else {
            logger.warn("NJGH deductUnlimited 递增失败, SlotId={}, ReserveDate={}, Qty={}",
                    slotId, reserveDate, quantity);
        }
        return result != null;
    }

    /**
     * 回滚「时段 + 日期」已预约名额（带下限保护，BookedCount >= quantity 才回滚）
     */
    public NJGHReservationDailyStock rollback(Long slotId, String reserveDate, Integer quantity) {
        if (slotId == null || reserveDate == null || reserveDate.isEmpty()
                || quantity == null || quantity <= 0) {
            return null;
        }
        Criteria criteria = Criteria.where("SlotId").is(slotId)
                .and("ReserveDate").is(reserveDate)
                .and("BookedCount").gte(quantity);
        Update update = new Update().inc("BookedCount", -quantity);
        return mongoTemplate.findAndModify(
                new Query(criteria),
                update,
                new FindAndModifyOptions().returnNew(true),
                NJGHReservationDailyStock.class
        );
    }
}