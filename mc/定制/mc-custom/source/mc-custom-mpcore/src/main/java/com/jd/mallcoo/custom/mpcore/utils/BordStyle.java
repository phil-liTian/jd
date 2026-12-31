package com.jd.mallcoo.custom.mpcore.utils;

import org.apache.poi.ss.usermodel.BorderStyle;

public class BordStyle {
    public BordStyle(int type, BorderStyle bord_type, short color) {
        this.type = type;
        this.bord_type = bord_type;
        this.color = color;
    }

    /**
     * 0：上边框
     * 1：右边框
     * 2：下边框
     * 3：左边框
     */
    private int type;
    /**
     * 0:虚线
     * 1：实线
     */
    private BorderStyle bord_type;
    /**
     * 颜色
     * IndexedColors.xxx.getIndex()
     */
    private short color;

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public BorderStyle getBord_type() {
        return bord_type;
    }

    public void setBord_type(BorderStyle bord_type) {
        this.bord_type = bord_type;
    }

    public short getColor() {
        return color;
    }

    public void setColor(short color) {
        this.color = color;
    }
}
