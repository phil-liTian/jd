package com.jd.mallcoo.open.api.web.controllers.bi.v1;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.bi.TagListParam;
import com.jd.mallcoo.open.api.web.model.bi.UserTagModel;
import com.jd.mallcoo.open.api.web.model.bi.UserTagsParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.bi.BIUserService;
import com.jd.mallcoo.open.core.mongo.open.annotation.AddApiLogAspect;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;
import java.util.concurrent.ExecutionException;

/**
 * BI数据 - User
 * @author converted from C#
 */
@Api(tags = "BI数据 - User")
@RestController
@RequestMapping("BI/User/V1")
public class BIUserController extends BaseController {

    @Autowired
    private BIUserService biUserService;

    private static final String BASIC_INFO = "BasicInfo";


    /**
     * 用户标签查询 (单日600)
     */
    @ApiOperation("用户标签查询")
    @PostMapping("/Get/TagList")
    @OpenAuthCheck(clientName = "OpenApi")
    @AddApiLogAspect
    public APIResponse<List<UserTagModel>> tagList(@RequestBody UserTagsParam param)
            throws ExecutionException, InterruptedException {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (List<UserTagModel>) null);
        }

        if (StringUtils.isBlank(param.getMobile())
                && StringUtils.isBlank(param.getMallCardNo())
                && StringUtils.isBlank(param.getOpenUserID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (List<UserTagModel>) null);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (List<UserTagModel>) null);
        }

        return biUserService.getUserTags(param, basicInfo.getMallID());
    }

    /**
     * 给用户打标签(批量)
     */
    @ApiOperation("给用户打标签(批量)")
    @PostMapping("/Import/TagList")
    @OpenAuthCheck(clientName = "OpenApi")
    @AddApiLogAspect
    public APIResponse<Void> importTagsBatch(@RequestBody TagListParam param)
            throws ExecutionException, InterruptedException {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return biUserService.importTagsBatch(param, basicInfo.getMallID());
    }

    /**
     * 删除用户标签(批量)
     */
    @ApiOperation("删除用户标签(批量)")
    @PostMapping("/Delete/TagList")
    @OpenAuthCheck(clientName = "OpenApi")
    @AddApiLogAspect
    public APIResponse<Void> deleteTagsBatch(@RequestBody TagListParam param)
            throws ExecutionException, InterruptedException {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return biUserService.deleteTagsBatch(param, basicInfo.getMallID());
    }
}
