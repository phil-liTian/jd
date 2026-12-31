package com.jd.mallcoo.open.api.web.service.bi;

import com.jd.mallcoo.open.api.web.client.ApiResponse;
import com.jd.mallcoo.open.api.web.client.bi.BIApiClient;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.bi.*;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.concurrent.CompletableFuture;

/**
 * BI Bookmark 服务
 * BI数据 访问量非常高
 */
@Slf4j
@Service
public class BIBookMarkService {

    @Autowired
    private BIApiClient biApiClient;

    /**
     * 获取事件结果
     * 事件分析
     */
    public CompletableFuture<APIResponse<BaseBookmarkModel>> getBookmarkEventResult(BookmarkEventResultRequest request) {
        return CompletableFuture.supplyAsync(() -> {
            if (request == null || request.getProjectId() == null || request.getProjectId() == 0
                    || StringUtils.isEmpty(request.getApiId())
                    || StringUtils.isEmpty(request.getStartDate())
                    || StringUtils.isEmpty(request.getEndDate())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常，请正确传入必填参数");
            }

            try {
                BIApiClient.BookmarkEventResultRequest apiRequest = new BIApiClient.BookmarkEventResultRequest();
                apiRequest.setProjectId(request.getProjectId());
                apiRequest.setApiId(request.getApiId());
                apiRequest.setStartDate(request.getStartDate());
                apiRequest.setEndDate(request.getEndDate());
                apiRequest.setHeader(convertHeader(request.getHeader()));

                ApiResponse<BIApiClient.BaseBookmarkResponse> response = biApiClient.getBookmarkEventResult(apiRequest);

                if (response.getCode() != ClientCode.SUCCESS.getCode()) {
                    return new APIResponse<>(response.getCode(), response.getMessage(), null);
                }

                BaseBookmarkModel data = new BaseBookmarkModel();
                data.setData(response.getData() != null ? response.getData().getData() : null);

                String message = "TraceID:" + (request.getHeader() != null ? request.getHeader().getTraceID() : "") + ";" + response.getMessage();
                return new APIResponse<>(ClientCode.SUCCESS.getCode(), message, data);
            } catch (Exception ex) {
                log.error("getBookmarkEventResult error", ex);
                return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
            }
        });
    }

    /**
     * 获取模板结果
     * 模板分析
     */
    public CompletableFuture<APIResponse<BaseBookmarkModel>> getBookmarkTemplateResult(BookmarkTemplateResultRequest request) {
        return CompletableFuture.supplyAsync(() -> {
            if (request == null || request.getProjectId() == null || request.getProjectId() == 0
                    || StringUtils.isEmpty(request.getApiId())
                    || StringUtils.isEmpty(request.getStartDate())
                    || StringUtils.isEmpty(request.getEndDate())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常，请正确传入必填参数");
            }

            try {
                BIApiClient.BookmarkTemplateResultRequest apiRequest = new BIApiClient.BookmarkTemplateResultRequest();
                apiRequest.setProjectId(request.getProjectId());
                apiRequest.setApiId(request.getApiId());
                apiRequest.setStartDate(request.getStartDate());
                apiRequest.setEndDate(request.getEndDate());
                apiRequest.setHeader(convertHeader(request.getHeader()));

                ApiResponse<BIApiClient.BaseBookmarkResponse> response = biApiClient.getBookmarkTemplateResult(apiRequest);

                if (response.getCode() != ClientCode.SUCCESS.getCode()) {
                    return new APIResponse<>(response.getCode(), response.getMessage(), null);
                }

                BaseBookmarkModel data = new BaseBookmarkModel();
                data.setData(response.getData() != null ? response.getData().getData() : null);

                String message = "TraceID:" + (request.getHeader() != null ? request.getHeader().getTraceID() : "") + ";" + response.getMessage();
                return new APIResponse<>(ClientCode.SUCCESS.getCode(), message, data);
            } catch (Exception ex) {
                log.error("getBookmarkTemplateResult error", ex);
                return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
            }
        });
    }

