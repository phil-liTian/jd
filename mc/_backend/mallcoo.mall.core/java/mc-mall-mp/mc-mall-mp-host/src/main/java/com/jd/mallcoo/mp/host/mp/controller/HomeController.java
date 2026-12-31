package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.business.Basic.BasicDataDict;
import com.jd.mallcoo.mp.mp.core.config.WebConfig;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallSiteRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.NewsRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.TemplateRepo;
import com.jd.mallcoo.mp.pojo.entity.index.MallSite;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.request.home.GetResponseRequest;
import com.jd.mallcoo.mp.mp.contract.response.home.HomeIndexResponse;
import com.jd.mallcoo.mp.mp.contract.response.home.ArticleListResponse;
import com.jd.mallcoo.mp.mp.contract.response.home.ConfigResponse;
import com.jd.mallcoo.mp.mp.contract.response.home.ErrorResponse;
import com.jd.mallcoo.mp.mp.contract.response.home.IndexDataResponse;
import com.jd.mallcoo.mp.mp.contract.response.home.GetResponseDto;
import com.jd.mallcoo.mp.pojo.entity.basic.BasicData;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import jakarta.servlet.http.HttpServletRequest;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.web.bind.annotation.*;

import java.io.*;
import java.net.HttpURLConnection;
import java.net.URL;
import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 首页 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.HomeController
 *
 * @author mallcoo
 */
@Slf4j
@RestController
@RequestMapping("Home/")
@Tag(name = "首页")
public class HomeController extends BaseController {

    @Autowired
    private NewsRepo newsRepo;

    @Autowired
    private TemplateRepo templateRepo;

    @Autowired
    private MallSiteRepo mallSiteRepository;

    @Autowired
    private BasicDataDict basicDataDict;

    @Value("${mallcoo.api.url:}")
    private String mallcooApiUrl;

    @Value("${mallcoo.mpauth.domain:}")
    private String mpAuthDomain;

    @Autowired
    private HttpServletRequest request;

    // CMS用户类型常量
    private static final int CMS_USER_TYPE_INNER = 1;
    private static final int CMS_USER_TYPE_MALL = 2;
    private static final int CMS_USER_TYPE_SHOP = 3;
    private static final int CMS_USER_TYPE_GROUP_MALL = 4;
    private static final int CMS_USER_TYPE_GROUP_SHOP = 5;
    private static final int CMS_USER_TYPE_OPERATING = 6;
    private static final int CMS_USER_TYPE_SUPPLIER = 7;
    private static final int CMS_USER_TYPE_MALL_GROUP = 8;

