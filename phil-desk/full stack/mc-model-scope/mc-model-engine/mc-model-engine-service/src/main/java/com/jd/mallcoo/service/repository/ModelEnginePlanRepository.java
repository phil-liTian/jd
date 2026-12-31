package com.jd.mallcoo.service.repository;

import com.jd.mallcoo.common.enums.model.PlanStatusEnum;
import com.jd.mallcoo.common.enums.model.PlanTypeEnum;
import com.jd.mallcoo.common.utils.BaseEntityUtil;
import com.jd.mallcoo.pojo.mongo.model.ModelEnginePlan;
import com.jd.mallcoo.service.repository.base.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 方案仓储（识别侧只读）
 *
 * @author mallcoo
 */
@Repository
public class ModelEnginePlanRepository extends BaseRepository<ModelEnginePlan, Long> {

    /** 按 id 查询方案（投影：路由组装实际用到的字段） */
    public ModelEnginePlan getById(Long id) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        query.fields().include("version", "routes", "status");
        return super.get(query);
    }

    /** 查询正式+上线+默认 方案（无订阅兜底用，投影：路由组装实际用到的字段） */
    public ModelEnginePlan getDefaultPlan() {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("type").is(PlanTypeEnum.FORMAL.getCode()));
        query.addCriteria(Criteria.where("status").is(PlanStatusEnum.ONLINE.getCode()));
        query.addCriteria(Criteria.where("is_default").is(true));
        query.fields().include("version", "routes");
        return super.get(query);
    }

    /** 查询所有上线方案 id 列表（启动预热用，仅投影 _id） */
    public List<Long> getOnlinePlanIds() {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("status").is(PlanStatusEnum.ONLINE.getCode()));
        query.fields().include("_id");
        return BaseEntityUtil.toList(super.getList(query), ModelEnginePlan::getId);
    }
}
