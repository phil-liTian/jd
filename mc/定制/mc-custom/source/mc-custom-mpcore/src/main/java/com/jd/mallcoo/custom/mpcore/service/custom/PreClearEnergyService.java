package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.enums.hj.TaskClassificationEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.energy.ExportPreClearEnergyRequest;
import com.jd.mallcoo.custom.mp.contract.request.energy.PreClearEnergyRequest;
import com.jd.mallcoo.custom.mp.contract.request.energy.ReCalculatePreClearEnergyRequest;
import com.jd.mallcoo.custom.mp.contract.response.energy.ExportPreClearEnergyResponse;
import com.jd.mallcoo.custom.mp.contract.response.energy.PreClearEnergyResponse;
import com.jd.mallcoo.custom.mp.contract.response.energy.ReCalculatePreClearEnergyResponse;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.UserEnergyResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.hj.energy.HJEnergyDetailRepository;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mp.contract.response.energy.PreClearEnergyProgressResponse;
import com.jd.mallcoo.custom.mp.contract.response.energy.PreClearEnergyExportResponse;
import com.jd.mallcoo.custom.mpcore.utils.CommonUploadUtil;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJUserEnergy;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;

import java.util.List;
import java.util.Map;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.Executor;
import java.util.concurrent.CountDownLatch;
import java.util.ArrayList;

import org.springframework.data.domain.Sort;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.mpcore.repository.mongo.hj.energy.HJPreClearEnergyRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.hj.energy.HJUserEnergyRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJGreenEnergyDetail;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJPreClearEnergy;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.aggregation.Aggregation;
import org.springframework.data.mongodb.core.aggregation.AggregationResults;
import org.springframework.data.mongodb.core.aggregation.GroupOperation;
import org.springframework.data.mongodb.core.aggregation.MatchOperation;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.scheduling.annotation.Async;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.atomic.AtomicLong;
import java.util.stream.Collectors;
import org.apache.commons.lang3.StringUtils;


/**
 * 绿能预清零服务接口
 * 
 * @author JoyCode
 * @date 2024-11-27
 */
@Service
public class PreClearEnergyService extends ServiceBase {

    @Autowired
    private HJPreClearEnergyRepository preClearEnergyRepository;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private HJUserEnergyRepository userEnergyRepository;
    @Autowired
    private CommonUploadUtil commonUploadUtil;
    @Autowired
    private HJEnergyDetailRepository greenEnergyDetailRepository;

    @Autowired
    private MongoTemplate mongoTemplate;

    @Autowired
    private Executor preClearEnergyExecutor;

    // 任务进度缓存
    private final Map<String, TaskProgress> taskProgressMap = new ConcurrentHashMap<>();

    // 分页大小
    private static final int PAGE_SIZE = 2000;
    
    // 并发处理批次大小 - 将每页数据分成更小的批次进行并发处理
    private static final int CONCURRENT_BATCH_SIZE = 10;

    // 时间格式
    private static final DateTimeFormatter DATE_TIME_FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");



    public BizResult<PreClearEnergyResponse> startPreClearTask(PreClearEnergyRequest request) {
        try {
//            log.info("启动绿能预清零任务，参数：{}", request);

            // 生成任务ID
            String taskId = generateTaskId();

            // 初始化任务进度
            TaskProgress taskProgress = new TaskProgress();
            taskProgress.setTaskId(taskId);
            taskProgress.setStatus("RUNNING");
            taskProgress.setStartTime(LocalDateTime.now().format(DATE_TIME_FORMATTER));
            taskProgress.setClearYear(request.getClearYear());
            taskProgress.setCurrentStep("初始化任务");

            taskProgressMap.put(taskId, taskProgress);

            // 异步执行预清零任务
            asyncService.asyncDo(() -> {
                executePreClearTaskAsync(taskId, request);
            });

            // 构建响应
            PreClearEnergyResponse response = new PreClearEnergyResponse();
            response.setTaskId(taskId);
            response.setStatus("RUNNING");
            response.setMessage("预清零任务已启动");
            response.setClearYear(request.getClearYear());
            response.setStartTime(taskProgress.getStartTime());

            return BizResultUtil.success(response);

        } catch (Exception e) {
//            log.warn("启动绿能预清零任务失败", e);
            return BizResultUtil.fail("启动任务失败：" + e.getMessage());
        }
    }

