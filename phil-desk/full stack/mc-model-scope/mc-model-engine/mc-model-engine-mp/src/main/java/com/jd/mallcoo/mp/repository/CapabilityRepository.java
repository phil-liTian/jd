package com.jd.mallcoo.mp.repository;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineCapability;
import com.jd.mallcoo.mp.repository.base.BaseRepository;
import com.jd.mallcoo.mp.utils.AuthRepUtil;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author mallcoo
 */
@Repository
public class CapabilityRepository extends BaseRepository<ModelEngineCapability, Long> {

    /**
     * 分页查询能力域列表（按条件过滤 + offset/limit 分页 + _id 升序）
     */
    public Pager<ModelEngineCapability> getPageList(String code, Integer status, int pageIndex, int pageSize) {
        Query query = buildPageQuery(code, status);
        long totalCount = super.count(query);
        Pager<ModelEngineCapability> pager = new Pager<>(pageIndex, pageSize);
        if (totalCount > 0) {
            query.with(Sort.by(Sort.Direction.ASC, "_id"));
            query.skip((long) (pageIndex - 1) * pageSize);
            query.limit(pageSize);
            pager.setData(super.getList(query));
            pager.setTotalCount(totalCount);
        }
        return pager;
    }

    private Query buildPageQuery(String code, Integer status) {
        Query query = generateNormalQuery();
        if (StrUtil.isNotBlank(code)) {
            query.addCriteria(Criteria.where("code").is(code));
        }
        if (status != null) {
            query.addCriteria(Criteria.where("status").is(status));
        }
        return query;
    }

    /**
     * 按 code 查询能力域（唯一性校验用）
     */
    public ModelEngineCapability getByCode(String code) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("code").is(code));
        return super.get(query);
    }

    /**
     * 反查包含某 fieldCode 的能力域
     */
    public List<ModelEngineCapability> getByFieldCode(Integer fieldCode) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("field_codes").is(fieldCode));
        return super.getList(query);
    }

    /**
     * 排除自身的 code 重复检查（String code）
     */
    public boolean existsByCode(String code, Long excludeId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("code").is(code));
        if (excludeId != null && excludeId > 0L) {
            query.addCriteria(Criteria.where("_id").ne(excludeId));
        }
        return super.get(query) != null;
    }

    /**
     * 按主键查询
     */
    public ModelEngineCapability getById(Long id) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        return super.get(query);
    }

    /**
     * 按主键查询
     */
    public List<ModelEngineCapability> getByIds(List<Long> ids) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").in(ids));
        return super.getList(query);
    }

    /**
     * 更新能力域（Service 不构建 Update）
     */
    public void updateCapability(Long id, String code, String name, List<Integer> fieldCodes, String description) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        Update update = AuthRepUtil.buildUpdate();
        update.set("code", code);
        update.set("name", name);
        update.set("field_codes", fieldCodes);
        update.set("description", description);
        super.updateOne(query, update);
    }

    /**
     * 逻辑删除（biz_status → DELETED）
     */
    public void deleteLogic(Long id) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        Update update = AuthRepUtil.buildUpdate();
        update.set("biz_status", BizStatusEnum.DELETED.getCode());
        super.updateOne(query, update);
    }

    /**
     * 状态流转
     */
    public void updateStatus(Long id, Integer status) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        Update update = AuthRepUtil.buildUpdate();
        update.set("status", status);
        super.updateOne(query, update);
    }
}
