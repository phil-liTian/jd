package com.jd.mallcoo.cardvoucher.ts.repository.statistics;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.statistics.UserGetRuleStatistics;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 用户领取券数量统计（券模板维度）表 - 仓储
 * 对应 C#: UserGetRuleStatisticsRepository
 */
@Repository
public class UserGetRuleStatisticsRepository extends ExtCardVoucherBaseRepository<UserGetRuleStatistics, Long> {

    /**
     * 用户领取券数量统计（券模板维度）统计
     *
     * @param mallID       商场ID
     * @param ruleID       券模板ID
     * @param userID       用户ID
     * @param platformType 券所属渠道
     * @param count        数量
     * @return 统计结果
     */
    public UserGetRuleStatistics statistics(long mallID, long ruleID, long userID, int platformType, int count) {
        QueryWrapper<UserGetRuleStatistics> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID)
                .eq("RuleID", ruleID)
                .eq("UserID", userID);

        UpdateWrapper<UserGetRuleStatistics> uw = new UpdateWrapper<>();
        uw.eq("MallID", mallID)
                .eq("RuleID", ruleID)
                .eq("UserID", userID)
                .setSql("`Count` = `Count` + " + count)
                .set("UpdateTime", LocalDateTime.now());

        UserGetRuleStatistics entity = findOneAndUpdate(qw, uw);

        if (entity == null) {
            entity = getEntity(mallID, ruleID, userID, platformType, count);
            try {
                insert(entity);
                return entity;
            } catch (Exception e) {
                entity = findOneAndUpdate(qw, uw);
            }
        }

        return entity;
    }

    /**
     * 获取统计实体
     *
     * @param mallID       商场ID
     * @param ruleID       券模板ID
     * @param userID       用户ID
     * @param platformType 券所属渠道
     * @param count        数量
     * @return 统计实体
     */
    private UserGetRuleStatistics getEntity(long mallID, long ruleID, long userID, int platformType, int count) {
        UserGetRuleStatistics entity = new UserGetRuleStatistics();
        entity.setMallID(mallID);
        entity.setRuleID(ruleID);
        entity.setUserID(userID);
        entity.setPlatformType(platformType);
        entity.setCount(count);
        entity.setUpdateTime(LocalDateTime.now());

        return entity;
    }
}
