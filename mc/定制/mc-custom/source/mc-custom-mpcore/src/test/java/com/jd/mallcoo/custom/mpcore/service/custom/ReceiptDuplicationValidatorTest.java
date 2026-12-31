package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.pojo.mongo.custom.receipt.ConsumptionReceipt;
import org.junit.Before;
import org.junit.Test;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Arrays;
import java.util.Collections;
import java.util.List;

import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertTrue;

/**
 * 判重逻辑规则（TDD - RED 阶段先写测试）：
 *
 * 三要素：consumptionTime + consumptionAmount + consumptionStoreId
 * 四要素 = 三要素 + transactionSerialNumber (TSN)
 *
 * 判重矩阵（三要素相同、同一活动时）：
 * 新录入无TSN + 已有无TSN  => 重复
 * 新录入有TSN + 已有有TSN (相同) => 重复
 * 新录入有TSN + 已有有TSN (不同) => 不重复
 * 新录入有TSN + 已有无TSN  => 重复（新TSN不能规避已有无TSN记录）
 * 新录入无TSN + 已有有TSN  => 重复（无TSN视为三要素命中即重复）
 */
public class ReceiptDuplicationValidatorTest {

    private static final Long MALL_ID = 1001L;
    private static final Long ACTIVITY_ID = 500L;
    private static final Long OTHER_ACTIVITY_ID = 600L;
    private static final Long STORE_ID = 200L;
    private static final BigDecimal AMOUNT = new BigDecimal("300.00");
    private static final LocalDateTime TIME = LocalDateTime.of(2025, 6, 1, 14, 30, 0);
    private static final String TSN_A = "SN-ABC-001";
    private static final String TSN_B = "SN-XYZ-999";

    private ReceiptDuplicationValidator validator;

    @Before
    public void setUp() {
        validator = new ReceiptDuplicationValidator();
    }

    // ==================== 场景一：双方均无TSN，三要素相同 ====================

    @Test
    public void isDuplicate_bothNoTsn_sameActivity_returnsTrue() {
        ConsumptionReceipt existing = buildReceipt(null, ACTIVITY_ID, 1);
        assertTrue(validator.isDuplicate(ACTIVITY_ID, null, 0L,
                Collections.singletonList(existing)));
    }

    @Test
    public void isDuplicate_bothNoTsn_differentActivity_returnsFalse() {
        ConsumptionReceipt existing = buildReceipt(null, OTHER_ACTIVITY_ID, 1);
        assertFalse(validator.isDuplicate(ACTIVITY_ID, null, 0L,
                Collections.singletonList(existing)));
    }

    // ==================== 场景二：双方有TSN且相同 ====================

    @Test
    public void isDuplicate_bothHaveSameTsn_sameActivity_returnsTrue() {
        ConsumptionReceipt existing = buildReceipt(TSN_A, ACTIVITY_ID, 1);
        assertTrue(validator.isDuplicate(ACTIVITY_ID, TSN_A, 0L,
                Collections.singletonList(existing)));
    }

    // ==================== 场景三：双方有TSN但不同 ====================

    @Test
    public void isDuplicate_bothHaveDifferentTsn_sameActivity_returnsFalse() {
        ConsumptionReceipt existing = buildReceipt(TSN_A, ACTIVITY_ID, 1);
        assertFalse(validator.isDuplicate(ACTIVITY_ID, TSN_B, 0L,
                Collections.singletonList(existing)));
    }

    // ==================== 场景四：新录入有TSN，已有记录无TSN ====================

    @Test
    public void isDuplicate_newHasTsn_existingNoTsn_sameActivity_returnsTrue() {
        ConsumptionReceipt existing = buildReceipt(null, ACTIVITY_ID, 1);
        assertTrue(validator.isDuplicate(ACTIVITY_ID, TSN_A, 0L,
                Collections.singletonList(existing)));
    }

    // ==================== 场景五：新录入无TSN，已有记录有TSN ====================

    @Test
    public void isDuplicate_newNoTsn_existingHasTsn_sameActivity_returnsTrue() {
        ConsumptionReceipt existing = buildReceipt(TSN_A, ACTIVITY_ID, 1);
        assertTrue(validator.isDuplicate(ACTIVITY_ID, null, 0L,
                Collections.singletonList(existing)));
    }

    // ==================== 空字符串等价于null的TSN处理 ====================

    @Test
    public void isDuplicate_newTsnEmptyString_treatedAsNoTsn() {
        ConsumptionReceipt existing = buildReceipt(null, ACTIVITY_ID, 1);
        assertTrue(validator.isDuplicate(ACTIVITY_ID, "", 0L,
                Collections.singletonList(existing)));
    }

