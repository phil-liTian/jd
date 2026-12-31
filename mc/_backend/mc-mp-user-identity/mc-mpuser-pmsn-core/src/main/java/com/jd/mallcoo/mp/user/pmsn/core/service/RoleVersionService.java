package com.jd.mallcoo.mp.user.pmsn.core.service;

import com.jd.mallcoo.mall.service.MallGroupService;
import com.jd.mallcoo.mall.service.MallService;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.PermissionSiteDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.PermissionSnapshotDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.RoleSnapshotDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.RoleVersionDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.RoleVersionDetailDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.SiteSnapshotDTO;
import com.jd.mallcoo.mp.user.enums.RoleTypeEnum;
import com.jd.mallcoo.mp.user.enums.RoleVersionActionEnum;
import com.jd.mallcoo.mp.user.pmsn.core.dao.PermissionDao;
import com.jd.mallcoo.mp.user.pmsn.core.dao.RoleDao;
import com.jd.mallcoo.mp.user.pmsn.core.dao.RoleVersionDao;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionSimple;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionStructure;
import com.jd.mallcoo.mp.user.pmsn.core.domain.SiteSimple;
import com.jd.mallcoo.mp.user.pmsn.core.util.PermissionTreeUtil;
import com.jd.mallcoo.mp.user.pojo.Permission;
import com.jd.mallcoo.mp.user.pojo.Role;
import com.jd.mallcoo.mp.user.pojo.RoleVersion;
import com.jd.mallcoo.mp.user.pojo.RoleVersionPermissionSnapshot;
import com.jd.mallcoo.mp.user.pojo.RoleVersionSiteSnapshot;
import com.jd.mallcoo.mp.user.pojo.RoleVersionSnapshot;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.dao.DuplicateKeyException;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.Objects;
import java.util.Set;
import java.util.stream.Collectors;

/**
 * 角色版本服务：负责版本记录的写入、变更记录查询、版本详情与版本还原
 *
 * @Date: 2026/10/08
 */
@Slf4j
@Service
public class RoleVersionService {

    @Autowired
    private RoleVersionDao roleVersionDao;
    @Autowired
    private RoleDao roleDao;
    @Autowired
    private PermissionDao permissionDao;
    @Autowired
    private SiteService siteService;
    @Autowired
    private MallService mallService;
    @Autowired
    private MallGroupService mallGroupService;

    //region 写路径

    /**
     * 记录“创建了角色”
     *
     * @param role     新增后的角色
     * @param operator 操作人
     */
    public void recordCreate(Role role, CMSUserDTO operator) {
        try {
            RoleVersion roleVersion = newRoleVersion(role, RoleVersionActionEnum.CREATE, null, false, operator);
            roleVersionDao.insert(roleVersion);
        } catch (Exception e) {
            // 版本记录失败不影响角色主流程，下次编辑时会补基线
            log.error("记录角色创建版本失败, roleId={}", role.getId(), e);
        }
    }

    /**
     * 记录“编辑了角色”
     *
     * @param role     编辑后的角色（含最新版本号）
     * @param operator 操作人
     */
    public void recordEdit(Role role, CMSUserDTO operator) {
        try {
            RoleVersion roleVersion = newRoleVersion(role, RoleVersionActionEnum.EDIT, null, false, operator);
            roleVersionDao.insert(roleVersion);
        } catch (Exception e) {
            log.error("记录角色编辑版本失败, roleId={}, version={}", role.getId(), role.getVersion(), e);
        }
    }

    /**
     * 记录“还原了角色”
     *
     * @param role          还原后的角色（含最新版本号）
     * @param sourceVersion 还原来源版本号
     * @param operator      操作人
     */
    public void recordRestore(Role role, int sourceVersion, CMSUserDTO operator) {
        try {
            RoleVersion roleVersion = newRoleVersion(role, RoleVersionActionEnum.RESTORE, sourceVersion, false, operator);
            roleVersionDao.insert(roleVersion);
        } catch (Exception e) {
            log.error("记录角色还原版本失败, roleId={}, version={}, sourceVersion={}",
                    role.getId(), role.getVersion(), sourceVersion, e);
        }
    }

