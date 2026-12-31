package com.jd.mallcoo.custom.mpcore.utils;

import com.jd.mallcoo.custom.common.exception.BizException;
import org.apache.poi.ss.usermodel.*;

public class CellStyleData {
    public Cell setStyle(Cell cell, CellStyle custom_style){
        custom_style.setAlignment(getHalign());
        custom_style.setVerticalAlignment(getValign());
        if(getBordStyle()!=null){
            for (var bord_sty : getBordStyle()){
                switch (bord_sty.getType()){
                    case 0:
                        custom_style.setBorderTop(bord_sty.getBord_type());
                        custom_style.setTopBorderColor(bord_sty.getColor());
                        break;
                    case 1:
                        custom_style.setBorderRight(bord_sty.getBord_type());
                        custom_style.setRightBorderColor(bord_sty.getColor());
                        break;
                    case 2:
                        custom_style.setBorderBottom(bord_sty.getBord_type());
                        custom_style.setBottomBorderColor(bord_sty.getColor());
                        break;
                    case 3:
                        custom_style.setBorderLeft(bord_sty.getBord_type());
                        custom_style.setLeftBorderColor(bord_sty.getColor());
                        break;
                    default:
                        break;
                }
            }

        }
        cell.setCellStyle(custom_style);



        return cell;

    }
    public CellStyleData(HorizontalAlignment halign, VerticalAlignment valign) {
        this.halign = halign;
        this.valign = valign;
    }

    /**
     * 背景色
     */
    private IndexedColors background;
    /**
     * 前景色
     */
    private IndexedColors fillfore;
    /**
     * 四边框样式
     */
    private BordStyle[] bordStyle;

    /**
     * 水平方向对其方式
     */
    private HorizontalAlignment halign;
    /**
     * 垂直方向对其方式
     */
    private VerticalAlignment valign;


    public IndexedColors getBackground() {
        return background;
    }

    public void setBackground(IndexedColors background) {
        this.background = background;
    }

    public IndexedColors getFillfore() {
        return fillfore;
    }

    public void setFillfore(IndexedColors fillfore) {
        this.fillfore = fillfore;
    }
    public BordStyle[] getBordStyle() {
        return bordStyle;
    }

    public void setBordStyle(BordStyle[] bordStyle) {
        if(bordStyle==null){
            throw new BizException(0,"边框样式不能为空");
        }
        if(bordStyle.length>4){
            throw new BizException(0,"最多设置四个边框");
        }
        this.bordStyle = bordStyle;
    }


    public HorizontalAlignment getHalign() {
        return halign;
    }

    public void setHalign(HorizontalAlignment halign) {
        this.halign = halign;
    }

    public VerticalAlignment getValign() {
        return valign;
    }

    public void setValign(VerticalAlignment valign) {
        this.valign = valign;
    }
}
