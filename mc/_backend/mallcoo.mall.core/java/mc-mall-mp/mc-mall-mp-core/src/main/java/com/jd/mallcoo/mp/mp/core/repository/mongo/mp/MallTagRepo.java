package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.dto.Tuple;
import com.jd.mallcoo.mp.pojo.entity.MallTag;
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
 * 商场标签 Repository (MP 管理后台)
 * 原 C#: MallTagRepo
 * 继承: MallSPBaseRepository_Mongo<MallTag, long>
 * 数据库: SP_Mall (标准版)
 * 
 * 注意：数据库字段名使用 @Field 注解值（PascalCase）
 * GroupID, MallID, TagName, TagType, BusinessType, Status, CreatorID, Creator, CreateTime, UpdatorID, Updator, UpdateTime
 */
@Repository
public class MallTagRepo extends SPMallBaseRepository<MallTag, Long> {

    /**
     * 获取列表
     */
    public List<MallTag> getList(Long mallId, Long groupId, String keyword, Integer tagType, Integer businessType, 
                                boolean hasCommon, int pageIndex, int pageSize) {
        Query query = buildQuery(mallId, groupId, keyword, tagType, businessType, hasCommon);
        query.with(Sort.by(Sort.Direction.DESC, "TagType")
                .and(Sort.by(Sort.Direction.DESC, "CreateTime")));
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);

        return getList(query);
    }

    /**
     * 获取数量
     */
    public long getCount(Long mallId, Long groupId, String keyword, Integer tagType, Integer businessType, 
                        boolean hasCommon, int pageIndex, int pageSize) {
        Query query = buildQuery(mallId, groupId, keyword, tagType, businessType, hasCommon);
        return count(query);
    }

    /**
     * 构建查询条件
     */
    private Query buildQuery(Long mallId, Long groupId, String keyword, Integer tagType, Integer businessType, boolean hasCommon) {
        Query query = new Query();
        List<Criteria> criteriaList = new ArrayList<>();

        criteriaList.add(Criteria.where("Status").is(Status.Normal.getCode()));

        if (mallId != null) {
            if (hasCommon) {
                criteriaList.add(Criteria.where("MallID").in(mallId, 0L));
            } else {
                criteriaList.add(Criteria.where("MallID").is(mallId));
            }
        }

        if (groupId != null) {
            if (hasCommon) {
                criteriaList.add(Criteria.where("GroupID").in(groupId, 0L));
            } else {
                criteriaList.add(Criteria.where("GroupID").is(groupId));
            }
        }

        if (keyword != null && !keyword.isEmpty()) {
            keyword = keyword.replace("+", "\\+");
            Pattern pattern = Pattern.compile(Pattern.quote(keyword), Pattern.CASE_INSENSITIVE);
            criteriaList.add(Criteria.where("TagName").regex(pattern));
        }

        if (tagType != null) {
            if (hasCommon) {
                criteriaList.add(Criteria.where("TagType").in(1, tagType));
            } else {
                criteriaList.add(Criteria.where("TagType").gte(tagType));
            }
        }

        if (businessType != null) {
            criteriaList.add(Criteria.where("BusinessType").is(businessType));
        }

        if (!criteriaList.isEmpty()) {
            query.addCriteria(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        }

        return query;
    }

    /**
     * 校验标签名是否存在
     */
    public boolean checkNameExist(Long id, String name, Long mallId) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallId));
        query.addCriteria(Criteria.where("TagName").is(name));
        query.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));

        if (id != null) {
            query.addCriteria(Criteria.where("_id").ne(id));
        }

        MallTag tag = get(query);
        return tag != null;
    }

    /**
     * 保存标签
     * @return Tuple: code(1成功,2重复), message
     */
    public ApiResponse save(Long id, String name, Long mallId, Long userID, String userName) {
        boolean exists = checkNameExist(id, name, mallId);
        if (exists) {
            return ApiResponse.fail("标签名重复");
        }

        if (id != null && id > 0) {
            // 更新
            Query query = new Query(Criteria.where("_id").is(id));
            Update update = new Update()
                    .set("TagName", name)
                    .set("UpdateTime", LocalDateTime.now())
                    .set("UpdatorID", userID)
                    .set("Updator", userName);
            getMongoTemplate().findAndModify(query, update, MallTag.class);
        } else {
            // 插入
            MallTag tag = new MallTag();
            tag.setMallID(mallId);
            tag.setTagName(name);
            tag.setStatus(Status.Normal.getCode());
            tag.setTagType(3);
            tag.setBusinessType(1);
            tag.setCreator(userName);
            tag.setCreatorID(userID);
            tag.setCreateTime(LocalDateTime.now());
            tag.setUpdator(userName);
            tag.setUpdatorID(userID);
            tag.setUpdateTime(LocalDateTime.now());
            insert(tag);
        }

        return ApiResponse.success();
    }

    /**
     * 删除标签
     */
    public boolean delete(Long id, Long userID, String userName) {
        if (id == null) {
            return false;
        }

        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("Status", Status.Deleted.getCode())
                .set("UpdateTime", LocalDateTime.now())
                .set("UpdatorID", userID)
                .set("Updator", userName);
        getMongoTemplate().updateFirst(query, update, MallTag.class);

        return true;
    }
}
