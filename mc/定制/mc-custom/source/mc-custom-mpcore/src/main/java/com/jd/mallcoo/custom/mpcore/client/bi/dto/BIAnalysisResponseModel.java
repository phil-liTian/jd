package com.jd.mallcoo.custom.mpcore.client.bi.dto;

import java.util.List;
import java.util.Map;

/**
 * @Author penghaiqing3
 * @Date 2025/11/4 15:09
 * @Desc TODO
 */
public class BIAnalysisResponseModel {
    private int code;
    private String message;
    private BIAnalysisModel data;

    public int getCode() {
        return code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public BIAnalysisModel getData() {
        return data;
    }

    public void setData(BIAnalysisModel data) {
        this.data = data;
    }

    public static class BIAnalysisModel{
        private List<Map<String,String>> rows;
        private BISettings settings;

        public List<Map<String, String>> getRows() {
            return rows;
        }

        public void setRows(List<Map<String, String>> rows) {
            this.rows = rows;
        }

        public BISettings getSettings() {
            return settings;
        }

        public void setSettings(BISettings settings) {
            this.settings = settings;
        }
    }

    public static class BISettings {
        private String type;
        private String analysisVersion;
        private List<BIColumn> columns;

        public String getType() {
            return type;
        }

        public void setType(String type) {
            this.type = type;
        }

        public String getAnalysisVersion() {
            return analysisVersion;
        }

        public void setAnalysisVersion(String analysisVersion) {
            this.analysisVersion = analysisVersion;
        }

        public List<BIColumn> getColumns() {
            return columns;
        }

        public void setColumns(List<BIColumn> columns) {
            this.columns = columns;
        }
    }

    public static class BIColumn {
        private String code;
        private String unit;
        private String alias;
        private String usage;
        private String title;
        private String preset;
        private String fullAlias;
        private boolean isHidden;
        private boolean isFilterable;
        private String dataType;

        public String getCode() {
            return code;
        }

        public void setCode(String code) {
            this.code = code;
        }

        public String getUnit() {
            return unit;
        }

        public void setUnit(String unit) {
            this.unit = unit;
        }

        public String getAlias() {
            return alias;
        }

        public void setAlias(String alias) {
            this.alias = alias;
        }

        public String getUsage() {
            return usage;
        }

        public void setUsage(String usage) {
            this.usage = usage;
        }

        public String getTitle() {
            return title;
        }

        public void setTitle(String title) {
            this.title = title;
        }

        public String getPreset() {
            return preset;
        }

        public void setPreset(String preset) {
            this.preset = preset;
        }

        public String getFullAlias() {
            return fullAlias;
        }

        public void setFullAlias(String fullAlias) {
            this.fullAlias = fullAlias;
        }

        public boolean isHidden() {
            return isHidden;
        }

        public void setHidden(boolean hidden) {
            isHidden = hidden;
        }

        public boolean isFilterable() {
            return isFilterable;
        }

        public void setFilterable(boolean filterable) {
            isFilterable = filterable;
        }

        public String getDataType() {
            return dataType;
        }

        public void setDataType(String dataType) {
            this.dataType = dataType;
        }
    }
}
