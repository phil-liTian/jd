package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.enums.ifs.UsageScopeEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.receipt.*;
import com.jd.mallcoo.custom.mp.contract.response.receipt.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.mpcore.repository.mongo.custom.receipt.ReceiptConciergeRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.custom.receipt.ReceiptClassifyRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.receipt.ReceiptActivityRepository;
import com.jd.mallcoo.custom.mpcore.service.RedisUtils;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.receipt.ReceiptActivity;
import com.jd.mallcoo.custom.pojo.mongo.custom.receipt.ReceiptClassify;
import com.jd.mallcoo.custom.pojo.mongo.custom.receipt.ReceiptConcierge;
import com.jd.mallcoo.custom.pojo.mongo.custom.receipt.model.ConditionOperator;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 小票活动服务层
 */
@Service
public class ReceiptActivityService extends ServiceBase {

    // 锁相关常量
    private static final long LOCK_WAIT_TIME = 1L;
    private static final long LOCK_LEASE_TIME = 15L;

    @Autowired
    private ReceiptActivityRepository receiptRepository;
    @Autowired
    private ReceiptConciergeRepository receiptConciergeRepository;
    @Autowired
    private ReceiptClassifyRepository receiptClassifyRepository;
    @Autowired
    private RedisUtils redisTemplate;


    /**
     * 保存小票活动（新增/编辑）
     */
    public Boolean saveReceiptActivity(SaveReceiptActivityRequest request) {
        // 分布式锁。防止并发
        var lock_key = "receipt_activity_save_lock:" + request.getMallID() + "_" + getCurrUser().getId();
        var lock = redisTemplate.getLock(lock_key, LOCK_WAIT_TIME, LOCK_LEASE_TIME);
        if (!Boolean.TRUE.equals(lock))
            throw new BizException("请勿重复提交");
            
        try {

            if(request.getUsageScope() != null && request.getUsageScope() == 2){
                if( CollectionUtils.isEmpty(request.getConciergeIds())){
                    throw new BizException("活动范围礼宾台信息异常");
                }
                Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                        .and(DBConsts.ID).in(request.getConciergeIds())
                        .and("Status").is(1);
                List<ReceiptConcierge> conciergeList = receiptConciergeRepository.query(whereCriteria);
                if(conciergeList.size() != request.getConciergeIds().size()){
                    throw new BizException("活动范围所选礼宾台信息异常");
                }
            }

            // 获取或创建活动实体
            ReceiptActivity activity = getOrCreateReceiptActivity(request);
            
            // 设置活动基本信息
            setActivityBasicInfo(activity, request);
            
            // 处理库存逻辑
            handleActivityStock(activity, request);
            
            // 保存活动
            activity.setMallid(request.getMallID());
            defaualVal(activity);
            receiptRepository.saveEntity(activity);
            
        } finally {
            redisTemplate.releaseLock(lock_key);
        }
        return true;
    }

    /**
     * 获取或创建小票活动实体
     */
    private ReceiptActivity getOrCreateReceiptActivity(SaveReceiptActivityRequest request) {
        ReceiptActivity activity;
        if (request.getId() != null && request.getId() > 0) {
            activity = receiptRepository.queryByIdAndMallId(request.getId(), request.getMallID());
            if (activity == null)
                throw new BizException("编辑的小票活动信息有误");
            // 编辑模式：保留所有原有数据
            activity = activity.CreateEntity(true);
        } else {
            // 新建模式：创建新实体
            activity = new ReceiptActivity();
            activity = activity.CreateEntity(true);
            activity.setStatus(0);
            // 新创建的活动标记为从未启用
            activity.setNeverEnabled(true);
        }
        return activity;
    }

    /**
     * 设置活动基本信息
     */
    private void setActivityBasicInfo(ReceiptActivity activity, SaveReceiptActivityRequest request) {
        activity.setActivityName(request.getActivityName());
        activity.setEffectiveStartTime(request.getEffectiveStartTime());
        activity.setEffectiveEndTime(request.getEffectiveEndTime());
        activity.setReceiptCountLimit(request.getReceiptCountLimit());
        activity.setDesc(request.getDesc());

        activity.setApplicationNumber(request.getApplicationNumber());
        activity.setUsageScope(request.getUsageScope());
        activity.setConciergeIds(request.getConciergeIds());
        activity.setMarketingAmount(request.getMarketingAmount());
        activity.setLimitType(request.getLimitType());
        activity.setLimitPerStore(request.getLimitPerStore());
        activity.setActivityPeriodLimitPerStore(request.getActivityPeriodLimitPerStore());
        activity.setSendEventConditionGroup(ModelConverterUtil.toVo(request.getSendEventConditionGroup(), ConditionOperator.class));
        activity.setClassifyId(request.getClassifyId());
        activity.setConsumptionTimeLimit(request.getConsumptionTimeLimit());
        activity.setMutuallyExclusiveActivityIds(request.getMutuallyExclusiveActivityIds());
    }

