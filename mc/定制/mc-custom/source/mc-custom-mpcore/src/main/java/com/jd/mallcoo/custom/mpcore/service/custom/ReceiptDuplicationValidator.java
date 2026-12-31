package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.pojo.mongo.custom.receipt.ConsumptionReceipt;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 小票判重校验器
 *
 * 判重矩阵（三要素相同、同一活动时）：
 *
 * | 新录入 TSN | 已有记录 TSN | 结果   |
 * |-----------|------------|-------|
 * | 无         | 无          | 重复   |
 * | 有 (A)    | 有 (A 相同) | 重复   |
 * | 有 (A)    | 有 (B 不同) | 不重复 |
 * | 有 (A)    | 无          | 重复   |  ← 新TSN无法规避旧无TSN记录
 * | 无         | 有 (A)      | 重复   |  ← 无TSN视为三要素命中
 *
 * 营销失败(status=2)的记录不参与判重，允许对同一张小票重新录入。
 */
@Component
public class ReceiptDuplicationValidator {

    private static final int STATUS_MARKETING_FAILED = 2;

    /**
     * 判断新录入的小票是否与候选记录中存在同活动重复
     *
     * @param newActivityId    新录入的活动ID
     * @param newTsn           新录入的交易流水号（可为null或空串）
     * @param currentReceiptId 当前编辑的小票ID（新增时传0，用于排除自身）
     * @param candidates       按三要素查询返回的所有候选记录
     * @return true=存在重复；false=不重复
     */
    public boolean isDuplicate(Long newActivityId, String newTsn,
                               Long currentReceiptId, List<ConsumptionReceipt> candidates) {
        if (candidates == null || candidates.isEmpty()) {
            return false;
        }

        for (ConsumptionReceipt existing : candidates) {
            // 排除自身（编辑场景）
            if (currentReceiptId != null && currentReceiptId > 0
                    && currentReceiptId.equals(existing.getId())) {
                continue;
            }
            // 营销失败记录不参与判重
            if (existing.getStatus() != null && existing.getStatus() == STATUS_MARKETING_FAILED) {
                continue;
            }
            // 只对同一活动做判重（允许同一张小票参与不同活动）
            if (!newActivityId.equals(existing.getReceiptActivityId())) {
                continue;
            }
            if (isSameReceipt(newTsn, existing)) {
                return true;
            }
        }

        return false;
    }

    /**
     * 判断新录入的小票是否与候选记录中存在互斥活动冲突。
     * 先用 TSN 匹配规则识别出"同一张小票"，再检查它是否参与过互斥活动。
     *
     * @param newTsn                      新录入的交易流水号
     * @param currentReceiptId            当前编辑的小票ID（新增时传0）
     * @param mutuallyExclusiveActivityIds 当前活动配置的互斥活动ID列表
     * @param candidates                  按三要素查询返回的所有候选记录
     * @return true=存在互斥冲突；false=无冲突
     */
    public boolean isMutuallyExclusiveConflict(String newTsn, Long currentReceiptId,
                                               List<Long> mutuallyExclusiveActivityIds,
                                               List<ConsumptionReceipt> candidates) {
        if (candidates == null || candidates.isEmpty()) {
            return false;
        }

        for (ConsumptionReceipt existing : candidates) {
            // 排除自身
            if (currentReceiptId != null && currentReceiptId > 0
                    && currentReceiptId.equals(existing.getId())) {
                continue;
            }
            // 排除营销失败和累计中状态
            if (existing.getStatus() != null
                    && (existing.getStatus() == 2 || existing.getStatus() == 3)) {
                continue;
            }
            // 不在互斥活动列表中，跳过
            if (!mutuallyExclusiveActivityIds.contains(existing.getReceiptActivityId())) {
                continue;
            }
            // 只有确认是同一张小票，才算互斥冲突
            if (isSameReceipt(newTsn, existing)) {
                return true;
            }
        }

        return false;
    }

    /**
     * 判断新录入的小票与一条已有记录是否为同一张实体小票（不考虑活动、状态）。
     *
     * 规则：
     * 双方均无TSN          → 同一张（三要素相同即等价）
     * 双方均有TSN且相同    → 同一张
     * 双方均有TSN但不同    → 不同张
     * 一方有TSN/另一方无   → 同一张（无TSN无法区分，保守视为相同）
     */
    public boolean isSameReceipt(String newTsn, ConsumptionReceipt existing) {
        boolean newHasTsn = StringUtils.isNotBlank(newTsn);
        boolean existingHasTsn = StringUtils.isNotBlank(existing.getTransactionSerialNumber());

        if (newHasTsn && existingHasTsn) {
            // 双方均有TSN：必须相同才算同一张
            return newTsn.equals(existing.getTransactionSerialNumber());
        }

        // 其余三种情况（双方无TSN、新有旧无、新无旧有）均视为同一张
        return true;
    }
}
