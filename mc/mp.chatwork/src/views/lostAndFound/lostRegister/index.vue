<template>
  <jt-page class="lost-register" title="失物登记">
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
    <jt-table
      ref="tableRef"
      :transform-data-source="onDataSourceTransform"
      :columns="columns"
      :transform-params="getParams"
      :api="http.requestPostGetLostArticle"
      @btn-click="tableClick"
    >
    <template #toolbar>
      <jt-button type="primary" plain> 刷新 </jt-button>
      <jt-button type="primary" plain @click="exportFile" authCode="lo_export"> 导出 </jt-button>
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
      <template #slot-lostArticleStatus="{ row }">
        {{ lostArticleStatusMap[row.lostArticleStatus] }}
      </template>
      <template #slot-orderStatus="{ row }">
        {{ orderMap[row.orderStatus] }}
      </template>
    </jt-table>
    <!-- 详情 -->
    <viewDetail v-model:show="detailStatus" :info-data="infoData" />
    <status-update v-model:show="otherStatus" :info-data="infoData" :type="type" @on-submit-after="onSearch" />
  </jt-page>
</template>

<script setup lang="ts">
import http from '@/api/lostProperty'
import statusUpdate from './components/statusUpdate.vue'
import { columns, useSiteSearchFormItems } from './options'
import viewDetail from './components/viewDetail.vue'
import { ref, reactive, toRefs } from 'vue'
import { useRemoteMethod } from '@/hooks/web/useSelectService'
import { ElMessageBox } from 'element-plus'
import { orderMap, lostArticleStatusMap } from '../receiverRegister/options'
import { ElMessage } from 'element-plus'
import {useRoute} from 'vue-router'
defineOptions({ name: 'LostRegister' })
const $route = useRoute()
const state = reactive({
  otherStatus: false,
  formData: {
    serviceAreaId: '',
    categoryId: '',
    mobile: '',
    lostArticleStatus: '',
    orderStatus: '',
    createTimeStart: '',
    createTimeEnd: '',
    projectType: 2,
    recruitmentStatus: '',
    times: [],
  },
  detailStatus: false,
  infoData: {},
  currentStatus: 'shanghai',
  type: '',
  serverOptions: [],
})
const { detailStatus, infoData, otherStatus, formData, serverOptions, type } = toRefs(state)
const tableRef = ref(null)
const onDataSourceTransform = (data) => {
  return data.map((item) => {
    return {
      ...item,
      showBtns: [
        'detail',
        item.orderStatus == 1 || item.orderStatus == 2 ? 'update' : '',
        item.orderStatus == 1 ? 'cancel' : '', // 取消
        item.orderStatus == -2 ? 'cancelReason' : '', //取消原因
      ],
    }
  })
}
// 导出
const exportFile = async () => {
  try{
    await http.requestPostExportRecord({ usePage: false, pageSize: 1, pageIndex: 1,...formData.value })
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
//搜索
const onSearch = () => {
  tableRef.value.fetchData()
}
const remoteMethod = async (keyword) => {
  serverOptions.value = await useRemoteMethod(keyword)
}
const changeStatus = async (status: string, row) => {
  otherStatus.value = true
  type.value = status
  infoData.value = row
}
// 查看详情
const info = (row) => {
  detailStatus.value = true
  infoData.value = row
}

const getParams = () => {
  return {
    ...formData.value,
    createTimeStart: formData.value.times[0] ? formData.value.times[0] : '',
    createTimeEnd: formData.value.times[1] ? formData.value.times[1] : '',
  }
}
const tableClick = ({ item, row }) => {
  if (item.code === 'detail') {
    // 查看详情
    info(row)
  } else {
    changeStatus(item.code, row)
  }
}

// 获取初始化列表数据
const getClassList = async () => {
  const { data } = await http.requestPostGetClassList({ usePage: false, pageSize: 999, pageIndex: 1 })
  return [{ label: '全部', value: '' }, ...data.map((i) => ({ label: i.name, value: i.id }))]
}
const siteSearchFormItems = ref([])
onMounted(async () => {
  const res = await getClassList()
  siteSearchFormItems.value = useSiteSearchFormItems(res)
})
</script>

<style scoped lang="scss">
.lost-register {
  padding: 20px;

  .btns {
    margin: 16px 0;
  }

  .form-style {
    display: flex;
    align-items: center;

    .left {
      min-width: 120px;
      flex-shrink: 0;
    }

    .right {
      flex: 1;
    }
  }

  .form {
    :deep(.el-form-item) {
      display: block !important;
    }
  }
}
.table-img {
  width: 50px;
  height: 50px;
  padding: 5px 0;
  margin-right: 5px;
}
</style>
