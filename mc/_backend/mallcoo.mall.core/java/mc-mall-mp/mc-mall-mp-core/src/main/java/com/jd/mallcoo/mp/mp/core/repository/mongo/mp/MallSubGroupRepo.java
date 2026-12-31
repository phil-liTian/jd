package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.group.MallSubGroup;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 子集团商场 Repository (MP 管理后台)
 * 原 C#: MallSubGroupRepo (位于 Group 文件夹)
 * 继承: MallBase_OPLog_Repository_Mongo<MallSubGroup, long>
 * 数据库: SP_Mall (标准版)
 *
 * 注意：数据库字段名使用 @Field 注解值（PascalCase）
 * GroupID, GroupName, Name, ENName, Address, City, District, Telphone, Logo, Desc,
 * Status, CreateTime, CreatorID, Creator, UpdateTime, UpdatorID, Updator, ProjectConfigID, BusinessPoolID
 *
 * 注意：复杂的业务逻辑（如 InsertUpdateAsync, LogDelete 等）需要在 Service 层实现
 *
 * @author mallcoo
 * @since 1.0.0
 */
@Repository
public class MallSubGroupRepo extends SPMallBaseRepository<MallSubGroup, Long> {

    /**
     * 数据库字段常量
     */
    private static final String ID = "_id";
    private static final String GROUP_ID = "GroupID";
    private static final String PROJECT_CONFIG_ID = "ProjectConfigID";
    private static final String STATUS = "Status";

    /**
     * 根据集团ID获取子集团列表
     *
     * @param groupId     集团ID
     * @param subgroupIds 子集团ID列表（可选，为空时查询所有正常状态的子集团）
     * @return 子集团列表
     */
    public List<MallSubGroup> findListByGroupId(Long groupId, List<Long> subgroupIds) {
        Query query = new Query();
        if (groupId != null) {
            query.addCriteria(Criteria.where(GROUP_ID).is(groupId));
        }
        query.addCriteria(Criteria.where(STATUS).is(Status.Normal.getCode()));

        if (subgroupIds != null && !subgroupIds.isEmpty()) {
            query.addCriteria(Criteria.where(ID).in(subgroupIds));
        }

        return getList(query);
    }

    /**
     * 根据项目配置ID获取子集团
     *
     * @param projectConfigId 项目配置ID
     * @return 子集团信息，如果不存在则返回null
     */
    public MallSubGroup getByProjectConfigId(Long projectConfigId) {
        Query query = new Query();
        query.addCriteria(Criteria.where(PROJECT_CONFIG_ID).is(projectConfigId));
        query.addCriteria(Criteria.where(STATUS).ne(Status.Deleted.getCode()));
        return get(query);
    }

    /**
     * 统计指定集团下的子集团数量
     *
     * @param groupId 集团ID
     * @return 子集团数量
     */
    public long countByGroupId(Long groupId) {
        Query query = new Query();
        query.addCriteria(Criteria.where(GROUP_ID).is(groupId));
        query.addCriteria(Criteria.where(STATUS).ne(Status.Deleted.getCode()));
        return count(query);
    }
}
