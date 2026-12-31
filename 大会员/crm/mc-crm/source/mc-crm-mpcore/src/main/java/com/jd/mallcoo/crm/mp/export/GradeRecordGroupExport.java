package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.crm.mp.export.converters.GradeChangeTypeConverter;
import com.jd.mallcoo.crm.mp.export.converters.GradeTypeConverter;
import com.jd.mallcoo.crm.mp.export.converters.LocalDateTimeConverter;

import java.time.LocalDateTime;

public class GradeRecordGroupExport extends GradeRecordProjectExport {

    @ExcelProperty("会员池id")
    private Long memberPoolId;
    /**
     * 会员池名称
     */
    @ExcelProperty("会员池名称")
    private String memberPoolName;

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public String getMemberPoolName() {
        return memberPoolName;
    }

    public void setMemberPoolName(String memberPoolName) {
        this.memberPoolName = memberPoolName;
    }
}
