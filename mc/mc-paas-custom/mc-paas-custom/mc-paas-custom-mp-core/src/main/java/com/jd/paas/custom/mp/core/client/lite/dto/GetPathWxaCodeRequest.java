package com.jd.paas.custom.mp.core.client.lite.dto;

public class GetPathWxaCodeRequest {
    private String Path;
    private String MiniAppId;
    private Long MallId;
    private Integer CodeWidth;
    private Boolean AutoColor;
    private String LineColor;
    private Boolean IsHyaline;

    public String getPath() {
        return Path;
    }

    public void setPath(String path) {
        Path = path;
    }

    public String getMiniAppId() {
        return MiniAppId;
    }

    public void setMiniAppId(String miniAppId) {
        MiniAppId = miniAppId;
    }

    public Long getMallId() {
        return MallId;
    }

    public void setMallId(Long mallId) {
        MallId = mallId;
    }

    public Integer getCodeWidth() {
        return CodeWidth;
    }

    public void setCodeWidth(Integer codeWidth) {
        CodeWidth = codeWidth;
    }

    public Boolean getAutoColor() {
        return AutoColor;
    }

    public void setAutoColor(Boolean autoColor) {
        AutoColor = autoColor;
    }

    public String getLineColor() {
        return LineColor;
    }

    public void setLineColor(String lineColor) {
        LineColor = lineColor;
    }

    public Boolean getHyaline() {
        return IsHyaline;
    }

    public void setHyaline(Boolean hyaline) {
        IsHyaline = hyaline;
    }
}
