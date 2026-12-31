package com.jdd.mallcoo.crm.risk.control.mp.service;

import com.alibaba.fastjson.JSON;
import com.google.common.base.Joiner;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.crm.risk.control.code.BizCodeEnum;
import com.jdd.mallcoo.crm.risk.control.code.MpBizCodeEnum;
import com.jdd.mallcoo.crm.risk.control.entity.Project;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBlacklistRule;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserHistory;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserRecord;
import com.jdd.mallcoo.crm.risk.control.enums.BizStatusEnum;
import com.jdd.mallcoo.crm.risk.control.enums.BlackWhiteOperateEnum;
import com.jdd.mallcoo.crm.risk.control.mp.domain.*;
import com.jdd.mallcoo.crm.risk.control.mp.objmapping.RiskUserRecordMapping;
import com.jdd.mallcoo.crm.risk.control.mp.repository.ProjectRepository;
import com.jdd.mallcoo.crm.risk.control.mp.repository.RiskBlacklistRuleRepository;
import com.jdd.mallcoo.crm.risk.control.mp.repository.RiskUserHistoryRepository;
import com.jdd.mallcoo.crm.risk.control.mp.repository.RiskUserRecordRepository;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.UserDataService;
import com.jdd.mallcoo.crm.risk.control.mp.upload.EasyExcelUtils;
import com.jdd.mallcoo.crm.risk.control.mp.upload.RiskUserRecordRemoveData;
import com.jdd.mallcoo.crm.risk.control.mp.upload.RiskUserRecordUpLoadData;
import com.jdd.mallcoo.risk.control.common.Page;
import com.jdd.mallcoo.risk.control.common.exception.BizException;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskUserRecordInsertRequest;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskUserRecordPageRequest;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskUserRecordUpdateRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskUserRecordDTO;
import org.apache.commons.lang3.StringUtils;
import org.apache.logging.log4j.util.Strings;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.CollectionUtils;

import javax.validation.constraints.NotNull;
import java.io.InputStream;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.format.DateTimeParseException;
import java.util.*;
import java.util.function.Consumer;
import java.util.function.Function;
import java.util.stream.Collectors;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Service
public class RiskUserRecordService {

    @Autowired
    private RiskUserRecordService self;

    @Autowired
    private RiskUserRecordRepository riskUserRecordRepository;

    @Autowired
    private RiskUserHistoryRepository riskUserHistoryRepository;

    @Autowired
    private RiskBlacklistRuleRepository riskBlacklistRuleRepository;

    @Autowired
    private UserDataService userDataService;

    @Autowired
    private ProjectRepository projectRepository;

    private static final Logger LOGGER = LoggerFactory.getLogger(ShopService.class);

    /**
     * 分页查询特殊名单用户列表
     *
     * @param request
     * @return
     */
    public Page<RiskUserRecordDTO> getPage(@NotNull RiskUserRecordPageRequest request) {
        if (request.getGroupId() == null && request.getProjectId() == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "集团id和项目id不能同时为空");
        }
        if (request.getMarkTimeEnd() != null) {
            request.setMarkTimeEnd(request.getMarkTimeEnd().plusSeconds(1));
        }

        LocalDateTime now = LocalDateTime.now();

        RiskUserRecordPageParam param = RiskUserRecordMapping.INSTANCE.toPageParam(request);
        long totalCount = riskUserRecordRepository.countData(param);
        List<RiskUserRecordDTO> list = new ArrayList<>();
        if (totalCount > 0) {
            List<RiskUserRecord> tempList = riskUserRecordRepository.listData(param);
            for (var item : tempList) {
                var obj = RiskUserRecordMapping.INSTANCE.toDTO(item);
                obj.setRuleIds(new ArrayList<>());
                if (Strings.isNotBlank(item.getRuleIds())) {
                    List<Long> ruleIds = JSON.parseArray(item.getRuleIds(), Long.class);
                    obj.setRuleIds(ruleIds);
                }
                if (item.getUserId() != null && item.getUserId().longValue() == 0) {
                    obj.setUserId(null);
                }
                if (item.getStartTime() != null && item.getEndTime() != null) {
                    if (item.getStartTime().isBefore(now) && item.getEndTime().isAfter(now)) {
                        obj.setMarkerStatus(1);
                    } else if (item.getStartTime().isAfter(now) && item.getEndTime().isAfter(now)) {
                        obj.setMarkerStatus(3);
                    } else {
                        obj.setMarkerStatus(2);
                    }
                } else {
                    obj.setMarkerStatus(1);
                }
                list.add(obj);
            }
            //list = RiskUserRecordMapping.INSTANCE.toDTOList(tempList);
        }
        return new Page<>(request.getPageIndex(), request.getPageSize(), totalCount, list);
    }

    public boolean export(@NotNull RiskUserRecordPageRequest request) {
        if (request.getGroupId() == null && request.getProjectId() == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "集团id和项目id不能同时为空");
        }
        StringBuilder sqlBuilder = new StringBuilder();
