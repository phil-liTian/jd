package com.jd.mallcoo.cardvoucher.mp.repository.statistics;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.statistics.CouponChannelStatistics;
import com.jd.mallcoo.cardvoucher.entity.log.OperatingLog;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.mp.repository.log.OperatingLogRepository;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 卡券渠道投放统计
 * 对应 C#: CouponChannelStatisticsRepositoryAsync (Mc.CardVoucher.MP.Repository.Statistics)
 */
@Repository
public class CouponChannelStatisticsRepository extends CardVoucherBaseRepository<CouponChannelStatistics, String> {

    /**
     * 表名
     */
    private static final String TABLE_NAME = "CouponChannelStatistics";

    @Autowired
    private OperatingLogRepository operatingLogRepository;

    /**
     * 统计
     *
     * @param mallId         商场ID
     * @param cvrId          卡券ID
     * @param putInChannelId 投放渠道ID
     * @param count          投放卡券库存数
     * @param operatingId    操作人ID
     * @param operatingName  操作人用户姓名
     * @return 是否统计成功
     */
    public boolean statistics(Long mallId, Long cvrId, String putInChannelId, int count,
                              Long operatingId, String operatingName) {
        CouponChannelStatistics gcs;
        try {
            QueryWrapper<CouponChannelStatistics> readQw = new QueryWrapper<>();
            readQw.eq("MallID", mallId)
                    .eq("CVRID", cvrId)
                    .eq("PICID", putInChannelId);

            UpdateWrapper<CouponChannelStatistics> uw = new UpdateWrapper<>();
            uw.eq("MallID", mallId)
                    .eq("CVRID", cvrId)
                    .eq("PICID", putInChannelId)
                    .setSql("`Count` = `Count` + " + count)
                    .set("CreateTime", LocalDateTime.now());
            // TODO(mongo-to-mysql): 原MongoDB findOneAndUpdate 使用 upsert=true，MySQL需先查再决定insert或update
            gcs = findOneAndUpdate(readQw, uw);
        } catch (Exception e) {
            throw e;
        } finally {
            String contentAfter = String.format("商场ID为【%d】，卡券ID为【%d】，投放渠道ID为【%s】的统计数量+%d",
                    mallId, cvrId, putInChannelId, count);
            OperatingLog log = new OperatingLog();
            log.setContentAfter(contentAfter);
            log.setContentBefore("");
            log.setMallID(mallId);
            log.setOperatingID(operatingId);
            log.setOperatingName(operatingName);
            log.setOperatingTime(LocalDateTime.now());
            log.setTableName(TABLE_NAME);
            log.setType(LogType.Statistics.getCode());
            operatingLogRepository.add(log);
        }

        return gcs != null;
    }
}
