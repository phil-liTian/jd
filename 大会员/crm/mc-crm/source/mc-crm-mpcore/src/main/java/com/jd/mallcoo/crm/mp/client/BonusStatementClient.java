package com.jd.mallcoo.crm.mp.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.crm.mp.client.model.bonusStatementClient.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author zhongjianxian
 * @date 2023-03-13
 */
@RetrofitClient(baseUrl = "${bonusStatement.api.url:http://localhost:9999/}")
public interface BonusStatementClient {

    /**
     * 保存结算单位分摊比例配置
     * @param request
     * @return
     */
    @POST("statementUnit/saveRateConfig")
    ResultVO<BizResult> saveStatementUnitRateConfig(@Body SaveStatementUnitRateConfigRequest request);
    /**
     * 保存结算单位
     * @param request
     * @return
     */
    @POST("statementUnit/save")
    ResultVO<BizResult> saveStatementUnit(@Body SaveStatementUnitRequest request);
    /**
     * 获取结算单位列表
     * @param request
     * @return
     */
    @POST("statementUnit/getList")
    ResultVO<BizResult<Page<StatementUnitDto>>> getStatementUnitList(@Body GetStatementUnitListRequest request);
    /**
     * 获取结算单位
     * @param request
     * @return
     */
    @POST("statementUnit/get")
    ResultVO<BizResult<StatementUnitDto>> getStatementUnit(@Body GetStatementUnitRequest request);
    /**
     * 删除结算单位
     * @param request
     * @return
     */
    @POST("statementUnit/delete")
    ResultVO<BizResult<Boolean>> delStatementUnit(@Body DelStatementUnitRequest request);
    /**
     * 积分结算单重新计算
     * @param request
     * @return
     */
    @POST("bonusStatement/reCalculte")
    ResultVO<BizResult> reCalculteBonusStatement(@Body ReCalculteBonusStatementRequest request);
    /**
     * 获取积分结算单列表
     * @param request
     * @return
     */
    @POST("bonusStatement/getList")
    ResultVO<BizResult<Page<BonusStatementDto>>> getBonusStatementList(@Body GetBonusStatementListRequest request);
    /**
     * 导出积分结算单
     * @param request
     * @return
     */
    @POST("bonusStatement/exportExcels")
    ResultVO<BizResult> exportExcelsBonusStatement(@Body ExportExcelsBonusStatementRequest request);
    /**
     * 全局配置保存
     * @param request
     * @return
     */
    @POST("globalConfig/save")
    ResultVO<BizResult> saveGlobalConfig(@Body SaveGlobalConfigRequest request);
    /**
     * 全局配置获取
     * @param request
     * @return
     */
    @POST("globalConfig/get")
    ResultVO<BizResult<GlobalConfigDto>> getGlobalConfig(@Body GetGlobalConfigRequest request);
    /**
     * 查询已经配置过结算单位的商户列表
     * @param request
     * @return
     */
    @POST("/statementUnit/getOldShopList")
    ResultVO<BizResult<List<Long>>> getOldShopList(@Body GetOldShopListRequest request);
}
