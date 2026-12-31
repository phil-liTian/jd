package com.jd.paas.custom.mp.core.service.dto;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.alibaba.excel.annotation.format.DateTimeFormat;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/2/28 13:46
 * @Desc 认证记录导出dto
 */
@Data
public class StudentVerifyRecordExportDto {
    /**
     * 认证记录编号
     */
    @ExcelProperty("认证编号")
    private String verifyNo;

    /**
     * 会员手机号
     */
    @ExcelProperty("手机号")
    private String mobile;

    /**
     * 会员卡号
     */
    @ExcelProperty("会员卡号")
    private String cardNo;

    /**
     * 创建时间
     */
    @ExcelProperty("创建时间")
    @DateTimeFormat("yyyy-MM-dd")
    private LocalDateTime createTime;

    /**
     * 认证来源描述 1:主动认证 2:邀请认证 3:扫码认证 4:批量认证 5:客服认证
     */
    @ExcelProperty("认证来源")
    private String verifySourceDesc;

    /**
     * 自定义参数 邀请人UID、带参码标识、操作人账号
     */
    @ExcelProperty("自定义参数")
    private String customParam;

    /**
     * 操作类型说明
     */
    @ExcelProperty("操作类型")
    private String operatorTypeDesc;;

}