    public BizResult<PreClearEnergyProgressResponse> getTaskProgress(String taskId) {
        try {
            TaskProgress taskProgress = taskProgressMap.get(taskId);
            if (taskProgress == null) {
                return BizResultUtil.fail("任务不存在");
            }

            PreClearEnergyProgressResponse response = new PreClearEnergyProgressResponse();
            response.setTaskId(taskId);
            response.setStatus(taskProgress.getStatus());
            response.setCurrentStep(taskProgress.getCurrentStep());
            response.setTotalCount(taskProgress.getTotalCount());
            response.setProcessedCount(taskProgress.getProcessedCount());
            response.setSuccessCount(taskProgress.getSuccessCount());
            response.setFailedCount(taskProgress.getFailedCount());
            response.setStartTime(taskProgress.getStartTime());
            response.setLastUpdateTime(LocalDateTime.now().format(DATE_TIME_FORMATTER));
            response.setErrorMessage(taskProgress.getErrorMessage());

            // 计算进度百分比
            if (taskProgress.getTotalCount() > 0) {
                double percent = (double) taskProgress.getProcessedCount() / taskProgress.getTotalCount() * 100;
                response.setProgressPercent(Math.round(percent * 100.0) / 100.0);
            }

            // 计算处理速度
            if (taskProgress.getProcessedCount() > 0 && taskProgress.getStartTime() != null) {
                LocalDateTime startTime = LocalDateTime.parse(taskProgress.getStartTime(), DATE_TIME_FORMATTER);
                long elapsedSeconds = java.time.Duration.between(startTime, LocalDateTime.now()).getSeconds();
                if (elapsedSeconds > 0) {
                    response.setProcessSpeed((double) taskProgress.getProcessedCount() / elapsedSeconds);
                }
            }

            return BizResultUtil.success(response);

        } catch (Exception e) {
//            log.warn("查询任务进度失败", e);
            return BizResultUtil.fail("查询进度失败：" + e.getMessage());
        }
    }

    public BizResult<String> exportPreClearData(ExportPreClearEnergyRequest request) {

        try {

            // 全量查询
            request.setPageIndex(0);
            var data = preClearEnergyRepository.findByClearYearAndClearCycle(request, true);
            if (data == null || data.getData() == null) {
                throw new BizException(0, "导出数据为空");
            }

            long totalDataCount = data.getTotalCount();
            int pageSize = 5000;

            AddExportRequest addExportRequest = new AddExportRequest();
            addExportRequest.setUserID(getCurrUser().getId());
            addExportRequest.setUserName(getCurrUser().getName());
            addExportRequest.setMallID(request.getMallID());
            addExportRequest.setExportType(20086);//绿能账户记录导出
            addExportRequest.setFilterExp("");
            addExportRequest.setGroupID(0L);

            String fileName = "绿能待清零列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";

            // 使用通用方法写入数据
            commonUploadUtil.exportBigDataExcel(fileName, totalDataCount, pageSize, addExportRequest, ExportPreClearEnergyResponse.class, (pageNumber, pageSizeParam) -> {
                request.setPageIndex(pageNumber);
                request.setPageSize(pageSizeParam);
                return preClearEnergyRepository.findByClearYearAndClearCycle(request, false).getData();
            });

            return BizResultUtil.success("");// new BizResult<>("");

        } catch (Exception e) {
//            log.warn("导出预清零数据失败", e);
            return BizResultUtil.fail("导出数据失败：" + e.getMessage());
        }
    }

    public BizResult<Boolean> stopTask(String taskId) {
        try {
            TaskProgress taskProgress = taskProgressMap.get(taskId);
            if (taskProgress == null) {
                return BizResultUtil.fail("任务不存在");
            }

            // 设置任务状态为停止中，防止新的处理开始
            taskProgress.setStatus("STOPPING");
            taskProgress.setCurrentStep("正在停止任务...");
            
            // 等待一小段时间让正在执行的任务完成
            try {
                Thread.sleep(1000);
            } catch (InterruptedException e) {
                Thread.currentThread().interrupt();
            }
            
            // 最终设置为已停止
            taskProgress.setStatus("STOPPED");
            taskProgress.setCurrentStep("任务已停止");
            taskProgress.setEndTime(LocalDateTime.now().format(DATE_TIME_FORMATTER));

//            log.info("任务已停止，taskId：{}, 成功处理：{}, 失败处理：{}",
//                    taskId, taskProgress.getSuccessCount(), taskProgress.getFailedCount());

            return BizResultUtil.success(true);

        } catch (Exception e) {
//            log.warn("停止任务失败，taskId：{}", taskId, e);
            return BizResultUtil.fail("停止任务失败：" + e.getMessage());
        }
    }

