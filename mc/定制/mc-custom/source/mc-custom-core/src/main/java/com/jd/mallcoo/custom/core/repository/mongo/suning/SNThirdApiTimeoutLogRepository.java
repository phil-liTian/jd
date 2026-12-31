package com.jd.mallcoo.custom.core.repository.mongo.suning;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.suning.SNThirdApiTimeoutLog;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 苏宁第三方接口调用超时日志仓储
 */
@Repository
public class SNThirdApiTimeoutLogRepository extends BaseIDRepository<SNThirdApiTimeoutLog> {

    /**
     * 记录一次超时日志：直接新增，重试次数为1，最后一次重试时间为当前时间
     */
    public void recordTimeout(Long mallId, String url, String args) {
        SNThirdApiTimeoutLog entity = new SNThirdApiTimeoutLog();
        entity.setMallid(mallId);
        entity.setUrl(url);
        entity.setArgs(args);
        entity.setRetryCount(1);
        entity.setLastRetryTime(LocalDateTime.now());
        entity.setIsDel(false);
        entity.setCreateTime(LocalDateTime.now());
        entity.setUpdateTime(LocalDateTime.now());
        mongoTemplate.insert(entity);
    }

    /**
     * 查询待重新同步的超时日志：最近7天内、重试次数 <= 3，按重试次数升序，一次最多取20条
     */
    public List<SNThirdApiTimeoutLog> getReSyncLogs() {
        Criteria criteria = Criteria.where("retryCount").lte(3)
                .and(DBConsts.CREATE_TIME).gte(LocalDateTime.now().minusDays(7));
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, "retryCount"));
        query.limit(10);
        return query(query);
    }

    /**
     * 更新重试次数与最后一次重试时间
     */
    public void increaseRetryCount(Long id, Integer retryCount) {
        Map<String, Object> fields = new HashMap<>();
        fields.put("retryCount", retryCount);
        fields.put("lastRetryTime", LocalDateTime.now());
        fields.put(DBConsts.UPDATE_TIME, LocalDateTime.now());
        updateFieldsById(id, fields);
    }

    /**
     * 物理删除记录
     */
    public void removeById(Long id) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        mongoTemplate.remove(new Query(criteria), getClassT());
    }
}