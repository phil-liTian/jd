package com.jd.mallcoo.mp.controller;

import com.jd.mallcoo.auth.CheckModelScopePermission;
import com.jd.mallcoo.auth.ModelScopePermission;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.mp.contract.MetadataFieldDetailRequest;
import com.jd.mallcoo.mp.contract.MetadataPageListRequest;
import com.jd.mallcoo.mp.contract.vo.MetadataFieldVo;
import com.jd.mallcoo.mp.contract.vo.MetadataVo;
import com.jd.mallcoo.mp.service.MetadataService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.utils.PermissionConstant;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 识别元数据管理
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("model/metadata")
@Tag(name = "识别元数据管理")
public class MetadataController {

    @Autowired
    private MetadataService metadataService;

    @PostMapping("pageList")
    @Operation(summary = "分页查询识别元数据列表")
    @CheckPermission(PermissionConstant.MODEL_METADATA_LIST)
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<Pager<MetadataVo>> pageList(@RequestBody MetadataPageListRequest request) {
        return BizResultUtil.success(metadataService.getPageList(request));
    }

    @PostMapping("fieldDetail")
    @Operation(summary = "查询识别元数据字段明细")
    @CheckPermission(PermissionConstant.MODEL_METADATA_LIST)
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<List<MetadataFieldVo>> fieldDetail(@RequestBody @Validated MetadataFieldDetailRequest request) {
        return BizResultUtil.success(metadataService.getFieldDetail(request.getMetadataId()));
    }
}
