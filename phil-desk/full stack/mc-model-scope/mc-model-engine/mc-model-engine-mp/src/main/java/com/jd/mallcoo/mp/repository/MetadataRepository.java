package com.jd.mallcoo.mp.repository;

import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.mp.contract.MetadataPageListRequest;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadata;
import com.jd.mallcoo.mp.repository.base.BaseRepository;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

/**
 * 识别元数据主表 Repository（mp 模块只读查询）
 *
 * @author mallcoo
 */
@Repository
public class MetadataRepository extends BaseRepository<MRecognitionMetadata, Long> {

    private static final DateTimeFormatter FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    /**
     * 分页查询识别元数据列表（offset 分页，_id 降序；先 count 后查数据）
     *
     * @param request        分页查询请求
     * @param metadataIdSet  routeId 反查的 metadataId 集合（可为 null，null 时跳过该过滤）
     */
    public Pager<MRecognitionMetadata> getPageList(MetadataPageListRequest request, List<Long> metadataIdSet) {
        Query query = buildPageQuery(request, metadataIdSet);
        long totalCount = super.count(query);
        Pager<MRecognitionMetadata> pager = new Pager<>(request.getPageIndex(), request.getPageSize());
        if (totalCount > 0) {
            query.with(Sort.by(Sort.Direction.DESC, "_id"));
            query.skip((long) (request.getPageIndex() - 1) * request.getPageSize());
            query.limit(request.getPageSize());
            pager.setData(super.getList(query));
            pager.setTotalCount(totalCount);
        }
        return pager;
    }

    /**
     * 构建查询条件（不含 sort/skip/limit，供 getPageList 与 count 共用）
     */
    private Query buildPageQuery(MetadataPageListRequest request, List<Long> metadataIdSet) {
        Query query = generateNormalQuery();
        if (request.getOrderNo() != null) {
            query.addCriteria(Criteria.where("order_no").is(request.getOrderNo()));
        }
        if (request.getMallId() != null) {
            query.addCriteria(Criteria.where("mall_id").is(request.getMallId()));
        }
        if (request.getStatus() != null) {
            query.addCriteria(Criteria.where("status").is(request.getStatus()));
        }
        if (request.getPlanId() != null) {
            query.addCriteria(Criteria.where("plan_id").is(request.getPlanId()));
        }
        if (request.getSourceType() != null) {
            query.addCriteria(Criteria.where("source_type").is(request.getSourceType()));
        }
        if (request.getStartTime() != null && request.getEndTime() != null) {
            LocalDateTime start = LocalDateTime.parse(request.getStartTime(), FORMATTER);
            LocalDateTime end = LocalDateTime.parse(request.getEndTime(), FORMATTER);
            query.addCriteria(new Criteria().andOperator(
                    Criteria.where("create_time").gte(start),
                    Criteria.where("create_time").lte(end)
            ));
        }
        if (metadataIdSet != null && !metadataIdSet.isEmpty()) {
            query.addCriteria(Criteria.where("_id").in(metadataIdSet));
        }
        return query;
    }
}