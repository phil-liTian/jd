package com.jd.mallcoo.cardvoucher.mp.website.controllerpublic;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListViewBase;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListViewNoNumber;
import com.jd.mallcoo.cardvoucher.contract.enums.PageType;
import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
import com.jd.mallcoo.cardvoucher.entity.basic.UseChannel;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliate;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.VerificationRule;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.common.utils.ExcelHelper;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskStatus;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.cardvoucher.mp.business.DataTableBusiness;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherInfoService;
import com.jd.mallcoo.cardvoucher.mp.service.basic.PutInChannelService;
import com.jd.mallcoo.cardvoucher.mp.service.basic.UseChannelService;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherRuleService;
import com.jd.mallcoo.cardvoucher.mp.service.basic.UserExportTaskService;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.cardvoucher.mp.website.config.WebConfig;
import com.jd.mallcoo.cardvoucher.mp.website.core.CheckLoginUtil;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.multimedia.upload.client.UploadUtil;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.multimedia.upload.client.model.FileRes;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.io.File;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 卡券信息公共服务类
 * 对应 C#: Mc.CardVoucher.MP.WebSite.ControllerPublic.CouponInfoPublic
 */
@Slf4j
@Service
@Deprecated
public class CouponInfoPublic {

    // ==================== Service 依赖 ====================

    @Autowired
    private CardVoucherRuleService cvrService;

    @Autowired
    private PutInChannelService dcService;

    @Autowired
    private UserExportTaskService uetService;

    @Autowired
    private CardVoucherInfoService cviService;

    @Autowired
    private UseChannelService useChannelService;

    @Autowired
    private CheckLoginUtil checkLoginUtil;

    @Autowired
    private WebConfig webConfig;

    @Autowired
    private UploadUtil uploadUtil;

    // ==================== 券明细列表导出Excel ====================

    /**
     * 券明细列表导出Excel
     *
     * @param param         查询入参
     * @param currentUserID 当前操作用户ID
     * @return 导出结果
     */
    public Map<String, Object> voucherDetailExport(VoucherDetailsListViewNoNumber param, long currentUserID) throws Exception{
        LocalDateTime nowTime = LocalDateTime.now();

        int minute = Integer.parseInt(webConfig.getSearchMinute());

        handleSearchWhere(param);

        String paramJson = cviService.getSelectWhereJson(param);

        boolean flag = uetService.getByTimeSlot(currentUserID, paramJson, minute, ExportTaskType.CardVoucherInfoList);
        if (flag) {
            Map<String, Object> result = new HashMap<>();
            result.put("success", true);
            result.put("mess", minute + "分钟内已下载过");
            return result;
        }

        // 是否集团层（有MallID：表示不是集团层）
        boolean isGroup = param.getMallID() <= 0;

        // 开始查询数据及处理
        // 获取要导出的总数据量
        param.setPageSize(1);
        var data = cviService.getPageWithOutPageNumber(param);
        if (data.getCode() == Code.Success.getCode() && data.getCount() > 0) {
            // 查询结果大于 单次最大数量 时，走原始的mongodb排队导出，否则直接在es中导出
            if (data.getCount() > webConfig.getEsOneGetMaxInt()) {
                return voucherDetailExportEsQueue(param, data.getCount(), currentUserID);
            } else {
                return voucherDetailExportEs(param, isGroup, currentUserID, paramJson, data.getCount());
            }
        } else {
            // 导出任务记录（导出失败）
            String desc = data.getCode() == Code.Success.getCode() ? "当前查询条件下无任何数据" : data.getMessage();
            saveUserExport(param.getMallID(), param.getGroupID(), currentUserID, paramJson, ExportTaskStatus.ExportSuccess, nowTime, desc, 0, null);
        }

        Map<String, Object> result = new HashMap<>();
        result.put("success", true);
        result.put("mess", "请等待一段时间后去下载页面下载");
        return result;
    }

    // ==================== 券详细导出【ES】 ====================

