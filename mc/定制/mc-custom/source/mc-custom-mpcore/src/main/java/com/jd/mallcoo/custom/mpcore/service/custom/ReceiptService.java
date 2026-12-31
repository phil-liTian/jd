package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.date.DateTime;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.common.utils.mqconfig.MqMessageUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.comm.SearchUserRequest;
import com.jd.mallcoo.custom.mp.contract.dto.receipt.ReceiptListExportDto;
import com.jd.mallcoo.custom.mp.contract.request.receipt.*;
import com.jd.mallcoo.custom.mp.contract.response.receipt.*;
import com.jd.mallcoo.custom.mp.contract.response.receipt.model.ConditionOperatorDto;
import com.jd.mallcoo.custom.mpcore.client.imssend3.Imssend3Client;
import com.jd.mallcoo.custom.mpcore.client.imssend3.dto.*;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetShopInfoRequest;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.ResponseModel;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.ShopInfoModel;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetMallCardResponse;
import com.jd.mallcoo.custom.mpcore.client.user.dto.SpendConsumeRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.UserCModel;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.mpcore.repository.mongo.custom.receipt.ReceiptClassifyRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.custom.receipt.ReceiptConciergeRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.custom.receipt.ReceiptGlobalConfigRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.receipt.ConsumptionReceiptRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.receipt.ReceiptActivityRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.receipt.ReceiptPointsStatisticsRepository;
import com.jd.mallcoo.custom.mpcore.service.RedisUtils;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.CommonUploadUtil;
import com.jd.mallcoo.custom.mpcore.utils.ExcelUtil;
import com.jd.mallcoo.custom.mpcore.utils.RuleEngine;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.receipt.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.receipt.model.ConditionOperator;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.DigestUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.Period;
import java.time.format.DateTimeFormatter;
import java.time.temporal.WeekFields;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 小票录入服务层
 */
@Service
public class ReceiptService extends ServiceBase {

    // 锁相关常量
    private static final long LOCK_WAIT_TIME = 1L;
    private static final long LOCK_LEASE_TIME = 3000L;
    private static final long BATCH_LOCK_LEASE_TIME = 5000L;

    @Autowired
    private ReceiptActivityRepository receiptRepository;
    @Autowired
    private ReceiptConciergeRepository receiptConciergeRepository;
    @Autowired
    private ConsumptionReceiptRepository consumptionReceiptRepository;

    @Autowired
    private ReceiptDuplicationValidator duplicationValidator;

    @Autowired
    private ReceiptPointsStatisticsRepository receiptPointsStatisticsRepository;
    @Autowired
    private ReceiptGlobalConfigRepository receiptGlobalConfigRepository;
    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private ReceiptClassifyRepository receiptClassifyRepository;
    @Autowired
    private CommonUploadUtil commonUploadUtil;

    @Resource
    private MqMessageUtil mqMessageUtil;

    @Autowired
    private MallClient mallClient;

    @Autowired
    private Imssend3Client imssend3Client;

    /**
     * 删除保存失败的消费小票
     * 只能删除状态为"保存失败"(status=0)的消费小票
     */
    public Boolean deleteFailedReceipt(BaseIdRequest request) {
        ConsumptionReceipt receipt = consumptionReceiptRepository.queryByIdAndMallId(request.getId(), request.getMallID());
        if (receipt == null) {
            throw new BizException("消费小票不存在");
        }

        // 检查小票状态，只能删除保存失败的小票(status=0)
        if (receipt.getStatus() != 0) {
            throw new BizException("只能删除保存失败的消费小票");
        }

        // 主从小票删除逻辑处理
        if (receipt.isHasMasterReceipt() && receipt.getInventoryLocked() > 0) {
            // 删除主小票：将主小票身份转移到剩余从小票中的首个，按剩余合并总额重算库存，差值返还活动
            handleMasterReceiptDeletion(receipt, request.getMallID());
        } else if (!receipt.isHasMasterReceipt()) {
            // 删除从小票：本身 inventoryLocked=0，锁定库存在主小票上，需重算主小票库存并返还差值
            handleSlaveReceiptDeletion(receipt, request.getMallID());
        } else if (receipt.getInventoryLocked() > 0) {
            // 兜底：非主非从但持有库存（历史数据），直接返还
            returnInventoryToActivity(receipt);
        }

        //标记 删除小票
        ConsumptionReceipt dbReceipt = receipt.CreateEntity();
        dbReceipt.setIsDel(true);
        defaualVal(dbReceipt);
        consumptionReceiptRepository.updateById(dbReceipt);

        //todo 更新店铺统计数据; 删除小票 还原商户统计
        if(receipt.getStatus() != 2 && receipt.getStatus() != 3){
            incrementReceiptStatistics(receipt, -1);
        }

        return true;
    }

    /**
     * 商户 统计值 更新
     * 仅处理 小票删除 还原统计值
     */
    private void incrementReceiptStatistics(ConsumptionReceipt receipt, int increment){

        //查询当前 批次ID 下 相同商户的小票数量； == 0 表示是当前商户已无小票，还原统计数
        Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(receipt.getMallid())
                .and("enterId").is(receipt.getEnterId())
                .and("consumptionStoreId").is(receipt.getConsumptionStoreId());
        long receiptCount = consumptionReceiptRepository.count(whereCriteria);
        if(receiptCount == 0){
            receiptPointsStatisticsRepository.incrementStatistics(
                    receipt.getMallid(), receipt.getConsumptionStoreId(), receipt.getReceiptActivityId(), receipt.getConsumptionTime().toLocalDate()
                    , increment);
        }
    }

    /**
     * 处理主小票删除时的库存转移逻辑
     */
    private void handleMasterReceiptDeletion(ConsumptionReceipt masterReceipt, Long mallID) {
        var stock_lock_key = "receipt_activity_stock_lock:" + mallID + "_" + masterReceipt.getReceiptActivityId();
        var stock_lock = redisTemplate.getLock(stock_lock_key, LOCK_WAIT_TIME, LOCK_LEASE_TIME);
        if (!Boolean.TRUE.equals(stock_lock)) {
            logger.warn("主小票删除获取库存锁失败，ActivityId: {}, ReceiptId: {}",
                    masterReceipt.getReceiptActivityId(), masterReceipt.getId());
            return;
        }
        try {
            // 查找同活动同批次的从小票
            List<ConsumptionReceipt> slaveReceipts = findSlaveReceiptsByActivity(
                masterReceipt.getReceiptActivityId(),
                masterReceipt.getEnterId(),
                mallID,
                masterReceipt.getId()
            );

            if (!slaveReceipts.isEmpty()) {
                // 将第一个从小票提升为主小票
                ConsumptionReceipt newMasterReceipt = slaveReceipts.get(0);
                ConsumptionReceipt updateEntity = newMasterReceipt.CreateEntity();
                updateEntity.setHasMasterReceipt(true);

                // 新库存 = 按剩余小票合并总额重算（单笔每满时）；否则沿用主小票原库存
                int newInventoryLocked = recalcInventoryForDeletion(masterReceipt, slaveReceipts, mallID);
                updateEntity.setInventoryLocked(newInventoryLocked);

                // 返还差值（旧主小票已锁定 - 新主小票需锁定）到活动库存
                int stockDiff = masterReceipt.getInventoryLocked() - newInventoryLocked;
                if (stockDiff > 0) {
                    receiptRepository.incrementRemainCount(masterReceipt.getReceiptActivityId(), stockDiff);
                    logger.info("主小票删除返还多余库存，ActivityId: {}, 返还: {}",
                            masterReceipt.getReceiptActivityId(), stockDiff);
                }
                defaualVal(updateEntity);
                consumptionReceiptRepository.updateById(updateEntity);

                logger.info("主小票删除，库存已转移：原主小票ID: {}, 新主小票ID: {}, 原库存: {}, 新库存: {}",
                    masterReceipt.getId(), newMasterReceipt.getId(),
                    masterReceipt.getInventoryLocked(), newInventoryLocked);
            } else {
                // 没有从小票，直接返还库存到活动
                returnInventoryToActivity(masterReceipt);
            }
        } catch (Exception e) {
            logger.warn("处理主小票删除时的库存转移失败，主小票ID: {}, 错误: {}",
                masterReceipt.getId(), e.getMessage(), e);
            // 失败时直接返还库存
            // returnInventoryToActivity(masterReceipt);
        } finally {
            redisTemplate.releaseLock(stock_lock_key);
        }
    }

    /**
     * 主小票被删时按剩余小票的合并总额重算应持有库存。
     * 单笔每满：库存 = floor(sum(剩余小票营销金额)/每满金额)。
     * 非单笔每满：沿用主小票原库存（通常为 1）。
     */
    private int recalcInventoryForDeletion(ConsumptionReceipt masterReceipt,
                                           List<ConsumptionReceipt> remainingReceipts, Long mallID) {
        try {
            ReceiptActivity activity = receiptRepository.queryByIdAndMallId(
                    masterReceipt.getReceiptActivityId(), mallID);
            if (activity == null) {
                return masterReceipt.getInventoryLocked();
            }
            GetReceiptPlanListRequest planRequest = new GetReceiptPlanListRequest();
            planRequest.setMallID(mallID);
            planRequest.setActivityNumber(String.valueOf(activity.getId()));
            var ruleResult = getReceiptPlanList(planRequest);
            boolean isEveryFullRule = ruleResult != null && StringUtils.isNotEmpty(ruleResult.getEventRuleValue());
            if (!isEveryFullRule) {
                return masterReceipt.getInventoryLocked();
            }
            BigDecimal everyAmount;
            try {
                everyAmount = new BigDecimal(ruleResult.getEventRuleValue());
            } catch (Exception e) {
                return masterReceipt.getInventoryLocked();
            }
            if (everyAmount.compareTo(BigDecimal.ZERO) <= 0) {
                return masterReceipt.getInventoryLocked();
            }
            long totalLong = remainingReceipts.stream()
                    .filter(r -> r.getMarketingAmountLong() != null)
                    .mapToLong(ConsumptionReceipt::getMarketingAmountLong)
                    .sum();
            BigDecimal mergedTotal = BigDecimal.valueOf(totalLong)
                    .divide(new BigDecimal(100), 2, RoundingMode.HALF_UP);
            return mergedTotal.divide(everyAmount, 0, RoundingMode.DOWN).intValue();
        } catch (Exception e) {
            logger.warn("重算主小票删除后库存失败，沿用原库存，ActivityId: {}, 错误: {}",
                    masterReceipt.getReceiptActivityId(), e.getMessage(), e);
            return masterReceipt.getInventoryLocked();
        }
    }

    /**
     * 处理从小票删除时主小票库存重算与活动库存返还。
     * 单笔每满：主小票 inventoryLocked = floor(sum(剩余小票营销金额)/每满金额)，差值返还活动。
     * 非单笔每满：从小票删除不影响主小票（主小票固定 1 库存）。
     */
    private void handleSlaveReceiptDeletion(ConsumptionReceipt slaveReceipt, Long mallID) {
        var stock_lock_key = "receipt_activity_stock_lock:" + mallID + "_" + slaveReceipt.getReceiptActivityId();
        var stock_lock = redisTemplate.getLock(stock_lock_key, LOCK_WAIT_TIME, LOCK_LEASE_TIME);
        if (!Boolean.TRUE.equals(stock_lock)) {
            logger.warn("从小票删除获取库存锁失败，ActivityId: {}, ReceiptId: {}",
                    slaveReceipt.getReceiptActivityId(), slaveReceipt.getId());
            return;
        }
        try {
            ReceiptActivity activity = receiptRepository.queryByIdAndMallId(
                    slaveReceipt.getReceiptActivityId(), mallID);
            if (activity == null) {
                return;
            }
            // 判定是否单笔每满规则
            GetReceiptPlanListRequest planRequest = new GetReceiptPlanListRequest();
            planRequest.setMallID(mallID);
            planRequest.setActivityNumber(String.valueOf(activity.getId()));
            var ruleResult = getReceiptPlanList(planRequest);
            boolean isEveryFullRule = ruleResult != null && StringUtils.isNotEmpty(ruleResult.getEventRuleValue());
            if (!isEveryFullRule) {
                // 非单笔每满：从小票不持有库存也不影响主小票，无需处理
                logger.info("从小票删除（非单笔每满），无需重算主小票库存，ReceiptId: {}", slaveReceipt.getId());
                return;
            }
            BigDecimal everyAmount;
            try {
                everyAmount = new BigDecimal(ruleResult.getEventRuleValue());
            } catch (Exception e) {
                return;
            }
            if (everyAmount.compareTo(BigDecimal.ZERO) <= 0) {
                return;
            }
            // 定位主小票
            ConsumptionReceipt masterReceipt = consumptionReceiptRepository.findMasterReceiptByActivity(
                    slaveReceipt.getReceiptActivityId(), slaveReceipt.getEnterId(), mallID);
            if (masterReceipt == null) {
                logger.warn("从小票删除未找到主小票，ActivityId: {}, ReceiptId: {}",
                        slaveReceipt.getReceiptActivityId(), slaveReceipt.getId());
                return;
            }
            // 按剩余小票合并总额重算主小票库存（排除当前被删除的从小票自身）
            int oldStock = masterReceipt.getInventoryLocked();
            int newStock = computeMergedStock(mallID, slaveReceipt.getReceiptActivityId(),
                    slaveReceipt.getEnterId(), everyAmount, BigDecimal.ZERO, slaveReceipt.getId());
            int stockDiff = oldStock - newStock;
            if (stockDiff > 0) {
                boolean ok = receiptRepository.incrementRemainCount(
                        slaveReceipt.getReceiptActivityId(), stockDiff);
                if (!ok) {
                    logger.warn("从小票删除返还活动库存失败，ActivityId: {}, 差值: {}",
                            slaveReceipt.getReceiptActivityId(), stockDiff);
                }
            }
            if (newStock != oldStock) {
                ConsumptionReceipt updateMaster = masterReceipt.CreateEntity();
                updateMaster.setInventoryLocked(newStock);
                defaualVal(updateMaster);
                consumptionReceiptRepository.updateById(updateMaster);
                logger.info("从小票删除重算主小票库存成功，MasterId: {}, 原库存: {}, 新库存: {}, 返还: {}",
                        masterReceipt.getId(), oldStock, newStock, Math.max(stockDiff, 0));
            } else {
                logger.info("从小票删除后主小票库存无变化，MasterId: {}, 库存: {}",
                        masterReceipt.getId(), oldStock);
            }
        } catch (Exception e) {
            logger.warn("处理从小票删除失败，ReceiptId: {}, 错误: {}",
                    slaveReceipt.getId(), e.getMessage(), e);
        } finally {
            redisTemplate.releaseLock(stock_lock_key);
        }
    }

