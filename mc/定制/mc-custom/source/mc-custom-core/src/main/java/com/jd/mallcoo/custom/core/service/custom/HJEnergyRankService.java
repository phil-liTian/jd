package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.hjEnergy.GetEnergyRankListRequest;
import com.jd.mallcoo.custom.contract.request.hjEnergy.GetMyEnergyRankRequest;
import com.jd.mallcoo.custom.contract.response.hjenergy.GetEnergyRankResponse;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.core.repository.mongo.hj.energy.*;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.aggregation.Aggregation;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.domain.Sort;
import org.springframework.stereotype.Component;
import org.springframework.stereotype.Service;
import org.bson.Document;
import org.springframework.util.CollectionUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import java.time.*;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;
import java.util.stream.IntStream;

@Service
@Component
public class HJEnergyRankService extends ServiceBase {

    private static final Logger log = LoggerFactory.getLogger(HJEnergyRankService.class);

    @Autowired
    private HJUserEnergyRepository userEnergyRepository;
    @Autowired
    private HJEnergyQuarterlyRankRepository rankRepository;
    @Autowired
    private HJGreenEnergyConfigRepository energyConfigRepository;
    @Autowired
    private HJEnergyDetailRepository energyDetailRepository;
    @Autowired
    private RedisUtils redisTemplate;

    // region api

    /**
     * 绿能排行榜
     */
    public Pager<GetEnergyRankResponse> getEnergyRankList(GetEnergyRankListRequest request) {
        request.setUserId(LoginUtil.getUserId());

        // 获取当前日期
        LocalDateTime now = LocalDateTime.now();
        // 获取上一个季度的年份和季度
        int year = now.getYear();
        int month = now.getMonthValue();
        int quarter = (month - 1) / 3 + 1;

        Pager<GetEnergyRankResponse> pageInfo = rankRepository.qryEnergyRankListPage(request.getMallID(), year, quarter,
                request.getPageIndex(), request.getPageSize());

        if(pageInfo != null && !CollectionUtils.isEmpty(pageInfo.getData())){
            // 将列表中的索引赋值给 rank 字段
            List<GetEnergyRankResponse> rankedUsers = IntStream.range(0, pageInfo.getData().size())
                    .mapToObj(i -> {
                        GetEnergyRankResponse student = pageInfo.getData().get(i);
                        student.setRank((request.getPageIndex() - 1 ) * request.getPageSize() + i + 1); // 或者 i，如果你希望 rank 从 0 开始
                        return student;
                    })
                    .collect(Collectors.toList());
            pageInfo.setData(rankedUsers);
        }

        return pageInfo;
    }

    /**
     * 我的排名
     */
    public GetEnergyRankResponse getMyEnergyRank(GetMyEnergyRankRequest request) {
        if (request.getUserId() <= 0) {
            throw new BizException(-2, "参数异常");
        }

        GetEnergyRankResponse result = new GetEnergyRankResponse();

        // 获取当前日期
        LocalDateTime now = LocalDateTime.now();
        // 获取上一个季度的年份和季度
        int year = now.getYear();
        int month = now.getMonthValue();
        int quarter = (month - 1) / 3 + 1;

        Criteria rankCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId")
                .is(request.getUserId())
                .and("Year").is(year).and("Quarter").is(quarter);
        HJEnergyQuarterlyRanking ranking = rankRepository.queryOne(rankCriteria);
        if (ranking == null) {
            //季度内没有排名
//            var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId());
//            HJUserEnergy userEnergy = userEnergyRepository.queryOne(where);
//            if(userEnergy == null){
//                return null;
//            }
//            result = ModelConverterUtil.toVo(userEnergy, GetEnergyRankResponse.class);
//
//            var mallCount = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
//                    .and("Year").is(year).and("Quarter").is(quarter);
//            long count = rankRepository.count(mallCount);
//            result.setRank((int)count + 1);
            //or
            return null;

        }else{
            result = ModelConverterUtil.toVo(ranking, GetEnergyRankResponse.class);
            long count = rankRepository.getQuarterlyRankOrOffice(request.getMallID(), request.getUserId(), year, quarter, ranking.getTotalEnergyValue());
            result.setRank((int)count + 1);
        }

        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = energyConfigRepository.queryOne(baseConfigWhere);
        if (baseConfig != null) {
            result.setRankDes(baseConfig.getRankDes());
        }

        return result;
    }

    // endregion

    // region service api

