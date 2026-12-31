package com.jd.mallcoo.custom.mp.contract.base;

public class UploadDataBase implements  ICustomValidate  {
    private Integer rowIndex;

    public Integer getRowIndex() {
        return rowIndex;
    }

    public void setRowIndex(Integer rowIndex) {
        this.rowIndex = rowIndex;
    }

    @Override
    public String validate() {
        return null;
    }
}
