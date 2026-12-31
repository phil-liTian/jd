package com.jd.mallcoo.open.api.web.controllers.user.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.user.param.*;
import com.jd.mallcoo.open.api.web.model.user.model.*;
import com.jd.mallcoo.open.api.web.service.user.*;
import com.jd.mallcoo.open.api.web.service.oauth.OAuthServiceV2;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.StringUtils;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * 用户积分管理接口
 *
 * @author converted from C#
 */
@Api(tags = "用户积分管理接口")
@RestController
@RequestMapping("/User/Score/v1")
public class ScoreController extends BaseController {

    @Autowired
    private UserService userService;

    @Autowired
    private OAuthServiceV2 oauthService;

    @Autowired
    private AuthorityService authService;

    @Autowired
    private com.jd.mallcoo.open.api.web.service.shop.ShopService shopService;

    /**
     * 根据用户ID扣除会员积分接口
     *
     * @param param 扣除积分参数
     * @return 处理结果
     */
    @ApiOperation("根据用户ID扣除会员积分接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Subtract/ByOpenUserID")
    public APIResponse<Void> subtractByOpenUserID(@RequestBody @Validated SubtractByOpenUserIDParam param) {
        // 参数校验
        if (StringUtils.isEmpty(param.getOpenUserId()) ||
            StringUtils.isEmpty(param.getTransID()) ||
            param.getScore() == null || param.getScore() < 1 ||
            !com.jd.mallcoo.open.api.web.enums.ScoreEvent.isDefined(param.getScoreEvent())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 查询用户是否存在
        var ou = oauthService.getOpenUserByOpenUserID(param.getOpenUserId()).join();
        if (ou == null) {
            return ResponseBuilder.create(ClientCode.USER_IS_NULL);
        }

        // 如果传入了UserToken，校验Token正确性并验证与OpenUserId匹配
        if (!StringUtils.isEmpty(param.getUserToken())) {
            var checkResult = authService.checkToken(param.getUserToken());
            if (checkResult.getCode() != ClientCode.SUCCESS.getCode()) {
                APIResponse<Void> result = new APIResponse<>();
                result.setCode(checkResult.getCode());
                result.setMessage(checkResult.getMessage());
                return result;
            }

            if (!ou.getUserID().equals(checkResult.getData().getUserID())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, ClientCode.PARAMS_ERROR.getDescription() + ",Token与OpenUserId不匹配");
            }
        }

        return userService.subtractScoreByOpenUserID(param, basicInfo, ou);
    }

    /**
     * 根据用户ID增加会员积分接口
     *
     * @param param 增加积分参数
     * @return 处理结果
     */
    @ApiOperation("根据用户ID增加会员积分接口")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Plus/ByOpenUserID")
    public APIResponse<Void> plusByOpenUserID(@RequestBody @Validated PlusByOpenUserIDParam param) {
        // 参数校验
        if (StringUtils.isEmpty(param.getOpenUserId()) ||
            StringUtils.isEmpty(param.getTransID()) ||
            param.getScore() == null || param.getScore() < 1 ||
            !com.jd.mallcoo.open.api.web.enums.ScoreEvent.isDefined(param.getScoreEvent())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 查询用户是否存在
        var ou = oauthService.getOpenUserByOpenUserID(param.getOpenUserId()).join();
        if (ou == null) {
            return ResponseBuilder.create(ClientCode.USER_IS_NULL);
        }

        // 如果传入了UserToken，校验Token正确性并验证与OpenUserId匹配
        if (!StringUtils.isEmpty(param.getUserToken())) {
            var checkResult = authService.checkToken(param.getUserToken());
            if (checkResult.getCode() != ClientCode.SUCCESS.getCode()) {
                APIResponse<Void> result = new APIResponse<>();
                result.setCode(checkResult.getCode());
                result.setMessage(checkResult.getMessage());
                return result;
            }

            if (!ou.getUserID().equals(checkResult.getData().getUserID())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, ClientCode.PARAMS_ERROR.getDescription() + ",Token与OpenUserId不匹配");
            }
        }

        return userService.plusScoreByOpenUserID(param, basicInfo, ou);
    }

    /**
     * 根据手机号消费增加积分
     *
     * @param param 消费积分参数
     * @return 消费积分结果
     */
    @ApiOperation("根据手机号消费增加积分")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Consume/Plus/ByMobile")
    public APIResponse<ConsumeScoreByMobileModel> consumePlusByMobile(@RequestBody @Validated PlusConsumeScoreParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isEmpty(param.getMobile()) ||
            param.getAmount() == null || param.getAmount() <= 0 ||
            param.getTradeTime() == null ||
            (param.getMcShopID() == null && StringUtils.isEmpty(param.getCrmShopID()) && StringUtils.isEmpty(param.getDevShopID()))) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 获取商户ID
        Long sid = shopService.getShopID(basicInfo.getMallID(), param.getMcShopID(), param.getCrmShopID(), param.getDevShopID(), basicInfo.getDevID());
        if (sid == 0 && StringUtils.isEmpty(param.getCrmShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常：未找到相关商家");
        }

        param.setMcShopID(sid);

        return userService.consumePlusByMobile(basicInfo.getMallID(), param, "Consume/Plus/ByMobile", basicInfo.getAppID());
    }

