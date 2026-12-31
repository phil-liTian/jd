package mc.jd.mallcoo.mp.core.config;

import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

@Component
@ConfigurationProperties(prefix = "cdn.manifest")
public class CdnManifestProperties {

    private List<String> styles = new ArrayList<>();
    private List<String> headScripts = new ArrayList<>();
    private List<String> bodyScripts = new ArrayList<>();

    public List<String> getStyles() {
        return styles;
    }

    public void setStyles(List<String> styles) {
        this.styles = styles;
    }

    public List<String> getHeadScripts() {
        return headScripts;
    }

    public void setHeadScripts(List<String> headScripts) {
        this.headScripts = headScripts;
    }

    public List<String> getBodyScripts() {
        return bodyScripts;
    }

    public void setBodyScripts(List<String> bodyScripts) {
        this.bodyScripts = bodyScripts;
    }

    public Map<String, List<String>> toResources() {
        Map<String, List<String>> resources = new LinkedHashMap<>();
        resources.put("styles", new ArrayList<>(styles));
        resources.put("headScripts", new ArrayList<>(headScripts));
        resources.put("bodyScripts", new ArrayList<>(bodyScripts));
        return resources;
    }
}
