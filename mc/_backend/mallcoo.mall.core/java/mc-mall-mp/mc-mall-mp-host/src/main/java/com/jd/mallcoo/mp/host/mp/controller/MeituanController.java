package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.host.mp.contract.response.meituan.*;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.core.business.meituan.MeituanBusiness;
import com.jd.mallcoo.mp.mp.core.config.WebConfig;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import java.io.IOException;

/**
 * 美团授权 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.MeituanController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Meituan/")
@Tag(name = "美团授权")
public class MeituanController extends BaseController {

    public static final String STATE_KEY = "meituan_state";

    @Autowired
    private MeituanBusiness meituanBusiness;

    /**
     * 获取美团授权URL
     *
     * @return 操作结果
     */
    @GetMapping("GetMeituanAuthUrl")
    @Operation(summary = "获取美团授权URL")
    public ApiResponse<MeituanAuthUrlResponse> getMeituanAuthUrl(Long mallID) {
        String siteDomain = WebConfig.getSiteDomainCurrent();
        String authUrl = meituanBusiness.getMeituanAuthUrl(mallID, siteDomain);
        
        MeituanAuthUrlResponse response = new MeituanAuthUrlResponse();
        response.setViewName("GetMeituanAuthUrl");
        response.setAuthUrl(authUrl);
        response.setState(STATE_KEY);
        response.setSuccess(true);
        return ApiResponse.success(response);
    }

    /**
     * 获取授权信息
     *
     * @param mallID 商场ID
     * @return 授权信息视图模型
     */
    @GetMapping("GetAuthInfo")
    @Operation(summary = "获取授权信息")
    public ApiResponse<MeituanAuthInfoResponse> getAuthInfo(@RequestParam("mallID") Long mallID) {
        MeituanBusiness.MeituanAuthInfoViewModel authInfo = meituanBusiness.getAuthInfo(mallID);
        
        MeituanAuthInfoResponse response = new MeituanAuthInfoResponse();
        response.setViewName("GetAuthInfo");
        response.setMallId(mallID);
        response.setIsAuthorized(authInfo.isAuthorized());
        response.setAuthInfo(buildAuthInfoString(authInfo));
        response.setMessage(authInfo.getStatusDescription());
        response.setSuccess(true);
        return ApiResponse.success(response);
    }

    /**
     * 授权美团
     *
     * @param mallID 商场ID
     * @param request HTTP请求
     * @param response HTTP响应
     * @return 授权结果视图模型
     */
    @GetMapping("AuthrizeMeituan")
    @Operation(summary = "授权美团")
    public ApiResponse<AuthrizeMeituanResponse> authrizeMeituan(
            @RequestParam("mallID") Long mallID,
            HttpServletRequest request,
            HttpServletResponse response) throws IOException {
        
        // 从请求中获取 auth_code
        String authCode = request.getParameter("auth_code");
        if (authCode == null || authCode.trim().isEmpty()) {
            // 特殊处理：两个问号的情况
            String meituanCallback = request.getParameter("meituan_callback");
            if (meituanCallback != null && meituanCallback.contains("?auth_code=")) {
                authCode = meituanCallback.replace("?auth_code=", "");
            }
        }
        
        String siteDomain = WebConfig.getSiteDomainCurrent();
        String msg = meituanBusiness.authrizeMeituan(mallID, authCode, siteDomain);
        
        if (msg == null || msg.trim().isEmpty()) {
            // 授权成功，重定向
            response.sendRedirect(siteDomain + "Weixin/WeixinEmpower/?mallID=" + mallID + "&groupID=4");
            return null;
        } else {
            AuthrizeMeituanResponse authResponse = AuthrizeMeituanResponse.fail(msg);
            ApiResponse<AuthrizeMeituanResponse> fail = ApiResponse.fail("授权美团失败: " + msg);
            fail.setData(authResponse);
            return fail;
        }
    }

    /**
     * 构建授权信息字符串
     */
    private String buildAuthInfoString(MeituanBusiness.MeituanAuthInfoViewModel authInfo) {
        if (!authInfo.isAuthorized()) {
            return "";
        }
        StringBuilder sb = new StringBuilder();
        sb.append("BID:").append(authInfo.getBID()).append(";");
        sb.append("Status:").append(authInfo.getStatusDescription()).append(";");
        if (authInfo.getStatusCss() != null) {
            sb.append("Css:").append(authInfo.getStatusCss());
        }
        return sb.toString();
    }
}
