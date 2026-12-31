package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.dto.advertise.AdvertiseProjectManagementQuery;
import com.jd.mallcoo.custom.core.service.custom.AdvertiseService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.text.SimpleDateFormat;
import java.time.LocalDate;
import java.time.format.DateTimeFormatter;

/**
 * @Description 广告投放job
 * @Author qianbingshun.1
 * @Date 2026/1/6 11:25
 **/
@RestController
@RequestMapping("/advertiseJob")
public class AdvertiseJobController {

    @Autowired
    private AdvertiseService advertiseService;

    /**
     * 同步趣实现广告收入数据
     */
    @PostMapping(value = "/syncQuShiXianYesterdayAdvertiseIncome")
    public BizResult<Void> syncQuShiXianAdvertiseIncome() {
        try {
            // 1. 计算日期
            LocalDate yesterday = advertiseService.calculateYesterday();
            advertiseService.syncQuShiXianAdvertiseIncome(yesterday);
            return new BizResult<>();
        } catch (Exception e) {
            return new BizResult<>(0, e.getMessage());
        }
    }

    @GetMapping(value = "/syncQuShiXianAdvertiseIncome")
    public BizResult<Void> syncQuShiXianAdvertiseIncome(@RequestParam(value = "dateStr") String dateStr) {
        LocalDate date;
        try {
            // 格式化日期
            date = LocalDate.parse(dateStr, DateTimeFormatter.ofPattern("yyyy-MM-dd"));
        } catch (Exception e) {
            return new BizResult<>(0, "日期格式错误，需要yyyy-MM-dd格式");
        }
        try {
            advertiseService.syncQuShiXianAdvertiseIncome(date);
            return new BizResult<>();
        } catch (Exception e) {
            return new BizResult<>(0, e.getMessage());
        }
    }

}