    /**
     * 任务每日一次：当前季度榜单
     * 每日01点执行，获取昨日范围内的正能量值明细进行累加
     * 存入HJEnergyQuarterlyRanking表，如果已存在则更新，不存在则新增
     * 按照MallID字段区分处理，每个商场单独处理
     *
     * 风险控制机制：
     * 1. 使用分布式锁防止并发执行
     * 2. 添加幂等性检查，防止重复处理相同日期数据
     * 3. 完善异常处理和日志记录
     * 4. 添加执行状态监控
     */
    public BizResult taskEnergyQuarterlyRankJob() {
        // 获取当前日期用于生成锁键和幂等性检查
        LocalDateTime now = LocalDateTime.now();
        String dateKey = now.format(DateTimeFormatter.ofPattern("yyyy-MM-dd"));
        
        // 分布式锁键：防止多实例同时执行
        String lockKey = String.format("HJ_Energy_QuarterlyRank_Job:%s", dateKey);
        
        // 尝试获取分布式锁，锁定时间为30分钟（任务预计执行时间）
        if (!redisTemplate.getLock(lockKey, "TASK_INSTANCE", 30 * 60 * 1000L)) {
            log.warn("季度榜单任务正在执行中，跳过本次执行。日期: {}", dateKey);
            return BizResultUtil.fail("任务正在执行中，请稍后再试");
        }
        
        try {
            log.info("开始执行季度榜单任务，日期: {}", dateKey);
            
            // 幂等性检查：检查今日是否已经执行过
            String idempotentKey = String.format("HJ_Energy_QuarterlyRank_Executed:%s", dateKey);
            if (redisTemplate.exists(idempotentKey)) {
                log.warn("今日季度榜单任务已执行过，跳过重复执行。日期: {}", dateKey);
                return BizResultUtil.success("任务已执行过");
            }
            
            // 异步执行具体任务逻辑
            CompletableFuture.runAsync(() -> {
                executeQuarterlyRankTask(now, dateKey, idempotentKey);
            });
            
            log.info("季度榜单任务已提交异步执行，日期: {}", dateKey);
            return BizResultUtil.success("任务已提交执行");
            
        } finally {
            // 释放分布式锁
            redisTemplate.releaseLock(lockKey);
        }
    }
    
    /**
     * 执行季度榜单任务的具体逻辑
     * @param now 当前时间
     * @param dateKey 日期键
     * @param idempotentKey 幂等性键
     */
    private void executeQuarterlyRankTask(LocalDateTime now, String dateKey, String idempotentKey) {
        long startTime = System.currentTimeMillis();
        int processedMalls = 0;
        int totalUsers = 0;
        
        try {
            log.info("开始执行季度榜单任务具体逻辑，日期: {}", dateKey);
            
            // 获取当前季度的年份和季度
            int year = now.getYear();
            int month = now.getMonthValue();
            int quarter = (month - 1) / 3 + 1;
            
            log.info("处理季度信息 - 年份: {}, 季度: {}", year, quarter);
            
            // 首先获取所有不同的MallID
            List<Long> mallIdList = getMallIdList();
            log.info("获取到 {} 个商场需要处理", mallIdList.size());
            
            // 对每个商场分别处理排名
            for (Long mallId : mallIdList) {
                try {
                    log.info("开始处理商场 ID: {}", mallId);
                    int mallUsers = processMallRankingWithRiskControl(mallId, year, quarter, dateKey);
                    totalUsers += mallUsers;
                    processedMalls++;
                    log.info("完成处理商场 ID: {}, 处理用户数: {}", mallId, mallUsers);
                } catch (Exception e) {
                    log.warn("处理商场 ID: {} 时发生异常", mallId, e);
                    // 单个商场失败不影响其他商场处理
                }
            }
            
            // 标记任务执行完成（24小时过期，防止缓存堆积）
            redisTemplate.set(idempotentKey, "COMPLETED", 24 * 60 * 60L);
            
            long endTime = System.currentTimeMillis();
            long executionTime = endTime - startTime;
            
            log.info("季度榜单任务执行完成 - 日期: {}, 处理商场数: {}/{}, 处理用户总数: {}, 执行时间: {}ms",
                    dateKey, processedMalls, mallIdList.size(), totalUsers, executionTime);
                    
        } catch (Exception e) {
            log.warn("执行季度榜单任务发生异常，日期: {}", dateKey, e);
            
            // 记录执行失败状态
            redisTemplate.set(idempotentKey, "FAILED", 2 * 60 * 60L); // 2小时后可重试
        }
    }