    /**
     * 券详细导出【ES】
     *
     * @param param        查询条件对象
     * @param isGroup      是否集团层导出
     * @param currentUserID 当前操作用户ID
     * @param paramJson    查询条件对象字符串
     * @param sumCount     满足当前条件的总数据量
     * @return 导出结果
     */
    private Map<String, Object> voucherDetailExportEs(VoucherDetailsListViewNoNumber param, boolean isGroup, long currentUserID, String paramJson, long sumCount) throws Exception {
        LocalDateTime nowTime = LocalDateTime.now();

        boolean haveSensitiveDataExport = checkLoginUtil.isAppointHasPermission(currentUserID, PermissionList.SensitiveDataExport, 2);
        CMSUserDTO cmsUser = AuthContextUtil.getCurrentUser();

        // 导出任务记录（导出中）
        UserExportTask userExportTask = saveUserExport(param.getMallID(), param.getGroupID(), currentUserID, paramJson, ExportTaskStatus.ExportIn, nowTime, null, sumCount, nowTime);

        // 获取 单次最大数量 数据进行导出
        param.setPageType(PageType.HomePage.getCode());
        param.setPageSize(webConfig.getEsOneGetMaxInt());
        var data = cviService.getPageWithOutPageNumber(param);

        List<Long> couponIDList = data.getData().stream().map(x -> x.getId()).collect(Collectors.toList());
        List<CouponAffiliate> cardRuleList = cvrService.getExportAffiliateList(couponIDList);
        List<Long> channelIDList = data.getData().stream().map(x -> x.getPutInChannelID()).distinct().collect(Collectors.toList());
        List<PutInChannel> channelList = dcService.getChannelListByIDs(channelIDList);
        List<UseChannel> useChannelList = useChannelService.getAll();
        List<Long> vrIDList = data.getData().stream().map(x -> x.getVerifiRuleVersionID()).distinct().collect(Collectors.toList());
        List<VerificationRule> vrList = cvrService.getVerifiRuleListByVersionIDs(vrIDList);

        // 临时目录，导出完成后会删除
        String tempFilePath = System.getProperty("user.dir") + "/CouponExport/" + nowTime.getYear() + "/" + nowTime.getMonthValue() + "/" + nowTime.getDayOfMonth() + "/" + nowTime.format(DateTimeFormatter.ofPattern("HH_mm_ss_SSS")) + currentUserID + "/";
        String fileName = String.format("券明细列表%s.xls", nowTime.format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")));
        
        // 生成DataTable
        var table = DataTableBusiness.couponToDataTable(isGroup, haveSensitiveDataExport, cmsUser, data.getData(), cardRuleList, channelList, useChannelList, vrList);

        ExcelHelper.exportExcel(table, tempFilePath, fileName);

        try {
            // 将生成的文件上传到 文件服务器
            String fileKey = webConfig.getUploadBaseKey() + "/VoucherDetailExport/" + currentUserID;
            // Tuple<String, String, String> uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(WebConfig.Site_Upload, fileKey, tempFilePath + fileName, MultiMedia.Upload.Client.Core.Enum.AuthType.Secret);
            //  需要实现文件上传，临时返回模拟结果
            FileRes uploadResult = uploadUtil.uploadFile(webConfig.getSiteUpload(), webConfig.getUploadBaseKey(), tempFilePath + fileName, AuthTypeEnum.SECRET);
            if (uploadResult.getErr() != null && !uploadResult.getErr().isEmpty()) {
                Map<String, Object> result = new HashMap<>();
                result.put("success", true);
                result.put("mess", uploadResult.getErr());
                return result;
            }

            // 导出任务记录（导出成功）
            String downloadUrl = uploadResult.getFullPath() + "?alias=" + fileName;
            uetService.success(userExportTask.getId(), downloadUrl);

            // 删除临时目录
            deleteDirectory(new File(tempFilePath));
        } catch (Exception ex) {
            // 导出任务记录（导出失败）
            uetService.fail(userExportTask.getId(), ex.toString());
        }

        Map<String, Object> result = new HashMap<>();
        result.put("success", true);
        result.put("mess", "请等待一段时间后去下载页面下载");
        return result;
    }

    // ==================== 券消息导出【ES】【排队】 ====================

    /**
     * 券消息导出【ES】【排队】
     *
     * @param param         查询条件
     * @param count         数据量
     * @param currentUserID 当前用户ID
     * @return 导出结果
     */
    private Map<String, Object> voucherDetailExportEsQueue(VoucherDetailsListViewBase param, long count, long currentUserID) {
        String selectWhereJson = cviService.getSelectWhereJson(param);
        LocalDateTime exportTiming = null;
        if (count > webConfig.getEsCardVoucherInfoTimingCountInt()) {
            exportTiming = CouponBusiness.getExportTiming();
        }
        String desc = CouponBusiness.getExportTimingDesc(exportTiming);

        saveUserExport(param.getMallID(), param.getGroupID(), currentUserID, selectWhereJson, ExportTaskStatus.Queue, null, desc, count, exportTiming);
        
        Map<String, Object> result = new HashMap<>();
        result.put("success", true);
        result.put("mess", "请等待一段时间后去下载页面下载");
        return result;
    }

    // ==================== 券明细列表 ====================

    /**
     * 处理券明细列表的查询条件
     *
     * @param param 券查询条件DTO
     */
    public void handleSearchWhere(VoucherDetailsListViewBase param) {
        if (param.getEnableTimeEnd() != null) {
            param.setEnableTimeEnd(param.getEnableTimeEnd().plusHours(23).plusMinutes(59).plusSeconds(59));
        }
        if (param.getOverdueTimeEnd() != null) {
            param.setOverdueTimeEnd(param.getOverdueTimeEnd().plusHours(23).plusMinutes(59).plusSeconds(59));
        }
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusHours(23).plusMinutes(59).plusSeconds(59));
        }
        if (param.getOperatorTimeEnd() != null) {
            param.setOperatorTimeEnd(param.getOperatorTimeEnd().plusHours(23).plusMinutes(59).plusSeconds(59));
        }
        if (param.getDelTimeEnd() != null) {
            param.setDelTimeEnd(param.getDelTimeEnd().plusHours(23).plusMinutes(59).plusSeconds(59));
        }