    /**
     * 首页V1
     *
     * @param mallID 商场ID
     * @return 视图数据
     */
    @GetMapping("IndexV1")
    @Operation(summary = "首页V1")
    public ApiResponse<HomeIndexResponse> indexV1(@RequestParam(value = "mallID", required = false) Long mallID) {
        HomeIndexResponse result = new HomeIndexResponse();
        
        try {
            if (mallID != null && mallID > 0) {
                result.setRedirect("/Mall/Index?mallID=" + mallID);
                return ApiResponse.success(result);
            }

            var newsList = newsRepo.getNoticeList("", null, false, Status.Normal, 1, 5, true);

            String url = "";
            String url12 = "";
            String url14 = "";
            
            CMSUserDTO user = getCurrentUser();
            List<Long> mallIDList = null;
            List<Long> roleIDList = null;
            
            if (user != null) {
                Integer identityType = user.getUserType();
                mallIDList = user.getMallIdList();
                List<Long> shopIDList = user.getShopIDList();
                roleIDList = user.getRoleIdList();

                switch (identityType != null ? identityType : 0) {
                    case CMS_USER_TYPE_INNER:
                        url = "//mp{0}.mallcoo.cn/Mall/List/";
                        url12 = "//crm.mp{0}.mallcoo.cn";
                        url14 = "//oa.mp{0}.mallcoo.cn/WorkGroup/index?mallID=10003";
                        break;
                    case CMS_USER_TYPE_MALL:
                        if (mallIDList != null && !mallIDList.isEmpty()) {
                            Long mid = mallIDList.get(0);
                            if (mid >= 10000) {
                                url = "//mp{0}.mallcoo.cn/Mall/Index?mallID=" + mid;
                                url12 = "//user.mp{0}.mallcoo.cn/Home/Config?mallID=" + mid + "&groupID=1";
                                url14 = "//oa.mp{0}.mallcoo.cn/WorkGroup/index?mallID=" + mid;
                            } else {
                                url = "//cms.mp{0}.mallcoo.cn/?mallID" + mid;
                            }
                        }
                        break;
                    case CMS_USER_TYPE_SHOP:
                        if (mallIDList != null && !mallIDList.isEmpty()) {
                            Long mid = mallIDList.get(0);
                            Long sid = shopIDList != null && !shopIDList.isEmpty() ? shopIDList.get(0) : 0L;
                            if (mid >= 10000) {
                                url = "";
                            } else {
                                url = "//cms.mp{0}.mallcoo.cn/?shopID=" + sid;
                            }
                        }
                        break;
                    case CMS_USER_TYPE_GROUP_MALL:
                        if (mallIDList != null && !mallIDList.isEmpty()) {
                            List<Long> standardMalls = mallIDList.stream().filter(x -> x >= 10000).collect(Collectors.toList());
                            if (!standardMalls.isEmpty()) {
                                url = "//mp{0}.mallcoo.cn/Mall/List/";
                                Long mid = standardMalls.get(0);
                                if (mid > 0) {
                                    url12 = "//crm.mp{0}.mallcoo.cn";
                                    url14 = "//oa.mp{0}.mallcoo.cn/WorkGroup/index?mallID=" + mid;
                                }
                            } else {
                                url = "//cms.mp{0}.mallcoo.cn/";
                            }
                        }
                        break;
                    case CMS_USER_TYPE_GROUP_SHOP:
                        if (mallIDList != null && !mallIDList.isEmpty()) {
                            Long mid = mallIDList.get(0);
                            if (mid >= 10000) {
                                url = "";
                            } else {
                                url = "//cms.mp{0}.mallcoo.cn/";
                            }
                        }
                        break;
                    case CMS_USER_TYPE_OPERATING:
                    case CMS_USER_TYPE_MALL_GROUP:
                        if (mallIDList != null && !mallIDList.isEmpty()) {
                            List<Long> standardMalls = mallIDList.stream().filter(x -> x >= 10000).collect(Collectors.toList());
                            if (!standardMalls.isEmpty()) {
                                url = "//mp{0}.mallcoo.cn/Mall/List/";
                                Long mid = standardMalls.get(0);
                                if (mid > 0) {
                                    url12 = "//crm.mp{0}.mallcoo.cn";
                                    url14 = "//oa.mp{0}.mallcoo.cn/WorkGroup/index?mallID=" + mid;
                                }
                            } else {
                                url = "//cms.mp{0}.mallcoo.cn/";
                            }
                        }
                        break;
                    default:
                        break;
                }
            }

            String url2 = "//portal.mp{0}.mallcoo.cn/";
            String url3 = "//onebox.mp{0}.mallcoo.cn/";
            String url4 = "//sw.mp{0}.mallcoo.cn/";
            String url5 = "";
            String url6 = "//me.mp{0}.mallcoo.cn/";
            String url7 = "//bi.mp{0}.mallcoo.cn/v2/dashboard/list/";
            String url8 = "//shop.mp{0}.mallcoo.cn/";
            String url10 = "//huodong.mp{0}.mallcoo.cn/";
            String url11 = "//3rdapi.mp{0}.mallcoo.cn/";
            String url13 = "//plugin.mp{0}.mallcoo.cn/";

            String c = WebConfig.getEnvironmentDomainFlag();

            result.setUrl1(String.format(url, c));
            result.setUrl2(String.format(url2, c));
            result.setUrl3(String.format(url3, c));
            result.setUrl4(String.format(url4, c));
            result.setUrl5(String.format(url5, c));
            result.setUrl6(String.format(url6, c));
            result.setUrl7(String.format(url7, c));
            result.setUrl8(String.format(url8, c));
            result.setUrl10(String.format(url10, c));
            result.setUrl11(String.format(url11, c));
            result.setUrl12(String.format(url12, c));
            result.setUrl13(String.format(url13, c));
            result.setUrl14(String.format(url14, c));

            try {
                if (user != null && roleIDList != null && !roleIDList.contains(1L)) {
                    boolean hasAuditPermission = false;
                    if (hasAuditPermission) {
                        Long defaultMallId = 10008L;
                        if (mallIDList != null && !mallIDList.isEmpty()) {
                            defaultMallId = mallIDList.get(0);
                        }
                        String urlBzlog = "http://bzlog.mp{0}.mallcoo.cn/BzLog/List?mallID=" + defaultMallId;
                        result.setUrl1(String.format(urlBzlog, c));
                    }
                }
            } catch (Exception e) {
                log.warn("权限查异", e);
            }

            result.setNewsList(newsList);
            result.setUserName(user != null && user.getNickName() != null && !user.getNickName().isEmpty() 
                    ? user.getNickName() : (user != null ? user.getName() : ""));

        } catch (Exception e) {
            log.error("IndexV1处理异常", e);
            result.setError(e.getMessage());
        }

        return ApiResponse.success(result);
    }