    /**
     * 获取分布结果
     * 分布分析
     */
    public CompletableFuture<APIResponse<BaseBookmarkModel>> getBookmarkScatterResult(BookmarkScatterResultRequest request) {
        return CompletableFuture.supplyAsync(() -> {
            if (request == null || request.getProjectId() == null || request.getProjectId() == 0
                    || StringUtils.isEmpty(request.getApiId())
                    || StringUtils.isEmpty(request.getStartDate())
                    || StringUtils.isEmpty(request.getEndDate())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常，请正确传入必填参数");
            }

            try {
                BIApiClient.BookmarkScatterResultRequest apiRequest = new BIApiClient.BookmarkScatterResultRequest();
                apiRequest.setProjectId(request.getProjectId());
                apiRequest.setApiId(request.getApiId());
                apiRequest.setStartDate(request.getStartDate());
                apiRequest.setEndDate(request.getEndDate());
                apiRequest.setHeader(convertHeader(request.getHeader()));

                ApiResponse<BIApiClient.BaseBookmarkResponse> response = biApiClient.getBookmarkScatterResult(apiRequest);

                if (response.getCode() != ClientCode.SUCCESS.getCode()) {
                    return new APIResponse<>(response.getCode(), response.getMessage(), null);
                }

                BaseBookmarkModel data = new BaseBookmarkModel();
                data.setData(response.getData() != null ? response.getData().getData() : null);

                String message = "TraceID:" + (request.getHeader() != null ? request.getHeader().getTraceID() : "") + ";" + response.getMessage();
                return new APIResponse<>(ClientCode.SUCCESS.getCode(), message, data);
            } catch (Exception ex) {
                log.error("getBookmarkScatterResult error", ex);
                return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
            }
        });
    }

    /**
     * 获取留存结果
     * 留存分析
     */
    public CompletableFuture<APIResponse<BaseBookmarkModel>> getBookmarkRetentionResult(BookmarkRetentionResultRequest request) {
        return CompletableFuture.supplyAsync(() -> {
            if (request == null || request.getProjectId() == null || request.getProjectId() == 0
                    || StringUtils.isEmpty(request.getApiId())
                    || StringUtils.isEmpty(request.getStartDate())
                    || StringUtils.isEmpty(request.getEndDate())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常，请正确传入必填参数");
            }

            try {
                BIApiClient.BookmarkRetentionResultRequest apiRequest = new BIApiClient.BookmarkRetentionResultRequest();
                apiRequest.setProjectId(request.getProjectId());
                apiRequest.setApiId(request.getApiId());
                apiRequest.setStartDate(request.getStartDate());
                apiRequest.setEndDate(request.getEndDate());
                apiRequest.setHeader(convertHeader(request.getHeader()));

                ApiResponse<BIApiClient.BaseBookmarkResponse> response = biApiClient.getBookmarkRetentionResult(apiRequest);

                if (response.getCode() != ClientCode.SUCCESS.getCode()) {
                    return new APIResponse<>(response.getCode(), response.getMessage(), null);
                }

                BaseBookmarkModel data = new BaseBookmarkModel();
                data.setData(response.getData() != null ? response.getData().getData() : null);

                String message = "TraceID:" + (request.getHeader() != null ? request.getHeader().getTraceID() : "") + ";" + response.getMessage();
                return new APIResponse<>(ClientCode.SUCCESS.getCode(), message, data);
            } catch (Exception ex) {
                log.error("getBookmarkRetentionResult error", ex);
                return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
            }
        });
    }

    /**
     * 获取漏斗结果
     * 漏斗分析
     */
    public CompletableFuture<APIResponse<BaseBookmarkModel>> getBookmarkFunnelResult(BookmarkFunnelResultRequest request) {
        return CompletableFuture.supplyAsync(() -> {
            if (request == null || request.getProjectId() == null || request.getProjectId() == 0
                    || StringUtils.isEmpty(request.getApiId())
                    || StringUtils.isEmpty(request.getStartDate())
                    || StringUtils.isEmpty(request.getEndDate())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常，请正确传入必填参数");
            }

            try {
                BIApiClient.BookmarkFunnelResultRequest apiRequest = new BIApiClient.BookmarkFunnelResultRequest();
                apiRequest.setProjectId(request.getProjectId());
                apiRequest.setApiId(request.getApiId());
                apiRequest.setStartDate(request.getStartDate());
                apiRequest.setEndDate(request.getEndDate());
                apiRequest.setHeader(convertHeader(request.getHeader()));

                ApiResponse<BIApiClient.BaseBookmarkResponse> response = biApiClient.getBookmarkFunnelResult(apiRequest);

                if (response.getCode() != ClientCode.SUCCESS.getCode()) {
                    return new APIResponse<>(response.getCode(), response.getMessage(), null);
                }

                BaseBookmarkModel data = new BaseBookmarkModel();
                data.setData(response.getData() != null ? response.getData().getData() : null);

                String message = "TraceID:" + (request.getHeader() != null ? request.getHeader().getTraceID() : "") + ";" + response.getMessage();
                return new APIResponse<>(ClientCode.SUCCESS.getCode(), message, data);
            } catch (Exception ex) {
                log.error("getBookmarkFunnelResult error", ex);
                return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
            }
        });
    }

