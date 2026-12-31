package com.jd.mallcoo.mp.repository;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineField;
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
public class FieldRepository extends BaseRepository<ModelEngineField, Long> {

    /**
     * 分页查询字段列表（按条件过滤 + offset/limit 分页 + _id 降序）
     */
    public Pager<ModelEngineField> getPageList(Integer code, String name, String dataType, int pageIndex, int pageSize) {
        Query query = buildPageQuery(code, name, dataType);
        long totalCount = super.count(query);
        Pager<ModelEngineField> pager = new Pager<>(pageIndex, pageSize);
        if (totalCount > 0) {
            query.with(Sort.by(Sort.Direction.ASC, "code"));
            query.skip((long) (pageIndex - 1) * pageSize);
            query.limit(pageSize);
            pager.setData(super.getList(query));
            pager.setTotalCount(totalCount);
        }
        return pager;
    }

    private Query buildPageQuery(Integer code, String name, String dataType) {
        Query query = generateNormalQuery();
        if (code != null) {
            query.addCriteria(Criteria.where("code").is(code));
        }
        if (StrUtil.isNotBlank(name)) {
            query.addCriteria(Criteria.where("name").regex(name));
        }
        if (StrUtil.isNotBlank(dataType)) {
            query.addCriteria(Criteria.where("data_type").is(dataType));
        }
        return query;
    }

    /**
     * 按 code 查询字段（唯一性校验用）
     */
    public ModelEngineField getByCode(Integer code) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("code").is(code));
        return super.get(query);
    }

    /**
     * 排除自身的 code 重复检查
     */
    public boolean existsByCode(Integer code, Long excludeId) {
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
    public ModelEngineField getById(Long id) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        return super.get(query);
    }

    /**
     * 更新字段（Service 不构建 Update）
     */
    public void updateField(Long id, Integer code, String name, String dataType, String outField, String mappingField, String description, Boolean saveOnly) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        Update update = AuthRepUtil.buildUpdate();
        update.set("code", code);
        update.set("name", name);
        update.set("data_type", dataType);
        update.set("out_field", outField);
        update.set("mapping_field", mappingField);
        update.set("description", description);
        update.set("save_only", saveOnly);
        super.updateOne(query, update);
    }

    /**
     * 逻辑删除
     */
    public void deleteLogic(Long id) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        Update update = AuthRepUtil.buildUpdate();
        update.set("biz_status", BizStatusEnum.DELETED.getCode());
        super.updateOne(query, update);
    }
}