    /**
     * 异步执行预清零任务
     */
    public void executePreClearTaskAsync(String taskId, PreClearEnergyRequest request) {
        TaskProgress taskProgress = taskProgressMap.get(taskId);
        try {
//            log.info("开始执行预清零任务，taskId：{}", taskId);

            // 第一步：统计总数
            taskProgress.setCurrentStep("统计用户总数");
            long totalUserCount = countUsersWithRemainingEnergy();
            taskProgress.setTotalCount(totalUserCount);

            if (totalUserCount == 0) {
                taskProgress.setStatus("COMPLETED");
                taskProgress.setCurrentStep("没有需要处理的用户");
                taskProgress.setEndTime(LocalDateTime.now().format(DATE_TIME_FORMATTER));
                return;
            }

            // 第二步：分页处理用户数据
            taskProgress.setCurrentStep("分页处理用户数据");
            long pageNumber = 1;
            Long lastId = null;
            boolean hasMore = true;

            while (hasMore && "RUNNING".equals(taskProgress.getStatus()) && !"STOPPING".equals(taskProgress.getStatus())) {
                Pager<HJUserEnergy> userPage = userEnergyRepository.getUsersWithRemainingEnergy(lastId, PAGE_SIZE);

                if (userPage == null || userPage.getData().isEmpty()) {
                    hasMore = false;
                    continue;
                }

                // 记录当前页处理前的进度
                long currentProcessedCount = taskProgress.getProcessedCount();
                
                // 处理当前页的用户（并发执行）
                processUserBatch(taskId, request, userPage.getData());

                lastId = userPage.getData().get(userPage.getData().size() -1).getId();
                pageNumber++;
//                hasMore = userPage.hasNext();

                // 更新处理进度 - 基于实际处理的用户数量
                long actualProcessed = taskProgress.getSuccessCount() + taskProgress.getFailedCount();
                taskProgress.setProcessedCount(Math.min(actualProcessed, totalUserCount));
                
                // 输出进度信息
                if (pageNumber % 10 == 0) { // 每10页输出一次进度
                    double progressPercent = totalUserCount > 0 ? (double) actualProcessed / totalUserCount * 100 : 0;
//                    log.info("任务进度 - taskId: {}, 页数: {}, 已处理: {}/{}, 进度: {:.2f}%, 成功: {}, 失败: {}",
//                            taskId, pageNumber - 1, actualProcessed, totalUserCount, progressPercent,
//                            taskProgress.getSuccessCount(), taskProgress.getFailedCount());
                }
            }

            // 任务完成
            if ("RUNNING".equals(taskProgress.getStatus())) {
                taskProgress.setStatus("COMPLETED");
                taskProgress.setCurrentStep("任务执行完成");
                taskProgress.setEndTime(LocalDateTime.now().format(DATE_TIME_FORMATTER));
//                log.info("预清零任务执行完成，taskId：{}", taskId);
            }

        } catch (Exception e) {
//            log.warn("执行预清零任务失败，taskId：{}", taskId, e);
            taskProgress.setStatus("FAILED");
            taskProgress.setCurrentStep("任务执行失败");
            taskProgress.setErrorMessage(e.getMessage());
            taskProgress.setEndTime(LocalDateTime.now().format(DATE_TIME_FORMATTER));
        }
    }

    /**
     * 处理用户批次 - 并发版本
     */
    private void processUserBatch(String taskId, PreClearEnergyRequest request, List<HJUserEnergy> userList) {
        TaskProgress taskProgress = taskProgressMap.get(taskId);
        
        if (userList == null || userList.isEmpty()) {
            return;
        }

        // 将用户列表分成更小的批次进行并发处理
        List<List<HJUserEnergy>> batches = splitIntoBatches(userList, CONCURRENT_BATCH_SIZE);
        List<CompletableFuture<Void>> futures = new ArrayList<>();

        for (List<HJUserEnergy> batch : batches) {
            CompletableFuture<Void> future = CompletableFuture.runAsync(() -> {
                processBatchConcurrently(taskId, request, batch);
            }, preClearEnergyExecutor);
            
            futures.add(future);
        }

        // 等待所有批次处理完成，并处理异常
        try {
            CompletableFuture<Void> allFutures = CompletableFuture.allOf(futures.toArray(new CompletableFuture[0]));
            
            // 设置超时时间，避免无限等待
            allFutures.get(30, java.util.concurrent.TimeUnit.MINUTES);
            
        } catch (java.util.concurrent.TimeoutException e) {
//            log.warn("处理用户批次超时，taskId：{}", taskId, e);
            taskProgress.setErrorMessage("处理超时，可能存在性能问题");
            // 取消未完成的任务
            futures.forEach(future -> future.cancel(true));
        } catch (java.util.concurrent.ExecutionException e) {
//            log.warn("并发处理用户批次执行失败，taskId：{}", taskId, e);
            Throwable cause = e.getCause();
            taskProgress.setErrorMessage("执行失败：" + (cause != null ? cause.getMessage() : e.getMessage()));
        } catch (Exception e) {
//            log.warn("并发处理用户批次失败，taskId：{}", taskId, e);
            taskProgress.setErrorMessage("并发处理失败：" + e.getMessage());
        }
    }