    /**
     * 查找同活动同批次的从小票
     */
    private List<ConsumptionReceipt> findSlaveReceiptsByActivity(Long receiptActivityId, String enterId, Long mallID, Long excludeId) {
        Criteria criteria = Criteria.where("receiptActivityId").is(receiptActivityId)
                .and("enterId").is(enterId)
                .and(DBConsts.MAll_ID).is(mallID)
                .and("hasMasterReceipt").is(false)
                .and(DBConsts.ID).ne(excludeId);

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.ASC, DBConsts.CREATE_TIME));
        return consumptionReceiptRepository.query(criteria, sortFunction);
    }

    /**
     * 返还库存到活动
     */
    private void returnInventoryToActivity(ConsumptionReceipt receipt) {
        if (receipt.getReceiptActivityId() != null && receipt.getInventoryLocked() > 0 && !receipt.getReturnStock()) {
            boolean success = receiptRepository.incrementRemainCount(receipt.getReceiptActivityId(), receipt.getInventoryLocked());
            if (success) {
                ConsumptionReceipt updateEntity = receipt.CreateEntity();
                // updateEntity.setId(receipt.getId());
                updateEntity.setReturnStock(true);
                defaualVal(updateEntity);
                consumptionReceiptRepository.updateById(updateEntity);
                logger.info("库存已返还到活动，小票ID: {}, 活动ID: {}, 返还库存: {}",
                    receipt.getId(), receipt.getReceiptActivityId(), receipt.getInventoryLocked());
            } else {
                logger.warn("返还库存到活动失败，小票ID: {}, 活动ID: {}",
                    receipt.getId(), receipt.getReceiptActivityId());
            }
        }
    }

    /**
     * 保存消费小票
     */
    public Long saveReceipt(SaveReceiptRequest request) {
        logger.info("开始保存消费小票，MallID: {}, UserId: {}, EnterId: {}, ReceiptId: {}",
                request.getMallID(), getCurrUser().getId(), request.getEnterId(), request.getId());
        // 分布式锁。防止并发
        var lock_key = "consumption_receipt_save_lock:" + request.getMallID() + "_" + getCurrUser().getId();
        var lock = redisTemplate.getLock(lock_key, LOCK_WAIT_TIME, LOCK_LEASE_TIME);
        if (!Boolean.TRUE.equals(lock)) {
            logger.warn("获取分布式锁失败，MallID: {}, UserId: {}, EnterId: {}", request.getMallID(), getCurrUser().getId(), request.getEnterId());
            throw new BizException("请勿重复提交");
        }
        try {
            logger.info("成功获取分布式锁: {}", lock_key);

            //region 获取全局配置
            // 构建查询条件
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
            // 查询配置
            ReceiptGlobalConfig globalConfig = receiptGlobalConfigRepository.queryOne(criteria);
            //endregion

            //region 获取小票活动信息
            ReceiptActivity receiptActivity = receiptRepository.queryById(request.getReceiptActivityId());
            if(receiptActivity == null){
                throw new BizException("小票活动不存在");
            }
            //endregion

            //region 获取店铺信息
            GetShopInfoRequest getShopInfoRequest = new GetShopInfoRequest();
            getShopInfoRequest.MallID = request.getMallID();
            getShopInfoRequest.ShopID = request.getConsumptionStoreId();
            ResponseModel<ShopInfoModel> shopInfo_res = mallClient.GetShopInfo(getShopInfoRequest);
            if (shopInfo_res.getCode() != 1 || shopInfo_res.getData() == null){
                throw new BizException("小票商户信息异常");
            }
            //endregion

            // 验证请求参数
            validateReceiptRequest(receiptActivity, request, shopInfo_res.getData(), globalConfig);

            // 验证活动互斥
            validateActivityMutualExclusion(receiptActivity, request);

            // 验证小票重复性
            validateReceiptDuplication(request);

            //region 消费时间限制校验
            // 从第2张小票开始，校验消费时间限制
            validateConsumptionTimeLimit(receiptActivity, request);
            //endregion

            //region获取MA营销条件
            GetReceiptPlanListRequest planRequest = new GetReceiptPlanListRequest();
            planRequest.setMallID(request.getMallID());
            planRequest.setActivityNumber(String.valueOf(receiptActivity.getId()));
            var result = getReceiptPlanList(planRequest);
            if (result == null){
                throw new BizException("所选小票活动未匹配到MA营销计划");
            }
            //营销金额
            BigDecimal marketingAmount = request.getConsumptionAmount(); // 营销金额
            if(receiptActivity.getMarketingAmount() != null && receiptActivity.getMarketingAmount() > 0){
                // 如果活动营销金额小于等于消费金额，则使用活动营销金额
                BigDecimal activityMarketingAmount = new BigDecimal(receiptActivity.getMarketingAmount());
                if(activityMarketingAmount.compareTo(request.getConsumptionAmount()) <= 0){
                    marketingAmount = activityMarketingAmount;
                }
            }
            //endregion

            // 获取或创建消费小票实体
            ConsumptionReceipt consumptionReceipt = getOrCreateConsumptionReceipt(request);
            // 设置小票基本信息
            setReceiptBasicInfo(consumptionReceipt, request, marketingAmount);

            // 是否为单笔每满规则（eventRuleValue 有值表示单笔每满）
            boolean isEveryFullRule = StringUtils.isNotEmpty(result.getEventRuleValue());
            // 每满金额（仅单笔每满规则下使用），ZERO 表示非单笔每满
            BigDecimal everyAmount = BigDecimal.ZERO;
            if (isEveryFullRule) {
                try {
                    everyAmount = new BigDecimal(result.getEventRuleValue());
                } catch (Exception e) {
                    logger.warn("解析每满金额失败，按单张1库存处理，EnterId: {}, 每满金额: {}, 错误: {}",
                            request.getEnterId(), result.getEventRuleValue(), e.getMessage());
                    everyAmount = BigDecimal.ZERO;
                }
            }

            // 数量限制校验：主从小票均计入张数，受 receiptCountLimit 约束
            validateReceiptCountLimit(receiptActivity, request);

            // 主从小票机制：无论是否单笔每满，均支持多张小票，采用主从合并库存逻辑
            // 主小票统一持有全部锁定库存；从小票 inventoryLocked=0
            ConsumptionReceipt existingMasterReceipt = consumptionReceiptRepository.findMasterReceiptByActivity(
                request.getReceiptActivityId(), request.getEnterId(), request.getMallID());

            boolean isMasterReceipt; // 是否为主小票
            if (existingMasterReceipt == null
                    || (request.getId() != null && request.getId() > 0
                        && existingMasterReceipt.getId() == request.getId())) {
                // 没有主小票，或当前编辑的小票本身即主小票 -> 当前小票为主小票
                isMasterReceipt = true;
            } else {
                // 已存在主小票且当前非该主小票 -> 当前小票为从小票
                isMasterReceipt = false;
                logger.info("当前小票为从小票，EnterId: {}, ActivityId: {}, 主小票ID: {}",
                        request.getEnterId(), request.getReceiptActivityId(), existingMasterReceipt.getId());
            }

            // 设置主从小票标记（从小票不持有库存，库存统一由主小票持有）
            consumptionReceipt.setHasMasterReceipt(isMasterReceipt);
            if (!isMasterReceipt) {
                consumptionReceipt.setInventoryLocked(0);
            }

            // 判断是否为新增操作：ID为0表示新增，ID大于0表示编辑
            boolean isNewReceipt = (request.getId() == 0);

            if (isNewReceipt) {
                // 新增操作：按主从合并逻辑处理库存锁定
                handleInventoryOnAdd(receiptActivity, consumptionReceipt, existingMasterReceipt,
                        isMasterReceipt, isEveryFullRule, everyAmount, marketingAmount, request);

                logger.info("执行新增小票操作，EnterId: {}, ActivityId: {}", request.getEnterId(), request.getReceiptActivityId());
                // 生成并设置数据哈希值
                consumptionReceipt.setDataHash(generateDataHash(consumptionReceipt));
                // 保存小票
                consumptionReceipt = consumptionReceiptRepository.saveEntity(consumptionReceipt);
                logger.info("小票保存成功，EnterId: {}, ReceiptId: {}", request.getEnterId(), consumptionReceipt.getId());
                consumptionReceipt = consumptionReceiptRepository.queryById(consumptionReceipt.getId(), true);

                //todo 更新店铺统计数据
              updateStoreStatistics(null, consumptionReceipt);
            } else {
                logger.info("执行编辑小票操作，EnterId: {}, ReceiptId: {}", request.getEnterId(), request.getId());
                // saveExistingReceipt(consumptionReceipt);
                // 获取原始小票信息
                ConsumptionReceipt originalReceipt = consumptionReceiptRepository.queryByIdAndMallId(
                        consumptionReceipt.getId(), consumptionReceipt.getMallid());

                if (originalReceipt == null) {
                    throw new BizException("原始小票信息不存在");
                }

                // 编辑分支：按主/从场景重算 consumptionReceipt.inventoryLocked（含主小票同步更新）
                handleInventoryOnEdit(receiptActivity, originalReceipt, consumptionReceipt,
                        existingMasterReceipt, isMasterReceipt, isEveryFullRule, everyAmount,
                        marketingAmount, request);

                // 处理编辑时的库存变更逻辑（基于 originalReceipt 与 consumptionReceipt 的 inventoryLocked 差值）
                handleInventoryChangeOnEdit(originalReceipt, consumptionReceipt, receiptActivity);

                // 生成并设置数据哈希值
                consumptionReceipt.setDataHash(generateDataHash(consumptionReceipt));
                consumptionReceipt = consumptionReceiptRepository.saveEntity(consumptionReceipt);

                consumptionReceipt = consumptionReceiptRepository.queryById(consumptionReceipt.getId(), true);

                logger.info("编辑小票保存成功，EnterId: {}, ReceiptId: {}", request.getEnterId(), consumptionReceipt.getId());

                logger.info("originalReceipt 不为空, oldStoreId:{}, newStoreId: {}", originalReceipt.getConsumptionStoreId(), consumptionReceipt.getConsumptionStoreId());

                //todo 更新店铺统计数据
                updateStoreStatistics(originalReceipt, consumptionReceipt);

            }

            logger.info("消费小票保存成功，MallID: {}, EnterId: {}, ReceiptId: {}", request.getMallID(), request.getEnterId(), consumptionReceipt.getId());
            return consumptionReceipt.getId();
        } catch (Exception e) {
            logger.warn("保存消费小票失败，MallID: {}, UserId: {}, EnterId: {}, 错误信息: {}",
                    request.getMallID(), getCurrUser().getId(), request.getEnterId(), e.getMessage(), e);
            throw e;
        } finally {
            redisTemplate.releaseLock(lock_key);
            logger.info("释放分布式锁: {}", lock_key);
        }
    }


    /**
     * 校验小票张数限制：主从小票均计入张数，受 receiptCountLimit 约束。
     * 新增时（request.id==0）当前小票尚未入库，达到上限则拒绝；编辑时排除自身。
     * @param activity 小票活动
     * @param request  保存小票请求
     */
    private void validateReceiptCountLimit(ReceiptActivity activity, SaveReceiptRequest request) {
        if (activity.getReceiptCountLimit() == null || activity.getReceiptCountLimit() <= 0) {
            return;
        }
        long existingReceiptCount = consumptionReceiptRepository.countByReceiptActivityIdAndEnterId(
                request.getReceiptActivityId(),
                request.getEnterId(),
                request.getMallID(),
                request.getId()
        );
        boolean isNewReceipt = (request.getId() == null || request.getId() == 0);
        // 新增：已有数量 + 当前这张 不能超过上限；编辑：已有数量(已排除自身) + 当前这张 不能超过上限
        if (existingReceiptCount + 1 > activity.getReceiptCountLimit()) {
            logger.warn("小票数量超限，ActivityId: {}, EnterId: {}, 已有数量: {}, 限制: {}, 是否新增: {}",
                    request.getReceiptActivityId(), request.getEnterId(),
                    existingReceiptCount, activity.getReceiptCountLimit(), isNewReceipt);
            throw new BizException("保存失败！该录入ID下的小票数量已达到活动限制上限（" + activity.getReceiptCountLimit() + "张）");
        }
    }

    /**
     * 新增小票时的主从合并库存处理。
     * 库存口径：按合并总营销金额整体取整，库存 = floor((A1+A2+...+An)/E)，E 为每满金额。
     * 主小票统一持有全部锁定库存；从小票 inventoryLocked=0。
     * 新增从小票时按合并总额重算主小票库存并补扣差值。
     * 非单笔每满（everyAmount<=0）时，主小票固定锁定 1 个库存，从小票不锁定。
     *
     * @param activity              小票活动
     * @param consumptionReceipt    当前待保存的小票
     * @param existingMasterReceipt 已存在的主小票（可能为空）
     * @param isMasterReceipt       当前小票是否为主小票
     * @param isEveryFullRule       是否单笔每满规则
     * @param everyAmount           每满金额
     * @param marketingAmount       当前小票的营销金额
     * @param request               保存小票请求
     */
    private void handleInventoryOnAdd(ReceiptActivity activity, ConsumptionReceipt consumptionReceipt,
                                      ConsumptionReceipt existingMasterReceipt, boolean isMasterReceipt,
                                      boolean isEveryFullRule, BigDecimal everyAmount, BigDecimal marketingAmount,
                                      SaveReceiptRequest request) {
        if (isMasterReceipt) {
            // 当前小票为主小票（此前无主小票）：按自身营销金额计算需锁定库存
            int stockToLock = calcStockByAmount(isEveryFullRule, everyAmount, marketingAmount);
            consumptionReceipt.setInventoryLocked(stockToLock);
            if (stockToLock > 0) {
                validateAndLockStock(activity, stockToLock, request);
            }
            logger.info("新增主小票，EnterId: {}, ActivityId: {}, 锁定库存: {}",
                    request.getEnterId(), request.getReceiptActivityId(), stockToLock);
            return;
        }

        // 当前小票为从小票：库存统一由主小票持有，从小票不持有库存
        consumptionReceipt.setInventoryLocked(0);
        if (existingMasterReceipt == null) {
            // 理论上不会发生（从小票必有主小票），兜底：当作主小票处理
            logger.warn("从小票缺少主小票，降级为主小票处理，EnterId: {}, ActivityId: {}",
                    request.getEnterId(), request.getReceiptActivityId());
            int stockToLock = calcStockByAmount(isEveryFullRule, everyAmount, marketingAmount);
            consumptionReceipt.setHasMasterReceipt(true);
            consumptionReceipt.setInventoryLocked(stockToLock);
            if (stockToLock > 0) {
                validateAndLockStock(activity, stockToLock, request);
            }
            return;
        }

        if (!isEveryFullRule || everyAmount == null || everyAmount.compareTo(BigDecimal.ZERO) <= 0) {
            // 非单笔每满：主小票固定锁定 1 个库存，新增从小票无需变更库存
            logger.info("非单笔每满新增从小票，无需变更库存，EnterId: {}, ActivityId: {}, 主小票ID: {}",
                    request.getEnterId(), request.getReceiptActivityId(), existingMasterReceipt.getId());
            return;
        }

        // 单笔每满：按合并总额重算主小票库存并补扣/返还差值
        recalcMasterInventoryOnAdd(activity, existingMasterReceipt, everyAmount, marketingAmount, request);
    }

    /**
     * 根据营销金额计算需锁定的库存数量。
     * 单笔每满：floor(营销金额/每满金额)，至少 0；非单笔每满：固定 1。
     */
    private int calcStockByAmount(boolean isEveryFullRule, BigDecimal everyAmount, BigDecimal marketingAmount) {
        if (!isEveryFullRule || everyAmount == null || everyAmount.compareTo(BigDecimal.ZERO) <= 0) {
            return 1; // 非单笔每满：固定锁定 1 个库存
        }
        if (marketingAmount == null || marketingAmount.compareTo(BigDecimal.ZERO) <= 0) {
            return 0;
        }
        return marketingAmount.divide(everyAmount, 0, RoundingMode.DOWN).intValue();
    }

    /**
     * 单笔每满：新增从小票时，按合并总营销金额重算主小票应持有库存，并补扣/返还差值。
     * 合并总额 = 已存在所有小票营销金额之和 + 当前新增从小票营销金额。
     * 新库存 = floor(合并总额/每满金额)，与主小票当前 inventoryLocked 求差后补扣或返还。
     */
    private void recalcMasterInventoryOnAdd(ReceiptActivity activity, ConsumptionReceipt existingMasterReceipt,
                                            BigDecimal everyAmount, BigDecimal newReceiptMarketingAmount,
                                            SaveReceiptRequest request) {
        var stock_lock_key = "receipt_activity_stock_lock:" + request.getMallID() + "_" + request.getReceiptActivityId();
        var stock_lock = redisTemplate.getLock(stock_lock_key, LOCK_WAIT_TIME, LOCK_LEASE_TIME);
        if (!Boolean.TRUE.equals(stock_lock)) {
            logger.warn("获取库存锁失败(重算主小票)，EnterId: {}, ActivityId: {}", request.getEnterId(), request.getReceiptActivityId());
            throw new BizException("系统繁忙，请稍后重试");
        }
        try {
            // 已存在小票营销金额合计（分为单位）
            List<ConsumptionReceipt> existingReceipts = consumptionReceiptRepository.findByActivityIdAndEnterId(
                    request.getMallID(), request.getReceiptActivityId(), request.getEnterId());
            long existingTotalLong = existingReceipts.stream()
                    .filter(r -> r.getMarketingAmountLong() != null)
                    .mapToLong(ConsumptionReceipt::getMarketingAmountLong)
                    .sum();
            long newReceiptLong = newReceiptMarketingAmount != null
                    ? newReceiptMarketingAmount.multiply(new BigDecimal(100)).longValue() : 0L;
            BigDecimal mergedTotal = BigDecimal.valueOf(existingTotalLong + newReceiptLong)
                    .divide(new BigDecimal(100), 2, RoundingMode.HALF_UP);

            int newStock = mergedTotal.divide(everyAmount, 0, RoundingMode.DOWN).intValue();
            int currentMasterStock = existingMasterReceipt.getInventoryLocked();
            int stockDifference = newStock - currentMasterStock;

            logger.info("单笔每满新增从小票重算库存，ActivityId: {}, 主小票ID: {}, 合并总额: {}, 原库存: {}, 新库存: {}, 差值: {}",
                    request.getReceiptActivityId(), existingMasterReceipt.getId(), mergedTotal,
                    currentMasterStock, newStock, stockDifference);

            if (stockDifference == 0) {
                return;
            }
            if (stockDifference > 0) {
                // 需补扣活动库存
                ReceiptActivity latestActivity = receiptRepository.queryByIdAndMallId(request.getReceiptActivityId(), request.getMallID());
                if (latestActivity == null || latestActivity.getRemainCount() < stockDifference) {
                    throw new BizException("保存失败！当前所选小票活动库存不足~");
                }
                boolean success = receiptRepository.incrementRemainCount(request.getReceiptActivityId(), -stockDifference);
                if (!success) {
                    throw new BizException("库存锁定失败，请重试");
                }
            } else {
                // 返还多余库存
                receiptRepository.incrementRemainCount(request.getReceiptActivityId(), Math.abs(stockDifference));
            }
            // 更新主小票持有库存
            // 注意：DB 加载的实体是普通实例（非 CGLIB 代理），setter 不会写入 changeMap，
            // 直接 saveEntity 会因 changeMap 为空导致 update 静默失败，必须用 CreateEntity 构建更新实体
            ConsumptionReceipt updateMaster = existingMasterReceipt.CreateEntity();
            updateMaster.setInventoryLocked(newStock);
            boolean masterUpdated = consumptionReceiptRepository.updateById(updateMaster);
            if (!masterUpdated) {
                logger.error("单笔每满新增从小票重算主小票库存：主小票保存失败，ActivityId: {}, 主小票ID: {}, 新库存: {}",
                        request.getReceiptActivityId(), existingMasterReceipt.getId(), newStock);
                throw new BizException("系统繁忙，请稍后重试");
            } else {
                logger.info("单笔每满新增从小票重算主小票库存：主小票保存成功，ActivityId: {}, 主小票ID: {}, 新库存: {}",
                        request.getReceiptActivityId(), existingMasterReceipt.getId(), newStock);
            }
        } finally {
            redisTemplate.releaseLock(stock_lock_key);
        }
    }

    /**
     * 验证并锁定库存
     * @param activity 小票活动
     * @param stockQuantityToLock 需要锁定的库存数量
     * @param request 保存小票请求
     */
    private void validateAndLockStock(ReceiptActivity activity, int stockQuantityToLock, SaveReceiptRequest request) {
        logger.info("开始验证并锁定库存，EnterId: {}, ActivityId: {}, 需要锁定数量: {}", request.getEnterId(), request.getReceiptActivityId(), stockQuantityToLock);

        // 检查剩余库存是否充足
        if (activity.getRemainCount() < stockQuantityToLock) {
            logger.warn("活动库存不足，EnterId: {}, ActivityId: {}, 剩余库存: {}, 需要锁定: {}",
                    request.getEnterId(), request.getReceiptActivityId(), activity.getRemainCount(), stockQuantityToLock);
            throw new BizException("当前所选活动库存不足，请补充库存~");
        }

        // 使用库存锁进行原子操作
        var stock_lock_key = "receipt_activity_stock_lock:" + request.getMallID() + "_" + request.getReceiptActivityId();
        var stock_lock = redisTemplate.getLock(stock_lock_key, LOCK_WAIT_TIME, LOCK_LEASE_TIME);
        if (!Boolean.TRUE.equals(stock_lock)) {
            logger.warn("获取库存锁失败，EnterId: {}, ActivityId: {}, MallID: {}", request.getEnterId(), request.getReceiptActivityId(), request.getMallID());
            throw new BizException("系统繁忙，请稍后重试");
        }

        try {
            logger.info("成功获取库存锁: {}", stock_lock_key);

            // 重新查询最新的活动信息（在锁内）
            ReceiptActivity latestActivity = receiptRepository.queryByIdAndMallId(request.getReceiptActivityId(), request.getMallID());
            if (latestActivity == null) {
                throw new BizException("活动信息不存在");
            }

            // 最终库存检查
            if (latestActivity.getRemainCount() < stockQuantityToLock) {
                logger.warn("最终库存检查失败，ActivityId: {}, 剩余库存: {}, 需要锁定: {}",
                    request.getReceiptActivityId(), latestActivity.getRemainCount(), stockQuantityToLock);
                throw new BizException("保存失败！当前所选小票活动库存不足~");
            }

            // 再次检查小票数量限制（最终检查）
            if (activity.getReceiptCountLimit() != null && activity.getReceiptCountLimit() > 0) {
                long existingReceiptCount = consumptionReceiptRepository.countByReceiptActivityIdAndEnterId(
                        request.getReceiptActivityId(),
                        request.getEnterId(),
                        request.getMallID(),
                        request.getId()
                );
                if (existingReceiptCount >= activity.getReceiptCountLimit()) {
                    logger.warn("最终数量限制检查失败，ActivityId: {}, EnterId: {}, 当前数量: {}, 限制: {}",
                            request.getReceiptActivityId(), request.getEnterId(),
                            existingReceiptCount, activity.getReceiptCountLimit());
                    throw new BizException("保存失败！该录入ID下的小票数量已达到活动限制上限（" + activity.getReceiptCountLimit() + "张）");
                }
            }

            // 扣减库存
            boolean updateSuccess = receiptRepository.incrementRemainCount(request.getReceiptActivityId(), -stockQuantityToLock);
            if (!updateSuccess) {
                logger.warn("库存扣减失败，ActivityId: {}, 扣减数量: {}", request.getReceiptActivityId(), stockQuantityToLock);
                throw new BizException("库存扣减失败，请重试");
            }

            logger.info("库存扣减成功，ActivityId: {}, 扣减数量: {}", request.getReceiptActivityId(), stockQuantityToLock);

        } finally {
            redisTemplate.releaseLock(stock_lock_key);
            logger.info("释放库存锁: {}", stock_lock_key);
        }
    }

    /**
     * 验证小票请求参数
     */
    private void validateReceiptRequest(ReceiptActivity activity, SaveReceiptRequest request, ShopInfoModel shopInfo, ReceiptGlobalConfig globalConfig ) {
        // 消费时间不能大于当前时间
        if (request.getConsumptionTime().isAfter(LocalDateTime.now())) {
            throw new BizException("保存失败！消费时间不能大于当前时间");
        }

        // 消费时间小于开始时间 大于结束时间
        if (request.getConsumptionTime().isBefore(activity.getEffectiveStartTime()) || request.getConsumptionTime().isAfter(activity.getEffectiveEndTime())) {
            throw new BizException("保存失败！小票消费时间必须在活动有效期内");
        }

        //todo 20260112

        //todo 小票信息 必须满足营销条件
        ConditionOperator conditionOperator = activity.getSendEventConditionGroup();//营销条件
        if(conditionOperator != null && !CollectionUtils.isEmpty(conditionOperator.getConditions())){

            Map<String, Object> parameters = new HashMap<>();
            parameters.put("shopname",shopInfo.ShopName);
            parameters.put("shopFloorName",shopInfo.FloorName);
            parameters.put("consumptionDate", DateTimeUtil.getLocalDateTimeToStr(request.getConsumptionTime(), DateTimeUtil.DATETIME_FORMAT));
            parameters.put("consumptionDateFixed",DateTimeUtil.getLocalDateTimeToStr(request.getConsumptionTime(), DateTimeUtil.DATETIME_FORMAT));
            parameters.put("commercialtypename",shopInfo.CommercialTypeName);
            parameters.put("subcommercialtypename",shopInfo.SubCommercialTypeName);

            // 执行规则匹配
            ConditionOperatorDto ruleGroup = ModelConverterUtil.toVo(conditionOperator, ConditionOperatorDto.class);

            RuleEngine.RuleEvaluationResult result = new RuleEngine().evaluate(ruleGroup, parameters);
            if (!result.isMatched()) {
                throw new BizException("保存失败！小票消费时间或店铺不满足当前活动条件");//("保存失败！小票信息不满足营销条件");
            }
        }


        //todo 小票信息 必须满足活动限制 1/全局店铺限制 2/单活动店铺限制
        if(globalConfig != null && globalConfig.getStatisticsType() != null && globalConfig.getLimitCount() != null){
            //全局商户配置 - 检查全局统计限制
            validateGlobalStoreLimit(globalConfig, request);
        }
        if(activity.getLimitType() != null && activity.getLimitPerStore() != null){
            //单活动商户配置 - 检查单活动按类型限制
            validateActivityStoreLimit(activity, request);
        }
        if(activity.getActivityPeriodLimitPerStore() != null){
            //单活动 全生命周期 配置 - 检查活动期间限制
            validateActivityPeriodLimit(activity, request);
        }

        if (request.getConsumptionTime().isAfter(LocalDateTime.now())) {
            throw new BizException("保存失败！");
        }

    }

    /**
     * 验证小票重复性
     *
     * 判重矩阵（三要素相同、同一活动时）：
     * 新录入无TSN + 已有无TSN  => 重复
     * 新录入有TSN + 已有有TSN (相同) => 重复
     * 新录入有TSN + 已有有TSN (不同) => 不重复
     * 新录入有TSN + 已有无TSN => 重复
     * 新录入无TSN + 已有有TSN => 重复
     * 营销失败(status=2)的记录不参与判重
     */
    private void validateReceiptDuplication(SaveReceiptRequest request) {
        List<ConsumptionReceipt> candidates = consumptionReceiptRepository.findReceiptsByThreeFields(
                request.getMallID(),
                request.getConsumptionTime(),
                request.getConsumptionAmount(),
                request.getConsumptionStoreId()
        );

        if (duplicationValidator.isDuplicate(
                request.getReceiptActivityId(),
                request.getTransactionSerialNumber(),
                request.getId(),
                candidates)) {
            throw new BizException("保存失败！该小票已参与过该小票活动");
        }
    }

    /**
     * 验证活动互斥
     * 检查当前小票是否参与过与当前活动互斥的其他小票活动
     */
    private void validateActivityMutualExclusion(ReceiptActivity currentActivity, SaveReceiptRequest request) {
        // 检查当前活动是否设置了活动互斥配置
        if (currentActivity.getMutuallyExclusiveActivityIds() == null ||
            currentActivity.getMutuallyExclusiveActivityIds().isEmpty()) {
            return; // 没有设置活动互斥，直接返回
        }

        logger.info("开始验证活动互斥，当前活动ID: {}, 互斥活动IDs: {}",
                   currentActivity.getId(), currentActivity.getMutuallyExclusiveActivityIds());

        // 查询当前小票是否参与过互斥活动（三要素查询，不依赖TSN过滤）
        List<ConsumptionReceipt> candidates = consumptionReceiptRepository.findReceiptsByThreeFields(
            request.getMallID(),
            request.getConsumptionTime(),
            request.getConsumptionAmount(),
            request.getConsumptionStoreId()
        );

        if (duplicationValidator.isMutuallyExclusiveConflict(
                request.getTransactionSerialNumber(),
                request.getId(),
                currentActivity.getMutuallyExclusiveActivityIds(),
                candidates)) {
            logger.warn("活动互斥校验失败，当前活动ID: {}, 互斥活动IDs: {}",
                       currentActivity.getId(), currentActivity.getMutuallyExclusiveActivityIds());
            throw new BizException("保存失败！当前小票已参与过其它小票活动（与当前活动互斥）");
        }

        logger.info("活动互斥校验通过，当前活动ID: {}", currentActivity.getId());
    }

    /**
     * 获取或创建消费小票实体
     */
    private ConsumptionReceipt getOrCreateConsumptionReceipt(SaveReceiptRequest request) {
        ConsumptionReceipt consumptionReceipt = null;
        if (request.getId() != null && request.getId() > 0) {
            consumptionReceipt = consumptionReceiptRepository.queryByIdAndMallId(request.getId(), request.getMallID());
            if (consumptionReceipt == null)
                throw new BizException("编辑的小票信息有误");
        }
        if (consumptionReceipt == null) {
            consumptionReceipt = new ConsumptionReceipt();
        }
        consumptionReceipt = consumptionReceipt.CreateEntity(true);
        if (consumptionReceipt.getId() == 0) {
            consumptionReceipt.setStatus(0); // 默认状态为保存失败
            consumptionReceipt.setBonusStatus(0); // 默认积分状态为无意义
        }
        return consumptionReceipt;
    }

    /**
     * 设置小票基本信息
     */
    private void setReceiptBasicInfo(ConsumptionReceipt consumptionReceipt, SaveReceiptRequest request, BigDecimal marketingAmount) {
        consumptionReceipt.setEnterId(request.getEnterId());
        consumptionReceipt.setUserId(request.getUserId());
        consumptionReceipt.setMobile(request.getMobile());
        consumptionReceipt.setCardNo(request.getCardNo());
        consumptionReceipt.setReceiptActivityId(request.getReceiptActivityId());
        consumptionReceipt.setReceiptActivityName(request.getReceiptActivityName());
        consumptionReceipt.setConciergeId(request.getConciergeId());
        consumptionReceipt.setClassifyId(request.getClassifyId());

        ReceiptConcierge concierge = receiptConciergeRepository.queryById(request.getConciergeId());
        if(concierge != null){
            consumptionReceipt.setConciergeName(concierge.getConciergeName());
        }

        ReceiptClassify classify = receiptClassifyRepository.queryById(request.getClassifyId());
        if(concierge != null){
            consumptionReceipt.setClassifyName(classify.getClassifyName());
        }

        consumptionReceipt.setConsumptionTime(request.getConsumptionTime());
        consumptionReceipt.setConsumptionAmount(request.getConsumptionAmount());

        consumptionReceipt.setConsumptionAmountLong(request.getConsumptionAmount() != null ?
            request.getConsumptionAmount().multiply(new BigDecimal(100)).longValue() : null);
        consumptionReceipt.setMarketingAmountLong(marketingAmount != null ?
                marketingAmount.multiply(new BigDecimal(100)).longValue() : null);


        consumptionReceipt.setConsumptionStoreId(request.getConsumptionStoreId());
        consumptionReceipt.setConsumptionStoreName(request.getConsumptionStoreName());
        consumptionReceipt.setTransactionSerialNumber(request.getTransactionSerialNumber());
        consumptionReceipt.setPos(request.getPos());
        consumptionReceipt.setIsBonus(request.getIsBonus());
        consumptionReceipt.setIsDepositForm(request.getIsDepositForm());
        consumptionReceipt.setReceiptUrl(request.getReceiptUrl());
        consumptionReceipt.setDesc(request.getDesc());
        consumptionReceipt.setReceiveType(request.getReceiveType());
        consumptionReceipt.setMallid(request.getMallID());
        consumptionReceipt.setPlanId(request.getPlanId());
        consumptionReceipt.setProjectID(request.getProjectID());
        consumptionReceipt.setReturnStock(false);
        defaualVal(consumptionReceipt);
    }


    /**
     * 编辑分支：按合并总额重算主小票应持有库存，并将结果写入 updatedReceipt/主小票。
     * 场景 1：编辑主小票（isMasterReceipt=true）
     *   - 单笔每满：按合并总额（其他小票金额之和 + 当前编辑后金额）重算 updatedReceipt.inventoryLocked
     *   - 非单笔每满：主小票固定 1 个库存，保持 originalReceipt.inventoryLocked（不覆盖）
     * 场景 2：编辑从小票（isMasterReceipt=false）
     *   - 单笔每满：需重算主小票 inventoryLocked，主小票通过 saveEntity 直接更新，并调整活动库存
     *   - 非单笔每满：从小票不持有库存，主小票固定 1 个库存，无需处理
     * updatedReceipt 是从小票时始终强制 inventoryLocked=0（由主流程已设置）。
     *
     * @param activity              活动
     * @param originalReceipt       编辑前的小票原始状态
     * @param updatedReceipt        编辑后的小票（本次请求要保存的实体）
     * @param existingMasterReceipt 当前活动+enterId 下已存在的主小票（可能等于 originalReceipt 或另一张）
     * @param isMasterReceipt       当前小票在保存后是否为主小票
     * @param isEveryFullRule       是否单笔每满规则
     * @param everyAmount           每满金额（单笔每满）
     * @param updatedMarketingAmount 当前小票编辑后的营销金额
     * @param request               保存小票请求
     */
    private void handleInventoryOnEdit(ReceiptActivity activity, ConsumptionReceipt originalReceipt,
                                       ConsumptionReceipt updatedReceipt, ConsumptionReceipt existingMasterReceipt,
                                       boolean isMasterReceipt, boolean isEveryFullRule, BigDecimal everyAmount,
                                       BigDecimal updatedMarketingAmount, SaveReceiptRequest request) {
        boolean everyFullValid = isEveryFullRule && everyAmount != null && everyAmount.compareTo(BigDecimal.ZERO) > 0;

        if (isMasterReceipt) {
            // 编辑对象即为主小票
            if (everyFullValid) {
                // 单笔每满：按合并总额重算库存（排除自身旧金额，加入当前编辑后金额）
                int newStock = computeMergedStock(request.getMallID(), request.getReceiptActivityId(),
                        request.getEnterId(), everyAmount, updatedMarketingAmount, updatedReceipt.getId());
                updatedReceipt.setInventoryLocked(newStock);
                logger.info("编辑主小票(单笔每满)重算库存，ReceiptId: {}, 原库存: {}, 新库存: {}",
                        updatedReceipt.getId(), originalReceipt.getInventoryLocked(), newStock);
            } else {
                // 非单笔每满：主小票固定锁 1 个库存，沿用原值
                updatedReceipt.setInventoryLocked(originalReceipt.getInventoryLocked() > 0
                        ? originalReceipt.getInventoryLocked() : 1);
            }
            return;
        }

        // 编辑对象为从小票（保存后无库存），需触发主小票库存重算
        updatedReceipt.setInventoryLocked(0);
        if (existingMasterReceipt == null) {
            logger.warn("编辑从小票时未找到主小票，跳过主小票库存重算，ReceiptId: {}", updatedReceipt.getId());
            return;
        }
        if (!everyFullValid) {
            // 非单笔每满：主小票固定 1 个库存，从小票编辑无需变更
            return;
        }
        // 单笔每满：重算主小票库存 = floor((其他小票金额之和 + 当前编辑后金额)/每满金额)
        recalcMasterInventoryOnEdit(activity, existingMasterReceipt, everyAmount, updatedMarketingAmount,
                updatedReceipt.getId(), request);
    }

    /**
     * 编辑从小票时按合并总额重算主小票库存并补扣/返还差值。
     * 与新增分支的 recalcMasterInventoryOnAdd 类似，但排除当前编辑小票的旧金额、加入其新金额。
     */
    private void recalcMasterInventoryOnEdit(ReceiptActivity activity, ConsumptionReceipt existingMasterReceipt,
                                             BigDecimal everyAmount, BigDecimal updatedMarketingAmount,
                                             long editingReceiptId, SaveReceiptRequest request) {
        var stock_lock_key = "receipt_activity_stock_lock:" + request.getMallID() + "_" + request.getReceiptActivityId();
        var stock_lock = redisTemplate.getLock(stock_lock_key, LOCK_WAIT_TIME, LOCK_LEASE_TIME);
        if (!Boolean.TRUE.equals(stock_lock)) {
            logger.warn("获取库存锁失败(编辑从小票重算主小票)，EnterId: {}, ActivityId: {}",
                    request.getEnterId(), request.getReceiptActivityId());
            throw new BizException("系统繁忙，请稍后重试");
        }
        try {
            int newStock = computeMergedStock(request.getMallID(), request.getReceiptActivityId(),
                    request.getEnterId(), everyAmount, updatedMarketingAmount, editingReceiptId);
            int currentMasterStock = existingMasterReceipt.getInventoryLocked();
            int stockDifference = newStock - currentMasterStock;

            logger.info("编辑从小票重算主小票库存，ActivityId: {}, 主小票ID: {}, 原库存: {}, 新库存: {}, 差值: {}",
                    request.getReceiptActivityId(), existingMasterReceipt.getId(),
                    currentMasterStock, newStock, stockDifference);

            if (stockDifference == 0) {
                return;
            }
            if (stockDifference > 0) {
                ReceiptActivity latestActivity = receiptRepository.queryByIdAndMallId(
                        request.getReceiptActivityId(), request.getMallID());
                if (latestActivity == null || latestActivity.getRemainCount() < stockDifference) {
                    throw new BizException("保存失败！当前所选小票活动库存不足~");
                }
                boolean success = receiptRepository.incrementRemainCount(
                        request.getReceiptActivityId(), -stockDifference);
                if (!success) {
                    throw new BizException("库存锁定失败，请重试");
                }
            } else {
                receiptRepository.incrementRemainCount(
                        request.getReceiptActivityId(), Math.abs(stockDifference));
            }
            // 注意：DB 加载的实体 setter 不写入 changeMap，直接 saveEntity 会静默失败，必须用 CreateEntity 构建更新实体
            ConsumptionReceipt updateMaster = existingMasterReceipt.CreateEntity();
            updateMaster.setInventoryLocked(newStock);
            boolean masterUpdated = consumptionReceiptRepository.updateById(updateMaster);
            if (!masterUpdated) {
                logger.error("编辑从小票重算主小票库存：主小票保存失败，ActivityId: {}, 主小票ID: {}, 新库存: {}",
                        request.getReceiptActivityId(), existingMasterReceipt.getId(), newStock);
                throw new BizException("系统繁忙，请稍后重试");
            } else {
                logger.info("编辑从小票重算主小票库存：主小票保存成功，ActivityId: {}, 主小票ID: {}, 新库存: {}",
                        request.getReceiptActivityId(), existingMasterReceipt.getId(), newStock);
            }
        } finally {
            redisTemplate.releaseLock(stock_lock_key);
        }
    }

    /**
     * 计算合并总营销金额下应持有的库存数。
     * 合并总额 = sum(activity+enterId 下所有小票 marketingAmountLong，排除 excludeReceiptId) + currentReceiptMarketingAmount。
     * 库存 = floor(合并总额/每满金额)。
     *
    * @param excludeReceiptId 需要排除的小票ID（编辑时排除自身旧金额），null 或 0 表示不排除
     */
    private int computeMergedStock(long mallId, long activityId, String enterId,
                                   BigDecimal everyAmount, BigDecimal currentReceiptMarketingAmount,
                                   Long excludeReceiptId) {
        if (everyAmount == null || everyAmount.compareTo(BigDecimal.ZERO) <= 0) {
            return 0;
        }
        List<ConsumptionReceipt> existingReceipts = consumptionReceiptRepository.findByActivityIdAndEnterId(
                mallId, activityId, enterId);
        long othersTotalLong = existingReceipts.stream()
                .filter(r -> r.getMarketingAmountLong() != null)
                .filter(r -> excludeReceiptId == null || excludeReceiptId == 0 || r.getId() != excludeReceiptId)
                .mapToLong(ConsumptionReceipt::getMarketingAmountLong)
                .sum();
        long currentLong = currentReceiptMarketingAmount != null
                ? currentReceiptMarketingAmount.multiply(new BigDecimal(100)).longValue() : 0L;
        BigDecimal mergedTotal = BigDecimal.valueOf(othersTotalLong + currentLong)
                .divide(new BigDecimal(100), 2, RoundingMode.HALF_UP);
        return mergedTotal.divide(everyAmount, 0, RoundingMode.DOWN).intValue();
    }

    /**
     * 处理编辑时的库存变更逻辑
     */
    private void handleInventoryChangeOnEdit(ConsumptionReceipt originalReceipt, ConsumptionReceipt updatedReceipt, ReceiptActivity activity) {
        try {
            // 检查是否为主小票且消费金额发生变化
            if (!originalReceipt.isHasMasterReceipt() || originalReceipt.getInventoryLocked() <= 0) {
                // 非主小票或未锁定库存，无需处理库存变更
                return;
            }

            // 计算原始和新的库存需求
            int originalStockNeeded = originalReceipt.getInventoryLocked();
            int updatedStockNeeded = updatedReceipt.getInventoryLocked();
            int stockDifference = updatedStockNeeded - originalStockNeeded;

            if (stockDifference == 0) {
                // 库存需求未变化
                return;
            }

            logger.info("编辑小票库存变更，ReceiptId: {}, 原始库存: {}, 新库存: {}, 差值: {}",
                originalReceipt.getId(), originalStockNeeded, updatedStockNeeded, stockDifference);

            if (stockDifference > 0) {
                // 需要增加库存锁定
                handleIncreaseInventoryLock(activity, stockDifference, updatedReceipt);
            } else {
                // 需要减少库存锁定（返还部分多余库存）
                // 直接返还库存到活动
                receiptRepository.incrementRemainCount(activity.getId(), Math.abs(stockDifference));
            }

        } catch (Exception e) {
            logger.warn("处理编辑时库存变更失败，ReceiptId: {}, 错误: {}",
                originalReceipt.getId(), e.getMessage(), e);
            // 库存变更失败不影响小票编辑，记录日志即可
        }
    }

    /**
     * 处理增加库存锁定
     */
    private void handleIncreaseInventoryLock(ReceiptActivity activity, int additionalStock, ConsumptionReceipt receipt) {
        // 检查剩余库存是否充足
        if (activity.getRemainCount() < additionalStock) {
            logger.warn("编辑小票时库存不足，ActivityId: {}, 剩余库存: {}, 需要增加: {}",
                activity.getId(), activity.getRemainCount(), additionalStock);
            throw new BizException("编辑失败，活动库存不足，需要增加" + additionalStock + "个库存");
        }

        // 使用库存锁进行原子操作
        var stock_lock_key = "receipt_activity_stock_lock:" + receipt.getMallid() + "_" + activity.getId();
        var stock_lock = redisTemplate.getLock(stock_lock_key, LOCK_WAIT_TIME, LOCK_LEASE_TIME);
        if (!Boolean.TRUE.equals(stock_lock)) {
            throw new BizException("系统繁忙，请稍后重试");
        }

        try {
            // 重新查询最新库存
            ReceiptActivity latestActivity = receiptRepository.queryByIdAndMallId(activity.getId(), receipt.getMallid());
            if (latestActivity == null || latestActivity.getRemainCount() < additionalStock) {
                throw new BizException("编辑失败，活动库存不足");
            }

            // 扣减库存
            boolean success = receiptRepository.incrementRemainCount(activity.getId(), -additionalStock);
            if (!success) {
                throw new BizException("库存锁定失败，请重试");
            }

            logger.info("编辑小票增加库存锁定成功，ActivityId: {}, 增加库存: {}", activity.getId(), additionalStock);

        } finally {
            redisTemplate.releaseLock(stock_lock_key);
        }
    }


    /**
     * 批量编辑消费小票
     */
    public Boolean batchEditReceipt(BatchEditReceiptRequest request) {
        // 参数验证
        if (request.getReceiptDetails() == null || request.getReceiptDetails().isEmpty()) {
            throw new BizException("小票详情列表不能为空");
        }

        // 分批处理，避免内存问题
        final int BATCH_SIZE = 100;
        List<ReceiptDetailInfo> receiptDetails = request.getReceiptDetails();

        // 一次性创建ID映射和ID列表，避免重复遍历
        Map<Long, ReceiptDetailInfo> receiptDetailMap = new HashMap<>();
        List<Long> receiptIds = new ArrayList<>();
        for (ReceiptDetailInfo detail : receiptDetails) {
            Long id = detail.getId();
            receiptIds.add(id);
            receiptDetailMap.put(id, detail);
        }

        int totalBatches = (receiptIds.size() + BATCH_SIZE - 1) / BATCH_SIZE;

        // 分布式锁，防止并发
        var lock_key = "batch_edit_receipt_lock:" + request.getMallID() + "_" + getCurrUser().getId();
        var lock = redisTemplate.getLock(lock_key, LOCK_WAIT_TIME, BATCH_LOCK_LEASE_TIME);
        if (!Boolean.TRUE.equals(lock)) {
            throw new BizException("请勿重复提交");
        }

        // 记录操作日志
        logger.info("开始批量编辑小票，用户ID: {}, 商场ID: {}, 小票数量: {}, 分批数: {}",
                   getCurrUser().getId(), request.getMallID(), receiptIds.size(), totalBatches);

        List<Long> failedReceiptIds = new ArrayList<>();
        int successCount = 0;

        try {
            // 收集所有成功更新的小票用于批量营销处理
            List<ConsumptionReceipt> updatedReceipts = new ArrayList<>();

            for (int batchIndex = 0; batchIndex < totalBatches; batchIndex++) {
                int startIndex = batchIndex * BATCH_SIZE;
                int endIndex = Math.min(startIndex + BATCH_SIZE, receiptIds.size());
                List<Long> batchIds = receiptIds.subList(startIndex, endIndex);

                logger.info("处理第 {}/{} 批，小票ID范围: {} - {}", batchIndex + 1, totalBatches, startIndex, endIndex - 1);

                // 批量查询需要编辑的小票
                List<ConsumptionReceipt> receipts = consumptionReceiptRepository.findByIdsAndMallId(batchIds, request.getMallID());
                if (receipts.isEmpty()) {
                    logger.warn("第 {} 批未找到需要编辑的小票信息，跳过", batchIndex + 1);
                    failedReceiptIds.addAll(batchIds);
                    continue;
                }

                // 处理每个小票
                for (ConsumptionReceipt receipt : receipts) {
                    try {
                        receipt = receipt.CreateEntity(true);

                        // 设置详细字段信息
                        setReceiptDetailFields(receipt, receiptDetailMap.get(receipt.getId()));

                        // 设置request中的通用字段
                        setCommonFields(receipt, request);

                        // 更新数据库
                        if (consumptionReceiptRepository.updateById(receipt)) {
                            successCount++;
                            updatedReceipts.add(receipt);
                        } else {
                            failedReceiptIds.add(receipt.getId());
                            logger.warn("更新小票失败，小票ID: {}", receipt.getId());
                        }
                    } catch (Exception ex) {
                        failedReceiptIds.add(receipt.getId());
                        logger.warn("处理小票异常，小票ID: {}, 错误: {}", receipt.getId(), ex.getMessage(), ex);
                    }
                }

            }


            // 发送小票分发消息
            try {
                // 批量查询需要编辑的小票
                List<ConsumptionReceipt> receipts = consumptionReceiptRepository.findByActivityIdAndEnterId(request.getMallID(), request.getReceiptActivityId()
                        , request.getEnterId());
                if (!CollectionUtils.isEmpty(receipts)) {
                    sendReceiptDistributionMessage(receipts);
                }

            } catch (Exception msgEx) {
                logger.warn("发送小票分发消息失败，小票录入ID: {}, 错误: {}", request.getEnterId(), msgEx.getMessage(), msgEx);
                // 消息发送失败不影响主流程
            }


            // 批量调用营销服务
            //todo 批量 查询 营销结果 ，当前操作，不能获取到结果，注释相关逻辑
//            if (!updatedReceipts.isEmpty()) {
//                    logger.info("开始批量调用营销服务，小票数量: {}", updatedReceipts.size());
//                    // 构建营销请求
//                    GetReceiptMarketingRequest getReceiptMarketingRequest = new GetReceiptMarketingRequest();
//                    getReceiptMarketingRequest.setMallID(request.getMallID());
//                    getReceiptMarketingRequest.setUserID(getCurrUser().getId());
//                    getReceiptMarketingRequest.setActivityNumber(String.valueOf(updatedReceipts.get(0).getReceiptActivityId()));
//                    // 收集所有交易ID
////                    List<String> transactionIds = updatedReceipts.stream()
////                            .map(ConsumptionReceipt::getDataHash)
////                            .collect(Collectors.toList());
////                    getReceiptMarketingRequest.setTransactionIds(transactionIds);
//                    getReceiptMarketingRequest.setTransactionIds(new ArrayList<>(){
//                        {
//                            add(request.getEnterId()); //todo 二期，将单条小票的enterId作为transactionIds传入
//                        }
//                    });
//                    var receiptMarketingResult = imssend3Client.getReceiptMarketingResult(getReceiptMarketingRequest);
//                    if (receiptMarketingResult.code == 1) {
//                        // 处理营销结果
//                        if (receiptMarketingResult.data != null && !receiptMarketingResult.data.isEmpty()) {
//                            Map<String, ConsumptionReceipt> receiptMap = updatedReceipts.stream()
//                                    .collect(HashMap::new,
//                                            (map, receipt) -> map.put(receipt.getDataHash(), receipt),
//                                            HashMap::putAll);
//                            for (var marketingResult : receiptMarketingResult.data) {
//                                ConsumptionReceipt receipt = receiptMap.get(marketingResult.getTransactionId());
//                                if (receipt != null) {
//                                    // 根据营销结果的status更新小票状态
//                                    // 1:营销成功 2:营销失败 3:累积中
//                                    Integer newStatus = marketingResult.getStatus();
//                                    ConsumptionReceipt entity = ConsumptionReceipt.CreateEntity(ConsumptionReceipt.class);
//                                    entity.setId(receipt.getId());
//                                    entity.setStatus(newStatus);
//                                    entity.setPlanId(marketingResult.getPlanID());
//
//                                    // 当status是2（营销失败）或3（累计中）时，需要把该活动的剩余数量加1
//                                    if ((newStatus == 2 || newStatus == 3) && receipt.getReceiptActivityId() != null && !receipt.getReturnStock()) {
//                                        try {
//                                            //todo 更新店铺统计数据; 营销失败，还原商户统计
//                                            incrementReceiptStatistics(receipt, -1);
//                                            entity.setReturnStock(true);
//
//                                            if(receipt.getInventoryLocked() > 0 ){
//                                                boolean success = receiptRepository.incrementRemainCount(receipt.getReceiptActivityId(), 1);
//                                                if (success) {
//                                                    String statusDesc = newStatus == 2 ? "营销失败" : "累计中";
//                                                    logger.info("{}，活动ID: {} 剩余数量已加1，返回库存状态已更新", statusDesc, receipt.getReceiptActivityId());
//                                                } else {
//                                                    String statusDesc = newStatus == 2 ? "营销失败" : "累计中";
//                                                    logger.warn("{}时增加活动剩余数量失败，活动ID: {}", statusDesc, receipt.getReceiptActivityId());
//                                                }
//                                            }
//
//                                        } catch (Exception e) {
//                                            String statusDesc = newStatus == 2 ? "营销失败" : "累计中";
//                                            logger.warn("{}时增加活动剩余数量失败，活动ID: {}, 错误: {}",
//                                                       statusDesc, receipt.getReceiptActivityId(), e.getMessage(), e);
//                                        }
//                                    }
//
//                                    defaualVal(entity);
//                                    consumptionReceiptRepository.updateById(entity);
//                                }
//                            }
//                        }
//                    }
//            }

            // 记录操作结果
            logger.info("批量编辑小票完成，成功: {}, 失败: {}, 失败的小票ID: {}",
                       successCount, failedReceiptIds.size(), failedReceiptIds);
            // 如果有失败的小票，抛出异常并提供详细信息
            if (!failedReceiptIds.isEmpty()) {
                throw new BizException(String.format("批量编辑部分失败，成功: %d, 失败: %d, 失败的小票ID: %s",
                                                   successCount, failedReceiptIds.size(),
                                                   failedReceiptIds.size() > 10 ? failedReceiptIds.subList(0, 10) + "..." : failedReceiptIds));
            }
        } catch (BizException ex) {
            // 重新抛出业务异常
            throw ex;
        } catch (Exception ex) {
            logger.warn("批量编辑小票发生未知异常，用户ID: {}, 商场ID: {}", getCurrUser().getId(), request.getMallID(), ex);
            throw new BizException("批量编辑小票失败: " + ex.getMessage());
        } finally {
            redisTemplate.releaseLock(lock_key);
            logger.info("释放分布式锁: {}", lock_key);
        }

        return true;
    }
    /**
     * 设置小票详细字段信息
     */
    private void setReceiptDetailFields(ConsumptionReceipt receipt, ReceiptDetailInfo detailInfo) {
        if (detailInfo == null) {
            return;
        }
        //10.28 小票信息需要通过小票保存按钮更新
//        if (detailInfo.getConsumptionTime() != null) {
//            receipt.setConsumptionTime(detailInfo.getConsumptionTime());
//        }
//        if (detailInfo.getConsumptionAmount() != null) {
//            receipt.setConsumptionAmount(detailInfo.getConsumptionAmount());
//
//            receipt.setConsumptionAmountLong(detailInfo.getConsumptionAmount() != null ?
//                    detailInfo.getConsumptionAmount().multiply(new BigDecimal(100)).longValue() : null);
//            receipt.setMarketingAmountLong(detailInfo.getConsumptionAmount() != null ?
//                    detailInfo.getConsumptionAmount().multiply(new BigDecimal(100)).longValue() : null);
//
//        }
//        if (detailInfo.getConsumptionStoreId() != null) {
//            receipt.setConsumptionStoreId(detailInfo.getConsumptionStoreId());
//        }
//        if (StringUtils.isNotBlank(detailInfo.getConsumptionStoreName())) {
//            receipt.setConsumptionStoreName(detailInfo.getConsumptionStoreName());
//        }
        if (StringUtils.isNotBlank(detailInfo.getTransactionSerialNumber())) {
            receipt.setTransactionSerialNumber(detailInfo.getTransactionSerialNumber());
        }
        if (StringUtils.isNotBlank(detailInfo.getPos())) {
            receipt.setPos(detailInfo.getPos());
        }
        if (detailInfo.getIsBonus() != null) {
            receipt.setIsBonus(detailInfo.getIsBonus());
        }
        if (detailInfo.getIsDepositForm() != null) {
            receipt.setIsDepositForm(detailInfo.getIsDepositForm());
        }
        if (StringUtils.isNotBlank(detailInfo.getReceiptUrl())) {
            receipt.setReceiptUrl(detailInfo.getReceiptUrl());
        }
        if (StringUtils.isNotBlank(detailInfo.getDesc())) {
            receipt.setDesc(detailInfo.getDesc());
            if (detailInfo.getReceiveType() != null) {
                receipt.setReceiveType(detailInfo.getReceiveType());
            }
        }
    }

    /**
     * 设置通用字段信息
     */
    private void setCommonFields(ConsumptionReceipt receipt, BatchEditReceiptRequest request) {
        if (request.getUserId() != null) {
            receipt.setUserId(request.getUserId());
        }
        if (StringUtils.isNotBlank(request.getMobile())) {
            receipt.setMobile(request.getMobile());
        }
        if (StringUtils.isNotBlank(request.getCardNo())) {
            receipt.setCardNo(request.getCardNo());
        }
        if (request.getReceiptActivityId() != null) {
            receipt.setReceiptActivityId(request.getReceiptActivityId());
        }
        if (StringUtils.isNotBlank(request.getReceiptActivityName())) {
            receipt.setReceiptActivityName(request.getReceiptActivityName());
        }
        if (request.getConciergeId() != null) {
            receipt.setConciergeId(request.getConciergeId());
        }
        if (StringUtils.isNotBlank(request.getConciergeName())) {
            receipt.setConciergeName(request.getConciergeName());
        }
        if (request.getClassifyId() != null) {
            receipt.setClassifyId(request.getClassifyId());
        }
        receipt.setStatus(4);
        // 重新生成数据哈希值（因为相关字段可能发生变化）
        receipt.setDataHash(generateDataHash(receipt));
        defaualVal(receipt);
    }

    /**
     * 分页查询消费小票列表
     */
    public Pager<ReceiptListResponse> getReceiptList(ReceiptListPageRequest request) {

        //校验时间
        if(request.getCreateStartTime() == null || request.getCreateEndTime() == null){
            throw new BizException(0, "仅支持查询三个月的记录");
        }
        Period period = Period.between(request.getCreateStartTime().toLocalDate(), request.getCreateEndTime().toLocalDate());
        if(period.getYears() >= 1 || period.getMonths() >= 3){
            throw new BizException(0, "仅支持查询时间跨度为三个月内的记录");
        }

        var response = consumptionReceiptRepository.getReceiptList(request);

        return response;

    }


    /**
     * 查询小票累计消费金额
     */
    public BigDecimal getReceiptAmount(ReceiptListPageRequest request) {

        var response = consumptionReceiptRepository.getReceiptAmount(request);

        return response;

    }

    /**
     * 导出消费小票列表
     */
    public BizResult exportReceiptList(ReceiptListPageRequest request) {
        // 全量查询
        request.setPageSize(0);
        Pager<ReceiptListResponse> data = getReceiptList(request);
        List<ReceiptListResponse> receiptList = data.getData();
        if (receiptList.isEmpty()) {
            throw new BizException(0, "导出数据为空");
        }
        // 转换为导出DTO - 使用自定义映射避免严格匹配问题
        List<ReceiptListExportDto> exportList = new ArrayList<>();
        for (ReceiptListResponse response : receiptList) {
            ReceiptListExportDto dto = new ReceiptListExportDto();

            // 只映射存在对应setter的字段
            if (response.getId() != null) dto.setId(response.getId());
            if (response.getEnterId() != null) dto.setEnterId(response.getEnterId());
            if (response.getCardNo() != null) dto.setCardNo(response.getCardNo());
            if (response.getMobile() != null) dto.setMobile(response.getMobile());
            if (response.getReceiptActivityId() != null) dto.setReceiptActivityId(response.getReceiptActivityId());
            if (response.getReceiptActivityName() != null) dto.setReceiptActivityName(response.getReceiptActivityName());
            if (response.getConsumptionTime() != null) dto.setConsumptionTime(response.getConsumptionTime());
            if (response.getConsumptionAmount() != null) dto.setConsumptionAmount(response.getConsumptionAmount());
            if (response.getConsumptionStoreId() != null) dto.setConsumptionStoreId(response.getConsumptionStoreId());
            if (response.getConsumptionStoreName() != null) dto.setConsumptionStoreName(response.getConsumptionStoreName());
            if (response.getTransactionSerialNumber() != null) dto.setTransactionSerialNumber(response.getTransactionSerialNumber());
            if (response.getPos() != null) dto.setPos(response.getPos());
            if (response.getIsBonus() != null) dto.setIsBonus(response.getIsBonus());
            if (response.getIsDepositForm() != null) dto.setIsDepositForm(response.getIsDepositForm());
            if (response.getReceiptUrl() != null) dto.setReceiptUrl(response.getReceiptUrl());
            if (response.getReceiveType() != null) dto.setReceiveType(response.getReceiveType());
            if (response.getStatus() != null) dto.setStatus(response.getStatus());
            if (response.getCreateTime() != null) dto.setCreateTime(response.getCreateTime());
            if (response.getCreator() != null) dto.setCreator(response.getCreator());
            if (response.getDesc() != null) dto.setDesc(response.getDesc());
            if (response.getUserId() != null) dto.setUserId(response.getUserId());
            if (response.getPlanId() != null) dto.setPlanId(response.getPlanId());
            if (response.getProjectID() != null) dto.setProjectID(response.getProjectID());
            if (response.getDataHash() != null) dto.setDataHash(response.getDataHash());
            if (response.getReturnStock() != null) dto.setReturnStock(response.getReturnStock());
            //礼宾台
            if (response.getConciergeName() != null) dto.setConciergeName(response.getConciergeName());
            //小票分类
            if (response.getClassifyName() != null) dto.setClassifyName(response.getClassifyName());

            if (response.getMarketingAmount() != null) dto.setMarketingAmount(response.getMarketingAmount());
            if (response.getEnterId() != null) dto.setEnterNo(response.getEnterId());


            exportList.add(dto);
        }
        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(getCurrUser().getId());
        addExportRequest.setUserName(getCurrUser().getName());
        addExportRequest.setMallID(request.getMallID());
        addExportRequest.setExportType(20123);
        addExportRequest.setFilterExp(JsonUtil.obj2String(request));
        addExportRequest.setGroupID(0L);
        commonUploadUtil.exportExcel(exportList, addExportRequest,
                "消费小票" + DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx",
                ExcelUtil.XLSX, ReceiptListExportDto.class);
        return new BizResult<>();
    }

    /**
     * 查询用户信息
     */
    public QueryUserResponse queryUser(QueryUserRequest request) {
        try {
            // 获取会员卡信息
            GetMallCardResponse mallCardResponse = getMallCardInfo(request);

            var userRequest = new SearchUserRequest();
            userRequest.setMallID(request.getMallID());
            userRequest.setUserId(mallCardResponse.getUID());

            var userInfo = searchUser(userRequest);
            // 构建响应对象
            return buildQueryUserResponse(mallCardResponse, request.getMallID(), userInfo.getNickName());
        } catch (Exception e) {
            throw new BizException("查询用户信息失败：" + e.getMessage());
        }
    }

    /**
     * 获取会员卡信息
     */
    private GetMallCardResponse getMallCardInfo(QueryUserRequest request) {
        GetMallCardResponse mallCardResponse;

        // 根据卡号或手机号查询用户信息
        if (StringUtils.isNotBlank(request.getCardNo())) {
            // 使用卡号查询
            mallCardResponse = getMallcardByCardNo(request.getMallID(), request.getCardNo());
        } else if (StringUtils.isNotBlank(request.getMobile())) {
            // 使用手机号查询
            mallCardResponse = getMallCardByMobile(request.getMallID(), request.getMobile());
        } else {
            throw new BizException("卡号和手机号不能同时为空");
        }

        if (mallCardResponse == null) {
            throw new BizException("未找到用户信息");
        }

        return mallCardResponse;
    }

    /**
     * 构建查询用户响应对象
     */
    private QueryUserResponse buildQueryUserResponse(GetMallCardResponse mallCardResponse, Long mallID, String nickName) {
        QueryUserResponse response = new QueryUserResponse();

        // 设置基本信息
        response.setUserId(mallCardResponse.getUID());
        response.setMobile(mallCardResponse.getMobile());
        response.setCardNo(mallCardResponse.getCardNo());
        response.setCardTitle(mallCardResponse.getCardTitle());
        response.setBonus(mallCardResponse.getBonus());
        response.setApplyTime(mallCardResponse.getApplyTime());
        response.setStatus(mallCardResponse.getStatus());
        response.setCardId(mallCardResponse.getID());

        response.setUserName(mallCardResponse.getUserName());
        response.setNickName(nickName);

        // 查询并设置身份证信息
        setUserIdNumber(response, mallCardResponse, mallID);

        return response;
    }

    /**
     * 设置用户身份证号码
     */
    private void setUserIdNumber(QueryUserResponse response, GetMallCardResponse mallCardResponse, Long mallID) {
        // 统一通过手机号查询用户身份证信息
        if (StringUtils.isNotBlank(mallCardResponse.getMobile())) {
            SearchUserRequest userRequest = new SearchUserRequest();
            userRequest.setMallID(mallID);
            userRequest.setUserId(0L);
            userRequest.setMobile(mallCardResponse.getMobile());
            UserCModel userCModel = searchUser(userRequest);
            response.setIdNum(userCModel.getIdNum());
            response.setPassportNum(userCModel.getRemark2());// 护照号 GetUser接口，取remark2
        }
    }

    /**
     * 生成消费小票的数据哈希值
     * 有流水号：消费时间+消费金额+消费店铺ID+活动ID+交易流水号
     * 无流水号：消费时间+消费金额+消费店铺ID+活动ID（原逻辑不变）
     */
    private String generateDataHash(ConsumptionReceipt receipt) {
        String hashString = receipt.getConsumptionTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"))
                + receipt.getConsumptionAmount().toString()
                + receipt.getConsumptionStoreId().toString()
                + receipt.getReceiptActivityId().toString();
        if (receipt.getTransactionSerialNumber() != null && !receipt.getTransactionSerialNumber().isEmpty()) {
            hashString += receipt.getTransactionSerialNumber();
        }
        return DigestUtils.md5DigestAsHex(hashString.getBytes());
    }


    /**
     * 发送小票分发事件消息
     * 合并分发 小票消息
     * MarketingAmount; 营销金额
     * ConciergeId;礼宾台ID
     * ConciergeName; 礼宾台名称
     * ReceiptNumber；小票张数；
     * EnterNo;小票录入批次ID；
     * CreatorID；操作人ID；
     * Creator；操作人
     */
    public void sendReceiptDistributionMessage(List<ConsumptionReceipt> consumptionReceiptList) {
        try {

            ConsumptionReceipt consumptionReceipt = consumptionReceiptList.get(0);
            Long consumptionAmountLong = consumptionReceiptList.stream().mapToLong(ConsumptionReceipt::getConsumptionAmountLong).sum();
            Long marketingAmountLong = consumptionReceiptList.stream().mapToLong(ConsumptionReceipt::getMarketingAmountLong).sum();
            BigDecimal consumptionAmount = BigDecimal.valueOf(consumptionAmountLong).divide(BigDecimal.valueOf(100), 2, RoundingMode.HALF_UP);
            BigDecimal marketingAmount = BigDecimal.valueOf(marketingAmountLong).divide(BigDecimal.valueOf(100), 2, RoundingMode.HALF_UP);


            // 构建MQ消息参数
            Map<String, Object> parameters = new HashMap<>();
            parameters.put("EventTime",LocalDateTime.now());
            parameters.put("MallID", consumptionReceipt.getMallid());
            parameters.put("UserID", consumptionReceipt.getUserId());
            parameters.put("ShopID", consumptionReceipt.getConsumptionStoreId());
            parameters.put("ShopName",consumptionReceipt.getConsumptionStoreName());
//            GetShopInfoRequest getShopInfoRequest = new GetShopInfoRequest();
//            getShopInfoRequest.MallID = consumptionReceipt.getMallid();
//            getShopInfoRequest.ShopID = consumptionReceipt.getConsumptionStoreId();
//            ResponseModel<ShopInfoModel> shopInfo_res = mallClient.GetShopInfo(getShopInfoRequest);
//            if (shopInfo_res.getCode() == 1 && shopInfo_res.getData() != null){
//                parameters.put("ShopCode",shopInfo_res.getData().ShopCode);
//                parameters.put("FloorName",shopInfo_res.getData().FloorName);
//                parameters.put("BlockName",shopInfo_res.getData().BlockName);
//                parameters.put("CommercialTypeName",shopInfo_res.getData().CommercialTypeName);
//                parameters.put("SubCommercialTypeName",shopInfo_res.getData().SubCommercialTypeName);
//            }
            parameters.put("ConsumptionTime", DateTimeUtil.getLocalDateTimeToStr(consumptionReceipt.getConsumptionTime(), DateTimeUtil.DATETIME_FORMAT));
            parameters.put("ConsumptionAmount", consumptionAmount);

            //todo 二期 新增字段
            parameters.put("MarketingAmount", marketingAmount);
            parameters.put("ConciergeId", consumptionReceipt.getConciergeId());
            parameters.put("ConciergeName", consumptionReceipt.getConciergeName());
            parameters.put("ReceiptNumber", consumptionReceiptList.size());
            parameters.put("EnterNo", consumptionReceipt.getEnterId());
            parameters.put("CreatorID", consumptionReceipt.getUpdatorId());
            parameters.put("Creator", consumptionReceipt.getUpdator());

            parameters.put("TransactionSerialNumber", consumptionReceipt.getTransactionSerialNumber());
            parameters.put("TransactionId", consumptionReceipt.getEnterId());//consumptionReceipt.getDataHash()); // 使用由消费时间+消费金额+消费店铺ID+活动ID进行MD5加密生成作为交易ID
            parameters.put("POS", consumptionReceipt.getPos());
            parameters.put("IsBonus", consumptionReceipt.getIsBonus());
            parameters.put("IsDepositForm", consumptionReceipt.getIsDepositForm());
            parameters.put("ActivityNumber", consumptionReceipt.getReceiptActivityId());
            parameters.put("ActivityName", consumptionReceipt.getReceiptActivityName());
            parameters.put("ReceiveType", consumptionReceipt.getReceiveType());
            parameters.put("Desc", consumptionReceipt.getDesc());
            // 发送MQ消息
            mqMessageUtil.sendMessage("ReceiptDistribution", parameters);
        } catch (Exception e) {
            // MQ消息发送失败不影响主流程，只记录日志
            logger.warn("发送小票分发事件MQ消息失败，小票ID: {}, 错误信息: {}", e.getMessage(), e);
        }
    }

    /**
     * 小票调用积分逻辑
     */
    private void processReceiptBonusForDistribution(ConsumptionReceipt consumptionReceipt) {
        try {
                // 检查小票是否已经积分过（每张小票最多只能积分一次）
                // 先按三要素查出已积分候选集，再用 TSN 组合规则判断是否为同一张，与判重逻辑保持一致
                List<ConsumptionReceipt> bonusCandidates = consumptionReceiptRepository.findBonusReceiptCandidates(
                    consumptionReceipt.getMallid(),
                    consumptionReceipt.getConsumptionTime(),
                    consumptionReceipt.getConsumptionAmount(),
                    consumptionReceipt.getConsumptionStoreId()
                );
                boolean alreadyBonused = bonusCandidates.stream()
                    .anyMatch(c -> duplicationValidator.isSameReceipt(consumptionReceipt.getTransactionSerialNumber(), c));
                if (!alreadyBonused) {
                    // 创建积分消费请求对象
                    SpendConsumeRequest spendConsumeRequest = createSpendConsumeRequestForDistribution(consumptionReceipt);
                    // 调用积分服务
                    var consumeRes = clientuser.SpendConsumeV2(spendConsumeRequest);
                    ConsumptionReceipt entity = ConsumptionReceipt.CreateEntity(ConsumptionReceipt.class);
                    entity.setId(consumptionReceipt.getId());
                    if (consumeRes.getCode() == 1) {
                        // 积分成功，更新积分状态
                        entity.setBonusStatus(1);
                    } else {
                        entity.setBonusStatus(2);
                    }
                    defaualVal(entity);
                    consumptionReceiptRepository.updateById(entity);
                }
        } catch (Exception e) {
            // 积分处理失败不影响主流程，只记录日志
            logger.warn("处理小票积分逻辑失败，小票ID: {}, 错误信息: {}",
                consumptionReceipt.getId(), e.getMessage(), e);
        }
    }

    /**
     * 创建积分消费请求对象（用于分发消息时）
     */
    private SpendConsumeRequest createSpendConsumeRequestForDistribution(ConsumptionReceipt consumptionReceipt) {
        SpendConsumeRequest spendConsumeRequest = new SpendConsumeRequest();
        spendConsumeRequest.MallID = consumptionReceipt.getMallid();
        spendConsumeRequest.UserID = consumptionReceipt.getUserId();
        spendConsumeRequest.ShopID = consumptionReceipt.getConsumptionStoreId();
        spendConsumeRequest.ShopCode = ""; // 可根据需要设置商户编码
        spendConsumeRequest.PayAmount = consumptionReceipt.getConsumptionAmount().doubleValue();
        spendConsumeRequest.TradeNO = consumptionReceipt.getDataHash(); // 由消费时间+消费金额+消费店铺ID+活动ID进行MD5加密生成唯一值
        spendConsumeRequest.TradeSerialNo = consumptionReceipt.getDataHash();
        spendConsumeRequest.TradeTime = consumptionReceipt.getConsumptionTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        spendConsumeRequest.Channel = 6; // crm后台 6：线下CRM
        spendConsumeRequest.BonusChannel = 6; // 用户中心 3：客服台积分 6：线下CRM
        spendConsumeRequest.TotalAmount = consumptionReceipt.getConsumptionAmount().doubleValue();
        spendConsumeRequest.IsComplate = true;
        spendConsumeRequest.PromotionAmount = 0.0; // 优惠金额，可根据需要设置
        return spendConsumeRequest;
    }

    /**
     * 获取小票计划列表
     */
    public ReceiptPlanListResponse getReceiptPlanList(GetReceiptPlanListRequest request) {
        try {
            var result = imssend3Client.getReceiptPlanList(request);
            if (result.code == 1) {
                // 业务验证：确保所选的小票活动只能匹配到唯一的一个MA营销计划
                var planList = result.data;

                if (planList == null || planList.isEmpty()) {
                    throw new BizException("所选小票活动未匹配到MA营销计划");
                }

                if (planList.size() > 1) {
                    // 收集所有计划ID
                    String planIds = planList.stream()
                            .map(plan -> String.valueOf(plan.getPlanID()))
                            .collect(java.util.stream.Collectors.joining("，"));
                    throw new BizException("所选小票活动匹配到多个MA营销计划（计划ID：" + planIds + "）");
                }

                // 只有匹配到唯一一个营销计划时才正常返回
                ReceiptPlanListDTO plan = planList.get(0);

                // 检查营销计划状态，1启用 2禁用
                if (plan.getStatus() != null && plan.getStatus() == 2) {
                    throw new BizException("绑定的营销计划已禁用，请开启后再选择");
                }

                var response = ModelConverterUtil.toVo(plan, ReceiptPlanListResponse.class);
                if(plan.getEventRule() != null && !CollectionUtils.isEmpty(plan.getEventRule().getEventRuleFilters())) {
                    // 查找"单笔每满"营销规则（Op为everyEQMulti），如果存在多个每满规则，只返回第一条
                    EventRuleFilterDTO everyEQMultiRule = null;
                    for (EventRuleFilterDTO ruleFilterDTO : plan.getEventRule().getEventRuleFilters()) {
                        if ("everyEQMulti".equals(ruleFilterDTO.getOp())) {
                            everyEQMultiRule = ruleFilterDTO;
                            break; // 只返回第一条每满规则
                        }
                    }

                    // 如果找到了每满规则，则设置到响应中
                    if (everyEQMultiRule != null && !CollectionUtils.isEmpty(everyEQMultiRule.getValues())) {
                        response.setEventRuleValue(everyEQMultiRule.getValues().get(0));
                    }
                }

                return response;
            } else {
                throw new BizException("获取小票计划列表失败：" + result.data);
            }
        } catch (Exception e) {
            logger.warn("调用获取小票计划列表接口失败，请求参数: {}, 错误信息: {}",
                JsonUtil.obj2String(request), e.getMessage(), e);
            throw new BizException("获取小票计划列表失败：" + e.getMessage());
        }
    }

    /**
     * 批量获取小票营销结果
     */
    public List<ReceiptMarketingResultDTO> getReceiptMarketingResult(GetReceiptMarketingRequestWithEnterId request) {
        try {
            GetReceiptMarketingRequest getReceiptMarketingRequest = new GetReceiptMarketingRequest();
            getReceiptMarketingRequest.setUserID(request.getUserID());
            getReceiptMarketingRequest.setMallID(request.getMallID());
            getReceiptMarketingRequest.setActivityNumber(request.getActivityNumber());
//            getReceiptMarketingRequest.setTransactionIds(request.getTransactionIds());
            getReceiptMarketingRequest.setTransactionIds(new ArrayList<>(){
                {
                    add(request.getEnterId()); //todo 二期，将单条小票的enterId作为transactionIds传入
                }
            });
            var result = imssend3Client.getReceiptMarketingResult(getReceiptMarketingRequest);
            if (result.code == 1) {
                // 根据返回的营销结果更新ConsumptionReceipt并填充消费信息
                return updateConsumptionReceiptStatusAndEnrichData(result.data, request.getEnterId());
            } else {
                throw new BizException("获取小票营销结果失败：" + result.data);
            }
        } catch (Exception e) {
            logger.warn("调用获取小票营销结果接口失败，请求参数: {}, 错误信息: {}",
                    JsonUtil.obj2String(request), e.getMessage(), e);
            throw new BizException("获取小票营销结果失败：" + e.getMessage());
        }
    }

    /**
     * 批量获取小票营销结果
     */
    public ReceiptMarketingResultByEnterIDResponse getReceiptMarketingResultByEnterID(GetReceiptMarketingRequestWithEnterId request) {
        try {
            GetReceiptMarketingRequest getReceiptMarketingRequest = new GetReceiptMarketingRequest();
            getReceiptMarketingRequest.setUserID(request.getUserID());
            getReceiptMarketingRequest.setMallID(request.getMallID());
            getReceiptMarketingRequest.setActivityNumber(request.getActivityNumber());
//            getReceiptMarketingRequest.setTransactionIds(request.getTransactionIds());
            getReceiptMarketingRequest.setTransactionIds(new ArrayList<>(){
              {
                   add(request.getEnterId()); //todo 二期，将单条小票的enterId作为transactionIds传入
               }
            });
            var result = imssend3Client.getReceiptMarketingResult(getReceiptMarketingRequest);
            if (result.code == 1) {
                // 根据返回的营销结果更新ConsumptionReceipt并填充消费信息
                List<ReceiptMarketingResultDTO> resultDTOList = updateConsumptionReceiptStatusAndEnrichData(result.data, request.getEnterId());
                if(!CollectionUtils.isEmpty(resultDTOList)){

                    ReceiptMarketingResultDTO resultDto = resultDTOList.get(0);
                    ReceiptMarketingResultByEnterIDResponse response = new ReceiptMarketingResultByEnterIDResponse();

                    List<ConsumptionReceipt> receiptList = consumptionReceiptRepository.findByActivityIdAndEnterId(request.getMallID(), Long.valueOf(request.getActivityNumber()), request.getEnterId());
                    if(!CollectionUtils.isEmpty(receiptList)){
                        response.setReceiptNumber(receiptList.size());
                        ConsumptionReceipt receipt = receiptList.get(0);
                        Long consumptionAmountLong = receiptList.stream().mapToLong(ConsumptionReceipt::getConsumptionAmountLong).sum();
                        Long marketingAmountLong = receiptList.stream().mapToLong(ConsumptionReceipt::getMarketingAmountLong).sum();
                        BigDecimal consumptionAmount = BigDecimal.valueOf(consumptionAmountLong).divide(BigDecimal.valueOf(100), 2, RoundingMode.HALF_UP);
                        BigDecimal marketingAmount = BigDecimal.valueOf(marketingAmountLong).divide(BigDecimal.valueOf(100), 2, RoundingMode.HALF_UP);

                        response.setConsumptionAmount(consumptionAmount);
                        response.setMarketingAmount(marketingAmount);
                        response.setCreateTime(receipt.getCreateTime());
                    }

                    response.setEnterId(request.getEnterId());
                    response.setStatus(resultDto.getStatus());
                    response.setPlanID(resultDto.getPlanID());
                    response.setMessage(resultDto.getMessage());

                    return response;
                }

                return null;
            } else {
                throw new BizException("获取小票营销结果失败：" + result.msg);
            }
        } catch (Exception e) {
            logger.warn("调用获取小票营销结果接口失败，请求参数: {}, 错误信息: {}",
                    JsonUtil.obj2String(request), e.getMessage(), e);
            throw new BizException("获取小票营销结果失败：" + e.getMessage());
        }
    }

    /**
     * 根据营销结果更新ConsumptionReceipt的状态和计划ID，并丰富返回数据
     */
    private List<ReceiptMarketingResultDTO> updateConsumptionReceiptStatusAndEnrichData(List<ReceiptMarketingResultDTO> marketingResults, String enterId) {
        if (marketingResults == null || marketingResults.isEmpty()) {
            return marketingResults;
        }
        for (ReceiptMarketingResultDTO marketingResult : marketingResults) {
            // 根据transactionId和enterId查找对应的ConsumptionReceipt记录
            List<ConsumptionReceipt> receiptList = consumptionReceiptRepository.findByDataHash(marketingResult.getTransactionId(), enterId);
            if (!CollectionUtils.isEmpty(receiptList)) {

                for (ConsumptionReceipt receipt : receiptList) {
                    Integer newStatus = marketingResult.getStatus();
                    // 当status是2（营销失败）或3（累计中）时，需要把该活动的剩余数量加1
                    // 更新状态和计划ID
                    ConsumptionReceipt entity = ConsumptionReceipt.CreateEntity(ConsumptionReceipt.class);
                    entity.setId(receipt.getId());
                    entity.setStatus(newStatus);
                    entity.setPlanId(marketingResult.getPlanID());

                    if ((newStatus == 2 || newStatus == 3) && receipt.getReceiptActivityId() != null && !receipt.getReturnStock()) {
                        try {
                            entity.setReturnStock(true);

                            if(receipt.getInventoryLocked() > 0){
                                boolean success = receiptRepository.incrementRemainCount(receipt.getReceiptActivityId(), receipt.getInventoryLocked());
                                if (success) {
                                    String statusDesc = newStatus == 2 ? "营销失败" : "累计中";
                                    logger.info("receiptRepositoryIncrementRemainCount:{}，活动ID: {} 剩余数量已加{}，返回库存状态已更新", statusDesc, receipt.getReceiptActivityId(), receipt.getInventoryLocked());
                                } else {
                                    String statusDesc = newStatus == 2 ? "营销失败" : "累计中";
                                    logger.warn("{}时增加活动剩余数量失败，活动ID: {}", statusDesc, receipt.getReceiptActivityId());
                                }
                            }
                        } catch (Exception e) {
                            String statusDesc = newStatus == 2 ? "营销失败" : "累计中";
                            logger.warn("{}时增加活动剩余数量失败，活动ID: {}, 错误: {}",
                                    statusDesc, receipt.getReceiptActivityId(), e.getMessage(), e);
                        }
                    }
                    defaualVal(entity);
                    // 保存更新
                    consumptionReceiptRepository.updateById(entity);
                    // 当status是1（成功）且小票选择积分时，调用消费积分接口 // 移除 或3（累积中）发积分  //当前小票 未积分
                    if (newStatus == 1 && Boolean.TRUE.equals(receipt.getIsBonus()) && receipt.getBonusStatus() != 1) {
                        processReceiptBonusForDistribution(receipt);
                    }
                }

                //todo 更新店铺统计数据; 营销失败，还原商户统计
                Map<Long, ConsumptionReceipt> receiptMap = receiptList.stream()
                          .collect(HashMap::new, (map, receipt) -> map.put(receipt.getConsumptionStoreId(), receipt),
                                     HashMap::putAll);
                //同一批次，每店铺仅还原一次 库存；
                for (Long storeId : receiptMap.keySet()) {
                    ConsumptionReceipt receipt = receiptMap.get(storeId);
                    ConsumptionReceipt dbReceipt = consumptionReceiptRepository.queryById(receipt.getId(), true);
                    //营销失败，还原库存 并且没有还原过库存
                    if((dbReceipt.getStatus() == 2 || dbReceipt.getStatus() == 3) && !receipt.getReturnStock()){
                        receiptPointsStatisticsRepository.incrementStatistics(
                                receipt.getMallid(), receipt.getConsumptionStoreId(), receipt.getReceiptActivityId(), receipt.getConsumptionTime().toLocalDate()
                                , -1);
                    }

                }

            }
        }
        return marketingResults;
    }

    /**
     * 根据录入ID查询小票列表
     */
    public List<ReceiptListResponse> getReceiptByEnterId(QueryReceiptByEnterIdRequest request) {
        try {
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                    .and("enterId").is(request.getEnterId());
            // 根据queryAll参数决定是否过滤状态
            if (!request.getQueryAll()) {
                // false时只查询状态为2（营销失败） 和 3 的数据
                //todo 2025-12-10 营销失败查询 修改为 2,3 状态
                criteria.and("status").in(2,3);
            }
            ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
            List<ConsumptionReceipt> receipts = consumptionReceiptRepository.query(criteria, sortFunction);
            // 一次性分离需要处理的小票（优化性能，避免重复Stream操作）
            List<ConsumptionReceipt> status4Receipts = new ArrayList<>();
            List<ConsumptionReceipt> bonusReceipts = new ArrayList<>();

            for (ConsumptionReceipt receipt : receipts) {
                if (receipt.getStatus() != null) {
                    if (receipt.getStatus() == 4) {
                        status4Receipts.add(receipt);
                        // 移除 或3（累积中）发积分
                    } else if (receipt.getStatus() == 1 && Boolean.TRUE.equals(receipt.getIsBonus())) {
                        bonusReceipts.add(receipt);
                    }
                }
            }

            // 处理状态为4的小票（按活动分组处理）
            if (!status4Receipts.isEmpty()) {
                // 按活动ID分组，避免不同活动混合处理
                Map<Long, List<ConsumptionReceipt>> receiptsByActivity = status4Receipts.stream()
                        .filter(receipt -> receipt.getReceiptActivityId() != null)
                        .collect(Collectors.groupingBy(ConsumptionReceipt::getReceiptActivityId));

                for (Map.Entry<Long, List<ConsumptionReceipt>> entry : receiptsByActivity.entrySet()) {
                    List<ConsumptionReceipt> activityReceipts = entry.getValue();
                    if (!activityReceipts.isEmpty()) {
                        try {
                            // 构建请求参数
                            ConsumptionReceipt firstReceipt = activityReceipts.get(0);
                            GetReceiptMarketingRequestWithEnterId marketingRequest = new GetReceiptMarketingRequestWithEnterId();
                            marketingRequest.setMallID(firstReceipt.getMallid());
                            marketingRequest.setUserID(firstReceipt.getUserId());
                            marketingRequest.setActivityNumber(String.valueOf(firstReceipt.getReceiptActivityId()));
                            marketingRequest.setEnterId(firstReceipt.getEnterId());

                            List<String> transactionIds = activityReceipts.stream()
                                    .map(ConsumptionReceipt::getDataHash)
                                    .filter(Objects::nonNull)
                                    .collect(Collectors.toList());

                            if (!transactionIds.isEmpty()) {
                                marketingRequest.setTransactionIds(transactionIds);
                                // 调用getReceiptMarketingResult获取最新数据并自动处理所有业务逻辑
                                getReceiptMarketingResult(marketingRequest);
                            }
                        } catch (Exception e) {
                            logger.warn("处理活动ID: {} 的营销结果失败，错误: {}", entry.getKey(), e.getMessage(), e);
                        }
                    }
                }

                // 重新查询更新后的小票数据以获取最新状态
                receipts = consumptionReceiptRepository.query(criteria, sortFunction);
            } else {
                // 只有当没有状态为4的小票时，才处理原本就是1或3状态的积分小票
                // 处理需要积分的小票（避免重复处理）
                for (ConsumptionReceipt receipt : bonusReceipts) {
                    try {
                        processReceiptBonusForDistribution(receipt);
                    } catch (Exception e) {
                        logger.warn("处理小票积分失败，小票ID: {}, 错误: {}", receipt.getId(), e.getMessage(), e);
                    }
                }
            }
            return ModelConverterUtil.toVos(receipts, ReceiptListResponse.class);
        } catch (Exception e) {
            logger.warn("根据录入ID查询小票列表失败，录入ID: {}, 错误: {}", request.getEnterId(), e.getMessage(), e);
            throw new BizException("查询小票列表失败：" + e.getMessage());
        }
    }


    /**
     * 更新店铺统计数据
     * 统计维度：全局统计店铺，分活动统计店铺，分统计类型统计
     *
     * 修复说明：区分新增和编辑场景，正确处理店铺变更时的统计更新
     *
     * 核心需求：当前批次中如果同一个店铺上传多张小票，那么当前店铺统计仅加1
     *
     * 场景1：新增小票
     *   - 查询同批次同店铺小票数量
     *   - 如果是第1张小票，则增加统计
     *
     * 场景2：编辑小票（店铺未变更）
     *   - 无需更新统计
     *
     * 场景3：编辑小票（店铺变更）
     *   - 原店铺：查询（排除当前小票），如果无其他小票则统计减1
     *   - 新店铺：查询（包含当前小票），如果只有1张小票则统计加1
     *            如果有2张及以上小票，说明该店铺已有统计，不操作
     */
    public void updateStoreStatistics(ConsumptionReceipt originalReceipt, ConsumptionReceipt receipt) {
        try {
            if (receipt == null || receipt.getConsumptionStoreId() == null) {
                return;
            }

            if(originalReceipt != null){
                logger.info("updateStoreStatistics originalReceipt 不为空");
            }else{
                logger.info(" updateStoreStatistics originalReceipt 为空");
            }

            LocalDate receiptDate = receipt.getConsumptionTime().toLocalDate(); //小票录入时间
            Long mallId = receipt.getMallid();
            Long storeId = receipt.getConsumptionStoreId();
            String storeName = receipt.getConsumptionStoreName();
            Long activityId = receipt.getReceiptActivityId();
            String activityName = receipt.getReceiptActivityName();

            boolean isEdit = (originalReceipt != null);

            if (isEdit) {

                logger.info("updateStoreStatistics 店铺统计数据编辑，EnterId: {}, StoreId: {}, OldStoreId: {}, ActivityId: {}, Date: {}, equals:{}",
                        receipt.getEnterId(), storeId, originalReceipt.getConsumptionStoreId(), activityId, receiptDate, Objects.equals(originalReceipt.getConsumptionStoreId(), storeId));

                // 【编辑场景】
                if (originalReceipt.getConsumptionStoreId().longValue() != storeId.longValue()) {
                    // 店铺变更：原店铺还原统计 + 新店铺增加统计

                    // 1. 还原原店铺统计（查询时排除当前小票）
                    Long oldStoreId = originalReceipt.getConsumptionStoreId();
                    LocalDate oldDate = originalReceipt.getConsumptionTime().toLocalDate();

                    Criteria oldCriteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                            .and("enterId").is(receipt.getEnterId())
                            .and("consumptionStoreId").is(oldStoreId)
                            .and(DBConsts.ID).ne(receipt.getId()); // 【关键】排除当前正在编辑的小票
                    long oldStoreCount = consumptionReceiptRepository.count(oldCriteria);

                    if (oldStoreCount == 0) {
                        // 原店铺无其他小票，还原统计
                        boolean decreased = receiptPointsStatisticsRepository.incrementStatistics(
                                mallId, oldStoreId,
                                originalReceipt.getReceiptActivityId(),
                                oldDate, -1);

                        if (!decreased) {
                            logger.warn("编辑店铺变更，还原原店铺统计失败（可能原统计记录不存在），EnterId: {}, StoreId: {}, ActivityId: {}, Date: {}",
                                    receipt.getEnterId(), oldStoreId, originalReceipt.getReceiptActivityId(), oldDate);
                        } else {
                            logger.info("编辑店铺变更，还原原店铺统计成功，EnterId: {}, StoreId: {}, ActivityId: {}, Date: {}",
                                    receipt.getEnterId(), oldStoreId, originalReceipt.getReceiptActivityId(), oldDate);
                        }
                    } else {
                        // 原店铺还有其他小票，不还原统计
                        logger.info("编辑店铺变更，原店铺还有其他小票，不还原统计，EnterId: {}, StoreId: {}, 剩余小票数: {}",
                                receipt.getEnterId(), oldStoreId, oldStoreCount);
                    }

                    // 2. 增加新店铺统计（查询时包含当前小票）
                    Criteria newCriteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                            .and("enterId").is(receipt.getEnterId())
                            .and("consumptionStoreId").is(storeId);
                    long newStoreCount = consumptionReceiptRepository.count(newCriteria);

                    if (newStoreCount == 1) {
                        // 新店铺只有1张小票，需要增加统计
                        updateOrCreateStatistics(mallId, storeId, storeName, activityId, activityName, receiptDate);
                        logger.info("编辑店铺变更，增加新店铺统计，EnterId: {}, StoreId: {}, ActivityId: {}, Date: {}",
                                receipt.getEnterId(), storeId, activityId, receiptDate);
                    } else {
                        // 新店铺已有2张及以上小票，说明该店铺已有统计，不操作
                        logger.info("编辑店铺变更，新店铺已有统计，不增加统计，EnterId: {}, StoreId: {}, 当前小票数: {}",
                                receipt.getEnterId(), storeId, newStoreCount);
                    }
                }
                // 店铺未变更：无需更新统计
            } else {
                // 【新增场景】查询是否为该批次的第一张该店铺小票
                Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                        .and("enterId").is(receipt.getEnterId())
                        .and("consumptionStoreId").is(storeId);
                long receiptCount = consumptionReceiptRepository.count(whereCriteria);

                logger.info("updateStoreStatistics 店铺统计数据，EnterId: {}, StoreId: {}, ActivityId: {}, Date: {}, Count: {}",
                        receipt.getEnterId(), storeId, activityId, receiptDate, receiptCount);
                if (receiptCount == 1) {
                    // 1. 店铺提交小票次数统计
                    updateOrCreateStatistics(mallId, storeId, storeName, activityId, activityName, receiptDate);
                }
            }

            logger.info("店铺统计更新成功，EnterId: {}, StoreId: {}, ActivityId: {}, Date: {}",
                    receipt.getEnterId(), storeId, activityId, receiptDate);

        } catch (Exception e) {
            logger.warn("更新店铺统计失败，EnterId: {}, ReceiptId: {}, StoreId: {}, 错误: {}",
                    receipt.getEnterId(), receipt.getId(), receipt.getConsumptionStoreId(), e.getMessage(), e);
            // 统计失败不影响主流程
        }
    }

    /**
     * 更新或创建统计记录
     */
    private void updateOrCreateStatistics(Long mallId, Long storeId, String storeName,
                                        Long activityId, String activityName,
                                        LocalDate statisticsDate) {
        try {
            // 查找现有统计记录
            ReceiptPointsStatistics existingStat = receiptPointsStatisticsRepository.findByConditions(
                mallId, storeId, activityId, statisticsDate);

            if (existingStat != null) {
                // 更新现有记录
                boolean updated = receiptPointsStatisticsRepository.incrementStatistics(
                    mallId, storeId, activityId, statisticsDate, 1);
                if (!updated) {
                    logger.warn("更新统计记录失败，StoreId: {}, ActivityId: {}, Date: {}",
                        storeId, activityId, statisticsDate);
                }
            } else {
                // 创建新的统计记录
                ReceiptPointsStatistics newStat = createNewStatistics(
                    mallId, storeId, storeName, activityId, activityName,
                    statisticsDate);
                receiptPointsStatisticsRepository.saveEntity(newStat);
                logger.warn("创建统计记录成功，StoreId: {}, ActivityId: {}, Date: {}",
                        storeId, activityId, statisticsDate);
            }
        } catch (Exception e) {
            logger.warn("更新或创建统计记录失败，StoreId: {}, ActivityId: {}, Date: {}, Type: {}, 错误: {}",
                storeId, activityId, statisticsDate, e.getMessage(), e);
        }
    }

    /**
     * 创建新的统计记录
     */
    private ReceiptPointsStatistics createNewStatistics(Long mallId, Long storeId, String storeName,
                                                       Long activityId, String activityName,
                                                       LocalDate statisticsDate) {
        ReceiptPointsStatistics stat = ReceiptPointsStatistics.CreateEntity(ReceiptPointsStatistics.class);
        stat.setMallid(mallId);
        stat.setStoreId(storeId);
        stat.setStoreName(storeName);
        stat.setActivityId(activityId);
        stat.setActivityName(activityName);
        stat.setStatisticsDate(statisticsDate);
        stat.setCounts(1L); //初始为1，后续需要去重处理

        // 设置时间相关字段
        stat.setYear(statisticsDate.getYear());
        stat.setMonth(statisticsDate.getMonthValue());
        stat.setQuarter(getQuarter(statisticsDate));

        defaualVal(stat);

        return stat;
    }

    /**
     * 获取周的开始日期（周一）
     */
    private LocalDate getWeekStart(LocalDate date) {
        return date.minusDays(date.getDayOfWeek().getValue() - 1);
    }

    /**
     * 获取季度
     */
    private int getQuarter(LocalDate date) {
        return (date.getMonthValue() - 1) / 3 + 1;
    }

    /**
     * 获取年中第几周
     */
    private int getWeekOfYear(LocalDate date) {
        return date.get(WeekFields.ISO.weekOfWeekBasedYear());

    }

    /**
     * 验证全局店铺限制
     * 修复说明：排除当前批次的小票，因为同一批次相同店铺只统计一次
     * 问题场景：如果店铺限制1次，提交2张相同店铺的小票时，
     *          第1张保存成功(统计=1)，第2张验证时会发现统计=1而错误拦截
     * 修复方案：有效次数 = 统计表总数 - 当前批次已保存数量
     */
    private void validateGlobalStoreLimit(ReceiptGlobalConfig globalConfig, SaveReceiptRequest request) {
        try {
            Integer statisticsType = globalConfig.getStatisticsType();
            Integer limitCount = globalConfig.getLimitCount();
            if(limitCount == 0){
                return;
            }

            // 计算统计日期范围 - 1031 消费时间
            LocalDate consumptionDate = request.getConsumptionTime().toLocalDate();
            LocalDate[] dateRange = calculateDateRange(consumptionDate, statisticsType);
            LocalDate startDate = dateRange[0];
            LocalDate endDate = dateRange[1];

            // 查询该店铺在指定时间范围内的全局统计记录
            List<ReceiptPointsStatistics> statistics = receiptPointsStatisticsRepository.findByStoreAndDateRange(
                request.getMallID(), request.getConsumptionStoreId(), startDate, endDate, null);

            // 计算统计表中的总次数（包含所有批次）
            long totalCount = statistics.stream().mapToLong(ReceiptPointsStatistics::getCounts).sum();

            // 【修复核心】计算当前批次已保存的该店铺小票数量
            long currentBatchCount = 0;
            if (request.getEnterId() != null) {
                Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                        .and("enterId").is(request.getEnterId())
                        .and("consumptionStoreId").is(request.getConsumptionStoreId());

                // 如果是编辑操作，排除当前正在编辑的小票
                if (request.getId() != null && request.getId() > 0) {
                    whereCriteria.and(DBConsts.ID).ne(request.getId());
                }

                currentBatchCount = consumptionReceiptRepository.count(whereCriteria);
                if(currentBatchCount > 0){
                    currentBatchCount = 1; //同一批次 相同店铺，仅统计一次
                }
                logger.info("全局限制验证调整 - MallId: {}, StoreId: {}, EnterId: {}, 统计表总数: {}, 当前批次数量: {}, 有效次数: {}",
                    request.getMallID(), request.getConsumptionStoreId(), request.getEnterId(),
                    totalCount, currentBatchCount, totalCount - currentBatchCount);
            }

            // 【修复核心】计算有效次数：总次数 - 当前批次已保存数量
            // 因为同一批次相同店铺只统计1次，所以需要从总数中排除当前批次的小票
            long effectiveCount = totalCount - currentBatchCount;

            if (effectiveCount >= limitCount) {
                String timeDesc = getTimeDescription(statisticsType);
                throw new BizException("保存失败！" + request.getConsumptionStoreName() + "在" + timeDesc + "内的小票参与次数已达到全局限制上限（" + limitCount + "次）");
            }

        } catch (BizException e) {
            throw e;
        } catch (Exception e) {
            logger.warn("验证全局店铺限制失败，StoreId: {}, 错误: {}", request.getConsumptionStoreId(), e.getMessage(), e);
            throw new BizException("验证全局店铺限制失败");
        }
    }

    /**
     * 验证单活动店铺限制
     * 修复说明：排除当前批次的小票，因为同一批次相同店铺只统计一次
     * 问题场景：如果店铺在当前活动中限制1次，提交2张相同店铺的小票时，
     *          第1张保存成功(统计=1)，第2张验证时会发现统计=1而错误拦截
     * 修复方案：有效次数 = 统计表总数 - 当前批次已保存数量
     */
    private void validateActivityStoreLimit(ReceiptActivity activity, SaveReceiptRequest request) {
        try {
            Integer limitType = activity.getLimitType();
            Integer limitPerStore = activity.getLimitPerStore();
            if(limitPerStore == 0){
                return;
            }

            // 计算统计日期范围 - 1031 消费时间
            LocalDate consumptionDate = request.getConsumptionTime().toLocalDate();
            LocalDate[] dateRange = calculateDateRange(consumptionDate, limitType);
            LocalDate startDate = dateRange[0];
            LocalDate endDate = dateRange[1];

            // 查询该店铺在指定活动和时间范围内的统计记录
            List<ReceiptPointsStatistics> statistics = receiptPointsStatisticsRepository.findByStoreAndDateRange(
                request.getMallID(), request.getConsumptionStoreId(), startDate, endDate, request.getReceiptActivityId());

            // 计算统计表中的总次数（包含所有批次）
            long totalCount = statistics.stream().mapToLong(ReceiptPointsStatistics::getCounts).sum();

            // 【修复核心】计算当前批次已保存的该店铺小票数量
            long currentBatchCount = 0;
            if (request.getEnterId() != null) {
                Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                        .and("enterId").is(request.getEnterId())
                        .and("consumptionStoreId").is(request.getConsumptionStoreId())
                        .and("receiptActivityId").is(request.getReceiptActivityId()); // 按活动维度过滤

                // 如果是编辑操作，排除当前正在编辑的小票
                if (request.getId() != null && request.getId() > 0) {
                    whereCriteria.and(DBConsts.ID).ne(request.getId());
                }

                currentBatchCount = consumptionReceiptRepository.count(whereCriteria);
                if(currentBatchCount > 0){
                    currentBatchCount = 1; //同一批次 相同店铺，仅统计一次
                }
                logger.info("单活动限制验证调整 - MallId: {}, StoreId: {}, EnterId: {}, ActivityId: {}, 统计表总数: {}, 当前批次数量: {}, 有效次数: {}",
                    request.getMallID(), request.getConsumptionStoreId(), request.getEnterId(), request.getReceiptActivityId(),
                    totalCount, currentBatchCount, totalCount - currentBatchCount);
            }

            // 【修复核心】计算有效次数：总次数 - 当前批次已保存数量
            // 因为同一批次相同店铺只统计1次，所以需要从总数中排除当前批次的小票
            long effectiveCount = totalCount - currentBatchCount;

            if (effectiveCount >= limitPerStore) {
                String timeDesc = getTimeDescription(limitType);
                throw new BizException("保存失败！" + request.getConsumptionStoreName() + "在当前活动" + timeDesc + "内的参与次数已达到限制上限（" + limitPerStore + "次）");
            }

        } catch (BizException e) {
            throw e;
        } catch (Exception e) {
            logger.warn("验证单活动店铺限制失败，ActivityId: {}, StoreId: {}, 错误: {}",
                request.getReceiptActivityId(), request.getConsumptionStoreId(), e.getMessage(), e);
            throw new BizException("验证单活动店铺限制失败");
        }
    }

    /**
     * 验证活动期间限制
     * 修复说明：排除当前批次的小票，因为同一批次相同店铺只统计一次
     * 问题场景：如果店铺在活动期间限制1次，提交2张相同店铺的小票时，
     *          第1张保存成功(统计=1)，第2张验证时会发现统计=1而错误拦截
     * 修复方案：有效次数 = 统计表总数 - 当前批次已保存数量
     */
    private void validateActivityPeriodLimit(ReceiptActivity activity, SaveReceiptRequest request) {
        try {
            Integer activityPeriodLimit = activity.getActivityPeriodLimitPerStore();
            if(activityPeriodLimit == 0){
                return;
            }

            // 查询该活动期间的统计记录（包含所有批次）
            List<ReceiptPointsStatistics> statistics = receiptPointsStatisticsRepository.findByActivity(
                request.getMallID(), request.getReceiptActivityId(), request.getConsumptionStoreId());

            // 计算统计表中的总次数
            long totalCount = statistics.stream().mapToLong(ReceiptPointsStatistics::getCounts).sum();

            // 【修复核心】计算当前批次已保存的该店铺小票数量
            long currentBatchCount = 0;
            if (request.getEnterId() != null) {
                Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                        .and("enterId").is(request.getEnterId())
                        .and("consumptionStoreId").is(request.getConsumptionStoreId())
                        .and("receiptActivityId").is(request.getReceiptActivityId());

                // 如果是编辑操作，排除当前正在编辑的小票
                if (request.getId() != null && request.getId() > 0) {
                    whereCriteria.and(DBConsts.ID).ne(request.getId());
                }

                currentBatchCount = consumptionReceiptRepository.count(whereCriteria);
                if(currentBatchCount > 0){
                    currentBatchCount = 1; //同一批次 相同店铺，仅统计一次
                }
                logger.info("活动期间限制验证调整 - MallId: {}, StoreId: {}, EnterId: {}, ActivityId: {}, 统计表总数: {}, 当前批次数量: {}, 有效次数: {}",
                    request.getMallID(), request.getConsumptionStoreId(), request.getEnterId(), request.getReceiptActivityId(),
                    totalCount, currentBatchCount, totalCount - currentBatchCount);
            }

            // 【修复核心】计算有效次数：总次数 - 当前批次已保存数量
            // 因为同一批次相同店铺只统计1次，所以需要从总数中排除当前批次的小票
            long effectiveCount = totalCount - currentBatchCount;

            if (effectiveCount >= activityPeriodLimit) {
                throw new BizException("保存失败！" + request.getConsumptionStoreName() +"在活动期间的参与次数已达到限制上限（" + activityPeriodLimit + "次）");
            }

        } catch (BizException e) {
            throw e;
        } catch (Exception e) {
            logger.warn("验证活动期间限制失败，ActivityId: {}, StoreId: {}, 错误: {}",
                request.getReceiptActivityId(), request.getConsumptionStoreId(), e.getMessage(), e);
            throw new BizException("验证活动期间限制失败");
        }
    }

    /**
     * 根据统计类型计算日期范围
     */
    private LocalDate[] calculateDateRange(LocalDate consumptionDate, Integer statisticsType) {
        LocalDate startDate, endDate;

        switch (statisticsType) {
            case 1: // 每日
                startDate = consumptionDate;
                endDate = consumptionDate;
                break;
            case 2: // 每周
                startDate = consumptionDate.minusDays(consumptionDate.getDayOfWeek().getValue() - 1); // 周一
                endDate = startDate.plusDays(6); // 周日
                break;
            case 3: // 每月
                startDate = consumptionDate.withDayOfMonth(1);
                endDate = startDate.plusMonths(1).minusDays(1);
                break;
            case 4: // 每季度
                int quarter = getQuarter(consumptionDate);
                int startMonth = (quarter - 1) * 3 + 1;
                startDate = LocalDate.of(consumptionDate.getYear(), startMonth, 1);
                endDate = startDate.plusMonths(3).minusDays(1);
                break;
            case 5: // 每年
                startDate = LocalDate.of(consumptionDate.getYear(), 1, 1);
                endDate = LocalDate.of(consumptionDate.getYear(), 12, 31);
                break;
            default:
                throw new BizException("不支持的统计类型：" + statisticsType);
        }

        return new LocalDate[]{startDate, endDate};
    }

    /**
     * 获取时间描述
     */
    private String getTimeDescription(Integer statisticsType) {
        switch (statisticsType) {
            case 1: return "当日";
            case 2: return "当周";
            case 3: return "当月";
            case 4: return "当季度";
            case 5: return "当年";
            default: return "指定时间";
        }
    }

    /**
     * 验证消费时间限制
     * 根据consumptionTimeLimit配置项校验当前小票与上一张小票的消费时间是否满足限制条件
     */
    private void validateConsumptionTimeLimit(ReceiptActivity activity, SaveReceiptRequest request) {
        try {
            Integer consumptionTimeLimit = activity.getConsumptionTimeLimit();

            // 如果未设置消费时间限制或限制为1（仅需在活动有效期内），则跳过校验
            if (consumptionTimeLimit == null || consumptionTimeLimit == 1) {
                return;
            }

            // 查询当前活动下已保存的小票（使用正确的参数顺序：mallID, receiptActivityId, enterId）
            List<ConsumptionReceipt> existingReceipts = consumptionReceiptRepository
                .findByActivityIdAndEnterId(request.getMallID(), request.getReceiptActivityId(), request.getEnterId());

            // 如果当前小票是第1张小票，则跳过校验
            if (existingReceipts.isEmpty() || (request.getId() != null && existingReceipts.size() == 1
                && existingReceipts.get(0).getId() == request.getId())) {
                return;
            }

            // 获取上一张小票（按消费时间倒序排列，取第一条）
            ConsumptionReceipt previousReceipt = existingReceipts.stream()
                .filter(receipt -> receipt.getId() != request.getId()) // 排除当前编辑的小票
                .max(Comparator.comparing(ConsumptionReceipt::getConsumptionTime))
                .orElse(null);

            if (previousReceipt == null) {
                return; // 没有上一张小票，跳过校验
            }

            // 获取当前小票和上一张小票的消费时间
            LocalDateTime currentConsumptionTime = request.getConsumptionTime();
            LocalDateTime previousConsumptionTime = previousReceipt.getConsumptionTime();

            // 根据不同的限制类型进行校验
            switch (consumptionTimeLimit) {
                case 2: // 同一天
                    if (!isSameDay(currentConsumptionTime, previousConsumptionTime)) {
                        throw new BizException("保存失败！当前小票与上一张小票“消费时间”必须在同一天");
                    }
                    break;
                case 3: // 同一自然周
                    if (!isSameWeek(currentConsumptionTime, previousConsumptionTime)) {
                        throw new BizException("保存失败！当前小票与上一张小票“消费时间”必须在同一自然周内");
                    }
                    break;
                case 4: // 同一自然月
                    if (!isSameMonth(currentConsumptionTime, previousConsumptionTime)) {
                        throw new BizException("保存失败！当前小票与上一张小票“消费时间”必须在同一自然月内");
                    }
                    break;
                default:
                    logger.warn("不支持的消费时间限制类型：{}", consumptionTimeLimit);
                    break;
            }

        } catch (BizException e) {
            throw e;
        } catch (Exception e) {
            logger.warn("validateConsumptionTimeLimit：验证消费时间限制失败，ActivityId: {}, 错误: {}",
                request.getReceiptActivityId(), e.getMessage(), e);
            // 校验过程中出现异常，不影响正常保存流程
        }
    }

    /**
     * 判断两个时间是否在同一天
     */
    private boolean isSameDay(LocalDateTime time1, LocalDateTime time2) {
        return time1.toLocalDate().equals(time2.toLocalDate());
    }

    /**
     * 判断两个时间是否在同一自然周（周一至周日）
     */
    private boolean isSameWeek(LocalDateTime time1, LocalDateTime time2) {
        LocalDate date1 = time1.toLocalDate();
        LocalDate date2 = time2.toLocalDate();

        // 获取周的开始日期（周一）
        LocalDate weekStart1 = date1.minusDays(date1.getDayOfWeek().getValue() - 1);
        LocalDate weekStart2 = date2.minusDays(date2.getDayOfWeek().getValue() - 1);

        return weekStart1.equals(weekStart2);
    }

    /**
     * 判断两个时间是否在同一自然月
     */
    private boolean isSameMonth(LocalDateTime time1, LocalDateTime time2) {
        LocalDate date1 = time1.toLocalDate();
        LocalDate date2 = time2.toLocalDate();

        return date1.getYear() == date2.getYear()
            && date1.getMonth() == date2.getMonth();
    }



    public Boolean deleteReceipt(BaseIdRequest request) {
        ConsumptionReceipt receipt = consumptionReceiptRepository.queryByIdAndMallId(request.getId(), request.getMallID());
        if (receipt == null) {
            throw new BizException("消费小票不存在");
        }

        //标记 删除小票
        ConsumptionReceipt dbReceipt = receipt.CreateEntity();
        dbReceipt.setIsDel(true);
        defaualVal(dbReceipt);
        consumptionReceiptRepository.updateById(dbReceipt);

        return true;
    }

}
