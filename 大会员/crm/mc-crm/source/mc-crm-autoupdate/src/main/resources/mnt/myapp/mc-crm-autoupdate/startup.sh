#!/bin/bash
### startup.sh是自动升级JOB系统的启动脚本。
### 启动命令为 sh startup.sh，可以在tmux会话或screen会话中启动。
### /mnt/myapp/mc-crm-autoupdate 的文件见下，其中config和logs是文件夹
### ├── config
### │ └── application.yml
### └── deploy.sh
### └── deploy-remote.sh
### ├── logs
### ├── mc-crm-autoupdate.jar
### └── startup.sh
mkdir -p /mnt/myapp/mc-crm-autoupdate/logs

java -jar /mnt/myapp/mc-crm-autoupdate/mc-crm-autoupdate.jar --spring.config.location=/mnt/myapp/mc-crm-autoupdate/config/application.yml > /mnt/myapp/mc-crm-autoupdate/logs/log.txt