    /**
     * 获取所有不同的MallID
     */
    private List<Long> getMallIdList() {
        // 使用聚合查询获取所有不同的MallID
        Aggregation aggregation = Aggregation.newAggregation(
                Aggregation.group("MallID"),
                Aggregation.project("_id").and("_id").as("mallId"));

        List<Document> results = userEnergyRepository.getTemplate()
                .aggregate(aggregation, HJUserEnergy.class, Document.class)
                .getMappedResults();

        List<Long> mallIdList = new ArrayList<>();
        for (Document doc : results) {
            if (doc.get("mallId") != null) {
                mallIdList.add(Long.valueOf(doc.get("mallId").toString()));
            }
        }

        return mallIdList;
    }

    /**
     * 带风险控制的商场排名处理包装方法
     * @param mallId 商场ID
     * @param year 年份
     * @param quarter 季度
     * @param dateKey 日期键
     * @return 处理的用户数量
     */
    private int processMallRankingWithRiskControl(Long mallId, int year, int quarter, String dateKey) {
        // 商场级别的幂等性检查
        String mallIdempotentKey = String.format("HJ_Energy_QuarterlyRank_Mall:%d_%s", mallId, dateKey);
        if (redisTemplate.exists(mallIdempotentKey)) {
            log.info("商场 {} 在日期 {} 的排名已处理过，跳过", mallId, dateKey);
            return 0;
        }
        
        // 商场级别的分布式锁
        String mallLockKey = String.format("HJ_Energy_QuarterlyRank_Mall_Lock:%d_%s", mallId, dateKey);
        if (!redisTemplate.getLock(mallLockKey, "MALL_PROCESS", 20 * 60 * 1000L)) {
            log.warn("商场 {} 排名处理正在进行中，跳过", mallId);
            return 0;
        }
        
        try {
            int processedUsers = processMallRanking(mallId, year, quarter);
            
            // 标记该商场今日已处理（24小时过期）
            redisTemplate.set(mallIdempotentKey, "COMPLETED", 24 * 60 * 60L);
            
            return processedUsers;
        } finally {
            redisTemplate.releaseLock(mallLockKey);
        }
    }
    
