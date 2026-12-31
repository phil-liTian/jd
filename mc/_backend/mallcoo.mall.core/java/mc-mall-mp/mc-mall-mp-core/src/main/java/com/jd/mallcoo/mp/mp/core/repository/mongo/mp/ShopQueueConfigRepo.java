package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.restaurant.ShopQueueConfig;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 商户排队配置 Repository (MP 管理后台)
 * 原 C#: ShopQueueConfigRepo
 * 继承: MallBase_OPLog_Repository_Mongo<ShopQueueConfig, long>
 * 数据库: SP_Mall (标准版)
 * 
 * 注意：数据库字段名使用 @Field 注解值（PascalCase）
 */
@Repository
public class ShopQueueConfigRepo extends SPMallBaseRepository<ShopQueueConfig, Long> {

    /**
     * 获取列表
     */
    public List<ShopQueueConfig> getList(Long mallID, String shopName, Status status, int pageIndex, int pageSize) {
        Query query = buildQuery(mallID, shopName, status);
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);

        return getList(query);
    }

    /**
     * 获取数量
     */
    public long getCount(Long mallID, String shopName, Status status) {
        Query query = buildQuery(mallID, shopName, status);
        return count(query);
    }

    /**
     * 构建查询条件
     */
    private Query buildQuery(Long mallID, String shopName, Status status) {
        Query query = new Query();
        List<Criteria> criteriaList = new ArrayList<>();

        if (mallID != null) {
            criteriaList.add(Criteria.where("MallID").is(mallID));
        }

        if (shopName != null && !shopName.isEmpty()) {
            Pattern pattern = Pattern.compile(Pattern.quote(shopName), Pattern.CASE_INSENSITIVE);
            criteriaList.add(Criteria.where("ShopName").regex(pattern));
        }

        if (status != null) {
            criteriaList.add(Criteria.where("Status").is(status.getCode()));
        } else {
            criteriaList.add(Criteria.where("Status").ne(Status.Deleted.getCode()));
        }

        if (!criteriaList.isEmpty()) {
            query.addCriteria(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        }

        return query;
    }
}
