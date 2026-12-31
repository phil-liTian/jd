package com.jdd.mallcoo.risk.control.mp.web;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

import com.google.common.base.Joiner;
import com.jdd.mallcoo.crm.risk.control.mp.repository.RiskBlacklistRuleRepository;
import com.jdd.mallcoo.crm.risk.control.mp.service.RiskBlacklistRuleService;
import com.jdd.mallcoo.crm.risk.control.mp.service.RiskUserRecordService;
import com.jdd.mallcoo.crm.risk.control.mp.upload.RiskUserRecordRemoveData;
import com.jdd.mallcoo.crm.risk.control.mp.upload.RiskUserRecordUpLoadData;
import com.jdd.mallcoo.risk.control.common.Page;
import com.jdd.mallcoo.risk.control.common.exception.BizException;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskBlacklistRulePageRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskBlacklistRuleDTO;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskBlacklistRulePageDTO;
import org.apache.commons.lang3.StringUtils;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringRunner;
import org.springframework.util.CollectionUtils;

@SpringBootTest(classes = ServiceInitializer.class)
@RunWith(SpringRunner.class)
public class RiskBlacklistRuleTest {
    @Autowired
    private RiskBlacklistRuleService riskBlacklistRuleService;

    @Autowired
    private RiskUserRecordService riskUserRecordService;

    @Autowired
    private RiskBlacklistRuleRepository riskBlacklistRuleRepository;

    @Test
    public void test2() {
        List<RiskUserRecordRemoveData> list = new ArrayList<>();
        RiskUserRecordRemoveData riskUserRecordRemoveData = new RiskUserRecordRemoveData();
        riskUserRecordRemoveData.setUserId(0L);
        riskUserRecordRemoveData.setMobile("17700001137");
        riskUserRecordRemoveData.setOperateRemark("");
        riskUserRecordRemoveData.setRowIndex(1);
        list.add(riskUserRecordRemoveData);

        RiskUserRecordRemoveData riskUserRecordRemoveData2 = new RiskUserRecordRemoveData();
        riskUserRecordRemoveData2.setUserId(0L);
        riskUserRecordRemoveData2.setMobile("17700001136");
        riskUserRecordRemoveData2.setOperateRemark("");
        riskUserRecordRemoveData2.setRowIndex(1);
        list.add(riskUserRecordRemoveData2);

        RiskUserRecordRemoveData riskUserRecordRemoveData3 = new RiskUserRecordRemoveData();
        riskUserRecordRemoveData3.setUserId(0L);
        riskUserRecordRemoveData3.setMobile("17700001135");
        riskUserRecordRemoveData3.setOperateRemark("");
        riskUserRecordRemoveData3.setRowIndex(1);

        list.add(riskUserRecordRemoveData3);


        riskUserRecordService.removeListRiskUserRecord(list, 83L);

    }

    private LocalDateTime ToDateTime(String strDate) {
        try {
            DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
            LocalDateTime dateTime = LocalDateTime.parse(strDate, formatter);
            return dateTime;
        } catch (Exception ex) {
            return null;
        }
    }


