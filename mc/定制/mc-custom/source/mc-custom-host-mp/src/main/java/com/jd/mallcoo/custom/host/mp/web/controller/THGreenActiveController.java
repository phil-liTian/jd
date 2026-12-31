package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.contract.Pager;
import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.StatusRequest;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.*;
import com.jd.mallcoo.custom.mpcore.service.custom.THGreenActiveService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

@RestController
@RequestMapping("THGreenActive")
public class THGreenActiveController extends BaseController {
    @Resource
    private THGreenActiveService thGreenActiveService;
    @CheckPermission(PermissionList.THGreenActive)
    @PostMapping(value = "/saveTHGreenActive")
    public BizResult<Boolean> saveTHGreenActive(@RequestBody SaveTHGreenActiveRequest request) {
        return getResult(x -> thGreenActiveService.saveTHGreenActive(x), request);
    }
    @CheckPermission(PermissionList.THGreenActive)
    @PostMapping(value = "/searchTHGreenActiveList")
    public BizResult<Pager<THGreenActiveDto>> searchTHGreenActiveList(@RequestBody SearchTHGreenActiveRequest request) {
        return getResult(x -> thGreenActiveService.searchTHGreenActiveList(x), request);
    }
    @CheckPermission(PermissionList.THGreenActive)
    @PostMapping(value = "/searchTHGreenActive")
    public BizResult<THGreenActiveDto> searchTHGreenActive(@RequestBody IdRequest request) {
        return getResult(x -> thGreenActiveService.searchTHGreenActive(x), request);
    }
    @CheckPermission(PermissionList.THGreenActive)
    @PostMapping(value = "/changeStatus")
    public BizResult<Boolean> changeStatus(@RequestBody StatusRequest request) {
        return getResult(x -> thGreenActiveService.changeStatus(x), request);
    }
    @CheckPermission(PermissionList.THGreenActive_Reward)
    @PostMapping(value = "/GreenActiveRewardlist")
    public BizResult<Pager<GreenActiveRewardlistResponse>> GreenActiveRewardlist(@RequestBody GreenActiveRewardlistRequest request) {
        return getResult(x -> thGreenActiveService.GreenActiveRewardlist(x), request);
    }


    @CheckPermission(PermissionList.THGreenActive_Reward)
    @GetMapping(value = "/DownloadGreenActiveRewardlist")
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> DownloadGreenActiveRewardlist(GreenActiveRewardlistRequest request) throws Exception {
        return easyExcelexport(x->thGreenActiveService.GreenActiveRewardlist(x),request,"绿色能量值奖励记录");
    }

    @CheckPermission(PermissionList.THGreenActive_CheckPoint_Reward)
    @PostMapping(value = "/GreenCheckPointRecordlist")
    public BizResult<Pager<GreenCheckPointRecordResponse>> GreenCheckPointRecordlist(@RequestBody GreenCheckPointRecordRequest request) {
        return getResult(x -> thGreenActiveService.GreenCheckPointRecordlist(x), request);
    }
    @CheckPermission(PermissionList.THGreenActive_CheckPoint_Reward)
    @GetMapping(value = "/DownloadGreenCheckPointRecordlist")
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> DownloadGreenCheckPointRecordlist(GreenCheckPointRecordRequest request) throws Exception {
        return easyExcelexport(x->thGreenActiveService.GreenCheckPointRecordlist(x),request,"打卡记录");
    }

}