        if (param.getPutInChannelIDs() != null) {
            param.setPutInChannelIDs(param.getPutInChannelIDs().stream().filter(x -> x > 0).collect(Collectors.toList()));
        }
        param.setThirdPartyIDs(getListBySearchWhereSplit(param.getThirdPartyIDs()));
        param.setThirdPartyItemIDs(getListBySearchWhereSplit(param.getThirdPartyItemIDs()));
        param.setBussinessIDs(getListBySearchWhereSplit(param.getBussinessIDs()));
        param.setTraceIDs(getListBySearchWhereSplit(param.getTraceIDs()));

        // 将商场券模板编号转换为ID
        if (param.getCardVoucherRuleID() <= 0 && param.getRuleNO() != null && !param.getRuleNO().trim().isEmpty()) {
            param.setCardVoucherRuleID(cvrService.getIDByRuleNo(param.getMallID(), param.getRuleNO()));
        }
        // 将集团券模板编号转换为ID
        if (param.getGroupRuleID() <= 0 && param.getGroupRuleNo() != null && !param.getGroupRuleNo().trim().isEmpty()) {
            param.setGroupRuleID(cvrService.getIDByGroupRuleNo(param.getGroupID(), param.getGroupRuleNo()));
        }
    }

    /**
     * 获取单查询条件的多组值查询
     *
     * @param list 查询条件
     * @return 处理后的列表
     */
    private List<String> getListBySearchWhereSplit(List<String> list) {
        if (list == null) {
            return list;
        }
        list = list.stream().filter(x -> x != null && !x.trim().isEmpty()).collect(Collectors.toList());
        if (list.size() != 1) {
            return list;
        }

        String[] split = list.get(0).split("[;；]");
        List<String> result = new ArrayList<>();
        for (String item : split) {
            if (item != null && !item.trim().isEmpty()) {
                result.add(item.trim());
            }
        }
        return result;
    }

    /**
     * 获取券明细列表页面的券码是否要展示
     *
     * @param vcode 券码
     * @return 是否展示
     */
    public boolean getVCodeShow(String vcode) {
        if (vcode == null || vcode.trim().isEmpty()) {
            return true;
        } else {
            return false;
        }
    }

    // ==================== 存储导出任务 ====================

    /**
     * 存储导出任务
     *
     * @param mallID       商场ID
     * @param groupID      集团ID
     * @param userID       操作用户ID
     * @param queryString  查询条件字符串
     * @param exportStatus 导出状态
     * @param exportTime   导出时间
     * @param desc         描述
     * @param count        导出数量
     * @param exportTiming 导出定时时间
     * @return 导出任务实体
     */
    private UserExportTask saveUserExport(long mallID, long groupID, long userID, String queryString, ExportTaskStatus exportStatus,
                                          LocalDateTime exportTime, String desc, long count, LocalDateTime exportTiming) {
        // 商场层：MallID > 0 
        // 集团层：GroupID > 0
        // 注：应该要用LevelType来区分，但时间紧急，来不及处理，之后可优化
        if (mallID > 0) {
            groupID = 0;
        }

        UserExportTask entity = new UserExportTask();
        entity.setQueryString(queryString);
        entity.setMallID(mallID);
        entity.setGroupID(groupID);
        entity.setUid(userID);
        entity.setExportTaskType(ExportTaskType.CardVoucherInfoList.getCode());
        entity.setStatus(exportStatus.getCode());
        entity.setDesc(desc);
        entity.setCount(count);
        
        if (exportTime != null) {
            entity.setExportInTime(exportTime);
        }
        if (exportTiming != null) {
            entity.setExportTiming(exportTiming);
        }
        
        // 插入数据
        uetService.taskInsert(entity);

        return entity;
    }

    // ==================== 辅助方法 ====================




    /**
     * 删除目录
     */
    private void deleteDirectory(File directory) {
        if (directory.isDirectory()) {
            File[] files = directory.listFiles();
            if (files != null) {
                for (File file : files) {
                    deleteDirectory(file);
                }
            }
        }
        directory.delete();
    }


}
