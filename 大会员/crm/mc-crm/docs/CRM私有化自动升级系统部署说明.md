# CRM私有化自动升级系统部署说明

> 2020/12/11 liangjuntang

## 一、概述

CRM私有化自动升级系统主要是用于在商场客户的私有化服务器上自动完成CRM私有化业务系统的新版本部署工作，更方便高效地完交付CRM私有化业务系统新版本。

私有化自动同步过程如下：

![私有化自动同步过程](D:\0.项目\deploy\doc\私有化应用发布系统\assets\私有化自动同步过程.png)

主要过程说明：

“私有化自动升级JOB”是部署在私有化服务器上的Java应用程序，发布任务API是由CRM研发组提供的部署在云端的web站点。

在完成新版本的开发测试及产品验收后，由发布人员通过发布系统提交发布申请将新版本docker镜像推送到docker仓库，同时发布人员通过CRM管理后台添加升级更新指令（即发布任务），更新指令包含这次新版本的docker镜像名。

部署在商场客户的私有化服务器上的“私有化自动升级JOB系统”定时轮循，当轮循到新升级任务时，开始升级过程。



依赖：

私有化服务器操作系统为Linux。

此过程需要私有化服务器访问云端的“发布任务API”及docker仓库。



源码：

见mc-crm源码库下的mc-crm-autoupdate模块



## 二、CRM私有化自动升级JOB的部署

1. **JAR包以及脚本等文件**

   文件主要由研发人员提供，其中application.yml配置文件由研发人员和运维人员共同填写完成。

   “CRM私有化自动升级JOB”的部署目录为：/mnt/myapp/mc-crm-autoupdate/

   目录内容如下：

   ![image-20201215113412258](D:\0.项目\deploy\doc\私有化应用发布系统\assets\image-20201215113412258.png)

   startup.sh是自动升级JOB系统的启动脚本，启动命令为 sh startup.sh，建议通过tmux会话、screen会话或者nohup以后台方式运行。

   mc-crm-autoupdate.jar是JOB主程序。

   config文件夹用来放配置文件，config/application.yml是JOB的配置文件，注意这里是JOB系统的配置文件，而不是CRM业务系统的。

   deploy.sh、deploy-remote.sh是升级CRM业务系统过程用到的脚本。

   logs文件夹用来存放JOB运行日志文件以及监控日志，运行startup.sh时会自动创建logs文件夹，其中log.txt、monitorlog.txt会自动生成不需创建。

   monitor.sh 用来定时监控容器运行状态，发现受监控容器停止将会自动重启该容器，监控启动命令为 sh monitor.sh，建议以后台方式运行。

   需要在monitor.sh中填写受监控的容器名，以下为monitor.sh脚本片段，给containerNames变量右边添加容器名，多个容器名以空格间隔开。

   ```shell
   #!/bin/bash
   #监控容器的运行状态
   
   # 填写需要监控的容器名列表
   containerNames=(crm3.openapi.autoupdate1 crm3.openapi.autoupdate2)
   ```

2. **application.yml配置文件的配置项说明**

   示例文件及说明见下，注明了哪些由研发人员填写，哪些由运维人员填写：

   注意：一台服务器可能有多个应用，每个应用对应一组属性，比如以下是应用1和应用2两组属性。

   ```yaml
   # 发布任务API地址（研发人员填写）
   autoupdate.api.url: http://openapi.crm-t.mallcoo.cn/
   
   identity:
     # 机器ID（运维人员填写，需知会研发人员，用于创建升级任务，要确保同一商场客户下的唯一性）
     machine_id: web1
     # 密匙key（研发人员填写）
     key: crm3.openapi
     # 公钥（研发人员填写）
     publickey: 123
     # 私钥（研发人员填写）
     privatekey: 123
     # 升级部署时用到的脚本（固定不变）
     autoupdateshell: /mnt/myapp/mc-crm-autoupdate/deploy.sh
     # 应用列表
     applications:
       # 应用1
       # applicationId与CRM一键升级管理后台的站点/服务编号一致（研发人员填写）
       - applicationId: crm3.openapi.autoupdate1
         # 项目code，需确保唯一性，建议与发布系统的项目code一致。不要轻易变更，变更需要重新部署应用并把旧应用的容器干掉（研发人员填写）
         projectCode: crm3.openapi.autoupdate1
         # 客户私有云编号（研发人员填写）
         clientId: test_crm3.openapi.autoupdate1
         # 宿主机与容器端口映射，左为宿主机端口，右为容器端口，容器端口默认固定为8080（运维人员填写）
         port_param: -p 8001:8080
         # host映射，其中的IP一般是Nginx服务器IP（运维人员填写）
         host_param: --add-host=xx1.mallcoo.cn:127.0.0.1 --add-host=xx2.mallcoo.cn:127.0.0.1
       # 应用2
       - applicationId: crm3.openapi.autoupdate2
         projectCode: crm3.openapi.autoupdate2
         clientId: test_crm3.openapi.autoupdate2
         port_param: -p 8002:8080
         host_param: --add-host=xx1.mallcoo.cn:127.0.0.1 --add-host=xx2.mallcoo.cn:127.0.0.1
   ```

3. 部署

   准备好以上文件后，将文件放到所有私有化服务器的指定部署目录中。

   哪台私有化服务器需要支持自动升级就需在上面跑自动升级JOB，JOB下的application.yml配置了要部署哪些应用，比如机器A要部署应用1和应用2那么yml文件中配置应用1和应用2，而机器B只需要部署应用1，那么机器B上的yml文件就只需要配置应用1。多个应用宿主机端口从8001开始往下递增，比如上例应用1和应用2的8001、8002。

   对于CRM私有化自动升级JOB的部署，不同客户的部署只有application.yml配置文件的区分。



## 三、CRM私有化业务系统的容器

私有化业务系统容器与云端容器大体类似。

与云端类似，私有化服务器在宿主机上业务系统的目录为 /mnt/myapp

文件结构示例如下

![image-20201211161237524](D:\0.项目\deploy\doc\私有化应用发布系统\assets\image-20201211161237524.png)

/mnt/myapp/业务系统名/config/application.properties 是业务系统配置文件。

业务系统数据文件目录为/mnt/myapp/业务系统名/data/，用于存放业务系统导出数据等情况生成的临时文件。



## 四、注意事项
1. 商场私有化服务器需要访问云端发布任务API，以及访问云端公网docker仓库，因此需商场允许web服务器可以访问公网，并固定出口ip地址。
2. 需要在云端公网docker仓库后台添加商场私有化服务器的出口IP白名单。