package com.jd.mallcoo.mp.user.pmsn.web.controllers;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.GetPermissionRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.InsertPermissionRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.PermissionQueryRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.UpdatePermissionRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.PermissionDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.PermissionSiteDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.PermissionStructureDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.SiteSimpleDTO;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionList;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionStructure;
import com.jd.mallcoo.mp.user.pmsn.core.domain.SiteSimple;
import com.jd.mallcoo.mp.user.pmsn.core.service.PermissionService;
import com.jd.mallcoo.mp.user.pmsn.core.service.RoleService;
import com.jd.mallcoo.mp.user.pmsn.core.service.SiteService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.validation.constraints.Min;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 权限控制器
 *
 * @author damon
 * @date 2020-08-19
 */
@RestController
@RequestMapping("/permission")
public class PermissionController {

    @Autowired
    private PermissionService permissionService;

    @Autowired
    private RoleService roleService;

    @Autowired
    private SiteService siteService;

    private CMSUserDTO currentUser() {
        return AuthContextUtil.getCurrentUser();
    }

    /**
     * 查询站点下的权限集合（含层级结构）
     *
     * @param request 站点id列表
     */
    @PostMapping("/permissions/structure")
    @CheckPermission(value = {PermissionList.PermissionList})
    public List<PermissionSiteDTO> listStructurePermissions(@RequestBody PermissionQueryRequest request) throws BizException {
        List<PermissionStructure> permissions = permissionService.listStructurePermissions(request.getSiteIds(), request.getRoleId());
        List<PermissionSiteDTO> list = getPermissionSiteDTOS(permissions);
        return list.stream().sorted(Comparator.comparing(it -> request.getSiteIds()
                .indexOf(it.getSiteId()))).collect(Collectors.toList());
    }

    private List<PermissionSiteDTO> getPermissionSiteDTOS(List<PermissionStructure> permissions) {
        List<PermissionSiteDTO> list = new ArrayList<>();
        List<Integer> siteIds = permissions.stream().map(PermissionStructure::getSiteId).distinct().collect(Collectors.toList());
        siteIds.forEach(it -> {
            List<PermissionStructure> permissionList = permissions.stream().
                    filter(p -> it.equals(p.getSiteId())).collect(Collectors.toList());
            List<PermissionStructureDTO> pList = ModelConverter.toVos(permissionList, PermissionStructureDTO.class);
            PermissionSiteDTO dto = new PermissionSiteDTO();
            dto.setSiteId(it);
            dto.setGroup(pList);
            list.add(dto);
        });
        return list;
    }

    /**
     * 新增权限
     *
     * @param request 新增权限参数
     * @throws BizException
     */
    @PostMapping("/insert")
    @CheckPermission(value = {PermissionList.PermissionEdit})
    public void insertPermission(@RequestBody @Validated InsertPermissionRequest request) throws BizException {
        if (!currentUser().getUserType().equals(UserTypeEnum.INNER_USER.getCode())) {
            throw new BizException(ExceptionEnum.NO_PERMISSION);
        }
        permissionService.insertPermission(request.getSiteId(), request.getParentId(), request.getName(), request.getDesc());
    }

    /**
     * 更新权限
     *
     * @param id      权限id
     * @param request 更新权限参数
     */
    @PostMapping("/update/{id}")
    @CheckPermission(value = {PermissionList.PermissionEdit})
    public void updatePermission(@PathVariable @Min(1) long id, @RequestBody @Validated UpdatePermissionRequest request) throws BizException {
        if (!currentUser().getUserType().equals(UserTypeEnum.INNER_USER.getCode())) {
            throw new BizException(ExceptionEnum.NO_PERMISSION);
        }
        permissionService.updatePermission(id, request.getParentId(), request.getName(), request.getDesc());
    }

    /**
     * 更新权限
     *
     * @param id 权限id
     */
    @PostMapping("/delete/{id}")
    @CheckPermission(value = {PermissionList.Permission_Del})
    public boolean deletePermission(@PathVariable @Min(1) @Validated long id) throws BizException {
        if (!currentUser().getUserType().equals(UserTypeEnum.INNER_USER.getCode())) {
            throw new BizException(ExceptionEnum.NO_PERMISSION);
        }
        permissionService.deletePermission(id);
        return true;
    }

    /**
     * 查询站点列表，只返回站点id、站点名称、站点状态
     *
     * @return
     */
    @GetMapping("/sites")
    public List<SiteSimpleDTO> listSimpleSites() {
        List<SiteSimple> sites = siteService.listSimpleSites();
        List<SiteSimpleDTO> list = ModelConverter.toVos(sites, SiteSimpleDTO.class);
        return list;
    }

    /**
     * 查询权限点列表
     */
    @PostMapping("/getPermissions")
    public List<PermissionDTO> getPermissions(@RequestBody GetPermissionRequest request) {
        return permissionService.getPermissions(request);
    }
}