    /**
     * 首页
     *
     * @param mallID 商场ID
     * @return 视图数据
     */
    @GetMapping("Index")
    @Operation(summary = "首页")
    public ApiResponse<HomeIndexResponse> index(@RequestParam(value = "mallID", required = false) Long mallID) {
        HomeIndexResponse result = new HomeIndexResponse();
        
        try {
            if (mallID != null && mallID > 0) {
                result.setRedirect("/Mall/Index?mallID=" + mallID);
                return ApiResponse.success(result);
            }

            var newsList = newsRepo.getNoticeList("", null, false, Status.Normal, 1, 10, true);

            String url = "";
            String url6 = "";
            String url12 = "";
            String url14 = "";
            String url17 = "";
            String url_dongchaditu = "//mp{0}.mallcoo.cn/a/custom/laike";
            boolean isShowDongCha = false;
            
            CMSUserDTO user = getCurrentUser();
            Long groupID = null;
            List<Long> mallIDList = null;
            
            if (user != null) {
                Integer identityType = user.getUserType();
                mallIDList = user.getMallIdList();
                List<Long> shopIDList = user.getShopIDList();
                List<Long> roleIDList = user.getRoleIdList();
                groupID = user.getGroupIdList() != null && !user.getGroupIdList().isEmpty()
                        ? user.getGroupIdList().get(0) : null;

                switch (identityType != null ? identityType : 0) {
                    case CMS_USER_TYPE_INNER:
                        url = "//mp{0}.mallcoo.cn/Mall/List/";
                        url6 = "//bi.mp{0}.mallcoo.cn/v2/dashboard/me";
                        url12 = "//user.mp{0}.mallcoo.cn/MallGroup/List?appID=16&groupID=1";
                        url14 = "//oa.mp{0}.mallcoo.cn/WorkGroup/index?mallID=10003";
                        url17 = "//shopping.mp{0}.mallcoo.cn/MallProduct/Index?mallID=10008";
                        isShowDongCha = true;
                        break;
                    case CMS_USER_TYPE_MALL:
                        if (mallIDList != null && !mallIDList.isEmpty()) {
                            Long mid = mallIDList.get(0);
                            if (mid >= 10000) {
                                url = "//mp{0}.mallcoo.cn/Mall/Index?mallID=" + mid;
                                url6 = "//bi.mp{0}.mallcoo.cn/v2/dashboard/me/" + mid;
                                url12 = "//user.mp{0}.mallcoo.cn/Home/Config?mallID=" + mid + "&groupID=1";
                                url14 = "//oa.mp{0}.mallcoo.cn/WorkGroup/index?mallID=" + mid;
                            } else {
                                url = "//cms.mp{0}.mallcoo.cn/?mallID" + mid;
                            }
                            url17 = "//shopping.mp{0}.mallcoo.cn/MallProduct/Index?mallID=" + mid;
                            isShowDongCha = true;
                        }
                        break;
                    case CMS_USER_TYPE_SHOP:
                        if (mallIDList != null && !mallIDList.isEmpty()) {
                            Long mid = mallIDList.get(0);
                            Long sid = shopIDList != null && !shopIDList.isEmpty() ? shopIDList.get(0) : 0L;
                            if (mid >= 10000) {
                                url = "";
                            } else {
                                url = "//cms.mp{0}.mallcoo.cn/?shopID=" + sid;
                            }
                            url17 = "//shopping.mp-t.mallcoo.cn/Order/Index?shopID=" + sid;
                        }
                        break;
                    case CMS_USER_TYPE_GROUP_MALL:
                        if (mallIDList != null && !mallIDList.isEmpty()) {
                            List<Long> standardMalls = mallIDList.stream().filter(x -> x >= 10000).collect(Collectors.toList());
                            if (!standardMalls.isEmpty()) {
                                url = "//mp{0}.mallcoo.cn/Mall/List/";
                                Long mid = standardMalls.get(0);
                                if (mid > 0) {
                                    url6 = "//bi.mp{0}.mallcoo.cn/v2/dashboard/me";
                                    url12 = "//user.mp{0}.mallcoo.cn/MallGroup/List?appID=16&groupID=1";
                                    url14 = "//oa.mp{0}.mallcoo.cn/WorkGroup/index?mallID=" + mid;
                                    url17 = "//shopping.mp{0}.mallcoo.cn/MallProduct/Index?mallID=" + mid;
                                }
                            } else {
                                url = "//cms.mp{0}.mallcoo.cn/";
                            }
                        }
                        break;
                    case CMS_USER_TYPE_GROUP_SHOP:
                        if (mallIDList != null && !mallIDList.isEmpty()) {
                            Long mid = mallIDList.get(0);
                            if (mid >= 10000) {
                                url = "";
                            } else {
                                url = "//cms.mp{0}.mallcoo.cn/";
                            }
                        }
                        break;
                    case CMS_USER_TYPE_OPERATING:
                        if (mallIDList != null && !mallIDList.isEmpty()) {
                            List<Long> standardMalls = mallIDList.stream().filter(x -> x >= 10000).collect(Collectors.toList());
                            if (!standardMalls.isEmpty()) {
                                isShowDongCha = true;
                                url = "//mp{0}.mallcoo.cn/Mall/List/";
                                Long mid = standardMalls.get(0);
                                if (mid > 0) {
                                    url6 = "//bi.mp{0}.mallcoo.cn/v2/dashboard/me";
                                    url12 = "//user.mp{0}.mallcoo.cn/MallGroup/List?appID=16&groupID=1";
                                    url14 = "//oa.mp{0}.mallcoo.cn/WorkGroup/index?mallID=" + mid;
                                    url17 = "//shopping.mp{0}.mallcoo.cn/MallProduct/Index?mallID=" + mid;
                                }
                            } else {
                                url = "//cms.mp{0}.mallcoo.cn/";
                            }
                        }
                        break;
                    case CMS_USER_TYPE_MALL_GROUP:
                        if (mallIDList != null && !mallIDList.isEmpty()) {
                            List<Long> standardMalls = mallIDList.stream().filter(x -> x >= 10000).collect(Collectors.toList());
                            if (!standardMalls.isEmpty()) {
                                isShowDongCha = true;
                                Long mid = standardMalls.get(0);
                                if (mid > 0) {
                                    url6 = "//bi.mp{0}.mallcoo.cn/v2/dashboard/me";
                                    url12 = "//user.mp{0}.mallcoo.cn/MallGroup/List?appID=16&groupID=1";
                                    url14 = "//oa.mp{0}.mallcoo.cn/WorkGroup/index?mallID=" + mid;
                                    url17 = "//shopping.mp{0}.mallcoo.cn/MallProduct/Index?mallID=" + mid;
                                }
                                if (groupID != null && groupID > 0) {
                                    url = "//mp{0}.mallcoo.cn/MallGroup/MallList?mgroupID=" + groupID;
                                }
                            } else {
                                url = "//cms.mp{0}.mallcoo.cn/";
                            }
                        }
                        break;
                    default:
                        break;
                }
            }

            String url2 = "//portal.mp{0}.mallcoo.cn/";
            String url3 = "//onebox.mp{0}.mallcoo.cn/";
            String url4 = "//sw.mp{0}.mallcoo.cn/";
            String url5 = "";
            String url7 = "//bi.mp{0}.mallcoo.cn/v2/dashboard/list/";
            String url8 = "//shop.mp{0}.mallcoo.cn/";
            String url10 = "//huodong.mp{0}.mallcoo.cn/";
            String url11 = "//3rdapi.mp{0}.mallcoo.cn/";
            String url13 = "//plugin.mp{0}.mallcoo.cn/";
            String url15 = "//ims.mp{0}.mallcoo.cn/";
            String url16 = "//docs{0}.mallcoo.cn/support/Doc/Detail?docType=5";

            String c = WebConfig.getEnvironmentDomainFlag();

            if (!url.isEmpty() && url.toLowerCase().contains("/mall/list")) {
                url = "//mp{0}.mallcoo.cn/a/home/mall/list/";
            }
            if (!url.isEmpty() && url.contains("/Mall/Index")) {
                url = url.replace("/Mall/Index", "/a/home/mall/index");
            }

            result.setUrl1(String.format(url, c));
            result.setUrl2(String.format(url2, c));
            result.setUrl3(String.format(url3, c));
            result.setUrl4(String.format(url4, c));
            result.setUrl5(String.format(url5, c));
            result.setUrl6(String.format(url6, c));
            result.setUrl7(String.format(url7, c));
            result.setUrl8(String.format(url8, c));
            result.setUrl10(String.format(url10, c));
            result.setUrl11(String.format(url11, c));
            result.setUrl12(String.format(url12, c));
            result.setUrl13(String.format(url13, c));
            result.setUrl14(String.format(url14, c));
            result.setUrl15(String.format(url15, c));
            result.setUrl16(String.format(url16, c));
            result.setUrl17(String.format(url17, c));
            result.setUrl18("https://api-localdsp.jd.com/authorize/login");
            result.setUrlDongchaditu(String.format(url_dongchaditu, c));
            result.setIsShowDongCha(isShowDongCha);

            try {
                if (user != null && user.getRoleIdList() != null && !user.getRoleIdList().contains(1L)) {
                    boolean hasAuditPermission = false;
                    if (hasAuditPermission) {
                        Long defaultMallId = 10008L;
                        if (user.getMallIdList() != null && !user.getMallIdList().isEmpty()) {
                            defaultMallId = user.getMallIdList().get(0);
                        }
                        String urlBzlog = "http://bzlog.mp{0}.mallcoo.cn/BzLog/List?mallID=" + defaultMallId;
                        result.setUrl1(String.format(urlBzlog, c));
                    }
                }
            } catch (Exception e) {
                log.warn("权限查异", e);
            }

            List<BasicData> publishPlatform = basicDataDict.getBasicDataList("7");

            List<MallSite> mallSiteList = new ArrayList<>();
            Long viewMallID = 0L;
            
            if (user != null && user.getUserType() != null && user.getUserType() == CMS_USER_TYPE_MALL
                    && user.getMallIdList() != null && !user.getMallIdList().isEmpty()) {
                viewMallID = user.getMallIdList().get(0);
                mallSiteList = mallSiteRepository.getList(viewMallID);
            }

            result.setUserName(user != null && user.getNickName() != null && !user.getNickName().isEmpty() 
                    ? user.getNickName() : (user != null ? user.getName() : ""));
            result.setAvatar(user != null && user.getAvatar() != null && !user.getAvatar().isEmpty() 
                    ? user.getAvatar() : "assets/img/icons/avatar1.jpg");
            result.setUserID(user != null ? user.getId() : 0L);
            result.setMallID(viewMallID);
            result.setMallSiteList(mallSiteList);
            result.setPublishPlatform(publishPlatform);
            result.setNewsList(newsList);

        } catch (Exception e) {
            log.error("Index处理异常", e);
            result.setError(e.getMessage());
        }

        return ApiResponse.success(result);
    }

