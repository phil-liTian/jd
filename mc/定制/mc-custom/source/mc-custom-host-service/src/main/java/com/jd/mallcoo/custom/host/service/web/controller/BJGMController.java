package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.dto.bjgm.BJGMMQBonusChangeModel;
import com.jd.mallcoo.custom.contract.dto.bjgm.BJGMMQGradeChangeModel;
import com.jd.mallcoo.custom.core.service.custom.BJGMService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import javax.annotation.Resource;

@RestController
@RequestMapping("BJGM")
public class BJGMController extends BaseContoller {
    @Resource
    private BJGMService bjgmService;

    @PostMapping(value = "/gradeChange")
    public BizResult<Boolean> gradeChange(@RequestBody BJGMMQGradeChangeModel bjgmmqGradeChangeModel) {
        return getResult(x -> bjgmService.gradeChange(x), bjgmmqGradeChangeModel);
    }


    @PostMapping(value = "/MQBonusChange")
    public BizResult<Boolean> MQBonusChange(@RequestBody BJGMMQBonusChangeModel bjgmmqGradeChangeModel) {
        return getResult(x -> bjgmService.MQBonusChange(x), bjgmmqGradeChangeModel);
    }


}
