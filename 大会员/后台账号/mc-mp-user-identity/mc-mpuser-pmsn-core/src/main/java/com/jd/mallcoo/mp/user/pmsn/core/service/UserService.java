package com.jd.mallcoo.mp.user.pmsn.core.service;

import com.jd.mallcoo.mall.dao.OrganizationDao;
import com.jd.mallcoo.mall.pojo.Mall;
import com.jd.mallcoo.mall.service.MallService;
import com.jd.mallcoo.mall.service.OrganizationService;
import com.jd.mallcoo.mall.service.ShopService;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.IDHelper;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.common.utils.Md5Util;
import com.jd.mallcoo.mp.user.contract.GetPermissionResponse;
import com.jd.mallcoo.mp.user.contract.client.AuthApi;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.BatchInsertUserRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.GetUserListRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.UpdateUserBasicRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.*;
import com.jd.mallcoo.mp.user.enums.StatusEnum;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import com.jd.mallcoo.mp.user.pmsn.core.dao.*;
import com.jd.mallcoo.mp.user.pmsn.core.domain.*;
import com.jd.mallcoo.mp.user.pojo.*;
import lombok.NonNull;
import org.apache.commons.collections4.ListUtils;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.lang.Nullable;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

/**
 * @author xyy
 * @date 2020-09-02
 */
@Service
public class UserService {

    @Autowired
    private MpUserDao mpUserDao;

    @Autowired
    private OpenUserDao openUserDao;

    @Autowired
    private OpenShopUserInfoDao openUserInfoDao;

    @Autowired
    private RoleDao roleDao;

    @Autowired
    private OrganizationDao organizationDao;

    @Autowired
    private PermissionDao permissionDao;

    @Autowired
    private DataPermissionDao dataPermissionDao;

    @Autowired
    private MallService mallService;

    @Autowired
    private ShopService shopService;

    @Resource
    private AuthApi authApi;

    @Autowired
    private OpenUserService openUserService;

    @Autowired
    private CommonService commonService;

    @Autowired
    private OrganizationService organizationService;

    private CMSUserDTO currentUser() {
        return AuthContextUtil.getCurrentUser();
    }

    //region ID查询用户 【getUserById】

    /**
     * ID查询用户
     *
     * @param userId 用户id
     */
    public CMSUser getEditUserById(long userId) {
        return mpUserDao.getEditUserByID(userId);
    }

    /**
     * 查询用户
     */
    public UserDetailDTO getUserByIdAndName(long userId, String userName) throws BizException {
        var user = mpUserDao.getEditUserByID(userId);
        if (!user.getName().equals(userName)) {
            throw new BizException(ExceptionEnum.PARAM_ERROR.getCode(), "账号不正确");
        }
        List<Long> userNormalMallIdList = new ArrayList<>();
        if (user.getMallIdList()!=null && user.getMallIdList().size()>0) {
            var normalMallList = mallService.getNormalMallListByIds(user.getMallIdList());
            userNormalMallIdList = normalMallList.stream().map(Mall::getId).collect(Collectors.toList());
        }
        var hasPermission = checkOptionPermission(OptionUserEnum.EDIT, user.getUserType(), userNormalMallIdList);
        if (!hasPermission) {
            throw new BizException(ExceptionEnum.NO_PERMISSION.getCode(), "无权限操作此用户");
        }
        var userDetail = ModelConverter.toVo(user, UserDetailDTO.class);
        var dataPermission = getUserDataPermission(userId);
        if (dataPermission != null) {
            var dataPermissionDetail = ModelConverter.toVo(dataPermission, DataPermissionDetailDTO.class);
            userDetail.setDataPermission(dataPermissionDetail);
        }
        return userDetail;
    }

    public DataPermission getUserDataPermission(Long uid) {
        return dataPermissionDao.getByUserId(uid);
    }
    //endregion

    //region  验证当前用户的系统权限 【private hasPermission】

    /**
     * 验证当前用户的系统权限
     */
    private boolean hasPermission(String permissionName, int siteId) {
        Map<String, Object> map = new HashMap<>();
        map.put("userId", currentUser().getId());
        map.put("permissionName", permissionName);
        map.put("siteId", siteId);
        try {
            GetPermissionResponse permissionResponse = authApi.hasPermission(map);
            return Optional.ofNullable(permissionResponse).orElse(new GetPermissionResponse()).code.equals(1);
        } catch (Exception e) {
            return false;
        }
    }
    //endregion

