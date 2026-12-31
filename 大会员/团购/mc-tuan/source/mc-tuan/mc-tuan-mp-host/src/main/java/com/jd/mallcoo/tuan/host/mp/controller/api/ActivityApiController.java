package com.jd.mallcoo.tuan.host.mp.controller.api;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.mp.contract.request.TuanActivityParam;
import com.jd.mallcoo.tuan.mp.contract.response.TuanActivityDto;
import com.jd.mallcoo.tuan.mp.core.service.TuanBusiness;
import io.swagger.v3.oas.annotations.Operation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("ActivityApi/")
public class ActivityApiController {

    @Autowired
    private TuanBusiness tuanBusiness;

    /**
     * 根据MallId查询营销活动列表
     * @param param 团购活动参数
     * @return 营销活动列表响应
     */
    @PostMapping("GetChanceActivityListByMallId")
    @Operation(summary = "根据MallId查询营销活动列表")
    public ResultVO<Pager<TuanActivityDto>> getChanceActivityListByMallId(@RequestBody TuanActivityParam param) {
        return ResultVOUtil.success( tuanBusiness.getChanceActivityListByMallId(param));
    }
}
