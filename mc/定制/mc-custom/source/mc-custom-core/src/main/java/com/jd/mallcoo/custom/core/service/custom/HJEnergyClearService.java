package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.core.client.msg2.MessageCenterClient;
import com.jd.mallcoo.custom.core.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.custom.core.client.msg2.dto.UserAuth;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.energy.HJEnergyDetailRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.energy.HJGreenEnergyConfigRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.energy.HJPreClearEnergyRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.energy.HJUserEnergyRepository;
import com.jd.mallcoo.custom.common.enums.hj.TaskClassificationEnum;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.EnergyClearReminderModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJUserEnergy;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.EnergyClearRuleModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJGreenEnergyConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJGreenEnergyDetail;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJPreClearEnergy;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import com.jd.mallcoo.rpc.rest.entity.BizResult;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.temporal.TemporalAdjusters;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 荟聚绿能清零服务（C端/定时任务共用）
 * 承载：实时待清零值计算、清零前提醒/清零后通知消息发送
 */
@Service
public class HJEnergyClearService extends ServiceBase {

    private static final DateTimeFormatter DT_FMT = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    /** 清零前提醒 消息事件 */
    public static final String EVENT_CLEAR_REMIND = "HuiJuEnergyClearRemindNotice";
    /** 清零后通知 消息事件 */
    public static final String EVENT_CLEARED_NOTICE = "HuiJuEnergyClearedNotice";

    @Autowired
    private MessageCenterClient messageCenterClient;
    @Autowired
    private HJEnergyDetailRepository energyDetailRepository;
    @Autowired
    private HJUserEnergyRepository userEnergyRepository;
    @Autowired
    private HJGreenEnergyConfigRepository energyConfigRepository;

    @Autowired
    private HJPreClearEnergyRepository preClearEnergyRepository;

    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    @Autowired
    private com.jd.mallcoo.custom.core.service.RedisUtils redisUtils;

    /**
     * 查询指定商场的清零规则
     */
    public EnergyClearRuleModel getClearRule(Long mallId) {
        Criteria where = Criteria.where(DBConsts.MAll_ID).is(mallId);
        HJGreenEnergyConfig config = energyConfigRepository.queryOne(where);
        if (config == null) {
            return null;
        }
        return config.getClearRule();
    }

    /**
     * 计算用户实时待清零绿能值
     * 待清零值 = 收入合计(EnergyValue>0，截止 energyEndDate) - 支出合计(EnergyValue<0，截止 consumeEndDate)绝对值
     *
     * <p>语义与批量路径 {@code PreClearEnergyService.calculateUserEnergyStatistics} 完全一致：
     * <ul>
     *   <li>收入：CreateTime ≤ energyEndDate 的全部正向明细（无下界，全量累计）</li>
     *   <li>支出：CreateTime ≤ consumeEndDate 的全部负向明细（无下界，全量累计，
     *       且【包含 CLEAR 清零明细】——CLEAR 负值承担历史结算记号，靠它自动平掉已清部分，
     *       从而不会重复清零，也不会遗漏）</li>
     * </ul>
     * 注意：收入按“获取截止日”(去年底)、支出按“消费执行日”(今年底)截止，二者错开一年是业务刻意
     * 给的宽限期。因收支时间错配，任何截断历史明细的增量下界方案都会多扣/少扣，故采用全量累计。
     *
     * @param energyEndDate 收入统计截止日 yyyy-MM-dd（去年获取截止日）
     * @param consumeEndDate 支出统计截止日 yyyy-MM-dd（清零执行日）
     * @return 待清零值（<=0 表示无需清零，返回0）
     */
    public long calculatePreClearEnergy(Long mallId, Long userId, String energyEndDate, String consumeEndDate) {
        return calculatePreClearStatistics(mallId, userId, energyEndDate, consumeEndDate).getPreClear();
    }

    /**
     * 【增量】计算用户实时待清零绿能值（性能优化：避免每次实时查询都全表累计收支）。
     *
     * <p>原理：清零前提醒计算任务(深夜)已把用户截止台账重算时刻的收支基线落库到 {@link HJPreClearEnergy}：
     * <ul>
     *   <li>收入 {@code totalIncomeEnergy}：截止 energyEndDate(去年获取截止日)已<b>固定不变</b>——收入统计上界在过去，
     *       台账生成后不会再有新增收入计入清零范围，故收入直接取台账基线值，无需重算。</li>
     *   <li>支出 {@code totalExpenseEnergy}：台账重算时刻(record.UpdateTime)之前的支出合计绝对值(含 CLEAR)。
     *       台账生成后用户仍会继续消费，故仅需<b>叠加 (UpdateTime, consumeEndDate] 区间新增支出</b>即可。</li>
     * </ul>
     * 实时待清零 = max(基线收入 - (基线支出 + 增量支出), 0)。
     *
     * <p>无台账记录(userId 在提醒计算时 preClear&le;0，或尚未到首次提醒计算日)时直接返回 0，
     * <b>不回退全表精算</b>：本方法仅供 C 端提示/第三方查询等高频实时接口调用，性能敏感，
     * 台账缺失的场景本就无需展示待清零值。
     *
     * <p>已清零(Status=2)记录本年度清零已执行完毕，当前无待清零绿能，直接返回 0，不再增量叠加。
     *
     * @param clearYear      清零年度，用于查询该用户当前年度台账基线
     * @param energyEndDate  收入统计截止日 yyyy-MM-dd（已不再使用，保留仅为兼容调用方签名）
     * @param consumeEndDate 支出统计截止日 yyyy-MM-dd（清零执行日）
     * @return 待清零值（&le;0 返回 0）
     */
    public long calculatePreClearEnergyByRecord(Long mallId, Long userId, Integer clearYear,
                                                String energyEndDate, String consumeEndDate) {
        HJPreClearEnergy record = preClearEnergyRepository.getByUserAndYear(mallId, userId, clearYear);
        // 无台账基线：直接返回 0，不回退全表精算。
        // 仅供 C 端提示/第三方查询接口调用：这类实时查询高频且性能敏感，台账由提醒计算任务
        // 提前建立；台账不存在只可能是「尚未到首提醒日」或「清零日零点后已切次年、次年台账未生成」，
        // 这两种场景本就无需向用户展示待清零值，故不做全表兜底，避免每次请求触发全表聚合。
        if (record == null || record.getUpdateTime() == null
                || record.getTotalIncomeEnergy() == null || record.getTotalExpenseEnergy() == null) {
            return 0L;
        }
        // 已清零(Status=2)：本年度清零已执行完毕，当前无待清零绿能，直接返回 0，
        // 不再增量叠加，避免清零后用户继续消费导致展示出非零待清零值
        if (record.getStatus() != null && record.getStatus() == HJPreClearEnergyRepository.STATUS_CLEARED) {
            return 0L;
        }
        long baseIncome = record.getTotalIncomeEnergy();
        long baseExpense = record.getTotalExpenseEnergy();
        // 增量支出：台账重算时刻之后、清零执行日零点之前新增的负向明细绝对值
        // 上界口径与 calculatePreClearStatistics 保持一致（当日 00:00:00 含）
        LocalDateTime consumeEndTime = LocalDateTime.parse(consumeEndDate + " 00:00:00", DT_FMT);
        long deltaExpense = sumExpenseBetween(mallId, userId, record.getUpdateTime(), consumeEndTime);
        return Math.max(baseIncome - (baseExpense + deltaExpense), 0L);
    }

