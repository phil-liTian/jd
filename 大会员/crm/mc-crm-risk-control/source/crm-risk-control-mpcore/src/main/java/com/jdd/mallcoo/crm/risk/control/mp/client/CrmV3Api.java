package com.jdd.mallcoo.crm.risk.control.mp.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3.*;
import com.jdd.mallcoo.crm.risk.control.mp.domain.ActiveProjectListRequest;
import com.jdd.mallcoo.crm.risk.control.mp.domain.ActiveUserRequest;
import retrofit2.http.Body;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.Query;

import java.util.List;

/**
 * crm3.0相关接口定义
 *
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@RetrofitClient(baseUrl = "${crm.api.url}", connectTimeoutMs = 10000, readTimeoutMs = 10000, writeTimeoutMs = 10000, poolName = "crm")
//@Intercept(handler = TraceInterceptor.class, include = {"/**"})
public interface CrmV3Api {

    /**
     * 查询项目下的商户列表
     *
     * @param projectId 项目id
     * @return
     */
    @GET("/shop/simple/list")
    ResultVO<BizResult<List<ShopSimpleVO>>> listShops(@Query("projectId") Long projectId);

    /**
     * 查询项目下的一级业态列表
     *
     * @param projectId 项目id
     * @return
     */
    @GET("/category/simple/top/list")
    ResultVO<BizResult<List<CategorySimpleVO>>> listTopCategory(@Query("projectId") Long projectId);

    /**
     * 查询用户简要信息
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @param mobile    手机号
     * @return
     */
    @GET("/user/simple/get")
    ResultVO<BizResult<UserSimpleVO>> getUserSimple(@Query("groupId") Long groupId, @Query("projectId") Long projectId, @Query("mobile") String mobile);

    /**
     * 查询用户简要信息
     *
     * @param userId    用户id
     * @param projectId 项目id
     * @return
     */
    @GET("/user/simple/getbyuserid")
    ResultVO<BizResult<UserSimpleVO>> getUserSimple(@Query("userId") Long userId, @Query("projectId") Long projectId);

    /**
     * 查询超上限积分待审核条数
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @return
     */
    @GET("/getUnAuditBonusCount")
    ResultVO<BizResult<Long>> getBonusHistoryUserUnAuditCount(@Query("groupId") Long groupId, @Query("projectId") Long projectId);

    /**
     * 查询集团下的项目列表
     *
     * @param groupId 集团id
     * @return
     */
    @GET("/getProjectsByGroupId")
    ResultVO<BizResult<List<ProjectVO>>> getProjectsByGroupId(@Query("groupId") Long groupId);

    /**
     * 查询项目
     *
     * @param projectId 项目id
     * @return
     */
    @GET("/getProjectById")
    ResultVO<BizResult<ProjectInfoVO>> getProject(@Query("id") Long projectId);

    /**
     * 标记用户为黑白名单
     *
     * @param request
     * @return
     */
    @POST("/updateUserBlackWhite")
    ResultVO<BizResult> updateUserBlackWhite(@Body UserBlackWhiteRequest request);

    /**
     * 激活用户项目
     *
     * @param request
     * @return
     */
    @POST("/activeProjectList")
    ResultVO<BizResult> activeProjectList(@Body ActiveProjectListRequest request);

    /**
     * 激活用户项目
     *
     * @param request
     * @return
     */
    @POST("/activeProject")
    ResultVO<BizResult> activeProject(@Body ActiveUserRequest request);

    /**
     * 标记用户为黑白名单,List操作
     *
     * @param request
     * @return
     */
    @POST("/updateUserBlackWhiteList")
    ResultVO<BizResult> updateUserBlackWhiteList(@Body UserBlackWhiteListRequest request);


    /**
     * 查询用户简要信息-List
     * @return
     */
    @POST("/user/simple/getbyuseridsmobilesList")
    ResultVO<BizResult<List<UserSimpleVO>>> getUserSimpleList(@Body UserSimpleListRequest request);

    /**
     * 插入导出任务
     * @param request
     * @return
     */
    @POST("/exportTaskInsert")
    ResultVO<BizResult> exportTaskInsert(@Body ExportTaskSaveRequest request);



}