    @Test
    public void isDuplicate_existingTsnEmptyString_treatedAsNoTsn() {
        ConsumptionReceipt existing = buildReceipt("", ACTIVITY_ID, 1);
        assertTrue(validator.isDuplicate(ACTIVITY_ID, null, 0L,
                Collections.singletonList(existing)));
    }

    // ==================== 状态过滤：营销失败(status=2)不参与判重 ====================

    @Test
    public void isDuplicate_existingStatusIsMarketingFailed_notCountedAsDuplicate() {
        ConsumptionReceipt existing = buildReceipt(null, ACTIVITY_ID, 2); // 营销失败
        assertFalse(validator.isDuplicate(ACTIVITY_ID, null, 0L,
                Collections.singletonList(existing)));
    }

    @Test
    public void isDuplicate_existingStatusIsSuccess_countedAsDuplicate() {
        ConsumptionReceipt existing = buildReceipt(null, ACTIVITY_ID, 1);
        assertTrue(validator.isDuplicate(ACTIVITY_ID, null, 0L,
                Collections.singletonList(existing)));
    }

    @Test
    public void isDuplicate_existingStatusIsPending_countedAsDuplicate() {
        ConsumptionReceipt existing = buildReceipt(null, ACTIVITY_ID, 0);
        assertTrue(validator.isDuplicate(ACTIVITY_ID, null, 0L,
                Collections.singletonList(existing)));
    }

    // ==================== 编辑场景：排除自身ID ====================

    @Test
    public void isDuplicate_editScenario_selfIdExcluded_returnsFalse() {
        ConsumptionReceipt existing = buildReceiptWithId(null, ACTIVITY_ID, 1, 999L);
        assertFalse(validator.isDuplicate(ACTIVITY_ID, null, 999L,
                Collections.singletonList(existing)));
    }

    @Test
    public void isDuplicate_editScenario_otherIdPresent_returnsTrue() {
        ConsumptionReceipt existing = buildReceiptWithId(null, ACTIVITY_ID, 1, 888L);
        assertTrue(validator.isDuplicate(ACTIVITY_ID, null, 999L,
                Collections.singletonList(existing)));
    }

    // ==================== 空列表：无候选记录 ====================

    @Test
    public void isDuplicate_noExistingReceipts_returnsFalse() {
        assertFalse(validator.isDuplicate(ACTIVITY_ID, TSN_A, 0L,
                Collections.emptyList()));
    }

    // ==================== 多条候选记录中混合场景 ====================

    @Test
    public void isDuplicate_multipleExisting_oneNoTsnSameActivity_newHasTsn_returnsTrue() {
        ConsumptionReceipt r1 = buildReceiptWithId(TSN_B, OTHER_ACTIVITY_ID, 1, 100L); // 不同活动+不同TSN
        ConsumptionReceipt r2 = buildReceiptWithId(null, ACTIVITY_ID, 1, 101L);         // 同活动无TSN
        assertTrue(validator.isDuplicate(ACTIVITY_ID, TSN_A, 0L,
                Arrays.asList(r1, r2)));
    }

    @Test
    public void isDuplicate_multipleExisting_allDifferentTsnSameActivity_returnsFalse() {
        ConsumptionReceipt r1 = buildReceiptWithId(TSN_B, ACTIVITY_ID, 1, 100L);
        ConsumptionReceipt r2 = buildReceiptWithId("SN-OTHER", ACTIVITY_ID, 1, 101L);
        // 所有现有记录都有TSN且与新录入TSN_A不同，均不构成重复
        assertFalse(validator.isDuplicate(ACTIVITY_ID, TSN_A, 0L,
                Arrays.asList(r1, r2)));
    }

    // ==================== 工具方法 ====================

    private ConsumptionReceipt buildReceipt(String tsn, Long activityId, int status) {
        return buildReceiptWithId(tsn, activityId, status, 0L);
    }

    private ConsumptionReceipt buildReceiptWithId(String tsn, Long activityId, int status, Long id) {
        ConsumptionReceipt r = new ConsumptionReceipt();
        r.setId(id);
        r.setMallid(MALL_ID);
        r.setConsumptionTime(TIME);
        r.setConsumptionAmount(AMOUNT);
        r.setConsumptionStoreId(STORE_ID);
        r.setReceiptActivityId(activityId);
        r.setTransactionSerialNumber(tsn);
        r.setStatus(status);
        return r;
    }

    // ==================== isMutuallyExclusiveConflict 场景 ====================