    @Test
    public void test3() {
        long groupId = 83;
        long projectId = 0;
        List<RiskUserRecordUpLoadData> list = new ArrayList<>();
        RiskUserRecordUpLoadData riskUserRecordUpLoadData = new RiskUserRecordUpLoadData();
        riskUserRecordUpLoadData.setUserId(0L);
        riskUserRecordUpLoadData.setMobile("1234567898");
        riskUserRecordUpLoadData.setBlackWhite(32);
        riskUserRecordUpLoadData.setRuleIds("");
        riskUserRecordUpLoadData.setStartTime("2024/5/28 0:00:00");
        riskUserRecordUpLoadData.setEndTime("2025/5/28 10:00:00");
        riskUserRecordUpLoadData.setOperateRemark("黑单，批量");
        riskUserRecordUpLoadData.setRowIndex(1);
        list.add(riskUserRecordUpLoadData);

        RiskUserRecordUpLoadData riskUserRecordUpLoadData1 = new RiskUserRecordUpLoadData();
        riskUserRecordUpLoadData1.setUserId(0L);
        riskUserRecordUpLoadData1.setMobile("1234567898");
        riskUserRecordUpLoadData1.setBlackWhite(1);
        riskUserRecordUpLoadData1.setRuleIds("");
        riskUserRecordUpLoadData1.setStartTime(null);
        riskUserRecordUpLoadData1.setEndTime(null);
        riskUserRecordUpLoadData1.setOperateRemark("白名单，批量");
        riskUserRecordUpLoadData1.setRowIndex(1);

        list.add(riskUserRecordUpLoadData1);

        if (CollectionUtils.isEmpty(list)) {
            return;
        }
        if (list.size() > 10000) {
            throw new BizException(0, "最多支持10000条数据");
        }

        // 错误信息列表
        ArrayList<String> errorMsgs = new ArrayList<>();

        //Map<Long, Boolean> mapRuleIDs = new HashMap<>();

        //List<Long> ruleIds = new ArrayList<>();
        for (int i = 0; i < list.size(); i++) {
            RiskUserRecordUpLoadData currentRiskUserRecord = list.get(i);
            if (currentRiskUserRecord.getUserId() == null) {
                currentRiskUserRecord.setUserId(0L);
            }
            int rowIndex = currentRiskUserRecord.getRowIndex();
            if (currentRiskUserRecord.getUserId().longValue() == 0 && StringUtils.isEmpty(currentRiskUserRecord.getMobile())) {
                errorMsgs.add("第" + rowIndex + "行手机号码和用户ID不能同时为空");
            }

            if (currentRiskUserRecord.getBlackWhite() == null) {
                errorMsgs.add("第" + rowIndex + "行标记类型未填写或填写有误");
            } else {
                if (currentRiskUserRecord.getBlackWhite() < 1 || currentRiskUserRecord.getBlackWhite() > 2) {
                    errorMsgs.add("第" + rowIndex + "行标记类型未填写或填写有误");
                }
            }
            if (currentRiskUserRecord.getBlackWhite() == 1) {
                if (StringUtils.isNotBlank(currentRiskUserRecord.getRuleIds())) {
                    var myrules = currentRiskUserRecord.getRuleIds().replace("，", ",");
                    try {
                        List<Long> rulesList = Arrays.stream(myrules.split(","))  // 按逗号分割成字符串数组
                                .map(Long::parseLong)                      // 转为 Long
                                .collect(Collectors.toList());
                        if (!CollectionUtils.isEmpty(rulesList)) {
                            List<Long> riskBlacklistRuleIds = riskBlacklistRuleRepository.getRiskBlacklistRuleIds(groupId, projectId, rulesList);
                            for (var ruleId : rulesList) {
                                if (!riskBlacklistRuleIds.contains(ruleId)) {
                                    errorMsgs.add("第" + rowIndex + "行子规则【" + ruleId + "】异常");
                                }
                            }
                        }


//                            for (var ruleId : rulesList) {
//                                if (!mapRuleIDs.containsKey(ruleId)) {
//                                    if (!mapRuleIDs.get(ruleId)) {
//                                        errorMsgs.add("第" + rowIndex + "行子规则不存在");
//                                    } else {
//                                        RiskBlacklistRule ruleIdItem = riskBlacklistRuleRepository.getById(ruleId);
//                                        if (ruleIdItem == null) {
//                                            errorMsgs.add("第" + rowIndex + "行子规则不存在");
//                                            mapRuleIDs.put(ruleId, false);
//                                        } else {
//                                            mapRuleIDs.put(ruleId, true);
//                                        }
//                                    }
//                                }
//                            }
                    } catch (Exception e) {
                        errorMsgs.add("第" + rowIndex + "行子规则ID错误");
                    }
                }
            }

            if (currentRiskUserRecord.getBlackWhite() == 2) {
                if (StringUtils.isNotBlank(currentRiskUserRecord.getRuleIds())) {
                    errorMsgs.add("第" + rowIndex + "行标记类型为白名单不能添加子规则Id");
                }
            }
            boolean myData = true;
            if (StringUtils.isNotBlank(currentRiskUserRecord.getStartTime())) {
                LocalDateTime localDateTime = ToDateTime(currentRiskUserRecord.getStartTime());
                if (localDateTime == null) {
                    errorMsgs.add("第" + rowIndex + "行开始时间格式错误");
                    myData = false;
                }
            }

            if (StringUtils.isNotBlank(currentRiskUserRecord.getEndTime())) {
                LocalDateTime localDateTime = ToDateTime(currentRiskUserRecord.getEndTime());
                if (localDateTime == null) {
                    errorMsgs.add("第" + rowIndex + "行结束时间格式错误");
                    myData = false;
                }
            }
            if (myData) {
                if ((StringUtils.isNotBlank(currentRiskUserRecord.getStartTime()) && StringUtils.isBlank(currentRiskUserRecord.getEndTime())) ||
                        (StringUtils.isBlank(currentRiskUserRecord.getStartTime()) && StringUtils.isNotBlank(currentRiskUserRecord.getEndTime()))) {
                    errorMsgs.add("第" + rowIndex + "行开始和结束时间要么同时填写，要么都为空");
                } else if (StringUtils.isNotBlank(currentRiskUserRecord.getStartTime()) && StringUtils.isNotBlank(currentRiskUserRecord.getEndTime())) {
                    LocalDateTime localDateTimeStart = ToDateTime(currentRiskUserRecord.getStartTime());
                    LocalDateTime localDateTimeEnd = ToDateTime(currentRiskUserRecord.getStartTime());
                    if (localDateTimeStart.isAfter(localDateTimeEnd)) {
                        errorMsgs.add("第" + rowIndex + "行开始时间不能大于结束时间");
                    } else {
                        if (localDateTimeEnd.isBefore(LocalDateTime.now())) {
                            errorMsgs.add("第" + rowIndex + "行结束时间不能小于当前时间");
                        }
                    }
                }
            }


//                if (currentRiskUserRecord.getShopType() == null) {
//                    errorMsgs.add("第" + rowIndex + "行商户类型未填写或填写有误");
//                }
//                if (StringUtils.isBlank(currentRiskUserRecord.getName())) {
//                    errorMsgs.add("第" + rowIndex + "行商户名称不能为空");
//                } else {
//                    if (currentRiskUserRecord.getName().length() > 50) {
//                        errorMsgs.add("第" + rowIndex + "行商户名称长度不能超过50个字符");
//                    }
//                    if (list.stream().filter(t -> t.getName() != null && t.getName().equals(currentRiskUserRecord.getName())).count() > 1) {
//                        errorMsgs.add("第" + rowIndex + "行商户名称已重复出现");
//                    }
//                }
//                if (!StringUtils.isBlank(currentRiskUserRecord.getSecondaryName()) && currentRiskUserRecord.getSecondaryName().length() > 50) {
//                    errorMsgs.add("第" + rowIndex + "行商户别名长度不能超过50个字符");
//                }

        }

        if (!errorMsgs.isEmpty()) {
            throw new BizException(0, Joiner.on(",").join(errorMsgs));
        }
    }

