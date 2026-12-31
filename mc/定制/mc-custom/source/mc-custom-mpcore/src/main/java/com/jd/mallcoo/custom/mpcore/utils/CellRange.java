package com.jd.mallcoo.custom.mpcore.utils;

public class CellRange {
    public CellRange(int rowCount, int colCount) {
        this.rowCount = rowCount;
        this.colCount = colCount;
    }

    private int rowCount,  colCount;



    public int getRowCount() {
        if (rowCount > 0)
            return rowCount - 1;
        return 0;
    }

    public void setRowCount(int rowCount) {
        this.rowCount = rowCount;
    }


    public int getColCount() {
        if (colCount > 0)
            return colCount - 1;
        return 0;
    }

    public void setColCount(int colCount) {
        this.colCount = colCount;
    }
}
