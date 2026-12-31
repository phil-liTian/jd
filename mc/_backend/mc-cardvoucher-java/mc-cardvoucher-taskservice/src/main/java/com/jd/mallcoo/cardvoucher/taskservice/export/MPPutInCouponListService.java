package com.jd.mallcoo.cardvoucher.taskservice.export;


import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONObject;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.contract.common.Tuple;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInInfoTRuleInfo;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.common.utils.ExcelHelper;
import com.jd.mallcoo.cardvoucher.common.utils.GUDIHelper;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.mp.business.DataPermissionType;
import com.jd.mallcoo.cardvoucher.mp.business.PrivacyDataBusiness;
import com.jd.mallcoo.cardvoucher.mp.repository.sendcoupon.MPPutInCouponRuleRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.sendcoupon.MPPutInInfoTRuleInfoRepository;
import com.jd.mallcoo.cardvoucher.taskservice.core.AuthCommon;
import com.jd.mallcoo.cardvoucher.taskservice.util.ConfigHelper;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;

/**
 * 导出发券详情导出任务
 */
@Service
public class MPPutInCouponListService implements IExportService {
    
    // ==================== 初始化 ====================
    
    /**
     * 后台发券详情表-异步仓储
     */
    @Autowired
    private MPPutInInfoTRuleInfoRepository mppiciRep;
    
    /**
     * 后台发券模板表-异步仓储
     */
    @Autowired
    private MPPutInCouponRuleRepository mppicrRep;

    @Autowired
    private AuthCommon authCommon;

    @Autowired
    private ExportCore exportCore;

    @Autowired
    private ConfigHelper configHelper;
    
    /**
     * 导出文件存放目录（临时目录）
     */
    private static String tempPath = "";
    
    /**
     * 存储目录(相对路径)
     */
    private static String saveRelativePath = "";
    
    /**
     * 存储目录(绝对路径)
     */
    private static String saveAbsolutePath = "";
    
    private static String yaSuoFileName = "";
    
    // ==================== 导出 ====================
    
