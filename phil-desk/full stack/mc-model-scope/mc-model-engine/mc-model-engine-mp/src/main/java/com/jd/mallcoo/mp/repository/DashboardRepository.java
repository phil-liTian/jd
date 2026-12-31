package com.jd.mallcoo.mp.repository;

import cn.hutool.core.collection.CollUtil;
import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.common.enums.model.ApiClientTypeEnum;
import com.jd.mallcoo.common.enums.model.CapabilityStatusEnum;
import com.jd.mallcoo.common.enums.model.ChangeTypeEnum;
import com.jd.mallcoo.common.enums.model.EntityTypeEnum;
import com.jd.mallcoo.common.enums.model.PlanStatusEnum;
import com.jd.mallcoo.common.enums.model.PlanTypeEnum;
import com.jd.mallcoo.common.enums.model.RecognitionStatusEnum;
import com.jd.mallcoo.common.enums.model.RouteStatusEnum;
import com.jd.mallcoo.common.enums.model.SubscriptionStatusEnum;
import com.jd.mallcoo.common.utils.BaseEntityUtil;
import com.jd.mallcoo.mp.contract.vo.dashboard.ChangeItemVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.ChangeTimelineVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.ConfigOverviewVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.KeyCountVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.MallCoverageVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.ModelStatVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.ModelUsageVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.RecognitionCallVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.RecognitionStatVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.StatusRatioVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.TopItemVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.TrendPointVo;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineCapability;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadata;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineChangeLog;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineField;
import com.jd.mallcoo.pojo.mongo.model.ModelEnginePlan;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineRoute;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineSubscription;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.pojo.mongo.model.PlanRoute;
import com.jd.mallcoo.pojo.mongo.model.RouteField;
import org.bson.Document;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.aggregation.Aggregation;
import org.springframework.data.mongodb.core.aggregation.AggregationResults;
import org.springframework.data.mongodb.core.aggregation.ConditionalOperators;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;

/**
 * 引擎看板只读聚合仓储（组合 mongoTemplate aggregate，所有 MongoDB 操作集中于此）
 *
 * <p>全部基于 MongoDB 现有集合实时 count/aggregate，无预聚合表。查询起手统一带 biz_status=NORMAL 软删除过滤。</p>
 *
 * @author mallcoo
 */
@Repository
public class DashboardRepository {

    /** model_engine_recognition_metadata 集合名 */
    private static final String COLL_METADATA = "model_engine_recognition_metadata";
    /** model_engine_recognition_metadata_field 集合名 */
    private static final String COLL_METADATA_FIELD = "model_engine_recognition_metadata_field";

    @Autowired
    @Qualifier("photobonusMongoTemplate")
    private MongoTemplate mongoTemplate;

    // ============================================================
    // ① 配置概览
    // ============================================================

    /** ① 配置概览：跨 6 张配置表实时 count */
    public ConfigOverviewVo getConfigOverview() {
        ConfigOverviewVo vo = new ConfigOverviewVo();

        // 能力域
        vo.setCapabilityTotal((int) count(ModelEngineCapability.class));
        vo.setCapabilityOnline((int) count(ModelEngineCapability.class,
                Criteria.where("status").is(CapabilityStatusEnum.ENABLED.getCode())));

        // 方案（正式：type=FORMAL；测试：type=TEST）
        vo.setPlanFormalOnline((int) count(ModelEnginePlan.class,
                Criteria.where("type").is(PlanTypeEnum.FORMAL.getCode()),
                Criteria.where("status").is(PlanStatusEnum.ONLINE.getCode())));
        vo.setPlanFormalDraft((int) count(ModelEnginePlan.class,
                Criteria.where("type").is(PlanTypeEnum.FORMAL.getCode()),
                Criteria.where("status").is(PlanStatusEnum.DRAFT.getCode())));
        vo.setPlanFormalOffline((int) count(ModelEnginePlan.class,
                Criteria.where("type").is(PlanTypeEnum.FORMAL.getCode()),
                Criteria.where("status").is(PlanStatusEnum.OFFLINE.getCode())));
        vo.setPlanTestTotal((int) count(ModelEnginePlan.class,
                Criteria.where("type").is(PlanTypeEnum.TEST.getCode())));

        // 默认方案
        ModelEnginePlan defaultPlan = findOne(ModelEnginePlan.class,
                Criteria.where("type").is(PlanTypeEnum.FORMAL.getCode()),
                Criteria.where("status").is(PlanStatusEnum.ONLINE.getCode()),
                Criteria.where("is_default").is(true));
        if (defaultPlan != null) {
            vo.setDefaultPlanId(defaultPlan.getId());
            vo.setDefaultPlanName(defaultPlan.getName());
        }

        // 路由模板
        vo.setRouteTotal((int) count(ModelEngineRoute.class));
        vo.setRouteOnline((int) count(ModelEngineRoute.class,
                Criteria.where("status").is(RouteStatusEnum.ONLINE.getCode())));
        vo.setRouteEmptyFields((int) count(ModelEngineRoute.class,
                new Criteria().orOperator(
                        Criteria.where("fields").is(null),
                        Criteria.where("fields").size(0))));

        // 模型版本
        vo.setVersionTotal((int) count(ModelEngineVersion.class));
        vo.setVersionByApiClientType(groupCountByVersionApiClientType());

        // 业务字段、订阅
        vo.setFieldTotal((int) count(ModelEngineField.class));
        vo.setSubscriptionActive((int) count(ModelEngineSubscription.class,
                Criteria.where("status").is(SubscriptionStatusEnum.EFFECTIVE.getCode())));

        return vo;
    }

