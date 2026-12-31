<!--
 * @Author: phil
 * @Date: 2025-05-20 14:38:24
-->
<template>
  <jt-page class="receiver-register" title="客服台认领登记">
    <jt-form
      v-model:value="formData"
      :action-col-options="{ span: 4 }"
      :row-props="{ gutter: 30 }"
      :col-props="{ span: 8 }"
      :form-items="siteSearchFormItems"
      @submit="onSearch"
    >
      <template #slot-serviceAreaId>
        <el-select v-model="formData.serviceAreaId" remote filterable placeholder="请选择服务区" :remote-method="remoteMethod" clearable>
          <el-option v-for="item in serverOptions" :key="item.value" :label="item.label" :value="item.value" />
        </el-select>
      </template>
    </jt-form>
    <jt-table ref="tableRef" :columns="columns" :transform-params="getParams" :api="http.requestPostGetLostArticle" @btn-click="tableClick">
      <template #toolbar>
        <jt-button authCode="cs_add" type="primary" plain @click="addOrUpdate({ item: {}, row: { displayPicture: 1 } })">
          <el-icon>
            <Plus />
          </el-icon>
          认领登记
        </jt-button>
        <jt-button type="primary" plain @click="exportFile" authCode="cs_export"> 导出 </jt-button>
      </template>
      <template #slot-photos="{ row }">
        <el-image
          class="table-img"
          v-for="(photo, index) in row.photos"
          :key="index"
          :src="photo"
          preview-teleported
          fit="cover"
          :z-index="9"
          :preview-src-list="row.photos"
        />
      </template>
      <template #slot-orderStatus="{ row }">
        {{ orderMap[row.orderStatus] }}
      </template>
      <template #slot-recruitmentStatus="{ row }">
        {{ recruitmentMap[row.recruitmentStatus] }}
      </template>
    </jt-table>
  </jt-page>
  <add-dialog v-model:show="addStatus" :title="title" :form-data="infoData" @on-submit="onSearch" />
  <viewDetail v-model:show="detailStatus" :info-data="infoData" />
  <updateStatus v-model:show="statusChange" :status-data="infoData" @on-submit="onSearch" />
</template>

<script setup lang="ts">
import { reactive, toRefs, ref } from 'vue'
import addDialog from './components/add.vue'
import viewDetail from './components/viewDetail.vue'
import updateStatus from './components/updateStatus.vue'
import { columns, useSiteSearchFormItems, orderMap, recruitmentMap } from './options'
import http from '@/api/lostProperty'
import type { LostArticleRegistrationResp } from '@/api/types/hbjt'
import { ElMessageBox,ElMessage } from 'element-plus'
import { useRemoteMethod } from '@/hooks/web/useSelectService'
import {useStore} from 'vuex'
import {useRoute} from 'vue-router'
// import type { FormInstance, FormRules } from 'element-plus'
defineOptions({ name: 'ReceiverRegister' })
const $route = useRoute()
const $store = useStore()
const state = reactive({
  formData: {
    serviceAreaId: '',
    categoryId: '',
    mobile: '',
    recruitmentStatus: '',
    orderStatus: '',
    timeStart: '',
    timeEnd: '',
    projectType: 1,
    times: [],
  },
  orderList:[],
  addStatus: false,
  detailStatus: false,
  statusChange: false,
  title: '',
  serverOptions: [],
  srcList: ['https://fuss10.elemecdn.com/3/63/4e7f3a15429bfda99bce42a18cdd1jpeg.jpeg?imageMogr2/thumbnail/360x360/format/webp/quality/100'],
})
const { formData, addStatus, title, detailStatus, statusChange, serverOptions,orderList } = toRefs(state)
const infoData = ref<LostArticleRegistrationResp>({} as LostArticleRegistrationResp)
const tableRef = ref(null)
const getParams = () => {
  return {
    ...formData.value,
    timeStart: formData.value.times[0] ? formData.value.times[0] : '',
    timeEnd: formData.value.times[1] ? formData.value.times[1] : '',
  }
}
const onSearch = () => {
  tableRef.value.fetchData()
}
// 导出
const exportFile = async () => {
  try{
    await http.requestPostExportRecord({usePage: false, pageSize: 1, pageIndex: 1,...formData.value })
    ElMessageBox.confirm('导出成功！点击【确定】去下载中心查看', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    }).then(() => {
      window.open(`${config.local}/Export/ExportExcelList?mallID=${$route.query.mallID}&groupID=6`)
    })
  }catch(e){
     ElMessage.error(e?.d?.msg || '导出异常')
  }
}
// table 操作点击事件
// 查看详情
const info = (row: LostArticleRegistrationResp) => {
  detailStatus.value = true
  infoData.value = row
}

// 状态变更
const updateState = async (row: LostArticleRegistrationResp) => {
  statusChange.value = true
  infoData.value = row
}
// 编辑 添加
const addOrUpdate = ({ item, row }) => {
  addStatus.value = true
  infoData.value = row

  if (item.label === '编辑') {
    title.value = '编辑'
  } else {
    title.value = '新增'
  }
}

// 服务区选项 远程搜索
const remoteMethod = async (keyword) => {
    serverOptions.value = await useRemoteMethod(keyword)
}
const tableClick = ({ item, row }) => {
  if (item.code === 'info') {
    info(row)
  } else if (item.code === 'update') {
    addOrUpdate({ item, row })
  } else if (item.code === 'updateStatus') {
    updateState(row)
  }
}

// 获取初始化列表数据
const getClassList = async () => {
  const { data } = await http.requestPostGetClassList({ usePage: false, pageSize: 999, pageIndex: 1 })
  return [{ label: '全部', value: '' },...data.map((i) => ({ label: i.name, value: i.id }))]
}
const siteSearchFormItems = ref([])
onMounted(async () => {
  const res = await getClassList()
  siteSearchFormItems.value = useSiteSearchFormItems(res)
})
</script>

<style scoped lang="scss">
.receiver-register {
  .btns {
    margin: 16px 0;
  }
  .table-img {
    width: 50px;
    height: 50px;
    padding: 5px 0;
    margin-right: 5px;
  }
}
</style>
