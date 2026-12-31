package com.jd.mallcoo.open.tool.web.controller;

import com.jd.mallcoo.open.common.utils.MD5Util;
import com.jd.mallcoo.open.tool.web.response.ResponseModel;
import com.jd.mallcoo.open.tool.web.response.ResponseWrapper;
import com.jd.mallcoo.open.tool.web.response.SignatureResponse;
import io.swagger.annotations.Api;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.MediaType;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;
import org.springframework.web.client.RestTemplate;


@RestController
@RequestMapping("/tool")
@Api(tags = "工具控制器")
public class ToolController {

    private static final Logger logger = LoggerFactory.getLogger(ToolController.class);

    @Autowired
    private RestTemplate restTemplate;



    /**
     * Post提交
     * @param postUrl 提交URL
     * @param appID 应用ID
     * @param publicKey 公钥
     * @param privateKey 私钥
     * @param timeStamp 时间戳
     * @param jsonData 数据
     * @return 响应结果
     */
    @PostMapping(value = "/post/async")
    public ResponseEntity<ResponseWrapper> post(
            @RequestParam String postUrl,
            @RequestParam String appID,
            @RequestParam String publicKey,
            @RequestParam String privateKey,
            @RequestParam String timeStamp,
            @RequestParam String jsonData) {

        ResponseModel rModel = new ResponseModel();
        boolean result = true;
        String mess = "";

        String encryptString = "{publicKey:" + publicKey + ",timeStamp:" + timeStamp + ",data:" + jsonData + ",privateKey:" + privateKey + "}";
        String sign;
        try {
            sign = MD5Util.getMD5(encryptString);
        } catch (Exception e) {
            logger.error("getMD5 exception", e);
            mess = e.getMessage();
            return ResponseEntity.ok(new ResponseWrapper(result, rModel, mess));
        }
        org.springframework.http.HttpHeaders headers = new org.springframework.http.HttpHeaders();
        headers.setContentType(MediaType.APPLICATION_JSON);
        headers.add("AppID", appID);
        headers.add("TimeStamp", timeStamp);
        headers.add("PublicKey", publicKey);
        headers.add("Sign", sign);

        rModel.setRequestHeader(headers.toString());

        try {
            ResponseEntity<String> response = restTemplate.postForEntity(postUrl, jsonData, String.class);
            rModel.setResponseBody(response.getBody());
            rModel.setResponseHeader(response.getHeaders().toString());
            rModel.setStatusCodeInt(response.getStatusCodeValue());
            rModel.setStatusCodeDes(response.getStatusCode().toString());
        } catch (Exception e) {
            result = false;
            mess = e.getMessage();
        }

        return ResponseEntity.ok(new ResponseWrapper(result, rModel, mess));
    }

    /**
     * 生成签名字符串
     * @param publicKey 公钥
     * @param privateKey 私钥
     * @param timeStamp 时间戳
     * @param jsonData 数据
     * @return 签名结果
     */
    @PostMapping(value = "/post/signature")
    public ResponseEntity<SignatureResponse> postSignature(
            @RequestParam String publicKey,
            @RequestParam String privateKey,
            @RequestParam String timeStamp,
            @RequestParam String jsonData) {

        boolean result = true;
        String mess = "";
        String sign = "";

        try {
            String encryptString = "{publicKey:" + publicKey + ",timeStamp:" + timeStamp + ",data:" + jsonData + ",privateKey:" + privateKey + "}";
            sign = MD5Util.getMD5(encryptString);
        } catch (Exception e) {
            result = false;
            mess = e.getMessage();
        }

        return ResponseEntity.ok(new SignatureResponse(result, sign, mess));
    }

}
