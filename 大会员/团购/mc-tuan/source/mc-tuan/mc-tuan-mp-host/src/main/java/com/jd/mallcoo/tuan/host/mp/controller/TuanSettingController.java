package com.jd.mallcoo.tuan.host.mp.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.host.mp.Permission;
import com.jd.mallcoo.tuan.mp.contract.response.CategoryDto;
import com.jd.mallcoo.tuan.mp.contract.response.PopListViewResponse;
import com.jd.mallcoo.tuan.mp.contract.response.PopTuanListResponse;
import com.jd.mallcoo.tuan.mp.core.repository.mongo.TuanSettingRepository;
import com.jd.mallcoo.tuan.mp.core.service.TuanBusiness;
import com.jd.mallcoo.tuan.mp.core.service.TuanSettingBusiness;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.jd.mallcoo.tuan.pojo.mongo.TuanSetting;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.util.Pair;
import org.springframework.web.bind.annotation.*;

import java.util.ArrayList;
import java.util.List;

@RestController
@RequestMapping("TuanSetting/")
@Tag(name = "团购设置控制器")
public class TuanSettingController {

    @Autowired
    private TuanSettingBusiness tuanSettingBusiness;

    /**
     * 获取团购设置页面
     *
     * @return 团购设置信息
     */
    @GetMapping("Index")
    @Operation(summary = "获取团购设置")
    @CheckPermission(Permission.tuanSetting)
    public ResultVO index() {
        return ResultVOUtil.success(tuanSettingBusiness.get());
    }

    /**
     * 更新团购设置
     *
     * @param tuanSetting 团购设置信息
     * @return 更新结果
     */
    @PostMapping("Index")
    @Operation(summary = "更新团购设置")
    @CheckPermission(Permission.tuanSetting)
    public ResultVO index(@RequestBody TuanSetting tuanSetting) {
        try {
            tuanSettingBusiness.update(tuanSetting);
            return ResultVOUtil.success();
        } catch (Exception ex) {
            return ResultVOUtil.fail(ex.toString());
        }
    }
}