    /**
     * 统计用户在 (afterExclusive, toInclusive] 区间内新增支出的绝对值（EnergyValue&lt;0 的负向明细，含 CLEAR）。
     * 用于实时查询在台账基线上做增量叠加，避免全表扫描历史明细。
     *
     * @param afterExclusive 起始时刻(不含)——通常为台账重算时刻 UpdateTime
     * @param toInclusive    截止时刻(含)——通常为清零执行日 00:00:00
     * @return 区间内支出合计的绝对值
     */
    public long sumExpenseBetween(Long mallId, Long userId, LocalDateTime afterExclusive, LocalDateTime toInclusive) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId)
                .and("EnergyValue").lt(0)
                .and(DBConsts.CREATE_TIME).gt(afterExclusive).lte(toInclusive)
                .and(DBConsts.IS_DEL).is(false);
        List<HJGreenEnergyDetail> details = energyDetailRepository.query(new Query(criteria));
        // mapToLong 而非 mapToInt：明细 EnergyValue 虽为 int，但区间合计可能超 int 上限，
        // mapToInt().sum() 是 int 运算会溢出(赋给 long 前已截断)；mapToLong 逐条宽化为 long 再累加，与主路径 sumEnergyValue 的 long 口径一致
        long sum = details.stream().mapToLong(HJGreenEnergyDetail::getEnergyValue).sum();
        return Math.abs(sum);
    }

    /**
     * 计算用户待清零绿能的收支统计明细。
     * 语义同 {@link #calculatePreClearEnergy}，额外返回收入/支出合计，供写入清零记录使用。
     * <p>
     * 收支合计均由 MongoDB 库端聚合($match + $group + $sum)得出，仅返回两个数字：
     * 本方法在全商场逐用户循环中被高频调用，若拉取全部明细回 JVM 求和，成本会随「用户数 × 人均明细数」放大。
     * 库端聚合的索引扫描量与拉取明细一致，但省去了 BSON 序列化与网络传输，对数据库为净减负。
     * 依赖索引 {MallID, UserId, EnergyValue, CreateTime, IsDel}，详见
     * {@link com.jd.mallcoo.custom.core.repository.mongo.hj.energy.HJEnergyDetailRepository#sumEnergyValue}。
     *
     * @return 收支统计（totalIncome 收入合计、totalExpense 支出合计绝对值、preClear 待清零值 max(0)）
     */
    public PreClearStatistics calculatePreClearStatistics(Long mallId, Long userId, String energyEndDate, String consumeEndDate) {
        // 截止时刻统一取当日 00:00:00（含）：清零执行任务在清零日零点触发，
        // 统计上界与任务触发时刻对齐，即「截止日当日零点之前产生的明细」才计入本次清零，
        // 截止日当天零点之后的收入/支出均归入下一清零周期。
        LocalDateTime energyEndTime = LocalDateTime.parse(energyEndDate + " 00:00:00", DT_FMT);
        LocalDateTime consumeEndTime = LocalDateTime.parse(consumeEndDate + " 00:00:00", DT_FMT);

        // 收入：CreateTime ≤ energyEndTime 的全部正向明细
        // 库端聚合求和（$match + $group + $sum），只返回一个数字，不再把全部明细拉回 JVM，
        // 避免用户量×明细量放大导致的网络传输与 GC 压力；过滤条件与口径保持不变。
        long totalIncome = energyDetailRepository.sumEnergyValue(mallId, userId, energyEndTime, true);

        // 支出：CreateTime ≤ consumeEndTime 的全部负向明细（含 CLEAR，靠 CLEAR 负值平掉历史已清部分）
        long totalExpense = energyDetailRepository.sumEnergyValue(mallId, userId, consumeEndTime, false);

        long absExpense = Math.abs(totalExpense);
        long preClear = Math.max(totalIncome - absExpense, 0L);
        return new PreClearStatistics(totalIncome, absExpense, preClear);
    }

    /**
     * 待清零收支统计明细
     */
    public static class PreClearStatistics {
        private final long totalIncome;
        private final long totalExpense;
        private final long preClear;

        public PreClearStatistics(long totalIncome, long totalExpense, long preClear) {
            this.totalIncome = totalIncome;
            this.totalExpense = totalExpense;
            this.preClear = preClear;
        }

        public long getTotalIncome() {
return totalIncome;
        }

        public long getTotalExpense() {
            return totalExpense;
        }

        public long getPreClear() {
            return preClear;
        }
    }

    /**
     * 根据清零规则，推算指定年份的收入截止日（去年获取截止日）与支出截止日（清零执行日）
     * 返回 [energyEndDate, consumeEndDate]
     * <p>
     * 两个日期都必须经 {@link #safeDateOf} 兜底后再格式化，不能用 {@code String.format} 直拼：
     * 历史脏配置（如 2 月 29 日）在平年会拼出 {@code 2025-02-29} 这类不存在的日期字符串，
     * 后续 {@code LocalDateTime.parse} 解析时行为不可控（严格模式直接抛异常，中断整个清零任务）。
     *
     * @param clearYear 清零执行发生的年份
     */
    public String[] resolveClearDates(EnergyClearRuleModel rule, int clearYear) {
        // 清零执行日：clearYear年 clearMonth/clearDay
        LocalDate consumeEnd = safeDateOf(clearYear, rule.getClearMonth(), rule.getClearDay());
        // 绿能获取截止年：按 energyYearType 相对清零执行年偏移（0=当年，1=去年，2=前年）；
        // 为空兜底为去年(1)，与历史「清除去年之前绿能」口径一致
        int energyYearOffset = resolveEnergyYearOffset(rule.getEnergyYearType());
        LocalDate energyEnd = safeDateOf(clearYear - energyYearOffset, rule.getEnergyEndMonth(), rule.getEnergyEndDay());
        // LocalDate.toString() 即 ISO 的 yyyy-MM-dd，与库中存量格式一致
        return new String[]{energyEnd.toString(), consumeEnd.toString()};
    }

    /**
     * 将 energyYearType（0=当年，1=去年，2=前年）转换为相对清零执行年的年份偏移量。
     * 空值或非法值兜底为 1（去年），保证旧配置与历史口径一致。
     */
    private int resolveEnergyYearOffset(Integer energyYearType) {
        if (energyYearType == null) {
            return 1;
        }
        switch (energyYearType) {
            case 0:
                return 0;
            case 2:
                return 2;
            case 1:
            default:
                return 1;
        }
    }

    /**
     * 发送清零前提醒消息
     */
    public void sendClearRemindMessage(Long mallId, Long userId, String mobile, long preClearEnergy, String clearDate) {
        try {
            SendMessageRequest sendRequest = new SendMessageRequest();
            sendRequest.Module = "custombusiness";
            sendRequest.Event = EVENT_CLEAR_REMIND;
            sendRequest.MallId = mallId;

            Map<String, String> parameters = new HashMap<>();
            parameters.put("PreClearEnergy", String.valueOf(preClearEnergy));
            parameters.put("ClearDate", clearDate);
            sendRequest.Parameters = parameters;

            UserAuth userAuth = new UserAuth();
            userAuth.UserId = userId;
            userAuth.Mobile = mobile;
            userAuth.UserType = 1;
            sendRequest.UserAuth = userAuth;

            messageCenterClient.sendMessage(sendRequest);
        } catch (Exception ex) {
            // 消息发送失败不影响主流程
            logger.warn("发送清零提醒消息失败 mallId={}, userId={}, clearDate={}", mallId, userId, clearDate, ex);
        }
    }

    /**
     * 发送清零后通知消息
     */
    public void sendClearedNoticeMessage(Long mallId, Long userId, String mobile, long clearedEnergy, String clearDate) {
        try {
            SendMessageRequest sendRequest = new SendMessageRequest();
            sendRequest.Module = "custombusiness";
            sendRequest.Event = EVENT_CLEARED_NOTICE;
            sendRequest.MallId = mallId;

            Map<String, String> parameters = new HashMap<>();
            parameters.put("ClearedEnergy", String.valueOf(clearedEnergy));
            parameters.put("ClearDate", clearDate);
            sendRequest.Parameters = parameters;

            UserAuth userAuth = new UserAuth();
            userAuth.UserId = userId;
            userAuth.Mobile = mobile;
            userAuth.UserType = 1;
            sendRequest.UserAuth = userAuth;

            messageCenterClient.sendMessage(sendRequest);
        } catch (Exception ex) {
            // 消息发送失败不影响主流程
            logger.warn("发送清零通知消息失败 mallId={}, userId={}, clearDate={}", mallId, userId, clearDate, ex);
        }
    }

    //region 定时任务

    private static final int PAGE_SIZE = 500;

    /**
     * 【往年度滞留告警】单次检测逐条 error 的条数上限。
     * 防御极端场景：某商场往年度大批台账滞留(如整年清零中断)时，逐条 error 会同步刷爆日志盘、
     * 并打爆监控告警/采集链路(error 洪峰淹没真正告警 → 全局排查失明)。
     * 达到上限后停止逐条打印，仅在末尾补一条汇总 error 提示剩余条数与排查入口。
     */
    private static final int LINGERING_ALERT_LOG_LIMIT = 1000;

    /**
     * 推送任务单次(每秒触发一次)最多处理的记录数。
     * 每秒任务采用「限速消费」：单次只消费一小批就返回，靠每秒触发逐批推进，
     * 避免单次执行时间超过调度间隔(1秒)造成任务重入堆积、消息网关被打爆。
     */
    private static final int PUSH_BATCH_PER_TICK = 1000;

    /** 提醒推送任务分布式防重入锁 key：跨 Pod 生效，同一时刻仅一个 Pod 执行扫描，避免多 Pod 空转。 */
    private static final String REMIND_PUSH_LOCK_KEY = "HJEnergyClear:RemindPush:Lock";

    /** 清零后通知推送任务分布式防重入锁 key。 */
    private static final String CLEARED_NOTICE_PUSH_LOCK_KEY = "HJEnergyClear:ClearedNoticePush:Lock";

    /** 推送任务锁 TTL(毫秒)：略大于单次执行上限，宕机后自动释放，避免死锁。 */
    private static final long PUSH_LOCK_TTL_MS = 60_000L;

    /**
     * 推算清零执行年份：当年清零日<b>已过</b>（严格晚于）才取次年。
     * <p>
     * 注意此处必须用 {@code isAfter} 而非 {@code !isBefore}：清零执行任务
     * （{@code runClearExecuteCalcTask}）在清零日当天固定使用 {@code today.getYear()} 作为 clearYear，
     * 本方法必须与其同源；若提醒侧在清零日当天就把 clearYear 推到次年，两侧口径会错位一年，
     * 导致清零日当天提醒侧读写的是次年台账、而执行侧处理本年台账（台账更新落到另一年度的文档上、
     * {@code GetClearTip} 也会返回次年清零日）。清零日当天仍归属本年度清零周期。
     * <p>
     * 注：清零当天提醒（{@code advanceDays<1}）已在 {@code runClearRemindCalcTask} 的提前天数校验中
     * 被直接过滤，不属于本方法需要支撑的场景，勿再以其作为口径依据。
     */
    private int resolveClearYear(EnergyClearRuleModel rule, LocalDate today) {
        int clearYear = today.getYear();
        LocalDate clearDayThisYear = clearDateOf(clearYear, rule);
        if (today.isAfter(clearDayThisYear)) {
            clearYear += 1;
        }
        return clearYear;
    }

    /**
     * 取指定年份的清零日。
     * <p>
     * 对历史脏配置（如 2 月 29 日落在平年）做退化兜底：取该月最后一天，避免
    * {@code LocalDate.of} 抛 {@code DateTimeException} 直接中断整个定时任务/接口。
     */
    private LocalDate clearDateOf(int year, EnergyClearRuleModel rule) {
        return safeDateOf(year, rule.getClearMonth(), rule.getClearDay());
    }

    /**
     * 按「年 + 月 + 日」构造日期，对非法组合做统一退化兜底。
     * <p>
     * 清零规则中的月日是后台配置的裸数值，历史脏数据可能出现 2-29 落在平年、
     * 4-31 这类不存在的组合。此处统一退化为该月最后一天，保证清零日与绿能获取截止日
     * 走同一套兜底口径，避免一侧兜底、另一侧抛异常或拼出非法日期字符串。
     */
    private LocalDate safeDateOf(int year, Integer month, Integer day) {
        try {
            return LocalDate.of(year, month, day);
        } catch (Exception ex) {
            return LocalDate.of(year, month, 1).with(TemporalAdjusters.lastDayOfMonth());
        }
    }

    /**
     * 查询所有开启了清零规则的商场配置
     */
    private List<HJGreenEnergyConfig> getEnabledClearConfigs() {
        Query query = new Query(Criteria.where("ClearRule.Enabled").is(true));
        return energyConfigRepository.query(query);
    }

    /**
     * 分页遍历指定商场下的用户绿能账户
     */
    private List<HJUserEnergy> pageUsers(Long mallId, long skip, int limit) {
        Query query = new Query(Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).is(false));
        query.skip(skip).limit(limit);
        return userEnergyRepository.query(query);
    }

    /**
     * 【_id 游标分页】按 _id 升序查询商场下用户能量记录，仅返回 _id &gt; afterId 的记录，
     * 遍历期间数据增删不漂移不漏项。首页 afterId 传 0。
     */
    private List<HJUserEnergy> pageUsersAfterId(Long mallId, long afterId, int limit) {
        Query query = new Query(Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).is(false)
                .and("_id").gt(afterId));
        query.with(Sort.by(Sort.Direction.ASC, "_id")).limit(limit);
        return userEnergyRepository.query(query);
    }

    /**
     * 清零前提醒【计算】定时任务：建议深夜(如 00:00)触发，将耗时计算与消息推送解耦。
     * 对每个开启清零的商场，若当天匹配某条提醒规则(清零执行日-提前天数)，
     * 则分页计算待清零值>0的用户并落台账(Status=1)，<b>仅计算落库、不发送消息</b>；
     * 消息由 {@link #runClearRemindPushTask()} 在提醒时间点批量推送。
     */
    public BizResult<Boolean> runClearRemindCalcTask() {
        LocalDate today = LocalDate.now();
        List<HJGreenEnergyConfig> configs = getEnabledClearConfigs();
        if (configs == null || configs.isEmpty()) {
            return BizResultUtil.success(true);
        }
        for (HJGreenEnergyConfig config : configs) {
            EnergyClearRuleModel rule = config.getClearRule();
            if (rule == null || rule.getEnabled() == null || !rule.getEnabled()) {
                continue;
            }
            if (rule.getClearMonth() == null || rule.getClearDay() == null
                    || rule.getEnergyEndMonth() == null || rule.getEnergyEndDay() == null) {
                continue;
            }
            // 清零前提醒消息总开关：显式关闭则跳过提醒
            if (rule.getRemindEnabled() != null && !rule.getRemindEnabled()) {
                continue;
            }
            List<EnergyClearReminderModel> reminders = rule.getClearReminders();
            if (reminders == null || reminders.isEmpty()) {
                continue;
            }
            Long mallId = config.getMallid();
            int clearYear = resolveClearYear(rule, today);
            LocalDate clearDay = clearDateOf(clearYear, rule);

            // 判断当天是否匹配任一提醒(清零日 - 提前天数)，并记录命中的提前天数与最大提前天数
            Integer matchedAdvanceDays = null;
            Integer maxAdvanceDays = null;
            for (EnergyClearReminderModel reminder : reminders) {
                // 提前天数有效范围 1~364（历史脏配置直接跳过）：
                // <1 即清零当天提醒，与执行任务同日冲突；>364 时提醒日回落到上一年清零周期，永远命中不到。
                if (reminder.getAdvanceDays() == null
                        || reminder.getAdvanceDays() < 1 || reminder.getAdvanceDays() > 364) {
                    continue;
                }
                if (maxAdvanceDays == null || reminder.getAdvanceDays() > maxAdvanceDays) {
                    maxAdvanceDays = reminder.getAdvanceDays();
                }
                if (clearDay.minusDays(reminder.getAdvanceDays()).isEqual(today)) {
                    matchedAdvanceDays = reminder.getAdvanceDays();
                }
            }
            if (matchedAdvanceDays == null) {
                continue;
            }

            String[] dates = resolveClearDates(rule, clearYear);
            String energyEndDate = dates[0];
            String consumeEndDate = dates[1];

            // 首次提醒(命中的正是最大提前天数)：全表遍历用户建台账；
            // 后续提醒：只遍历台账中待清零(Status=1)记录重算，减少扫描的用户数
            boolean isFirstRemind = matchedAdvanceDays.equals(maxAdvanceDays);
            if (isFirstRemind) {
                remindByAllUsers(mallId, clearYear, energyEndDate, consumeEndDate);
            } else {
                remindByPendingRecords(mallId, clearYear, energyEndDate, consumeEndDate);
            }
        }
        return BizResultUtil.success(true);
    }

    /**
     * 首次提醒【计算】：全表分页遍历用户，preClear>0 写台账(Status=1，LastRemindSentDate 留空待推送)；
     * 否则若已有台账记录则置无需处理(Status=0)。<b>仅落库不发消息</b>。
     */
    private void remindByAllUsers(Long mallId, int clearYear, String energyEndDate, String consumeEndDate) {
        long afterId = 0;
        while (true) {
            List<HJUserEnergy> users = pageUsersAfterId(mallId, afterId, PAGE_SIZE);
            if (users == null || users.isEmpty()) {
                break;
            }
            for (HJUserEnergy user : users) {
                // 单用户失败不影响其他用户；upsert 幂等，重跑会覆盖为相同值，故此处仅记录日志跳过即可。
                try {
                    PreClearStatistics stat = calculatePreClearStatistics(mallId, user.getUserId(), energyEndDate, consumeEndDate);
                    if (stat.getPreClear() > 0) {
                        upsertPreClearRecord(mallId, user, clearYear, energyEndDate, consumeEndDate, stat);
                    } else {
                        markRecordNoNeedIfExists(mallId, user.getUserId(), clearYear, consumeEndDate, stat);
                    }
                } catch (Exception ex) {
                    logger.warn("首次提醒计算单用户失败 mallId={}, userId={}, clearYear={}, energyEndDate={}, consumeEndDate={}",
                            mallId, user.getUserId(), clearYear, energyEndDate, consumeEndDate, ex);
                }
            }
            afterId = users.get(users.size() - 1).getId();
            if (users.size() < PAGE_SIZE) {
                break;
            }
        }
    }

    /**
     * 后续提醒【计算】：只遍历台账中待清零(Status=1)记录并重算，避免全表扫描用户。
     * 重算后 preClear>0 则刷新台账(保持 Status=1)；已消费光(preClear<=0)则置无需处理(Status=0)。<b>仅落库不发消息</b>。
     */
    private void remindByPendingRecords(Long mallId, int clearYear, String energyEndDate, String consumeEndDate) {
        long afterId = 0;
        while (true) {
            List<HJPreClearEnergy> records = preClearEnergyRepository.pagePendingRecordsAfterId(mallId, clearYear, afterId, PAGE_SIZE);
            if (records == null || records.isEmpty()) {
                break;
            }
            for (HJPreClearEnergy record : records) {
                Long userId = record.getUserId();
                // 单条记录失败不影响其他记录；重算幂等，本轮跳过的记录下轮触发会再次重算，故仅记日志。
                try {
                    PreClearStatistics stat = calculatePreClearStatistics(mallId, userId, energyEndDate, consumeEndDate);
                    // 写入必须走 CreateEntity() 代理：record 来自 DB 查询，是普通实例，
                    // 其 setter 不会被 CGLIB 拦截填充 changeMap，saveEntity 将静默不更新
                    HJPreClearEnergy dbRecord = record.CreateEntity();
                    dbRecord.setTotalIncomeEnergy(stat.getTotalIncome());
                    dbRecord.setTotalExpenseEnergy(stat.getTotalExpense());
                    dbRecord.setPreClearEnergyValue(stat.getPreClear());
                    dbRecord.setConsumeEndDate(consumeEndDate);
                    // preClear<=0 表示已消费光，置无需处理(Status=0)；否则保持待清零(Status=1)
                    dbRecord.setStatus(stat.getPreClear() > 0
                            ? HJPreClearEnergyRepository.STATUS_PENDING
                            : HJPreClearEnergyRepository.STATUS_NO_NEED);
                    dbRecord.setUpdateTime(LocalDateTime.now());
                    // 更新已有台账走 CAS(Status != 2 才写)：记录来自 Status=1 分页查询，此处一律为更新(id>0)，
                    // 用条件更新替代无条件写，防止极端并发下把已清零终态回退为待清零
                    updateRecordUnlessClearedOrAlert(dbRecord, mallId, userId, "后续提醒重算");
                } catch (Exception ex) {
                    logger.warn("后续提醒重算单记录失败 mallId={}, userId={}, clearYear={}, energyEndDate={}, consumeEndDate={}",
                            mallId, userId, clearYear, energyEndDate, consumeEndDate, ex);
                }
            }
            afterId = records.get(records.size() - 1).getId();
            if (records.size() < PAGE_SIZE) {
                break;
            }
        }
    }

    /**
     * 清零前提醒【推送】定时任务：建议在配置的提醒时间点触发，与深夜计算任务解耦。
     * 该任务由每秒触发一次的调度器驱动，采用「限速消费 + Redis 分布式防重入 + DB 原子占位」三重保护：
     * ① Redis 分布式锁防重入——上一批未跑完则本次直接跳过，【跨 Pod】互斥，消除多 Pod 空转扫描；
     * ② 限速消费——单次只处理一小批(PUSH_BATCH_PER_TICK)就返回，靠每秒触发逐批推进，避免打爆消息网关；
     * ③ DB 原子占位——逐条 findAndModify 抢占(LastRemindSentDate 从 !=today 原子置为 today)，
     *    保证同一条记录只会被一个 Pod 抢到，从根本上杜绝重复推送(即使锁 TTL 到期被其他 Pod 抢占并发，此层仍兜底)。
     * 对每个开启清零且当天命中某提醒项、且已到达该提醒项 remindTime 的商场，
     * 逐条原子抢占台账中待清零(Status=1)且当天尚未推送(LastRemindSentDate != today)的记录发送提醒消息，
     * 占位即实现按天幂等（支持多次提醒：不同提醒日各推一次，同一天重复触发不重发）。
     */
    public BizResult<Boolean> runClearRemindPushTask() {
        // 分布式防重入：跨 Pod 抢锁，未抢到(上一批未跑完或其他 Pod 正在跑)则本秒直接跳过
        if (!Boolean.TRUE.equals(redisUtils.getLock(REMIND_PUSH_LOCK_KEY, "1", PUSH_LOCK_TTL_MS))) {
            return BizResultUtil.success(true);
        }
        try {
            LocalDateTime now = LocalDateTime.now();
            LocalDate today = now.toLocalDate();
            List<HJGreenEnergyConfig> configs = getEnabledClearConfigs();
            if (configs == null || configs.isEmpty()) {
                return BizResultUtil.success(true);
            }
            // 单次(每秒)处理的记录预算，跨商场共享，用尽即返回，靠下一秒继续推进
            int budget = PUSH_BATCH_PER_TICK;
            for (HJGreenEnergyConfig config : configs) {
                if (budget <= 0) {
                    break;
                }
                EnergyClearRuleModel rule = config.getClearRule();
                if (rule == null || rule.getEnabled() == null || !rule.getEnabled()) {
                    continue;
                }
                if (rule.getClearMonth() == null || rule.getClearDay() == null) {
                    continue;
                }
                if (rule.getRemindEnabled() != null && !rule.getRemindEnabled()) {
                    continue;
                }
                List<EnergyClearReminderModel> reminders = rule.getClearReminders();
                if (reminders == null || reminders.isEmpty()) {
                    continue;
                }
                Long mallId = config.getMallid();
                int clearYear = resolveClearYear(rule, today);
                LocalDate clearDay = clearDateOf(clearYear, rule);

                // 当天命中某提醒项(清零日-提前天数)，且当前时间已到达该提醒项的 remindTime，才推送
                boolean shouldPush = false;
                for (EnergyClearReminderModel reminder : reminders) {
                    // 提前天数有效范围 1~364，与提醒计算任务口径保持一致
                    if (reminder.getAdvanceDays() == null
                            || reminder.getAdvanceDays() < 1 || reminder.getAdvanceDays() > 364) {
                        continue;
                    }
                    if (!clearDay.minusDays(reminder.getAdvanceDays()).isEqual(today)) {
                        continue;
                    }
                    if (isTimeReached(now, reminder.getRemindTime())) {
                        shouldPush = true;
                        break;
                    }
                }
                if (!shouldPush) {
                    continue;
                }
                budget -= pushRemindMessages(mallId, clearYear, today, budget);
            }
            return BizResultUtil.success(true);
        } finally {
            redisUtils.releaseLock(REMIND_PUSH_LOCK_KEY);
        }
    }

    /**
     * 【多 Pod 安全】逐条原子抢占台账中待清零(Status=1)且当天尚未推送提醒(LastRemindSentDate != today)的记录，
     * 抢到一条(原子占位 LastRemindSentDate=today)才发一条提醒消息，直到抢不到或 budget 用尽(限速消费)。
     * 原子占位保证多 Pod 并发时同一条记录只会被一个 Pod 抢到，从根本上杜绝多 Pod 重复推送；
     * 剩余记录靠下一秒调度继续消费(已占位记录被查询自动排除)。
     * 支持清零前多次提醒：不同提醒日各推一次(按天幂等)，同一天重复触发不重发。
     *
     * @return 本次实际处理(推送)的记录条数
     */
    private int pushRemindMessages(Long mallId, int clearYear, LocalDate today, int budget) {
        if (budget <= 0) {
            return 0;
        }
        int sent = 0;
        while (sent < budget) {
            // 原子抢占一条：抢到即已占位(LastRemindSentDate=today)，多 Pod 下同一条只会被一个 Pod 抢到
            HJPreClearEnergy record = preClearEnergyRepository.claimNextRemindRecord(mallId, clearYear, today);
            if (record == null) {
                break;
            }
            Long preClear = record.getPreClearEnergyValue();
            sendClearRemindMessage(mallId, record.getUserId(), record.getMobile(),
                    preClear == null ? 0L : preClear, record.getConsumeEndDate());
            sent++;
        }
        return sent;
    }

    /**
     * 判断当前时间是否已到达配置的时间点(HH:mm:ss)。时间点为空则视为已到达(不限制)。
     */
    private boolean isTimeReached(LocalDateTime now, String timePoint) {
        if (timePoint == null || timePoint.trim().isEmpty()) {
            // 未配置提醒时间点：拦截，避免无时间约束下立即全量推送
            logger.warn("提醒时间点未配置，本次不推送 timePoint={}", timePoint);
            return false;
        }
        try {
            java.time.LocalTime target = java.time.LocalTime.parse(timePoint.trim());
            return !now.toLocalTime().isBefore(target);
        } catch (Exception ex) {
            // 时间点格式异常：拦截，避免配错格式即立即全量推送(漏推可靠下一次调度重试)
            logger.warn("提醒时间点格式异常，本次不推送 timePoint={}", timePoint, ex);
            return false;
        }
    }

    /**
     * 清零【执行/计算】定时任务：建议深夜(如 00:00)触发，将耗时的扣减/写明细与通知推送解耦。
     * 对每个开启清零的商场，若当天=清零执行日，则分页遍历提醒阶段落库的待清零(Status=1)记录，
     * 计算待清零值>0的用户：扣减可用余额、写清零明细(负值)、更新为已清零(Status=2)，
     * <b>仅执行清零、不发送通知</b>；通知由 {@link #runClearedNoticePushTask()} 在通知时间点批量推送。
     */
    public BizResult<Boolean> runClearExecuteCalcTask() {
        LocalDate today = LocalDate.now();
        List<HJGreenEnergyConfig> configs = getEnabledClearConfigs();
        if (configs == null || configs.isEmpty()) {
            return BizResultUtil.success(true);
        }
        for (HJGreenEnergyConfig config : configs) {
            EnergyClearRuleModel rule = config.getClearRule();
            if (rule == null || rule.getEnabled() == null || !rule.getEnabled()) {
                continue;
            }
            if (rule.getClearMonth() == null || rule.getClearDay() == null
                    || rule.getEnergyEndMonth() == null || rule.getEnergyEndDay() == null) {
                continue;
            }
            Long mallId = config.getMallid();
            // 当天必须等于清零执行日（用 clearDateOf 统一兜底，避免 2-29 落平年时整年不执行）
            if (!today.isEqual(clearDateOf(today.getYear(), rule))) {
                continue;
            }
            // 清零日当天 resolveClearYear 返回的正是 today.getYear()，与提醒侧口径同源
            int clearYear = today.getYear();
            String[] dates = resolveClearDates(rule, clearYear);
            String energyEndDate = dates[0];
            String consumeEndDate = dates[1];
            // TaskNo 取「绿能获取截止年份」(即 energyEndDate 的年份，由 energyYearType 决定的清零执行年偏移得出)，
            // 语义为「本批清零的是哪一年度获取的绿能」，而非清零执行发生在哪一年。
            // 例：清零日 2027-01-30、绿能获取截止 2026-01-01 → TaskNo=C2026。
            // energyEndDate 由 resolveClearDates 以 %04d 格式化生成，前 4 位必为年份。
            String taskNo = "C" + energyEndDate.substring(0, 4);

            long afterId = 0;
            while (true) {
                // 仅处理提醒阶段落库的待清零(Status=1)记录，而非全量遍历用户
                // 用 _id 游标而非 skip：执行清零会把记录 Status 从 1 改为 2/3，
                // skip 深分页会因待清零集合收缩而漏处理，游标只向前推进不漏不重。
                List<HJPreClearEnergy> records = preClearEnergyRepository.pagePendingRecordsAfterId(mallId, clearYear, afterId, PAGE_SIZE);
                if (records == null || records.isEmpty()) {
                    break;
                }
                for (HJPreClearEnergy record : records) {
                    try {
                        executeUserClear(mallId, record, energyEndDate, consumeEndDate, clearYear, taskNo);
                    } catch (Exception ex) {
                        // 单用户失败不影响其他用户，台账保持待清零(Status=1)。
                        // 注意：本任务仅在清零日当天放行，故当年【不会再自动重试】，须人工补触发；
                        // 若一直未处理，次年清零日会被 detectLingeringPendingRecords 作为往年度滞留告警(只告警不修复)。
                        logger.error("执行清零单用户失败(台账仍为Status=1，当年不会自动重试，需人工补触发) mallId={}, userId={}, clearYear={}, taskNo={}",
                                mallId, record.getUserId(), clearYear, taskNo, ex);
                    }
                }
                afterId = records.get(records.size() - 1).getId();
                if (records.size() < PAGE_SIZE) {
                    break;
                }
            }

            // 滞留检测：往年度仍为待清零(Status=1)的台账是上一年度执行中断留下的疑似半成品
            // (明细已写、余额未扣)，不会被本次游标遍历命中(只查当前 clearYear)，也不会被下一年度
            // 重算修复(残留 CLEAR 明细会被计入支出导致 preClear=0 静默置0 漏清)，必须主动暴露告警。
            // 观测代码必须与资金主流程隔离：滞留检测内部为 Mongo 游标分页查询(慢查询被 kill/超时均会抛)，
            // 若异常向上抛出会跳出商场 for 循环，导致后续所有商场当天不执行清零(一年一次，漏执行须人工补触发)。
            try {
                detectLingeringPendingRecords(mallId, clearYear);
            } catch (Exception ex) {
                logger.warn("绿能清零往年度滞留检测异常(仅观测告警，不影响本商场及后续商场清零) mallId={}, clearYear={}",
                        mallId, clearYear, ex);
            }
        }
        return BizResultUtil.success(true);
    }

    /**
     * 【往年度滞留检测】在当前清零日检查往年度(ClearYear &lt; 当前 clearYear)仍处于待清零(Status=1)的台账并逐条告警。
     * 此类记录说明上一年度执行中断在半成品状态：CLEAR 明细已写、余额未扣、台账未落终态。
     * 它们不会被本次游标遍历命中(只查当前年度)，也不会被下一年度重算修复(残留 CLEAR 明细被
     * calculatePreClearStatistics 计入支出导致 preClear=0 而静默置0)，故必须在清零日主动暴露交人工。
     * 检测只读告警、不改状态，避免与可能的迟到执行并发冲突。
     * 逐条 error 设 {@link #LINGERING_ALERT_LOG_LIMIT} 上限：达到上限后不再逐条打印，
     * 末尾补一条汇总 error(含总条数与库查询入口)，防极端积压刷爆日志盘/打爆告警链路。
     */
    private void detectLingeringPendingRecords(Long mallId, int clearYear) {
        long afterId = 0;
        long total = 0;
        while (true) {
            List<HJPreClearEnergy> lingering = preClearEnergyRepository
                    .pageLingeringPendingRecordsBefore(mallId, clearYear, afterId, PAGE_SIZE);
            if (lingering == null || lingering.isEmpty()) {
                break;
            }
            for (HJPreClearEnergy r : lingering) {
                total++;
                // 仅前 LINGERING_ALERT_LOG_LIMIT 条逐条告警，超出只累计计数(见末尾汇总)
                // 用 warn 不用 error：这是清零日主动扫描出的【往年度历史遗留】数据不一致(非本次执行的实时故障)，
                // 属检测类观测告警且逐条(上限内)量可能较大；与末尾汇总(806)同级，避免逐条 error 刷屏淹没真正的实时故障告警。
                if (total <= LINGERING_ALERT_LOG_LIMIT) {
                    logger.warn("绿能清零往年度滞留告警(往年度台账仍为待清零Status=1，疑似上一年度执行中断的半成品，"
                                    + "请核对明细与余额后人工处理) mallId={}, userId={}, clearYear={}",
                            mallId, r.getUserId(), r.getClearYear());
                }
            }
            afterId = lingering.get(lingering.size() - 1).getId();
            if (lingering.size() < PAGE_SIZE) {
                break;
            }
        }
        // 超上限时补一条汇总，提示实际总量与库查询入口(逐条已被截断，避免全局排查失明)
        if (total > LINGERING_ALERT_LOG_LIMIT) {
            logger.warn("绿能清零往年度滞留告警汇总：滞留台账过多已截断逐条打印 mallId={}, clearYear={}, "
                            + "total={}, 已逐条打印前{}条，剩余{}条未打印；"
                            + "全量排查请查库 db.HJPreClearEnergy.find(MallID={},ClearYear&lt;{},Status=1,IsDel=false)",
                    mallId, clearYear, total, LINGERING_ALERT_LOG_LIMIT,
                    total - LINGERING_ALERT_LOG_LIMIT, mallId, clearYear);
        }
    }

    /**
     * 提醒阶段：写入/更新用户待清零记录(Status=1)。
     * 单线程下幂等：同一 MallID+UserID+ClearYear 只保留一条，多次提醒(不同提前天数)时更新其收支与待清零值。
     *
     * <p><b>并发边界(已知约束，非本方法能保证)</b>：此处是「先查 exist、再按 exist==null 分流 insert/update」的
     * 两步非原子操作，而台账集合<b>当前没有 (MallID,UserID,ClearYear) 唯一索引</b>，提醒计算任务也<b>没有加分布式锁</b>。
     * 多 Pod 同时触发时两侧都可能读到 exist==null 而各插一条，产生重复台账（后续执行会按两条分别清零，
     * 但 CLEAR 明细有 TaskNo 唯一索引兜底，不会二次扣款，会落一条疑似半成品告警）。
     * 依赖「提醒计算任务由调度单点触发」规避；若要根治须补台账唯一索引或给任务加锁。
     */
    private void upsertPreClearRecord(Long mallId, HJUserEnergy user, int clearYear,
                                      String energyEndDate, String consumeEndDate, PreClearStatistics stat) {
        HJPreClearEnergy exist = preClearEnergyRepository.getByUserAndYear(mallId, user.getUserId(), clearYear);
        // dbRecord 一律为 CGLIB 代理对象(新建/CreateEntity 副本)，只用于写；状态判定一律读 exist(内存最新)
        HJPreClearEnergy dbRecord;
        if (exist == null) {
            dbRecord = HJPreClearEnergy.CreateEntity(HJPreClearEnergy.class);
            dbRecord.setMallid(mallId);
            dbRecord.setUserId(user.getUserId());
            dbRecord.setClearYear(clearYear);
            dbRecord.setCreateTime(LocalDateTime.now());
        } else if (exist.getStatus() != null
                && (exist.getStatus() == HJPreClearEnergyRepository.STATUS_CLEARED
                || exist.getStatus() == HJPreClearEnergyRepository.STATUS_FAILED)) {
            // 终态保护：已清零(2)/清零失败(3)的台账绝不能回退成待清零(1)，否则执行任务重跑会对同一用户
            // 再次走清零流程(虽有明细幂等兜底，但会污染状态与通知)。此处提前拦截 2 与 3(下方更新走 CAS
            // 仅拦截 2，故 3 的保护依赖此分支)。
            // 注：提醒任务侧已在提前天数校验中过滤 advanceDays<1(见 runClearRemindCalcTask)，
            // 提醒日与清零执行日必不同日，正常不会命中该并发场景；此保护为纵深防御。
            return;
        } else {
            // 存量记录更新：必须用代理副本承载变更，直接对 exist(普通实例) setter 会导致 saveEntity 静默不更新
            dbRecord = exist.CreateEntity();
        }
        dbRecord.setMobile(user.getMobile());
        dbRecord.setEnergyEndDate(energyEndDate);
        dbRecord.setConsumeEndDate(consumeEndDate);
        dbRecord.setTotalIncomeEnergy(stat.getTotalIncome());
        dbRecord.setTotalExpenseEnergy(stat.getTotalExpense());
        dbRecord.setPreClearEnergyValue(stat.getPreClear());
        dbRecord.setStatus(HJPreClearEnergyRepository.STATUS_PENDING); // 待清零
        dbRecord.setUpdateTime(LocalDateTime.now());
        if (exist == null) {
            // 新建：id 为 0，只能走 insert
            saveRecordOrAlert(dbRecord, mallId, user.getUserId(), "提醒计算落库");
        } else {
            // 更新已有台账：走 CAS(Status != 2 才写)，防止极端并发下把已清零终态回退为待清零
            updateRecordUnlessClearedOrAlert(dbRecord, mallId, user.getUserId(), "提醒计算落库");
        }
    }

    /**
     * 提醒阶段：用户已无待清零绿能(preClear<=0)时，若此前提醒已落库过待清零记录，
     * 则将其更新为无需处理(Status=0)，避免执行阶段对该记录做无效重算。
     * 若从未落库(无记录)则不新建，本就无需处理。
     */
    private void markRecordNoNeedIfExists(Long mallId, Long userId, int clearYear,
                                          String consumeEndDate, PreClearStatistics stat) {
        HJPreClearEnergy record = preClearEnergyRepository.getByUserAndYear(mallId, userId, clearYear);
        if (record == null || record.getStatus() == null
                || record.getStatus() != HJPreClearEnergyRepository.STATUS_PENDING) {
            // 无历史记录，或已非待清零状态(已清零/已置无需处理)，无需变更
            return;
        }
        // 写入用代理副本：record 来自 DB 查询(普通实例)，直接 setter 不会进 changeMap，saveEntity 静默不更新
        HJPreClearEnergy dbRecord = record.CreateEntity();
        dbRecord.setTotalIncomeEnergy(stat.getTotalIncome());
        dbRecord.setTotalExpenseEnergy(stat.getTotalExpense());
        dbRecord.setPreClearEnergyValue(stat.getPreClear());
        dbRecord.setConsumeEndDate(consumeEndDate);
        dbRecord.setStatus(HJPreClearEnergyRepository.STATUS_NO_NEED);
        dbRecord.setUpdateTime(LocalDateTime.now());
        updateRecordUnlessClearedOrAlert(dbRecord, mallId, userId, "提醒计算置无需处理");
    }

    /**
     * 执行单条待清零记录的清零：重新计算(提醒到执行间用户可能又消费)、写清零明细、扣减余额、更新记录状态。
     *
     * <p><b>写序：先写 CLEAR 明细，再扣减余额。</b>依赖唯一索引 {MallID, UserId, TaskNo, TaskClassification}
     * 把「本年度是否已清零」做成数据库层面的幂等锁：
     * <ul>
     *   <li>明细写成功、扣减失败 → 立即回滚(物理删除)刚写入的明细，并把台账置为清零失败(Status=3)+Remark，
     *       保证「有明细 ⇔ 已扣减」，不会出现有明细却没扣钱导致后续计算凭空平账；</li>
     *   <li>入口发现同批次明细已存在 / 明细写失败(唯一索引冲突) → 重读台账终态分流：已清零(=2)则幂等返回；
     *       否则视为「明细已写、余额可能未扣」的疑似半成品，置失败(Status=3)+error告警交人工，绝不盲置已清零；</li>
     *   <li>先扣减后写明细的旧写序在扣减成功、写明细失败时会留下「已扣钱但无 CLEAR 记号」的黑洞，
     *       下轮全量重算会二次清零，故必须先写明细。</li>
     * </ul>
     * 暂不引入补偿任务：失败记录以 Status=3 + Remark 落库，供人工核查/后续补偿使用。
     */
    private void executeUserClear(Long mallId, HJPreClearEnergy record, String energyEndDate,
                                  String consumeEndDate, int clearYear, String taskNo) {
        Long userId = record.getUserId();
        // 幂等检查：当年已有同批次 CLEAR 明细，说明曾有执行介入，但「明细存在 ≠ 已完整清零」——
        // 存在「明细已写、扣减未发生」的半成品可能(上一执行中断且回滚未完成)，不可盲置已清零，
        // 必须重读台账终态分流：已清零(=2)则幂等放行；否则视为疑似半成品，置失败(=3)+error告警交人工
        Query existQuery = new Query(Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId)
                .and("TaskNo").is(taskNo)
                .and("TaskClassification").is(TaskClassificationEnum.CLEAR.getCode())
                .and(DBConsts.IS_DEL).is(false));
        List<HJGreenEnergyDetail> existDetails = energyDetailRepository.query(existQuery);
        if (!existDetails.isEmpty()) {
            HJPreClearEnergy latest = preClearEnergyRepository.getByUserAndYear(mallId, userId, clearYear);
            if (latest != null && latest.getStatus() != null
                    && latest.getStatus() == HJPreClearEnergyRepository.STATUS_CLEARED) {
                // 另一执行已完整走完(明细+扣减+置2)，本次幂等放行，不覆盖其终态
                return;
            }
            // 疑似半成品：明细在但台账未置2，扣减大概率未发生；置3后不被自动重捞，交人工核对明细与余额。
            // 此处降为 warn 不重复打 error：紧随的 markRecordFailed 会对同一事件统一记 error(Status=3)，避免双 error 噪声；
            // 且本分支「可能为并发误报」，正常竞态下对端会完成清零，warn 更贴合其不确定性
            logger.warn("绿能清零疑似半成品(清零明细已写、余额可能未扣，可能为并发误报，请核对明细与余额后人工处理) "
                            + "mallId={}, userId={}, clearYear={}, taskNo={}, detailId={}, energyValue={}",
                    mallId, userId, clearYear, taskNo,
                    existDetails.get(0).getId(), existDetails.get(0).getEnergyValue());
            // 此处尚无外部待落库变更，就地建代理副本承载 Status/Remark；srcRecord 用于日志与状态读取
            HJPreClearEnergy srcRecord = latest != null ? latest : record;
            markRecordFailed(srcRecord, srcRecord.CreateEntity(),
                    "疑似半成品(清零明细已写、余额可能未扣，可能为并发误报，请核对明细与余额后人工处理)，明细ID="
                            + existDetails.get(0).getId());
            return;
        }

        // 重新计算待清零值（提醒到执行之间用户可能又消费）
        PreClearStatistics stat = calculatePreClearStatistics(mallId, userId, energyEndDate, consumeEndDate);
        long preClear = stat.getPreClear();

        // 查询用户当前绿能账户
        Criteria userCriteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId)
                .and(DBConsts.IS_DEL).is(false);
        HJUserEnergy user = userEnergyRepository.queryOne(userCriteria);

        // 本方法后续所有台账变更统一作用于 dbRecord(CGLIB 代理，仅带 id)：record 来自 DB 查询是普通实例，
        // 对其 setter 不会被拦截填充 changeMap，saveEntity 会静默不更新。dbRecord 只写不读，读值一律用 record。
        HJPreClearEnergy dbRecord = record.CreateEntity();
        dbRecord.setTotalIncomeEnergy(stat.getTotalIncome());
        dbRecord.setTotalExpenseEnergy(stat.getTotalExpense());
        dbRecord.setPreClearEnergyValue(preClear);
        dbRecord.setConsumeEndDate(consumeEndDate);

        if (preClear <= 0 || user == null) {
            // 已消费完/账户不存在，更新记录为无需处理(Status=0)
            markRecordNoNeed(record, dbRecord, user == null ? "用户绿能账户不存在" : null);
            return;
        }

        // 实际清零值不超过当前可用余额
        long clearEnergy = Math.min(user.getRemainingEnergyValue(), preClear);
        if (clearEnergy <= 0) {
            markRecordNoNeed(record, dbRecord, "账户无可扣减余额");
            return;
        }
        if (clearEnergy > Integer.MAX_VALUE) {
            // 单用户清零值超 int 范围(>2,147,483,647)：明细 EnergyValue 字段为 int，直接 (int) 强转会静默截断，
            // 导致明细金额与实扣不一致(明细是幂等锁与历史凭证，错不得)。落 FAILED(Status=3) 交人工，绝不静默截断。
            markRecordFailed(record, dbRecord, "清零值超出明细字段 int 上限(clearEnergy=" + clearEnergy + ")，需人工核查并拆分处理");
            return;
        }

        // 1. 先写清零明细（负值）：依赖唯一索引 {MallID,UserId,TaskNo,TaskClassification} 抢占本年度清零资格，
        //    写成功即代表本次执行独占了该用户本年度的清零；写失败(唯一索引冲突)说明已被其他执行清过，直接幂等返回
        HJGreenEnergyDetail detail = HJGreenEnergyDetail.CreateEntity(HJGreenEnergyDetail.class);
        detail.setMallid(mallId);
        detail.setUserId(userId);
        detail.setMobile(user.getMobile());
        detail.setEnergyNo(autoIncrementedStringRepository.getNextCode(
                "111", 100000, HJGreenEnergyDetail.class.getName(), "EnergyNo", 0L, "000000"));
        detail.setEnergyValue(-(int) clearEnergy);
        detail.setTaskClassification(TaskClassificationEnum.CLEAR.getCode());
        detail.setTaskNo(taskNo);
        detail.setTaskName("绿能清零");
        detail.setCollectTime(LocalDateTime.now());
        detail.setCreateTime(LocalDateTime.now());
        HJGreenEnergyDetail savedDetail;
        try {
            savedDetail = energyDetailRepository.saveEntity(detail);
        } catch (Exception ex) {
            // 唯一索引冲突：并发下已有其他执行写入了同一 TaskNo 的清零明细，本次不得重复扣减；
            // 对端可能仍在处理中途(已写明细、尚未扣减/落终态)，与入口幂等分支同口径重读台账分流：
            // 已清零(=2)则幂等返回；否则视为疑似半成品置失败(=3)交人工(可能为并发误报，需核对明细与余额)
            HJPreClearEnergy latest = preClearEnergyRepository.getByUserAndYear(mallId, userId, clearYear);
            if (latest != null && latest.getStatus() != null
                    && latest.getStatus() == HJPreClearEnergyRepository.STATUS_CLEARED) {
                // 对端执行已完整结束，本次幂等返回
                return;
            }
            // dbRecord 已承载本方法内的收支/待清零值变更，继续复用；日志读值优先取重读到的 latest
            markRecordFailed(latest != null ? latest : record, dbRecord,
                    "写清零明细失败(已存在同批次明细，疑似半成品或并发执行中，请核对明细与余额后人工处理)："
                            + ex.getMessage());
            return;
        }
        if (savedDetail == null || savedDetail.getId() <= 0) {
            markRecordFailed(record, dbRecord, "写清零明细失败：未返回有效明细ID");
            return;
        }

        // 2. 扣减用户可用余额（条件原子扣减：余额不足则不扣且返回 false）
        boolean modified = userEnergyRepository.modifyRemainingEnergy(user.getId(), -clearEnergy);
        if (!modified) {
            // 扣减失败：回滚刚写入的明细，保证「有 CLEAR 明细 ⇔ 已真实扣减」这一不变式，
            // 否则明细会被后续计算当作已清零凭证，造成凭空平账
            try {
                energyDetailRepository.delById(savedDetail.getId());
            } catch (Exception rollbackEx) {
                // 最高危半成品：明细残留且余额未扣，必须带堆栈error告警(markRecordFailed 会再统一记录台账置3)
                logger.error("绿能清零明细回滚失败(明细残留且余额未扣，需人工核查) mallId={}, userId={}, taskNo={}, detailId={}",
                        mallId, userId, taskNo, savedDetail.getId(), rollbackEx);
                markRecordFailed(record, dbRecord, "扣减余额失败且清零明细回滚失败，需人工核查明细ID=" + savedDetail.getId());
                return;
            }
            markRecordFailed(record, dbRecord, "扣减余额失败(余额不足或记录已变更)，清零明细已回滚");
            return;
        }

        // 3. 更新清零记录为已清零(Status=2)
        markRecordCleared(record, dbRecord, consumeEndDate, clearEnergy);

        // 清零后通知不在此处发送：ClearedNoticeSentTime 留空，由 runClearedNoticePushTask 在通知时间点批量推送
    }

    /**
     * 台账<b>无条件</b>落库(带失败告警)：仅用于两类场景——①新建插入(id=0)；
     * ②执行清零置已清零(权威终态，必须覆盖写)。其余「更新已有台账」一律走
     * {@link #updateRecordUnlessClearedOrAlert}（CAS 条件更新）。
     *
     * <p><b>必须传入 CreateEntity() 生成的 CGLIB 代理对象</b>：框架靠代理 setter 拦截填充 changeMap 生成 $set，
     * 而 DB 查询返回的是普通实例，其 setter 不进 changeMap，saveEntity 会因 update 为 null 而
     * <b>静默返回 null 且不抛异常</b>——状态永远写不进库。此处显式校验返回值，杜绝再次静默失败。
     *
     * <p>注意告警能力边界：saveEntity 的更新分支底层是 upsert 且只要 changeMap 非空就返回成功，
     * 故本方法的 null 判定<b>只能发现「未用代理」</b>，发现不了「记录不存在/已被软删」；
     * 后者会在 upsert 尝试插入同 _id 时抛重复键异常，由调用侧的单用户 try-catch 兜底。
     */
    private void saveRecordOrAlert(HJPreClearEnergy dbRecord, Long mallId, Long userId, String scene) {
        if (preClearEnergyRepository.saveEntity(dbRecord) == null) {
            logger.error("绿能清零台账落库失败(saveEntity 返回 null，疑似未使用 CreateEntity 代理导致变更未被追踪) "
                            + "scene={}, mallId={}, userId={}, recordId={}",
                    scene, mallId, userId, dbRecord.getId());
        }
    }

    /**
     * 提醒阶段【更新已有台账】的统一落库：走 CAS 条件更新(Status != 2 才写)，未命中则告警。
     *
     * <p>纵深防御：提醒计算(advanceDays 已在提醒任务侧过滤 &lt;1)与执行清零本不同日，正常不会并发触碰同一记录；
     * 但为杜绝「提醒任务跨日跑满/未来放宽提前天数下界」等极端情形把已清零(2)的终态回退为待清零(1)，
     * 更新路径一律用条件更新替代无条件 saveEntity。仅用于 id&gt;0 的更新，新建插入仍走 {@link #saveRecordOrAlert}。
     */
    private void updateRecordUnlessClearedOrAlert(HJPreClearEnergy dbRecord, Long mallId, Long userId, String scene) {
        if (!preClearEnergyRepository.updateUnlessCleared(dbRecord)) {
            logger.warn("绿能清零台账{}未生效(记录当前已为已清零终态/已被软删/本次无任何字段变更，若为并发执行已完整清零则请勿覆盖) "
                            + "mallId={}, userId={}, recordId={}",
                    scene, mallId, userId, dbRecord.getId());
        }
    }

    /**
     * 台账置为无需处理(Status=0)
     *
     * @param srcRecord DB 查询出的原对象，<b>只读</b>(取 mallId/userId/clearYear 用于日志)
     * @param dbRecord  CreateEntity() 生成的代理对象，<b>只写</b>(承载本次全部变更，getter 不可读)
     */
    private void markRecordNoNeed(HJPreClearEnergy srcRecord, HJPreClearEnergy dbRecord, String remark) {
        dbRecord.setStatus(HJPreClearEnergyRepository.STATUS_NO_NEED);
        if (remark != null) {
            dbRecord.setRemark(remark);
        }
        dbRecord.setUpdateTime(LocalDateTime.now());
        // CAS 条件更新：仅当前非已清零时才置0，防止并发执行已完整清零(置2)的终态被覆盖，
        // 否则已扣款的记录会被误标为无需处理，清零后通知永不发送
        if (!preClearEnergyRepository.updateUnlessCleared(dbRecord)) {
            logger.warn("绿能清零台账置无需处理未生效(记录当前已为已清零终态/已删除，可能为并发执行已完整清零，请勿重复处理) "
                            + "mallId={}, userId={}, clearYear={}",
                    srcRecord.getMallid(), srcRecord.getUserId(), srcRecord.getClearYear());
        }
    }

    /**
     * 台账置为清零失败(Status=3)并记录失败原因，暂不自动补偿，供人工核查/后续补偿任务消费
     *
     * @param srcRecord DB 查询出的原对象，<b>只读</b>(取 mallId/userId/clearYear 用于告警日志)
     * @param dbRecord  CreateEntity() 生成的代理对象，<b>只写</b>(承载本次全部变更，getter 不可读)
     */
    private void markRecordFailed(HJPreClearEnergy srcRecord, HJPreClearEnergy dbRecord, String remark) {
        // 统一error告警：Status=3 不会被自动任务重捞，失败必须可观测，不允许静默
        logger.error("绿能清零台账置为清零失败(Status=3，交人工处理) mallId={}, userId={}, clearYear={}, remark={}",
                srcRecord.getMallid(), srcRecord.getUserId(), srcRecord.getClearYear(), remark);
        dbRecord.setStatus(HJPreClearEnergyRepository.STATUS_FAILED);
        dbRecord.setRemark(remark);
        dbRecord.setUpdateTime(LocalDateTime.now());
        // P0-2 竞态修复：上方「读台账判终态」与本处写入非原子，并发下另一执行可能恰在判与写之间
        // 完整走完清零(明细+扣减+置2)；若仍无条件写入，已真实清零的终态会被覆盖为失败(3)，
        // 导致清零后通知永不发送、人工按失败补偿引发二次扣减。改为数据库条件更新(Status != 2 才置3)，
        // 与入口幂等分支/写明细catch的「已清零(=2)则幂等放行」口径在写侧原子闭环。
        if (!preClearEnergyRepository.updateUnlessCleared(dbRecord)) {
            logger.warn("绿能清零台账置失败未生效(记录当前已为已清零终态/已删除，可能为并发执行已完整清零，请核对明细与余额，请勿按失败补偿) "
                            + "mallId={}, userId={}, clearYear={}, remark={}",
                    srcRecord.getMallid(), srcRecord.getUserId(), srcRecord.getClearYear(), remark);
        }
    }

    /**
     * 台账置为已清零(Status=2)，记录实际清零值与清零时间；ClearedNoticeSentTime 留空待推送任务占位
     *
     * @param srcRecord DB 查询出的原对象，<b>只读</b>(取 mallId/userId 与判断 ClearTime 是否已存在)
     * @param dbRecord  CreateEntity() 生成的代理对象，<b>只写</b>(承载本次全部变更，getter 不可读)
     */
    private void markRecordCleared(HJPreClearEnergy srcRecord, HJPreClearEnergy dbRecord,
                                   String consumeEndDate, long clearEnergy) {
        dbRecord.setConsumeEndDate(consumeEndDate);
        dbRecord.setClearEnergyValue(clearEnergy);
        dbRecord.setStatus(HJPreClearEnergyRepository.STATUS_CLEARED);
        // ClearTime 判空必须读原对象：dbRecord 为仅带 id 的代理副本，其 getter 恒为 null
        if (srcRecord.getClearTime() == null) {
            dbRecord.setClearTime(LocalDateTime.now());
        }
        dbRecord.setUpdateTime(LocalDateTime.now());
        saveRecordOrAlert(dbRecord, srcRecord.getMallid(), srcRecord.getUserId(), "执行清零置已清零");
    }

    /**
     * 清零后通知【推送】定时任务：建议在配置的清零后通知时间点触发，与深夜执行任务解耦。
     * 该任务由每秒触发一次的调度器驱动，采用「限速消费 + 内存防重入 + DB 原子占位」三重保护，机制同提醒推送任务
     * (Redis 分布式锁跨 Pod 防重入消除空转，多 Pod 重复推送由 DB 原子占位 ClearedNoticeSentTime 兜底根治)。
     * 对每个开启清零后通知且当天=清零执行日、且已到达 clearedNoticeTime 的商场，
     * 逐条原子抢占台账中已清零(Status=2)且尚未推送通知(ClearedNoticeSentTime 为空)的记录发送清零后通知，
     * 占位即实现幂等。
     */
    public BizResult<Boolean> runClearedNoticePushTask() {
        // 分布式防重入：多 Pod 间跨实例互斥，上一次任务未结束则本次直接跳过(正确性由 DB 原子占位保证，此锁仅消除多 Pod 空转)
        if (!Boolean.TRUE.equals(redisUtils.getLock(CLEARED_NOTICE_PUSH_LOCK_KEY, "1", PUSH_LOCK_TTL_MS))) {
            return BizResultUtil.success(true);
        }
        try {
            LocalDateTime now = LocalDateTime.now();
            LocalDate today = now.toLocalDate();
            List<HJGreenEnergyConfig> configs = getEnabledClearConfigs();
            if (configs == null || configs.isEmpty()) {
                return BizResultUtil.success(true);
            }
            // 单次(每秒)处理的记录预算，跨商场共享，用尽即返回，靠下一秒继续推进
            int budget = PUSH_BATCH_PER_TICK;
            for (HJGreenEnergyConfig config : configs) {
                if (budget <= 0) {
                    break;
                }
                EnergyClearRuleModel rule = config.getClearRule();
                if (rule == null || rule.getEnabled() == null || !rule.getEnabled()) {
                    continue;
                }
                if (rule.getClearMonth() == null || rule.getClearDay() == null) {
                    continue;
                }
                //清零后通知总开关：显式关闭则跳过
                if (rule.getClearedNoticeEnabled() != null && !rule.getClearedNoticeEnabled()) {
                    continue;
                }
                Long mallId = config.getMallid();
                // 当天必须等于清零执行日（用 clearDateOf 统一兜底，避免 2-29 落平年时整年不推送）
                if (!today.isEqual(clearDateOf(today.getYear(), rule))) {
                    continue;
                }
                // 当前时间已到达配置的通知时间点才推送
                if (!isTimeReached(now, rule.getClearedNoticeTime())) {
                    continue;
                }
                int clearYear = today.getYear();
                budget -= pushClearedNoticeMessages(mallId, clearYear, budget);
            }
            return BizResultUtil.success(true);
        } finally {
            redisUtils.releaseLock(CLEARED_NOTICE_PUSH_LOCK_KEY);
        }
    }

    /**
     * 【多 Pod 安全】逐条原子抢占台账中已清零(Status=2)且尚未推送通知(ClearedNoticeSentTime 为空)的记录，
     * 抢到一条(原子占位 ClearedNoticeSentTime=now)才发一条清零后通知，直到抢不到或 budget 用尽(限速消费)。
     * 原子占位保证多 Pod 并发时同一条记录只会被一个 Pod 抢到，从根本上杜绝多 Pod 重复推送；
     * 剩余记录靠下一秒调度继续消费(已占位记录被查询自动排除)。
     *
     * @return 本次实际处理(推送)的记录条数
     */
    private int pushClearedNoticeMessages(Long mallId, int clearYear, int budget) {
        if (budget <= 0) {
            return 0;
        }
        int sent = 0;
        while (sent < budget) {
            // 原子抢占一条：抢到即已占位(ClearedNoticeSentTime=now)，多 Pod 下同一条只会被一个 Pod 抢到
            HJPreClearEnergy record = preClearEnergyRepository.claimNextClearedNoticeRecord(mallId, clearYear);
            if (record == null) {
                break;
            }
            Long cleared = record.getClearEnergyValue();
            sendClearedNoticeMessage(mallId, record.getUserId(), record.getMobile(),
                    cleared == null ? 0L : cleared, record.getConsumeEndDate());
            sent++;
        }
        return sent;
    }

    //endregion
}
