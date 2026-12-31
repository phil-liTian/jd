package com.jd.mallcoo.mp.user.service;

import com.jd.mallcoo.mp.user.contract.auth.AuthorityRequest;
import com.jd.mallcoo.mp.user.contract.auth.dto.AuthorityDTO;
import com.jd.mallcoo.mp.user.contract.auth.dto.ShortcutsDTO;
import com.jd.mallcoo.mp.user.dao.MpUserDao;
import com.jd.mallcoo.mp.user.dao.PermissionDao;
import com.jd.mallcoo.mp.user.dao.RoleDao;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import com.jd.mallcoo.mp.user.pojo.Permission;
import com.jd.mallcoo.mp.user.pojo.Role;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;
import java.util.stream.Collectors;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/24 15:52
 */
@Service
public class CmsUserService {


    @Autowired
    private MpUserDao mpUserDao;

    @Autowired
    private PermissionDao permissionDao;

    @Autowired
    private RoleDao roleDao;

    /**
     * 通过权限点名称组查询(传递数组与siteID)
     *
     * @param userId
     * @param permissionNameList
     * @param siteId
     * @return
     */
    public List<String> getByPNameList(long userId, String permissionNameList, Integer siteId) {
        //查找用户
        CMSUser user = mpUserDao.getUserByID(userId);
        if (user != null) {
            //传过来的权限点名称
            String[] nameList = permissionNameList.split(",");
            //查询用户的所有权限点
            List<Permission> list = getByIdListAndSiteId(user, siteId);
            if (list != null && permissionNameList != null) {

                return list.stream().filter(it -> permissionNameList.contains(it.getName())).map(Permission::getName)
                        .collect(Collectors.toList());
            }
        }
        return null;
    }


    /**
     * 根据用户与权限点ID查询
     *
     * @param user
     * @param siteId
     * @return
     */
    public List<Permission> getByIdListAndSiteId(CMSUser user, Integer siteId) {
        //获取角色列表
        List<Role> roleList = getRoles(user);
        if (roleList == null) {
            return null;
        }
        //权限点集合
        Set<Long> pidList = new HashSet<>();
        for (Role role : roleList) {
            if (role.getPermissionIdList() != null && role.getPermissionIdList().size() > 0) {
                pidList.addAll(role.getPermissionIdList());
            }
        }
        return permissionDao.getPermissionList(new ArrayList<>(pidList), siteId);
    }


    /**
     * 查找商场下面所有单商场用户
     *
     * @param mid
     * @param siteId
     * @param perName
     * @return
     */
    public List<CMSUser> getMallUserByMId(long mid, int siteId, String perName) {
        var mallUserList = mpUserDao.getMallUserByMID(mid);
        if (StringUtils.isEmpty(perName)) {
            return mallUserList;
        }
        long pid = permissionDao.getIdByName(siteId, perName);

        return havePermission(mallUserList, pid);
    }


    /**
     * 返回用户包含某个权限的列表
     *
     * @param userList
     * @param perId
     * @return
     */
    public List<CMSUser> havePermission(List<CMSUser> userList, long perId) {
        if (userList == null || userList.size() == 0) {
            return null;
        }
        //返回数据
        List<CMSUser> retUser = new ArrayList<>();
        //不是超级管理员用户
        List<CMSUser> selUser = new ArrayList<>();
        //角色ID
        List<Long> rolIdList = new ArrayList<>();

        for (CMSUser user : userList
        ) {
            if (isSuperAdmin(user, 0)) {
                retUser.add(user);
            } else {
                if (user.getRoleIdList() != null && user.getRoleIdList().size() > 0) {
                    selUser.add(user);
                    rolIdList.addAll(user.getRoleIdList());
                }
            }

        }

        if (rolIdList.size() > 0) {
            //查找所有包含该权限点的角色
            List<Role> roleList = roleDao.listRolesByPermission(rolIdList, perId);
            for (CMSUser user : selUser
            ) {
                if (roleList.stream().anyMatch(it -> user.getRoleIdList().contains(it.getId()))) {
                    retUser.add(user);
                }

            }
        }


        return retUser;

    }


    /**
     * 根据用户实体和权限名称判断用户是否有该权限
     *
     * @param user           用户实体
     * @param permissionName 权限名称
     * @param siteId         站点ID
     * @return
     */
    public Boolean havePermission(CMSUser user, String permissionName, Integer siteId) {
        if (user == null) {
            return false;
        }
        if (isSuperAdmin(user, 1)) {
            return true;
        }
        if (user.getRoleIdList() != null && user.getRoleIdList().size() > 0) {
            List<Permission> pmList = getByIdListAndSiteId(user, siteId);
            if (pmList != null && pmList.size() > 0) {
                String[] pNames = permissionName.split(",");
                for (String s : pNames) {
                    for (Permission p : pmList) {
                        if (s.equals(p.getName())) {
                            return true;
                        }

                    }
                }
            }
        }
        return false;
    }

    /**
     * 根据用户实体和权限名称判断用户是否有该权限
     *
     * @param userId         用户实体
     * @param permissionName 权限名称
     * @param siteId         站点ID
     * @return
     */
    public Boolean havePermission(long userId, String permissionName, Integer siteId) {
        try {
            CMSUser user = mpUserDao.getUserByID(userId);
            return havePermission(user, permissionName, siteId);
        } catch (Exception ex) {
            return false;
        }

    }