    /**
     * 存量角色没有任何版本记录时，在第一次编辑前补一条基线版本
     * <p>
     * 基线版本号等于角色当前的 Version（存量角色为 0），记录的是编辑前的状态。
     *
     * @param role 编辑前的角色
     */
    public void ensureBaseline(Role role) {
        if (roleVersionDao.exists(role.getId(), role.getVersion())) {
            return;
        }

        boolean neverEdited = neverEdited(role);
        LocalDateTime operateTime = neverEdited ? role.getCreateTime() : role.getUpdateTime();
        long operatorId = neverEdited ? role.getCreatorId() : role.getUpdatorId();
        String operatorName = neverEdited ? role.getCreator() : role.getUpdator();

        try {
            RoleVersion baseline = new RoleVersion();
            baseline.setRoleId(role.getId());
            baseline.setVersion(role.getVersion());
            baseline.setAction(neverEdited ? RoleVersionActionEnum.CREATE.getCode() : RoleVersionActionEnum.EDIT.getCode());
            baseline.setBaseline(true);
            baseline.setOperatorId(operatorId);
            baseline.setOperatorName(operatorName);
            baseline.setOperateTime(operateTime == null ? LocalDateTime.now() : operateTime);
            baseline.setSnapshot(buildSnapshot(role, role.getPermissionIdList()));
            roleVersionDao.insert(baseline);
        } catch (DuplicateKeyException e) {
            // 并发首次编辑时唯一索引兜底，说明基线已由另一个请求写入
            log.warn("角色基线版本已存在, roleId={}, version={}", role.getId(), role.getVersion());
        } catch (Exception e) {
            log.error("补录角色基线版本失败, roleId={}, version={}", role.getId(), role.getVersion(), e);
        }
    }

    /**
     * 删除角色的全部版本记录
     *
     * @param roleId 角色id
     */
    public void deleteByRoleId(long roleId) {
        try {
            roleVersionDao.deleteByRoleId(roleId);
        } catch (Exception e) {
            log.error("删除角色版本记录失败, roleId={}", roleId, e);
        }
    }

    private RoleVersion newRoleVersion(Role role, RoleVersionActionEnum action, Integer sourceVersion,
                                       boolean baseline, CMSUserDTO operator) {
        RoleVersion roleVersion = new RoleVersion();
        roleVersion.setRoleId(role.getId());
        roleVersion.setVersion(role.getVersion());
        roleVersion.setAction(action.getCode());
        roleVersion.setSourceVersion(sourceVersion);
        roleVersion.setBaseline(baseline);
        roleVersion.setOperatorId(operator == null ? 0 : operator.getId());
        roleVersion.setOperatorName(operator == null ? null : operator.getName());
        roleVersion.setOperatorRealName(operator == null ? null : operator.getRealName());
        roleVersion.setOperateTime(LocalDateTime.now());
        roleVersion.setSnapshot(buildSnapshot(role, role.getPermissionIdList()));

        return roleVersion;
    }

    //endregion

    //region 读路径