    /**
     * 导出
     */
    @Override
    public void export(UserExportTask item) {
        if (item.getExportTaskType() != ExportTaskType.MPPutInCouponList.getCode()) {
            return;
        }
        
        // 判断查询条件是否存在
        if (item.getQueryString() == null || item.getQueryString().isEmpty()) {
            item.setDesc("未检测到查询条件");
            exportCore.failure(item);
            return;
        }
        
        // 检查此任务是否已经执行过
        if (exportCore.checkExportIn(item.getId())) {
            return;
        }
        
        // ==================== 判断当前导出用户是否有 导出敏感数据 的权限 ====================
        Tuple<Boolean, String> sdeCheckTup = authCommon.sensitiveDataExportCheck(item.getUid());
        if (sdeCheckTup.getItem2() != null && !sdeCheckTup.getItem2().isEmpty()) {
            item.setDesc(sdeCheckTup.getItem2());
            exportCore.failure(item);
            return;
        }
        
        // 把当前任务状态改为导出中
        exportCore.exportIn(item);
        
        LocalDateTime dt = LocalDateTime.now();
        saveAbsolutePath = System.getProperty("user.dir") + "/";
        tempPath = saveRelativePath = "CouponExport/" + dt.getYear() + "/" + dt.getMonthValue() + "/" + dt.getDayOfMonth() + "/" + item.getUid() + "/MPPutInCoupon/";
        
        // ==================== 发券详情导出 ====================
        
        yaSuoFileName = "";
        // 压缩文件名称
        yaSuoFileName = GUDIHelper.getBy16();
        // 获取存储目录的相对路径
        saveRelativePath += "Release/" + yaSuoFileName + "/";
        // 获取存储目录的绝对路径
        saveAbsolutePath += saveRelativePath;
        // 获取导出文件临时存放路径
        tempPath = System.getProperty("user.dir") + tempPath + yaSuoFileName + "/";

        // 取得查询条件
        JSONObject queryDocument = JSON.parseObject(item.getQueryString());

        // 构建查询条件
        QueryWrapper<MPPutInInfoTRuleInfo> qw = new QueryWrapper<>();
        for (String key : queryDocument.keySet()) {
            Object value = queryDocument.get(key);
            qw.eq(key, value);
        }
        
        // 通过查询条件取得数据的总数量
        long count1 = mppiciRep.count(qw);
        
        // 判断是否存在数据
        if (count1 == 0) {
            item.setDesc("当前查询条件下无任何数据");
            exportCore.failure(item);
            return;
        }
        Long maxCount = Long.valueOf(configHelper.getMaxExportCount());
        // 判断数据是否超过上限
        if (count1 > maxCount) {
            item.setDesc("当前查询条件下得到的数据数量为：[" + count1 + "],已经超出导出数据最大值上限!");
            exportCore.failure(item);
            return;
        }
        Integer queryCount = Integer.valueOf(configHelper.getSingleQueryCount());
        // 取得获取数据的次数
        int pageSize1 = (int) Math.ceil((double) count1 / (double) queryCount);
        
        String fileName = "";

        CMSUserDTO cmsUser = authCommon.getCmsUserById(item.getUid());

        try {
            // ==================== 循环获取并生成Excel ====================

            for (int i = 0; i < pageSize1; i++) {
                int skip = i * queryCount;
                
                QueryWrapper<MPPutInInfoTRuleInfo> pageQw = new QueryWrapper<>();
                for (String key : queryDocument.keySet()) {
                    Object value = queryDocument.get(key);
                    pageQw.eq(key, value);
                }

                // 获取奖券记录
                List<MPPutInInfoTRuleInfo> mppiciList = mppiciRep.getQuery(
                        pageQw, queryCount,
                    skip
                );
                
                // 判断是否存在奖券记录
                if (mppiciList == null || mppiciList.isEmpty()) {
                    item.setDesc("当前查询条件下无任何数据");
                    exportCore.failure(item);
                    break;
                }
                
                // Excel文件名称
                fileName = "后台发券详情 " + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")) + "-[" + i + "].xls";
                
                // 生成Excel数据
                var excelData = mPPutInCouponInfoExcelData(sdeCheckTup.getItem1(), cmsUser, mppiciList);
                
                // 导出Excel
                ExcelHelper.exportExcel(excelData, tempPath, fileName);
                fileName = "";

            }
            
            // 将压缩文件上传到阿里云OSS
            String fileKey = configHelper.getUploadBaseKey() + "/MPPutInCoupon/" + item.getUid();
            exportCore.uploadFile(fileKey, tempPath, saveAbsolutePath, "后台发券详情", item);
            
        } catch (Exception ex) {
            item.setDesc("生成失败，异常原因：【" + ex.getMessage() + "】");
            exportCore.failure(item);
        }
    }
    
    
    
    // ==================== 生成发券详情表数据 ====================
    
    /**
     * 生成发券详情表Excel数据
     * @param haveSensitiveDataExport 是否有敏感数据导出权限
     * @param cmsUser CMS用户
     * @param mppicilst 发券用户信息集合
     * @return Excel数据列表
     */
    private List<Map<String, Object>> mPPutInCouponInfoExcelData(boolean haveSensitiveDataExport, CMSUserDTO cmsUser, List<MPPutInInfoTRuleInfo> mppicilst) {
        List<Map<String, Object>> result = new ArrayList<>();

        // 添加数据行
        for (MPPutInInfoTRuleInfo item : mppicilst) {
            Map<String, Object> row = new java.util.HashMap<>();
            row.put("用户ID", item.getUserID() < 1 ? "" : String.valueOf(item.getUserID()));
            row.put("会员卡号", item.getCardNumber() != null ? item.getCardNumber() : "");
            row.put("手机号码", PrivacyDataBusiness.replaceMobile(cmsUser, item.getPhoneNumber(), haveSensitiveDataExport, DataPermissionType.EXPORT));
            row.put("券编号", item.getCouponRuleNo() != null ? item.getCouponRuleNo() : "");
            row.put("券名称", item.getCouponName() != null ? item.getCouponName() : "");
            row.put("异常用户", item.getIsEnable() != null && item.getIsEnable() ? "否" : "是");
            row.put("发券状态", item.getIsSuccess() != null && item.getIsSuccess() ? "成功" : "失败");
            row.put("描述", item.getIsSuccess() != null && item.getIsSuccess() ? "" : (item.getDesc() != null ? item.getDesc() : ""));
            result.add(row);
        }

        return result;
    }
    
    // ==================== 辅助类 ====================
    

}
