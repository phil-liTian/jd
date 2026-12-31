package com.jd.mallcoo.mp.user.pmsn.web.controllers;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.CurrentUserLoginLogPagerQueryRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.LoginLogPagerQueryRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.LoginLogDTO;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionList;
import com.jd.mallcoo.mp.user.pmsn.core.service.LoginLogService;
import com.jd.mallcoo.mp.user.pojo.LoginLog;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 登录日志控制器
 *
 * @author damon
 * @date 2020-08-14
 */
@RestController
@RequestMapping("/loginLog")
public class LoginLogController {

    @Autowired
    private LoginLogService loginLogService;

    /**
     * 分页查询登录日志集合
     *
     * @param request 查询登录日志集合请求类
     * @return
     */
    @PostMapping("/list")
    @CheckPermission(value = {PermissionList.LoginLogList})
    public Pager<LoginLogDTO> loginLogs(@RequestBody @Validated LoginLogPagerQueryRequest request) {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        if (user.getUserType().equals(UserTypeEnum.SHOP_USER.getCode())) {
            throw new BizException(ExceptionEnum.NO_PERMISSION);
        }
        Pager<LoginLog> loginLogs = loginLogService.listLoginLogs(request.getMallId(),
                request.getUserId(), request.getUserName(), request.getLogType(),
                request.getStartTime(), request.getEndTime(),
                request.getPageIndex(), request.getPageSize());

        List<LoginLogDTO> data = ModelConverter.toVos(loginLogs.getData(), LoginLogDTO.class);
        return new Pager<>(request.getPageIndex(), request.getPageSize(), loginLogs.getTotalCount(), data);
    }

    /**
     * 分页查询当前登录用户的登录日志集合
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/listCurrentUser")
    public Pager<LoginLogDTO> currentUserLoginLogs(@RequestBody @Validated CurrentUserLoginLogPagerQueryRequest request) {
        long currentUserId = AuthContextUtil.getCurrentUser().getId();
        Pager<LoginLog> loginLogs = loginLogService.listLoginLogs(0L,currentUserId,
                null,null,
                request.getStartTime(), request.getEndTime(),
                request.getPageIndex(), request.getPageSize());

        List<LoginLogDTO> data = ModelConverter.toVos(loginLogs.getData(), LoginLogDTO.class);
        return new Pager<>(request.getPageIndex(), request.getPageSize(), loginLogs.getTotalCount(), data);
    }
}
