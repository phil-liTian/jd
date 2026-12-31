package com.jd.mallcoo.cardvoucher.mp.service.statistics;

import com.jd.mallcoo.cardvoucher.mp.repository.statistics.CouponChannelStatisticsRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 卡券渠道投放统计服务
 * 对应 C#: Mc.CardVoucher.MP.Service.CouponChannelStatisticsService
 */
@Service
public class CouponChannelStatisticsService {

    @Autowired
    private CouponChannelStatisticsRepository ccsRepository;

    /**
     * 投放统计
     *
     * @param mallID          商场ID
     * @param cvrID           卡券ID
     * @param putInChannelID  投放渠道ID
     * @param count           投放卡券库存数
     * @param operatingID     操作人ID
     * @param operatingName   操作人用户姓名
     * @return 是否统计成功
     */
    public boolean putOnChannelStatistics(long mallID, long cvrID, String putInChannelID,
                                          int count, long operatingID, String operatingName) {
        return ccsRepository.statistics(mallID, cvrID, putInChannelID, count, operatingID, operatingName);
    }
}