    /**
     * 处理活动库存逻辑
     */
    private void handleActivityStock(ReceiptActivity activity, SaveReceiptActivityRequest request) {
        if (request.getId() == 0) {
            // 新增活动
            if (request.getRemainCountChange() == null) {
                // 为null时，给默认值0
                activity.setDeliveryCount(0);
                activity.setRemainCount(0);
            } else {
                // 有变更值时，从0开始计算
                int changeAmount = request.getRemainCountChange();
                int newStock = Math.max(0, changeAmount); // 确保不小于0
                activity.setDeliveryCount(newStock);
                activity.setRemainCount(newStock);
            }
        } else {
            // 编辑活动
            if (request.getRemainCountChange() != null) {
                // 有变更值时，进行增减操作
                int changeAmount = request.getRemainCountChange();
                int currRemainStock = activity.getRemainCount() + changeAmount;
                int currDeliveryStock = activity.getDeliveryCount() + changeAmount;
                if (currRemainStock < 0) {
                    throw new BizException("剩余量不足");
                }
                if (currDeliveryStock < 0) {
                    throw new BizException("投放量不足");
                }
                activity.setDeliveryCount(currDeliveryStock);
                activity.setRemainCount(currRemainStock);
            }
        }
    }

    /**
     * 分页查询小票活动列表
     */
    public Pager<ReceiptActivityResponse> pageReceiptActivity(ReceiptActivityPageRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        // 活动名称模糊查询
        if (StringUtils.isNotBlank(request.getActivityName())) {
            criteria.and("activityName").regex(request.getActivityName(), "i");
        }
        // 状态查询
        if (request.getStatus() != null) {
            criteria.and("status").is(request.getStatus());
        }

        // 当前时间是否在有效期查询
        if (request.getEffectiveNow()) {
            criteria.and("effectiveStartTime").lte(LocalDateTime.now());
            criteria.and("effectiveEndTime").gte(LocalDateTime.now());
        }else{
            // 有效期日期范围筛选
            if (request.getEffectiveStartDate() != null) {
                criteria.and("effectiveStartTime").gte(request.getEffectiveStartDate().atStartOfDay());
            }
            if (request.getEffectiveEndDate() != null) {
                criteria.and("effectiveEndTime").lte(request.getEffectiveEndDate().atTime(23, 59, 59));
            }
        }

        // 活动分类筛选
        if (request.getClassifyId() != null) {
            criteria.and("classifyId").is(request.getClassifyId());
        }

        // 申请编号模糊查询
        if (StringUtils.isNotBlank(request.getApplicationNumber())) {
            criteria.and("applicationNumber").regex(request.getApplicationNumber(), "i");
        }

        if(request.getConciergeId() != null){
            if(request.getConciergeId() == 0){
                criteria.and("usageScope").is(UsageScopeEnum.ALL_CONCIERGE.getCode());
            }else {
                criteria.and("conciergeIds").all(request.getConciergeId());
            }
        }

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        var pageInfo = receiptRepository.getPage(request.getPageIndex(), request.getPageSize(), criteria, ReceiptActivityResponse.class, sortFunction, null);

//        同步 分类名称
        if(pageInfo != null && !CollectionUtils.isEmpty(pageInfo.getData())){
            // 收集所有非空的分类ID
            List<Long> classifyIds = pageInfo.getData().stream()
                    .map(ReceiptActivityResponse::getClassifyId)
                    .filter(Objects::nonNull)
                    .distinct()
                    .collect(Collectors.toList());
            
            if(!CollectionUtils.isEmpty(classifyIds)){
                // 批量查询分类信息
                Criteria classifyCriteria = Criteria.where(DBConsts.ID).in(classifyIds);
                List<ReceiptClassify> classifyList = receiptClassifyRepository.query(classifyCriteria);
                
                if(!CollectionUtils.isEmpty(classifyList)){
                    // 构建分类ID到分类名称的映射
                    Map<Long, String> classifyNameMap = classifyList.stream()
                            .collect(Collectors.toMap(ReceiptClassify::getId, ReceiptClassify::getClassifyName));
                    
                    // 为每个活动设置分类名称
                    pageInfo.getData().forEach(activity -> {
                        if(activity.getClassifyId() != null){
                            String classifyName = classifyNameMap.get(activity.getClassifyId());
                            activity.setClassifyName(classifyName);
                        }
                    });
                }
            }
        }

        return pageInfo;
    }

    /**
     * 根据ID查询小票活动详情
     */
    public ReceiptActivityDetailResponse getReceiptActivityDetail(BaseIdRequest request) {
        ReceiptActivity activity = receiptRepository.getReceiptActivityByIdAndMallId(request.getMallID(), request.getId());
        if (activity == null)
            throw new BizException("小票活动不存在");

        var response = ModelConverterUtil.toVo(activity, ReceiptActivityDetailResponse.class);
        if(response.getClassifyId() != null && response.getClassifyId() > 0){
            ReceiptClassify classify = receiptClassifyRepository.queryById(response.getClassifyId());
            if(classify != null){
                response.setClassifyName(classify.getClassifyName());
            }
        }
        if(!CollectionUtils.isEmpty(response.getMutuallyExclusiveActivityIds())){
            Criteria criteria = Criteria.where(DBConsts.ID).in(response.getMutuallyExclusiveActivityIds());
            List<ReceiptActivity> exclusiveActivities = receiptRepository.query(criteria);
            if(!CollectionUtils.isEmpty(exclusiveActivities)) {
                response.setMutuallyExclusiveActivityIdsStr(exclusiveActivities.stream()
                    .map(activityInfo -> activityInfo.getActivityName() + "(" + activityInfo.getId() + ")")
                    .collect(Collectors.toList()));
            }
        }
        return response;
    }

