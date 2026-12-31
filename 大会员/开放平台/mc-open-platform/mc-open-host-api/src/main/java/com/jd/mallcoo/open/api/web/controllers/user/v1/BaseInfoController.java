package com.jd.mallcoo.open.api.web.controllers.user.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.user.model.*;
import com.jd.mallcoo.open.api.web.model.user.param.*;
import com.jd.mallcoo.open.api.web.service.user.UserService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.StringUtils;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 基础用户信息接口
 *
 * @author converted from C#
 */
@Api(tags = "基础用户信息接口")
@RestController
@RequestMapping("User/BaseInfo/v1")
public class BaseInfoController extends BaseController {

    @Autowired
    private UserService userService;

    /**
     * 获取用户信息接口[通过token]
     *
     * @param param 查询参数
     * @return 用户信息
     */
    @ApiOperation("获取用户信息接口[通过token]")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByToken")
    public APIResponse<GetUserByTokenModel> getUserByToken(@RequestBody @Validated GetUserByTokenParam param) {
        if (StringUtils.isEmpty(param.getUserToken())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }
        return userService.getUserByToken(param);
    }

    /**
     * 通过用户ID获取用户信息
     *
     * @param param 查询参数
     * @return 用户信息
     */
    @ApiOperation("通过用户ID获取用户信息")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByOpenUserID")
    public APIResponse<GetUserByOpenUserIDModel> getUserByOpenUserID(@RequestBody @Validated GetUserByOpenUserIDParam param) {
        if (StringUtils.isEmpty(param.getOpenUserID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }
        return userService.getUserByOpenUserID(param);
    }

    /**
     * 新增用户接口
     *
     * @param param 新增用户参数
     * @return OpenUserID
     */
    @ApiOperation("新增用户接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Add")
    public APIResponse<String> addUser(@RequestBody @Validated AddUserParam param) {
        return userService.addUser(param);
    }

    /**
     * 通过手机号给会员打标签
     *
     * @param param 打标签参数
     * @return 处理结果
     */
    @ApiOperation("通过手机号给会员打标签")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/AddTag")
    public APIResponse<Void> addMemberTag(@RequestBody @Validated AddMemberTagParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }
        if (StringUtils.isEmpty(param.getMobile())
                || param.getTagIDList() == null || param.getTagIDList().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }
        return userService.addMemberTag(param);
    }

    /**
     * 通过手机号删除会员标签
     *
     * @param param 删除标签参数
     * @return 处理结果
     */
    @ApiOperation("通过手机号删除会员标签")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/DelTag")
    public APIResponse<Void> deleteMemberTag(@RequestBody @Validated AddMemberTagParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }
        if (StringUtils.isEmpty(param.getMobile())
                || param.getTagIDList() == null || param.getTagIDList().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }
        return userService.deleteMemberTag(param);
    }

    /**
     * 通过微信OpenID获取用户信息
     *
     * @param param 查询参数
     * @return 用户信息
     */
    @ApiOperation("通过微信OpenID获取用户信息")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByWXOpenID")
    public APIResponse<GetUserByWXOpenIDModel> getUserByWXOpenID(@RequestBody @Validated GetUserByWXOpenIDParam param) {
        if (StringUtils.isEmpty(param.getWXOpenID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }
        return userService.getUserByWXOpenID(param);
    }

    /**
     * 通过支付宝id获取用户信息
     *
     * @param param 查询参数
     * @return 用户信息
     */
    @ApiOperation("通过支付宝id获取用户信息")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByAliUserID")
    public APIResponse<GetUserByAliUserIDModel> getUserByAliUserID(@RequestBody @Validated GetUserByAliUserIDParam param) {
        if (StringUtils.isEmpty(param.getAliUserID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }
        return userService.getUserByAliUserID(param);
    }
}
