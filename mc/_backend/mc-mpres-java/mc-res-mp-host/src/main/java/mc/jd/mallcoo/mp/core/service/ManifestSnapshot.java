package mc.jd.mallcoo.mp.core.service;

import com.fasterxml.jackson.annotation.JsonIgnoreProperties;

import java.util.List;
import java.util.Map;

@JsonIgnoreProperties(ignoreUnknown = true)
public record ManifestSnapshot(
        Map<String, List<String>> resources,
        List<Map<String, List<String>>> history,
        long ts
) {
}