    //region 分页查询用户列表 【getMPUserPage】

    /**
     * 分页查询用户列表
     *
     * @author xyy
     * @date 2020-09-01
     */
    public Pager<UserSimpleDTO> getUserPage(GetUserListRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        UserTypeEnum currentUserType = UserTypeEnum.getEnum(currentUser.getUserType());
        List<Integer> availableUserTypes = commonService.buildAvailableUserTypes(currentUserType);
        Pager<CMSUser> userPage = mpUserDao.getUserPage(request.getMallId(), request.getShopId(), request.getStatus(), request.getUserType(), request.getKeyword(),
                availableUserTypes, currentUser.getMallIdList(), currentUser.getShopIDList(), request.getPageIndex(), request.getPageSize());
        for (var user : userPage.getData()) {
            if (UserTypeEnum.getEnum(user.getUserType()).isGroupType()) {
                organizationService.syncUserOrganization(user);
                mpUserDao.updateUserOrgAndMall(user);
            }

            //密码置空
            user.setPassword("");
        }
        var result = ModelConverter.pagerToVos(userPage, UserSimpleDTO.class);
        setNames(result.getData());
        setOptionPermission(result.getData());
        return result;
    }

    //endregion

    //region 查询并赋值各种名称 【private checkNames】

    /**
     * 查询并赋值各种名称
     */
    private void setNames(List<UserSimpleDTO> userList) {
        if (userList == null || userList.isEmpty()) {
            return;
        }
        List<Long> mallIds = new ArrayList<Long>();
        List<Long> shopIds = new ArrayList<Long>();
        List<Long> roleIds = new ArrayList<Long>();
        for (UserSimpleDTO user : userList) {
            mallIds = ListUtils.union(mallIds, user.getMallIdList());
            shopIds = ListUtils.union(shopIds, user.getShopIdList());
            roleIds = ListUtils.union(roleIds, user.getRoleIdList());
        }
        var mallList = mallService.getMallListByIds(mallIds);
        var shopList = shopService.getShopList(shopIds);
        var roleList = roleDao.getRoleByIds(roleIds);
        for (UserSimpleDTO user : userList) {
            if (user.getMallIdList() != null && !user.getMallIdList().isEmpty() && mallList != null && !mallList.isEmpty()) {
                var mallNames = mallList.stream().filter(x -> user.getMallIdList().contains(x.getId())).map(MallSimpleDTO::getName).collect(Collectors.joining(","));
                user.setMallName(mallNames);
            } else {
                user.setMallName("");
            }
            if (user.getShopIdList() != null && !user.getShopIdList().isEmpty() && shopList != null && !shopList.isEmpty()) {
                var shopNames = shopList.stream().filter(x -> user.getShopIdList().contains(x.getId())).map(ShopSimpleDTO::getName).collect(Collectors.joining(","));
                user.setShopName(shopNames);
            } else {
                user.setShopName("");
            }
            if (user.getRoleIdList() != null && !user.getRoleIdList().isEmpty() && roleList != null && !roleList.isEmpty()) {
                var roleNames = roleList.stream().filter(x -> user.getRoleIdList().contains(x.getId())).map(Role::getName).collect(Collectors.joining(","));
                user.setRoleName(roleNames);
            } else {
                user.setRoleName("");
            }
            user.setUserTypeDesc(UserTypeEnum.getEnum(user.getUserType()).getDesc());
            if (user.getIsActivation() == 1) {
                user.setStatusDesc("未激活");
            } else {
                switch (user.getStatus()) {
                    case 1:
                        user.setStatusDesc("正常");
                        break;
                    case 0:
                        user.setStatusDesc("冻结");
                        break;
                    default:
                        break;
                }
            }
        }
    }
    //endregion

    //region 查询并赋值操作权限 【private checkNames】

