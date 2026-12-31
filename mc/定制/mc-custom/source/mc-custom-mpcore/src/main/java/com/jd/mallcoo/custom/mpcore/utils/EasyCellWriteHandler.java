package com.jd.mallcoo.custom.mpcore.utils;

import com.alibaba.excel.metadata.CellData;
import com.alibaba.excel.metadata.Head;
import com.alibaba.excel.write.handler.CellWriteHandler;
import com.alibaba.excel.write.metadata.holder.WriteSheetHolder;
import com.alibaba.excel.write.metadata.holder.WriteTableHolder;
import org.apache.poi.ss.usermodel.Cell;
import org.apache.poi.ss.usermodel.Row;
import org.apache.poi.ss.util.CellRangeAddress;

import java.util.List;

public class EasyCellWriteHandler implements CellWriteHandler {

    private List<com.alibaba.excel.metadata.CellRange> cellRanges;

    public EasyCellWriteHandler(List<com.alibaba.excel.metadata.CellRange> cellRanges) {
        this.cellRanges = cellRanges;
    }

    @Override
    public void beforeCellCreate(WriteSheetHolder writeSheetHolder, WriteTableHolder writeTableHolder, Row row, Head head, Integer columnIndex, Integer relativeRowIndex, Boolean isHead) {
        // do nothing
    }

    @Override
    public void afterCellCreate(WriteSheetHolder writeSheetHolder, WriteTableHolder writeTableHolder, Cell cell, Head head, Integer relativeRowIndex, Boolean isHead) {

    }

    @Override
    public void afterCellDataConverted(WriteSheetHolder writeSheetHolder, WriteTableHolder writeTableHolder, CellData cellData, Cell cell, Head head, Integer relativeRowIndex, Boolean isHead) {

    }

    @Override
    public void afterCellDispose(WriteSheetHolder writeSheetHolder, WriteTableHolder writeTableHolder, List<CellData> cellDataList, Cell cell, Head head, Integer relativeRowIndex, Boolean isHead) {
        for (com.alibaba.excel.metadata.CellRange cellRange : cellRanges) {
            if (cell.getRowIndex() == cellRange.getFirstRow() && cell.getColumnIndex() == cellRange.getFirstCol()) {
                // 合并单元格
                writeSheetHolder.getSheet().addMergedRegion(new CellRangeAddress(cell.getRowIndex(), cellRange.getLastRow(), cell.getColumnIndex(), cellRange.getLastCol()));
            }
        }
    }
}