    /**
     * 判断用户是超级管理员或是运营管理员(rid=0：超级管理 or 运营管理; rid=1:超级管理员; rid=2:运营管理员)
     *
     * @param user 用户
     * @param rid  角色ID
     * @return
     */
    public Boolean isSuperAdmin(CMSUser user, long rid) {
        if (user == null) {
            return false;
        }
        var superRoleId = 1L;
        var optionRoleId = 2L;
        if (user.getStatus() == 1) {
            if (user.getRoleIdList() != null && user.getRoleIdList().size() > 0) {
                //超级管理 or 运营管理员
                boolean isSuperAdminOrOpAdmin = (user.getRoleIdList().contains(superRoleId) || user.getRoleIdList().contains(optionRoleId)) && rid == 0;
                if (isSuperAdminOrOpAdmin) {
                    return true;
                }
                //超级管理员
                if (user.getRoleIdList().contains(superRoleId) && rid == superRoleId) {
                    return true;
                }
                //运营管理员
                if (user.getRoleIdList().contains(optionRoleId) && rid == optionRoleId) {
                    return true;
                } else {
                    return false;
                }
            }
        }
        return false;
    }

    /**
     * 判断用户是超级管理员或是运营管理员(rid=0：超级管理 or 运营管理; rid=1:超级管理员; rid=2:运营管理员)
     *
     * @param userId 用户ID
     * @param rid    角色ID
     * @return
     */
    public Boolean isSuperAdmin(long userId, long rid) {
        CMSUser user = mpUserDao.getUserByID(userId);
        return isSuperAdmin(user, rid);
    }

    /**
     * 修改快捷方式
     *
     * @param shortcuts
     */
    public void modifyShortcuts(ShortcutsDTO shortcuts) {
        mpUserDao.modifyShortcuts(shortcuts.getUserId(), shortcuts.getShortcutsUrl(), shortcuts.getShortcuts());
    }

    /**
     * 修改图像
     *
     * @param userId
     * @param avatar
     * @return
     */
    public Boolean modifyAvatar(long userId, String avatar) {
        return mpUserDao.modifyAvatar(userId, avatar);
    }

    /**
     * 修改真实姓名
     *
     * @param userId
     * @param realName
     * @return
     */
    public Boolean modifyRealName(long userId, String realName) {
        return mpUserDao.modifyRealName(userId, realName);
    }

    /**
     * 修改手机号
     *
     * @param userId
     * @param mobile
     * @return
     */
    public Boolean modifyMobile(long userId, String mobile) {
        return mpUserDao.modifyMobile(userId, mobile);
    }

    /**
     * 根据用户ID修改真实姓名、手机号
     *
     * @param userId   用户ID
     * @param mobile   手机号
     * @param realName 真实姓名
     * @return
     */
    public Boolean modifyRealNameAPhone(long userId, String mobile, String realName) {
        return mpUserDao.modifyRealNameAPhone(userId, mobile, realName);
    }

    /**
     * 查询当前用户传入的权限是否有
     *
     * @param user    当前用户
     * @param request
     * @return
     */
    public List<AuthorityDTO> getUserAuthorityList(CMSUser user, AuthorityRequest request) {
        List<Long> pidList = getPermissionIds(user);
        if (pidList == null) {
            return null;
        }
        //查询所有权限点
        if (pidList == null || pidList.size() == 0) {
            return null;
        }
        List<Permission> perList = permissionDao.getUserAuthorityList(request, pidList);
        return getAuthorityDTOS(perList);
    }

    private List<AuthorityDTO> getAuthorityDTOS(List<Permission> perList) {
        if (perList != null && perList.size() > 0) {
            List<AuthorityDTO> list = new ArrayList<>();
            for (Permission permission : perList) {
                AuthorityDTO dto = new AuthorityDTO();
                dto.setId(permission.getId());
                dto.setName(permission.getName());
                dto.setSiteId(permission.getSiteId());
                list.add(dto);
            }
            return list;
        }
        return null;
    }

    private List<Long> getPermissionIds(CMSUser user) {
        List<Role> roleList = getRoles(user);
        if (roleList == null) {
            return null;
        }
        //获取权限列表
        List<Long> pidList = new ArrayList<>();
        for (Role role : roleList) {
            if (role.getPermissionIdList() != null && role.getPermissionIdList().size() > 0) {
                pidList.addAll(role.getPermissionIdList());
            }
        }
        return pidList;
    }

    private List<Role> getRoles(CMSUser user) {
        if (user.getRoleIdList() == null || user.getRoleIdList().size() == 0) {
            return null;
        }
        //获取角色列表
        List<Role> roleList = roleDao.listRoles(user.getRoleIdList());
        if (roleList == null || roleList.size() == 0) {
            return null;
        }
        return roleList;
    }


    /**
     * 通过站点ID查询用户权限
     *
     * @param user
     * @param siteIdList
     * @return
     */
    public List<AuthorityDTO> getUserAuthorityListBySiteIDList(CMSUser user, List<Long> siteIdList) {
        List<Long> pidList = getPermissionIds(user);
        if (pidList == null) {
            return null;
        }
        List<Permission> perList = permissionDao.getUserAuthorityListBySiteIDList(siteIdList, pidList);
        return getAuthorityDTOS(perList);
    }
}