#!/bin/bash
#监控容器的运行状态

# 填写需要监控的容器名列表
containerNames=(crm3.openapi.autoupdate1 crm3.openapi.autoupdate2)

# 监控日志
monitorlog=/mnt/myapp/mc-crm-autoupdate/logs/monitorlog.txt

# 开始监听
now=`date +"%Y-%m-%d %H:%M:%S"`
echo "${now} start listening..." >> $monitorlog

# 循环监控，每30秒检查一次
while true
do  
  for containerName in ${containerNames[*]}
  do
    echo "开始检查容器：$containerName" >> $monitorlog
    
	# 检查容器是否存在，不存在则continue	
    docker_runningId=`docker ps -aq --filter name=$containerName`
	now=`date +"%Y-%m-%d %H:%M:%S"`
    if [ -n "$docker_runningId" ]
    then
      echo "${now} 存在容器名:$containerName, id:$docker_runningId" >> $monitorlog
    else
      echo "${now} 不存在容器名:$containerName" >> $monitorlog
      continue
    fi
  
    # 查看进程是否为运行状态
    exist=`docker inspect --format '{{.State.Running}}' ${containerName}`
	now=`date +"%Y-%m-%d %H:%M:%S"`
    if [ "${exist}" != "true" ]
    then      
      echo "${now} 重启docker容器，容器名称：${containerName}" >> $monitorlog
      docker start ${containerName}    
    else  
      echo "${now} 容器名称：${containerName} 正常" >> $monitorlog  
    fi
  done
  
  now=`date +"%Y-%m-%d %H:%M:%S"`
  echo "${now} 准备休眠30秒..." >> $monitorlog
  sleep 30s
done

# 停止监听
now=`date +"%Y-%m-%d %H:%M:%S"`
echo "${now} stop listening..." >> $monitorlog