    /**
     * 获取关联结果
     * 关联分析
     */
    public CompletableFuture<APIResponse<BaseBookmarkModel>> getBookmarkAssociationResult(BookmarkAssociationResultRequest request) {
        return CompletableFuture.supplyAsync(() -> {
            if (request == null || request.getProjectId() == null || request.getProjectId() == 0
                    || StringUtils.isEmpty(request.getApiId())
                    || StringUtils.isEmpty(request.getStartDate())
                    || StringUtils.isEmpty(request.getEndDate())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常，请正确传入必填参数");
            }

            try {
                BIApiClient.BookmarkAssociationResultRequest apiRequest = new BIApiClient.BookmarkAssociationResultRequest();
                apiRequest.setProjectId(request.getProjectId());
                apiRequest.setApiId(request.getApiId());
                apiRequest.setStartDate(request.getStartDate());
                apiRequest.setEndDate(request.getEndDate());
                apiRequest.setHeader(convertHeader(request.getHeader()));

                ApiResponse<BIApiClient.BaseBookmarkResponse> response = biApiClient.getBookmarkAssociationResult(apiRequest);

                if (response.getCode() != ClientCode.SUCCESS.getCode()) {
                    return new APIResponse<>(response.getCode(), response.getMessage(), null);
                }

                BaseBookmarkModel data = new BaseBookmarkModel();
                data.setData(response.getData() != null ? response.getData().getData() : null);

                String message = "TraceID:" + (request.getHeader() != null ? request.getHeader().getTraceID() : "") + ";" + response.getMessage();
                return new APIResponse<>(ClientCode.SUCCESS.getCode(), message, data);
            } catch (Exception ex) {
                log.error("getBookmarkAssociationResult error", ex);
                return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
            }
        });
    }

    /**
     * 获取属性结果
     * 属性分析
     */
    public CompletableFuture<APIResponse<BaseBookmarkModel>> getBookmarkAttributeResult(BookmarkAttributeResultRequest request) {
        return CompletableFuture.supplyAsync(() -> {
            if (request == null || request.getProjectId() == null || request.getProjectId() == 0
                    || StringUtils.isEmpty(request.getApiId())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常，请正确传入必填参数");
            }

            try {
                BIApiClient.BookmarkAttributeResultRequest apiRequest = new BIApiClient.BookmarkAttributeResultRequest();
                apiRequest.setProjectId(request.getProjectId());
                apiRequest.setApiId(request.getApiId());
                apiRequest.setHeader(convertHeader(request.getHeader()));

                ApiResponse<BIApiClient.BaseBookmarkResponse> response = biApiClient.getBookmarkAttributeResult(apiRequest);

                if (response.getCode() != ClientCode.SUCCESS.getCode()) {
                    return new APIResponse<>(response.getCode(), response.getMessage(), null);
                }

                BaseBookmarkModel data = new BaseBookmarkModel();
                data.setData(response.getData() != null ? response.getData().getData() : null);

                String message = "TraceID:" + (request.getHeader() != null ? request.getHeader().getTraceID() : "") + ";" + response.getMessage();
                return new APIResponse<>(ClientCode.SUCCESS.getCode(), message, data);
            } catch (Exception ex) {
                log.error("getBookmarkAttributeResult error", ex);
                return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
            }
        });
    }

    /**
     * 转换Header信息
     */
    private BIApiClient.HeaderInfo convertHeader(Header header) {
        if (header == null) {
            return null;
        }
        BIApiClient.HeaderInfo headerInfo = new BIApiClient.HeaderInfo();
        headerInfo.setTraceID(header.getTraceID());
        return headerInfo;
    }
}
