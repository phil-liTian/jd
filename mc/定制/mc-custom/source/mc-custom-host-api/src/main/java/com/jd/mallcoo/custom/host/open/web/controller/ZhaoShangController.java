package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.contract.dto.zhaoshang.EntranceGuardConfigDto;
import com.jd.mallcoo.custom.contract.dto.zhaoshang.OpenEntranceGuardRecordDto;
import com.jd.mallcoo.custom.contract.request.zhaoshang.EntranceGuardConfigRequest;
import com.jd.mallcoo.custom.contract.request.zhaoshang.OpenEntranceGuardRequest;
import com.jd.mallcoo.custom.core.service.custom.ZhaoShangService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-04-21
 */
@RestController
@Api(tags = "招商")
@RequestMapping("ZhaoShang/")
public class ZhaoShangController extends BaseController {


     @Autowired
     private ZhaoShangService zhaoShangService;

     /**
      * 获取门禁配置
      */
     @RequestMapping(value = "/GetDoorConfig", method = RequestMethod.POST)
     @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
     public BizResult<EntranceGuardConfigDto> getDoorConfig(@RequestBody EntranceGuardConfigRequest request){
           return zhaoShangService.getDoorConfig(request);
     }

     /**
      * 获取开门记录
      * @param request
      * @return
      */
     @RequestMapping(value = "/GetOpenDoorRecordList", method = RequestMethod.POST)
     @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
     public BizResult<List<OpenEntranceGuardRecordDto>>  getOpenDoorRecordList(@RequestBody BasePageRequest request){
          return zhaoShangService.getOpenDoorRecordList(request);
     }

     /**
      * 开门
      * @param request
      * @return
      */
     @RequestMapping(value = "/OpenDoor", method = RequestMethod.POST)
     @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
     public BizResult<List<OpenEntranceGuardRecordDto>>  openEntranceGuard(@RequestBody OpenEntranceGuardRequest request) {
          return zhaoShangService.openDoor(request);
     }
}
