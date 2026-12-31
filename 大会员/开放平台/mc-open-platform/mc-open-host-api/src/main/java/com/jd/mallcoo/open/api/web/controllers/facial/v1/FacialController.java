package com.jd.mallcoo.open.api.web.controllers.facial.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.facial.param.v1.BindUserFaceParam;
import com.jd.mallcoo.open.api.web.model.facial.param.v1.GetUserByFaceParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.user.model.OpenUserModel;
import com.jd.mallcoo.open.api.web.service.facial.FacialService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.concurrent.CompletableFuture;

/**
 * 人脸识别控制器 V1
 * @author converted from C#
 */
@Api(tags = "人脸识别接口 V1")
@RestController
@RequestMapping("Facial/V1")
public class FacialController extends BaseController {

    @Autowired
    private FacialService facialService;

    /**
     * 绑定人脸与用户关系
     * @param param 绑定参数
     * @return 用户信息
     */
    @ApiOperation("绑定人脸与用户关系")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Bind/UserFace")
    public CompletableFuture<APIResponse<OpenUserModel>> bindUserFace(@RequestBody BindUserFaceParam param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return CompletableFuture.completedFuture(ResponseBuilder.create(ClientCode.ERROR));
        }

        return facialService.bindUserFace(basicInfo, param);
    }

    /**
     * 通过人脸获取用户信息
     * @param param 查询参数
     * @return 用户信息
     */
    @ApiOperation("通过人脸获取用户信息")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/User/ByFace")
    public CompletableFuture<APIResponse<OpenUserModel>> getUserByFace(@RequestBody GetUserByFaceParam param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return CompletableFuture.completedFuture(ResponseBuilder.create(ClientCode.ERROR));
        }

        return facialService.getUserByFace(basicInfo, param);
    }
}
