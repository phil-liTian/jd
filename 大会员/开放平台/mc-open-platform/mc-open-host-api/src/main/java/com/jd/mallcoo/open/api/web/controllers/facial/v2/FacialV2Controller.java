package com.jd.mallcoo.open.api.web.controllers.facial.v2;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.facial.param.v2.BindUserFaceParamV2;
import com.jd.mallcoo.open.api.web.model.facial.param.v2.GetUserByFaceParamV2;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.user.model.OpenUserModel;
import com.jd.mallcoo.open.api.web.service.facial.FacialServiceV2;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.concurrent.CompletableFuture;

/**
 * 人脸识别控制器 V2
 * @author converted from C#
 */
@Api(tags = "人脸识别接口 V2")
@RestController
@RequestMapping("Facial/V2")
public class FacialV2Controller extends BaseController {

    @Autowired
    private FacialServiceV2 facialServiceV2;

    /**
     * 绑定人脸与用户关系
     * @param param 绑定参数
     * @return 用户信息
     */
    @ApiOperation("绑定人脸与用户关系")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Bind/UserFace")
    public CompletableFuture<APIResponse<OpenUserModel>> bindUserFace(@RequestBody BindUserFaceParamV2 param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return CompletableFuture.completedFuture(ResponseBuilder.create(ClientCode.ERROR));
        }

        return facialServiceV2.bindUserFace(basicInfo, param);
    }

    /**
     * 通过人脸获取用户信息
     * @param param 查询参数
     * @return 用户信息
     */
    @ApiOperation("通过人脸获取用户信息")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/User/ByFace")
    public CompletableFuture<APIResponse<OpenUserModel>> getUserByFace(@RequestBody GetUserByFaceParamV2 param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return CompletableFuture.completedFuture(ResponseBuilder.create(ClientCode.ERROR));
        }

        return facialServiceV2.getUserByFace(basicInfo, param);
    }
}
