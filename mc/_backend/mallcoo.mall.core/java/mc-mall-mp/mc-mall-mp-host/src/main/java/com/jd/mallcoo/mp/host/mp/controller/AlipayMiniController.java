package com.jd.mallcoo.mp.host.mp.controller;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.mp.common.client.opcservice.OPClient;
import com.jd.mallcoo.mp.common.client.opservice.OPServiceClient;
import com.jd.mallcoo.mp.common.client.opservice.dto.request.AuthStateModel;
import com.jd.mallcoo.mp.common.client.opservice.dto.request.GetAppAuthListRequest;
import com.jd.mallcoo.mp.common.client.opservice.dto.response.AppAuthModel;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.response.alipaymini.*;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.web.bind.annotation.*;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.Base64;
import java.util.Collections;
import java.util.List;

@RestController
@RequestMapping("AlipayMini/")
@Tag(name = "支付宝小程序")
public class AlipayMiniController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(AlipayMiniController.class);

    /** 支付宝小程序应用类型 */
    private static final Integer ALI_APP_BIZ_TYPE_MINI = 3;

    @Autowired
    private OPServiceClient opServiceClient;

    @Autowired
    private OPClient opClient;


    @Autowired
    private ObjectMapper objectMapper;

    @Value("${alipay.mini.authorization.url:https://open.alipay.com/}")
    private String alipayMiniAuthorizationUrl;

    @GetMapping("List")
    @Operation(summary = "列表页面")
    @CheckPermission(Permission.ALIPAY_MINI_AUTH_LIST)
    public ApiResponse<AlipayMiniListResponse> list(@RequestParam("mallID") Long mallID) {
        try {
            AlipayMiniListResponse response = new AlipayMiniListResponse();
            response.setViewName("List");
            response.setMallId(mallID);
            
            // 生成授权URL
            String authUrl = generateAlipayMiniAuthUrl(mallID);
            response.setAlipayMiniAuthUrl(authUrl);
            response.setSuccess(true);
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取支付宝小程序列表页面失败", ex);
            return ApiResponse.fail("获取支付宝小程序列表页面失败: " + ex.getMessage());
        }
    }

    @GetMapping("ListView")
    @Operation(summary = "获取列表数据")
    @CheckPermission(Permission.ALIPAY_MINI_AUTH_LIST)
    public ApiResponse<AlipayMiniListViewResponse> listView(@RequestParam("mallID") Long mallID) {
        try {
            AlipayMiniListViewResponse response = new AlipayMiniListViewResponse();

            // 调用OPService获取授权列表
            GetAppAuthListRequest request = new GetAppAuthListRequest();
            request.setMallID(mallID);
            // 支付宝小程序应用类型为2
            request.setAppTypeList(Arrays.asList(ALI_APP_BIZ_TYPE_MINI));
            ResultVO<List<AppAuthModel>> result = opServiceClient.getAppAuthList(request);

            if (result != null && result.code != null && result.code == 1 && result.data != null) {
                response.setList(result.data);
            } else {
                response.setList(new ArrayList<>());
            }

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取支付宝小程序列表数据失败", ex);
            return ApiResponse.fail("获取支付宝小程序列表数据失败: " + ex.getMessage());
        }
    }

    /**
     * 生成支付宝小程序授权URL
     */
    private String generateAlipayMiniAuthUrl(Long mallID) {
        try {
            AuthStateModel stateModel = new AuthStateModel();
            stateModel.setMallID(mallID);
            stateModel.setAppType(ALI_APP_BIZ_TYPE_MINI);
            
            String stateJson = objectMapper.writeValueAsString(stateModel);
            String stateBase64 = Base64.getEncoder().encodeToString(stateJson.getBytes());
            
            return alipayMiniAuthorizationUrl + "&state=" + stateBase64;
        } catch (Exception ex) {
            logger.error("生成支付宝小程序授权URL失败", ex);
            return alipayMiniAuthorizationUrl;
        }
    }
}