    /**
     * 文章列表
     *
     * @param pageIndex 页码
     * @param pageSize 页大
     * @return 操作结果
     */
    @GetMapping("AtricleList")
    @Operation(summary = "文章列表")
    public ApiResponse<ArticleListResponse> atricleList(
            @RequestParam("pageIndex") Integer pageIndex,
            @RequestParam("pageSize") Integer pageSize) {
        
        ArticleListResponse result = new ArticleListResponse();
        
        try {
            String url = mallcooApiUrl + "News/List";
            Map<String, String> params = new HashMap<>();
            params.put("pi", pageIndex.toString());
            params.put("ps", pageSize.toString());
            
            String response = doHttpGet(url, params);
            
            if (response != null && !response.isEmpty()) {
                result.setSuccess(1);
                result.setData(response);
            } else {
                result.setSuccess(0);
                result.setErr("发生错误，获取数据失败！");
            }
            
        } catch (Exception e) {
            log.error("获取文章列表异常", e);
            result.setSuccess(0);
            result.setErr("发生错误" + e.getMessage());
        }
        
        return ApiResponse.success(result);
    }

    /**
     * 配置
     *
     * @param mallID 商场ID
     * @param groupID 集团ID
     * @return 视图数据或重定向
     */
    @GetMapping("Config")
    @Operation(summary = "配置")
    public ApiResponse<ConfigResponse> config(
            @RequestParam("mallID") Long mallID,
            @RequestParam("groupID") Long groupID) {
        
        ConfigResponse result = new ConfigResponse();
        
        try {
            Map<String, String> dicpara = new HashMap<>();
            dicpara.put("mallID", mallID.toString());
            dicpara.put("shopID", "0");
            dicpara.put("siteID", "2");
            dicpara.put("currentPagesUrl", "Home/Config");
            dicpara.put("appID", "5");
            dicpara.put("groupID", groupID.toString());
            dicpara.put("resetSiteID", "0");
            dicpara.put("resetHost", "");

            String mpSession = request.getHeader("Cookie");
            if (mpSession != null && mpSession.contains("mp_session")) {
            }

            String res = doHttpPost(mpAuthDomain + "API/Menu/", dicpara);

            if (res != null && !res.isEmpty()) {
                result.setResponse(res);
            } else {
                result.setView("Config");
            }
            
        } catch (Exception e) {
            log.error("Config处理异常", e);
            result.setView("Config");
            result.setError(e.getMessage());
        }
        
        return ApiResponse.success(result);
    }

