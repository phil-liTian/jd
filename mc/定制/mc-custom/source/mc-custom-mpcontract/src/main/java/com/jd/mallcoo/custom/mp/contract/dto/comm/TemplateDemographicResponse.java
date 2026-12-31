package com.jd.mallcoo.custom.mp.contract.dto.comm;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

public class TemplateDemographicResponse {
    public TemplateDemographicResponse() {
        this.source = new ArrayList<>();
    }

    public List<String> getKeys() {
        return source.stream().sorted((x, y) -> Math.toIntExact(x.getId() - y.getId())).map(x -> {
            return String.format("%s【%d】", x.getConfigName(), x.getMallid());
        }).collect(Collectors.toList());
    }

    public List<Long> getValues() {
        return source.stream().sorted((x, y) -> Math.toIntExact(x.getId() - y.getId())).map(TemplateDemographicData::getCount).collect(Collectors.toList());
    }

    private List<TemplateDemographicData> source;

    public List<TemplateDemographicData> getSource() {
        return source;
    }

    public void setSource(List<TemplateDemographicData> source) {
        this.source = source;
    }
}
