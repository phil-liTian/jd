package com.jd.mallcoo.mp.controller;

import com.jd.mallcoo.auth.CheckModelScopePermission;
import com.jd.mallcoo.auth.ModelScopePermission;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.mp.contract.FieldPageListRequest;
import com.jd.mallcoo.mp.contract.FieldSaveRequest;
import com.jd.mallcoo.mp.contract.vo.FieldVo;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.mp.service.FieldService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.utils.PermissionConstant;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 字段管理
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("model/field")
@Tag(name = "字段管理")
public class FieldController {

    @Autowired
    private FieldService fieldService;

    @PostMapping("pageList")
    @Operation(summary = "分页查询字段列表")
    @CheckPermission(PermissionConstant.MODEL_FIELD_LIST)
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<Pager<FieldVo>> pageList(@RequestBody FieldPageListRequest request) {
        return BizResultUtil.success(fieldService.getPageList(request));
    }

    @PostMapping("save")
    @Operation(summary = "保存字段")
    @CheckPermission(PermissionConstant.MODEL_FIELD_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> save(@RequestBody @Validated FieldSaveRequest request) {
        fieldService.save(request);
        return BizResultUtil.success();
    }
}
