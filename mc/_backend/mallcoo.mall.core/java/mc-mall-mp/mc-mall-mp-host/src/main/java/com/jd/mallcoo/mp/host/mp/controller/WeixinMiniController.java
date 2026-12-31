package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.client.opservice.OPServiceClient;
import com.jd.mallcoo.mp.common.client.opservice.dto.request.*;
import com.jd.mallcoo.mp.common.client.opservice.dto.response.*;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.mp.common.enums.common.PlatForm;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageType;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.mp.contract.response.weixinmini.*;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;
import java.util.Arrays;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 微信小程序 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.WeixinMiniController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("WeixinMini/")
@Tag(name = "微信小程序")
public class WeixinMiniController extends BaseController {

    @Autowired
    private OPServiceClient opServiceClient;

    /**
     * 微信小程序列表
     *
     * @param mallID 商场ID
     * @param authCode 授权码（可选）
     * @return 微信小程序列表响应
     */
    @GetMapping("WeixinMiniList")
    @Operation(summary = "微信小程序列表")
    @CheckPermission(Permission.WEIXIN_MINI_AUTH)
    public ApiResponse<WeixinMiniListResponse> weixinMiniList(
            @RequestParam(name = "mallID") Long mallID,
            @RequestParam(name = "auth_code", required = false) String authCode) {
        WeixinMiniListResponse response = new WeixinMiniListResponse();
        response.setViewName("WeixinMiniList");
        response.setMallID(mallID);
        
        // 如果有授权码，执行授权
        if (authCode != null && !authCode.isEmpty()) {
            Long userID = getCurrentUserId();
            String userName = getCurrentUserName();
            String msg = authorize(mallID, authCode, userID, userName);
            response.setAuthMessage(msg);
        }
        
        return ApiResponse.success(response);
    }

    /**
     * 获取列表数据
     *
     * @param mallID 商场ID
     * @return 列表数据响应
     */
    @GetMapping("ListView")
    @Operation(summary = "获取列表数据")
    @CheckPermission(Permission.WEIXIN_MINI_AUTH)
    public ApiResponse<ListViewResponse> listView(@RequestParam(name = "mallID") Long mallID) {
        try {
            GetMiniAppAuthListRequest request = new GetMiniAppAuthListRequest();
            request.setMallID(mallID);

            var res = opServiceClient.getMiniAppAuthList(request);

            ListViewResponse response = new ListViewResponse();
            response.setViewName("ListView");
            response.setMallID(mallID);

            if (res != null && res.code == 1 && res.data != null) {
                response.setList(res.data);
                response.setTotalCount((long) res.data.size());
            } else {
                response.setTotalCount(0L);
            }
            
            response.setPageIndex(1);
            response.setPageSize(10);
            response.setTotalPages(0);
            response.setHasNextPage(false);
            response.setHasPreviousPage(false);
            return ApiResponse.success(response);
        } catch (Exception ex) {
            return ApiResponse.fail("获取列表数据失败: " + ex.getMessage());
        }
    }

    /**
     * 获取预授权URL
     *
     * @param mallID 商场ID
     * @return 操作结果
     */
    @GetMapping("GetPreauthUrl")
    @Operation(summary = "获取预授权URL")
    @CheckPermission(Permission.WEIXIN_MINI_AUTH)
    public ApiResponse<PreauthUrlResponse> getPreauthUrl(@RequestParam(name = "mallID") Long mallID) {
        try {
            String redirectUri = URLEncoder.encode(
                    String.format("https://%s/WeixinMini/WeixinMiniList/?mallID=%d&groupID=4", 
                            getCurrentHost(), mallID), 
                    StandardCharsets.UTF_8);
            
            String urlFormat = "https://mp.weixin.qq.com/cgi-bin/componentloginpage?component_appid=%s&pre_auth_code=%s&auth_type=2&redirect_uri=" + redirectUri;
            
            GetPreAuthcodeRequest request = new GetPreAuthcodeRequest();
            request.setMallID(mallID);
            
            var res = opServiceClient.getPreAuthcode(request);
            
            if (res != null && res.code == 1 && res.data != null) {
                String url = String.format(urlFormat, res.data.getOpenAppID(), res.data.getPreAuthCode());
                
                PreauthUrlResponse response = new PreauthUrlResponse();
                response.setViewName("GetPreauthUrl");
                response.setSuccess(true);
                response.setUrl(url);
                return ApiResponse.success(response);
            } else {
                return ApiResponse.fail(res != null ? res.msg : "获取预授权码失败");
            }
        } catch (Exception ex) {
            return ApiResponse.fail("获取预授权URL失败: " + ex.getMessage());
        }
    }

