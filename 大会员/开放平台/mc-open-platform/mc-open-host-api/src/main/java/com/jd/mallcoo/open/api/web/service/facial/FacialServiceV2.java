package com.jd.mallcoo.open.api.web.service.facial;

import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.facial.param.v2.BindUserFaceParamV2;
import com.jd.mallcoo.open.api.web.model.facial.param.v2.GetUserByFaceParamV2;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.user.model.OpenUserModel;
import org.springframework.stereotype.Service;

import java.util.concurrent.CompletableFuture;

/**
 * 人脸识别服务 V2
 * 注意: 这里两个接口今年都没有访问量，所以先不实现，by wulefu 2023-11-03
 */
@Service
public class FacialServiceV2 {

    //#region  实例化
    ///// <summary>
    ///// OpenUserService
    ///// </summary>
    //private OpenUserService openUserService = new OpenUserService();
    //#endregion

    /**
     * 绑定人脸与用户关系 V2
     * 注意: 接口暂无访问量，暂不实现
     * V2版本与V1的区别: V2版本直接使用FaceImg，不需要上传图片
     *
     * @param basicInfo 开发者基础信息
     * @param param 绑定参数
     * @return 用户信息
     */
    public CompletableFuture<APIResponse<OpenUserModel>> bindUserFace(BasicInfo basicInfo, BindUserFaceParamV2 param) {
        // TODO: 实现绑定人脸与用户关系的业务逻辑(V2版本)
        // 原C#实现已注释，等待有访问量后再实现
        // V2版本不需要上传图片，直接使用FaceImg参数
        return CompletableFuture.completedFuture(APIResponse.success(new OpenUserModel()));
    }

    /**
     * 通过人脸获取用户信息 V2
     * 注意: 接口暂无访问量，暂不实现
     * V2版本与V1的区别: V2版本简化了逻辑，直接调用API
     *
     * @param basicInfo 开发者基础信息
     * @param param 查询参数
     * @return 用户信息
     */
    public CompletableFuture<APIResponse<OpenUserModel>> getUserByFace(BasicInfo basicInfo, GetUserByFaceParamV2 param) {
        // TODO: 实现通过人脸获取用户信息的业务逻辑(V2版本)
        // 原C#实现已注释，等待有访问量后再实现
        // V2版本简化了查询逻辑，一次性调用API
        return CompletableFuture.completedFuture(APIResponse.success(new OpenUserModel()));
    }
}