    /**
     * 错误页面
     *
     * @return 错误信息
     */
    @GetMapping("Error")
    @Operation(summary = "错误页面")
    public ApiResponse<ErrorResponse> error() {
        ErrorResponse result = new ErrorResponse();
        result.setView("Error");
        return ApiResponse.success(result);
    }

    /**
     * 获取响应（HTTP POST请求工具
     *
     * @param request 请求参数
     * @return 响应内容
     */
    @PostMapping("GetResponse")
    @Operation(summary = "获取响应")
    public ApiResponse<GetResponseDto> getResponse(@RequestBody GetResponseRequest request) {
        GetResponseDto result = new GetResponseDto();
        
        try {
            if (request.getUrlPath() == null || request.getUrlPath().isEmpty()) {
                throw new IllegalArgumentException("urlPath cannot be null or empty");
            }
            
            String encoding = request.getRequestEncoding() != null ? request.getRequestEncoding() : "UTF-8";
            
            String response = doHttpPostWithEncoding(
                    request.getUrlPath(), 
                    request.getParameters(), 
                    request.getTimeout(), 
                    request.getUserAgent(), 
                    encoding);
            
            result.setContent(response);
            result.setSuccess(true);
            result.setCode(0);
            result.setMessage("success");
            
            return ApiResponse.success(result);
            
        } catch (Exception e) {
            log.error("GetResponse处理异常", e);
            result.setSuccess(false);
            result.setCode(-1);
            result.setMessage("调用API时出");
            result.setError(e.getMessage());
            return ApiResponse.fail("调用API时出错：" + e.getMessage());
        }
    }

