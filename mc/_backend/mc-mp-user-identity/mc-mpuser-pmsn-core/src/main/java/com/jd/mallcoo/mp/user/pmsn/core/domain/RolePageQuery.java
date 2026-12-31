package com.jd.mallcoo.mp.user.pmsn.core.domain;

import com.jd.mallcoo.mp.user.enums.RoleTypeEnum;
import lombok.NonNull;

import java.util.ArrayList;
import java.util.List;

public class RolePageQuery {
    @NonNull
    private final RoleTypeEnum roleType;
    private final int userType;
    private final Long groupId;
    private final Long mallId;
    private final String keyword;
    private final List<Long> queryableGroupIds;
    private final List<Long> queryableMallIds;
    private final List<Long> queryableRoleIds;
    private final int pageIndex;
    private final int pageSize;

    /**
     * @param roleType          角色类型
     * @param groupId           集团id
     * @param mallId            商场id
     * @param keyword           搜索关键字
     * @param queryableGroupIds 可查询的集团id集合
     * @param queryableMallIds  可查询的商场id集合
     * @param queryableRoleIds  可查询的角色id集合
     * @param pageIndex         页索引
     * @param pageSize          页大小
     */
    public RolePageQuery(RoleTypeEnum roleType,int userType, Long groupId, Long mallId, String keyword, List<Long> queryableGroupIds, List<Long> queryableMallIds, List<Long> queryableRoleIds, int pageIndex, int pageSize) {
        this.roleType = roleType;
        this.userType = userType;
        this.groupId = groupId;
        this.mallId = mallId;
        this.keyword = keyword;
        this.queryableGroupIds = queryableGroupIds == null ? new ArrayList<>() : queryableGroupIds;
        this.queryableMallIds = queryableMallIds == null ? new ArrayList<>() : queryableMallIds;
        this.queryableRoleIds = queryableRoleIds == null ? new ArrayList<>() : queryableRoleIds;
        this.pageIndex = pageIndex;
        this.pageSize = pageSize;
    }

    /**
     * @param roleType         角色类型
     * @param groupId          集团id
     * @param mallId           商场id
     * @param keyword          搜索关键字
     * @param queryableMallIds 可查询的商场id集合
     * @param queryableRoleIds 可查询的角色id集合
     * @param pageIndex        页索引
     * @param pageSize         页大小
     */
    public RolePageQuery(RoleTypeEnum roleType,int userType, Long groupId, Long mallId, String keyword, List<Long> queryableMallIds, List<Long> queryableRoleIds, int pageIndex, int pageSize) {
        this.roleType = roleType;
        this.userType = userType;
        this.groupId = groupId;
        this.mallId = mallId;
        this.keyword = keyword;
        this.queryableGroupIds = new ArrayList<>();
        this.queryableMallIds = queryableMallIds == null ? new ArrayList<>() : queryableMallIds;
        this.queryableRoleIds = queryableRoleIds == null ? new ArrayList<>() : queryableRoleIds;
        this.pageIndex = pageIndex;
        this.pageSize = pageSize;
    }

    public RoleTypeEnum getRoleType() {
        return roleType;
    }

    public int getUserType() {
        return userType;
    }

    public Long getGroupId() {
        return groupId;
    }

    public Long getMallId() {
        return mallId;
    }

    public String getKeyword() {
        return keyword;
    }

    public List<Long> getQueryableGroupIds() {
        return queryableGroupIds;
    }

    public List<Long> getQueryableMallIds() {
        return queryableMallIds;
    }

    public List<Long> getQueryableRoleIds() {
        return queryableRoleIds;
    }

    public int getPageIndex() {
        return pageIndex;
    }

    public int getPageSize() {
        return pageSize;
    }
}
