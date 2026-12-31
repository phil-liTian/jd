<template>
  <div v-if="props.id !== ''" class="shop-info-body" v-loading="loading">
    <div
      v-for="item in serviceList"
      class="info-one-demo"
      :style="{
        boxShadow: `var(--el-box-shadow-lighter)`,
      }">
      <div class="header-infor">
        <!--        <img />-->
        <div>{{item.shopName}}</div>
      </div>
      <el-form :inline="true" class="demo-form-inline">
        <el-form-item label="电话：" class="w50">
          {{item.phone}}
        </el-form-item>
        <el-form-item label="合作单位：" class="w50">
          {{item.cooperator}}
        </el-form-item>
        <el-form-item label="提供服务：" class="w50">
          {{serviceClassList[item.serviceTypeId]}}
        </el-form-item>
        <el-form-item label="是否24小时：" class="w50">
          {{item.isAllDay === 1 ? '是' : '否'}}
        </el-form-item>
        <el-form-item label="营业时间：" class="w50">
          {{item.openingHours}}
        </el-form-item>
        <el-form-item label="门店简介：" class="w100">
          {{item.introduction}}
        </el-form-item>
      </el-form>
    </div>
    <div class="out-of-service" v-if="serviceList.length <= 0 && !loading">
      暂无门店信息
    </div>
  </div>
  <div style="width: 100%;height: 200px;display: flex;align-items: center;justify-content: center;" v-else>
    请选择服务区
  </div>
</template>

<script lang="ts" setup>
import { serviceAllShopList, serviceTypeList } from '@/api/service';
import { ref, reactive, onMounted } from 'vue';

const props = defineProps({
  id: {
    type: String,
    default: '',
  },
});

const serviceList = reactive<any>([]);
const serviceClassList = reactive<any>({});
const loading = ref(false);

const getServiceList = () => {
  if (props.id === '') {
    return;
  }
  loading.value = true;
  serviceAllShopList({
    serviceAreaId: props.id,
    pageNum: 1,
    pageSize: 100,
  }).then((res:any) => {
    if (res.data.errno === 0) {
      serviceList.length = 0;
      serviceList.push(...res.data.data.records);
    }
  }).finally(() => {
    loading.value = false;
  });
};
const getServiceClassList = () => {
  if (props.id === '') {
    return;
  }
  serviceTypeList({
    serviceAreaId: props.id,
    pageNum: 1,
    pageSize: 100,
  }).then((res:any) => {
    if (res.data.errno === 0) {
      serviceClassList.length = 0;
      res.data.data.records.forEach((item:any) => {
        serviceClassList[item.id] = item.serviceName;
      });
    }
  });
};
onMounted(() => {
  getServiceList();
  getServiceClassList();
});
</script>

<style lang="scss" scoped>
.shop-info-body{
  max-height: 645px;
  overflow-y: scroll;
  display: flex;
  flex-direction: column;
  padding: 10px;
  min-height: 200px;
  .info-one-demo{
    width: 800px;
    height: auto;
    padding: 20px;
    margin-bottom: 20px;
    .header-infor{
      display: flex;
      align-items: center;
      margin-bottom: 30px;
      img{
        width: 50px;
        height: 50px;
      }
      div{
        font-size: 20px;
        font-weight: 700;
        margin-left: 20px;
      }
    }
  }
  .w50{
    width: 40%;
  }
  .w100{
    width: 100%;
  }
  .out-of-service{
    display: flex;
    align-items: center;
    justify-content: center;
    width: 100%;
    height: 200px;
  }
}
</style>
