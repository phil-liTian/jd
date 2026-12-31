package com.jd.mallcoo.crm.job.bizlog.service;

import com.github.benmanes.caffeine.cache.Caffeine;
import com.github.benmanes.caffeine.cache.LoadingCache;
import com.jd.mallcoo.crm.job.bizlog.entity.BizLogEntity;
import com.jd.mallcoo.crm.job.bizlog.entity.DataChangeMessageEntity;
import com.jd.mallcoo.crm.job.bizlog.entity.RowMap;
import com.jd.mallcoo.crm.job.bizlog.repository.BizLogRepo;
import com.jd.mallcoo.crm.job.bizlog.repository.DataChangeMessageRepo;
import com.jd.mallcoo.crm.pojo.information.ColumnConfigEntity;
import com.jd.mallcoo.crm.repository.information.ColumnConfigRepo;
import com.jd.mallcoo.crm.repository.information.TableSchemaRepo;
import com.jd.mallcoo.framework.utils.JsonUtil;
import net.javacrumbs.shedlock.spring.annotation.SchedulerLock;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.scheduling.annotation.Async;
import org.springframework.scheduling.annotation.Scheduled;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.TimeUnit;

@Service
public class CrmBizLogService {

    private static final Logger logger = LoggerFactory.getLogger(CrmBizLogService.class);

    @Autowired
    private DataChangeMessageRepo dataChangeMessageRepo;

    @Autowired
    private ColumnConfigRepo columnConfigRepo;

    @Autowired
    private BizLogRepo bizLogRepo;
    @Autowired
    private TableSchemaRepo tableSchemaRepo;

    private static DateTimeFormatter dtFormatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss.SSS");

    LoadingCache<String, Map<String, ColumnConfigEntity>> cache = Caffeine.newBuilder()
            .expireAfterWrite(1, TimeUnit.DAYS)
            .refreshAfterWrite(5, TimeUnit.MINUTES)
            .maximumSize(10)
            .build(key -> getByDatabaseAndTable(key));

    LoadingCache<String, Optional<Map<String, String>>> tableCache = Caffeine.newBuilder()
            .expireAfterWrite(1, TimeUnit.DAYS)
            .refreshAfterWrite(5, TimeUnit.MINUTES)
            .maximumSize(10)
            .build(key -> tableSchemaRepo.getByDB(key));

    public Map<String, ColumnConfigEntity> getByDatabaseAndTable(String key) {
        String[] arr = StringUtils.split(key, ':');
        Map<String, ColumnConfigEntity> columnMap = columnConfigRepo.getColMap(arr[0], arr[1]);
        return columnMap;
    }

    public String getTableComment(String db, String tableName) {
        Optional<Map<String, String>> tables = tableCache.get(db);
        return tables.filter(p -> p != null).map(p -> p.get(tableName)).orElse(null);
    }

    @Async
    @Scheduled(fixedRate = 1000)
    @SchedulerLock(
            name = "bizLogTask",
            lockAtMostFor = "1s",
            lockAtLeastFor = "200ms"
    )
    public void consume() {
        List<DataChangeMessageEntity> list = dataChangeMessageRepo.batchPoll();
        if (CollectionUtils.isEmpty(list)) {
            return;
        }
        List<BizLogEntity> logs = new ArrayList<>();
        List<String> ids = new ArrayList<>();
        for (DataChangeMessageEntity entity : list) {
            String cacheKey = String.format("%s:%s", entity.getDatabase(), entity.getTable());
            Map<String, ColumnConfigEntity> columnConfigMap = cache.get(cacheKey);
            BizLogEntity logEntity = new BizLogEntity();
            logEntity.TableName = entity.getTable();
            logEntity.TableNameCN = getTableComment(entity.getDatabase(), entity.getTable());
            String msgStr = entity.getMsgStr();
            if (StringUtils.isBlank(msgStr)) {
                continue;
            }
            RowMap rowMap = JsonUtil.parseObject(msgStr, RowMap.class);
            Map<String, Object> map = rowMap.getData();
            if ("organize".equals(entity.getTable())) {
                logEntity.GroupId = Long.parseLong(map.getOrDefault("id", 0).toString());
            } else {
                logEntity.GroupId = Long.parseLong(map.getOrDefault("group_id", 0).toString());
            }
            if ("project".equals(entity.getTable())) {
                logEntity.ProjectId = Long.parseLong(map.getOrDefault("id", 0).toString());
            } else {
                logEntity.ProjectId = Long.parseLong(map.getOrDefault("project_id", 0).toString());
            }
            logEntity.JsonDoc = JsonUtil.serialize(map);
            Object idObj = 0;
            Map<String, Object> contentMap = new LinkedHashMap<>();
            for (Map.Entry<String, Object> entry : map.entrySet()) {
                ColumnConfigEntity columnConfig = columnConfigMap.get(entry.getKey());
                if (columnConfig == null) {
                    break;
                }
                if ("PRI".equalsIgnoreCase(columnConfig.columnKey)) {
                    idObj = entry.getValue();
                }
                contentMap.put(columnConfig.comment, entry.getValue());
            }
            logEntity.BizRefID = idObj.toString();
            logEntity.Content = JsonUtil.serialize(contentMap);
            Object updaterIdObj = map.getOrDefault("updater_id", 0);
            logEntity.OperatorID = Long.parseLong(updaterIdObj.toString());
            if (logEntity.OperatorID == 0) {
                Object creatorObj = map.getOrDefault("creater_id", 0);
                logEntity.OperatorID = Long.parseLong(creatorObj.toString());
            }
            Object updaterObj = map.getOrDefault("updater", "");
            logEntity.Operator = updaterObj.toString();
            if (StringUtils.isEmpty(logEntity.Operator)) {
                Object creator = map.getOrDefault("creater", "");
                logEntity.Operator = creator.toString();
            }
            Object updateTimeObj = map.get("update_time");
            if (updateTimeObj != null) {
                logEntity.OperateTime = LocalDateTime.parse(updateTimeObj.toString(), dtFormatter);
            }
            logEntity.CreateTime = LocalDateTime.now();
            logs.add(logEntity);
            ids.add(entity.getId());
        }
        CompletableFuture<Boolean> f = CompletableFuture.supplyAsync(() -> bizLogRepo.insert(logs))
                .thenApplyAsync(flag -> {
                    if (flag) {
                        dataChangeMessageRepo.delete(ids);
                    }
                    return true;
                }).exceptionally(e -> {
                    logger.error(e.getMessage(), e);
                    return false;
                });
        f.join();
    }
}
