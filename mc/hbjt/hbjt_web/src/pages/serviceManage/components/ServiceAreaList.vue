import { FormInstance } from "element-plus";

<template>
  <div v-if="props.id !== ''" class="service-list-body" v-loading="loading">
    <div
      v-for="(item, index) in serviceList"
      class="list-one-demo"
      :style="{
        boxShadow: `var(--el-box-shadow-lighter)`,
      }">
      <img :src="item.iconUrl" v-if="item.iconUrl" />
      <div class="default-img" v-else>暂无图片</div>
      <div>
        {{item.serviceName}}
      </div>
    </div>
    <div class="out-of-service" v-if="serviceList.length <= 0 && !loading">
      暂无服务信息
    </div>
  </div>
  <div style="width: 100%;height: 200px;display: flex;align-items: center;justify-content: center;" v-else>
    请选择服务区
  </div>
</template>

<script setup lang="ts">
import { serviceTypeList } from '@/api/service';
import { ref, reactive, onMounted } from 'vue';

const props = defineProps({
  id: {
    type: String,
    default: '',
  },
});

const serviceList = reactive<any>([]);
const loading = ref(false);

const getServiceList = () => {
  if (props.id === '') {
    return;
  }
  loading.value = true;
  serviceTypeList({
    serviceAreaId: props.id,
    pageNum: 1,
    pageSize: 100,
  }).then((res:any) => {
    if (res.data.errno === 0) {
      serviceList.length = 0;
      serviceList.push(...res.data.data.records);
      loading.value = false;
    }
  }).finally(() => {
    loading.value = false;
  });
};

onMounted(() => {
  getServiceList();
});
</script>

<style scoped lang="scss">
.service-list-body{
  display: flex;
  flex-wrap: wrap;
  padding: 10px;
  min-height: 200px;
  max-height: 645px;
  overflow-y: scroll;
  .out-of-service{
    display: flex;
    align-items: center;
    justify-content: center;
    width: 100%;
  }
  .list-one-demo{
    width: 100px;
    padding: 5px;
    display: flex;
    flex-direction: column;
    align-items: center;
    height: 140px;
    margin:0 20px 20px 0;
    border-radius: 10px;
    .default-img{
      height: 90px;
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 12px;
      color: #cccccc;
    }
    img{
      width: 90px;
      height: 90px;
      border-radius: 10px;
    }
    div{
      font-size: 14px;
      margin-top: 10px;
      font-weight: 700;
    }
  }
}
</style>