    /**
     * 分页查询角色的变更记录，按版本号倒序
     *
     * @param roleId    角色id
     * @param keyword   操作人账号/真实姓名关键字
     * @param pageIndex 页索引，从1开始
     * @param pageSize  页大小
     * @return
     */
    public Pager<RoleVersionDTO> list(long roleId, String keyword, int pageIndex, int pageSize) {
        Role role = roleDao.getRole(roleId);
        if (role == null) {
            throw new BizException(ExceptionEnum.ROLE_NOT_EXIST);
        }

        long allCount = roleVersionDao.count(roleId);
        if (allCount == 0) {
            // 存量角色还没有任何版本记录，返回一条不落库的虚拟版本
            RoleVersionDTO virtualVersion = buildVirtualVersion(role);
            boolean matched = matchKeyword(virtualVersion, keyword);
            List<RoleVersionDTO> data = new ArrayList<>();
            if (matched && pageIndex <= 1) {
                data.add(virtualVersion);
            }
            return new Pager<>(pageIndex, pageSize, matched ? 1 : 0, data);
        }

        long totalCount = roleVersionDao.count(roleId, keyword);
        if (totalCount == 0) {
            return new Pager<>(pageIndex, pageSize, 0, new ArrayList<>());
        }

        List<RoleVersion> roleVersions = roleVersionDao.page(roleId, keyword, pageIndex, pageSize);
        List<RoleVersionDTO> data = roleVersions.stream()
                .map(it -> toDto(it, role))
                .collect(Collectors.toList());

        return new Pager<>(pageIndex, pageSize, totalCount, data);
    }

    /**
     * 查询指定版本的详情
     *
     * @param roleId  角色id
     * @param version 版本号
     * @return
     */
    public RoleVersionDetailDTO detail(long roleId, int version) {
        Role role = roleDao.getRole(roleId);
        if (role == null) {
            throw new BizException(ExceptionEnum.ROLE_NOT_EXIST);
        }

        RoleVersion roleVersion = roleVersionDao.get(roleId, version);
        if (roleVersion != null && roleVersion.getSnapshot() != null) {
            return buildDetail(roleVersion.getSnapshot(), toDto(roleVersion, role));
        }

        if (version == 0 && role.getVersion() == 0) {
            // 存量角色没有落库的版本记录，用当前角色实时构建 v0
            RoleVersionSnapshot snapshot = buildSnapshot(role, role.getPermissionIdList());
            return buildDetail(snapshot, buildVirtualVersion(role));
        }

        throw new BizException(ExceptionEnum.ROLE_VERSION_NOT_EXIST);
    }

    //endregion

    //region 还原

    /**
     * 还原角色到指定版本
     * <p>
     * 只还原后端存储的快照内容，权限点与当前权限表取交集，已被删除的权限点不会还原。
     *
     * @param roleId          角色id
     * @param targetVersion   目标版本号
     * @param expectedVersion 期望的当前版本号，用于乐观锁校验，为空时以服务端当前版本为准
     * @param operator        操作人
     * @throws BizException
     */
    public void restore(long roleId, int targetVersion, Integer expectedVersion, CMSUserDTO operator) throws BizException {
        Role role = roleDao.getRole(roleId);
        if (role == null) {
            throw new BizException(ExceptionEnum.ROLE_NOT_EXIST);
        }

        int currentVersion = role.getVersion();
        if (expectedVersion != null && expectedVersion != currentVersion) {
            throw new BizException(ExceptionEnum.ROLE_VERSION_CONFLICT);
        }
        if (targetVersion == currentVersion) {
            throw new BizException(ExceptionEnum.ROLE_VERSION_IS_CURRENT);
        }

        RoleVersion target = roleVersionDao.get(roleId, targetVersion);
        if (target == null || target.getSnapshot() == null) {
            throw new BizException(ExceptionEnum.ROLE_VERSION_NOT_EXIST);
        }

        RoleVersionSnapshot snapshot = target.getSnapshot();
        List<Long> permissionIds = filterExistingPermissionIds(snapshot.getPermissionIds());
        List<Integer> siteIds = snapshot.getSiteIds() == null ? new ArrayList<>() : new ArrayList<>(snapshot.getSiteIds());

        Role updated = roleDao.restoreRole(roleId, currentVersion, role.getRoleType(), snapshot.getDesc(),
                siteIds, permissionIds, snapshot.getGroupId(), snapshot.getMallId(),
                operator == null ? 0L : operator.getId(), operator == null ? null : operator.getName());

        recordRestore(updated, targetVersion, operator);
    }

