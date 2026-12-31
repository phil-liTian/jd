package com.jd.mallcoo.custom.mpcore.utils;

/**
 * 单元格元数据
 */
public class CellMeta {

    public CellMeta(int x, int y, Object value, int type) {
        this.x = x;
        this.y = y;
        this.value = value;
        this.type = type;
    }

    public CellMeta(CellRange cellRange, CellStyleData cellStyle, int x, int y, Object value, int type) {
        this.cellRange = cellRange;
        this.cellStyle = cellStyle;
        this.x = x;
        this.y = y;
        this.value = value;
        this.type = type;
    }

    private CellRange cellRange;
    private CellStyleData cellStyle;
    private int x;
    private int y;
    private Object value;
    private int type;
    private short height;
    private short witht;

    public short getHeight() {
        return height;
    }

    public CellMeta setHeight(int height) {
        this.height =(short) height;
        return this;
    }

    public short getWitht() {
        return witht;
    }

    public CellMeta setWitht(int witht) {
        this.witht = (short) witht;
        return this;
    }

    public CellStyleData getCellStyle() {
        return cellStyle;
    }

    public void setCellStyle(CellStyleData cellStyle) {
        this.cellStyle = cellStyle;
    }

    public CellRange getCellRange() {
        return cellRange;
    }

    public void setCellRange(CellRange cellRange) {
        this.cellRange = cellRange;
    }

    /**
     * 0:string,1:boolean,2:double,3:Date,4:Calendar,5:RichTextString
     * @return
     */
    public int getType() {
        return type;
    }

    /**
     * @param type{0:string,1:boolean,2:double,3:Date,4:Calendar,5:RichTextString}
     */
    public void setType(int type) {
        this.type = type;
    }

    public int getX() {
        return x;
    }

    public void setX(int x) {
        this.x = x;
    }

    public int getY() {
        return y;
    }

    public void setY(int y) {
        this.y = y;
    }

    public Object getValue() {
        return value;
    }

    public void setValue(Object value) {
        this.value = value;
    }

}
