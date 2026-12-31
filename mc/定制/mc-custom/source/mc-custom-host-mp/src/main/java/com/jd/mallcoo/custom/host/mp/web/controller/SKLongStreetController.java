package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.sklongstreet.*;
import com.jd.mallcoo.custom.mpcore.service.custom.SKLongStreetService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("SKLongStreet")
public class SKLongStreetController extends BaseController {
    @Autowired
    private SKLongStreetService skLongStreetService;

    @PostMapping("saveSKMarketingActivitiesConfig")
    @CheckPermission(PermissionList.SKMarketingActivitiesConfig)
    public BizResult<Boolean> saveSKMarketingActivitiesConfig(@RequestBody SaveSKMarketingActivitiesConfigRequest request) {
        return getResult(x -> skLongStreetService.saveSKMarketingActivitiesConfig(x), request);
    }
    @PostMapping("changeStartTime")
    @CheckPermission(PermissionList.SKMarketingActivitiesConfig)
    public BizResult<Boolean> changeStartTime(@RequestBody ChangeStartTimeRequest request) {
        return getResult(x -> skLongStreetService.changeStartTime(x), request);
    }

    @PostMapping("changeStatus")
    @CheckPermission(PermissionList.SKMarketingActivitiesConfig)
    public BizResult<Boolean> changeStatus(@RequestBody ChangeStatusRequest request) {
        return getResult(x -> skLongStreetService.changeStatus(x), request);
    }

    @PostMapping("delSKMarketingActivitiesConfig")
    @CheckPermission(PermissionList.SKMarketingActivitiesConfig)
    public BizResult<Boolean> delSKMarketingActivitiesConfig(@RequestBody IdRequest request) {
        return getResult(x -> skLongStreetService.delSKMarketingActivitiesConfig(x), request);
    }

    @PostMapping("sKMarketingActivitiesConfigList")
    @CheckPermission(PermissionList.SKMarketingActivitiesConfig)
    public BizResult<Pager<SKMarketingActivitiesConfigList>> sKMarketingActivitiesConfigList(@RequestBody SKMarketingActivitiesConfigListRequest request) {
        return getResult(x -> skLongStreetService.sKMarketingActivitiesConfigList(x), request);
    }

    @PostMapping("sKLongReceiveRecordsList")
    @CheckPermission(PermissionList.SKLongReceiveRecordsList)
    public BizResult<Pager<SKLongReceiveRecordsList>> sKLongReceiveRecordsList(@RequestBody SKLongReceiveRecordsListRequest request) {
        return getResult(x -> skLongStreetService.sKLongReceiveRecordsList(x), request);
    }
}
