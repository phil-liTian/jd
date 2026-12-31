package com.jd.mallcoo.mall.dao;

import com.jd.mallcoo.mall.pojo.Organization;
import com.jd.mallcoo.mall.pojo.ProjectGroup;
import com.jd.mallcoo.mp.user.common.Pager;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;

import java.util.List;
import java.util.regex.Pattern;

@Component
public class OrganizationDao {

    @Autowired
    @Qualifier("mallMongoTemplate")
    private MongoTemplate mongoTemplate;

    private final String ID = "_id";

    private final String GROUP_ID = "GroupID";

    private final String NAME = "Name";

    private final String CODE = "Code";

    private final String IS_DEL = "IsDel";

    private final String TYPE = "Type";

    private final String PARENT_ID = "ParentID";

    private final String DESC = "Desc";

    private final String STATUS = "Status";

    private final String SORT_NUM = "SortNum";

    private final String UPDATOR = "Updator";

    private final String UPDATOR_ID = "UpdatorID";

    private final String UPDATE_TIME = "UpdateTime";

    private final String CREATOR = "Creator";

    private final String CREATOR_ID = "CreatorID";

    private final String CREATE_TIME = "CreateTime";

    /**
     * 获取单个集团的组织架构列表
     */
    public List<Organization> getListByGroup(Long groupId) {
        Criteria criteria = Criteria.where(GROUP_ID).is(groupId).and(IS_DEL).is(0);
        Query query = new Query(criteria);
        return mongoTemplate.find(query, Organization.class);
    }

    /**
     * 获取集团下待分配的列表
     */
    public List<Organization> getUnassignedList(Long groupId) {
        Criteria criteria = Criteria.where(GROUP_ID).is(groupId).and(TYPE).is(3).and(IS_DEL).is(0);
        criteria = criteria.andOperator(new Criteria().orOperator(Criteria.where(PARENT_ID).is(null),
                Criteria.where(PARENT_ID).is("")));
        Query query = new Query(criteria);
        return mongoTemplate.find(query, Organization.class);
    }

    /**
     * 获取所有集团级组织架构（集团级）
     */
    public List<Organization> getGroupOrgList() {
        Criteria criteria = Criteria.where(IS_DEL).is(0).and(TYPE).is(1);
        Query query = new Query(criteria);
        return mongoTemplate.find(query, Organization.class);
    }

    /**
     * 获取集团级级组织架构
     *
     * @param groupIdList 集团ID列表（100个以上直接返回全部）
     * @return List<Organization>
     */
    public List<Organization> getGroupOrgList(List<Long> groupIdList) {
        Criteria criteria = Criteria.where(TYPE).is(1);
        if (groupIdList != null && groupIdList.size() <= 100) {
            criteria.and(GROUP_ID).in(groupIdList);
        }
        Query query = new Query(criteria);
        return mongoTemplate.find(query, Organization.class);
    }

    /**
     * 获取商场级组织架构
     *
     * @param mallIdList 商场ID列表（100个以上直接返回全部）
     * @return List<Organization>
     */
    public List<Organization> getMallOrgList(List<Long> mallIdList) {
        Criteria criteria = Criteria.where(TYPE).is(3);
        if (mallIdList != null && mallIdList.size() <= 100) {
            criteria.and(CODE).in(mallIdList);
        }
        Query query = new Query(criteria);
        return mongoTemplate.find(query, Organization.class);
    }