    /**
     * 更新活动状态
     */
    public Boolean updateStatus(UpdateStatusRequest request) {
        ReceiptActivity activity = receiptRepository.queryByIdAndMallId(request.getId(), request.getMallID());
        if (activity == null)
            throw new BizException("小票活动信息有误");
        // 保留所有原有数据
        activity = activity.CreateEntity(true);
        if (request.getStatus() == -1) {
            // 删除前检查：只有活动未开始或从未启用过才支持删除
            LocalDateTime now = LocalDateTime.now();
            boolean isNotStarted = activity.getEffectiveStartTime() != null && now.isBefore(activity.getEffectiveStartTime());
            boolean isNeverEnabled = Boolean.TRUE.equals(activity.getNeverEnabled());
            
            // 如果活动已开始且已启用过，则不允许删除
            if (!isNotStarted && !isNeverEnabled) {
                throw new BizException("活动已开始且已启用过，不支持删除");
            }
            
            activity.setIsDel(true);
        } else {
            activity.setStatus(request.getStatus() == 0 ? 0 : 1);
            // 更新neverEnabled标识
            activity.setNeverEnabled(false);
        }
        defaualVal(activity);
        receiptRepository.updateById(activity);
        return true;
    }

    /**
     * 更新剩余量
     */
    public UpdateRemainCountResponse updateRemainCount(UpdateRemainCountRequest request) {
        ReceiptActivity activity = receiptRepository.queryByIdAndMallId(request.getId(), request.getMallID());
        if (activity == null)
            throw new BizException("小票活动信息有误");
        var lock_key = "receipt_remain_count_update_lock:" + request.getMallID() + "_" + request.getId();
        var lock = redisTemplate.getLock(lock_key, LOCK_WAIT_TIME, LOCK_LEASE_TIME);
        if (!Boolean.TRUE.equals(lock))
            throw new BizException("请勿重复提交");
        int changeAmount = request.getRemainCountChange();
        int currRemainStock = activity.getRemainCount() + changeAmount;
        int currDeliveryStock = activity.getDeliveryCount() + changeAmount;
        try {
            if (currRemainStock < 0) {
                throw new BizException("剩余量不足");
            }
            if (currDeliveryStock < 0) {
                throw new BizException("投放量不足");
            }
            activity = activity.CreateEntity(true);
            activity.setDeliveryCount(currDeliveryStock);
            activity.setRemainCount(currRemainStock);
            defaualVal(activity);
            receiptRepository.updateById(activity);
        } finally {
            redisTemplate.releaseLock(lock_key);
        }
        return new UpdateRemainCountResponse(activity.getId(), activity.getDeliveryCount(), activity.getRemainCount());
    }

    /**
     * 根据礼宾台ID查询当前有效的小票活动
     */
    public List<GetReceiptActivityListResponse> getReceiptActivityList(GetReceiptActivityListRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and("status").is(1);
        criteria.and("effectiveStartTime").lte(LocalDateTime.now());
        criteria.and("effectiveEndTime").gte(LocalDateTime.now());
        // 活动名称模糊查询
        if (StringUtils.isNotBlank(request.getActivityName())) {
            criteria.and("activityName").regex(request.getActivityName(), "i");
        }

        // 活动分类ID筛选
        if (request.getClassifyId() != null) {
            criteria.and("classifyId").is(request.getClassifyId());
        }

        if(request.getConciergeId() != null && request.getConciergeId() > 0){
            Criteria conciergeCriteria = Criteria.where("usageScope").is(UsageScopeEnum.ALL_CONCIERGE.getCode());
            Criteria conciergeIdCriteria = Criteria.where("conciergeIds").all(request.getConciergeId());
            criteria.orOperator(conciergeCriteria, conciergeIdCriteria);
        }
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        return receiptRepository.query(criteria, GetReceiptActivityListResponse.class, null, sortFunction);
    }

    /**
     * 查询当前有效的小票活动（排除指定活动ID）
     */
    public List<GetValidReceiptActivityResponse> getValidReceiptActivity(GetValidReceiptActivityRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and("status").is(1);
        criteria.and("effectiveStartTime").lte(LocalDateTime.now());
        criteria.and("effectiveEndTime").gte(LocalDateTime.now());
        
        // 排除指定的活动ID
        if (request.getExcludeActivityId() != null && request.getExcludeActivityId() > 0) {
            criteria.and(DBConsts.ID).ne(request.getExcludeActivityId());
        }
        
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        return receiptRepository.query(criteria, GetValidReceiptActivityResponse.class, null, sortFunction);
    }

}
