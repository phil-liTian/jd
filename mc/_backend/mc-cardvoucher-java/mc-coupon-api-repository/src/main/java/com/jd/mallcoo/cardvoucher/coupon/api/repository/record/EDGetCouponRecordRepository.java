package com.jd.mallcoo.cardvoucher.coupon.api.repository.record;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper.EDGetCouponRecordMapper;
import com.jd.mallcoo.cardvoucher.entity.info.EDGetCouponRecord;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 每日领券记录仓储
 * 对应 C#: EDGetCouponRecordRepositoryAsync (Mc.CardVoucher.MP.Repository.Info)
 */
@Repository
public class EDGetCouponRecordRepository extends ExtCardVoucherBaseRepository<EDGetCouponRecord, Long> {

    private final EDGetCouponRecordMapper mapper;

    public EDGetCouponRecordRepository(EDGetCouponRecordMapper mapper) {
        this.mapper = mapper;
    }

    /**
     * 查询指定天的领取记录
     */
    public EDGetCouponRecord get(long mallID, long picmID, long getTimeCount) {
        QueryWrapper<EDGetCouponRecord> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID).eq("GetTimeCount", getTimeCount).eq("PICMID", picmID);
        return get(qw);
    }

    /**
     * 查询指定天的领取记录
     */
    public List<EDGetCouponRecord> getList(long mallID, List<Long> picmIDList, long getTimeCount) {
        QueryWrapper<EDGetCouponRecord> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID).eq("GetTimeCount", getTimeCount).in("PICMID", picmIDList);
        return getList(qw);
    }

    public EDGetCouponRecord updateGetCount(long picmid, int maxCount, long day, boolean infinite) {
        mapper.insertIgnore(picmid, day);
        if (mapper.increment(picmid, day, maxCount, infinite) != 1) {
            return null;
        }
        return new EDGetCouponRecord().setPicmID(picmid).setGetTimeCount(day);
    }

    /**
     * 重置每日统计数量(-1操作)
     */
    public void restoreCount(long picmid, long day) {
        mapper.decrement(picmid, day);
    }

    /**
     * 更新当日领取数量[撤销]
     */
    public EDGetCouponRecord updateGetCountCancel(long picmID, long getTimeCount, long mallID) {
        QueryWrapper<EDGetCouponRecord> readQw = new QueryWrapper<>();
        readQw.eq("PICMID", picmID).eq("MallID", mallID).eq("GetTimeCount", getTimeCount);

        UpdateWrapper<EDGetCouponRecord> uw = new UpdateWrapper<>();
        uw.eq("PICMID", picmID).eq("MallID", mallID).eq("GetTimeCount", getTimeCount)
                .ge("`Count`", 1)
                .setSql("`Count`=`Count`-1");

        return findOneAndUpdate(readQw, uw);
    }

    /**
     * 更新当日领取数量[撤销回滚]
     */
    public EDGetCouponRecord updateGetCountRollback(long picmID, long getTimeCount, long mallID) {
        QueryWrapper<EDGetCouponRecord> readQw = new QueryWrapper<>();
        readQw.eq("PICMID", picmID).eq("MallID", mallID).eq("GetTimeCount", getTimeCount);

        UpdateWrapper<EDGetCouponRecord> uw = new UpdateWrapper<>();
        uw.eq("PICMID", picmID).eq("MallID", mallID).eq("GetTimeCount", getTimeCount)
                .setSql("`Count`=`Count`+1");

        return findOneAndUpdate(readQw, uw);
    }
}
