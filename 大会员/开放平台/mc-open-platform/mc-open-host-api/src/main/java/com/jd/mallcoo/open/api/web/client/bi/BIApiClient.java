package com.jd.mallcoo.open.api.web.client.bi;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.api.web.client.ApiResponse;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.Header;
import retrofit2.http.POST;

import java.util.List;

import lombok.Data;

/**
 * BI数据API客户端
 */
@RetrofitClient(baseUrl = "${bi.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface BIApiClient {

    /**
     * 获取商场标签
     */
    @POST("Query/GetMallTags")
    ApiResponse<List<MallTagResponse>> getMallTags(@Body MallTagsRequest request);

    /**
     * 获取分组人数
     */
    @POST("Query/TagExecuteResult")
    ApiResponse<SegmentResponse> getSegment(@Body SegmentRequest request);

    /**
     * 导入事件数据
     */
    @POST("api/ImportEvent")
    ApiResponse<WhaleResponse> importEvent(@Body WhaleRequest request);

    /**
     * 导入店铺数据
     */
    @POST("api/ImportShop")
    ApiResponse<WhaleResponse> importShop(@Body WhaleRequest request);

    /**
     * 获取用户标签
     */
    @POST("Query/GetUserTags")
    ApiResponse<List<UserTagResponse>> getUserTags(@Body UserTagsRequest request);

    /**
     * 批量导入用户标签
     */
    @POST("api/UserTag/Import")
    ApiResponse<Void> importTagsBatch(@Body List<TagRequest> tagList);

    /**
     * 批量删除用户标签
     */
    @POST("api/UserTag/Delete")
    ApiResponse<Void> deleteTagsBatch(@Body List<TagRequest> tagList);

    /**
     * BI回调
     */
    @POST("webhook/callback")
    ApiResponse<Void> callbackBIOpenApi(@Body CallbackRequest request);

    /**
     * 获取事件分析结果
     */
    @POST("Query/GetBookmarkEventResult")
    ApiResponse<BaseBookmarkResponse> getBookmarkEventResult(@Body BookmarkEventResultRequest request);

    /**
     * 获取模板分析结果
     */
    @POST("Query/GetBookmarkTemplateResult")
    ApiResponse<BaseBookmarkResponse> getBookmarkTemplateResult(@Body BookmarkTemplateResultRequest request);

    /**
     * 获取分布分析结果
     */
    @POST("Query/GetBookmarkScatterResult")
    ApiResponse<BaseBookmarkResponse> getBookmarkScatterResult(@Body BookmarkScatterResultRequest request);

    /**
     * 获取留存分析结果
     */
    @POST("Query/GetBookmarkRetentionResult")
    ApiResponse<BaseBookmarkResponse> getBookmarkRetentionResult(@Body BookmarkRetentionResultRequest request);

    /**
     * 获取漏斗分析结果
     */
    @POST("Query/GetBookmarkFunnelResult")
    ApiResponse<BaseBookmarkResponse> getBookmarkFunnelResult(@Body BookmarkFunnelResultRequest request);

    /**
     * 获取关联分析结果
     */
    @POST("Query/GetBookmarkAssociationResult")
    ApiResponse<BaseBookmarkResponse> getBookmarkAssociationResult(@Body BookmarkAssociationResultRequest request);

    /**
     * 获取属性分析结果
     */
    @POST("Query/GetBookmarkAttributeResult")
    ApiResponse<BaseBookmarkResponse> getBookmarkAttributeResult(@Body BookmarkAttributeResultRequest request);

    // ========== Request/Response Models ==========

    @Data
    public static class MallTagsRequest {
        private Long mallID;
        private Boolean isShowGroup;
    }

    @Data
    public static class MallTagResponse {
        private Long projectId;
        private String projectName;
        private Integer projectType;
        private Object defaultTags;
        private Object customTags;
        private Object thirdPartyTags;
    }

    @Data
    public static class SegmentRequest {
        private Long segmentID;
    }

    @Data
    public static class SegmentResponse {
        private String name;
        private Integer executeCount;
    }

    @Data
    public static class WhaleRequest {
        private Long mallId;
        private Integer eventType;
        private String body;
        private String appId;
    }

    @Data
    public static class WhaleResponse {
        private String traceID;
    }

    @Data
    public static class UserTagsRequest {
        private Long mallid;
        private Long uid;
        private Boolean isgroup;
    }

    @Data
    public static class UserTagResponse {
        private String tag_name;
        private String tag_group;
        private String tag_category;
    }

    @Data
    public static class TagRequest {
        private Long mallId;
        private Long userId;
        private String tagGroup;
        private String tagName;
        private String tagValue;
    }

    @Data
    public static class CallbackRequest {
        private String url;
        private String method;
        private Object data;
    }

    @Data
    public static class BookmarkEventResultRequest {
        private Long projectId;
        private String apiId;
        private String startDate;
        private String endDate;
        private HeaderInfo header;
    }

    @Data
    public static class BookmarkTemplateResultRequest {
        private Long projectId;
        private String apiId;
        private String startDate;
        private String endDate;
        private HeaderInfo header;
    }

    @Data
    public static class BookmarkScatterResultRequest {
        private Long projectId;
        private String apiId;
        private String startDate;
        private String endDate;
        private HeaderInfo header;
    }

    @Data
    public static class BookmarkRetentionResultRequest {
        private Long projectId;
        private String apiId;
        private String startDate;
        private String endDate;
        private HeaderInfo header;
    }

    @Data
    public static class BookmarkFunnelResultRequest {
        private Long projectId;
        private String apiId;
        private String startDate;
        private String endDate;
        private HeaderInfo header;
    }

    @Data
    public static class BookmarkAssociationResultRequest {
        private Long projectId;
        private String apiId;
        private String startDate;
        private String endDate;
        private HeaderInfo header;
    }

    @Data
    public static class BookmarkAttributeResultRequest {
        private Long projectId;
        private String apiId;
        private HeaderInfo header;
    }

    @Data
    public static class HeaderInfo {
        private String traceID;
    }

    @Data
    public static class BaseBookmarkResponse {
        private Object data;
    }
}
