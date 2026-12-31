package com.jd.mallcoo.crm.mp.upload;

import com.alibaba.excel.annotation.ExcelProperty;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-23
 */
public class TopCategoryUploadData extends UploadDataBase {
    /**
     * 业态名称
     */
    @ExcelProperty(index = 0)
    private String name;
    /**
     * 外部系统业态ID
     */
    @ExcelProperty(index = 1)
    private String thirdCategoryId;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getThirdCategoryId() {
        return thirdCategoryId;
    }

    public void setThirdCategoryId(String thirdCategoryId) {
        this.thirdCategoryId = thirdCategoryId;
    }
}
