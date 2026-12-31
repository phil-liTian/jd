package com.jd.mallcoo.mp.user.pmsn.core.util;

import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.PermissionSiteDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.PermissionStructureDTO;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionSimple;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionStructure;

import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 权限树工具类
 *
 * @Date: 2026/10/08
 */
public final class PermissionTreeUtil {

    private PermissionTreeUtil() {
    }

    /**
     * 将平铺的权限点构建为层级结构，父节点缺失时按根节点处理
     *
     * @param permissions 权限点集合
     * @return
     */
    public static List<PermissionStructure> build(List<PermissionSimple> permissions) {
        List<PermissionStructure> roots = new ArrayList<>();
        if (permissions == null || permissions.isEmpty()) {
            return roots;
        }

        Map<Long, PermissionStructure> maps = new LinkedHashMap<>();
        for (PermissionSimple permission : permissions) {
            maps.put(permission.getId(), new PermissionStructure(permission.getSiteId(), permission.getId(),
                    permission.getParentId(), permission.getName(), permission.getDesc(), new ArrayList<>()));
        }

        for (PermissionSimple permission : permissions) {
            PermissionStructure current = maps.get(permission.getId());
            PermissionStructure parent = permission.getParentId() == null ? null : maps.get(permission.getParentId());
            if (parent != null && parent != current) {
                parent.getChildren().add(current);
            } else {
                roots.add(current);
            }
        }

        return roots;
    }

    /**
     * 按站点分组，站点顺序以 siteIds 为准（siteIds 为空时按权限点中的站点顺序）
     *
     * @param permissions 权限层级结构
     * @param siteIds     站点id集合
     * @return
     */
    public static List<PermissionSiteDTO> groupBySite(List<PermissionStructure> permissions, List<Integer> siteIds) {
        List<PermissionSiteDTO> result = new ArrayList<>();
        if (permissions == null) {
            permissions = new ArrayList<>();
        }

        List<Integer> orderedSiteIds = siteIds;
        if (orderedSiteIds == null || orderedSiteIds.isEmpty()) {
            orderedSiteIds = permissions.stream().map(PermissionStructure::getSiteId).distinct().collect(Collectors.toList());
        }

        for (Integer siteId : orderedSiteIds) {
            List<PermissionStructure> sitePermissions = permissions.stream()
                    .filter(it -> siteId != null && siteId.equals(it.getSiteId()))
                    .collect(Collectors.toList());
            List<PermissionStructureDTO> groups = ModelConverter.toVos(sitePermissions, PermissionStructureDTO.class);

            PermissionSiteDTO dto = new PermissionSiteDTO();
            dto.setSiteId(siteId);
            dto.setGroup(groups);
            result.add(dto);
        }

        return result;
    }
}
