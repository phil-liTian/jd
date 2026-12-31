package com.jd.mallcoo.open.api.web.controllers.user.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.model.user.param.*;
import com.jd.mallcoo.open.api.web.model.user.model.*;
import com.jd.mallcoo.open.api.web.service.user.UserService;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.StringUtils;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

/**
 * 用户高级信息接口
 *
 * @author converted from C#
 */
@Api(tags = "用户高级信息接口")
@RestController
@RequestMapping("/User/AdvancedInfo/v1")
public class AdvancedInfoController extends BaseController {

    @Autowired
    private UserService userService;

    /**
     * 通过Token获取会员信息接口
     */
    @ApiOperation("通过Token获取会员信息接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByToken")
    public ResultVO<GetMemberByTokenModel> getMemberByToken(@RequestBody @Validated GetMemberByTokenParam param) {
        if (StringUtils.isEmpty(param.getUserToken())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.getMemberByToken(param);
    }

    /**
     * 通过会员卡号获取会员信息接口
     */
    @ApiOperation("通过会员卡号获取会员信息接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByMallCardNo")
    public ResultVO<GetMemberByCardNoModel> getMemberByMallCardNo(@RequestBody @Validated GetMemberByCardNoParam param) {
        if (StringUtils.isEmpty(param.getMallCardNo())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.getMemberByMallCardNo(param);
    }

    /**
     * 通过手机号获取会员信息接口
     */
    @ApiOperation("通过手机号获取会员信息接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByMobile")
    public ResultVO<GetMemberByMobileModel> getMemberByMobile(@RequestBody @Validated GetMemberByMobileParam param) {
        if (StringUtils.isEmpty(param.getMobile())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.getMemberByMobile(param);
    }

    /**
     * 通过OpenUserID获取会员信息接口
     */
    @ApiOperation("通过OpenUserID获取会员信息接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByOpenUserID")
    public ResultVO<GetGetMemberByOpenUserIDModel> getGetMemberByOpenUserID(@RequestBody @Validated GetGetMemberByOpenUserIDParam param) {
        if (StringUtils.isEmpty(param.getOpenUserID())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.getMemberByOpenUserID(param);
    }

    /**
     * 根据会员ID更新会员状态
     */
    @ApiOperation("根据会员ID更新会员状态")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/UpdateStatus/ByThirdPartyCardID")
    public ResultVO<Void> updateStatusByThirdPartyCardID(@RequestBody @Validated UpdateMemberStatusParam param) {
        if (StringUtils.isEmpty(param.getThirdPartyCardID())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.updateStatusByThirdPartyCardID(param);
    }

    /**
     * 根据会员ID更新会员信息
     */
    @ApiOperation("根据会员ID更新会员信息")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Update/ByThirdPartyCardID")
    public ResultVO<Void> updateByThirdPartyCardID(@RequestBody @Validated UpdateMemberInfoParam param) {
        if (StringUtils.isEmpty(param.getThirdPartyCardID())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        if (param.getUpdateDic() == null) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.updateMemberInfoByThirdPartyCardID(param);
    }

    /**
     * 会员等级变更通知接口
     */
    @ApiOperation("会员等级变更通知接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/UpdateGrade/Inform")
    public ResultVO<Void> updateGradeInform(@RequestBody @Validated UpdateGradeInformParam param) {
        if (StringUtils.isEmpty(param.getThirdPartyCardID()) ||
            StringUtils.isEmpty(param.getBeforeCardCode()) ||
            StringUtils.isEmpty(param.getAfterCardCode())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        if (param.getChangeType() != 0 && param.getChangeType() != 1) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.updateGradeInform(param);
    }

    /**
     * 通过会员卡号或手机号变更会员等级
     */
    @ApiOperation("通过会员卡号或手机号变更会员等级")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/UpdateGrade/ByMobile")
    public ResultVO<Void> updateByMallCardNoOrMobile(@RequestBody @Validated UpdateMemberGradeInfoParam param) {
        if (StringUtils.isEmpty(param.getMallCardNo()) && StringUtils.isEmpty(param.getMobile())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        if (StringUtils.isEmpty(param.getCardCode()) && param.getMallCardTypeID() <= 0) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.updateMemberGrade(param);
    }

    /**
     * 判断是否本应用引导开卡
     */
    @ApiOperation("判断是否本应用引导开卡")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Check/IsDevTrans")
    public ResultVO<CheckIsDevTransModel> checkIsDevTrans(@RequestBody @Validated CheckIsDevTransParam param) {
        if (StringUtils.isEmpty(param.getMallCardNo()) && StringUtils.isEmpty(param.getMobile())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.checkIsDevTrans(param);
    }

    /**
     * 通过微信OpenID获取会员信息接口
     */
    @ApiOperation("通过微信OpenID获取会员信息接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByWXOpenID")
    public ResultVO<GetMemberByWXOpenIDModel> getMemberByWXOpenID(@RequestBody @Validated GetMemberByWXOpenIDParam param) {
        if (StringUtils.isEmpty(param.getWXOpenID())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.getMemberByWXOpenID(param);
    }

    /**
     * 通过支付宝ID获取会员信息接口
     */
    @ApiOperation("通过支付宝ID获取会员信息接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/ByAliUserID")
    public ResultVO<GetMemberByAliUserIDModel> getMemberByAliUserID(@RequestBody @Validated GetMemberByAliUserIDParam param) {
        if (StringUtils.isEmpty(param.getAliUserID())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.getMemberByAliUserID(param);
    }

    /**
     * 线下系统会员信息变更通知接口
     */
    @ApiOperation("线下系统会员信息变更通知接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Update/Notice")
    public ResultVO<Void> updateNotice(@RequestBody @Validated UpdateNoticeParam param) {
        if (StringUtils.isEmpty(param.getThirdPartyCardID()) && StringUtils.isEmpty(param.getMobile())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.updateNotice(param);
    }

    /**
     * 通过手机号获取用户资料接口
     */
    @ApiOperation("通过手机号获取用户资料接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetMemberInfo/ByMobile")
    public ResultVO<GetMemberInfoByMobileModel> getMemberInfoByMobile(@RequestBody @Validated GetMemberInfoByMobileParam param) {
        if (StringUtils.isEmpty(param.getMobile())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.getMemberInfoByMobile(param);
    }

    /**
     * 根据手机号更新会员信息
     */
    @ApiOperation("根据手机号更新会员信息")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Update/ByMobile")
    public ResultVO<Void> updateByMobile(@RequestBody @Validated UpdateMemberInfoByMobileParam param) {
        if (StringUtils.isEmpty(param.getMobile())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        if (StringUtils.isEmpty(param.getUserInfo())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.updateMemberInfoByMobile(param);
    }

    /**
     * 根据第三方CRM关联ID更新会员手机号
     */
    @ApiOperation("根据第三方CRM关联ID更新会员手机号")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/ChangeOnlineUserMobile")
    public ResultVO<Void> changeOnlineUserMobile(@RequestBody @Validated ChangeOnlineUserMobileParam param) {
        if (StringUtils.isEmpty(param.getMobile()) ||
            StringUtils.isEmpty(param.getOldMobile()) ||
            StringUtils.isEmpty(param.getRefID())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.changeOnlineUserMobile(param);
    }

    /**
     * 会员注册
     */
    @ApiOperation("会员注册")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/AddMallCard")
    public ResultVO<Void> registerMember(@RequestBody @Validated RegisterMemberParam param) {
        if (StringUtils.isEmpty(param.getMobile()) ||
            StringUtils.isEmpty(param.getCardNo()) ||
            StringUtils.isEmpty(param.getCardTypeId()) ||
            StringUtils.isEmpty(param.getCardTypeTitle())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.registerMember(param);
    }

    /**
     * 修改用户资料
     */
    @ApiOperation("修改用户资料")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/ChangeUserInfo")
    public ResultVO<Void> updateUserInfo(@RequestBody @Validated UpdateUserInfoParam param) {
        if (StringUtils.isEmpty(param.getMobile())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.updateUserInfo(param);
    }

    /**
     * 修改用户状态
     */
    @ApiOperation("修改用户状态")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/ChangeUserStatus")
    public ResultVO<Void> changeUserStatus(@RequestBody @Validated ChangeUserStatusParam param) {
        if (StringUtils.isEmpty(param.getMobile()) || StringUtils.isEmpty(param.getRefID())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.changeUserStatus(param);
    }

    /**
     * 修改会员状态
     */
    @ApiOperation("修改会员状态")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/ChangeMallCardStatus")
    public ResultVO<Void> changeMallCardStatus(@RequestBody @Validated ChangeMallCardStatusParam param) {
        if ((StringUtils.isEmpty(param.getMobile()) && StringUtils.isEmpty(param.getCardNo())) ||
                StringUtils.isEmpty(param.getRefID())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.changeMallCardStatus(param);
    }

    /**
     * 手机号变更
     */
    @ApiOperation("手机号变更")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/ChangeUserMobile")
    public ResultVO<Void> changeMobile(@RequestBody @Validated ChangeOnlineUserMobileParam param) {
        if (StringUtils.isEmpty(param.getMobile()) ||
            StringUtils.isEmpty(param.getOldMobile()) ||
            StringUtils.isEmpty(param.getRefID())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.changeUserMobile(param);
    }

    /**
     * 修改用户风险类型（修改用户黑白名单）
     */
    @ApiOperation("修改用户风险类型（修改用户黑白名单）")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/ChangeUserRisk")
    public ResultVO<Void> changeUserRisk(@RequestBody @Validated ChangeUserRiskParam param) {
        if (StringUtils.isEmpty(param.getMobile()) || StringUtils.isEmpty(param.getRefID())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.changeUserRisk(param);
    }

    /**
     * 会员保级事件
     */
    @ApiOperation("会员保级事件")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/MallCardGradeRetain")
    public ResultVO<Void> mallCardGradeRetain(@RequestBody @Validated MallCardGradeRetainParam param) {
        if (StringUtils.isEmpty(param.getRefID())) {
            return vo(ClientCode.PARAMS_ERROR);
        }
        return userService.mallCardGradeRetain(param);
    }

    /**
     * 构建ResultVO
     */
    private static <T> ResultVO<T> vo(ClientCode code) {
        return new ResultVO<>(code.getCode(), code.getDescription());
    }
}
