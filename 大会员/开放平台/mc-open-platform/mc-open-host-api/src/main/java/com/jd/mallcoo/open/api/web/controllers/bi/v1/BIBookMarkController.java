package com.jd.mallcoo.open.api.web.controllers.bi.v1;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.bi.*;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.bi.BIBookMarkService;
import com.jd.mallcoo.open.core.mongo.open.annotation.AddApiLogAspect;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;
import java.util.concurrent.ExecutionException;

/**
 * BI数据 - Bookmark
 * @author converted from C#
 */
@Api(tags = "BI数据 - Bookmark")
@RestController
@RequestMapping("BI/BookMark/V1")
public class BIBookMarkController extends BaseController {

    @Autowired
    private BIBookMarkService biBookMarkService;

    private static final String BASIC_INFO = "BasicInfo";

    /**
     * 事件分析
     */
    @ApiOperation("事件分析")
    @PostMapping("/Get/EventResult")
    @OpenAuthCheck(clientName = "OpenApi")
    @AddApiLogAspect
    public APIResponse<BaseBookmarkModel> getBookmarkEventResult(@RequestBody CommonParam param)
            throws ExecutionException, InterruptedException {
        try {
            String paramRequest = URLDecoder.decode(param.getParam(), StandardCharsets.UTF_8);
            ObjectMapper mapper = new ObjectMapper();
            BookmarkEventResultRequest request = mapper.readValue(paramRequest, BookmarkEventResultRequest.class);

            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
            }

            return biBookMarkService.getBookmarkEventResult(request).get();
        } catch (Exception e) {
            logger.error("Error in getBookmarkEventResult", e);
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }

    /**
     * 模板分析
     */
    @ApiOperation("模板分析")
    @PostMapping("/Get/TemplateResult")
    @OpenAuthCheck(clientName = "OpenApi")
    @AddApiLogAspect
    public APIResponse<BaseBookmarkModel> getBookmarkTemplateResult(@RequestBody CommonParam param)
            throws ExecutionException, InterruptedException {
        try {
            String paramRequest = URLDecoder.decode(param.getParam(), StandardCharsets.UTF_8);
            ObjectMapper mapper = new ObjectMapper();
            BookmarkTemplateResultRequest request = mapper.readValue(paramRequest, BookmarkTemplateResultRequest.class);

            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
            }

            return biBookMarkService.getBookmarkTemplateResult(request).get();
        } catch (Exception e) {
            logger.error("Error in getBookmarkTemplateResult", e);
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }

    /**
     * 分布分析
     */
    @ApiOperation("分布分析")
    @PostMapping("/Get/ScatterResult")
    @OpenAuthCheck(clientName = "OpenApi")
    @AddApiLogAspect
    public APIResponse<BaseBookmarkModel> getBookmarkScatterResult(@RequestBody CommonParam param)
            throws ExecutionException, InterruptedException {
        try {
            String paramRequest = URLDecoder.decode(param.getParam(), StandardCharsets.UTF_8);
            ObjectMapper mapper = new ObjectMapper();
            BookmarkScatterResultRequest request = mapper.readValue(paramRequest, BookmarkScatterResultRequest.class);

            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
            }

            return biBookMarkService.getBookmarkScatterResult(request).get();
        } catch (Exception e) {
            logger.error("Error in getBookmarkScatterResult", e);
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }

    /**
     * 留存分析
     */
    @ApiOperation("留存分析")
    @PostMapping("/Get/RetentionResult")
    @OpenAuthCheck(clientName = "OpenApi")
    @AddApiLogAspect
    public APIResponse<BaseBookmarkModel> getBookmarkRetentionResult(@RequestBody CommonParam param)
            throws ExecutionException, InterruptedException {
        try {
            String paramRequest = URLDecoder.decode(param.getParam(), StandardCharsets.UTF_8);
            ObjectMapper mapper = new ObjectMapper();
            BookmarkRetentionResultRequest request = mapper.readValue(paramRequest, BookmarkRetentionResultRequest.class);

            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
            }

            return biBookMarkService.getBookmarkRetentionResult(request).get();
        } catch (Exception e) {
            logger.error("Error in getBookmarkRetentionResult", e);
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }

    /**
     * 漏斗分析
     */
    @ApiOperation("漏斗分析")
    @PostMapping("/Get/FunnelResult")
    @OpenAuthCheck(clientName = "OpenApi")
    @AddApiLogAspect
    public APIResponse<BaseBookmarkModel> getBookmarkFunnelResult(@RequestBody CommonParam param)
            throws ExecutionException, InterruptedException {
        try {
            String paramRequest = URLDecoder.decode(param.getParam(), StandardCharsets.UTF_8);
            ObjectMapper mapper = new ObjectMapper();
            BookmarkFunnelResultRequest request = mapper.readValue(paramRequest, BookmarkFunnelResultRequest.class);

            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
            }

            return biBookMarkService.getBookmarkFunnelResult(request).get();
        } catch (Exception e) {
            logger.error("Error in getBookmarkFunnelResult", e);
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }

    /**
     * 关联分析
     */
    @ApiOperation("关联分析")
    @PostMapping("/Get/AssociationResult")
    @OpenAuthCheck(clientName = "OpenApi")
    @AddApiLogAspect
    public APIResponse<BaseBookmarkModel> getBookmarkAssociationResult(@RequestBody CommonParam param)
            throws ExecutionException, InterruptedException {
        try {
            String paramRequest = URLDecoder.decode(param.getParam(), StandardCharsets.UTF_8);
            ObjectMapper mapper = new ObjectMapper();
            BookmarkAssociationResultRequest request = mapper.readValue(paramRequest, BookmarkAssociationResultRequest.class);

            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
            }

            return biBookMarkService.getBookmarkAssociationResult(request).get();
        } catch (Exception e) {
            logger.error("Error in getBookmarkAssociationResult", e);
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }

    /**
     * 属性分析
     */
    @ApiOperation("属性分析")
    @PostMapping("/Get/AttributeResult")
    @OpenAuthCheck(clientName = "OpenApi")
    @AddApiLogAspect
    public APIResponse<BaseBookmarkModel> getBookmarkAttributeResult(@RequestBody CommonParam param)
            throws ExecutionException, InterruptedException {
        try {
            String paramRequest = URLDecoder.decode(param.getParam(), StandardCharsets.UTF_8);
            ObjectMapper mapper = new ObjectMapper();
            BookmarkAttributeResultRequest request = mapper.readValue(paramRequest, BookmarkAttributeResultRequest.class);

            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
            }

            return biBookMarkService.getBookmarkAttributeResult(request).get();
        } catch (Exception e) {
            logger.error("Error in getBookmarkAttributeResult", e);
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }
}
