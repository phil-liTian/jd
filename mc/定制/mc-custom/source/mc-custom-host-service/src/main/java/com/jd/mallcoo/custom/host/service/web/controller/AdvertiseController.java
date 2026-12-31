package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.dto.advertise.AdvertiseProjectManagementQuery;
import com.jd.mallcoo.custom.contract.dto.bjgm.BJGMMQGradeChangeModel;
import com.jd.mallcoo.custom.core.service.custom.AdvertiseService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @Description 广告
 * @Author qianbingshun.1
 * @Date 2026/1/4 15:58
 **/
@RestController
@RequestMapping("/advertise")
public class AdvertiseController extends BaseContoller {

    @Autowired
    private AdvertiseService advertiseService;

    @PostMapping(value = "/checkProjectAdvertiseStatus")
    public BizResult<Boolean> checkProjectAdvertiseStatus(@RequestBody AdvertiseProjectManagementQuery request) {
        return getResult(x -> advertiseService.checkProjectAdvertiseStatus(x), request);
    }

}
