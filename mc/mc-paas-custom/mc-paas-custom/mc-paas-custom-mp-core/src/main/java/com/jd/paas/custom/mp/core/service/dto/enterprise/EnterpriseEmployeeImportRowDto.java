package com.jd.paas.custom.mp.core.service.dto.enterprise;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import lombok.Data;

/**
 * @Author Liu-Peng
 * @Date 2026/8/7
 * @Desc 企业员工关系批量导入Excel行DTO（对应上传模板列）
 */
@Data
public class EnterpriseEmployeeImportRowDto {
    /**
     * 行号（解析后由 service 填充，1-based，含表头）
     */
    @ExcelIgnore
    private Integer rowIndex;

    @ExcelProperty("用户手机号")
    private String mobile;

    @ExcelProperty("用户姓名")
    private String userName;

    @ExcelProperty("员工工号")
    private String employeeNo;

    @ExcelProperty("岗位信息")
    private String position;

    /**
     * 入职时间（yyyy-MM-dd HH:mm:ss 或 yyyy-MM-dd）
     */
    @ExcelProperty("入职时间")
    private String entryTimeStr;

    /**
     * 失败原因（仅异常数据文件使用，导入时不读此列）
     */
    @ExcelProperty("失败原因")
    private String failReason;
}
