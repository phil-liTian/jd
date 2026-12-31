package com.jd.paas.custom.mp.core.service.dto.enterprise;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

import java.util.List;

/**
 * @Author Liu-Peng
 * @Date 2026/8/7
 * @Desc 企业批量导入Excel行DTO（对应上传模板列）
 */
@Data
public class EnterpriseImportRowDto {
    /**
     * 行号（解析后由 service 填充，1-based，含表头）
     */
    @ExcelIgnore
    private Integer rowIndex;

    @ExcelProperty("企业名称")
    private String enterpriseName;

    @ExcelProperty("统一社会信用代码")
    private String creditCode;

    @ExcelProperty("行业类型")
    private String industryType;

    @ExcelProperty("联系人姓名")
    private String contactName;

    @ExcelProperty("联系电话")
    private String contactPhone;

    /**
     * 签约状态（中文：合作中/待签约/已终止）
     */
    @ExcelProperty("签约状态")
    private String signStatusDesc;

    /**
     * 合同有效期-开始（yyyy-MM-dd HH:mm:ss 或 yyyy-MM-dd）
     */
    @ExcelProperty("合同有效期-开始")
    private String contractStartTimeStr;

    /**
     * 合同有效期-结束
     */
    @ExcelProperty("合同有效期-结束")
    private String contractEndTimeStr;

    /**
     * 企业等级（中文：注册企业会员/高级企业会员）
     */
    @ExcelProperty("企业等级")
    private String enterpriseLevelDesc;

    /**
     * 关联项目（项目名称，分号分隔；仅集团层生效）
     */
    @ExcelProperty("关联项目")
    private String relatedMallNames;

    /**
     * 失败原因（仅异常数据文件使用，导入时不读此列）
     */
    @ExcelProperty("失败原因")
    private String failReason;

    /**
     * 解析后填充：关联项目ID集合（由名称反查得来）
     */
    @ExcelIgnore
    private List<Long> relatedMallIds;
}
