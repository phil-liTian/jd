package com.jd.mallcoo.open.api.web.controllers.message.v1;

import com.jd.mallcoo.open.api.web.client.message.MessageApiClient;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.client.message.request.MemberChangeGradeRequest;
import com.jd.mallcoo.open.api.web.client.message.request.MemberDownGradeRequest;
import com.jd.mallcoo.open.api.web.client.message.request.MemberUpGradeRequest;
import com.jd.mallcoo.open.api.web.client.user.UserApi;
import com.jd.mallcoo.open.api.web.client.user.request.MallCardGetRequest;
import com.jd.mallcoo.open.api.web.client.user.response.MallCardModel;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.message.ChangeGradeParam;
import com.jd.mallcoo.open.api.web.model.message.GradeDownParam;
import com.jd.mallcoo.open.api.web.model.message.GradeUpParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 会员消息推送控制器
 */
@Api(tags = "会员消息推送接口")
@RestController
@RequestMapping("Message/Member/V1")
public class MemberController extends BaseController {

    @Autowired
    private MessageApiClient messageApiClient;

    @Autowired
    private UserApi userApiClient;

    /**
     * 会员等级变更 单日100
     *
     * @param param 等级变更参数
     * @return 响应结果
     */
    @ApiOperation("会员等级变更")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/ChangeGrade")
    public APIResponse<Void> changeGrade(@RequestBody ChangeGradeParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        try {
            // 获取用户ID
            Long userId = getUserId(basicInfo.getMallID(), param.getMobile(), param.getMallCardNo());
            if (userId == null) {
                return ResponseBuilder.create(ClientCode.NOT_MEMBER);
            }

            MemberChangeGradeRequest request = new MemberChangeGradeRequest();
            request.setMallId(basicInfo.getMallID());
            request.setUserId(userId);
            request.setCurrentGrade(param.getCurrentGrade());
            request.setOriginalGrade(param.getOriginalGrade());
            request.setChangeTime(param.getChangeTime());

            messageApiClient.memberChangeGrade(request);

            return ResponseBuilder.success();
        } catch (Exception ex) {
            logger.error("会员等级变更消息异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    /**
     * 会员升级提醒
     *
     * @param param 升级参数
     * @return 响应结果
     */
    @ApiOperation("会员升级提醒")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/UpGrade")
    public APIResponse<Void> upGrade(@RequestBody GradeUpParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        try {
            // 获取用户ID
            Long userId = getUserId(basicInfo.getMallID(), param.getMobile(), param.getMallCardNo());
            if (userId == null) {
                return ResponseBuilder.create(ClientCode.NOT_MEMBER);
            }

            MemberUpGradeRequest request = new MemberUpGradeRequest();
            request.setMallId(basicInfo.getMallID());
            request.setUserId(userId);
            request.setCurrentGrade(param.getCurrentGrade());
            request.setTargetGrade(param.getTargetGrade());

            messageApiClient.memberUpGrade(request);

            return ResponseBuilder.success();
        } catch (Exception ex) {
            logger.error("会员升级提醒消息异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    /**
     * 会员降级提醒
     *
     * @param param 降级参数
     * @return 响应结果
     */
    @ApiOperation("会员降级提醒")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/DownGrade")
    public APIResponse<Void> downGrade(@RequestBody GradeDownParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        try {
            // 获取用户ID
            Long userId = getUserId(basicInfo.getMallID(), param.getMobile(), param.getMallCardNo());
            if (userId == null) {
                return ResponseBuilder.create(ClientCode.NOT_MEMBER);
            }

            MemberDownGradeRequest request = new MemberDownGradeRequest();
            request.setMallId(basicInfo.getMallID());
            request.setUserId(userId);
            request.setCurrentGrade(param.getCurrentGrade());
            request.setTargetGrade(param.getTargetGrade());
            request.setDeadline(param.getGradeDownTime());

            messageApiClient.memberDownGrade(request);

            return ResponseBuilder.success();
        } catch (Exception ex) {
            logger.error("会员降级提醒消息异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    private Long getUserId(Long mallId, String mobile, String mallCardNo) {
        if (StringUtils.isBlank(mobile) && StringUtils.isBlank(mallCardNo)) {
            return null;
        }

        MallCardGetRequest userRequest = new MallCardGetRequest();
        userRequest.setMallID(mallId);
        userRequest.setMobile(mobile);
        userRequest.setCardNO(mallCardNo);

        com.jd.mallcoo.rpc.rest.entity.ResultVO<MallCardModel> userResponse = userApiClient.getMallCard(userRequest);
        if (userResponse == null || userResponse.code != 1 || userResponse.data == null) {
            return null;
        }
        return userResponse.data.getUid();
    }
}
