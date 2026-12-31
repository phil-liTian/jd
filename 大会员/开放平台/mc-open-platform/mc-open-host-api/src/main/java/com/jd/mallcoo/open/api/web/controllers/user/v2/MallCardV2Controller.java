package com.jd.mallcoo.open.api.web.controllers.user.v2;

import com.jd.mallcoo.open.api.web.client.user.UserApi;
import com.jd.mallcoo.open.api.web.client.user.request.OpenByMallCardTypeIDRequest;
import com.jd.mallcoo.open.api.web.client.user.response.OpenByMallCardTypeIDResponse;
import com.jd.mallcoo.open.api.web.client.user.response.OpenByMobileResponse;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.user.model.OpenUserModel;
import com.jd.mallcoo.open.api.web.model.user.v2.param.OpenByMallCardTypeIDParam;
import com.jd.mallcoo.open.api.web.service.oauth.OAuthServiceV2;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.StringUtils;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 会员卡 V2
 *
 * @author converted from C#
 */
@Api(tags = "会员卡V2")
@Slf4j
@RestController
@RequestMapping("/User/MallCard/V2")
public class MallCardV2Controller extends BaseController {

    @Autowired
    private UserApi userApi;

    @Autowired
    private OAuthServiceV2 oauthService;

    /**
     * 会员卡-根据手机号码和会员的类型来开卡
     *
     * @param param 开卡参数
     * @return 开卡结果
     */
    @ApiOperation("会员卡-根据手机号码和会员的类型来开卡")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Open/ByMallCardTypeID")
    public APIResponse<OpenUserModel> openByMallCardTypeID(@RequestBody @Validated OpenByMallCardTypeIDParam param) {
        // 参数校验
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isEmpty(param.getMobile())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        try {
            // 构建开卡请求
            OpenByMallCardTypeIDRequest request = new OpenByMallCardTypeIDRequest();
            request.setMallId(basicInfo.getMallID());
            request.setMobile(param.getMobile());
            request.setOpenId(param.getWxOpenID());
            request.setMemberCardConfigId(param.getMallCardTypeID());
            request.setUserInfo(param.getUserInfo());
            request.setDataSource(param.getDataSource() != null ? param.getDataSource() : 1); // 默认Web来源
            request.setBusinessSourceId(1);
            request.setBusinessSourceData(basicInfo.getAppID());
            request.setAppId(basicInfo.getAppID());

            // 调用开卡接口
            ResultVO<Long> response = userApi.openByMallCardTypeID(request);

            // 根据UID和DevID获取OpenID返回,如果没有生成OpenUID,在返回
            OpenUserModel data = null;
            if (response.data != null && response.data != null) {
                data = oauthService.getOpenUserWithTicket(
                        response.data,
                        basicInfo.getProjectID(),
                        basicInfo.getDevID()
                ).join();
            }

            if (response.code == null || response.code != ClientCode.SUCCESS.getCode()) {
                APIResponse<OpenUserModel> result = new APIResponse<>();
                result.setCode(response.code != null ? response.code : ClientCode.FAIL.getCode());
                result.setMessage(response.msg);
                result.setData(data);
                return result;
            }

            return ResponseBuilder.create(ClientCode.SUCCESS, data);
        } catch (Exception e) {
            log.error("OpenByMallCardTypeID error", e);
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }
}