    /**
     * 根据卡号消费增加积分
     *
     * @param param 消费积分参数
     * @return 消费积分结果
     */
    @ApiOperation("根据卡号消费增加积分")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Consume/Plus/ByMallCardNo")
    public APIResponse<ConsumeScoreByCardNoModel> consumePlusByMallCardNo(@RequestBody @Validated PlusConsumeScoreParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isEmpty(param.getMallCardNo()) ||
            param.getAmount() == null || param.getAmount() <= 0 ||
            param.getTradeTime() == null ||
            (param.getMcShopID() == null && StringUtils.isEmpty(param.getCrmShopID()) && StringUtils.isEmpty(param.getDevShopID()))) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 获取商户ID
        Long sid = shopService.getShopID(basicInfo.getMallID(), param.getMcShopID(), param.getCrmShopID(), param.getDevShopID(), basicInfo.getDevID());
        if (sid == 0 && StringUtils.isEmpty(param.getCrmShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常：未找到相关商家");
        }

        param.setMcShopID(sid);

        return userService.consumePlusByCardNo(basicInfo.getMallID(), param, "Consume/Plus/ByMallCardNo", basicInfo.getAppID());
    }

    /**
     * 根据手机号获取会员积分明细列表
     *
     * @param param 查询参数
     * @return 积分明细
     */
    @ApiOperation("根据手机号获取会员积分明细列表")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/Records/ByMobile")
    public APIResponse<GetScoreRecordModel> getRecordsByMobile(@RequestBody @Validated GetScoreRecordByMobileParam param) {
        if (StringUtils.isEmpty(param.getMobile()) || StringUtils.isEmpty(param.getVCode())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return userService.getScoreRecords(basicInfo.getAppID(), basicInfo.getMallID(), param);
    }

    /**
     * 积分抵线下消费-通过手机号扣减积分
     *
     * @param param 扣减积分参数
     * @return 处理结果
     */
    @ApiOperation("积分抵线下消费-通过手机号扣减积分")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Consume/Subtract/ByMobile")
    public APIResponse<Void> consumeSubtractByMobile(@RequestBody @Validated SubtractConsumeScoreParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isEmpty(param.getMobile()) ||
            param.getScore() <= 0 ||
            param.getSubtractTime() == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getDeduction() != 1 && param.getDeduction() != 2) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 扣减方为商户，但是没有传入商户时
        if (param.getDeduction() == 2 &&
            param.getMcShopID() == null &&
            StringUtils.isEmpty(param.getCrmShopID()) &&
            StringUtils.isEmpty(param.getDevShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 扣减方为商户
        if (param.getDeduction() == 2) {
            var sid = shopService.getShopID(basicInfo.getMallID(), param.getMcShopID(), param.getCrmShopID(), param.getDevShopID(), basicInfo.getDevID());
            if (sid == 0 && StringUtils.isEmpty(param.getCrmShopID())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常：未找到相关商家");
            }
            param.setMcShopID(sid);
        }

        return userService.consumeSubtractByMobile(basicInfo.getMallID(), param, "Consume/Subtract/ByMobile", basicInfo.getAppID());
    }

    /**
     * 积分抵线下消费-通过会员卡号扣减积分
     *
     * @param param 扣减积分参数
     * @return 处理结果
     */
    @ApiOperation("积分抵线下消费-通过会员卡号扣减积分")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Consume/Subtract/ByMallCardNo")
    public APIResponse<Void> consumeSubtractByMallCardNo(@RequestBody @Validated SubtractConsumeScoreParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isEmpty(param.getMallCardNo()) ||
            param.getScore() <= 0 ||
            param.getSubtractTime() == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getDeduction() != 1 && param.getDeduction() != 2) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 扣减方为商户，但是没有传入商户时
        if (param.getDeduction() == 2 &&
            param.getMcShopID() == null &&
            StringUtils.isEmpty(param.getCrmShopID()) &&
            StringUtils.isEmpty(param.getDevShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 扣减方为商户
        if (param.getDeduction() == 2) {
            var sid = shopService.getShopID(basicInfo.getMallID(), param.getMcShopID(), param.getCrmShopID(), param.getDevShopID(), basicInfo.getDevID());
            if (sid == 0 && StringUtils.isEmpty(param.getCrmShopID())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常：未找到相关商家");
            }
            param.setMcShopID(sid);
        }

        return userService.consumeSubtractByMallCardNo(basicInfo.getMallID(), param, "Consume/Subtract/ByMallCardNo", basicInfo.getAppID());
    }

    /**
     * 积分抵线下消费-查询扣减是否成功
     *
     * @param param 查询参数
     * @return 处理结果
     */
    @ApiOperation("查询商场/商户的积分扣减记录")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Check/ByTransID")
    public APIResponse<Void> checkByTransID(@RequestBody @Validated SubtractConsumeScoreCheckParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        return userService.getDeductScoreCheck(param, getBasicInfo());
    }

    /**
     * 积分抵线下消费-查询扣减积分记录
     *
     * @param param 查询参数
     * @return 扣减记录列表
     */
    @ApiOperation("查询商场/商户的积分扣减记录")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/DeductScoreRecord")
    public APIResponse<List<GetDeductScoreRecordModel>> getDeductScoreRecord(@RequestBody @Validated GetDeductScoreRecordParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        return userService.getDeductScoreRecord(param, getBasicInfo());
    }

    /**
     * 根据手机号增加会员积分
     *
     * @param param 增加积分参数
     * @return 处理结果
     */
    @ApiOperation("根据手机号增加会员积分")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Plus/ByMobile")
    public APIResponse<Void> plusByMobile(@RequestBody @Validated PlusBonusByMobileParam param) {
        if (StringUtils.isEmpty(param.getMobile()) ||
            StringUtils.isEmpty(param.getTransID()) ||
            param.getScore() < 1) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return userService.plusScoreByMobile(param, basicInfo);
    }

    /**
     * 根据手机号扣减会员积分
     *
     * @param param 扣减积分参数
     * @return 处理结果
     */
    @ApiOperation("根据手机号扣减会员积分")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Subtract/ByMobile")
    public APIResponse<Void> subtractByMobile(@RequestBody @Validated SubtractBonusByMobileParam param) {
        if (StringUtils.isEmpty(param.getMobile()) ||
            StringUtils.isEmpty(param.getTransID()) ||
            param.getScore() < 1) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return userService.subtractScoreByMobile(param, basicInfo);
    }

    /**
     * 根据手机号回滚会员积分
     *
     * @param param 回滚积分参数
     * @return 处理结果
     */
    @ApiOperation("根据手机号回滚会员积分")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Revoke/ByMobile")
    public APIResponse<Void> revokeByMobile(@RequestBody @Validated RevokeBonusByMobileParam param) {
        if (StringUtils.isEmpty(param.getMobile()) ||
            StringUtils.isEmpty(param.getTransID()) ||
            StringUtils.isEmpty(param.getReturnTransID()) ||
            param.getScore() == 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return userService.revokeScoreByMobile(param, basicInfo);
    }

    /**
     * 根据会员卡号增加会员积分
     *
     * @param param 增加积分参数
     * @return 处理结果
     */
    @ApiOperation("根据会员卡号增加会员积分")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Plus/ByCardNo")
    public APIResponse<Void> plusByCardNo(@RequestBody @Validated PlusBonusByCardNoParam param) {
        if (StringUtils.isEmpty(param.getCardNo()) ||
            StringUtils.isEmpty(param.getTransID()) ||
            param.getScore() < 1) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return userService.plusScoreByCardNo(param, basicInfo);
    }

    /**
     * 根据会员卡号扣减会员积分
     *
     * @param param 扣减积分参数
     * @return 处理结果
     */
    @ApiOperation("根据会员卡号扣减会员积分")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Subtract/ByCardNo")
    public APIResponse<Void> subtractByCardNo(@RequestBody @Validated SubtractBonusByCardNoParam param) {
        if (StringUtils.isEmpty(param.getCardNo()) ||
            StringUtils.isEmpty(param.getTransID()) ||
            param.getScore() < 1) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return userService.subtractScoreByCardNo(param, basicInfo);
    }

    /**
     * 根据会员卡号回滚会员积分
     *
     * @param param 回滚积分参数
     * @return 处理结果
     */
    @ApiOperation("根据会员卡号回滚会员积分")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Revoke/ByCardNo")
    public APIResponse<Void> revokeByCardNo(@RequestBody @Validated RevokeBonusByCardNoParam param) {
        if (StringUtils.isEmpty(param.getCardNo()) ||
            StringUtils.isEmpty(param.getTransID()) ||
            StringUtils.isEmpty(param.getReturnTransID()) ||
            param.getScore() == 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return userService.revokeScoreByCardNo(param, basicInfo);
    }
}
