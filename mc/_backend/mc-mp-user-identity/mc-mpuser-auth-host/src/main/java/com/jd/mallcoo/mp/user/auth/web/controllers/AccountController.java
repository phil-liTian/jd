package com.jd.mallcoo.mp.user.auth.web.controllers;

import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.contract.passport.user.CreateUserRequest;
import com.jd.mallcoo.mp.user.domain.UserChange;
import com.jd.mallcoo.mp.user.enums.PayTypeEnum;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;

import com.jd.mallcoo.mp.user.pojo.CMSUser;
import com.jd.mallcoo.mp.user.service.RoleService;
import com.jd.mallcoo.mp.user.service.UserService;
import com.jd.mallcoo.pms.contract.utils.BizResultBuilder;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.Collections;
import java.util.List;

@RestController
@RequestMapping({"/account"})
public class AccountController {
    @Autowired
    private UserService userService;
    @Autowired
    private RoleService roleService;

    /**
     * 新增用户
     *
     * @param request 开设账号参数
     */
    @PostMapping("/add")
    public BizResult<Long> addUser(@RequestBody @Validated CreateUserRequest request) throws BizException {
        //获取固定角色id
        List<Long> roleIds = roleService.getRoleIdsByRoleName();
        List<String> roleNames = roleService.getRoleNames(roleIds);
        Long mallId = request.getMallId();
        String companyName = request.getMallName();
        String userName = mallId+"admin";
        String password = mallId+"@Admin";

        CMSUser userByName = userService.getUserByName(userName, Boolean.TRUE);
        if (userByName != null) {
            return BizResultBuilder.Success(userByName.getId());
        }

        UserChange userInsert = new UserChange();
        userInsert.setName(userName);
        userInsert.setPassword(password);
        userInsert.setUserType(UserTypeEnum.MALL_USER);
        userInsert.setCompany(companyName);
        userInsert.setRoleIds(roleIds);
        userInsert.setRoleName(String.join(",", roleNames));
        userInsert.setMallIdList(Collections.singletonList(mallId));
        userInsert.setPayType(PayTypeEnum.UN_PAID);

        Long userId = userService.addUser(userInsert);
        return BizResultBuilder.Success(userId);
    }
}
