package com.jd.mallcoo.open.api.web.controllers.user.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.user.param.*;
import com.jd.mallcoo.open.api.web.model.user.model.*;
import com.jd.mallcoo.open.api.web.service.user.VipService;
import com.jd.mallcoo.open.api.web.service.oauth.OAuthServiceV2;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

/**
 * 付费会员信息接口
 *
 * @author converted from C#
 */
@Api(tags = "付费会员信息接口")
@RestController
@RequestMapping("/User/Vip/V1")
public class VipController extends BaseController {

    @Autowired
    private VipService vipService;

    @Autowired
    private OAuthServiceV2 oauthService;

    /**
     * 根据手机号/会员卡号查询付费会员身份接口
     *
     * @param param 查询参数
     * @return 付费会员信息
     */
    @ApiOperation("根据手机号/会员卡号查询付费会员身份接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByMobileOrCardNo")
    public APIResponse<GetVipByMobileOrCardModel> getByMobileOrCardNo(@RequestBody @Validated GetVipByMobileOrCardParam param) {
        // 参数判断
        if (param == null || (param.getMobile() == null && param.getMallCardNo() == null)) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        // BasicInfo basicInfo = getBasicInfo();
        // if (basicInfo == null) {
        //     return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        // }

        // 调用Service
        return vipService.getVipInfoByMobileOrCard(param);
    }

    /**
     * 根据开放平台用户ID查询付费会员信息
     *
     * @param param 查询参数
     * @return 付费会员信息
     */
    @ApiOperation("根据开放平台用户ID查询付费会员信息")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByOpenUserID")
    public APIResponse<GetVipByOpenUserIDModel> getByOpenUserID(@RequestBody @Validated GetVipByOpenUserIDParam param) {
        // 参数判断
        if (param == null || param.getOpenUserID() == null || param.getOpenUserID().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        // BasicInfo basicInfo = getBasicInfo();
        // if (basicInfo == null) {
        //     return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        // }

        // 调用方法
        return vipService.getByOpenUserID(param);
    }

    /**
     * 根据开放平台用户ID传入付费会员权益发放记录
     *
     * @param param 权益发放参数
     * @return 处理结果
     */
    @ApiOperation("根据开放平台用户ID传入付费会员权益发放记录")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/UploadRight/ByOpenUserID")
    public APIResponse<Void> uploadRightByOpenUserID(@RequestBody @Validated UploadRightByOpenUserIDParam param) {
        // 参数判断
        if (param == null ||
            param.getTransID() == null || param.getTransID().isEmpty() ||
            param.getOpenUserID() == null || param.getOpenUserID().isEmpty() ||
            param.getPrivilegeID() < 1 ||
            param.getGrantTime() == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        // BasicInfo basicInfo = getBasicInfo();
        // if (basicInfo == null) {
        //     return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        // }

        // 调用上传记录方法
        return vipService.uploadRightByOpenUserID(param);
    }

    /**
     * 根据手机号或者会员卡号传入付费会员权益发放记录
     *
     * @param param 权益发放参数
     * @return 处理结果
     */
    @ApiOperation("根据手机号或者会员卡号传入付费会员权益发放记录")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/UploadRight/ByMobileOrCardNo")
    public APIResponse<Void> uploadRightByMobileOrCardNo(@RequestBody @Validated UploadRightByMobileOrCardNoParam param) {
        // 参数判断
        if (param == null ||
            param.getTransID() == null || param.getTransID().isEmpty() ||
            param.getPrivilegeID() < 1 ||
            param.getGrantTime() == null ||
            (param.getMobile() == null && param.getMallCardNo() == null)) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        // BasicInfo basicInfo = getBasicInfo();
        // if (basicInfo == null) {
        //     return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        // }

        // 调用上传记录方法
        return vipService.uploadRightByMobileOrCardNo(param);
    }
}
