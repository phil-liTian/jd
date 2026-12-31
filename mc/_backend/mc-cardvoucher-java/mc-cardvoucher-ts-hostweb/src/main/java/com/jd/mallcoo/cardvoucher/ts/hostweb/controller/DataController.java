package com.jd.mallcoo.cardvoucher.ts.hostweb.controller;

import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.ts.service.historydatakeep.DataKeepService;
//import com.jd.mallcoo.cardvoucher.ts.service.updatevcode.UpdateVcodeService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * 数据处理 Controller
 * 对应C#中的 DataController
 *
 * @author mallcoo
 */
@RestController
@Tag(name = "数据处理")
@RequestMapping("Data/v1/")
public class DataController {

    @Autowired
    private DataKeepService dataKeepService;

//    @Autowired
//    private UpdateVcodeService updateVcodeService;

    /**
     * 历史数据留存切割任务
     *
     * @return 任务响应
     */
    @PostMapping("History/Keep")
    @Operation(summary = "历史数据留存切割任务")
    public JobResponse<String> historyKeep() {
        return dataKeepService.work();
    }

    /**
     * 券码补全任务
     *
     * @return 任务响应
     */
//    @PostMapping("VCode/Complement")
//    @Operation(summary = "券码补全任务")
//    public JobResponse<String> vCodeComplement() {
//        return updateVcodeService.couponVcodeUpdate();
//    }
}