    /**
     * 通过Code获取
     */
    public Organization getByCode(Long code, Integer type) {
        Criteria criteria = Criteria.where(CODE).is(code);
        if (type != null && type > 0) {
            criteria = criteria.and(TYPE).is(type);
        }
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, Organization.class);
    }

    /**
     * 通过主键获取
     */
    public Organization getById(Long id) {
        Criteria criteria = Criteria.where(ID).is(id).and(IS_DEL).is(0);
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, Organization.class);
    }

    /**
     * 校验重名
     */
    public Boolean checkName(Long orgId, String name, Long groupId) {
        Criteria criteria = Criteria.where(NAME).is(name).and(GROUP_ID).is(groupId).and(TYPE).is(2);
        if (orgId != null && orgId > 0) {
            criteria.and(ID).ne(orgId);
        }
        return mongoTemplate.exists(new Query(criteria), Organization.class);
    }

    /**
     * 关键字搜索
     */
    public List<Organization> searchByKeyword(String keyword) {
        Pattern pattern = Pattern.compile("^.*" + keyword + ".*$", Pattern.CASE_INSENSITIVE);
        Criteria criteria = Criteria.where(NAME).regex(pattern).and(IS_DEL).is(0);
        Query query = new Query(criteria);
        return mongoTemplate.find(query, Organization.class);
    }

    /**
     * 删除项目
     */
    public Boolean deleteById(Long id) {
        Criteria criteria = Criteria.where(ID).is(id);
        Query query = new Query(criteria);
        Organization organization = mongoTemplate.findOne(query, Organization.class);
        if (organization == null) {
            return false;
        }
        // 删除子集
        deleteChild(id);

        if (organization.getType().equals(2)) {
            return mongoTemplate.remove(query, Organization.class).getDeletedCount() > 0;
        }
        if (organization.getType().equals(3)) {
            Update update = new Update();
            update.set(PARENT_ID, null);
            return mongoTemplate.updateFirst(query, update, Organization.class).getModifiedCount() > 0;
        }
        return false;
    }

    private void deleteChild(Long parentId) {
        try {
            Criteria criteria = Criteria.where(PARENT_ID).is(parentId);
            Query query = new Query(criteria);
            List<Organization> childList = mongoTemplate.find(query, Organization.class);
            if (childList.size() > 0) {
                for (int i = 0; i < childList.size(); i++) {
                    deleteChild(childList.get(i).getId());
                    Update update = new Update();
                    update.set(PARENT_ID, null);
                    if (childList.get(i).getType().equals(2)) {
                        update.set(IS_DEL, 1);
                        mongoTemplate.remove(new Query(Criteria.where(ID).is(childList.get(i).getId())), Organization.class);
                    } else {
                        mongoTemplate.updateFirst(new Query(Criteria.where(ID).is(childList.get(i).getId())), update, Organization.class);
                    }
                }
            }
        } catch (Exception ex) {
            throw ex;
        }
    }

    public Boolean deleteAllGroups(List<Long> groupIds) {
        Criteria criteria = Criteria.where(IS_DEL).is(0).and(TYPE).is(1).and(CODE).nin(groupIds);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set(IS_DEL, 1);
        return mongoTemplate.updateMulti(query, update, Organization.class).getModifiedCount() > 0;
    }

    public Boolean deleteProjects(Long groupId, List<Long> projectIds) {
        Criteria criteria = Criteria.where(IS_DEL).is(0).and(TYPE).is(3).and(GROUP_ID).is(groupId).and(CODE).nin(projectIds);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set(IS_DEL, 1);
        return mongoTemplate.updateMulti(query, update, Organization.class).getModifiedCount() > 0;
    }

    public Boolean recoveryOrgs(List<Long> codes, Integer type) {
        Criteria criteria = Criteria.where(IS_DEL).is(1).and(TYPE).is(type).and(CODE).in(codes);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set(IS_DEL, 0);
        return mongoTemplate.updateMulti(query, update, Organization.class).getModifiedCount() > 0;
    }

    public Boolean insert(Organization organization) {
        return mongoTemplate.insert(organization).getId() > 0;
    }

    public Long insertProjectGroup(ProjectGroup projectGroup) {
        return mongoTemplate.insert(projectGroup).getId();
    }

    public Boolean update(Organization organization) {
        Criteria criteria = Criteria.where(ID).is(organization.getId());
        Query query = new Query(criteria);
        Update update = new Update();
        update.set(NAME, organization.getName());
        update.set(GROUP_ID, organization.getGroupId());
        update.set(DESC, organization.getDesc());
        update.set(SORT_NUM, organization.getSortNum());
        update.set(UPDATOR, organization.getUpdator());
        update.set(UPDATOR_ID, organization.getUpdatorId());
        update.set(UPDATE_TIME, organization.getUpdateTime());
        if (organization.getCreator() != null) {
            update.set(CREATOR, organization.getCreator());
        }
        if (organization.getCreatorId() > 0) {
            update.set(CREATOR_ID, organization.getCreatorId());
        }
        if (organization.getCreateTime() != null) {
            update.set(CREATE_TIME, organization.getCreateTime());
        }
        if (organization.getParentId() != null) {
            if (organization.getParentId().equals(organization.getGroupId())) {
                update.set(PARENT_ID, null);
            } else {
                update.set(PARENT_ID, organization.getParentId());
            }

        }
        if (organization.getIsDel() == 1) {
            update.set(IS_DEL, 0);
        }
        return mongoTemplate.updateFirst(query, update, Organization.class).getModifiedCount() > 0;
    }

    public Pager<Organization> query(Long parentId, Integer pageIndex, Integer pageSize, String projectName, Integer projectType) {
        Criteria criteria = Criteria.where(IS_DEL).is(0).and(PARENT_ID).is(parentId);
        if (parentId < 0) {
            //parentid传负值代表查询集团下待分配的项目
            var groupOrg = getById(Math.abs(parentId));
            criteria = Criteria.where(IS_DEL).is(0).and(GROUP_ID).is(groupOrg.getCode()).and(PARENT_ID).in(0, null);
            projectType = 3;
        }
        if (!StringUtils.isEmpty(projectName)) {
            Pattern pattern = Pattern.compile("^.*" + projectName + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and(NAME).regex(pattern);
        }
        if (parentId < 0) {
            projectType = 3;
        }
        if (projectType != null && projectType > 0) {
            criteria = criteria.and(TYPE).is(projectType);
        }
        Sort sort = Sort.by(Sort.Direction.DESC, SORT_NUM);
        return getPage(pageIndex, pageSize, criteria, sort, Organization.class);
    }

    private <T> Pager<T> getPage(int pageIndex, int pageSize, Criteria criteria, Sort sort, Class<T> entityClass) {
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, entityClass);

        List<T> data = null;
        if (totalCount > 0) {
            query.with(sort);
            query.skip((pageIndex - 1) * pageSize);
            query.limit(pageSize);

            data = mongoTemplate.find(query, entityClass);
        }

        return new Pager<>(pageIndex, pageSize, totalCount, data);
    }

    public List<Organization> getByIds(List<Long> orgIds) {
        Criteria criteria = Criteria.where("_id").in(orgIds).and(IS_DEL).is(0);
        return mongoTemplate.find(new Query(criteria), Organization.class);
    }

    /**
     * 根据Code查询
     */
    public Organization getByCode(Long code, int type) {
        Criteria criteria = Criteria.where(CODE).is(code).and(TYPE).is(type).and(IS_DEL).is(0);
        return mongoTemplate.findOne(new Query(criteria), Organization.class);
    }

    /**
     * 根据Code查询
     */
    public List<Organization> getByCodes(List<Long> codes, int type) {
        Criteria criteria = Criteria.where(CODE).in(codes).and(TYPE).is(type).and(IS_DEL).is(0);
        return mongoTemplate.find(new Query(criteria), Organization.class);
    }

    public List<Organization> getOrganizationByGroupIds(List<Long> groupIds) {
        Criteria criteria = Criteria.where(GROUP_ID).in(groupIds).and(IS_DEL).is(0);
        return mongoTemplate.find(new Query(criteria), Organization.class);
    }

    /**
     * 将组织架构库内当前集团下的，但并不是属于当前集团商场的商场级组织架构，清除其GroupID字段
     */
    public void removeGroupIds(Long groupId, List<Long> projectIds) {
        Criteria criteria = Criteria.where(GROUP_ID).is(groupId).and(TYPE).is(3);
        if (projectIds.size() > 0) {
            criteria.and(CODE).nin(projectIds);
        }
        Query query = new Query(criteria);
        Update update = new Update();
        update.set(GROUP_ID, 0);
        mongoTemplate.updateMulti(query, update, Organization.class);
    }

    /**
     * 同步任务专用，批量保存
     */
    public void batchInsert(List<Organization> orgList) {
        mongoTemplate.insertAll(orgList);
    }

    /**
     * 同步任务专用，批量保存
     */
    public void batchUpdate(List<Organization> orgList) {
        for (var org : orgList) {
            mongoTemplate.updateFirst(
                    new Query(Criteria.where(CODE).is(org.getCode()).and(TYPE).is(org.getType())),
                    new Update().set(STATUS, org.getStatus()).set(GROUP_ID, org.getGroupId()).set(NAME, org.getName()).set(IS_DEL, org.getIsDel()),
                    Organization.class);
        }
    }
}