//        if (request.getGroupId() != null && request.getGroupId() != 0L) {
//            sqlBuilder.append(MessageFormat.format(" and group_id={0}", request.getGroupId().toString()));
//        }
        if (request.getProjectId() != null && request.getProjectId() != 0L) {
            sqlBuilder.append(MessageFormat.format("  and (user_id in (select user_id from user_active where project_id = {0}) or user_id=0)", request.getProjectId().toString()));
        }

        if (request.getUserId() != null && request.getUserId() != 0L) {
            sqlBuilder.append(MessageFormat.format(" and user_id={0}", request.getUserId().toString()));
        }
        if (StringUtils.isNotEmpty(request.getMobile())) {
            sqlBuilder.append(MessageFormat.format(" and mobile=''{0}''", request.getMobile()));
        }
        if (request.getMarkTimeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and mark_time >=''{0}''", request.getMarkTimeStart().toString()));
        }
        if (request.getMarkTimeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and mark_time <''{0}''", request.getMarkTimeEnd().toString()));
        }
        if (request.getBlackWhite() == null) {
            sqlBuilder.append("  and black_white in (1,2)");
        } else {
            sqlBuilder.append(MessageFormat.format(" and black_white ={0}", request.getBlackWhite()));
        }
        if (request.getMarkerStatus() != null) {
            if (request.getMarkerStatus() == 1) {
                sqlBuilder.append(" and (start_time is NULL or end_time is null or (start_time < CURRENT_TIMESTAMP and end_time > CURRENT_TIMESTAMP))");
            } else if (request.getMarkerStatus() == 2) {
                sqlBuilder.append(" and (start_time > CURRENT_TIMESTAMP or end_time < CURRENT_TIMESTAMP)");
            }
        }
        if (request.getRuleId() != null) {
            if (request.getRuleId().longValue() > 0) {
                sqlBuilder.append(MessageFormat.format(" and rule_ids<>''''  and JSON_CONTAINS(rule_ids, ''{0}'', ''$'')", request.getRuleId()));
            }
        }
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        user = Optional.ofNullable(user).orElse(new CMSUserDTO());

        ExportTaskSaveParam param = new ExportTaskSaveParam();
        param.setGroupId(request.getGroupId());
        param.setProjectId(request.getProjectId());
        if (request.getProjectId() == null || request.getProjectId() == 0L) {
            param.setTaskName("风控特殊名单用户集团层");
            param.setTaskType(26);
        } else {
            param.setTaskName("风控特殊名单用户项目层");
            param.setTaskType(27);
        }

        param.setSqlWhere(sqlBuilder.toString());
        param.setPageSize(2000);
        param.setExportCount(param.getPageSize());
        param.setExportDataSource("风控中心-特殊名单用户管理");
        param.setDownloadDesc("");
        param.setCreaterId(user.getId());
        param.setCreater(user.getName());
        param.setDataControl("");
        userDataService.exportTaskInsert(param);
        return true;
    }

    public boolean uploadRiskUserRecords(@NotNull Long groupId, @NotNull Long projectId, @NotNull InputStream inputStream) {
//        try {
        if (projectId.longValue() > 0) {
            Project project = projectRepository.selectById(projectId);
            if (project == null) {
                throw new BizException(0, "projectId不存在");
            }
            groupId = project.getGroupId();
        }
        EasyExcelUtils.handle(inputStream, 0, 2, saveRiskUserRecord(groupId, projectId), checkRiskUserRecord(groupId, projectId), RiskUserRecordUpLoadData.class);
//        } catch (Exception e) {
//            throw new BizException(0, "请使用“下载模板”提供的excel文件作为模板导入");
//        }
        return true;
    }

    private Consumer<List<RiskUserRecordUpLoadData>> saveRiskUserRecord(Long groupId, Long projectId) {
        return list -> {
            try {
                List<RiskUserRecordUpLoadData> listsave = new ArrayList<>();
                for (RiskUserRecordUpLoadData itemData : list) {
                    listsave.add(itemData);
                    if (listsave.size() >= 500) {
                        saveListRiskUserRecord(listsave, groupId, projectId);
                        listsave.clear();
                    }
                }
                if (listsave.size() > 0) {
                    saveListRiskUserRecord(listsave, groupId, projectId);
                    listsave.clear();
                }

            } catch (Exception e) {
                LOGGER.error("请使用“下载模板”提供的excel文件作为模板导入", e);
            }
        };
    }

    public void saveListRiskUserRecord(List<RiskUserRecordUpLoadData> listsave, Long groupId, Long projectId) {
        if (CollectionUtils.isEmpty(listsave)) {
            return;
        }
        List<String> mobils = listsave.stream().filter(f -> StringUtils.isNotBlank(f.getMobile())).map(m -> m.getMobile()).collect(Collectors.toList());
        List<Long> userIds = listsave.stream().filter(f -> f.getUserId() != null && f.getUserId() != 0).map(m -> m.getUserId()).collect(Collectors.toList());
        UserSimpleListParam request = new UserSimpleListParam();
        request.setGroupId(groupId);
        request.setUserId(userIds);
        request.setMobiles(mobils);
        List<UserSimple> userList = userDataService.getUserSimpleList(request);
        List<RiskUserRecord> riskUserRecordList = riskUserRecordRepository.getRiskUserRecordByIds(userIds, mobils, groupId);
        var mapRiskUserRecord = toMapRiskUserRecord(riskUserRecordList);
        var mapUserSimple = toMapUserSimple(userList);
        List<RiskUserRecord> insertList = new ArrayList<>();
        List<RiskUserRecord> updateList = new ArrayList<>();
        List<RiskUserHistory> riskUserHistoryList = new ArrayList<>();

        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        user = Optional.ofNullable(user).orElse(new CMSUserDTO());

        UserBlackWhiteListParam userBlackWhiteListParam = new UserBlackWhiteListParam();
        userBlackWhiteListParam.setGroupId(groupId);
        List<UserBlackWhiteParam> UserBlackWhites = new ArrayList<>();
        List<Long> activeUserIds = new ArrayList<>();
        for (var obj : listsave) {
            UserSimple userItem = null;
            if (obj.getUserId() != null && obj.getUserId() > 0) {
                userItem = mapUserSimple.containsKey("UserID:" + obj.getUserId()) ? mapUserSimple.get("UserID:" + obj.getUserId()) : null;
            }

            if (userItem == null) {
                if (StringUtils.isNotBlank(obj.getMobile())) {
                    userItem = mapUserSimple.containsKey("Mobile:" + obj.getMobile()) ? mapUserSimple.get("Mobile:" + obj.getMobile()) : null;
                }
            } else {
                obj.setMobile(userItem.getMobile());
            }
            RiskUserRecord myRiskUserRecord = null;
            if (obj.getUserId() != null && obj.getUserId() > 0) {
                myRiskUserRecord = mapRiskUserRecord.containsKey("UserID:" + obj.getUserId()) ? mapRiskUserRecord.get("UserID:" + obj.getUserId()) : null;
            }
            if (myRiskUserRecord == null) {
                if (StringUtils.isNotBlank(obj.getMobile())) {
                    myRiskUserRecord = mapRiskUserRecord.containsKey("Mobile:" + obj.getMobile()) ? mapRiskUserRecord.get("Mobile:" + obj.getMobile()) : null;
                }
            }
            if (StringUtils.isBlank(obj.getMobile()) && userItem == null) {

            } else {
                //region riskUserRecord赋值
                RiskUserRecord riskUserRecord = new RiskUserRecord();
                riskUserRecord.setGroupId(groupId);
                riskUserRecord.setProjectId(projectId);
                riskUserRecord.setUserId(userItem == null ? 0L : userItem.getId());
                riskUserRecord.setMobile(obj.getMobile());
                riskUserRecord.setBlackWhite(obj.getBlackWhite());
                riskUserRecord.setStartTime(ToDateTime(obj.getStartTime()));
                riskUserRecord.setEndTime(ToDateTime(obj.getEndTime()));
                riskUserRecord.setRuleIds("[]");
                if (StringUtils.isNotBlank(obj.getRuleIds())) {
                    var myrules = obj.getRuleIds().replace("，", ",");
                    try {
                        List<Long> rulesList = Arrays.stream(myrules.split(","))  // 按逗号分割成字符串数组
                                .map(Long::parseLong)                      // 转为 Long
                                .collect(Collectors.toList());
                        //List<Long> riskBlacklistRuleIds = riskBlacklistRuleRepository.getRiskBlacklistRuleIds(groupId, projectId, rulesList);
                        riskUserRecord.setRuleIds(JSON.toJSONString(rulesList));
                    } catch (Exception e) {

                    }
                }
                //riskUserRecord.setRuleIds(obj.getRuleIds());
                riskUserRecord.setMarkId(user.getId());
                riskUserRecord.setMarker(user.getName() == null ? "" : user.getName());
                riskUserRecord.setMarkTime(LocalDateTime.now());
                riskUserRecord.setCreaterId(user.getId());
                riskUserRecord.setCreater(user.getName() == null ? "" : user.getName());
                riskUserRecord.setCreateTime(LocalDateTime.now());
                riskUserRecord.setUpdaterId(user.getId());
                riskUserRecord.setUpdater(user.getName() == null ? "" : user.getName());
                riskUserRecord.setUpdateTime(LocalDateTime.now());
                riskUserRecord.setBizStatus(BizStatusEnum.NORMAL.getCode());
                if (myRiskUserRecord == null) {
                    insertList.add(riskUserRecord);
                } else {
                    riskUserRecord.setId(myRiskUserRecord.getId());
                    riskUserRecord.setCreater(myRiskUserRecord.getCreater());
                    riskUserRecord.setCreaterId(myRiskUserRecord.getCreaterId());
                    riskUserRecord.setCreateTime(myRiskUserRecord.getCreateTime());
                    updateList.add(riskUserRecord);
                }
                //endregion

                //region riskUserHistory赋值
                RiskUserHistory riskUserHistory = new RiskUserHistory();
                riskUserHistory.setGroupId(riskUserRecord.getGroupId());
                riskUserHistory.setProjectId(riskUserRecord.getProjectId());
                riskUserHistory.setUserId(riskUserRecord.getUserId());
                riskUserHistory.setMobile(riskUserRecord.getMobile());
                riskUserHistory.setStartTime(riskUserRecord.getStartTime());
                riskUserHistory.setEndTime(riskUserRecord.getEndTime());
                riskUserHistory.setOperateType(riskUserRecord.getBlackWhite());
                riskUserHistory.setOperateRemark(obj.getOperateRemark());
                riskUserHistory.setRuleIds(riskUserRecord.getRuleIds());
                riskUserHistory.setCreaterId(user.getId());
                riskUserHistory.setCreater(user.getName() == null ? "" : user.getName());
                riskUserHistory.setUpdaterId(user.getId());
                riskUserHistory.setUpdater(user.getName() == null ? "" : user.getName());
                riskUserHistoryList.add(riskUserHistory);
                //endregion

                if (userItem != null) {
                    //region activeUserIds
                    UserBlackWhiteParam param = new UserBlackWhiteParam();
                    param.setMobile(userItem.getMobile());
                    param.setUserId(userItem.getId());
                    param.setBlackWhite(obj.getBlackWhite());
                    UserBlackWhites.add(param);
                    if (projectId != null && projectId > 0) {
                        activeUserIds.add(userItem.getId());
                    }
                    //activeUserIds.add(userItem.getId());
                    //endregion
                }
            }


        }

        userBlackWhiteListParam.setUserBlackWhites(UserBlackWhites);

        if (insertList.size() > 0) {
            riskUserRecordRepository.saveBatch(insertList);
        }
        if (updateList.size() > 0) {

            riskUserRecordRepository.updateByIds(updateList);
        }
        if (riskUserHistoryList.size() > 0) {
            riskUserHistoryRepository.saveBatch(riskUserHistoryList);
        }
        if (UserBlackWhites.size() > 0) {
            userDataService.updateUserBlackWhiteList(userBlackWhiteListParam);
        }
        if (activeUserIds.size() > 0) {
            userDataService.activeProjectList(activeUserIds, projectId);
        }
    }

    private Map<String, RiskUserRecord> toMapRiskUserRecord(List<RiskUserRecord> riskUserRecordList) {
        Map<String, RiskUserRecord> map = new LinkedHashMap<>();
        if (!CollectionUtils.isEmpty(riskUserRecordList)) {
            for (var item : riskUserRecordList) {
                String key_UserId = "UserID:" + item.getUserId();
                String key_mobile = "Mobile:" + item.getMobile();
                if (!map.containsKey(key_UserId)) {
                    map.put(key_UserId, item);
                }
                if (!map.containsKey(key_mobile)) {
                    map.put(key_mobile, item);
                }
            }
        }
        return map;
    }

    private Map<String, UserSimple> toMapUserSimple(List<UserSimple> userList) {
        Map<String, UserSimple> map = new LinkedHashMap<>();
        if (!CollectionUtils.isEmpty(userList)) {
            for (var item : userList) {
                String key_UserId = "UserID:" + item.getId();
                String key_mobile = "Mobile:" + item.getMobile();
                if (!map.containsKey(key_UserId)) {
                    map.put(key_UserId, item);
                }
                if (!map.containsKey(key_mobile)) {
                    map.put(key_mobile, item);
                }
            }
        }
        return map;
    }


    private Function<List<RiskUserRecordUpLoadData>, Boolean> checkRiskUserRecord(Long groupId, Long projectId) {
        return list -> {
//            try {
            if (CollectionUtils.isEmpty(list)) {
                return true;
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
                        LocalDateTime localDateTimeEnd = ToDateTime(currentRiskUserRecord.getEndTime());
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
//            } catch (Exception e) {
//                throw new BizException(0, "请使用“下载模板”提供的excel文件作为模板导入");
//            }

            return true;
        };
    }

    private LocalDateTime ToDateTime(String strDate) {
//        try {
//            DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
//            LocalDateTime dateTime = LocalDateTime.parse(strDate, formatter);
//            return dateTime;
//        } catch (Exception ex) {
//            return null;
//        }
        if (StringUtils.isBlank(strDate)) {
            return null;
        }


        List<String> patterns = Arrays.asList(
                "yyyy-MM-dd HH:mm:ss",        // 常见数据库格式
                "yyyy/MM/dd HH:mm:ss",        // 斜杠分隔
                "yyyy/M/d H:mm:ss",
                "yyyy/M/d HH:mm:ss",
                "yyyy-M-d H:mm:ss",
                "yyyy-M-d HH:mm:ss",
                "yyyy-MM-dd'T'HH:mm:ss",      // ISO 标准
                "dd-MM-yyyy HH:mm:ss",        // 欧洲日期格式
                "MM/dd/yyyy HH:mm:ss",        // 美国日期格式
                "yyyyMMddHHmmss",             // 无分隔符
                "yyyy-MM-dd'T'HH:mm:ss.SSS",  // 带毫秒
                "yyyy-MM-dd HH:mm",           // 无秒
                "yyyy-MM-dd"                  // 仅日期
        );

        for (String pattern : patterns) {
            try {
                DateTimeFormatter formatter = DateTimeFormatter.ofPattern(pattern);
                return LocalDateTime.parse(strDate, formatter);
            } catch (DateTimeParseException e) {

            }
        }
        return null;
    }


    public boolean uploadRemoveRiskUserRecords(@NotNull Long groupId, Long projectId, @NotNull InputStream inputStream) {
//        try {
        if (projectId.longValue() > 0) {
            Project project = projectRepository.selectById(projectId);
            if (project == null) {
                throw new BizException(0, "projectId不存在");
            }
            groupId = project.getGroupId();
        }
        EasyExcelUtils.handle(inputStream, 0, 2, removeRiskUserRecord(groupId), checkRemoveRiskUserRecord(groupId), RiskUserRecordRemoveData.class);
//        } catch (Exception e) {
//            throw new BizException(0, "请使用“下载模板”提供的excel文件作为模板导入");
//        }
        return true;
    }

    private Consumer<List<RiskUserRecordRemoveData>> removeRiskUserRecord(Long groupId) {
        return list -> {
            try {
                List<RiskUserRecordRemoveData> listsave = new ArrayList<>();
                for (RiskUserRecordRemoveData itemData : list) {
                    listsave.add(itemData);
                    if (listsave.size() >= 500) {
                        removeListRiskUserRecord(listsave, groupId);
                        listsave.clear();
                    }
                }
                if (listsave.size() > 0) {
                    removeListRiskUserRecord(listsave, groupId);
                    listsave.clear();
                }

            } catch (Exception e) {
                LOGGER.error("请使用“下载模板”提供的excel文件作为模板导入", e);
            }
        };
    }

    private Function<List<RiskUserRecordRemoveData>, Boolean> checkRemoveRiskUserRecord(Long groupId) {
        return list -> {
            try {
                if (CollectionUtils.isEmpty(list)) {
                    return true;
                }
                if (list.size() > 10000) {
                    throw new BizException(0, "最多支持10000条数据");
                }
                // 错误信息列表
                ArrayList<String> errorMsgs = new ArrayList<>();

                for (int i = 0; i < list.size(); i++) {
                    RiskUserRecordRemoveData currentRiskUserRecord = list.get(i);
                    if (currentRiskUserRecord.getUserId() == null) {
                        currentRiskUserRecord.setUserId(0L);
                    }
                    int rowIndex = currentRiskUserRecord.getRowIndex();
                    if (currentRiskUserRecord.getUserId().longValue() == 0 && StringUtils.isEmpty(currentRiskUserRecord.getMobile())) {
                        errorMsgs.add("第" + rowIndex + "行手机号码和用户ID不能同时为空");
                    }
                }
                if (!errorMsgs.isEmpty()) {
                    throw new BizException(0, Joiner.on(",").join(errorMsgs));
                }

            } catch (Exception e) {
                throw new BizException(0, "请使用“下载模板”提供的excel文件作为模板导入");
            }

            return true;
        };
    }

    public void removeListRiskUserRecord(List<RiskUserRecordRemoveData> listsave, Long groupId) {
        if (CollectionUtils.isEmpty(listsave)) {
            return;
        }
        List<String> mobils = listsave.stream().filter(f -> StringUtils.isNotBlank(f.getMobile())).map(m -> m.getMobile()).collect(Collectors.toList());
        List<Long> userIds = listsave.stream().filter(f -> f.getUserId() != null && f.getUserId() != 0).map(m -> m.getUserId()).collect(Collectors.toList());
        UserSimpleListParam request = new UserSimpleListParam();
        request.setGroupId(groupId);
        request.setUserId(userIds);
        request.setMobiles(mobils);
//        List<UserSimple> userList = userDataService.getUserSimpleList(request);
        List<RiskUserRecord> riskUserRecordList = riskUserRecordRepository.getRiskUserRecordByIds(userIds, mobils, groupId);
//        var mapRiskUserRecord = toMapRiskUserRecord(riskUserRecordList);
//        var mapUserSimple = toMapUserSimple(userList);

        List<RiskUserRecord> updateList = new ArrayList<>();
        List<RiskUserHistory> riskUserHistoryList = new ArrayList<>();

        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        user = Optional.ofNullable(user).orElse(new CMSUserDTO());
        UserBlackWhiteListParam userBlackWhiteListParam = new UserBlackWhiteListParam();
        userBlackWhiteListParam.setGroupId(groupId);
        List<UserBlackWhiteParam> UserBlackWhites = new ArrayList<>();

        List<Long> userids = new ArrayList<>();
        List<String> mobile = new ArrayList<>();

        for (RiskUserRecordRemoveData obj : listsave) {
            if (obj.getUserId() == null) {
                obj.setUserId(0L);
            }

//            UserSimple userItem = null;
//            if (obj.getUserId().longValue() > 0) {
//                userItem = mapUserSimple.containsKey("UserID:" + obj.getUserId()) ? mapUserSimple.get("UserID:" + obj.getUserId()) : null;
//            }
//            if (userItem == null) {
//                if (StringUtils.isNotBlank(obj.getMobile())) {
//                    userItem = mapUserSimple.containsKey("Mobile:" + obj.getMobile()) ? mapUserSimple.get("Mobile:" + obj.getMobile()) : null;
//                }
//            }

//            RiskUserRecord myRiskUserRecord = null;
//            if (obj.getUserId().longValue() > 0) {
//                myRiskUserRecord = mapRiskUserRecord.containsKey("UserID:" + obj.getUserId()) ? mapRiskUserRecord.get("UserID:" + obj.getUserId()) : null;
//            }
//            if (myRiskUserRecord == null) {
//                if (StringUtils.isNotBlank(obj.getMobile())) {
//                    myRiskUserRecord = mapRiskUserRecord.containsKey("Mobile:" + obj.getMobile()) ? mapRiskUserRecord.get("Mobile:" + obj.getMobile()) : null;
//                }
//            }
//            if (myRiskUserRecord != null) {
//                myRiskUserRecord.setBlackWhite(0);
//                myRiskUserRecord.setUpdaterId(user.getId());
//                myRiskUserRecord.setUpdater(user.getName());
//                myRiskUserRecord.setUpdateTime(LocalDateTime.now());
//                updateList.add(myRiskUserRecord);
//
//                //region riskUserHistory赋值
//                RiskUserHistory riskUserHistory = new RiskUserHistory();
//                riskUserHistory.setGroupId(myRiskUserRecord.getGroupId());
//                riskUserHistory.setProjectId(myRiskUserRecord.getProjectId());
//                riskUserHistory.setUserId(myRiskUserRecord.getUserId());
//                riskUserHistory.setMobile(myRiskUserRecord.getMobile());
//                riskUserHistory.setStartTime(myRiskUserRecord.getStartTime());
//                riskUserHistory.setEndTime(myRiskUserRecord.getEndTime());
//                riskUserHistory.setOperateType(myRiskUserRecord.getBlackWhite());
//                riskUserHistory.setOperateRemark(obj.getOperateRemark());
//                riskUserHistory.setRuleIds(myRiskUserRecord.getRuleIds());
//                riskUserHistoryList.add(riskUserHistory);
//                //endregion
//
//            }

//            if (userItem != null) {
//                UserBlackWhiteParam param = new UserBlackWhiteParam();
//                param.setMobile(userItem.getMobile());
//                param.setUserId(userItem.getId());
//                param.setBlackWhite(0);
//                UserBlackWhites.add(param);
//            }

            if (obj.getUserId().longValue() > 0) {
                UserBlackWhiteParam param = new UserBlackWhiteParam();
                param.setMobile(obj.getMobile());
                param.setUserId(obj.getUserId());
                param.setBlackWhite(0);
                UserBlackWhites.add(param);
                userids.add(obj.getUserId());
            }
            if (StringUtils.isNotBlank(obj.getMobile())) {
                mobile.add(obj.getMobile());
            }
        }
        riskUserRecordRepository.updateRemoveBlackWhite(groupId, 0L, userids, mobils, StringUtils.isBlank(user.getName()) ? "" : user.getName(), user.getId());

//        if (updateList.size() > 0) {
//
//            riskUserRecordRepository.updateBatchById(updateList);
//        }
        if (riskUserHistoryList.size() > 0) {
            riskUserHistoryRepository.saveBatch(riskUserHistoryList);
        }
        if (UserBlackWhites.size() > 0) {
            userBlackWhiteListParam.setUserBlackWhites(UserBlackWhites);
            userDataService.updateUserBlackWhiteList(userBlackWhiteListParam);
        }
    }

    //region 添加用户到黑白名单

    /**
     * 添加用户到黑白名单
     *
     * @param request
     * @return
     */
    public boolean insert(@NotNull RiskUserRecordInsertRequest request) {
        if (request.getUserId() == null) {
            request.setUserId(0L);
        }
        if (request.getProjectId() == null) {
            request.setProjectId(0L);
        }
        // 判断用户是否在特殊名单中
        RiskUserRecord oldRecord = null;
        if (request.getUserId().longValue() > 0) {
            oldRecord = riskUserRecordRepository.getByUserId(request.getGroupId(), request.getUserId());
        }
        if (oldRecord == null && StringUtils.isNotBlank(request.getMobile())) {
            oldRecord = riskUserRecordRepository.getByMobile(request.getGroupId(), request.getMobile());
        }

        if (oldRecord != null && oldRecord.getBlackWhite().equals(request.getOperateType())) {
            String errorMsg = BlackWhiteOperateEnum.TO_BLACK.getCode() == request.getOperateType() ? "用户已在黑名单中" : "用户已在白名单中";
            throw new BizException(MpBizCodeEnum.USER_ALREADY_IN_BLACK_OR_WHITE.getCode(), errorMsg);
        }
        self.insertOrUpdateCore(request, oldRecord);

        updateOther(request);

        return true;
    }
    //endregion

    //region insertOrUpdateCore

    @Transactional(rollbackFor = Exception.class)
    public void insertOrUpdateCore(@NotNull RiskUserRecordInsertRequest request, RiskUserRecord riskUserRecord) {
        if (riskUserRecord == null) {
            riskUserRecord = new RiskUserRecord();
            riskUserRecord.setGroupId(request.getGroupId());
            riskUserRecord.setProjectId(request.getProjectId());
            riskUserRecord.setUserId(request.getUserId());
            riskUserRecord.setMobile(request.getMobile());
            riskUserRecord.setBlackWhite(request.getOperateType());
            riskUserRecord.setStartTime(request.getStartTime());
            riskUserRecord.setEndTime(request.getEndTime());
            if (CollectionUtils.isEmpty(request.getRuleIds())) {
                riskUserRecord.setRuleIds("[]");
            } else {
                riskUserRecord.setRuleIds(JSON.toJSONString(request.getRuleIds()));
            }
            CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
            riskUserRecord.setMarkId(currentUser.getId());
            riskUserRecord.setMarker(currentUser.getName());
            riskUserRecord.setMarkTime(LocalDateTime.now());
            riskUserRecordRepository.insert(riskUserRecord);
        } else {
            riskUserRecord.setGroupId(request.getGroupId());
            riskUserRecord.setProjectId(request.getProjectId());
            riskUserRecord.setUserId(request.getUserId());
            riskUserRecord.setMobile(request.getMobile());
            riskUserRecord.setBlackWhite(request.getOperateType());
            riskUserRecord.setStartTime(request.getStartTime());
            riskUserRecord.setEndTime(request.getEndTime());
            if (CollectionUtils.isEmpty(request.getRuleIds())) {
                riskUserRecord.setRuleIds("[]");
            } else {
                riskUserRecord.setRuleIds(JSON.toJSONString(request.getRuleIds()));
            }
            CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
            riskUserRecord.setMarkId(currentUser.getId());
            riskUserRecord.setMarker(currentUser.getName());
            riskUserRecord.setMarkTime(LocalDateTime.now());
            riskUserRecordRepository.updateById(riskUserRecord);
        }

        RiskUserHistory riskUserHistory = new RiskUserHistory();
        riskUserHistory.setGroupId(riskUserRecord.getGroupId());
        riskUserHistory.setProjectId(riskUserRecord.getProjectId());
        riskUserHistory.setUserId(riskUserRecord.getUserId());
        riskUserHistory.setMobile(riskUserRecord.getMobile());
        riskUserHistory.setStartTime(riskUserRecord.getStartTime());
        riskUserHistory.setEndTime(riskUserRecord.getEndTime());
        riskUserHistory.setOperateType(request.getOperateType());
        riskUserHistory.setOperateRemark(request.getRemark());
        riskUserHistory.setRuleIds(riskUserRecord.getRuleIds());
        riskUserHistoryRepository.insert(riskUserHistory);
    }

    //endregion

    //region 调整特殊用户

    /**
     * 调整特殊用户
     *
     * @param request
     * @return
     */
    public boolean updateBlackWhite(@NotNull RiskUserRecordUpdateRequest request) {
        RiskUserRecord riskUserRecord = riskUserRecordRepository.getById(request.getId());
        if (riskUserRecord == null) {
            throw new BizException(MpBizCodeEnum.RISK_USER_RECORD_NOT_EXISTS);
        }

        if (riskUserRecord.getBlackWhite().equals(request.getOperateType())) {
            throw new BizException(MpBizCodeEnum.REPEATE_OPERATION_TO_CHANGE_BLACK_WHITE);
        }
        riskUserRecord.setRuleIds("[]");
        riskUserRecord.setStartTime(null);
        riskUserRecord.setEndTime(null);
        if (request.getOperateType() == BlackWhiteOperateEnum.NONE.getCode()) {
            if (riskUserRecord.getBlackWhite() == 1) {
                if (CollectionUtils.isEmpty(request.getRuleIds())) {
                    riskUserRecord.setRuleIds("[]");
                } else {
                    riskUserRecord.setRuleIds(JSON.toJSONString(request.getRuleIds()));
                }
            }
            riskUserRecord.setStartTime(request.getStartTime());
            riskUserRecord.setEndTime(request.getEndTime());
            self.updateCore(request, riskUserRecord);
        } else {
            if (BlackWhiteOperateEnum.LEAVE_WHITE.getCode() == request.getOperateType()
                    || BlackWhiteOperateEnum.LEAVE_BLACK.getCode() == request.getOperateType()) {
                // 移出白名单 或 移出黑名单
                riskUserRecord.setBlackWhite(0);
            } else {
                // 移入白名单 或 移入黑名单
                riskUserRecord.setBlackWhite(request.getOperateType());
                if (request.getOperateType() == 1) {
                    if (CollectionUtils.isEmpty(request.getRuleIds())) {
                        riskUserRecord.setRuleIds("[]");
                    } else {
                        riskUserRecord.setRuleIds(JSON.toJSONString(request.getRuleIds()));
                    }
                }
            }
            riskUserRecord.setStartTime(request.getStartTime());
            riskUserRecord.setEndTime(request.getEndTime());
            self.updateCore(request, riskUserRecord);

            if (riskUserRecord.getUserId() == null) {
                riskUserRecord.setUserId(0L);
            }
            if (riskUserRecord.getUserId().longValue() > 0) {
                // 更新crm 用户黑白名单
                userDataService.updateUserBlackWhite(riskUserRecord.getUserId(), riskUserRecord.getGroupId(), riskUserRecord.getBlackWhite());
            }


        }


        return true;
    }

    //endregion

    @Transactional(rollbackFor = Exception.class)
    public void updateCore(@NotNull RiskUserRecordUpdateRequest request, RiskUserRecord riskUserRecord) {
        RiskUserHistory riskUserHistory = new RiskUserHistory();
        riskUserHistory.setGroupId(riskUserRecord.getGroupId());
        riskUserHistory.setMobile(riskUserRecord.getMobile());
        riskUserHistory.setProjectId(riskUserRecord.getProjectId());
        riskUserHistory.setUserId(riskUserRecord.getUserId());
        riskUserHistory.setOperateType(request.getOperateType());
        riskUserHistory.setOperateRemark(request.getRemark());
        riskUserHistory.setRuleIds(riskUserRecord.getRuleIds());
        riskUserHistory.setEndTime(riskUserRecord.getEndTime());
        riskUserHistory.setStartTime(riskUserRecord.getStartTime());
        riskUserHistory.setRuleIds(riskUserRecord.getRuleIds());

        riskUserHistoryRepository.insert(riskUserHistory);
        riskUserRecordRepository.updateById(riskUserRecord);
    }

    private void updateOther(@NotNull RiskUserRecordInsertRequest request) {
        // 更新crm 用户黑白名单
        if (request.getUserId() != null && request.getUserId() > 0) {
            userDataService.updateUserBlackWhite(request.getUserId(), request.getGroupId(), request.getOperateType());
            // 手动激活用户项目
            if (request.getProjectId() != null && request.getProjectId() > 0) {

                userDataService.activeProject(request.getUserId(), request.getProjectId());
            }
        }
    }
}