    /**
     * 执行HTTP GET请求
     */
    private String doHttpGet(String url, Map<String, String> params) throws IOException {
        StringBuilder urlBuilder = new StringBuilder(url);
        if (params != null && !params.isEmpty()) {
            urlBuilder.append("?");
            int i = 0;
            for (Map.Entry<String, String> entry : params.entrySet()) {
                if (i > 0) {
                    urlBuilder.append("&");
                }
                urlBuilder.append(URLEncoder.encode(entry.getKey(), StandardCharsets.UTF_8));
                urlBuilder.append("=");
                urlBuilder.append(URLEncoder.encode(entry.getValue(), StandardCharsets.UTF_8));
                i++;
            }
        }
        
        URL requestUrl = new URL(urlBuilder.toString());
        HttpURLConnection conn = (HttpURLConnection) requestUrl.openConnection();
        conn.setRequestMethod("GET");
        conn.setRequestProperty("Content-Type", "application/x-www-form-urlencoded");
        
        try (BufferedReader reader = new BufferedReader(
                new InputStreamReader(conn.getInputStream(), StandardCharsets.UTF_8))) {
            return reader.lines().collect(Collectors.joining("\n"));
        }
    }

    /**
     * 执行HTTP POST请求
     */
    private String doHttpPost(String url, Map<String, String> params) throws IOException {
        return doHttpPostWithEncoding(url, params, null, null, "UTF-8");
    }

