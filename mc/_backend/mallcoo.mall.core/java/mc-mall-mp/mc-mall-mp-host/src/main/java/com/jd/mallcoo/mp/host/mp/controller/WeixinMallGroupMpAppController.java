package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.common.client.opservice.OPServiceClient;
import com.jd.mallcoo.mp.common.client.opservice.dto.request.*;
import com.jd.mallcoo.mp.common.client.opservice.dto.response.*;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.response.weixinmallgroupmpapp.*;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 集团商场微信公众号 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.WeixinMallGroupMpAppController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("WeixinMallGroupMpApp/")
@Tag(name = "集团商场微信公众号")
public class WeixinMallGroupMpAppController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(WeixinMallGroupMpAppController.class);

    @Autowired
    private OPServiceClient opServiceClient;

    private static final String WEIXIN_MP_AUTHORIZE_PAGE_URL = "https://mp.weixin.qq.com/cgi-bin/componentloginpage?component_appid=%s&pre_auth_code=%s&auth_type=1&redirect_uri=%s";

    /**
     * 获取微信后台授权页面URL
     *
     * @param redirectUrl 重定向URL
     * @return 操作结果
     */
    @GetMapping("GetWeixinMpAuthorizePageUrl")
    @Operation(summary = "获取微信后台授权页面URL")
    @CheckPermission(Permission.MALL_GROUP_AUTHORIZE)
    public ApiResponse<AuthorizePageUrlResponse> getWeixinMpAuthorizePageUrl(@RequestParam("redirectUrl") String redirectUrl) {
        try {
            // 获取预授权码
            GetPreAuthcodeRequest request = new GetPreAuthcodeRequest();
            var result = opServiceClient.getPreAuthcode(request);

            AuthorizePageUrlResponse response = new AuthorizePageUrlResponse();
            response.setViewName("GetWeixinMpAuthorizePageUrl");

            if (result != null && result.code == 1) {
                PreAuthcodeModel data = result.data;
                if (data != null && data.getPreAuthCode() != null && data.getOpenAppID() != null) {
                    // 构建授权页面URL
                    String url = String.format(WEIXIN_MP_AUTHORIZE_PAGE_URL,
                        data.getOpenAppID(), data.getPreAuthCode(), redirectUrl);
                    response.setAuthorizePageUrl(url);
                    response.setSuccess(true);
                    response.setMessage("");
                } else {
                    response.setSuccess(false);
                    response.setMessage(result.msg != null ? result.msg : "获取预授权码失败");
                }
            } else {
                response.setSuccess(false);
                response.setMessage(result != null && result.msg != null ? result.msg : "获取预授权码失败");
            }

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取微信后台授权页面URL失败", ex);
            return ApiResponse.fail("获取微信后台授权页面URL失败: " + ex.getMessage());
        }
    }

    /**
     * 获取公众号列表
     *
     * @param mgroupID 集团ID
     * @return 操作结果
     */
    @GetMapping("GetList")
    @Operation(summary = "获取公众号列表")
    @CheckPermission(Permission.MALL_GROUP_AUTHORIZE)
    public ApiResponse<GetListResponse> getList(@RequestParam("mgroupID") Long mgroupID) {
        try {
            GetMallGroupAppsRequest request = new GetMallGroupAppsRequest();
            request.setMallGroupID(mgroupID);

            var result = opServiceClient.getMallGroupApps(request);

            GetListResponse response = new GetListResponse();
            response.setViewName("GetList");
            response.setMgroupId(mgroupID);

            if (result != null && result.code == 1) {
                // 转换为 MpAppDto
                List<MallGroupAppModel> dataList = result.data;
                if (dataList != null) {
                    List<GetListResponse.MpAppDto> mpAppList = dataList.stream()
                        .map(model -> {
                            GetListResponse.MpAppDto dto = new GetListResponse.MpAppDto();
                            dto.setAppId(model.getAppID());
                            dto.setAppName(model.getAppName());
                            dto.setCustomName(model.getCustomName());
                            dto.setBindStatus(model.getStatus());
                            // 授权时间字段在 MallGroupAppModel 中没有，设为 null
                            dto.setAuthTime(null);
                            return dto;
                        })
                        .collect(Collectors.toList());
                    response.setMpAppList(mpAppList);
                }
                response.setSuccess(true);
                response.setMessage("");
            } else {
                response.setSuccess(false);
                response.setMessage(result != null && result.msg != null ? result.msg : "获取公众号列表失败");
            }

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取公众号列表失败", ex);
            return ApiResponse.fail("获取公众号列表失败: " + ex.getMessage());
        }
    }

    /**
     * 授权（获取授权token及绑定公众号到集团商场）
     *
     * @param mgroupID 集团ID
     * @param authorization_code 授权码
     * @return 操作结果
     */
    @GetMapping("Authorize")
    @Operation(summary = "授权")
    @CheckPermission(Permission.MALL_GROUP_AUTHORIZE)
    public ApiResponse<AuthorizeResponse> authorize(
            @RequestParam("mgroupID") Long mgroupID,
            @RequestParam("authorization_code") String authorization_code) {
        try {
            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();

            AuthorizeAndBindMallGroupRequest request = new AuthorizeAndBindMallGroupRequest();
            request.setMallGroupID(mgroupID);
            request.setAuthCode(authorization_code);
            request.setMallID(getCurrentMallId());
            request.setUserId(userId);
            request.setUserName(userName);

            var result = opServiceClient.authorizeAndBindMallGroup(request);

            AuthorizeResponse response = new AuthorizeResponse();
            response.setViewName("Authorize");
            response.setMgroupId(mgroupID);

            if (result != null && result.code == 1 && Boolean.TRUE.equals(result.data)) {
                response.setSuccess(true);
                response.setMessage("");
            } else {
                response.setSuccess(false);
                response.setMessage(result != null && result.msg != null ? result.msg : "授权失败");
            }

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("授权失败", ex);
            return ApiResponse.fail("授权失败: " + ex.getMessage());
        }
    }

    /**
     * 取消授权（取消绑定公众号到集团商场）
     *
     * @param mgroupID 集团ID
     * @param appId 应用ID
     * @return 操作结果
     */
    @GetMapping("UnBind")
    @Operation(summary = "取消授权")
    @CheckPermission(Permission.MALL_GROUP_AUTHORIZE)
    public ApiResponse<UnBindResponse> unBind(
            @RequestParam("mgroupID") Long mgroupID,
            @RequestParam("appId") String appId) {
        try {
            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();

            UnBindMallGroupRequest request = new UnBindMallGroupRequest();
            request.setMallGroupID(mgroupID);
            request.setAppId(appId);
            request.setUserId(userId);
            request.setUserName(userName);

            var result = opServiceClient.unBindMallGroup(request);

            UnBindResponse response = new UnBindResponse();
            response.setViewName("UnBind");
            response.setMgroupId(mgroupID);
            response.setAppId(appId);

            if (result != null && result.code == 1 && Boolean.TRUE.equals(result.data)) {
                response.setSuccess(true);
                response.setMessage("");
            } else {
                response.setSuccess(false);
                response.setMessage(result != null && result.msg != null ? result.msg : "取消授权失败");
            }

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("取消授权失败", ex);
            return ApiResponse.fail("取消授权失败: " + ex.getMessage());
        }
    }

    /**
     * 设置公众号自定义名称
     *
     * @param mgroupID 集团ID
     * @param appId 应用ID
     * @param customName 自定义名称
     * @return 操作结果
     */
    @GetMapping("SetCustomName")
    @Operation(summary = "设置公众号自定义名称")
    @CheckPermission(Permission.MALL_GROUP_AUTHORIZE)
    public ApiResponse<SetCustomNameResponse> setCustomName(
            @RequestParam("mgroupID") Long mgroupID,
            @RequestParam("appId") String appId,
            @RequestParam("customName") String customName) {
        try {
            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();

            SetMallGroupAppCustomNameRequest request = new SetMallGroupAppCustomNameRequest();
            request.setMallGroupID(mgroupID);
            request.setAppID(appId);
            request.setCustomName(customName);
            request.setUserId(userId);
            request.setUserName(userName);

            var result = opServiceClient.setMallGroupAppCustomName(request);

            SetCustomNameResponse response = new SetCustomNameResponse();
            response.setViewName("SetCustomName");
            response.setMgroupId(mgroupID);
            response.setAppId(appId);
            response.setCustomName(customName);

            if (result != null && result.code == 1 && Boolean.TRUE.equals(result.data)) {
                response.setSuccess(true);
                response.setMessage("");
            } else {
                response.setSuccess(false);
                response.setMessage(result != null && result.msg != null ? result.msg : "设置自定义名称失败");
            }

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("设置公众号自定义名称失败", ex);
            return ApiResponse.fail("设置公众号自定义名称失败: " + ex.getMessage());
        }
    }
}
