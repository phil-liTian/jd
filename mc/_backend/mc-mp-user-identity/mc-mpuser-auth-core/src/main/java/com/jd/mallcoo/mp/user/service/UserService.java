package com.jd.mallcoo.mp.user.service;

import com.jd.mallcoo.mall.dao.BasicDataDao;
import com.jd.mallcoo.mall.pojo.BasicData;
import com.jd.mallcoo.mall.service.OrganizationService;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.common.utils.Md5Util;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserAddDTO;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.dao.DataPermissionDao;
import com.jd.mallcoo.mp.user.dao.MpUserDao;
import com.jd.mallcoo.mp.user.domain.UserChange;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import com.jd.mallcoo.mp.user.pojo.DataPermission;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.lang.Nullable;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class UserService {

    // region 仓储
    @Autowired
    private MpUserDao mpUserDao;

    @Autowired
    private OrganizationService orgService;

    @Autowired
    private DataPermissionDao dataPermissionDao;

    @Autowired
    private BasicDataDao basicDataDao;
    // endregion

    // region 检验用户名

    /**
     * 检验用户名
     */
    public void checkUserName(String name) throws BizException {
        if (mpUserDao.userIsExists(name, false)) {
            throw new BizException(ExceptionEnum.USER_NAME_EXIST);
        }
    }
    // endregion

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
    public Pager<CMSUser> listUsers(Long mallId, Long shopId, Integer status, List<Integer> identityType, int pageIndex, int pageSize) {
        return mpUserDao.getMPUserList(mallId, shopId, status, identityType, pageIndex, pageSize);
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


    public long insertCmsUser(CMSUserAddDTO cmsUser) {
        CMSUser user = ModelConverter.toVo(cmsUser, CMSUser.class);
        user.setCreateTime(LocalDateTime.now());
        user.setUpdateTime(LocalDateTime.now());
        user.setModifyPasswordTime(LocalDateTime.now());
        user.setPassword(cmsUser.getUserAddPassword());
        user.setStatus(1);
        mpUserDao.insert(user);
        return user.getId();
    }

    /**
     * 创建无需激活的账号
     */
    public long insertCmsUser2(CMSUserAddDTO cmsUser) {
        CMSUser user = ModelConverter.toVo(cmsUser, CMSUser.class);
        user.setCreateTime(LocalDateTime.now());
        user.setUpdateTime(LocalDateTime.now());
        user.setModifyPasswordTime(LocalDateTime.now());
        user.setPassword(cmsUser.getUserAddPassword());
        user.setIsActivation(2);
        user.setStatus(1);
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
        return fields.stream().filter(x -> codes.contains(Integer.parseInt(x.getCode()))).map(BasicData::getDesc).collect(Collectors.toList());
    }

    public List<CMSUserDTO> getUserListByCompany(String company, List<Integer> identityType) {

        var userList = mpUserDao.getUserListByCompany(company, identityType);
        List<CMSUserDTO> list = ModelConverter.toVos(userList, CMSUserDTO.class);
        return list;
    }

    public Long addUser(UserChange userInsert) {
        CMSUser user = buildUser(userInsert, null);
        //新增用户
        user = mpUserDao.addUser(user);
        return user.getId();
    }

    private CMSUser buildUser(UserChange user, @Nullable CMSUser oldUser) {
        CMSUser userEntity = new CMSUser();
        boolean isAdd = true;
        if (oldUser != null) {
            userEntity = oldUser;
            isAdd = false;
        }
        if (org.apache.commons.lang3.StringUtils.isNotBlank(user.getPassword())) {
            var encryptPassword = Md5Util.md5EncryptTo16(user.getPassword());
            //新增用户或者更新时修改了密码，更新密码和修改密码的时间
            if (isAdd || !user.getPassword().equals(userEntity.getPassword())) {
                userEntity.setModifyPasswordTime(LocalDateTime.now());
                userEntity.setPassword(encryptPassword);
                var PasswordHistory = userEntity.getPasswordHistory();
                if (PasswordHistory == null) PasswordHistory = new ArrayList<>();
                if (PasswordHistory.size() >= 5) {
                    PasswordHistory.remove(0);
                }
                PasswordHistory.add(encryptPassword);
                userEntity.setPasswordHistory(PasswordHistory);
                userEntity.setFlag(1);
            }
        }

        userEntity.setName(user.getName());
        userEntity.setMobile(user.getMobile());
        userEntity.setEmail(user.getEmail());
        userEntity.setUserType(user.getUserType().getCode());
        userEntity.setPayType(user.getPayType().getCode());
        userEntity.setNickName(user.getNickName());
        userEntity.setRealName(user.getRealName());
        userEntity.setCompany(user.getCompany());
        userEntity.setRoleIdList(user.getRoleIds());
        userEntity.setRoleName(user.getRoleName());
        userEntity.setGroupIdList(user.getGroupIdList());
        userEntity.setOrgIdList(user.getOrgIdList());
        userEntity.setOrgName(user.getOrgName());
        userEntity.setMallIdList(user.getMallIdList());
        userEntity.setMallName(user.getMallName());
        userEntity.setShopIDList(user.getShopIdList());
        userEntity.setShopName(user.getShopName());

        userEntity.setUpdateTime(LocalDateTime.now());
//        userEntity.setUpdator();
//        userEntity.setUpdatorId();

        if (isAdd) {
            userEntity.setCreateTime(LocalDateTime.now());
//            userEntity.setCreator(currentUser.getName());
//            userEntity.setCreatorId(currentUser.getId());
            userEntity.setIsActivation(1);
        }
        return userEntity;
    }

    public List<CMSUser> getByMallId(Long mallId) {
        return mpUserDao.getByMallId(mallId);
    }
}