    /**
     * 执行HTTP POST请求（带完整参数
     */
    private String doHttpPostWithEncoding(String urlStr, Map<String, String> params, 
                                          Integer timeout, String userAgent, String encoding) throws IOException {
        if (encoding == null || encoding.isEmpty()) {
            encoding = "UTF-8";
        }
        
        StringBuilder paramBuilder = new StringBuilder();
        int i = 0;
        for (Map.Entry<String, String> entry : params.entrySet()) {
            if (i > 0) {
                paramBuilder.append("&");
            }
            paramBuilder.append(URLEncoder.encode(entry.getKey(), encoding));
            paramBuilder.append("=");
            paramBuilder.append(URLEncoder.encode(entry.getValue(), encoding));
            i++;
        }
        
        byte[] postData = paramBuilder.toString().getBytes(encoding);
        
        URL url = new URL(urlStr);
        HttpURLConnection conn = (HttpURLConnection) url.openConnection();
        conn.setRequestMethod("POST");
        conn.setRequestProperty("Content-Type", "application/x-www-form-urlencoded");
        conn.setRequestProperty("User-Agent", userAgent != null ? userAgent : "");
        conn.setDoOutput(true);
        
        if (timeout != null && timeout > 0) {
            conn.setConnectTimeout(timeout);
            conn.setReadTimeout(timeout);
        }
        
        try (OutputStream os = conn.getOutputStream()) {
            os.write(postData);
        }
        
        try (BufferedReader reader = new BufferedReader(
                new InputStreamReader(conn.getInputStream(), StandardCharsets.UTF_8))) {
            return reader.lines().collect(Collectors.joining("\n"));
        }
    }

    /**
     * 获取商场列表
     *
     * @return 商场列表
     */
    @GetMapping("GetMallList")
    @Operation(summary = "获取商场列表")
    public ApiResponse<List<MallSite>> getMallList() {
        try {
            CMSUserDTO user = getCurrentUser();
            if (user == null || user.getMallIdList() == null || user.getMallIdList().isEmpty()) {
                return ApiResponse.success(new ArrayList<>());
            }
            
            Long mallID = user.getMallIdList().get(0);
            List<MallSite> list = mallSiteRepository.getList(mallID);
            return ApiResponse.success(list);
            
        } catch (Exception e) {
            log.error("获取商场列表异常", e);
            return ApiResponse.fail("获取商场列表失败" + e.getMessage());
        }
    }

    /**
     * 获取商场信息
     *
     * @param mallID 商场ID
     * @return 商场信息
     */
    @GetMapping("GetMallInfo")
    @Operation(summary = "获取商场信息")
    public ApiResponse<MallSite> getMallInfo(@RequestParam("mallID") Long mallID) {
        try {
            if (mallID == null || mallID <= 0) {
                return ApiResponse.fail("商场ID不能为空");
            }
            
            MallSite mallSite = new MallSite();
            mallSite.setId(mallID);
            mallSite.setMallID(mallID);
            
            return ApiResponse.success(mallSite);
            
        } catch (Exception e) {
            log.error("获取商场信息异常", e);
            return ApiResponse.fail("获取商场信息失败" + e.getMessage());
        }
    }

    /**
     * 获取首页数据
     *
     * @return 首页数据
     */
    @GetMapping("GetIndexData")
    @Operation(summary = "获取首页数据")
    public ApiResponse<IndexDataResponse> getIndexData() {
        try {
            IndexDataResponse data = new IndexDataResponse();
            
            var newsList = newsRepo.getNoticeList("", null, false, Status.Normal, 1, 5, true);
            data.setNewsList(newsList);
            
            List<BasicData> publishPlatform = basicDataDict.getBasicDataList("7");
            data.setPublishPlatform(publishPlatform);
            
            CMSUserDTO user = getCurrentUser();
            if (user != null) {
                data.setUserName(user.getNickName() != null && !user.getNickName().isEmpty() 
                        ? user.getNickName() : user.getName());
                data.setAvatar(user.getAvatar());
                data.setUserID(user.getId());
            }
            
            return ApiResponse.success(data);
            
        } catch (Exception e) {
            log.error("获取首页数据异常", e);
            return ApiResponse.fail("获取首页数据失败" + e.getMessage());
        }
    }
}
