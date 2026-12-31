#!/bin/bash
### run at remote business server machine
### 2020/12/1

# show cmd and exit when error
set -ex

# set param
container_name=$1
image_fullname=$2
ext_run_param=$3
#application_dir=/mnt/application_dir/$container_name/
echo $container_name
echo $image_fullname
echo $ext_run_param

#====================================================docker pull====================================================
echo -e '\ndocker pull'

docker pull $image_fullname


#====================================================docker stop====================================================
echo -e '\ndocker stop'

docker_runningId=`docker ps -aq --filter name=$container_name`

if [ -n "$docker_runningId" ]
then
	# echo "beging stop container name:$container_name, id:$docker_runningId"
	# docker stop $docker_runningId
	
	echo "begin remove container name:$container_name, id:$docker_runningId"
	docker rm -f $docker_runningId
else
	echo "no container name:$container_name"
fi



#====================================================docker run====================================================
echo -e '\ndocker run'

#mkdir -p $application_dir

docker run -itd --name $container_name $ext_run_param $image_fullname


echo 'end.'
