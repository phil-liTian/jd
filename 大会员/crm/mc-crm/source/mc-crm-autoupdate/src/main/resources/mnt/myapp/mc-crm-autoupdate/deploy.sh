#!/bin/bash
### 注意: 以下使用到了替换和数组语法，要使用bash执行本脚本，使用sh
### 2020/12/1

# show cmd and exit when error
set -ex

# set param
project_code=$1
image_fullname=$2
port_param=$3 # e.g. -p 10001:8080
echo $port_param
host_param=$4 # e.g. --add-host=xx1.mallcoo.cn:172.17.1.101  --add-host=xx2.mallcoo.cn:172.17.1.102
#mem_param="-m 4096M"
mem_param="-m 2048M"
docker_repo_domain=harbor.mallcoo.net
bus_server_sh='/mnt/myapp/mc-crm-autoupdate/deploy-remote.sh'
config_dir_param="-v /mnt/myapp/$project_code/config/:/mnt/myapp/config/"
data_dir_param="-v /mnt/myapp/$project_code/data/:/mnt/myapp/data/"
logs_dir_param="-v /mnt/myapp/$project_code/logs/:/mnt/myapp/logs/"

mkdir -p /mnt/myapp/$project_code/config/ /mnt/myapp/$project_code/data/ /mnt/myapp/$project_code/logs/

# set ext_run_param
ext_run_param="$port_param $dns_param $host_param $mem_param $config_dir_param $data_dir_param $logs_dir_param"

#===========================
# deploy to server
#===========================
echo "======================================================"
echo "begin ..."
bash $bus_server_sh $project_code $image_fullname "$ext_run_param"
echo "end"

pwd
