package com.jd.mallcoo.tuan.host.mp.controller.api;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.host.mp.Permission;
import com.jd.mallcoo.tuan.mp.contract.request.GetTuanListByIdsRequest;
import com.jd.mallcoo.tuan.mp.contract.response.GetTuanListByIdsResponse;
import com.jd.mallcoo.tuan.mp.core.service.TuanBusiness;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 团购API接口
 */
@RestController
@RequestMapping("TuanApi/")
@Tag(name = "团购API接口")
public class TuanApiController {

    @Autowired
    private TuanBusiness tuanBusiness;

    /**
     * 此接口要求有团购查看的权限
     * @param request 获取团购列表请求
     * @return 团购列表响应
     */
    @PostMapping("GetTuanListByIds")
    @Operation(summary = "此接口要求有团购查看的权限")
    @CheckPermission(Permission.tuan_List)
    public ResultVO<List<GetTuanListByIdsResponse>> getTuanListByIds(@RequestBody GetTuanListByIdsRequest request) {
        return ResultVOUtil.success(tuanBusiness.getTuanListByIds(request));
    }
}