    /**
     * 授权处理（私有方法）
     */
    private String authorize(Long mallID, String authCode, Long userID, String userName) {
        String msg = "";
        
        try {
            MiniAppAuthorizeRequest request = new MiniAppAuthorizeRequest();
            request.setMallID(mallID);
            request.setAuthorization_codes(authCode);
            request.setUserID(userID);
            request.setUserName(userName);
            
            var res = opServiceClient.miniAppAuthorize(request);
            
            if (res == null || res.code != 1) {
                msg = res != null ? res.msg : "授权失败";
            }
            // 授权成功时返回空字符串
        } catch (Exception ex) {
            msg = ex.getMessage();
        }
        
        return msg;
    }

    private String getCurrentHost() {
        // 简化处理，实际应该从请求中获取
        return "admin.mallcoo.cn";
    }

    /**
     * 添加服务器域名
     *
     * @param mallID 商场ID
     * @param appID 应用ID
     * @param requestDomain 请求域名
     * @param wsrequestDomain WebSocket域名
     * @param uploadDomain 上传域名
     * @param downloadDomain 下载域名
     * @return 操作结果
     */
    @PostMapping("doAddServerDomain")
    @Operation(summary = "添加服务器域名")
    @CheckPermission(Permission.WEIXIN_MINI_AUTH)
    public ApiResponse<AddServerDomainResponse> doAddServerDomain(
            @RequestParam(name = "mallID") Long mallID,
            @RequestParam(name = "appID") String appID,
            @RequestParam(name = "requestDomain") String requestDomain,
            @RequestParam(name = "wsrequestDomain") String wsrequestDomain,
            @RequestParam(name = "uploadDomain") String uploadDomain,
            @RequestParam(name = "downloadDomain") String downloadDomain) {
        try {
            Long userID = getCurrentUserId();
            String userName = getCurrentUserName();

            SetMiniServerDomainsRequest request = new SetMiniServerDomainsRequest();
            request.setAction(0);
            request.setRequestDomain(requestDomain);
            request.setWsrequestDomain(wsrequestDomain);
            request.setUploadDomain(uploadDomain);
            request.setDownloadDomain(downloadDomain);
            request.setAppID(appID);
            request.setUserID(userID);
            request.setUserName(userName);

            var res = opServiceClient.setMiniServerDomains(request);

            AddServerDomainResponse response = new AddServerDomainResponse();
            response.setViewName("DoAddServerDomain");
            if (res != null && res.code == 1) {
                response.setSuccess(true);
                return ApiResponse.success(response);
            } else {
                response.setSuccess(false);
                response.setErr(res != null ? res.msg : "添加服务器域名失败");
                return ApiResponse.success(response);
            }
        } catch (Exception ex) {
            AddServerDomainResponse response = new AddServerDomainResponse();
            response.setViewName("DoAddServerDomain");
            response.setSuccess(false);
            response.setErr(ex.getMessage());
            return ApiResponse.success(response);
        }
    }

    /**
     * 添加业务域名
     *
     * @param mallID 商场ID
     * @param appID 应用ID
     * @param domain 域名
     * @return 操作结果
     */
    @PostMapping("doAddWebviewDomain")
    @Operation(summary = "添加业务域名")
    @CheckPermission(Permission.WEIXIN_MINI_AUTH)
    public ApiResponse<AddWebviewDomainResponse> doAddWebviewDomain(
            @RequestParam(name = "mallID") Long mallID,
            @RequestParam(name = "appID") String appID,
            @RequestParam(name = "domain") String domain) {
        try {
            Long userID = getCurrentUserId();
            String userName = getCurrentUserName();

            SetMiniWebviewDomainRequest request = new SetMiniWebviewDomainRequest();
            request.setAction(0);
            request.setDomain(domain);
            request.setAppID(appID);
            request.setUserID(userID);
            request.setUserName(userName);

            var res = opServiceClient.setMiniWebviewDomain(request);

            AddWebviewDomainResponse response = new AddWebviewDomainResponse();
            response.setViewName("DoAddWebviewDomain");
            if (res != null && res.code == 1) {
                response.setSuccess(true);
                return ApiResponse.success(response);
            } else {
                response.setSuccess(false);
                response.setErr(res != null ? res.msg : "添加业务域名失败");
                return ApiResponse.success(response);
            }
        } catch (Exception ex) {
            AddWebviewDomainResponse response = new AddWebviewDomainResponse();
            response.setViewName("DoAddWebviewDomain");
            response.setSuccess(false);
            response.setErr(ex.getMessage());
            return ApiResponse.success(response);
        }
    }
}