    /**
     * 处理单个商场的排名
     * 新逻辑：每日增量更新，获取昨日的正能量明细进行累加
     * 如果已存在记录则更新，不存在则新增
     * @param mallId 商场ID
     * @param year 年份
     * @param quarter 季度
     * @return 处理的用户数量
     */
    private int processMallRanking(Long mallId, int year, int quarter) {
        long startTime = System.currentTimeMillis();
        
        // 1. 计算昨日时间范围
        LocalDateTime yesterday = LocalDateTime.now().minusDays(1);
        LocalDateTime yesterdayStart = yesterday.withHour(0).withMinute(0).withSecond(0).withNano(0);
        LocalDateTime todayStart = LocalDateTime.now().withHour(0).withMinute(0).withSecond(0).withNano(0);
        LocalDateTime yesterdayEnd = yesterday.withHour(23).withMinute(59).withSecond(59).withNano(999999999);

        log.info("开始处理商场 {} 的季度排名，时间范围: {} 到 {}", mallId, yesterdayStart, yesterdayEnd);

        // 2. 分页获取该商场的办公楼会员用户，避免一次性加载过多用户到内存
        final int userPageSize = 100; // 每页获取100个用户
        int userPageIndex = 0;
        boolean hasMoreUsers = true;
        int totalProcessedUsers = 0; // 执行用户总数
        int totalUpdatedRankings = 0; // 更新的排名记录数

        try {
            while (hasMoreUsers) {
                // 3. 分页查询办公楼会员用户
                Query officeUserQuery = new Query(Criteria.where("MallID").is(mallId).and("OfficeMember").is(true).and("IsDel").ne(true));
                officeUserQuery.skip(userPageIndex * userPageSize).limit(userPageSize);
                officeUserQuery.with(Sort.by(Sort.Direction.ASC, DBConsts.ID));

                List<HJUserEnergy> batchUsers = userEnergyRepository.getTemplate().find(officeUserQuery,
                        HJUserEnergy.class);

                if (batchUsers.isEmpty()) {
                    hasMoreUsers = false;
                    break;
                }

                // 获取这批用户的ID列表
                List<Long> batchUserIds = batchUsers.stream()
                        .map(HJUserEnergy::getUserId)
                        .distinct()
                        .collect(Collectors.toList());

                // 4. 查询这批用户昨日的能量明细并按用户分组统计
                Criteria energyCriteria = Criteria.where("MallID").is(mallId)
                        .and("UserId").in(batchUserIds)
                        .and("EnergyValue").gt(0) // 只统计正能量值
                        .and("CollectTime").gte(yesterdayStart).lte(yesterdayEnd);

                List<HJGreenEnergyDetail> batchEnergyDetails = energyDetailRepository.query(energyCriteria,
                        HJGreenEnergyDetail.class);

                if (!CollectionUtils.isEmpty(batchEnergyDetails)) {

                    // 5. 按用户ID分组统计昨日能量值（只处理当前批次的用户）
                    Map<Long, Long> batchUserEnergyMap = batchEnergyDetails.stream()
                            .collect(Collectors.groupingBy(
                                    HJGreenEnergyDetail::getUserId,
                                    Collectors.summingLong(
                                            detail -> detail.getEnergyValue() != null ? detail.getEnergyValue().longValue()
                                                    : 0L)));

                    log.debug("商场 {} 第 {} 页：找到 {} 个用户有昨日能量数据", mallId, userPageIndex + 1, batchUserEnergyMap.size());

                    // 6. 为这批用户更新或新增季度排行榜数据
                    for (Long userId : batchUserIds) {
                        try {
                            HJUserEnergy user = batchUsers.stream()
                                    .filter(userEnergy -> userEnergy.getUserId().equals(userId))
                                    .findFirst().orElse(null);
                            
                            if (user == null) {
                                log.warn("未找到用户 {} 的详细信息，跳过", userId);
                                continue;
                            }
                            
                            Long yesterdayEnergy = batchUserEnergyMap.get(userId);

                            // 如果该用户昨日没有能量产生，跳过
                            if (yesterdayEnergy == null || yesterdayEnergy <= 0) {
                                continue;
                            }

                            // 查询是否已存在该用户的季度排行榜记录
                            Criteria rankCriteria = Criteria.where("MallID").is(mallId)
                                    .and("UserId").is(userId)
                                    .and("Year").is(year)
                                    .and("Quarter").is(quarter);

                            HJEnergyQuarterlyRanking existingRanking = rankRepository.queryOne(rankCriteria);

                            if (existingRanking != null) {
                                // 用户级别的幂等性检查：检查最后处理时间是否为昨日或更晚
                                if (existingRanking.getLastProcessedTime() != null &&
                                    existingRanking.getLastProcessedTime().isAfter(todayStart)) {
                                    log.debug("用户 {} 在商场 {} 的昨日数据已处理过，最后处理时间: {}",
                                            userId, mallId, existingRanking.getLastProcessedTime());
                                    continue;
                                }

                                // 已存在记录，累加昨日能量值
                                HJEnergyQuarterlyRanking dbRanking = existingRanking.CreateEntity();
                                long newTotalEnergy = existingRanking.getTotalEnergyValue() + yesterdayEnergy;

                                dbRanking.setTotalEnergyValue(newTotalEnergy);
                                // 更新用户信息（可能有变化）
                                dbRanking.setMobile(user.getMobile());
                                dbRanking.setNickName(user.getNickName());
                                dbRanking.setUserName(user.getUserName());
                                dbRanking.setOfficeMember(user.getOfficeMember());
                                // 更新最后处理时间为当前时间
                                dbRanking.setLastProcessedTime(LocalDateTime.now());
                                rankRepository.saveEntity(dbRanking);

                                log.debug("更新用户 {} 季度排名：原能量 {} + 昨日能量 {} = 新总能量 {}",
                                        userId, existingRanking.getTotalEnergyValue(), yesterdayEnergy, newTotalEnergy);

                            } else {
                                // 不存在记录，新增
                                HJEnergyQuarterlyRanking newRanking = HJEnergyQuarterlyRanking.CreateEntity(HJEnergyQuarterlyRanking.class);
                                // 设置基础字段
                                newRanking.setMallid(mallId);
                                newRanking.setUserId(userId);
                                newRanking.setMobile(user.getMobile());
                                newRanking.setNickName(user.getNickName());
                                newRanking.setUserName(user.getUserName());
                                newRanking.setOfficeMember(user.getOfficeMember());
                                newRanking.setTotalEnergyValue(yesterdayEnergy);
                                newRanking.setYear(year);
                                newRanking.setQuarter(quarter);
                                // 设置最后处理时间为当前时间
                                newRanking.setLastProcessedTime(LocalDateTime.now());
                                rankRepository.saveEntity(newRanking);

                                log.debug("新增用户 {} 季度排名：初始能量 {}", userId, yesterdayEnergy);
                            }

                            totalUpdatedRankings++;
                            
                        } catch (Exception e) {
                            log.warn("处理用户 {} 的排名数据时发生异常", userId, e);
                            // 单个用户失败不影响其他用户处理
                        }
                    }
                }

                totalProcessedUsers += batchUsers.size();
                userPageIndex++;

                // 如果返回的用户数少于pageSize，说明已经是最后一页
                if (batchUsers.size() < userPageSize) {
                    hasMoreUsers = false;
                }
                
                log.debug("商场 {} 完成第 {} 页用户处理，本页用户数: {}, 累计处理用户数: {}",
                        mallId, userPageIndex, batchUsers.size(), totalProcessedUsers);
            }

            long endTime = System.currentTimeMillis();
            log.info("完成商场 {} 的季度排名处理 - 处理用户数: {}, 更新排名记录数: {}, 耗时: {}ms",
                    mallId, totalProcessedUsers, totalUpdatedRankings, (endTime - startTime));

            return totalProcessedUsers;
            
        } catch (Exception e) {
            log.warn("处理商场 {} 的季度排名时发生异常，已处理用户数: {}", mallId, totalProcessedUsers, e);
            return totalProcessedUsers;
        }
    }

