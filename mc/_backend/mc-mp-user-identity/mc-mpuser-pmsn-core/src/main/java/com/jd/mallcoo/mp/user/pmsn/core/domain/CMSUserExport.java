package com.jd.mallcoo.mp.user.pmsn.core.domain;

import com.alibaba.excel.annotation.ExcelProperty;
import com.alibaba.excel.annotation.format.NumberFormat;
import com.alibaba.excel.annotation.write.style.ColumnWidth;
import lombok.Data;

@Data
public class CMSUserExport {
    @NumberFormat("#")
    @ColumnWidth(10)
    @ExcelProperty("编号")
    private long id;

    @ColumnWidth(20)
    @ExcelProperty("账号")
    private String name;

    @ColumnWidth(20)
    @ExcelProperty("昵称")
    private String nickName;

    @ColumnWidth(20)
    @ExcelProperty("用户类型")
    private String userType;

    @ColumnWidth(50)
    @ExcelProperty("商场权限")
    private String mallName;

    @ColumnWidth(50)
    @ExcelProperty("店铺权限")
    private String shopName;

    @ColumnWidth(50)
    @ExcelProperty("功能角色")
    private String roleName;

    @ColumnWidth(20)
    @ExcelProperty("上次登录时间")
    private String lastLoginTime;

    @ColumnWidth(20)
    @ExcelProperty("邮箱")
    private String email;

    @ColumnWidth(20)
    @ExcelProperty("创建时间")
    private String createTime;

    @ColumnWidth(10)
    @ExcelProperty("状态")
    private String status;

    @ColumnWidth(10)
    @ExcelProperty("是否存在安全风险")
    private String flag;

    @ColumnWidth(20)
    @ExcelProperty("手机号")
    private String mobile;
}
