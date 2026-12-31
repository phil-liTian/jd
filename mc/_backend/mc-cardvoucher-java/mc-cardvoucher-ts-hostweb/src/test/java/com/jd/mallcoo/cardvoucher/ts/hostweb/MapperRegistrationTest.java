package com.jd.mallcoo.cardvoucher.ts.hostweb;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import org.junit.jupiter.api.Test;
import org.mybatis.spring.annotation.MapperScan;

import java.util.Arrays;
import java.util.List;

import static org.junit.jupiter.api.Assertions.assertNotNull;
import static org.junit.jupiter.api.Assertions.assertTrue;

class MapperRegistrationTest {

    private static final String MAPPER_PACKAGE = "com.jd.mallcoo.cardvoucher.ts.repository.mapper";

    @Test
    void registersMappersForAllMySqlRepositories() throws ClassNotFoundException {
        List<String> entities = List.of(
                "CardVoucherInfo", "CardVoucherRule", "ChangeCouponFollowUpTask",
                "CouponAffiliate", "CouponCodeExportDetail", "CouponCodeExportTask",
                "CouponDonationInfo", "CouponExpireTask",
                "CouponExpiredNoticeTask", "CouponLifeCycle", "CouponUserComplementTask",
                "CouponUseStateNotifyTask", "DailySendCouponStatistics", "DailyVerifyStatisticsV2",
                "MPPutInCouponInfo", "MPPutInCouponRule", "MPPutInInfoTRuleInfo",
                "MPSendRequestTask", "MpSendMsgGroupTask", "MpSendUserMsgTask",
                "OperatingLog", "PushHis", "PutInChannel", "PutInCouponManage",
                "RuleEditJoinPartTask", "SendAbandonedTask", "SendCouponFollowUpTask",
                "SendCouponNoticeTask", "TotalSendCouponStatistics", "TotalVerifyStatisticsV2",
                "UserExportTask", "UserGetRuleStatistics"
        );

        for (String entity : entities) {
            Class<?> mapper = Class.forName(MAPPER_PACKAGE + "." + entity + "Mapper");
            assertTrue(BaseMapper.class.isAssignableFrom(mapper), mapper.getName());
        }

        MapperScan mapperScan = ServiceInitializer.class.getAnnotation(MapperScan.class);
        assertNotNull(mapperScan);
        assertTrue(Arrays.asList(mapperScan.value()).contains(MAPPER_PACKAGE));
    }
}
