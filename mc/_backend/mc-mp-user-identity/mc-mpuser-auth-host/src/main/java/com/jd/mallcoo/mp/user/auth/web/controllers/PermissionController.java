package com.jd.mallcoo.mp.user.auth.web.controllers;

import com.jd.mallcoo.mp.user.service.CmsUserService;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.contract.auth.AuthorityRequest;
import com.jd.mallcoo.mp.user.contract.auth.dto.AuthorityDTO;
import com.jd.mallcoo.mp.user.contract.auth.dto.PermissionDTO;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import com.jd.mallcoo.mp.user.pojo.Permission;
import com.jd.mallcoo.mp.user.service.AuthTokenService;
import com.jd.mallcoo.mp.user.service.UserService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.cache.annotation.Cacheable;
import org.springframework.cache.annotation.EnableCaching;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/24 15:39
 */
@RestController
@RequestMapping("/permission")
@Validated
public class PermissionController {

    @Autowired
    private AuthTokenService authTokenService;

    @Autowired
    private CmsUserService cmsUserService;

    @Autowired
    private UserService userService;

    /**
     * @param permissionName
     * @return
     */
    @RequestMapping(value = "/declareUserHasPermission", method = {RequestMethod.GET, RequestMethod.POST})
    public List<String> declareUserHasPermission(@RequestParam("permissionName") String permissionName,
                                                 @RequestParam("siteId") Integer siteId,
                                                 @RequestParam("_token") String token) throws BizException {
        Long userId = authTokenService.getUserIdByToken(token);
        if (userId > 0) {
            return cmsUserService.getByPNameList(userId, permissionName, siteId);
        }
        throw new BizException(ExceptionEnum.USER_NOT_EXIST);
    }


    /**
     * 通过Token查询用户权限信息列表
     *
     * @param siteId
     * @return
     */
    @Cacheable(cacheManager = "CacheManager",value = "getUserPermissionCache",key = "'getUserPermissionCache'+'-'+#siteId+'-'+#token", unless = "#result == null")
    @RequestMapping(value = "/getUserPermission", method = {RequestMethod.GET, RequestMethod.POST})
    public List<PermissionDTO> getUserPermission(@RequestParam("siteId") Integer siteId,
                                                 @RequestParam("_token") @NotBlank String token) throws BizException {
        CMSUser user = buildCmsUser(token);
        //查询用户的所有权限点
        List<Permission> permissionList = cmsUserService.getByIdListAndSiteId(user, siteId);
        if (permissionList != null && permissionList.size() > 0) {
            return buildPermissionsResponse(permissionList);
        }
        throw new BizException(ExceptionEnum.NO_ITEM_FOUND);
    }

    private List<PermissionDTO> buildPermissionsResponse(List<Permission> permissionList) {
        List<PermissionDTO> list = new ArrayList<>();
        for (Permission permission : permissionList) {
            PermissionDTO dto = new PermissionDTO();
            dto.setDesc(permission.getDesc());
            dto.setId(permission.getId());
            dto.setName(permission.getName());
            dto.setSiteId(permission.getSiteId());
            dto.setUpdateTime(permission.getUpdateTime());
            if (dto.getUpdateTime() == null) {
                dto.setUpdateTime(LocalDateTime.of(2022, 1, 1, 0, 0, 0));
            }
            list.add(dto);
        }
        return list;
    }

    /**
     * 判断指定用户是否有权限
     *
     * @param userId
     * @param permissionName
     */
    @RequestMapping(value = "/appointHasPermission", method = {RequestMethod.GET, RequestMethod.POST})
    public boolean appointHasPermission(@RequestParam("userId") @Min(1) long userId,
                                        @RequestParam("permissionName") @NotBlank String permissionName,
                                        @RequestParam("siteId") Integer siteId) throws BizException {
        return cmsUserService.havePermission(userId, permissionName, siteId);
    }

    /**
     * 查询用户是否有权限
     *
     * @param siteId
     * @param permissionName
     */
    @RequestMapping(value = "/hasPermission", method = {RequestMethod.GET, RequestMethod.POST})
    public void hasPermission(@RequestParam("permissionName") @NotBlank String permissionName,
                              @RequestParam("siteId") Integer siteId,
                              @RequestParam("_token") @NotBlank String token) throws BizException {
        Long userId = authTokenService.getUserIdByToken(token);
        if (userId <= 0) {
            throw new BizException(ExceptionEnum.USER_NOT_EXIST);
        }
        if (!cmsUserService.havePermission(userId, permissionName, siteId)) {
            throw new BizException(ExceptionEnum.NO_PERMISSION);
        }
    }


    /**
     * 查询用户所有权限(以传输过来的参数为基础)
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/getUserAuthorityList", method = {RequestMethod.GET, RequestMethod.POST})
    public List<AuthorityDTO> getUserAuthorityList(@RequestBody @Validated AuthorityRequest request,
                                                   @RequestParam("_token") @NotBlank String token) throws BizException {
        CMSUser user = buildCmsUser(token);
        List<AuthorityDTO> list = cmsUserService.getUserAuthorityList(user, request);
        return buildGetUserAuthoritiesResponse(list);
    }

    private CMSUser buildCmsUser(String token) throws BizException {
        Long userId = authTokenService.getUserIdByToken(token);
        if (userId <= 0) {
            throw new BizException(ExceptionEnum.USER_NOT_EXIST);
        }
        CMSUser user = userService.getUser(userId);
        if (user == null) {
            throw new BizException(ExceptionEnum.USER_NOT_EXIST);
        }
        return user;
    }


    /**
     * 根据站点ID查询当
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/getUserAuthorityListBySiteIdList", method = {RequestMethod.GET, RequestMethod.POST})
    public List<AuthorityDTO> getUserAuthorityListBySiteIdList(@RequestBody AuthorityRequest request,
                                                               @RequestParam("_token") @NotBlank String token) throws BizException {
        CMSUser user = buildCmsUser(token);
        List<AuthorityDTO> list = cmsUserService.getUserAuthorityListBySiteIDList(user,
                request.getPerParamList().stream().map(it -> it.getSiteId()).collect(Collectors.toList()));
        return buildGetUserAuthoritiesResponse(list);
    }

    private List<AuthorityDTO> buildGetUserAuthoritiesResponse(List<AuthorityDTO> list) throws BizException {
        if (list == null || list.size() == 0) {
            throw new BizException(ExceptionEnum.NO_ITEM_FOUND);
        }
        return list;
    }
}
