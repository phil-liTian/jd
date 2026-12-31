package com.jd.mallcoo.mp.user.service;

import com.jd.mallcoo.mall.dao.BasicDataDao;
import com.jd.mallcoo.mall.pojo.BasicData;
import com.jd.mallcoo.mall.service.OrganizationService;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.dao.DataPermissionDao;
import com.jd.mallcoo.mp.user.dao.MpUserDao;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import com.jd.mallcoo.mp.user.pojo.DataPermission;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author damon
 * @date 2020-08-14
 */
@Service
public class UserService {

    @Autowired
    private MpUserDao mpUserDao;

    @Autowired
    private OrganizationService orgService;

    /**
     * 用户数据权限仓储
     */
    @Autowired
    private DataPermissionDao dataPermissionDao;

    @Autowired
    private BasicDataDao basicDataDao;

    /**
     * 查询用户信息
     *
     * @param userId 用户id
     * @return
     */
    public CMSUser getUser(long userId) {
        return mpUserDao.getUserByID(userId);
    }

    /**
     * 同步用户最新组织和商场信息
     */
    public void syncUserOrganization(CMSUser user) {
        orgService.syncUserOrganization(user);
        mpUserDao.updateUserOrgAndMall(user);
    }


    /**
     * 分页查询用户信息
     *
     * @param mallId    商场id
     * @param shopId    商户id
     * @param status    数据状态
     * @param pageIndex 页索引
     * @param pageSize  页大小
     * @return
     */
    public Pager<CMSUser> listUsers(Long mallId, Long shopId, Integer status, int pageIndex, int pageSize) {
        return mpUserDao.getMPUserList(mallId, shopId, status, pageIndex, pageSize);
    }

    /**
     * 根据Name查询有效用户
     *
     * @param userName
     * @param isAll    查询所有
     * @return
     */
    public CMSUser getUserByName(String userName, Boolean isAll) {
        return mpUserDao.getUserByName(userName, isAll);
    }

    /**
     * 根据Name查询所有用户
     *
     * @param userName
     * @return
     */
    public List<CMSUser> getAllUserByName(String userName) {
        return mpUserDao.getAllUserByName(userName);
    }


    /**
     * @param uid
     * @param weiXinOpenID
     * @param lastLoginIP
     */
    public void modifyWeiXinOpenID(long uid, String weiXinOpenID, String lastLoginIP) {
        mpUserDao.modifyWeiXinOpenID(uid, weiXinOpenID, lastLoginIP);
    }

    /**
     * 通过用户名密码查询实体
     *
     * @param name 用户名
     * @param pwd  密码
     * @return 用户实体
     */
    public CMSUser getUserByNameAndPwd(String name, String pwd) {
        return mpUserDao.getMPUserByNameAPWord(name, pwd);
    }

    /**
     * 根据手机查询所有相关用户
     *
     * @param mobile
     * @return
     */
    public List<CMSUser> getAllUserByMobile(String mobile) {
        return mpUserDao.getAllUserByMobile(mobile);
    }


    public long insertCmsUser(CMSUserDTO cmsUser) {
        CMSUser user = new CMSUser();
        user.setAvatar(cmsUser.getAvatar());
        user.setCity(cmsUser.getCity());
        user.setCompany(cmsUser.getCompany());
        user.setUserType(cmsUser.getUserType());
        user.setLastLoginTime(cmsUser.getLastLoginTime());
        user.setMallIdList(cmsUser.getMallIdList());
        user.setMobile(cmsUser.getMobile());
        user.setName(cmsUser.getName());
        user.setNickName(cmsUser.getNickName());
        user.setRealName(cmsUser.getRealName());
        user.setPassword(cmsUser.getUserAddPassword());
        user.setPayType(cmsUser.getPayType());
        user.setShopIdList(cmsUser.getShopIDList());
        user.setStatus(cmsUser.getStatus());
        user.setRoleIdList(cmsUser.getRoleIdList());
        user.setUpdateTime(LocalDateTime.now());
        mpUserDao.insert(user);
        return user.getId();
    }

    /**
     * 根据Mobile查询
     *
     * @param mobile
     * @return
     */
    public Boolean isUserMobileExists(String mobile) {
        return mpUserDao.isUserMobileExists(mobile);
    }


    /**
     * 查询用户的数据权限
     *
     * @param userId 用户ID
     * @return 用户的数据权限
     */
    public DataPermission getUserDataPermission(long userId) {
        return dataPermissionDao.getUserDataPermission(userId);
    }

    /**
     * 判断用户数据权限对某业务数据是否受限接口
     */
    public boolean isDataControl(long userId, int businessId) {
        var dataPermission = dataPermissionDao.getUserDataPermission(userId);
        if (dataPermission == null) {
            return false;
        }
        if (dataPermission.getDataControlList() == null) {
            return false;
        }
        if (!dataPermission.getDataControlList().contains(businessId)) {
            return false;
        }
        //取业务所属系统ID
        var systemId = businessId - businessId % 100;
        //权限包含当前系统ID返回true,并将业务ID更新到用户数据权限信息,不包含则返回false
        if (dataPermission.getDataControlList().contains(systemId)) {
            dataPermissionDao.addDataControlList(dataPermission.getId(), businessId);
            return true;
        } else {
            return false;
        }
    }

    /**
     * 查询隐私字段配置
     */
    public List<String> getSensitiveFieldList(List<Integer> codes) {
        var fields = basicDataDao.getSensitiveFieldList();
        return fields.stream().filter(x->codes.contains(Integer.parseInt(x.getCode()))).map(BasicData::getDesc).collect(Collectors.toList());
    }
}

