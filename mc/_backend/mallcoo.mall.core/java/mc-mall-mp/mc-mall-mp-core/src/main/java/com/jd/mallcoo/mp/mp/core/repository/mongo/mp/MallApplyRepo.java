package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.ApplyState;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.app.MallApply;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 商场申请 Repository (MP 管理后台)
 * 原 C#: MallApplyRepo
 * 继承: MallBase_OPLog_Repository_Mongo<MallApply, long>
 * 数据库: SP_Mall (标准版)
 * 
 * 注意：数据库字段名使用 @Field 注解值（PascalCase）
 */
@Repository
public class MallApplyRepo extends SPMallBaseRepository<MallApply, Long> {

    /**
     * 获取列表
     */
    public List<MallApply> getList(ApplyState applyState, String mallName, 
                                   LocalDateTime beginTime, LocalDateTime endTime, 
                                   String mallCity, int pageIndex, int pageSize) {
        Query query = buildQuery(applyState, mallName, beginTime, endTime, mallCity);
        query.with(Sort.by(Sort.Direction.DESC, "ApplyTime"));
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);

        return getList(query);
    }

    /**
     * 获取总数
     */
    public int getCount(ApplyState applyState, String mallName, 
                       LocalDateTime beginTime, LocalDateTime endTime, String mallCity) {
        Query query = buildQuery(applyState, mallName, beginTime, endTime, mallCity);
        List<MallApply> list = getList(query);
        return list != null ? list.size() : 0;
    }

    /**
     * 构建查询条件
     */
    private Query buildQuery(ApplyState applyState, String mallName, 
                            LocalDateTime beginTime, LocalDateTime endTime, String mallCity) {
        Query query = new Query();
        List<Criteria> criteriaList = new ArrayList<>();

        if (applyState != null) {
            criteriaList.add(Criteria.where("ApplyState").is(applyState.getCode()));
        }

        if (beginTime != null) {
            criteriaList.add(Criteria.where("ApplyTime").gte(beginTime));
        }

        if (endTime != null) {
            criteriaList.add(Criteria.where("ApplyTime").lte(endTime));
        }

        if (mallName != null && !mallName.isEmpty()) {
            Pattern pattern = Pattern.compile(Pattern.quote(mallName), Pattern.CASE_INSENSITIVE);
            criteriaList.add(Criteria.where("MallName").regex(pattern));
        }

        if (mallCity != null && !mallCity.isEmpty()) {
            criteriaList.add(Criteria.where("MallCity").is(mallCity));
        }

        if (!criteriaList.isEmpty()) {
            query.addCriteria(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        }

        return query;
    }

    /**
     * 修改项目信息
     */
    public boolean modifyProjectInfo(Long id, MallApply entity) {
        Query query = new Query(Criteria.where("_id").is(id));

        Update update = new Update()
                .set("ProjectType", entity.getProjectType())
                .set("GroupID", entity.getGroupID())
                .set("AddGroupName", entity.getAddGroupName())
                .set("GroupCRMType", entity.getGroupCRMType())
                .set("PrivateCRMGroupID", entity.getPrivateCRMGroupID())
                .set("Desc", entity.getDesc())
                .set("PrivateCRMMallID", entity.getPrivateCRMMallID())
                .set("MainID", entity.getMainID())
                .set("UserBusinessBonusPoolID", entity.getUserBusinessBonusPoolID())
                .set("UserBusinessMemberBonusPoolID", entity.getUserBusinessMemberBonusPoolID())
                .set("MemberBonusOrMemberPoolID", entity.getMemberBonusOrMemberPoolID())
                .set("UserBusinessMemberPoolName", entity.getUserBusinessMemberPoolName())
                .set("UserBusinessBonusPoolName", entity.getUserBusinessBonusPoolName())
                .set("UserBusinessMemberBonusPoolName", entity.getUserBusinessMemberBonusPoolName())
                .set("GroupBonusType", entity.getGroupBonusType())
                .set("BusinessPoolType", entity.getBusinessPoolType())
                .set("UpdateTime", LocalDateTime.now());

        MallApply updated = getMongoTemplate().findAndModify(query, update, MallApply.class);
        return updated != null;
    }
}
