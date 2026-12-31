package com.jdd.mallcoo.crm.risk.control.mp.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.*;
import com.jdd.mallcoo.risk.control.common.encrypt.Encrypt;
import com.jdd.mallcoo.risk.control.common.encrypt.EncryptInterceptor;
import com.jdd.mallcoo.risk.control.common.vo.CrmV2Result;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * crm2.0相关接口定义
 *
 * @author yuanchengman
 * @date 2020-12-09
 */
@RetrofitClient(baseUrl = "${crm.api.url}", connectTimeoutMs = 10000, readTimeoutMs = 10000, writeTimeoutMs = 10000)
//@Intercept(handler = TraceInterceptor.class, include = {"/**"})
@Encrypt(handler = EncryptInterceptor.class)
public interface CrmV2Api {
    /**
     * 查询项目
     *
     * @param request
     * @return
     */
    @POST("/Mall/GetMallList")
    CrmV2Result<List<ProjectInfo2VO>> getProjectList(@Body ProjectInfo2Request request);

    /**
     * 查询商户列表
     *
     * @param request
     * @return
     */
    @POST("/Shop/GetShopList")
    CrmV2Result<List<ShopSimple2VO>> getShopList(@Body ShopSimpleQueryRequest request);

    /**
     * 查询业态列表
     *
     * @param request
     * @return
     */
    @POST("/MallCategory/GetMallCategoryList")
    CrmV2Result<List<CategorySimple2VO>> getCategoryList(@Body CategorySimple2QueryRequest request);

    /**
     * 标记用户为黑白名单
     *
     * @param request
     * @return
     */
    @POST("/Member/ChangeUserAccessType")
    CrmV2Result updateUserBlackWhite(@Body UserBlackWhite2Request request);

    /**
     * 查询超上限积分待审核条数
     *
     * @param request
     * @return
     */
    @POST("/Bonus/GetBonusLimit")
    CrmV2Result<BonusLimitVO> getBonusHistoryUserUnAuditCount(@Body BonusLimitQueryRequest request);

    /**
     * 查询会员
     *
     * @param request
     * @return
     */
    @POST("/Member/GetMember")
    CrmV2Result<MemberVO> getMember(@Body MemberQueryRequest request);

    /**
     * 查询项目
     *
     * @param request
     * @return
     */
    @POST("/Mall/GetMall")
    CrmV2Result<ProjectExVO> getProject(@Body ProjectQueryRequest request);
}
