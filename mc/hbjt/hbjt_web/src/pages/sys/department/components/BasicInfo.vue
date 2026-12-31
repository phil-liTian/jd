<template>
  <div v-loading="loading">
    <div v-if="props.serviceInfo.id !== '' && props.serviceInfo.level > 2">
      <el-descriptions :column="2" border element-loading-text="正在查询中。。。">
        <el-descriptions-item min-width="140px" label="服务区编码">{{info.serviceAreaCode ? info.serviceAreaCode : '--'}}</el-descriptions-item>
        <el-descriptions-item min-width="140px" label="服务区名称">{{info.serviceAreaName ? info.serviceAreaName : '--'}}</el-descriptions-item>
        <el-descriptions-item label="服务区方向">{{info.serviceAreaDirection === '1' ? '上行' : '下行'}}</el-descriptions-item>
        <el-descriptions-item label="经纬度坐标">{{`北纬：${info.lng}°,东经：${info.lat}°`}}</el-descriptions-item>
        <el-descriptions-item label="所属城市">{{info.city ? info.city : '--'}}</el-descriptions-item>
        <el-descriptions-item label="所属分公司">{{info.branchOfficeName ? info.branchOfficeName : '--'}}</el-descriptions-item>
        <el-descriptions-item label="所属服务大区">{{ info.serviceRegion ? info.serviceRegion : '--' }}</el-descriptions-item>
        <el-descriptions-item label="所属高速">{{info.expresswayName ? info.expresswayName : '--'}}</el-descriptions-item>
        <el-descriptions-item label="服务区级别">{{info.serviceAreaLevel ? info.serviceAreaLevel : '--'}}</el-descriptions-item>
        <el-descriptions-item label="服务区经理">{{info.manager ? info.manager : '--'}}</el-descriptions-item>
        <el-descriptions-item label="服务区管理电话">{{info.serviceAreaTel ? info.serviceAreaTel : '--'}}</el-descriptions-item>
        <el-descriptions-item label="分公司管理电话">{{info.branchOfficeTel ? info.branchOfficeTel : '--'}}</el-descriptions-item>
        <el-descriptions-item label="交投客服电话">{{info.customerServiceTel ? info.customerServiceTel : '--'}}</el-descriptions-item>
        <el-descriptions-item label="权属单位">{{info.ownershipUnit ? info.ownershipUnit : '--'}}</el-descriptions-item>
        <el-descriptions-item label="是否代管">{{info.isEscrow === '1' ? '是' : '否'}}</el-descriptions-item>
        <el-descriptions-item label="是否wifi覆盖">{{info.wifiCover === 1 ? '是' : '否'}}</el-descriptions-item>
        <el-descriptions-item label="服务区营业状态">{{statusOperating[info.operatingStatus]}}</el-descriptions-item>
        <el-descriptions-item label="服务区拥挤状态">{{blockingStatusOperating[info.blockingStatus]}}</el-descriptions-item>
        <el-descriptions-item label="简介">{{info.introduction ? info.introduction : '--'}}</el-descriptions-item>
      </el-descriptions>
      <h2>服务区图片</h2>
      <el-descriptions :column="1" border element-loading-text="正在查询中。。。">
        <el-descriptions-item label="服务区主图">
          <div class="demo-image__preview">
            <el-image
              v-if="info.mainPic"
              style="width: 100px; height: 100px"
              :src="info.mainPic"
              :preview-src-list="[info.mainPic]"
              :zoom-rate="1.2"
              :initial-index="4"
              fit="cover"
            />
            <span v-else>暂无图片</span>
          </div>
        </el-descriptions-item>
        <el-descriptions-item label="园区平面图">
          <div class="demo-image__preview">
            <el-image
              v-for="(item, index) in info.planPicList"
              :key="index"
              style="width: 100px; height: 100px;margin-right: 10px"
              :src="item"
              :preview-src-list="[info.planPicList[0]]"
              :zoom-rate="1.2"
              :initial-index="index"
              fit="cover"
              v-if="info.planPicList.length[0]"
            />
            <span v-else>暂无图片</span>
          </div>
        </el-descriptions-item>
        <el-descriptions-item label="服务区宣传图">
          <div class="demo-image__preview">
            <el-image
              v-for="(item, index) in info.posterPicList"
              :key="index"
              style="width: 100px; height: 100px;margin-right: 10px"
              :src="item"
              :preview-src-list="[info.posterPicList[0]]"
              :zoom-rate="1.2"
              :initial-index="index"
              fit="cover"
              v-if="info.posterPicList.length[0]"
            />
            <span v-else>暂无图片</span>

          </div>
        </el-descriptions-item>

      </el-descriptions>
    </div>
    <div v-else-if="props.serviceInfo.id !== '' && props.serviceInfo.level === 2">
      <el-descriptions :column="1" border element-loading-text="正在查询中。。。">
        <el-descriptions-item min-width="140px" label="编码">{{props.serviceInfo.code ? props.serviceInfo.code : '--'}}</el-descriptions-item>
        <el-descriptions-item min-width="140px" label="名称">{{props.serviceInfo.name ? props.serviceInfo.name : '--'}}</el-descriptions-item>
      </el-descriptions>
    </div>
    <div style="width: 100%;height: 200px;display: flex;align-items: center;justify-content: center;" v-else>
      请选择单位
    </div>
  </div>
</template>

<script setup lang="ts">
import { getDetail } from '@/api/service';

const statusOperating = {
  0: '停止营业',
  1: '正常营业',
  2: '部分营业',
};

const blockingStatusOperating = {
  0: '正常',
  1: '拥挤',
  2: '繁忙',
};

const props = defineProps({
  serviceInfo: {
    type: Object,
    default: null,
  },
});

const loading = ref(false);

const info = ref<any>({
  id: 2,
  serviceAreaCode: 'sa0002',
  serviceAreaName: '服务区2',
  serviceAreaDirection: '222',
  expresswayCode: 'e0001',
  expresswayName: '高速1',
  mainPic: null,
  posterPic: null,
  planPic: null,
  introduction: '222',
  serviceAreaTel: null,
  branchOfficeTel: null,
  customerServiceTel: null,
  lng: '15',
  lat: '105',
  cityCode: 'c001',
  city: '武汉',
  branchOfficeCode: null,
  serviceRegion: null,
  serviceAreaLevel: null,
  manager: null,
  ownershipUnit: '权属单位1',
  ownershipUnitCode: '1',
  isEscrow: null,
  operatingStatus: 0,
  blockingStatus: null,
  wifiCover: null,
  pid: null,
  deptId: null,
  remark: null,
  deleted: 0,
  createTime: null,
  createBy: null,
  updateTime: null,
  updateBy: null,
  planPicList: [],
  posterPicList: [],
});

function getDeptInfo() {
  if (!props.serviceInfo.code || props.serviceInfo.level === 2) {
    return;
  }
  const param = { id: props.serviceInfo.code };
  loading.value = true;
  getDetail(param).then((res) => {
    if (res.data.errno === 0) {
      info.value = res.data.data;
    }
  }).finally(() => {
    loading.value = false;
  });
}
watch(props.serviceInfo, (newValue, oldValue) => {
  getDeptInfo();
});
onMounted(() => {
  getDeptInfo();
});
</script>

<style lang="scss" scoped>

.basic-map-container {
  margin: 10px 0;
  width: 400px;
  height: 400px;
}

:deep(.el-descriptions__label) {
  width: 120px;
}

</style>