    /**
     * 查询季度榜单任务执行状态
     * @param dateKey 日期键（格式：yyyy-MM-dd）
     * @return 任务执行状态信息
     */
    public BizResult<Map<String, Object>> getQuarterlyRankTaskStatus(String dateKey) {
        try {
            Map<String, Object> status = new HashMap<>();
            
            // 检查任务是否正在执行
            String lockKey = String.format("HJ_Energy_QuarterlyRank_Job:%s", dateKey);
            boolean isRunning = redisTemplate.exists(lockKey);
            
            // 检查任务是否已完成
            String idempotentKey = String.format("HJ_Energy_QuarterlyRank_Executed:%s", dateKey);
            String executionStatus = null;
            if (redisTemplate.exists(idempotentKey)) {
                executionStatus = (String) redisTemplate.get(idempotentKey);
            }
            
            status.put("date", dateKey);
            status.put("isRunning", isRunning);
            status.put("executionStatus", executionStatus);
            status.put("checkTime", LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            
            return BizResultUtil.success(status);
            
        } catch (Exception e) {
            log.warn("查询季度榜单任务状态异常，日期: {}", dateKey, e);
            return BizResultUtil.fail("查询任务状态失败");
        }
    }
    
    /**
     * 手动触发季度榜单任务（仅用于紧急情况或补偿处理）
     * @param targetDate 目标日期（格式：yyyy-MM-dd），为空则处理昨日数据
     * @return 执行结果
     */
    public BizResult<String> manualTriggerQuarterlyRankTask(String targetDate) {
        try {
            LocalDateTime processDate;
            if (targetDate != null && !targetDate.trim().isEmpty()) {
                processDate = LocalDate.parse(targetDate).atStartOfDay();
            } else {
                processDate = LocalDateTime.now().minusDays(1);
            }
            
            String dateKey = processDate.format(DateTimeFormatter.ofPattern("yyyy-MM-dd"));
            log.info("手动触发季度榜单任务，处理日期: {}", dateKey);
            
            // 检查是否已在执行
            String lockKey = String.format("HJ_Energy_QuarterlyRank_Job:%s", dateKey);
            if (redisTemplate.exists(lockKey)) {
                return BizResultUtil.fail("任务正在执行中，请稍后再试");
            }
            
            // 重置幂等性标记，允许重新执行
            String idempotentKey = String.format("HJ_Energy_QuarterlyRank_Executed:%s", dateKey);
            if (redisTemplate.exists(idempotentKey)) {
                redisTemplate.remove(idempotentKey);
                log.info("已重置日期 {} 的执行状态，允许重新处理", dateKey);
            }
            
            // 异步执行任务
            CompletableFuture.runAsync(() -> {
                executeQuarterlyRankTask(processDate.plusDays(1), dateKey, idempotentKey);
            });
            
            return BizResultUtil.success("任务已提交执行，处理日期: " + dateKey);
            
        } catch (Exception e) {
            log.warn("手动触发季度榜单任务异常", e);
            return BizResultUtil.fail("触发任务失败: " + e.getMessage());
        }
    }

    // endregion

}