    /**
     * 将列表分割成指定大小的批次
     */
    private List<List<HJUserEnergy>> splitIntoBatches(List<HJUserEnergy> userList, int batchSize) {
        List<List<HJUserEnergy>> batches = new ArrayList<>();
        for (int i = 0; i < userList.size(); i += batchSize) {
            int endIndex = Math.min(i + batchSize, userList.size());
            batches.add(userList.subList(i, endIndex));
        }
        return batches;
    }

    /**
     * 并发处理单个批次
     */
    private void processBatchConcurrently(String taskId, PreClearEnergyRequest request, List<HJUserEnergy> batch) {
        TaskProgress taskProgress = taskProgressMap.get(taskId);
        
        if (taskProgress == null) {
//            log.warn("任务进度对象不存在，taskId：{}", taskId);
            return;
        }

        for (HJUserEnergy user : batch) {
            // 检查任务状态，如果不是运行中则停止处理
            if (!"RUNNING".equals(taskProgress.getStatus()) || "STOPPING".equals(taskProgress.getStatus())) {
//                log.info("任务状态已变更为非运行状态，停止处理，taskId：{}, status：{}", taskId, taskProgress.getStatus());
                break;
            }

            // 检查线程中断状态
            if (Thread.currentThread().isInterrupted()) {
//                log.info("线程被中断，停止处理用户数据，taskId：{}", taskId);
                break;
            }

            try {
                processUser(request, user);
                taskProgress.incrementSuccessCount();
            } catch (Exception e) {
//                log.warn("处理用户失败，userId：{}, mallId：{}, error：{}", user.getUserId(), user.getMallid(), e.getMessage(), e);
                taskProgress.incrementFailedCount();
                
                // 如果失败率过高，考虑暂停任务
                long totalProcessed = taskProgress.getSuccessCount() + taskProgress.getFailedCount();
                if (totalProcessed > 100 && taskProgress.getFailedCount() * 100.0 / totalProcessed > 50) {
//                    log.warn("任务失败率过高（{}%），建议检查系统状态，taskId：{}",
//                            taskProgress.getFailedCount() * 100.0 / totalProcessed, taskId);
                }
            }
        }
    }

    /**
     * 处理单个用户
     */
    private void processUser(PreClearEnergyRequest request, HJUserEnergy user) {
        // 检查是否已存在记录
        boolean exists = preClearEnergyRepository.existsByUserIdAndClearYear(
                user.getMallid(), user.getUserId(), request.getClearYear());

        if (exists) {
//            log.debug("用户{}已存在预清零记录，跳过处理", user.getUserId());
            return;
        }

        // 统计用户绿能收入和支出
        EnergyStatistics statistics = calculateUserEnergyStatistics(user.getMallid(), user.getUserId(), request);

        // 计算预清零绿能
        long preClearEnergy = statistics.getTotalIncome() - Math.abs(statistics.getTotalExpense());

        if (preClearEnergy > 0) {
            // 创建预清零记录
            HJPreClearEnergy preClearRecord = createPreClearRecord(user, request, statistics, preClearEnergy);
            preClearEnergyRepository.saveEntity(preClearRecord);
            // log.debug("用户{}需要清零绿能：{}", user.getUserId(), preClearEnergy);
        }
    }

    /**
     * 计算用户绿能统计
     */
    private EnergyStatistics calculateUserEnergyStatistics(Long mallId, Long userId, PreClearEnergyRequest request) {
        // 解析结束时间
        LocalDateTime energyEndTime = LocalDateTime.parse(request.getEnergyEndDate() + " 23:59:59",
                DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        LocalDateTime consumeEndTime = LocalDateTime.parse(request.getConsumeEndDate() + " 23:59:59",
                DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));

        // 查询用户的所有绿能明细记录到内存中
        Query energyEndQuery = new Query(Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId)
                .and(DBConsts.CREATE_TIME).lte(energyEndTime)
                .and("EnergyValue").gt(0)
                .and(DBConsts.IS_DEL).is(false));
        
        List<HJGreenEnergyDetail> incomeDetails = greenEnergyDetailRepository.query(energyEndQuery);// mongoTemplate.find(energyEndQuery, HJGreenEnergyDetail.class);

        // 在内存中进行统计计算
        long totalIncome = incomeDetails.stream().mapToInt(HJGreenEnergyDetail::getEnergyValue).sum();

