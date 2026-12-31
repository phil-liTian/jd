package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.client.taobaoproxy.TaobaoProxyClient;
import com.jd.mallcoo.mp.common.client.taobaoproxy.dto.request.AuthRequest;
import com.jd.mallcoo.mp.common.client.taobaoproxy.dto.request.CancelAuthRequest;
import com.jd.mallcoo.mp.common.client.taobaoproxy.dto.request.GetAuthInfoRequest;
import com.jd.mallcoo.mp.common.client.taobaoproxy.dto.response.AuthInfoModel;
import com.jd.mallcoo.mp.common.client.taobaoproxy.dto.response.AuthResultModel;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.taobao.*;
import com.jd.mallcoo.mp.mp.core.config.TaobaoConfig;
import com.jd.mallcoo.mp.mp.core.config.WebConfig;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import java.io.IOException;

/**
 * 淘宝授权 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.TaobaoController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Taobao/")
@Tag(name = "淘宝授权")
public class TaobaoController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(TaobaoController.class);

    @Autowired
    private TaobaoProxyClient taobaoProxyClient;

    @Autowired
    private TaobaoConfig taobaoConfig;

    /**
     * 授权回调
     * 淘宝授权后会重定向到此地址
     *
     * @param request HTTP请求
     * @param response HTTP响应
     * @return 重定向到微信授权页面
     */
    @GetMapping("Auth")
    @Operation(summary = "授权回调")
    public void auth(HttpServletRequest request, HttpServletResponse response) throws IOException {
        Long mallID = getCurrentMallId();
        String code = request.getParameter("code");
        String error = "";

        try {
            if (code != null && !code.isEmpty()) {
                AuthRequest authRequest = new AuthRequest();
                authRequest.setMallID(mallID);
                authRequest.setCode(code);

                ClientResponse<AuthResultModel> res = taobaoProxyClient.auth(authRequest);

                if (res != null && res.getCode() != null && res.getCode() == 1) {
                    error = res.getMessage();
                } else {
                    error = res != null ? res.getMessage() : "授权失败";
                }
            } else {
                String errorParam = request.getParameter("error");
                String errorDesc = request.getParameter("error_description");
                error = String.format("未收到code; %s; %s", errorParam, errorDesc);
            }
        } catch (Exception ex) {
            error = "异常：" + ex.getMessage();
            logger.error("淘宝授权回调处理失败", ex);
        }

        // 重定向到微信授权页面
        String redirectUrl = String.format("%sWeixin/WeixinEmpower/?mallID=%d&taobaoAuthSuccess=%s&groupID=8",
                WebConfig.getSiteDomainCurrent(), mallID, encodeURIComponent(error));
        response.sendRedirect(redirectUrl);
    }

    /**
     * 取消授权
     *
     * @param id 授权ID
     * @param mallid 商场ID
     * @return 操作结果
     */
    @GetMapping("CalcelAuth")
    @Operation(summary = "取消授权")
    public ApiResponse<Boolean> calcelAuth(
            @RequestParam(value = "id", required = false) Long id,
            @RequestParam(value = "mallid", required = false) Long mallid) {
        try {
            CancelAuthRequest request = new CancelAuthRequest();
            request.setId(id != null ? id : 0L);
            request.setMallID(mallid != null ? mallid : 0L);

            ClientResponse<Boolean> res = taobaoProxyClient.cancelAuth(request);
            
            if (res != null && res.getCode() != null && res.getCode() == 1) {
                return ApiResponse.success(true);
            } else {
                return ApiResponse.fail(res != null ? res.getMessage() : "取消授权失败");
            }
        } catch (Exception ex) {
            logger.error("取消淘宝授权失败", ex);
            return ApiResponse.fail("取消授权失败: " + ex.getMessage());
        }
    }

    /**
     * 获取授权跳转地址
     *
     * @return 授权URL
     */
    @GetMapping("GetAuthUrl")
    @Operation(summary = "获取授权跳转地址")
    public ApiResponse<TaobaoAuthUrlResponse> getAuthUrl(long mallID) {
        try {
            String siteDomain = WebConfig.getSiteDomainCurrent();
            String redirectUrl = String.format("%s/taobao/auth/?mallID=%d", siteDomain, mallID);
            
            String url;
            if (taobaoConfig.isTaobaoSand()) {
                // 沙箱环境
                url = String.format("http://oauth.tbsandbox.com/authorize?response_type=code&client_id=%s&redirect_uri=%s",
                        taobaoConfig.getTaobaoIsvAppIDSand(), encodeURIComponent(redirectUrl));
            } else {
                // 正式环境
                url = String.format("https://oauth.taobao.com/authorize?response_type=code&client_id=%s&redirect_uri=%s",
                        taobaoConfig.getTaobaoIsvAppID(), encodeURIComponent(redirectUrl));
            }

            TaobaoAuthUrlResponse response = new TaobaoAuthUrlResponse();
            response.setAuthUrl(url);
            response.setViewName("GetAuthUrl");
            response.setSuccess(true);
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取淘宝授权URL失败", ex);
            return ApiResponse.fail("获取授权URL失败: " + ex.getMessage());
        }
    }

    /**
     * 获取授权信息
     *
     * @param mallID 商场ID
     * @return 授权信息视图模型
     */
    @GetMapping("GetAuthInfo")
    @Operation(summary = "获取授权信息")
    public ApiResponse<TaobaoAuthInfoResponse> getAuthInfo(@RequestParam("mallID") Long mallID) {
        TaobaoAuthInfoResponse response = new TaobaoAuthInfoResponse();
        
        boolean taobaoIsAuthorized = false;
        String taobaoAppInfo = "";
        Long id = 0L;
        
        try {
            GetAuthInfoRequest request = new GetAuthInfoRequest();
            request.setMallID(mallID);
            
            ClientResponse<AuthInfoModel> taobaoRes = taobaoProxyClient.getAuthInfo(request);
            
            if (taobaoRes != null && taobaoRes.getCode() != null && taobaoRes.getCode() == 1 && taobaoRes.getData() != null) {
                AuthInfoModel data = taobaoRes.getData();
                taobaoIsAuthorized = data.getIsAuthorized() != null ? data.getIsAuthorized() : false;
                taobaoAppInfo = data.getTaobaoUserNick();
                id = data.getId();
                response.setAuthInfoModel(data);
            }
        } catch (Exception e) {
            logger.error("获取淘宝授权信息失败", e);
        }
        

        response.setAuthInfo(taobaoAppInfo);
        response.setIsAuthorized(taobaoIsAuthorized);
        response.setViewName("GetAuthInfo");
        response.setMallId(mallID);
        response.setSuccess(true);
        
        return ApiResponse.success(response);
    }

    /**
     * URL编码辅助方法
     */
    private String encodeURIComponent(String value) {
        if (value == null) {
            return "";
        }
        try {
            return java.net.URLEncoder.encode(value, "UTF-8")
                    .replace("+", "%20")
                    .replace("%21", "!")
                    .replace("%27", "'")
                    .replace("%28", "(")
                    .replace("%29", ")")
                    .replace("%7E", "~");
        } catch (Exception e) {
            return value;
        }
    }
}