    /** 三要素相同、TSN相同 → 确实是同一张小票，且参与互斥活动 → 冲突 */
    @Test
    public void isMutuallyExclusiveConflict_sameTsn_inExclusiveActivity_returnsTrue() {
        ConsumptionReceipt existing = buildReceiptWithId(TSN_A, OTHER_ACTIVITY_ID, 1, 100L);
        List<Long> exclusiveIds = Collections.singletonList(OTHER_ACTIVITY_ID);
        assertTrue(validator.isMutuallyExclusiveConflict(TSN_A, 0L, exclusiveIds,
                Collections.singletonList(existing)));
    }

    /** 关键修复验证：三要素相同但TSN不同 → 不同张小票 → 不应触发互斥拦截 */
    @Test
    public void isMutuallyExclusiveConflict_differentTsn_inExclusiveActivity_returnsFalse() {
        ConsumptionReceipt existing = buildReceiptWithId(TSN_A, OTHER_ACTIVITY_ID, 1, 100L);
        List<Long> exclusiveIds = Collections.singletonList(OTHER_ACTIVITY_ID);
        // 新录入 TSN_B ≠ TSN_A → 不同张小票，不应被互斥拦截
        assertFalse(validator.isMutuallyExclusiveConflict(TSN_B, 0L, exclusiveIds,
                Collections.singletonList(existing)));
    }

    /** 新录入无TSN，已有记录有TSN，参与互斥活动 → 视为同一张，冲突 */
    @Test
    public void isMutuallyExclusiveConflict_newNoTsn_existingHasTsn_inExclusiveActivity_returnsTrue() {
        ConsumptionReceipt existing = buildReceiptWithId(TSN_A, OTHER_ACTIVITY_ID, 1, 100L);
        List<Long> exclusiveIds = Collections.singletonList(OTHER_ACTIVITY_ID);
        assertTrue(validator.isMutuallyExclusiveConflict(null, 0L, exclusiveIds,
                Collections.singletonList(existing)));
    }

    /** 新录入有TSN，已有记录无TSN，参与互斥活动 → 视为同一张，冲突 */
    @Test
    public void isMutuallyExclusiveConflict_newHasTsn_existingNoTsn_inExclusiveActivity_returnsTrue() {
        ConsumptionReceipt existing = buildReceiptWithId(null, OTHER_ACTIVITY_ID, 1, 100L);
        List<Long> exclusiveIds = Collections.singletonList(OTHER_ACTIVITY_ID);
        assertTrue(validator.isMutuallyExclusiveConflict(TSN_A, 0L, exclusiveIds,
                Collections.singletonList(existing)));
    }

    /** 已有记录参与互斥活动但状态为营销失败(2) → 不触发互斥 */
    @Test
    public void isMutuallyExclusiveConflict_existingMarketingFailed_returnsFalse() {
        ConsumptionReceipt existing = buildReceiptWithId(TSN_A, OTHER_ACTIVITY_ID, 2, 100L);
        List<Long> exclusiveIds = Collections.singletonList(OTHER_ACTIVITY_ID);
        assertFalse(validator.isMutuallyExclusiveConflict(TSN_A, 0L, exclusiveIds,
                Collections.singletonList(existing)));
    }

    /** 已有记录参与互斥活动但状态为累计中(3) → 不触发互斥 */
    @Test
    public void isMutuallyExclusiveConflict_existingAccumulating_returnsFalse() {
        ConsumptionReceipt existing = buildReceiptWithId(TSN_A, OTHER_ACTIVITY_ID, 3, 100L);
        List<Long> exclusiveIds = Collections.singletonList(OTHER_ACTIVITY_ID);
        assertFalse(validator.isMutuallyExclusiveConflict(TSN_A, 0L, exclusiveIds,
                Collections.singletonList(existing)));
    }

    /** 已有记录不在互斥活动列表中 → 不触发互斥 */
    @Test
    public void isMutuallyExclusiveConflict_notInExclusiveList_returnsFalse() {
        ConsumptionReceipt existing = buildReceiptWithId(TSN_A, ACTIVITY_ID, 1, 100L);
        List<Long> exclusiveIds = Collections.singletonList(OTHER_ACTIVITY_ID); // ACTIVITY_ID不在互斥列表
        assertFalse(validator.isMutuallyExclusiveConflict(TSN_A, 0L, exclusiveIds,
                Collections.singletonList(existing)));
    }

    /** 编辑场景：自身记录在互斥列表 → 排除自身后不触发互斥 */
    @Test
    public void isMutuallyExclusiveConflict_selfIdExcluded_returnsFalse() {
        ConsumptionReceipt existing = buildReceiptWithId(TSN_A, OTHER_ACTIVITY_ID, 1, 999L);
        List<Long> exclusiveIds = Collections.singletonList(OTHER_ACTIVITY_ID);
        assertFalse(validator.isMutuallyExclusiveConflict(TSN_A, 999L, exclusiveIds,
                Collections.singletonList(existing)));
    }
}
