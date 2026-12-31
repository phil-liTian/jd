package com.jd.paas.custom.mp.core.client.mp;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.mall.contract.service.GetExportRequest;
import com.jd.mallcoo.mall.contract.service.UpdateExportRequest;
import com.jd.mallcoo.mall.contract.service.dto.ExportSimDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2022/12/7 15:45
 * @desc : 文件描述
 */
@RetrofitClient(baseUrl = "${mp.service.url:https://mp.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface MpServiceClient {
    /**
     * 加入导出队列
     * @param request
     * @return
     */
    @POST("export/addExport")
    ResultVO<BizResult<ExportSimDTO>> addExport(@Body AddExportRequest request);

    /**
     * 获取排列数据并修改状态
     * @param request
     * @return
     */
    @POST("export/getExport")
    ResultVO<BizResult<ExportResultDTO>> getExport(@Body GetExportRequest request);

    /**
     * 更新导出队列
     * @param request
     * @return
     */
    @POST("export/updateExport")
    ResultVO<BizResult> updateExport(@Body UpdateExportRequest request);

    /**
     * 根据编码获取基础数据列表
     * @param request
     * @return
     */
    @POST("basicData/getList/byCode")
    ResultVO<BizResult<List<BasicDataDTO>>> getBasicDataListByCode(@Body BasicDataGetListByCodeRequest request);
}
