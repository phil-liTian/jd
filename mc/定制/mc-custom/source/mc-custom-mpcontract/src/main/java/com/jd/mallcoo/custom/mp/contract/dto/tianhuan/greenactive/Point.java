package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.greenactive;


import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;

public class Point implements ICustomValidate {

    private String pointId;

    private String pointName;

    public String getPointId() {
        return pointId;
    }

    public void setPointId(String pointId) {
        this.pointId = pointId;
    }

    public String getPointName() {
        return pointName;
    }

    public void setPointName(String pointName) {
        this.pointName = pointName;
    }

    @Override
    public String validate() {
        if (StrUtil.isBlank(pointId)) {
            return "打卡点信息错误";
        }
        if (StrUtil.isBlank(pointName)) {
            return "打卡点名称不能为空";
        }
        return null;
    }
}
