package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRScene;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import org.springframework.util.StringUtils;

import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;
import java.util.regex.PatternSyntaxException;

/**
 * 二维码场景 Repository
 * 对应 .NET: PQRSceneRepo
 *
 * @author Auto Generated
 */
@Repository
public class PQRSceneRepo extends SPMallBaseRepository<PQRScene, String> {

    /** MongoDB 字段名常量 */
    private static final String FIELD_MALL_ID = "MallID";
    private static final String FIELD_SCENE = "Scene";
    private static final String FIELD_BUSINESS_TYPE = "BusinessType";
    private static final String FIELD_STATUS = "Status";
    private static final String FIELD_UPDATE_TIME = "UpdateTime";
    private static final String FIELD_CREATE_TIME = "CreateTime";

    /** 分页常量 */
    private static final int DEFAULT_PAGE_INDEX = 1;
    private static final int DEFAULT_PAGE_SIZE = 20;
    private static final int MAX_PAGE_SIZE = 100;

    /**
     * 查询场景分页列表
     *
     * @param mallId       商场ID
     * @param pageIndex     页码（从1开始）
     * @param pageSize      每页数量
     * @param keyword       关键词搜索
     * @param businessType  业务类型
     * @param status        状态
     * @return 场景列表
     */
    public List<PQRScene> findScenes(Long mallId, Integer pageIndex, Integer pageSize, String keyword, Integer businessType, Status status) {
        // 参数校验与默认值处理
        int validPageIndex = (pageIndex == null || pageIndex < 1) ? DEFAULT_PAGE_INDEX : pageIndex;
        int validPageSize = (pageSize == null || pageSize < 1) ? DEFAULT_PAGE_SIZE : Math.min(pageSize, MAX_PAGE_SIZE);
        
        Criteria criteria = buildCriteria(mallId, keyword, businessType, status);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Order.desc(FIELD_CREATE_TIME)));
        query.skip((long) (validPageIndex - 1) * validPageSize).limit(validPageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 统计场景数量
     *
     * @param mallId       商场ID
     * @param keyword      关键词搜索
     * @param businessType 业务类型
     * @param status        状态
     * @return 总记录数
     */
    public long countScenes(Long mallId, String keyword, Integer businessType, Status status) {
        Criteria criteria = buildCriteria(mallId, keyword, businessType, status);
        Query query = Query.query(criteria);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 构建查询过滤条件
     *
     * @param mallId       商场ID
     * @param keyword      关键词搜索
     * @param businessType 业务类型
     * @param status       状态
     * @return 组合后的 Criteria
     */
    private Criteria buildCriteria(Long mallId, String keyword, Integer businessType, Status status) {
        List<Criteria> criteriaList = new ArrayList<>();
        
        if (mallId != null) {
            criteriaList.add(Criteria.where(FIELD_MALL_ID).is(mallId));
        }
        if (StringUtils.hasText(keyword)) {
            criteriaList.add(Criteria.where(FIELD_SCENE).regex(safeRegex(keyword)));
        }
        if (businessType != null && businessType != 0) {
            criteriaList.add(Criteria.where(FIELD_BUSINESS_TYPE).is(businessType));
        }
        if (status != null) {
            criteriaList.add(Criteria.where(FIELD_STATUS).is(status.getValue()));
        }
        
        // 处理空条件列表，避免 andOperator 抛出异常
        if (criteriaList.isEmpty()) {
            return new Criteria();
        }
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }

    /**
     * 安全地将字符串转换为正则表达式模式
     * 转义特殊字符防止正则注入
     *
     * @param keyword 原始关键词
     * @return 编译后的 Pattern
     */
    private Pattern safeRegex(String keyword) {
        try {
            // 转义正则特殊字符，只做模糊匹配
            String escaped = Pattern.quote(keyword);
            return Pattern.compile(escaped, Pattern.CASE_INSENSITIVE);
        } catch (PatternSyntaxException e) {
            // 如果转义后仍有问题，使用字面量匹配
            return Pattern.compile(Pattern.quote(keyword));
        }
    }

    /**
     * 更新场景
     */
    public void update(PQRScene scene) {
        save(scene);
    }

    /**
     * 根据ID更新场景
     */
    public void update(String id, PQRScene scene) {
        getMongoTemplate().findAndReplace(Query.query(Criteria.where("_id").is(id)), scene);
    }
}