    /**
     * 查询并赋值功能权限
     */
    private void setOptionPermission(List<UserSimpleDTO> userList) {
        if (userList == null || userList.isEmpty()) {
            return;
        }
        var hasEdit = hasPermission(PermissionList.CMSUserEdit, 1);
        if (!hasEdit) {
            return;
        }
        for (UserSimpleDTO user : userList) {
            if (user.getRoleIdList().contains(1L)) {
                //超级管理员账号任何人不能操作
                continue;
            }
            if (user.getId() == currentUser().getId()) {
                //无法编辑自己
                continue;
            }
            if (user.getIsActivation() == 2) {
                user.setCanModifyStatus(checkOptionPermission(OptionUserEnum.MODIFY_STATUS, user.getUserType(), user.getMallIdList()));
                if (user.getStatus() == 1) {
                    user.setCanCopy(checkOptionPermission(OptionUserEnum.COPY, user.getUserType(), user.getMallIdList()));
                }
            }
            user.setCanEdit(checkOptionPermission(OptionUserEnum.EDIT, user.getUserType(), user.getMallIdList()));
            user.setCanDelete(checkOptionPermission(OptionUserEnum.DELETE, user.getUserType(), user.getMallIdList()));
            if (user.getStatus() == (UserTypeEnum.SHOP_USER.getCode()) && currentUser().getStatus() != (UserTypeEnum.INNER_USER.getCode())) {
                user.setDisPlayQrCode(true);
            }
        }
    }
    //endregion

    //region 校验当前用户对目标用户的操作权限 【private checkOptionPermission】

    /**
     * 校验当前用户对目标用户的操作权限
     */
    private boolean checkOptionPermission(OptionUserEnum option, int userType, List<Long> mallIdList) {
        var currentUserTypeEnum = UserTypeEnum.getEnum(currentUser().getUserType());
        var userTypeEnum = UserTypeEnum.getEnum(userType);
        var currentMallIdList = currentUser().getMallIdList();
        switch (currentUserTypeEnum) {
            case INNER_USER: {
                switch (userTypeEnum) {
                    case INNER_USER:
                    case OPERATION_USER:
                        return true;
                    default:
                        return OptionUserEnum.DELETE.equals(option) || OptionUserEnum.MODIFY_STATUS.equals(option);
                }
            }
            case OPERATION_USER: {
                switch (userTypeEnum) {
                    case INNER_USER:
                    case OPERATION_USER:
                        return false;
                    default:
                        return ListUtils.intersection(currentMallIdList, mallIdList).size() >= mallIdList.size();
                }
            }
            case MALL_GROUP_USER: {
                switch (userTypeEnum) {
                    case INNER_USER:
                    case OPERATION_USER:
                        return false;
                    default:
                        return ListUtils.intersection(currentMallIdList, mallIdList).size() >= mallIdList.size();
                }
            }
            case MALL_USER:
            case GROUP_MALL_USER: {
                switch (userTypeEnum) {
                    case INNER_USER:
                    case OPERATION_USER:
                    case MALL_GROUP_USER:
                        return false;
                    default:
                        return ListUtils.intersection(currentMallIdList, mallIdList).size() >= mallIdList.size();
                }
            }
            default:
                return false;

        }
    }
    //endregion

    //region 账号导出  【getUserExport】