    /** 按 api_client_type 分组统计版本数 */
    private List<KeyCountVo> groupCountByVersionApiClientType() {
        Aggregation agg = Aggregation.newAggregation(
                Aggregation.match(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode())),
                Aggregation.group("api_client_type").count().as("count"),
                Aggregation.sort(Sort.Direction.DESC, "count")
        );
        AggregationResults<Document> results = mongoTemplate.aggregate(agg, "model_engine_version", Document.class);
        List<KeyCountVo> list = new ArrayList<>();
        for (Document doc : results.getMappedResults()) {
            KeyCountVo item = new KeyCountVo();
            Integer code = doc.get("_id", Integer.class);
            item.setKey(code != null ? String.valueOf(code) : null);
            item.setKeyDesc(resolveApiClientTypeDesc(code));
            item.setCount(doc.get("count", Number.class).longValue());
            list.add(item);
        }
        return list;
    }

    private String resolveApiClientTypeDesc(Integer code) {
        if (code == null) {
            return null;
        }
        for (ApiClientTypeEnum e : ApiClientTypeEnum.values()) {
            if (e.getCode().equals(code)) {
                return e.getDesc();
            }
        }
        return null;
    }

    // ============================================================
    // ② 识别观测
    // ============================================================

    /** ② 识别观测：基于 m_recognition_metadata 近 N 天聚合（N 由调用方决定） */
    public RecognitionStatVo getRecognitionStat(int days) {
        RecognitionStatVo vo = new RecognitionStatVo();
        LocalDateTime now = LocalDateTime.now();
        LocalDateTime start = now.minusDays(days);

        // 1. 趋势（按天聚合）
        vo.setTrend(dailyTrend(start, now));

        // 2. 状态占比
        vo.setStatusRatio(statusRatio(start, now));

        // 3. 失败错误码 Top10（status=3）
        vo.setErrorCodeTop10(errorCodeTopN(start, now, 10));

        // 4. 方案调用量 Top10
        vo.setPlanTop10(planTopN(start, now, 10));

        // 5. 能力域分布（从 metadata_field group by route_id → route.capability_id）
        vo.setCapabilityDistribution(capabilityDistribution(start, now));

        // 6. 无订阅走默认方案占比
        vo.setDefaultPlanCallRatio(defaultPlanCallRatio(start, now));

        return vo;
    }

    /** 按天聚合趋势（dateToString 将 create_time 转 yyyy-MM-dd） */
    private List<TrendPointVo> dailyTrend(LocalDateTime start, LocalDateTime end) {
        Aggregation agg = Aggregation.newAggregation(
                Aggregation.match(new Criteria().andOperator(
                        Criteria.where("create_time").gte(start),
                        Criteria.where("create_time").lte(end))),
                Aggregation.project("status").andExpression("dateToString('%Y-%m-%d', '$create_time')").as("day"),
                Aggregation.group("day")
                        .count().as("total")
                        .sum(ConditionalOperators.when(Criteria.where("status").is(1)).then(1).otherwise(0)).as("success")
                        .sum(ConditionalOperators.when(Criteria.where("status").is(2)).then(1).otherwise(0)).as("partial")
                        .sum(ConditionalOperators.when(Criteria.where("status").is(3)).then(1).otherwise(0)).as("failed"),
                Aggregation.sort(Sort.Direction.ASC, "_id")
        );
        AggregationResults<Document> results = mongoTemplate.aggregate(agg, COLL_METADATA, Document.class);
        List<TrendPointVo> list = new ArrayList<>();
        for (Document doc : results.getMappedResults()) {
            TrendPointVo p = new TrendPointVo();
            p.setDate(doc.getString("_id"));
            p.setTotal(doc.get("total", Number.class).longValue());
            p.setSuccess(doc.get("success", Number.class).longValue());
            p.setPartial(doc.get("partial", Number.class).longValue());
            p.setFailed(doc.get("failed", Number.class).longValue());
            list.add(p);
        }
        return list;
    }

    /** 状态占比（group _id null 全量聚合） */
    private StatusRatioVo statusRatio(LocalDateTime start, LocalDateTime end) {
        Aggregation agg = Aggregation.newAggregation(
                Aggregation.match(new Criteria().andOperator(
                        Criteria.where("create_time").gte(start),
                        Criteria.where("create_time").lte(end))),
                Aggregation.group().count().as("total")
                        .sum(ConditionalOperators.when(Criteria.where("status").is(1)).then(1).otherwise(0)).as("success")
                        .sum(ConditionalOperators.when(Criteria.where("status").is(2)).then(1).otherwise(0)).as("partial")
                        .sum(ConditionalOperators.when(Criteria.where("status").is(3)).then(1).otherwise(0)).as("failed")
        );
        AggregationResults<Document> results = mongoTemplate.aggregate(agg, COLL_METADATA, Document.class);
        Document doc = results.getUniqueMappedResult();
        StatusRatioVo vo = new StatusRatioVo();
        if (doc != null) {
            vo.setTotal(doc.get("total", Number.class).longValue());
            vo.setSuccess(doc.get("success", Number.class).longValue());
            vo.setPartial(doc.get("partial", Number.class).longValue());
            vo.setFailed(doc.get("failed", Number.class).longValue());
        }
        return vo;
    }

    /** 失败错误码 Top N（status=3） */
    private List<KeyCountVo> errorCodeTopN(LocalDateTime start, LocalDateTime end, int limit) {
        Aggregation agg = Aggregation.newAggregation(
                Aggregation.match(new Criteria().andOperator(
                        Criteria.where("create_time").gte(start),
                        Criteria.where("create_time").lte(end),
                        Criteria.where("status").is(3),
                        Criteria.where("error_code").ne(null))),
                Aggregation.group("error_code").count().as("count"),
                Aggregation.sort(Sort.Direction.DESC, "count"),
                Aggregation.limit(limit)
        );
        AggregationResults<Document> results = mongoTemplate.aggregate(agg, COLL_METADATA, Document.class);
        List<KeyCountVo> list = new ArrayList<>();
        for (Document doc : results.getMappedResults()) {
            KeyCountVo item = new KeyCountVo();
            String code = doc.getString("_id");
            item.setKey(code);
            item.setKeyDesc(code);
            item.setCount(doc.get("count", Number.class).longValue());
            list.add(item);
        }
        return list;
    }

    /** 方案调用量 Top N（按 plan_id 分组），回填 plan.name */
    private List<TopItemVo> planTopN(LocalDateTime start, LocalDateTime end, int limit) {
        Aggregation agg = Aggregation.newAggregation(
                Aggregation.match(new Criteria().andOperator(
                        Criteria.where("create_time").gte(start),
                        Criteria.where("create_time").lte(end),
                        Criteria.where("plan_id").ne(null))),
                Aggregation.group("plan_id").count().as("count"),
                Aggregation.sort(Sort.Direction.DESC, "count"),
                Aggregation.limit(limit)
        );
        AggregationResults<Document> results = mongoTemplate.aggregate(agg, COLL_METADATA, Document.class);
        List<TopItemVo> list = new ArrayList<>();
        List<Long> planIds = new ArrayList<>();
        for (Document doc : results.getMappedResults()) {
            TopItemVo item = new TopItemVo();
            item.setId(doc.get("_id", Number.class).longValue());
            item.setCount(doc.get("count", Number.class).longValue());
            list.add(item);
            planIds.add(item.getId());
        }
        if (CollUtil.isNotEmpty(planIds)) {
            Query q = new Query(Criteria.where("_id").in(planIds));
            q.fields().include("name");
            List<ModelEnginePlan> plans = mongoTemplate.find(q, ModelEnginePlan.class);
            Map<Long, String> nameMap = BaseEntityUtil.toMap(plans, ModelEnginePlan::getId, ModelEnginePlan::getName);
            for (TopItemVo item : list) {
                item.setName(nameMap.get(item.getId()));
            }
        }
        return list;
    }

    /** 能力域分布：metadata_field group by route_id → route.capability_id → capability.name 求和 */
    private List<TopItemVo> capabilityDistribution(LocalDateTime start, LocalDateTime end) {
        // 1. 近 7 天按 route_id 分组计数
        Aggregation agg = Aggregation.newAggregation(
                Aggregation.match(new Criteria().andOperator(
                        Criteria.where("create_time").gte(start),
                        Criteria.where("create_time").lte(end),
                        Criteria.where("route_id").ne(null))),
                Aggregation.group("route_id").count().as("count"),
                Aggregation.sort(Sort.Direction.DESC, "count")
        );
        AggregationResults<Document> results = mongoTemplate.aggregate(agg, COLL_METADATA_FIELD, Document.class);
        List<Long> routeIds = new ArrayList<>();
        Map<Long, Long> routeCount = new HashMap<>();
        for (Document doc : results.getMappedResults()) {
            Long routeId = doc.get("_id", Number.class).longValue();
            Long cnt = doc.get("count", Number.class).longValue();
            routeIds.add(routeId);
            routeCount.put(routeId, cnt);
        }
        if (CollUtil.isEmpty(routeIds)) {
            return Collections.emptyList();
        }
        // 2. route → capability_id
        Query rq = new Query(Criteria.where("_id").in(routeIds));
        rq.fields().include("capability_id");
        List<ModelEngineRoute> routes = mongoTemplate.find(rq, ModelEngineRoute.class);
        // 3. capability_id 聚合 count 求和
        Map<Long, Long> capCount = new HashMap<>();
        for (ModelEngineRoute r : routes) {
            if (r.getCapabilityId() == null) {
                continue;
            }
            capCount.merge(r.getCapabilityId(), routeCount.getOrDefault(r.getId(), 0L), Long::sum);
        }
        if (capCount.isEmpty()) {
            return Collections.emptyList();
        }
        // 4. 回填 capability.name
        List<Long> capIds = new ArrayList<>(capCount.keySet());
        Query cq = new Query(Criteria.where("_id").in(capIds));
        cq.fields().include("name");
        List<ModelEngineCapability> caps = mongoTemplate.find(cq, ModelEngineCapability.class);
        Map<Long, String> nameMap = BaseEntityUtil.toMap(caps, ModelEngineCapability::getId, ModelEngineCapability::getName);
        // 5. 组装 TopItemVo（按 count DESC）
        List<TopItemVo> list = new ArrayList<>();
        for (Map.Entry<Long, Long> e : capCount.entrySet()) {
            TopItemVo item = new TopItemVo();
            item.setId(e.getKey());
            item.setName(nameMap.get(e.getKey()));
            item.setCount(e.getValue());
            list.add(item);
        }
        list.sort((a, b) -> Long.compare(b.getCount(), a.getCount()));
        return list;
    }

    /** 无订阅走默认方案占比 = 近 7 天 metadata.mall_id not in (subscription.mall_id) 的 count / 总 count */
    private BigDecimal defaultPlanCallRatio(LocalDateTime start, LocalDateTime end) {
        long total = countMetadata(start, end);
        if (total == 0) {
            return BigDecimal.ZERO;
        }
        // 已订阅 mall_id 集合（全部生效订阅）
        Query sq = new Query(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()));
        sq.fields().include("mall_id");
        List<ModelEngineSubscription> subs = mongoTemplate.find(sq, ModelEngineSubscription.class);
        Set<Long> subscribedMalls = new HashSet<>();
        for (ModelEngineSubscription s : subs) {
            if (s.getMallId() != null) {
                subscribedMalls.add(s.getMallId());
            }
        }
        // 无订阅的 count
        Query defaultQ = new Query(new Criteria().andOperator(
                Criteria.where("create_time").gte(start),
                Criteria.where("create_time").lte(end)));
        if (CollUtil.isNotEmpty(subscribedMalls)) {
            defaultQ.addCriteria(Criteria.where("mall_id").nin(subscribedMalls));
        }
        long defaultCount = mongoTemplate.count(defaultQ, MRecognitionMetadata.class);
        return BigDecimal.valueOf(defaultCount)
                .divide(BigDecimal.valueOf(total), 4, RoundingMode.HALF_UP);
    }

    private long countMetadata(LocalDateTime start, LocalDateTime end) {
        Query q = new Query(new Criteria().andOperator(
                Criteria.where("create_time").gte(start),
                Criteria.where("create_time").lte(end)));
        return mongoTemplate.count(q, MRecognitionMetadata.class);
    }

    // ============================================================
    // ③ 模型维度
    // ============================================================

    /** ③ 模型维度：近 7 天 metadata_field 按 model_version_id 聚合 Top20 + 静态引用关系 */
    public ModelStatVo getModelStat() {
        ModelStatVo vo = new ModelStatVo();
        LocalDateTime now = LocalDateTime.now();
        LocalDateTime start7d = now.minusDays(7);

        // 1. 近 7 天按 model_version_id 分组 Top20（callCount + failCount）
        Aggregation agg = Aggregation.newAggregation(
                Aggregation.match(new Criteria().andOperator(
                        Criteria.where("create_time").gte(start7d),
                        Criteria.where("create_time").lte(now),
                        Criteria.where("model_version_id").ne(null))),
                Aggregation.group("model_version_id")
                        .count().as("callCount")
                        .sum(ConditionalOperators.when(Criteria.where("status").is(3)).then(1).otherwise(0)).as("failCount"),
                Aggregation.sort(Sort.Direction.DESC, "callCount"),
                Aggregation.limit(20)
        );
        AggregationResults<Document> results = mongoTemplate.aggregate(agg, COLL_METADATA_FIELD, Document.class);
        List<ModelUsageVo> usageList = new ArrayList<>();
        List<Long> versionIds = new ArrayList<>();
        for (Document doc : results.getMappedResults()) {
            ModelUsageVo u = new ModelUsageVo();
            u.setVersionId(doc.get("_id", Number.class).longValue());
            u.setCallCount(doc.get("callCount", Number.class).longValue());
            u.setFailCount(doc.get("failCount", Number.class).longValue());
            if (u.getCallCount() > 0) {
                u.setFailRatio(BigDecimal.valueOf(u.getFailCount())
                        .divide(BigDecimal.valueOf(u.getCallCount()), 4, RoundingMode.HALF_UP));
            } else {
                u.setFailRatio(BigDecimal.ZERO);
            }
            usageList.add(u);
            versionIds.add(u.getVersionId());
        }

        // 2. 回填 version 元信息 + 错误码 Top5 + 引用关系
        if (CollUtil.isNotEmpty(versionIds)) {
            Map<Long, ModelEngineVersion> versionMap = versionMetaMap(versionIds);
            Map<Long, List<KeyCountVo>> errorCodeMap = errorCodeTop5ByVersion(versionIds, start7d, now);
            Map<Long, int[]> refCountMap = modelReferenceCount(versionIds);
            for (ModelUsageVo u : usageList) {
                ModelEngineVersion v = versionMap.get(u.getVersionId());
                if (v != null) {
                    u.setModelName(v.getModelName());
                    u.setVersion(v.getVersion());
                    u.setApiClientTypeDesc(resolveApiClientTypeDesc(v.getApiClientType()));
                }
                u.setErrorCodeTop5(errorCodeMap.getOrDefault(u.getVersionId(), Collections.emptyList()));
                int[] refs = refCountMap.getOrDefault(u.getVersionId(), new int[2]);
                u.setRouteRefCount(refs[0]);
                u.setPlanRefCount(refs[1]);
            }
        }
        vo.setTopByCalls(usageList);
        return vo;
    }

    /** 批量查 version 元信息（version 号 + apiClientType） */
    private Map<Long, ModelEngineVersion> versionMetaMap(List<Long> versionIds) {
        Query q = new Query(Criteria.where("_id").in(versionIds));
        q.fields().include("version", "api_client_type", "model_name");
        List<ModelEngineVersion> list = mongoTemplate.find(q, ModelEngineVersion.class);
        return BaseEntityUtil.toMap(list, ModelEngineVersion::getId);
    }

    /** 每个版本近 7 天失败错误码 Top5（metadata_field status=3），按版本分组各取前 5 */
    private Map<Long, List<KeyCountVo>> errorCodeTop5ByVersion(List<Long> versionIds, LocalDateTime start, LocalDateTime end) {
        Aggregation agg = Aggregation.newAggregation(
                Aggregation.match(new Criteria().andOperator(
                        Criteria.where("create_time").gte(start),
                        Criteria.where("create_time").lte(end),
                        Criteria.where("model_version_id").in(versionIds),
                        Criteria.where("status").is(3),
                        Criteria.where("error_code").ne(null))),
                Aggregation.group("model_version_id", "error_code").count().as("count"),
                Aggregation.sort(Sort.Direction.DESC, "count")
        );
        AggregationResults<Document> results = mongoTemplate.aggregate(agg, COLL_METADATA_FIELD, Document.class);
        // 按版本分组，每组取前 5
        Map<Long, List<KeyCountVo>> bucket = new HashMap<>();
        for (Document doc : results.getMappedResults()) {
            Document idDoc = doc.get("_id", Document.class);
            Long versionId = idDoc.get("model_version_id", Number.class).longValue();
            String errorCode = idDoc.getString("error_code");
            KeyCountVo item = new KeyCountVo();
            item.setKey(errorCode);
            item.setKeyDesc(errorCode);
            item.setCount(doc.get("count", Number.class).longValue());
            bucket.computeIfAbsent(versionId, k -> new ArrayList<>()).add(item);
        }
        Map<Long, List<KeyCountVo>> result = new HashMap<>();
        for (Map.Entry<Long, List<KeyCountVo>> e : bucket.entrySet()) {
            List<KeyCountVo> sorted = new ArrayList<>(e.getValue());
            sorted.sort((a, b) -> Long.compare(b.getCount(), a.getCount()));
            result.put(e.getKey(), sorted.size() > 5 ? sorted.subList(0, 5) : sorted);
        }
        return result;
    }

    /**
     * 静态引用：route.fields.modelVersionId 包含该 version 的 route 数 + 间接 plan 数。
     * <p>当前实现全量扫 route + plan 表（量级千条以下可接受）；后续如增长到万级，
     * 改为在 route 表建 fields.model_version_id 多键索引或预聚合。</p>
     */
    private Map<Long, int[]> modelReferenceCount(List<Long> versionIds) {
        // 1. 全量路由（只取 id + fields），过滤出引用目标 version 的 route
        Query rq = new Query(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()));
        rq.fields().include("fields");
        List<ModelEngineRoute> allRoutes = mongoTemplate.find(rq, ModelEngineRoute.class);
        Set<Long> versionIdSet = new HashSet<>(versionIds);
        Map<Long, List<Long>> routeToVersions = new HashMap<>();
        for (ModelEngineRoute r : allRoutes) {
            if (CollUtil.isEmpty(r.getFields())) {
                continue;
            }
            for (RouteField rf : r.getFields()) {
                if (rf.getModelVersionId() != null && versionIdSet.contains(rf.getModelVersionId())) {
                    routeToVersions.computeIfAbsent(r.getId(), k -> new ArrayList<>()).add(rf.getModelVersionId());
                }
            }
        }
        // 2. routeRefCount（每个 version 被多少 route 引用）
        Map<Long, Integer> routeRefCount = new HashMap<>();
        for (List<Long> vs : routeToVersions.values()) {
            for (Long v : new HashSet<>(vs)) {
                routeRefCount.merge(v, 1, Integer::sum);
            }
        }
        // 3. planRefCount：查所有 plan.routes.routeId，命中上述 route 集合
        Set<Long> refRouteIds = routeToVersions.keySet();
        Map<Long, Integer> planRefCount = new HashMap<>();
        if (CollUtil.isNotEmpty(refRouteIds)) {
            Query pq = new Query(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()));
            pq.fields().include("routes");
            List<ModelEnginePlan> allPlans = mongoTemplate.find(pq, ModelEnginePlan.class);
            for (ModelEnginePlan p : allPlans) {
                if (CollUtil.isEmpty(p.getRoutes())) {
                    continue;
                }
                // 该 plan 引用的 version 集合（去重）
                Set<Long> planVersionSet = new HashSet<>();
                for (PlanRoute pr : p.getRoutes()) {
                    List<Long> vs = routeToVersions.get(pr.getRouteId());
                    if (vs != null) {
                        planVersionSet.addAll(vs);
                    }
                }
                for (Long v : planVersionSet) {
                    planRefCount.merge(v, 1, Integer::sum);
                }
            }
        }
        // 4. 组装 int[2] = {routeRefCount, planRefCount}
        Map<Long, int[]> result = new HashMap<>();
        for (Long v : versionIds) {
            result.put(v, new int[]{
                    routeRefCount.getOrDefault(v, 0),
                    planRefCount.getOrDefault(v, 0)});
        }
        return result;
    }

    // ============================================================
    // ④ 变更时间线
    // ============================================================

    /** ④ 变更时间线：近 50 条变更日志（按 _id DESC），按 entityType 批量回填实体名称 */
    public ChangeTimelineVo getChangeTimeline() {
        ChangeTimelineVo vo = new ChangeTimelineVo();
        // 1. 近 50 条（按 _id 降序，_id 含时间信息且已有索引；与 ChangeLogRepository.getPageList 一致用 _id）
        Query q = new Query(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()));
        q.with(Sort.by(Sort.Direction.DESC, "_id"));
        q.limit(50);
        List<ModelEngineChangeLog> logs = mongoTemplate.find(q, ModelEngineChangeLog.class);

        // 2. 按 entityType 分组收集 entityId，批量回填 name
        Map<Integer, Set<Long>> entityIdsByType = new HashMap<>();
        for (ModelEngineChangeLog l : logs) {
            if (l.getEntityType() != null && l.getEntityId() != null) {
                entityIdsByType.computeIfAbsent(l.getEntityType(), k -> new HashSet<>()).add(l.getEntityId());
            }
        }
        Map<Integer, Map<Long, String>> nameMaps = new HashMap<>();
        for (Map.Entry<Integer, Set<Long>> e : entityIdsByType.entrySet()) {
            nameMaps.put(e.getKey(), batchEntityName(e.getKey(), e.getValue()));
        }

        // 3. 组装 ChangeItemVo
        List<ChangeItemVo> items = new ArrayList<>();
        for (ModelEngineChangeLog l : logs) {
            ChangeItemVo item = new ChangeItemVo();
            item.setEntityType(l.getEntityType());
            item.setEntityTypeDesc(resolveEntityTypeDesc(l.getEntityType()));
            item.setEntityId(l.getEntityId());
            Map<Long, String> nm = nameMaps.get(l.getEntityType());
            item.setEntityName(nm != null ? nm.get(l.getEntityId()) : null);
            item.setChangeType(l.getChangeType());
            item.setChangeTypeDesc(resolveChangeTypeDesc(l.getChangeType()));
            item.setOperator(l.getOperator());
            item.setCreateTime(l.getCreateTime());
            items.add(item);
        }
        vo.setItems(items);
        return vo;
    }

    /** 按 entityType 批量查实体名称 */
    private Map<Long, String> batchEntityName(Integer entityType, Set<Long> ids) {
        EntityTypeEnum type = resolveEntityType(entityType);
        if (type == null || CollUtil.isEmpty(ids)) {
            return Collections.emptyMap();
        }
        switch (type) {
            case CAPABILITY:
                return entityNameMap(ModelEngineCapability.class, ids);
            case PLAN:
                return entityNameMap(ModelEnginePlan.class, ids);
            case ROUTE:
                return entityNameMap(ModelEngineRoute.class, ids);
            case VERSION:
                return versionNameMap(ids);
            case FIELD:
                return entityNameMap(ModelEngineField.class, ids);
            case SUBSCRIPTION:
                // subscription 无独立 name，用 mall_name 代替
                Query q = new Query(Criteria.where("_id").in(ids));
                q.fields().include("mall_name");
                List<ModelEngineSubscription> subs = mongoTemplate.find(q, ModelEngineSubscription.class);
                Map<Long, String> m = new HashMap<>();
                for (ModelEngineSubscription s : subs) {
                    m.put(s.getId(), s.getMallName());
                }
                return m;
            default:
                return Collections.emptyMap();
        }
    }

    /** 批量查实体 name 字段（capability/plan/route/field 用 name） */
    private <T> Map<Long, String> entityNameMap(Class<T> clazz, Set<Long> ids) {
        Query q = new Query(Criteria.where("_id").in(ids));
        q.fields().include("name");
        List<T> list = mongoTemplate.find(q, clazz);
        Map<Long, String> m = new HashMap<>();
        for (T t : list) {
            if (t instanceof ModelEngineCapability) {
                ModelEngineCapability c = (ModelEngineCapability) t;
                m.put(c.getId(), c.getName());
            } else if (t instanceof ModelEnginePlan) {
                ModelEnginePlan p = (ModelEnginePlan) t;
                m.put(p.getId(), p.getName());
            } else if (t instanceof ModelEngineRoute) {
                ModelEngineRoute r = (ModelEngineRoute) t;
                m.put(r.getId(), r.getName());
            } else if (t instanceof ModelEngineField) {
                ModelEngineField f = (ModelEngineField) t;
                m.put(f.getId(), f.getName());
            }
        }
        return m;
    }

    /** version 用 version 号代替 name，投影 version 字段 */
    private Map<Long, String> versionNameMap(Set<Long> ids) {
        Query q = new Query(Criteria.where("_id").in(ids));
        q.fields().include("version");
        List<ModelEngineVersion> list = mongoTemplate.find(q, ModelEngineVersion.class);
        Map<Long, String> m = new HashMap<>();
        for (ModelEngineVersion v : list) {
            m.put(v.getId(), v.getVersion());
        }
        return m;
    }

    private EntityTypeEnum resolveEntityType(Integer code) {
        if (code == null) {
            return null;
        }
        for (EntityTypeEnum e : EntityTypeEnum.values()) {
            if (e.getCode().equals(code)) {
                return e;
            }
        }
        return null;
    }

    private String resolveEntityTypeDesc(Integer code) {
        EntityTypeEnum e = resolveEntityType(code);
        return e != null ? e.getDesc() : null;
    }

    private String resolveChangeTypeDesc(Integer code) {
        if (code == null) {
            return null;
        }
        for (ChangeTypeEnum e : ChangeTypeEnum.values()) {
            if (e.getCode().equals(code)) {
                return e.getDesc();
            }
        }
        return null;
    }

    // ============================================================
    // ⑤ 商场覆盖
    // ============================================================

    /** ⑤ 商场覆盖：订阅商场数 + 方案覆盖 Top10 + 近 7 天活跃商场数 */
    public MallCoverageVo getMallCoverage() {
        MallCoverageVo vo = new MallCoverageVo();

        // 1. 已订阅商场数（distinct mall_id, status=EFFECTIVE）
        Aggregation subAgg = Aggregation.newAggregation(
                Aggregation.match(new Criteria().andOperator(
                        Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()),
                        Criteria.where("status").is(SubscriptionStatusEnum.EFFECTIVE.getCode()))),
                Aggregation.group("mall_id")
        );
        AggregationResults<Document> subResults = mongoTemplate.aggregate(subAgg, "model_engine_subscription", Document.class);
        vo.setSubscribedMallCount(subResults.getMappedResults().size());

        // 2. 方案覆盖商场数 Top10（按 plan_id 分组 count, status=EFFECTIVE）
        Aggregation planAgg = Aggregation.newAggregation(
                Aggregation.match(new Criteria().andOperator(
                        Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()),
                        Criteria.where("status").is(SubscriptionStatusEnum.EFFECTIVE.getCode()),
                        Criteria.where("plan_id").ne(null))),
                Aggregation.group("plan_id").count().as("count"),
                Aggregation.sort(Sort.Direction.DESC, "count"),
                Aggregation.limit(10)
        );
        AggregationResults<Document> planResults = mongoTemplate.aggregate(planAgg, "model_engine_subscription", Document.class);
        List<TopItemVo> planTop = new ArrayList<>();
        List<Long> planIds = new ArrayList<>();
        for (Document doc : planResults.getMappedResults()) {
            TopItemVo item = new TopItemVo();
            item.setId(doc.get("_id", Number.class).longValue());
            item.setCount(doc.get("count", Number.class).longValue());
            planTop.add(item);
            planIds.add(item.getId());
        }
        if (CollUtil.isNotEmpty(planIds)) {
            Query pq = new Query(Criteria.where("_id").in(planIds));
            pq.fields().include("name");
            List<ModelEnginePlan> plans = mongoTemplate.find(pq, ModelEnginePlan.class);
            Map<Long, String> nameMap = BaseEntityUtil.toMap(plans, ModelEnginePlan::getId, ModelEnginePlan::getName);
            for (TopItemVo item : planTop) {
                item.setName(nameMap.get(item.getId()));
            }
        }
        vo.setPlanCoverageTop10(planTop);

        // 3. 近 7 天活跃商场数（distinct mallId from metadata）
        LocalDateTime now = LocalDateTime.now();
        LocalDateTime start7d = now.minusDays(7);
        Aggregation activeAgg = Aggregation.newAggregation(
                Aggregation.match(new Criteria().andOperator(
                        Criteria.where("create_time").gte(start7d),
                        Criteria.where("create_time").lte(now),
                        Criteria.where("mall_id").ne(null))),
                Aggregation.group("mall_id")
        );
        AggregationResults<Document> activeResults = mongoTemplate.aggregate(activeAgg, COLL_METADATA, Document.class);
        vo.setActiveMall7d(activeResults.getMappedResults().size());

        return vo;
    }

    // ============================================================
    // ⑥ 最近调用流水
    // ============================================================

    /** ⑥ 最近调用流水：m_recognition_metadata 近 20 条（create_time DESC），回填 mallName/planName */
    public List<RecognitionCallVo> getRecentCalls() {
        Query q = new Query();
        q.with(Sort.by(Sort.Direction.DESC, "create_time"));
        q.limit(20);
        List<MRecognitionMetadata> list = mongoTemplate.find(q, MRecognitionMetadata.class);
        if (CollUtil.isEmpty(list)) {
            return Collections.emptyList();
        }

        // 批量回填 mallName（从 subscription 取，按 mallId 去重）
        Set<Long> mallIds = new HashSet<>();
        Set<Long> planIds = new HashSet<>();
        for (MRecognitionMetadata m : list) {
            if (m.getMallId() != null) {
                mallIds.add(m.getMallId());
            }
            if (m.getPlanId() != null) {
                planIds.add(m.getPlanId());
            }
        }
        Map<Long, String> mallNameMap = mallNameMap(mallIds);
        Map<Long, String> planNameMap = planNameMap(planIds);

        List<RecognitionCallVo> result = new ArrayList<>();
        for (MRecognitionMetadata m : list) {
            RecognitionCallVo vo = new RecognitionCallVo();
            vo.setId(m.getId());
            vo.setOrderNo(m.getOrderNo());
            vo.setMallId(m.getMallId());
            vo.setMallName(m.getMallId() != null ? mallNameMap.get(m.getMallId()) : null);
            vo.setPlanId(m.getPlanId());
            vo.setPlanName(m.getPlanId() != null ? planNameMap.get(m.getPlanId()) : null);
            vo.setStatus(m.getStatus());
            vo.setStatusDesc(resolveRecognitionStatusDesc(m.getStatus()));
            vo.setErrorCode(m.getErrorCode());
            vo.setSourceType(m.getSourceType());
            vo.setImageUrl(m.getImageUrl());
            vo.setCreateTime(m.getCreateTime());
            result.add(vo);
        }
        return result;
    }

    /** 按 mallId 批量查商场名（从 subscription 取 mall_name） */
    private Map<Long, String> mallNameMap(Set<Long> mallIds) {
        if (CollUtil.isEmpty(mallIds)) {
            return Collections.emptyMap();
        }
        Query q = new Query(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode())
                .and("mall_id").in(mallIds));
        q.fields().include("mall_id", "mall_name");
        List<ModelEngineSubscription> subs = mongoTemplate.find(q, ModelEngineSubscription.class);
        Map<Long, ModelEngineSubscription> subMap = BaseEntityUtil.toMapFirst(subs, ModelEngineSubscription::getMallId);
        Map<Long, String> result = new HashMap<>();
        for (Map.Entry<Long, ModelEngineSubscription> e : subMap.entrySet()) {
            result.put(e.getKey(), e.getValue().getMallName());
        }
        return result;
    }

    /** 按 planId 批量查方案名 */
    private Map<Long, String> planNameMap(Set<Long> planIds) {
        if (CollUtil.isEmpty(planIds)) {
            return Collections.emptyMap();
        }
        Query q = new Query(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode())
                .and("_id").in(planIds));
        q.fields().include("name");
        List<ModelEnginePlan> plans = mongoTemplate.find(q, ModelEnginePlan.class);
        return BaseEntityUtil.toMap(plans, ModelEnginePlan::getId, ModelEnginePlan::getName);
    }

    private String resolveRecognitionStatusDesc(Integer code) {
        if (code == null) {
            return null;
        }
        for (RecognitionStatusEnum e : RecognitionStatusEnum.values()) {
            if (e.getCode().equals(code)) {
                return e.getDesc();
            }
        }
        return null;
    }

    // ============================================================
    // 基础查询工具
    // ============================================================

    private long count(Class<?> entityClass, Criteria... criterias) {
        Query query = new Query(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()));
        for (Criteria c : criterias) {
            query.addCriteria(c);
        }
        return mongoTemplate.count(query, entityClass);
    }

    private <T> T findOne(Class<T> entityClass, Criteria... criterias) {
        Query query = new Query(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()));
        for (Criteria c : criterias) {
            query.addCriteria(c);
        }
        return mongoTemplate.findOne(query, entityClass);
    }
}