    /**
     * 权限点与当前权限表取交集，已被删除的权限点不还原
     *
     * @param permissionIds 快照中的权限点id集合
     * @return
     */
    private List<Long> filterExistingPermissionIds(List<Long> permissionIds) {
        if (permissionIds == null || permissionIds.isEmpty()) {
            return new ArrayList<>();
        }

        List<Permission> permissions = permissionDao.getPermissionList(permissionIds);
        Set<Long> existingIds = permissions.stream().map(Permission::getId).collect(Collectors.toSet());

        return permissionIds.stream().filter(existingIds::contains).collect(Collectors.toList());
    }

    //endregion

    //region 快照与转换

    /**
     * 构建角色快照
     *
     * @param role          角色
     * @param permissionIds 权限点id集合
     * @return
     */
    private RoleVersionSnapshot buildSnapshot(Role role, List<Long> permissionIds) {
        RoleVersionSnapshot snapshot = new RoleVersionSnapshot();
        snapshot.setRoleType(role.getRoleType());
        snapshot.setName(role.getName());
        snapshot.setDesc(role.getDesc());
        snapshot.setGroupId(role.getGroupId());
        snapshot.setGroupName(resolveGroupName(role));
        snapshot.setMallId(role.getMallId());
        snapshot.setMallName(resolveMallName(role));

        List<Integer> siteIds = role.getSiteIds() == null ? new ArrayList<>() : new ArrayList<>(role.getSiteIds());
        snapshot.setSiteIds(siteIds);
        snapshot.setSites(buildSiteSnapshots(siteIds));

        List<Long> ids = permissionIds == null ? new ArrayList<>() : new ArrayList<>(permissionIds);
        snapshot.setPermissionIds(ids);
        snapshot.setPermissions(buildPermissionSnapshots(ids));

        return snapshot;
    }

    private List<RoleVersionSiteSnapshot> buildSiteSnapshots(List<Integer> siteIds) {
        List<RoleVersionSiteSnapshot> result = new ArrayList<>();
        if (siteIds.isEmpty()) {
            return result;
        }

        Map<Long, SiteSimple> siteMap = siteService.listSimpleSites(siteIds).stream()
                .collect(Collectors.toMap(SiteSimple::getId, it -> it, (a, b) -> a));
        for (Integer siteId : siteIds) {
            SiteSimple site = siteId == null ? null : siteMap.get(siteId.longValue());
            RoleVersionSiteSnapshot siteSnapshot = new RoleVersionSiteSnapshot();
            siteSnapshot.setId(siteId == null ? 0 : siteId);
            siteSnapshot.setName(site == null ? null : site.getName());
            result.add(siteSnapshot);
        }

        return result;
    }

    private List<RoleVersionPermissionSnapshot> buildPermissionSnapshots(List<Long> permissionIds) {
        List<RoleVersionPermissionSnapshot> result = new ArrayList<>();
        if (permissionIds.isEmpty()) {
            return result;
        }

        Map<Long, Permission> permissionMap = permissionDao.getPermissionList(permissionIds).stream()
                .collect(Collectors.toMap(Permission::getId, it -> it, (a, b) -> a));
        for (Long permissionId : permissionIds) {
            Permission permission = permissionMap.get(permissionId);
            if (permission == null) {
                continue;
            }

            RoleVersionPermissionSnapshot permissionSnapshot = new RoleVersionPermissionSnapshot();
            permissionSnapshot.setId(permission.getId());
            permissionSnapshot.setSiteId(permission.getSiteId());
            permissionSnapshot.setParentId(permission.getParentId());
            permissionSnapshot.setName(permission.getName());
            permissionSnapshot.setDesc(permission.getDesc());
            result.add(permissionSnapshot);
        }

        return result;
    }

