package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.trdchannel.ChannelDescriptionResponse;
import com.jd.mallcoo.custom.mp.contract.dto.trdchannel.EditMallMethodsConfigRequest;
import com.jd.mallcoo.custom.mp.contract.dto.trdchannel.GetMallMethodsConfigResponse;
import com.jd.mallcoo.custom.mpcore.service.comm.TrdChannelService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

@RestController
@RequestMapping("/TrdChannel")
public class TrdChannelController extends BaseController {
    @Autowired
    private TrdChannelService trdChannelService;

    @RequestMapping(value = "/GetChannelDescriptions", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.THCradBackGround)
    public BizResult<List<ChannelDescriptionResponse>> GetChannelDescriptions(@RequestBody BaseMallIDRequest req) {
        return getResult(x -> trdChannelService.GetChannelDescriptions(x), req);
    }

    @RequestMapping(value = "/GetMallMethodsConfigs", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.THCradBackGround)
    public BizResult<Pager<GetMallMethodsConfigResponse>> GetMallMethodsConfigs(@RequestBody BasePageRequestV2 req) {
        return getResult(x -> trdChannelService.GetMallMethodsConfigs(x), req);
    }

    @RequestMapping(value = "/GetMallMethodsConfig", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.THCradBackGround)
    public BizResult<GetMallMethodsConfigResponse> GetMallMethodsConfigs(@RequestBody IdRequest req) {
        return getResult(x -> trdChannelService.GetMallMethodsConfig(x), req);
    }

    @RequestMapping(value = "/EditMallMethodsConfig", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.THCradBackGround)
    public BizResult<Boolean> EditMallMethodsConfig(@RequestBody EditMallMethodsConfigRequest req) {
        return getResult(x -> trdChannelService.EditMallMethodsConfig(x), req);
    }

    @RequestMapping(value = "/DelMallMethodsConfig", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.THCradBackGround)
    public BizResult<Boolean> DelMallMethodsConfig(@RequestBody IdRequest req) {
        return getResult(x -> trdChannelService.DelMallMethodsConfig(x), req);
    }


}
