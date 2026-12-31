<!--
 * @Author: phil
 * @Date: 2025-05-23 19:59:21
-->
<template>
  <jt-page :title="showTitle" class="site-edit">
    <jt-form
      ref="formRef"
      v-model:value="areaData"
      :disabled="disabled"
      :form-config="formConfig"
      :col-props="{ span: 13 }"
      :confirm-text="areaData.id ? '提交' : '保存'"
      :submit-btn-options="{ plain: false, icon: '' }"
      :form-items="formItems"
      :show-action-button-group="!disabled"
      @reset="handleCancel"
      @submit="handleSubmit"
    >
      <template #slot-serviceAreaBrief>
        <Editor v-model:value="areaData.serviceAreaBrief" :disabled="disabled" />
      </template>

      <!-- 设置位置坐标 -->
      <template #slot-coordinates>
        <Location v-model:latitude="areaData.latitude" v-model:longitude="areaData.longitude" @confirm="handleConfirmLoc" />
      </template>

      <template #slot-facilityStatus>
        <jt-table v-if="facilityList.length" :columns="facilityTableColumns" :data="facilityList" />
      </template>
      <template #slot-scenicTags>
        <el-input v-model="areaData.scenicTags" placeholder="请输入景区标签" :rules="[{ required: true, message: '请输入景区标签', trigger: 'blur' }]" />
        <div style="color: #606266">不同标签间请用逗号分割</div>
      </template>
    </jt-form>

    <jt-button v-if="disabled" :style="{ marginLeft: '220px' }" round @click="handleCancel"> 取 消 </jt-button>
  </jt-page>
</template>

<script setup>
import { computed, ref } from 'vue'
import { useRoute } from 'vue-router'
import { useGo } from '@/hooks/web/usePage'
import { useMessage } from '@/hooks/web/useMessage'
import { initFormItems, facilityTableColumns } from './data.config'
import Editor from '@/components/hbjt-business/Editor/index.vue'
import Location from '@/components/hbjt-business/Location/index.vue'
import areaRequest from '@/api/area'
import { mallId } from '@/utils/const'
import { getHighwayList } from '@/api/highway'

const { go } = useGo()
const { ElMessage } = useMessage()
const formConfig = reactive({
  labelWidth: '210px',
})
// 服务项列表
const facilityList = ref([])
const formRef = ref(null)
// 高速
const allHightwayList = ref([])

// 地点详情字段
const areaData = reactive({
  areaType: 2,
  serviceAreaName: '',
  serviceAreaCode: '',
  latitude: '',
  longitude: '',
  serviceAreaBrief: '',
  coordinates: '',
  MallID: mallId,
})

const formItems = computed(() => {
  return initFormItems({ areaData, formRef, allHightwayList })
})

const showTitle = computed(() => {
  return areaData.id ? '编辑地点' : '新增地点'
})

const disabled = computed(() => {
  const { query } = useRoute()
  return (!!areaData.id && areaData.areaType === 1) || query?.type === 'detail'
})

watch([() => areaData.latitude, () => areaData.longitude], () => {
  if (areaData.latitude && areaData.longitude) {
    areaData.coordinates = `${areaData.latitude},${areaData.longitude}`
  } else {
    areaData.coordinates = ''
  }
})

// 设置地图坐标
const handleConfirmLoc = (res) => {
  areaData.latitude = res.lat
  areaData.longitude = res.lng
  areaData.serviceAreaAddress = res.keyword
  areaData.coordinates = `${areaData.latitude},${areaData.longitude}`
}

// 取消
const handleCancel = () => {
  go({ name: 'siteManagement-list' })
}

// 提交 新增/编辑地点
const handleSubmit = async (data) => {
  let params = { ...data }
  if (Array.isArray(data?.businessHours) && data?.businessHours?.length) {
    params.businessHours = data.businessHours.join('-')
  }

  await areaRequest.requestPostSaveArea(params)
  ElMessage.success(`${data?.id ? '编辑' : '新增'}地点成功！`)
  go({ name: 'siteManagement-list' })
}

// 获取详情
const getAreaDetail = async () => {
  const { query } = useRoute()
  if (query.id) {
    const detail = await areaRequest.requestGetAreaDetail({ id: query.id })
    facilityList.value = detail?.facilityStatus || []

    // 这块逻辑为了兼容 客户别的系统导入的脏数据 暂时先这样处理 后期需要优化
    const mainPictureList = detail?.mainPicture?.split(',')
    const publicizePictureList = detail?.publicizePicture?.split(',')
    const mainPicture = mainPictureList > 1 ? mainPictureList.filter((v) => v.includes('fileid'))[0] : mainPictureList?.[0]
    const publicizePicture = publicizePictureList > 1 ? publicizePictureList.filter((v) => v.includes('fileid'))[0] : publicizePictureList?.[0]

    Object.assign(areaData, {
      ...(detail || {}),
      businessHours: detail?.businessHours?.split('-'),
      mainPicture,
      publicizePicture,
      coordinates: `${detail?.longitude},${detail?.latitude}`,
    })
  }
}

const fetchHighWayList = async () => {
  const res = await getHighwayList({})

  allHightwayList.value = res?.map((v) => ({
    ...v,
    label: v.highWaySimpleName,
    value: v.highWaySimpleName,
  }))
}

onMounted(() => {
  getAreaDetail()
  fetchHighWayList()
})
</script>

<style scoped lang="scss">
.site-edit {
  background: #fff;
  margin: 12px;
  overflow-y: auto;

  .jt-table {
    width: 800px;
  }
}
</style>