    private String resolveGroupName(Role role) {
        if (role.getRoleType() != RoleTypeEnum.MALL_GROUP.getCode() || role.getGroupId() == null || role.getGroupId() <= 0) {
            return role.getGroupName();
        }

        var group = mallGroupService.getMallGroup(role.getGroupId());
        return group == null || group.getName() == null ? role.getGroupName() : group.getName();
    }

    private String resolveMallName(Role role) {
        if (role.getRoleType() != RoleTypeEnum.MALL.getCode() || role.getMallId() == null || role.getMallId() <= 0) {
            return role.getMallName();
        }

        var mall = mallService.getMallInfo(role.getMallId());
        return mall == null || mall.getName() == null ? role.getMallName() : mall.getName();
    }

    private RoleVersionDTO toDto(RoleVersion roleVersion, Role role) {
        RoleVersionDTO dto = new RoleVersionDTO();
        dto.setId(roleVersion.getId());
        dto.setRoleId(roleVersion.getRoleId());
        dto.setVersion(roleVersion.getVersion());
        dto.setCurrent(roleVersion.getVersion() == role.getVersion());
        dto.setBaseline(roleVersion.isBaseline());
        dto.setAction(roleVersion.getAction());
        dto.setActionText(RoleVersionActionEnum.getDesc(roleVersion.getAction()));
        dto.setSourceVersion(roleVersion.getSourceVersion());
        dto.setOperatorId(roleVersion.getOperatorId());
        dto.setOperatorName(roleVersion.getOperatorName());
        dto.setOperatorRealName(roleVersion.getOperatorRealName());
        dto.setOperateTime(roleVersion.getOperateTime());

        return dto;
    }

    /**
     * 存量角色没有任何版本记录时，用当前角色实时构建一个虚拟版本
     *
     * @param role 角色
     * @return
     */
    private RoleVersionDTO buildVirtualVersion(Role role) {
        boolean neverEdited = neverEdited(role);

        RoleVersionDTO dto = new RoleVersionDTO();
        dto.setRoleId(role.getId());
        dto.setVersion(0);
        dto.setVirtual(true);
        dto.setBaseline(true);
        dto.setCurrent(role.getVersion() == 0);
        dto.setAction(neverEdited ? RoleVersionActionEnum.CREATE.getCode() : RoleVersionActionEnum.EDIT.getCode());
        dto.setActionText(RoleVersionActionEnum.getDesc(dto.getAction()));
        dto.setOperatorId(neverEdited ? role.getCreatorId() : role.getUpdatorId());
        dto.setOperatorName(neverEdited ? role.getCreator() : role.getUpdator());
        dto.setOperateTime(neverEdited ? role.getCreateTime() : role.getUpdateTime());

        return dto;
    }

    private RoleVersionDetailDTO buildDetail(RoleVersionSnapshot snapshot, RoleVersionDTO meta) {
        RoleVersionDetailDTO dto = new RoleVersionDetailDTO();
        dto.setMeta(meta);

        RoleSnapshotDTO roleSnapshot = new RoleSnapshotDTO();
        roleSnapshot.setName(snapshot.getName());
        roleSnapshot.setDesc(snapshot.getDesc());
        roleSnapshot.setRoleType(snapshot.getRoleType());
        roleSnapshot.setGroupId(snapshot.getGroupId());
        roleSnapshot.setGroupName(snapshot.getGroupName());
        roleSnapshot.setMallId(snapshot.getMallId());
        roleSnapshot.setMallName(snapshot.getMallName());
        roleSnapshot.setSiteIds(snapshot.getSiteIds());
        dto.setRole(roleSnapshot);

        dto.setSites(toSiteSnapshotDTOs(snapshot));
        dto.setPermissions(toPermissionSnapshotDTOs(snapshot.getPermissions()));
        dto.setPermissionTree(buildPermissionTree(snapshot));

        return dto;
    }

