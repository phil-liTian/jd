package com.jd.mallcoo.custom.core.repository.mongo.hj.energy;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJPreClearEnergy;
import com.mongodb.client.result.UpdateResult;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 绿能清零记录 Repository（core 层）
 * <p>两阶段清零流程：清零前提醒任务写入待清零记录(Status=1)，清零执行任务读取该批次记录重算并更新状态。
 */
@Repository
public class HJPreClearEnergyRepository extends BaseIDRepository<HJPreClearEnergy> {

    /**
     * 无需处理（计算后待清零值<=0 或账户无可扣余额）
     */
    public static final int STATUS_NO_NEED = 0;

    /**
     * 待清零状态
     */
    public static final int STATUS_PENDING = 1;

    /**
     * 已清零状态
     */
    public static final int STATUS_CLEARED = 2;

    /**
     * 清零失败（写明细成功但扣减余额失败、或执行过程抛异常，已回滚明细，失败原因见 Remark）
     */
    public static final int STATUS_FAILED = 3;

    /**
     * 查询用户指定清零年度的记录（唯一：MallID + UserID + ClearYear），用于提醒阶段幂等写入。
     *
     * @param mallId    商场ID
     * @param userId    用户ID
     * @param clearYear 清零年度
     * @return 记录；无则返回 null
     */
    public HJPreClearEnergy getByUserAndYear(Long mallId, Long userId, Integer clearYear) {
        if (mallId == null || userId == null || clearYear == null) {
            return null;
        }
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId)
                .and("ClearYear").is(clearYear)
                .and(DBConsts.IS_DEL).is(false);
        return queryOne(criteria);
    }

    /**
     * 分页查询指定批次（MallID + ClearYear）下待清零(Status=1)的记录，供清零执行任务遍历重算。
     *
     * @param mallId    商场ID
     * @param clearYear 清零年度
     * @param skip      跳过条数
     * @param limit     每页条数
     * @return 待清零记录列表
     */
    public List<HJPreClearEnergy> pagePendingRecords(Long mallId, Integer clearYear, long skip, int limit) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("ClearYear").is(clearYear)
                .and("Status").is(STATUS_PENDING)
                .and(DBConsts.IS_DEL).is(false);
        Query query = new Query(criteria);
        query.skip(skip).limit(limit);
        return mongoTemplate.find(query, getClassT());
    }

    /**
     * 【_id 游标分页】查询指定批次(MallID + ClearYear)下待清零(Status=1)的记录，按 _id 升序，
     * 仅返回 _id &gt; afterId 的记录。相比 skip/limit 深分页，游标分页在遍历期间数据增删时不漂移、不漏项。
     *
     * @param mallId    商场ID
     * @param clearYear 清零年度
     * @param afterId   游标：上一页最后一条记录的 _id，首页传 0
     * @param limit     每页条数
     * @return 待清零记录列表(按 _id 升序)
     */
    public List<HJPreClearEnergy> pagePendingRecordsAfterId(Long mallId, Integer clearYear, long afterId, int limit) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("ClearYear").is(clearYear)
                .and("Status").is(STATUS_PENDING)
                .and(DBConsts.IS_DEL).is(false)
                .and(DBConsts.ID).gt(afterId);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, DBConsts.ID)).limit(limit);
        return mongoTemplate.find(query, getClassT());
    }

    /**
     * 【滞留检测】【_id 游标分页】查询指定商场下【清零年度早于 currentClearYear 且仍处于待清零(Status=1)】的
     * 滞留台账，按 _id 升序，仅返回 _id &gt; afterId 的记录。
     * 正常流程下往年度记录在当年清零日必然离开 Status=1(置0/2/3)；仍为 1 说明上一年度执行中断，
     * 对应「明细已写、余额未扣」的疑似半成品，供执行任务在清零日告警交人工(只告警，不自动修改状态)。
     *
     * @param mallId          商场ID
     * @param currentClearYear 本次清零年度，只查 ClearYear 小于它的记录
     * @param afterId         游标：上一页最后一条记录的 _id，首页传 0
     * @param limit           每页条数
     * @return 滞留待清零记录列表(按 _id 升序)
     */
    public List<HJPreClearEnergy> pageLingeringPendingRecordsBefore(Long mallId, int currentClearYear, long afterId, int limit) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("ClearYear").lt(currentClearYear)
                .and("Status").is(STATUS_PENDING)
                .and(DBConsts.IS_DEL).is(false)
                .and(DBConsts.ID).gt(afterId);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, DBConsts.ID)).limit(limit);
        return mongoTemplate.find(query, getClassT());
    }

    /**
     * 【并发安全·CAS 条件更新】仅当台账当前【并非已清零(Status != 2)】时，才把 dbRecord(CGLIB 代理)
     * 上累积的变更(changeMap)原子写入；否则不写入，返回 false。
     *
     * <p><b>与 saveEntity 的三点差异(调用方必读)</b>：
     * <ol>
     *   <li><b>不会自动写 UpdateTime</b>(saveEntity 内部会 setUpdateTime)，调用方必须显式
     *       {@code dbRecord.setUpdateTime(LocalDateTime.now())}，否则该字段不会刷新；</li>
     *   <li>不会清空 changeMap(saveEntity 在 finally 中清空)，同一代理对象重复落库会重复写入相同字段；</li>
     *   <li>软删条件用 {@code IsDel == false}(saveEntity 用 {@code IsDel != true})，
     *       缺失 IsDel 字段的历史脏数据不会被命中——与本类各查询方法口径一致，读得到即写得到。</li>
     * </ol>
     *
     * <p>解决的问题：「先读台账判终态 → 回内存改字段 → saveEntity 落库」是两步非原子操作。
     * 并发执行下，另一线程可能恰好在读与写之间完整走完清零(明细+扣减+置2)，此时若仍无条件写入，
     * 会把已真实清零的终态覆盖为失败(3)/无需处理(0)，导致：清零后通知永不发送、人工按失败补偿
     * 引发二次扣减。本方法把终态判断与写入合并为一次数据库条件更新(updateFirst 单文档原子)，
     * 从根上消除该竞态；状态仍为待清零(1)/无需处理(0)/失败(3)/空时正常写入(可更新Remark等)。
     *
     * @param dbRecord CreateEntity() 生成的代理对象，调用前须已完成全部 setter 赋值
     * @return true=记录仍处于非已清零/未删状态并已应用条件更新(含写入值与原值相同的幂等情形)；
     *         false=未命中(记录当前已为已清零终态、已被软删)或 dbRecord 无 id/无变更
     */
    public boolean updateUnlessCleared(HJPreClearEnergy dbRecord) {
        if (dbRecord == null || dbRecord.getId() <= 0 || dbRecord.getChangeMap().size() <= 1) {
            // 无 id、或 changeMap 仅含 id(未调用过任何 setter)，无可写入内容
            return false;
        }
        Update update = new Update();
        dbRecord.getChangeMap().forEach((key, val) -> {
            if (!key.equals("id")) {
                update.set(key, val);
            }
        });
        Criteria criteria = Criteria.where(DBConsts.ID).is(dbRecord.getId())
                .and(DBConsts.IS_DEL).is(false)
                .and("Status").ne(STATUS_CLEARED);
        UpdateResult result = mongoTemplate.updateFirst(new Query(criteria), update, HJPreClearEnergy.class);
        // 用 matchedCount 而非 modifiedCount 判定成败：只要记录仍处于非已清零/未删状态即视为写入成功；
        // 提醒重算等场景可能写入与库中完全相同的值(modifiedCount=0)，若用 modifiedCount 会误判为失败告警。
        return result != null && result.getMatchedCount() > 0;
    }

    /**
     * 【多 Pod 安全】原子抢占一条【待清零(Status=1)且当天(today)尚未推送提醒】的记录：
     * 通过 MongoDB findAndModify 将 LastRemindSentDate 从 (!= today) 原子置为 today，
     * 保证多 Pod 并发时同一条记录只会被一个 Pod 抢到（数据库层强一致互斥，天然幂等）。
     * 抢到的 Pod 拿到的是【占位前】的旧文档(returnNew=false)，含发送消息所需的业务字段，随后才发消息。
     * 清零前可配置多次提醒(如提前7天/3天/1天)，同一天最多命中一个提醒项，故按天幂等：
     * 同一提醒日同一条记录只会被抢占一次，不同提醒日各抢占一次。
     *
     * @param mallId    商场ID
     * @param clearYear 清零年度
     * @param today     当天日期，用于按天幂等占位
     * @return 被本 Pod 抢占的记录(占位前旧文档)；无可抢占记录时返回 null
     */
    public HJPreClearEnergy claimNextRemindRecord(Long mallId, Integer clearYear, java.time.LocalDate today) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("ClearYear").is(clearYear)
                .and("Status").is(STATUS_PENDING)
                .and("LastRemindSentDate").ne(today)
                .and(DBConsts.IS_DEL).is(false);
        Update update = new Update();
        update.set("LastRemindSentDate", today);
        FindAndModifyOptions options = new FindAndModifyOptions();
        // returnNew=false：返回占位前的旧文档，拿到业务字段用于发消息；占位动作已原子完成
        options.returnNew(false);
        options.upsert(false);
        return mongoTemplate.findAndModify(new Query(criteria), update, options, getClassT());
    }

    /**
     * 【多 Pod 安全】原子抢占一条【已清零(Status=2)且清零后通知尚未推送(ClearedNoticeSentTime 为空)】的记录：
     * 通过 MongoDB findAndModify 将 ClearedNoticeSentTime 从 null 原子置为当前时间，
     * 保证多 Pod 并发时同一条记录只会被一个 Pod 抢到（数据库层强一致互斥，天然幂等）。
     * 抢到的 Pod 拿到的是【占位前】的旧文档(returnNew=false)，含发送通知所需的业务字段，随后才发通知。
     *
     * @param mallId    商场ID
     * @param clearYear 清零年度
     * @return 被本 Pod 抢占的记录(占位前旧文档)；无可抢占记录时返回 null
     */
    public HJPreClearEnergy claimNextClearedNoticeRecord(Long mallId, Integer clearYear) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("ClearYear").is(clearYear)
                .and("Status").is(STATUS_CLEARED)
                .and("ClearedNoticeSentTime").is(null)
                .and(DBConsts.IS_DEL).is(false);
        Update update = new Update();
        update.set("ClearedNoticeSentTime", LocalDateTime.now());
        FindAndModifyOptions options = new FindAndModifyOptions();
        // returnNew=false：返回占位前的旧文档，拿到业务字段用于发通知；占位动作已原子完成
        options.returnNew(false);
        options.upsert(false);
        return mongoTemplate.findAndModify(new Query(criteria), update, options, getClassT());
    }

    /**
     * 查询用户最近一条【已清零(Status=2)】的清零记录，按 ClearYear 倒序取最新一条。
     *
     * @param mallId 商场ID
     * @param userId 用户ID
     * @return 最近一条已清零记录；无则返回 null
     */
    public HJPreClearEnergy getLastClearedRecord(Long mallId, Long userId) {
        if (mallId == null || userId == null) {
            return null;
        }
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId)
                .and("Status").is(STATUS_CLEARED)
                .and(DBConsts.IS_DEL).is(false);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "ClearYear"));
        query.limit(1);
        List<HJPreClearEnergy> list = mongoTemplate.find(query, getClassT());
        if (list == null || list.isEmpty()) {
            return null;
        }
        return list.get(0);
    }
}
