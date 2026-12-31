package com.jd.mallcoo.task.evaluation;

import java.util.List;

/** 单批指标计算上下文。 */
public class MetricsContext {
    private List<MetricSample> samples;

    public List<MetricSample> getSamples() { return samples; }
    public void setSamples(List<MetricSample> samples) { this.samples = samples; }
}