    private List<SiteSnapshotDTO> toSiteSnapshotDTOs(RoleVersionSnapshot snapshot) {
        List<SiteSnapshotDTO> result = new ArrayList<>();

        // 兼容早期没有站点快照的数据，用站点id实时查询站点名称
        if (snapshot.getSites() == null || snapshot.getSites().isEmpty()) {
            List<Integer> siteIds = snapshot.getSiteIds() == null ? new ArrayList<>() : snapshot.getSiteIds();
            for (SiteSimple site : siteService.listSimpleSites(siteIds)) {
                SiteSnapshotDTO dto = new SiteSnapshotDTO();
                dto.setId(site.getId());
                dto.setName(site.getName());
                result.add(dto);
            }
            return result;
        }

        for (RoleVersionSiteSnapshot site : snapshot.getSites()) {
            SiteSnapshotDTO dto = new SiteSnapshotDTO();
            dto.setId(site.getId());
            dto.setName(site.getName());
            result.add(dto);
        }

        return result;
    }

    private List<PermissionSnapshotDTO> toPermissionSnapshotDTOs(List<RoleVersionPermissionSnapshot> permissions) {
        List<PermissionSnapshotDTO> result = new ArrayList<>();
        if (permissions == null) {
            return result;
        }

        for (RoleVersionPermissionSnapshot permission : permissions) {
            PermissionSnapshotDTO dto = new PermissionSnapshotDTO();
            dto.setId(permission.getId());
            dto.setSiteId(permission.getSiteId());
            dto.setParentId(permission.getParentId());
            dto.setName(permission.getName());
            dto.setDesc(permission.getDesc());
            result.add(dto);
        }

        return result;
    }

    /**
     * 构建权限树：以当前权限表为准，快照中的权限点用于覆盖名称并补齐已删除的节点
     *
     * @param snapshot 角色快照
     * @return
     */
    private List<PermissionSiteDTO> buildPermissionTree(RoleVersionSnapshot snapshot) {
        List<Integer> siteIds = snapshot.getSiteIds() == null ? new ArrayList<>() : snapshot.getSiteIds();

        Map<Long, PermissionSimple> permissions = new LinkedHashMap<>();
        if (!siteIds.isEmpty()) {
            for (PermissionSimple permission : permissionDao.listSimplePermissions(siteIds)) {
                permissions.put(permission.getId(), permission);
            }
        }
        if (snapshot.getPermissions() != null) {
            for (RoleVersionPermissionSnapshot permission : snapshot.getPermissions()) {
                permissions.putIfAbsent(permission.getId(), toPermissionSimple(permission));
            }
        }

        List<PermissionStructure> structures = PermissionTreeUtil.build(new ArrayList<>(permissions.values()));
        return PermissionTreeUtil.groupBySite(structures, siteIds);
    }

    private PermissionSimple toPermissionSimple(RoleVersionPermissionSnapshot snapshot) {
        PermissionSimple permission = new PermissionSimple();
        permission.setId(snapshot.getId());
        permission.setSiteId(snapshot.getSiteId());
        permission.setParentId(snapshot.getParentId());
        permission.setName(snapshot.getName());
        permission.setDesc(snapshot.getDesc());

        return permission;
    }

    private boolean matchKeyword(RoleVersionDTO dto, String keyword) {
        if (keyword == null || keyword.trim().isEmpty()) {
            return true;
        }

        return containsIgnoreCase(dto.getOperatorName(), keyword) || containsIgnoreCase(dto.getOperatorRealName(), keyword);
    }

    private boolean containsIgnoreCase(String source, String keyword) {
        return source != null && source.toLowerCase().contains(keyword.trim().toLowerCase());
    }

    /**
     * 角色是否从未被编辑过
     */
    private boolean neverEdited(Role role) {
        if (role.getUpdatorId() <= 0 || role.getUpdateTime() == null) {
            return true;
        }

        return Objects.equals(role.getCreateTime(), role.getUpdateTime());
    }

    //endregion
}
