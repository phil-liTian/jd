package com.phil.learning.day28;

import com.phil.learning.labs.*;
import java.nio.file.*;

/** 阅读部署文件；镜像构建与K8s部署均由学习者显式执行。 */
public class Day28Main {
    public static void main(String[] args) throws Exception {
        LabSupport.title(28,"Docker与Kubernetes部署文件");
        Path root=Files.isRegularFile(Path.of("Dockerfile"))?Path.of("."):Path.of("0demo");
        for(String name:new String[]{"Dockerfile","deploy/kubernetes.yml"}) {
            Path file=root.resolve(name);LabSupport.check(Files.isRegularFile(file),"缺少部署文件："+file);
            System.out.println("\n"+name+"\n"+Files.readString(file));
        }
        int manifests=0;
        try(var reader=Files.newBufferedReader(root.resolve("deploy/kubernetes.yml"))) {
            for(Object document:new org.yaml.snakeyaml.Yaml().loadAll(reader)) {
                LabSupport.check(document instanceof java.util.Map,"清单必须为对象");
                var manifest=(java.util.Map<?,?>)document;
                LabSupport.check(manifest.containsKey("apiVersion")&&manifest.containsKey("kind")&&manifest.containsKey("metadata"),"清单缺少基本字段");
                manifests++;
            }
        }
        LabSupport.equal(7,manifests);System.out.println("已解析7份K8s清单；此检查不等于集群部署验证。");
        System.out.println("Deployment管理Pod副本；Service提供稳定访问入口；镜像是模板，容器是运行实例。");
        System.out.println("实验命令：mvn -DskipTests package；docker build -t java-learning:local .；见 day28.md。");
    }
}
