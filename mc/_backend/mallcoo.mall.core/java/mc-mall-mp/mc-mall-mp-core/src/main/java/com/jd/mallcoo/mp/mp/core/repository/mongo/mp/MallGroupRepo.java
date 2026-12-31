package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.group.MallGroup;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * 集团商场 Repository (MP 管理后台)
 * 原 C#: MallGroupRepo (位于 Group 文件夹)
 * 继承: MallBase_OPLog_Repository_Mongo<MallGroup, long>
 * 数据库: SP_Mall (标准版)
 *
 * 注意：数据库字段名使用 @Field 注解值（PascalCase）
 * Name, ENName, Address, City, District, Telphone, Logo, Desc, ProjectType, CRMType,
 * PrivateCRMGroupID, GroupBonusType, Status, CreateTime, CreatorID, Creator, UpdateTime, UpdatorID, Updator, ProjectConfigID
 *
 * 注意：复杂的业务逻辑（如 GetMallGroup, InitMallGroup 等）需要在 Service 层实现
 *
 * @author mallcoo
 * @since 1.0.0
 */
@Repository
public class MallGroupRepo extends SPMallBaseRepository<MallGroup, Long> {

    /**
     * 数据库字段常量
     */
    private static final String ID = "_id";
    private static final String PROJECT_CONFIG_ID = "ProjectConfigID";
    private static final String STATUS = "Status";

    /**
     * 根据项目配置ID和状态获取集团
     *
     * @param projectConfigId 项目配置ID
     * @return 集团信息，如果不存在则返回null
     */
    public MallGroup getByProjectConfigId(Long projectConfigId) {
        Query query = new Query();
        query.addCriteria(Criteria.where(PROJECT_CONFIG_ID).is(projectConfigId));
        query.addCriteria(Criteria.where(STATUS).ne(Status.Deleted.getCode()));
        return get(query);
    }

    /**
     * 分页查询集团列表（返回 Pager 对象）
     *
     * @param groupIdList 集团ID列表（可选，为空时查询所有）
     * @param groupId     集团ID（可选，与groupIdList二选一）
     * @param pageIndex   页码，从1开始
     * @param pageSize    每页大小
     * @return 分页结果对象，包含总数和数据列表
     */
    public Pager<MallGroup> pageByGroupIdListOrGroupId(List<Long> groupIdList, Long groupId, int pageIndex, int pageSize) {
        Query query = buildPageQuery(groupIdList, groupId);

        // 统计总数
        long totalCount = count(query);
        if (totalCount == 0) {
            return new Pager<>(pageIndex, pageSize, totalCount, new ArrayList<>());
        }

        // 分页查询
        query.with(Sort.by(Sort.Direction.DESC, ID));
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);
        List<MallGroup> data = getList(query);

        return new Pager<>(pageIndex, pageSize, totalCount, data);
    }

    /**
     * 分页查询集团列表（返回列表）
     *
     * @param groupIdList 集团ID列表（可选，为空时查询所有）
     * @param groupId     集团ID（可选，与groupIdList二选一）
     * @param pageIndex   页码，从1开始
     * @param pageSize    每页大小
     * @return 集团列表
     */
    public List<MallGroup> findListByGroupIdListOrGroupId(List<Long> groupIdList, Long groupId, int pageIndex, int pageSize) {
        Query query = buildPageQuery(groupIdList, groupId);
        query.with(Sort.by(Sort.Direction.DESC, ID));
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);

        return getList(query);
    }

    /**
     * 统计分页查询数量
     *
     * @param groupIdList 集团ID列表（可选，为空时查询所有）
     * @param groupId     集团ID（可选，与groupIdList二选一）
     * @return 符合条件的数据总数
     */
    public long countByGroupIdListOrGroupId(List<Long> groupIdList, Long groupId) {
        Query query = buildPageQuery(groupIdList, groupId);
        return count(query);
    }

    /**
     * 构建分页查询条件
     *
     * @param groupIdList 集团ID列表（可选）
     * @param groupId     集团ID（可选，与groupIdList二选一）
     * @return 查询对象
     */
    private Query buildPageQuery(List<Long> groupIdList, Long groupId) {
        Query query = new Query();
        query.addCriteria(Criteria.where(STATUS).is(Status.Normal.getCode()));

        if (groupId != null) {
            query.addCriteria(Criteria.where(ID).is(groupId));
        } else if (groupIdList != null && !groupIdList.isEmpty()) {
            query.addCriteria(Criteria.where(ID).in(groupIdList));
        }

        return query;
    }

    /**
     * 根据ID列表查询集团列表
     *
     * @param groupIdList 集团ID列表（可选，为空时返回空列表）
     * @return 集团列表
     */
    public List<MallGroup> findListByGroupIds(List<Long> groupIdList) {
        Query query = new Query();
        query.addCriteria(Criteria.where(STATUS).is(Status.Normal.getCode()));

        if (groupIdList != null && !groupIdList.isEmpty()) {
            query.addCriteria(Criteria.where(ID).in(groupIdList));
        }

        return getList(query);
    }
}
