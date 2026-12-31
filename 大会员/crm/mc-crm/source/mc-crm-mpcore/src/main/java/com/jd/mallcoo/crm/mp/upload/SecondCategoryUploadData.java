package com.jd.mallcoo.crm.mp.upload;

import com.alibaba.excel.annotation.ExcelProperty;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-20
 */
public class SecondCategoryUploadData extends UploadDataBase {
    /**
     * 父业态名称
     */
    @ExcelProperty(index = 0)
    private String parentName;
    /**
     * 业态名称
     */
    @ExcelProperty(index = 1)
    private String name;
    /**
     * 外部系统业态ID
     */
    @ExcelProperty(index = 2)
    private String thirdCategoryId;
    /**
     * 外部系统业态父级ID
     */
    @ExcelProperty(index = 3)
    private String parentThirdCategoryId;


    public String getParentName() {
        return parentName;
    }

    public void setParentName(String parentName) {
        this.parentName = parentName;
    }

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

    public String getParentThirdCategoryId() {
        return parentThirdCategoryId;
    }

    public void setParentThirdCategoryId(String parentThirdCategoryId) {
        this.parentThirdCategoryId = parentThirdCategoryId;
    }
}