    /**
     * 账号导出
     *
     * @author xyy
     * @date 2020-09-02
     */
    public List<CMSUserExport> getUserExport(String mallId, String shopId, String status, String userType, String keyword) throws BizException {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        UserTypeEnum currentUserType = UserTypeEnum.getEnum(currentUser.getUserType());
        List<Integer> availableUserTypes = commonService.buildAvailableUserTypes(currentUserType);
        var list = mpUserDao.getUserExport(mallId, shopId, status, userType, keyword, availableUserTypes, currentUser.getMallIdList(), currentUser.getShopIDList());
        var exportList = new ArrayList<CMSUserExport>();
        for (int i = 0; i < list.size(); i++) {
            var exportModel = new CMSUserExport();
            exportModel.setId(list.get(i).getId());
            exportModel.setName(list.get(i).getName());
            exportModel.setNickName(list.get(i).getNickName());
            exportModel.setUserType(UserTypeEnum.getEnum(list.get(i).getUserType()).getDesc());
            exportModel.setMallName(list.get(i).getMallName());
            exportModel.setShopName(list.get(i).getShopName());
            exportModel.setRoleName(list.get(i).getRoleName());
            var lastLoginTime = list.get(i).getLastLoginTime();
            if (lastLoginTime != null) {
                exportModel.setLastLoginTime(lastLoginTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            }
            var createTime = list.get(i).getCreateTime();
            if (createTime != null) {
                exportModel.setCreateTime(createTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            }
            exportModel.setEmail(list.get(i).getEmail());
            exportModel.setMobile(list.get(i).getMobile());
            var statusDesc = list.get(i).getIsActivation() == 1 ? "未激活" : StatusEnum.getEnum(list.get(i).getStatus()).getDesc();
            exportModel.setStatus(statusDesc);
            exportList.add(i, exportModel);
        }
        return exportList;
    }
    //endregion

    //region 新增用户 【addUser】

    /**
     * 新增用户
     *
     * @param userInsert 要新增的用户参数
     * @return 新增的用户ID
     */
    public Long addUser(@NonNull UserChange userInsert) throws BizException {
        if (!checkOptionPermission(OptionUserEnum.ADD, userInsert.getUserType().getCode(), userInsert.getMallIdList())) {
            throw new BizException(ExceptionEnum.NO_OPTION_PERMISSION);
        }
        if (StringUtils.isBlank(userInsert.getPassword())) {
            throw new BizException(ExceptionEnum.PARAM_ERROR);
        }

        //校验参数
        checkUser(userInsert);
        //构建新用户
        CMSUser user = buildUser(userInsert, null);
        //新增用户
        user = mpUserDao.addUser(user);
        //新增开户记录
        insertOpenUser(userInsert.getName(), userInsert.getUserType(), userInsert.getMallIdList(), userInsert.getShopIdList(), user);
        //新增数据权限
        if (userInsert.getDataPermission() != null) {
            DataPermission dataPermission = buildUserDataPermission(user.getId(), userInsert.getDataPermission());
            dataPermissionDao.addDataPermission(dataPermission);
        }
        return user.getId();
    }
    //endregion

    //region 更新用户  【updateUser】

    /**
     * 更新用户
     *
     * @param userUpdate 要更新的用户参数
     */
    public boolean updateUser(@NonNull UserChange userUpdate) throws BizException {
        if (!checkOptionPermission(OptionUserEnum.EDIT, userUpdate.getUserType().getCode(), userUpdate.getMallIdList())) {
            throw new BizException(ExceptionEnum.NO_OPTION_PERMISSION);
        }
        //检验参数
        checkUser(userUpdate);
        CMSUser user = mpUserDao.getEditUserByID(userUpdate.getId());
        if (user == null) {
            throw new BizException(ExceptionEnum.USER_NOT_EXIST);
        }
        var newPwd = userUpdate.getPassword();
        if (StringUtils.isNotBlank(newPwd)) {
            newPwd = Md5Util.md5EncryptTo16(newPwd);
            var PasswordHistory = user.getPasswordHistory();
            if (PasswordHistory == null) {
                PasswordHistory = new ArrayList<>();
            }
            if (PasswordHistory.contains(newPwd)) {
                throw new BizException(ExceptionEnum.PASSWORD_REPEAT.getCode(), "新密码不能与之前六次密码重复");
            }
        }

        //构建用户
        user = buildUser(userUpdate, user);
        var result = mpUserDao.updateUser(user);
        if (result && userUpdate.getDataPermission() != null) {
            DataPermission dataPermission = buildUserDataPermission(user.getId(), userUpdate.getDataPermission());
            if (dataPermission.getId() > 0) {
                dataPermissionDao.updateDataPermission(dataPermission);
            } else {
                dataPermissionDao.addDataPermission(dataPermission);
            }
        }
        //更新用户
        return result;
    }
    //endregion

    //region 新增一条开户记录 【private  insertOpenUser】

    /**
     * 新增一条开户记录
     *
     * @param name     登录名
     * @param userType 用户类型
     * @param mallIds  商场id集合
     * @param shopIds  商户id集合
     * @param user     新开户的用户
     */
    private void insertOpenUser(@NonNull String name, @NonNull UserTypeEnum
            userType, List<Long> mallIds, List<Long> shopIds, CMSUser user) {
        if (UserTypeEnum.SHOP_USER.equals(userType)) {
            openUserService.insert(user.getId(), name, user.getPassword(), mallIds, shopIds);
        }
    }
    //endregion

    //region 构建用户实体  【private buildUser】

    /**
     * 构建用户实体
     *
     * @param user    传入的用户信息
     * @param oldUser 已知用户
     */
    private CMSUser buildUser(@NonNull UserChange user, @Nullable CMSUser oldUser) {
        CMSUser userEntity = new CMSUser();
        boolean isAdd = true;
        if (oldUser != null) {
            userEntity = oldUser;
            isAdd = false;
        }
        var currentUser = AuthContextUtil.getCurrentUser();
        var encryptPassword =StringUtils.isBlank(user.getPassword())?"": Md5Util.md5EncryptTo16(user.getPassword());
        //新增用户或者更新时修改了密码，更新密码和修改密码的时间
        if (isAdd || (user.getPassword()!=null && StringUtils.isNoneBlank(user.getPassword())
                && !user.getPassword().equals(userEntity.getPassword()))) {
            userEntity.setModifyPasswordTime(LocalDateTime.now());
            userEntity.setPassword(encryptPassword);
            var PasswordHistory = userEntity.getPasswordHistory();
            if (PasswordHistory == null) {
                PasswordHistory = new ArrayList<>();
            }
            if (PasswordHistory.size() >= 6) {
                PasswordHistory.remove(0);
            }
            PasswordHistory.add(encryptPassword);
            userEntity.setPasswordHistory(PasswordHistory);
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
        userEntity.setShopIdList(user.getShopIdList());
        userEntity.setShopName(user.getShopName());

        userEntity.setUpdateTime(LocalDateTime.now());
        userEntity.setUpdator(currentUser.getName());
        userEntity.setUpdatorId(currentUser.getId());

        if (isAdd) {
            userEntity.setCreateTime(LocalDateTime.now());
            userEntity.setCreator(currentUser.getName());
            userEntity.setCreatorId(currentUser.getId());
            userEntity.setIsActivation(1);
        }
        return userEntity;
    }

    /**
     * 构建用户数据权限实体
     */
    private DataPermission buildUserDataPermission(long uid, DataPermissionChange dataPermission) {
        DataPermission entity = ModelConverter.toVo(dataPermission, DataPermission.class);
        var oldData = dataPermissionDao.getByUserId(uid);
        if (oldData == null) {
            entity.setRefId(uid);
            entity.setRefType(1);
            entity.setCreator(currentUser().getName());
            entity.setCreatorId(currentUser().getId());
            entity.setCreateTime(LocalDateTime.now());
            entity.setStatus(1);
        } else {
            entity.setId(oldData.getId());
            entity.setRefId(oldData.getRefId());
            entity.setRefType(oldData.getRefType());
        }
        entity.setUpdator(currentUser().getName());
        entity.setUpdatorId(currentUser().getId());
        entity.setUpdateTime(LocalDateTime.now());
        return entity;
    }
    //endregion

    //region 校验用户 【private checkUser】

    /**
     * 校验用户
     *
     * @param userChange 传入的用户参数
     */
    private void checkUser(@NotNull UserChange userChange) throws BizException {
        //检验用户类型对商场商家数据的选择
        checkUserTypeAndMallIds(userChange.getUserType(), userChange.getMallIdList(), userChange.getShopIdList());
        //校验用户名
        checkName(userChange.getName(), userChange.getId());
        //商场层用户清空商家数据
        if (userChange.getUserType().isMallType()) {
            userChange.setShopIdList(new ArrayList<>());
        }
        //内部用户清空商场商家数据
        if (userChange.getUserType().isInnerUser()) {
            userChange.setGroupIdList(new ArrayList<>());
            userChange.setOrgIdList(new ArrayList<>());
            userChange.setMallIdList(new ArrayList<>());
            userChange.setShopIdList(new ArrayList<>());
        }
        //如果当前操作用户是运营用户  编辑用户是集团用户  将组织ID取个交集
        if ((currentUser().getUserType().equals(UserTypeEnum.OPERATION_USER.getCode())) && (userChange.getUserType().equals(UserTypeEnum.MALL_GROUP_USER))) {
            userChange.setOrgIdList(ListUtils.intersection(userChange.getOrgIdList(), currentUser().getOrgIdList()));
        }
        //查询商场名称
        if (userChange.getMallIdList() != null && !userChange.getMallIdList().isEmpty()) {
            var malls = mallService.getMallListByIds(userChange.getMallIdList());
            if (malls != null && !malls.isEmpty()) {
                var mallNames = malls.stream().map(MallSimpleDTO::getName).collect(Collectors.joining(","));
                userChange.setMallName(mallNames);
                var groupIds = malls.stream().map(MallSimpleDTO::getGroupId).distinct().collect(Collectors.toList());
                userChange.setGroupIdList(groupIds);
            }
        }
        //校验集团用户选择的集团数量
        if (userChange.getUserType().equals(UserTypeEnum.MALL_GROUP_USER) && userChange.getGroupIdList().size() != 1) {
            throw new BizException(ExceptionEnum.GROUP_MALL_USER_TYPE_CANNOT_SELECT_MULTIPLE_GROUP);
        }

        //查询商户名称
        if (userChange.getShopIdList() != null && !userChange.getShopIdList().isEmpty()) {
            var shops = shopService.getShopList(userChange.getShopIdList());
            if (shops != null && !shops.isEmpty()) {
                var shopNames = shops.stream().map(ShopSimpleDTO::getName).collect(Collectors.joining(","));
                userChange.setShopName(shopNames);
            }
        }
        //查询角色名称
        if (userChange.getRoleIds() != null && !userChange.getRoleIds().isEmpty()) {
            var roles = roleDao.getRoleByIds(userChange.getRoleIds());
            if (roles != null && !roles.isEmpty()) {
                var roleNames = roles.stream().map(Role::getName).collect(Collectors.joining(","));
                userChange.setRoleName(roleNames);
            }
        }
    }
    //endregion

    //region 用户类型校验 【private checkUserTypeAndMallIds】

    /**
     * 用户类型校验
     *
     * @param userType 用户类型
     * @param mallIds  商场id集合
     * @param shopIds  商户id集合s
     * @throws BizException 业务异常
     */
    private void checkUserTypeAndMallIds(UserTypeEnum userType, List<Long> mallIds, List<Long> shopIds) throws BizException {

        // 除内部用户外，都必需选择商场
        if (!userType.isInnerUser() && CollectionUtils.isEmpty(mallIds)) {
            throw new BizException(ExceptionEnum.ORG_SELECT_IS_EMPTY);
        }

        // 单商场用户不能选择多个商场
        if (UserTypeEnum.MALL_USER.equals(userType) && (CollectionUtils.isEmpty(mallIds) || mallIds.size() > 1)) {
            throw new BizException(ExceptionEnum.SINGLE_MALL_USER_TYPE_CANNOT_SELECT_MULTIPLE_MALL);
        }

        // 连锁商户用户不能选择多个商场
        if (UserTypeEnum.GROUP_SHOP_USER.equals(userType) && ((CollectionUtils.isEmpty(mallIds) || mallIds.size() > 1))) {
            throw new BizException(ExceptionEnum.GROUP_SHOP_USER_TYPE_CANNOT_SELECT_MULTIPLE_MALL);
        }

        if (UserTypeEnum.SHOP_USER.equals(userType)) {
            // 单商家用户不能选择多个商场
            if (CollectionUtils.isEmpty(mallIds) || mallIds.size() > 1) {
                throw new BizException(ExceptionEnum.SINGLE_SHOP_USER_TYPE_CANNOT_SELECT_MULTIPLE_MALL);
            }
            // 单商家用户不能选择多个商家
            if (CollectionUtils.isEmpty(shopIds) || shopIds.size() > 1) {
                throw new BizException(ExceptionEnum.SINGLE_SHOP_USER_TYPE_CANNOT_SELECT_MULTIPLE_SHOP);
            }
        }
    }
    //endregion

    //region 校验账户名是否能进行注册 【private checkName】

    /**
     * 校验账户名是否能进行注册
     *
     * @param name 账户名
     * @throws BizException 业务异常
     */
    private void checkName(String name, Long uid) throws BizException {
        if (name.isBlank()) {
            throw new BizException(ExceptionEnum.USER_NAME_IS_NULL);
        }
        if (uid == null && mpUserDao.nameExists(name)) {
            throw new BizException(ExceptionEnum.USER_NAME_EXIST);
        }
        if (uid != null && mpUserDao.nameExists(name, uid)) {
            throw new BizException(ExceptionEnum.USER_NAME_EXIST);
        }

    }
    //endregion

    //region 用户基础信息更新  【updateBasic】

    /**
     * 用户基础信息更新
     */
    public boolean updateBasic(UpdateUserBasicRequest request) throws BizException {
        CMSUser user = mpUserDao.getUserByID(request.getUserId());
        if (user == null) {
            throw new BizException(ExceptionEnum.USER_NOT_EXIST);
        }
        user.setNickName(request.getNickName());
        user.setAvatar(request.getAvatar());
        //更新用户
        return mpUserDao.updateUser(user);
    }
    //endregion

    //region 修改用户密码 【updatePassword】

    /**
     * 修改用户密码
     *
     * @param uid    用户ID
     * @param oldPwd 原来的用户密码
     * @param newPwd 新的密码
     */
    public boolean updatePassword(long uid, String oldPwd, String newPwd) throws BizException {
        if (oldPwd.equals(newPwd)) {
            throw new BizException(ExceptionEnum.PASSWORD_REPEAT);
        }
        var user = mpUserDao.getUserByIDAndPwd(uid, Md5Util.md5EncryptTo16(oldPwd));
        if (user == null) {
            throw new BizException(ExceptionEnum.OLD_PWD_ERROR);
        }

        String newPwdMd5 = Md5Util.md5EncryptTo16(newPwd);
        var passwordHistory = user.getPasswordHistory();
        if (passwordHistory == null) {
            passwordHistory = new ArrayList<>();
        }
        if (passwordHistory.contains(newPwdMd5)) {
            throw new BizException(ExceptionEnum.PASSWORD_REPEAT.getCode(), "新密码不能与之前六次密码重复");
        }
        if (passwordHistory.size() >= 6) {
            passwordHistory.remove(0);
        }
        passwordHistory.add(newPwdMd5);

        if (!mpUserDao.updatePassword(uid, Md5Util.md5EncryptTo16(newPwd), passwordHistory)) {
            throw new BizException(ExceptionEnum.UPDATE_PASSWORD_FAILED);
        }
        return true;
    }
    //endregion

    //region 修改用户激活状态 【updateIsActivation】

    /**
     * 修改用户激活状态
     *
     * @param userId       用户ID
     * @param isActivation 1：未激活，2：已激活
     */
    public Boolean updateIsActivation(long userId, int isActivation) {
        return mpUserDao.updateIsActivation(userId, isActivation);
    }
    //endregion

    //region 修改用户状态 【updateStatus】

    /**
     * 修改用户状态
     *
     * @param userId 用户ID
     * @param status 1正常  0冻结  只允许传1和0
     */
    public Boolean updateStatus(long userId, int status) throws BizException {
        if (status != 1 && status != 0) {
            throw new BizException(ExceptionEnum.STATUS_ERROR);
        }
        CMSUser user = mpUserDao.getEditUserByID(userId);
        if (user == null) {
            throw new BizException(ExceptionEnum.USER_NOT_EXIST);
        }
        if (!checkOptionPermission(OptionUserEnum.EDIT, user.getUserType(), user.getMallIdList())) {
            throw new BizException(ExceptionEnum.NO_OPTION_PERMISSION);
        }
        return mpUserDao.updateStatus(userId, status);
    }
    //endregion

    //region 删除用户 【deleteUser】

    /**
     * 删除用户
     *
     * @param userId 用户ID
     */
    public Boolean deleteUser(long userId) {
        CMSUser user = mpUserDao.getEditUserByID(userId);
        if (user == null) {
            throw new BizException(ExceptionEnum.USER_NOT_EXIST);
        }
        if (!checkOptionPermission(OptionUserEnum.EDIT, user.getUserType(), user.getMallIdList())) {
            throw new BizException(ExceptionEnum.NO_OPTION_PERMISSION);
        }
        return mpUserDao.deleteUser(userId);
    }
    //endregion

    //region 查询当前用户可访问的用户类型 【getAvailableUserTypes】

    /**
     * 查询当前用户可访问的用户类型
     */
    public List<UserTypeSimpleDTO> getAvailableUserTypes(boolean isOption) {
        List<UserTypeSimpleDTO> result = new ArrayList<>();
        UserTypeEnum currentUserType = UserTypeEnum.getEnum(currentUser().getUserType());
        List<UserTypeEnum> availableUserTypes = commonService.getAvailableUserTypes(currentUserType);
        if (isOption) {
            availableUserTypes = commonService.getAvailableOptionUserTypes(currentUserType);
        }
        for (UserTypeEnum userType : availableUserTypes) {
            result.add(new UserTypeSimpleDTO(userType.getCode(), userType.getDesc()));
        }
        return result;
    }
    //endregion

    /**
     * 批量开户
     *
     * @param request 开户请求
     * @return 开户数量
     */
    public int batchInsert(BatchInsertUserRequest request) throws BizException {
        if (request == null || request.getMallId() < 1 || request.getShopIds() == null || request.getShopIds().isEmpty() || request.getRoleIds() == null || request.getRoleIds().isEmpty()) {
            throw new BizException(ExceptionEnum.PARAM_ERROR);
        }
        var mall = mallService.getMallInfo(request.getMallId());
        if (mall == null) {
            throw new BizException(ExceptionEnum.MALL_NOT_EXIST);
        }
        var roleList = roleDao.getRoleByIds(request.getRoleIds());
        var shopList = shopService.getShopList(request.getShopIds());
        var openUserList = new ArrayList<OpenUser>();
        var guid = IDHelper.buildUUId32();
        var random = new Random();

        for (var shop : shopList) {
            //region OpenUser 赋值
            var openUser = new OpenUser();
            openUser.setGuid(guid);
            openUser.setMallId(mall.getId());
            openUser.setName(shop.getName());
            openUser.setUserName(((Long) shop.getId()).toString());
            openUser.setUserPwd(random.ints(100000, 999999).toString() + "a");
            //endregion
            //region CMSUser赋值
            var cmsUser = new CMSUser();
            cmsUser.setName(openUser.getUserName());
            cmsUser.setPassword(Md5Util.md5EncryptTo16(openUser.getUserPwd()));
            cmsUser.setNickName(shop.getName() + "管理员");
            cmsUser.setRealName(cmsUser.getNickName());
            cmsUser.setCity(mall.getCity());
            cmsUser.setCompany(shop.getName());
            cmsUser.setUserType(UserTypeEnum.SHOP_USER.getCode());
            cmsUser.getMallIdList().add(mall.getId());
            cmsUser.setMallName(mall.getName());
            cmsUser.getShopIdList().add(shop.getId());
            cmsUser.setShopName(shop.getName());
            cmsUser.setRoleIdList(request.getRoleIds());
            cmsUser.setRoleName(roleList.stream().map(Role::getName).collect(Collectors.joining(",")));
            cmsUser.getGroupIdList().add(mall.getGroupId());
            cmsUser.setStatus(1);
            cmsUser.setIsActivation(1);
            cmsUser.setCreatorId(currentUser().getId());
            cmsUser.setCreator(currentUser().getName());
            //endregion
            if (!mpUserDao.nameExists(openUser.getUserName())) {
                mpUserDao.addUser(cmsUser);
                openUser.setId(cmsUser.getId());
                openUserList.add(openUser);
            } else if (request.isRepeat()) {
                OpenShopUserInfo openUserInfo = openUserInfoDao.findAndInc(shop.getId(), shop.getMallId(), 1);
                var newName = cmsUser.getName() + openUserInfo.getOpenCount();
                cmsUser.setName(newName);
                mpUserDao.addUser(cmsUser);
                openUser.setId(cmsUser.getId());
                openUser.setUserName(newName);
                openUserList.add(openUser);
            }
        }

        if (openUserList.size() > 0) {
            openUserDao.insertOpenUsers(openUserList);
            return openUserList.size();
        } else {
            return 0;
        }
    }

    /**
     * 解绑授权码
     */
    public Boolean unbindAuthKey(Long userId) {
        return mpUserDao.unbindAuthKey(userId);
    }


    /**
     *
     * @param user
     */
}