          // 查询用户的所有绿能明细记录到内存中
          Query consumeEndQuery = new Query(Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId)
                .and(DBConsts.CREATE_TIME).lte(consumeEndTime)
                .and("EnergyValue").lt(0)
                .and(DBConsts.IS_DEL).is(false));
  
        List<HJGreenEnergyDetail> consumeDetails = greenEnergyDetailRepository.query(consumeEndQuery);// mongoTemplate.find(consumeEndQuery, HJGreenEnergyDetail.class);

        long totalExpense = consumeDetails.stream().mapToInt(HJGreenEnergyDetail::getEnergyValue).sum();;

        return new EnergyStatistics(totalIncome, totalExpense);
    }

    /**
     * 创建预清零记录
     */
    private HJPreClearEnergy createPreClearRecord(HJUserEnergy user, PreClearEnergyRequest request, 
                                                  EnergyStatistics statistics, long preClearEnergy) {
        HJPreClearEnergy record = HJPreClearEnergy.CreateEntity(HJPreClearEnergy.class);
        record.setClearYear(request.getClearYear());
        // record.setEnergyStartDate(request.getEnergyStartDate());
        record.setEnergyEndDate(request.getEnergyEndDate());
        record.setConsumeEndDate(request.getConsumeEndDate());
        record.setUserId(user.getUserId());
        record.setMobile(user.getMobile());
        // record.setNickName(user.getNickName());
        record.setMallid(user.getMallid());
        record.setPreClearEnergyValue(preClearEnergy);
        record.setTotalIncomeEnergy(statistics.getTotalIncome());
        record.setTotalExpenseEnergy(Math.abs(statistics.getTotalExpense()));
        record.setStatus(1); // 待清零
        record.setCreateTime(LocalDateTime.now());
        record.setUpdateTime(LocalDateTime.now());

        return record;
    }

    /**
     * 统计有剩余绿能的用户数量
     */
    private long countUsersWithRemainingEnergy() {
        Criteria query = Criteria.where("RemainingEnergyValue").gt(0).and(DBConsts.IS_DEL).is(false);
        return userEnergyRepository.count(query);// mongoTemplate.count(query, HJUserEnergy.class);
    }

    /**
     * 统计待清零的用户数量
     */
    private long countPreClearUsersWithEnergy(Integer clearYear) {
        Criteria criteria = Criteria.where("ClearYear").is(clearYear)
//                .and("Status").is(1) // 1-待清零
                .and(DBConsts.IS_DEL).is(false);
        return preClearEnergyRepository.count(criteria);// mongoTemplate.count(query, HJUserEnergy.class);
    }


    /**
     * 转换为导出项
     */
    private PreClearEnergyExportResponse.PreClearEnergyExportItem convertToExportItem(HJPreClearEnergy record) {
        PreClearEnergyExportResponse.PreClearEnergyExportItem item = 
                new PreClearEnergyExportResponse.PreClearEnergyExportItem();
        item.setUserId(record.getUserId());
        item.setMobile(record.getMobile());
        item.setPreClearEnergyValue(record.getPreClearEnergyValue());
        item.setCreateTime(record.getCreateTime() != null ? 
                record.getCreateTime().format(DATE_TIME_FORMATTER) : "");
        return item;
    }

    /**
     * 生成任务ID
     */
    private String generateTaskId() {
        return "PRECLEAR_" + System.currentTimeMillis() + "_" + 
               (int) (Math.random() * 1000);
    }

    /**
     * 任务进度内部类
     */
    private static class TaskProgress {
        private String taskId;
        private String status;
        private String currentStep;
        private Long totalCount = 0L;
        private final AtomicLong processedCount = new AtomicLong(0);
        private final AtomicLong successCount = new AtomicLong(0);
        private final AtomicLong failedCount = new AtomicLong(0);
        private String startTime;
        private String endTime;
        private Integer clearYear;
        private String clearCycle;
        private String errorMessage;

        // Getters and Setters
        public String getTaskId() { return taskId; }
        public void setTaskId(String taskId) { this.taskId = taskId; }
        public String getStatus() { return status; }
        public void setStatus(String status) { this.status = status; }
        public String getCurrentStep() { return currentStep; }
        public void setCurrentStep(String currentStep) { this.currentStep = currentStep; }
        public Long getTotalCount() { return totalCount; }
        public void setTotalCount(Long totalCount) { this.totalCount = totalCount; }
        public Long getProcessedCount() { return processedCount.get(); }
        public void setProcessedCount(Long count) { this.processedCount.set(count); }
        public Long getSuccessCount() { return successCount.get(); }
        public void incrementSuccessCount() { this.successCount.incrementAndGet(); }
        public Long getFailedCount() { return failedCount.get(); }
        public void incrementFailedCount() { this.failedCount.incrementAndGet(); }
        public String getStartTime() { return startTime; }
        public void setStartTime(String startTime) { this.startTime = startTime; }
        public String getEndTime() { return endTime; }
        public void setEndTime(String endTime) { this.endTime = endTime; }
        public Integer getClearYear() { return clearYear; }
        public void setClearYear(Integer clearYear) { this.clearYear = clearYear; }
        public String getClearCycle() { return clearCycle; }
        public void setClearCycle(String clearCycle) { this.clearCycle = clearCycle; }
        public String getErrorMessage() { return errorMessage; }
        public void setErrorMessage(String errorMessage) { this.errorMessage = errorMessage; }
    }

    /**
     * 绿能统计内部类
     */
    private static class EnergyStatistics {
        private final long totalIncome;
        private final long totalExpense;

        public EnergyStatistics(long totalIncome, long totalExpense) {
            this.totalIncome = totalIncome;
            this.totalExpense = totalExpense;
        }

        public long getTotalIncome() { return totalIncome; }
        public long getTotalExpense() { return totalExpense; }
    }


    //region 实际清零任务

    /**
     * 重新计算预清零绿能值
     * 对已经完成预清零计算的用户，重新计算最新的待清零绿能值，并进行清零操作
     */
    @Transactional(rollbackFor = Exception.class)
    public BizResult<ReCalculatePreClearEnergyResponse> reCalculatePreClearEnergy(ReCalculatePreClearEnergyRequest request) {
        try {
            // 参数验证
            if (request.getMallID() == null) {
                return BizResultUtil.fail("商场ID不能为空");
            }
            if (request.getClearYear() == null) {
                return BizResultUtil.fail("清零年度不能为空");
            }
            if (request.getConsumeEndDate() == null) {
                return BizResultUtil.fail("消费统计截止日期不能为空");
            }

            // 生成任务ID
            String taskId = generateTaskId();

            // 初始化任务进度
            TaskProgress taskProgress = new TaskProgress();
            taskProgress.setTaskId(taskId);
            taskProgress.setStatus("RUNNING");
            taskProgress.setStartTime(LocalDateTime.now().format(DATE_TIME_FORMATTER));
            taskProgress.setClearYear(request.getClearYear());
            taskProgress.setCurrentStep(request.isResetEnergy() ? "初始化绿能清零重新【计算】加【执行】任务" : "初始化绿能清零重新计算任务");

            taskProgressMap.put(taskId, taskProgress);

            // 异步执行重新计算任务
            asyncService.asyncDo(() -> {
                executeReCalculateTaskAsync(taskId, request);
            });

            // 构建响应
            ReCalculatePreClearEnergyResponse response = new ReCalculatePreClearEnergyResponse();
            response.setTaskId(taskId);
            response.setStatus(1); // 处理中

            return BizResultUtil.success(response);

        } catch (BizException e) {
            return BizResultUtil.fail(e.getMessage());
        } catch (Exception e) {
            return BizResultUtil.fail("启动重新计算任务失败：" + e.getMessage());
        }
    }


    /**
     * 异步执行清零重新计算任务
     */
    private void executeReCalculateTaskAsync(String taskId, ReCalculatePreClearEnergyRequest request) {
        TaskProgress taskProgress = taskProgressMap.get(taskId);
        try {

            // 第一步：统计总数
            taskProgress.setCurrentStep("统计待清零用户总数");
            long totalPreClearUserCount = countPreClearUsersWithEnergy(request.getClearYear());
            taskProgress.setTotalCount(totalPreClearUserCount);

            if (totalPreClearUserCount == 0) {
                taskProgress.setStatus("COMPLETED");
                taskProgress.setCurrentStep("没有需要处理的待清零用户");
                taskProgress.setEndTime(LocalDateTime.now().format(DATE_TIME_FORMATTER));
                return;
            }

            // 第二步：分页处理用户数据
            taskProgress.setCurrentStep("分页处理待清零用户数据");
            long pageNumber = 1;
            Long lastId = null;
            boolean hasMore = true;

            while (hasMore && "RUNNING".equals(taskProgress.getStatus()) && !"STOPPING".equals(taskProgress.getStatus())) {
                Pager<HJPreClearEnergy> preClearUserPage = preClearEnergyRepository.getPreClearUsersWithEnergy(lastId, request.getClearYear(), PAGE_SIZE);

                if (preClearUserPage == null || preClearUserPage.getData().isEmpty()) {
                    hasMore = false;
                    continue;
                }

                // 处理当前页的待清零用户（并发执行）
                processPreClearUserBatch(taskId, request, preClearUserPage.getData());

                lastId = preClearUserPage.getData().get(preClearUserPage.getData().size() -1).getId();
                pageNumber++;

                // 更新处理进度 - 基于实际处理的用户数量
                long actualProcessed = taskProgress.getSuccessCount() + taskProgress.getFailedCount();
                taskProgress.setProcessedCount(Math.min(actualProcessed, totalPreClearUserCount));

                // 输出进度信息
                if (pageNumber % 10 == 0) { // 每10页输出一次进度
                    double progressPercent = totalPreClearUserCount > 0 ? (double) actualProcessed / totalPreClearUserCount * 100 : 0;
                }
            }


            // 任务完成
            if ("RUNNING".equals(taskProgress.getStatus())) {
                taskProgress.setStatus("COMPLETED");
                taskProgress.setCurrentStep("任务执行完成");
                taskProgress.setEndTime(LocalDateTime.now().format(DATE_TIME_FORMATTER));
            }

        } catch (Exception e) {
            taskProgress.setStatus("FAILED");
            taskProgress.setCurrentStep("重新计算任务执行失败");
            taskProgress.setErrorMessage(e.getMessage());
            taskProgress.setEndTime(LocalDateTime.now().format(DATE_TIME_FORMATTER));
        }
    }

    /**
     * 处理待清零用户批次 - 并发版本
     */
    private void processPreClearUserBatch(String taskId, ReCalculatePreClearEnergyRequest request, List<HJPreClearEnergy> preClearUserList) {
        TaskProgress taskProgress = taskProgressMap.get(taskId);

        if (preClearUserList == null || preClearUserList.isEmpty()) {
            return;
        }

        // 将用户列表分成更小的批次进行并发处理
        List<List<HJPreClearEnergy>> batches = new ArrayList<>();
        for (int i = 0; i < preClearUserList.size(); i += CONCURRENT_BATCH_SIZE) {
            int endIndex = Math.min(i + CONCURRENT_BATCH_SIZE, preClearUserList.size());
            batches.add(preClearUserList.subList(i, endIndex));
        }

        List<CompletableFuture<Void>> futures = new ArrayList<>();

        for (List<HJPreClearEnergy> batch : batches) {
            CompletableFuture<Void> future = CompletableFuture.runAsync(() -> {
                processBatchPreClearConcurrently(taskId, request, batch);
            }, preClearEnergyExecutor);

            futures.add(future);
        }

        // 等待所有批次处理完成，并处理异常
        try {
            CompletableFuture<Void> allFutures = CompletableFuture.allOf(futures.toArray(new CompletableFuture[0]));
            // 设置超时时间，避免无限等待
            allFutures.get(30, java.util.concurrent.TimeUnit.MINUTES);

        } catch (java.util.concurrent.TimeoutException e) {
            taskProgress.setErrorMessage("处理超时，可能存在性能问题");
            // 取消未完成的任务
            futures.forEach(future -> future.cancel(true));
        } catch (java.util.concurrent.ExecutionException e) {
            Throwable cause = e.getCause();
            taskProgress.setErrorMessage("执行失败：" + (cause != null ? cause.getMessage() : e.getMessage()));
        } catch (Exception e) {
            taskProgress.setErrorMessage("并发处理失败：" + e.getMessage());
        }
    }

    /**
     * 并发处理单个批次
     */
    private void processBatchPreClearConcurrently(String taskId, ReCalculatePreClearEnergyRequest request, List<HJPreClearEnergy> batch) {
        TaskProgress taskProgress = taskProgressMap.get(taskId);
        if (taskProgress == null) {
            return;
        }
        for (HJPreClearEnergy user : batch) {
            // 检查任务状态，如果不是运行中则停止处理
            if (!"RUNNING".equals(taskProgress.getStatus()) || "STOPPING".equals(taskProgress.getStatus())) {
                break;
            }
            // 检查线程中断状态
            if (Thread.currentThread().isInterrupted()) {
                break;
            }
            //不是待清零
            if(user.getStatus() != 1){
                continue;
            }
            try {
                processPreClearUser(request, user);
                taskProgress.incrementSuccessCount();
            } catch (Exception e) {
                taskProgress.incrementFailedCount();
            }
        }
    }

    /**
     * 处理单个用户
     */
    private void processPreClearUser(ReCalculatePreClearEnergyRequest request, HJPreClearEnergy user) {

        // 重新统计用户绿能支出
        LocalDateTime consumeEndTime = LocalDateTime.parse(request.getConsumeEndDate() + " 23:59:59",
                DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));

        Query consumeEndQuery = new Query(Criteria.where(DBConsts.MAll_ID).is(user.getMallid())
                .and("UserId").is(user.getUserId())
                .and(DBConsts.CREATE_TIME).lte(consumeEndTime)
                .and("EnergyValue").lt(0)
                .and("TaskClassification").ne(TaskClassificationEnum.CLEAR.getCode()) //非清零记录
                .and(DBConsts.IS_DEL).is(false));

        List<HJGreenEnergyDetail> consumeDetails = greenEnergyDetailRepository.query(consumeEndQuery);// mongoTemplate.find(consumeEndQuery, HJGreenEnergyDetail.class);

        //实际消费绿能
        long totalExpense = consumeDetails.stream().mapToInt(HJGreenEnergyDetail::getEnergyValue).sum();
        // 计算实际待清零绿能
        long newPreClearEnergy = user.getTotalIncomeEnergy() - Math.abs(totalExpense);

        // 如果新的预清零值大于0，执行实际清零操作并生成绿能明细
        if (newPreClearEnergy > 0) {
            if(request.isResetEnergy()){
                executeActualClearAndCreateDetail(user, totalExpense, newPreClearEnergy, request.getConsumeEndDate());
            }else{
                updateRestPreClearRecord(user, totalExpense, newPreClearEnergy, request.getConsumeEndDate());
            }
        }else{
            //更新预清零记录 无待清零绿能，无需处理
            updatePreClearRecord(user, totalExpense, newPreClearEnergy, request.getConsumeEndDate());
        }
    }


    /**
     * 更新预清零记录 无需清零
     */
    @Transactional(rollbackFor = Exception.class)
    private void updatePreClearRecord(HJPreClearEnergy record, long totalExpense, long newPreClearEnergy, String consumeEndDate) {
        HJPreClearEnergy dbRecord = record.CreateEntity();
        dbRecord.setClearEnergyValue(newPreClearEnergy); // 实际清零绿能
        dbRecord.setTotalExpenseEnergy(Math.abs(totalExpense));
        dbRecord.setConsumeEndDate(consumeEndDate);
        dbRecord.setUpdateTime(LocalDateTime.now());
        dbRecord.setStatus(0); // 无需处理
        preClearEnergyRepository.saveEntity(dbRecord);
    }

    /**
     * 更新预清零记录 - 待清零
     */
    @Transactional(rollbackFor = Exception.class)
    private void updateRestPreClearRecord(HJPreClearEnergy record, long totalExpense, long newPreClearEnergy, String consumeEndDate) {
        HJPreClearEnergy dbRecord = record.CreateEntity();
        dbRecord.setPreClearEnergyValue(newPreClearEnergy); // 待清零 绿能
        dbRecord.setTotalExpenseEnergy(Math.abs(totalExpense)); //指定周期内 消耗绿能值
        dbRecord.setConsumeEndDate(consumeEndDate);
        dbRecord.setUpdateTime(LocalDateTime.now());
        dbRecord.setStatus(1); // 待清零
        preClearEnergyRepository.saveEntity(dbRecord);
    }


    /**
     * 执行实际清零操作并生成绿能明细
     */
    @Transactional(rollbackFor = Exception.class)
    private void executeActualClearAndCreateDetail(HJPreClearEnergy record, long totalExpense, long clearEnergy, String consumeEndDate) {
        try {
            // 1. 更新用户绿能余额
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(record.getMallid())
                    .and("UserId").is(record.getUserId())
                    .and(DBConsts.IS_DEL).is(false);
            HJUserEnergy userEnergy = userEnergyRepository.queryOne(criteria);
            if (userEnergy != null) {
                long newClearEnergy = Math.min(userEnergy.getRemainingEnergyValue(), clearEnergy);
                userEnergyRepository.modifyGreenEnergy(userEnergy.getId(), -(int)newClearEnergy);
            } else {
                throw new BizException("用户绿能账户不存在，userId: " + record.getUserId());
            }

            // 2. 生成绿能明细记录（负值表示清零）
            HJGreenEnergyDetail detail = HJGreenEnergyDetail.CreateEntity(HJGreenEnergyDetail.class);
            detail.setMallid(record.getMallid());
            detail.setUserId(record.getUserId());
            detail.setMobile(record.getMobile());
            detail.setEnergyValue(-(int)clearEnergy); // 负值表示清零
            detail.setTaskClassification(TaskClassificationEnum.CLEAR.getCode()); // 清零任务分类
            detail.setTaskNo("C" + record.getClearYear());
            detail.setTaskName("绿能清零");
//            detail.setTaskDesc("年度绿能清零操作，清零绿能值：" + clearEnergy);
            detail.setCreateTime(LocalDateTime.now());
            detail.setUpdateTime(LocalDateTime.now());

            greenEnergyDetailRepository.saveEntity(detail);

            // 更新 清零 记录表
            HJPreClearEnergy dbRecord = record.CreateEntity();
            dbRecord.setClearEnergyValue(clearEnergy); // 实际清零绿能
            dbRecord.setTotalExpenseEnergy(Math.abs(totalExpense));
            dbRecord.setConsumeEndDate(consumeEndDate);
            dbRecord.setUpdateTime(LocalDateTime.now());
            dbRecord.setStatus(2); // 已清零
            dbRecord.setClearTime(dbRecord.getUpdateTime());

            preClearEnergyRepository.saveEntity(dbRecord);


        } catch (Exception e) {
            throw new BizException("执行清零操作失败，userId: " + record.getUserId() + ", error: " + e.getMessage());
        }
    }
    //endregion

}