    @Test
    public void test1() {
        long groupId = 83;
        long projectId = 0;
        List<RiskUserRecordUpLoadData> list = new ArrayList<>();
        RiskUserRecordUpLoadData riskUserRecordUpLoadData = new RiskUserRecordUpLoadData();
        riskUserRecordUpLoadData.setUserId(0L);
        riskUserRecordUpLoadData.setMobile("1234567905");
        riskUserRecordUpLoadData.setBlackWhite(1);
        riskUserRecordUpLoadData.setRuleIds("");
        riskUserRecordUpLoadData.setStartTime("2024/5/28 0:00:00");
        riskUserRecordUpLoadData.setEndTime("2025/5/28 10:00:00");
        riskUserRecordUpLoadData.setOperateRemark("黑单，批量");
        riskUserRecordUpLoadData.setRowIndex(1);
        list.add(riskUserRecordUpLoadData);

        RiskUserRecordUpLoadData riskUserRecordUpLoadData1 = new RiskUserRecordUpLoadData();
        riskUserRecordUpLoadData1.setUserId(0L);
        riskUserRecordUpLoadData1.setMobile("1234567906");
        riskUserRecordUpLoadData1.setBlackWhite(1);
        riskUserRecordUpLoadData1.setRuleIds("");
        riskUserRecordUpLoadData1.setStartTime(null);
        riskUserRecordUpLoadData1.setEndTime(null);
        riskUserRecordUpLoadData1.setOperateRemark("白名单，批量");
        riskUserRecordUpLoadData1.setRowIndex(1);

        list.add(riskUserRecordUpLoadData1);
        riskUserRecordService.saveListRiskUserRecord(list, 83L, 0L);
//        RiskBlacklistRulePageRequest request = new RiskBlacklistRulePageRequest();
//        request.setGroupId(83L);
//        request.setPageIndex(1);
//        request.setPageSize(10);
//
//        Page<RiskBlacklistRulePageDTO> riskBonusRules = riskBlacklistRuleService.getRiskBonusRules(request);
//        System.out.println(riskBonusRules.getTotalCount());
//
//        RiskBlacklistRuleDTO riskBlacklistRule = riskBlacklistRuleService.getRiskBlacklistRule(1L);
//        System.out.println(1);

    }
}
