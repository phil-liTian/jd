package com.jd.mallcoo.open.api.web.service.bi;

import com.jd.mallcoo.open.api.web.client.ApiResponse;
import com.jd.mallcoo.open.api.web.client.bi.BIApiClient;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.bi.MallTagModel;
import com.jd.mallcoo.open.api.web.model.bi.MallTagsParam;
import com.jd.mallcoo.open.api.web.model.bi.SegmentModel;
import com.jd.mallcoo.open.api.web.model.bi.SegmentParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;

/**
 * BI Project 服务
 * BI项目数据 访问量非常高
 */
@Slf4j
@Service
public class BIProjectService {

    @Autowired
    private BIApiClient biApiClient;

    /**
     * 获取商场标签
     * 项目标签列表查询
     * 一年3次
     */
    public CompletableFuture<APIResponse<List<MallTagModel>>> getMallTags(MallTagsParam param, Long mallID) {
        return CompletableFuture.supplyAsync(() -> {
            if (param == null) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常，请正确传入必填参数");
            }

            try {
                BIApiClient.MallTagsRequest request = new BIApiClient.MallTagsRequest();
                request.setMallID(mallID);
                request.setIsShowGroup(param.getIsShowGroup());

                ApiResponse<List<BIApiClient.MallTagResponse>> response = biApiClient.getMallTags(request);

                if (response.getCode() != ClientCode.SUCCESS.getCode()) {
                    return new APIResponse<>(response.getCode(), response.getMessage(), null);
                }

                List<MallTagModel> data = response.getData().stream()
                        .map(x -> {
                            MallTagModel model = new MallTagModel();
                            model.setProjectId(x.getProjectId());
                            model.setProjectName(x.getProjectName());
                            model.setProjectType(x.getProjectType());
                            model.setDefaultTags(x.getDefaultTags());
                            model.setCustomTags(x.getCustomTags());
                            model.setThirdPartyTags(x.getThirdPartyTags());
                            return model;
                        })
                        .collect(Collectors.toList());

                return new APIResponse<>(ClientCode.SUCCESS.getCode(), response.getMessage(), data);
            } catch (Exception ex) {
                log.error("getMallTags error", ex);
                return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
            }
        });
    }

    /**
     * 获取分组
     * 获取项目标签人数
     */
    public CompletableFuture<APIResponse<SegmentModel>> getSegment(SegmentParam param) {
        return CompletableFuture.supplyAsync(() -> {
            if (param == null) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常，请正确传入必填参数");
            }

            try {
                BIApiClient.SegmentRequest request = new BIApiClient.SegmentRequest();
                request.setSegmentID(param.getSegmentID());

                ApiResponse<BIApiClient.SegmentResponse> response = biApiClient.getSegment(request);

                if (response.getCode() != ClientCode.SUCCESS.getCode()) {
                    return new APIResponse<>(response.getCode(), response.getMessage(), null);
                }

                SegmentModel segment = new SegmentModel();
                segment.setName(response.getData().getName());
                segment.setExecuteCount(response.getData().getExecuteCount());

                return new APIResponse<>(ClientCode.SUCCESS.getCode(), response.getMessage(), segment);
            } catch (Exception ex) {
                log.error("getSegment error", ex);
                return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
            }
        });
    }
}
