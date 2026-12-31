<!--
 * @Author: phil
 * @Date: 2025-05-23 11:38:09
-->
<template>
  <jt-page class="spot-management" title="地点列表">
    <jt-form v-model:value="searchData" :row-props="{ gutter: 30 }" :col-props="{ span: 6 }" :form-items="siteSearchFormItems" @submit="handleSubmit" />

    <jt-table ref="tableRef" :transform-params="getParams" :transform-data-source="onDataSourceTransform" :columns="siteColumns" :api="areaRequest.requestGetAreaList" @btn-click="handleClick">
      <template #toolbar>
        <jt-button v-for="btn in toolBarBtnList" :authCode="btn.authCode" :key="btn.key" plain type="primary" @click="onToolbarClick(btn)">
          <el-icon v-if="btn.code === 'add'"> <Plus /> </el-icon>{{ btn.label }}
        </jt-button>


        <jt-button class="sync" type="primary" @click="handleSync">同步服务区</jt-button>
      </template>
    </jt-table>
  </jt-page>
</template>

<script setup>
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import { initSiteColumns, siteSearchFormItems, toolBarBtnList } from './data.config'
import areaRequest from '@/api/area'
import { useGo } from '@/hooks/web/usePage'
const { go } = useGo()
const route = useRoute()

const tableRef = ref(null)
const searchData = ref({
  areaType: '',
  areaStatus: '',
  areaId: '',
})

const siteColumns = computed(() => {
  return initSiteColumns()
})

const getParams = () => {
  return {
    ...searchData.value,
  }
}

const onDataSourceTransform = (data) => {
  return data.map((item) => {
    return {
      ...item,
      areaTypeStr: { 1: '服务区', 2: '收费站', 3: '文旅景区' }[item.areaType],
      showBtns: ['detail', item.areaType === 1 ? '' : 'edit', item.areaStatus ? 'close' : 'open'],
      areaStatusStr: { 0: '关闭', 1: '开启' }[item.areaStatus],
    }
  })
}

const handleSync = async () => {
  await areaRequest.requestPoseSyncAreaList({ mallId: route.query.mallID })
  ElMessage.success('同步成功')
}

// 重新获取数据
const handleSubmit = () => {
  tableRef.value.fetchData()
}

const onToolbarClick = async (item) => {
  if (item.code === 'add') {
    go({ name: 'siteManagement-siteEdit' })
  } else {
    await areaRequest.requestPostExportAreaList(getParams())
    ElMessageBox.confirm('导出成功！点击【确定】去下载中心查看', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    }).then(() => {
      var url = `${config.local}/Export/ExportExcelList?mallID=${route.query.mallID}&groupID=6`
      window.open(url)
    })
  }
}

const handleClick = async ({ item, row }) => {
  switch (item.code) {
    case 'open':
    case 'close':
      await areaRequest.requestPostUpdateAreaStatus({
        id: row.id,
        areaStatus: row.areaStatus ? 0 : 1,
      })
      setTimeout(() => {
        handleSubmit()
      }, 200)
      break
    case 'edit':
    case 'detail':
      go({ name: 'siteManagement-siteEdit', query: { id: row.id, type: item.code } })
      break
    default:
      break
  }
}
</script>

<style scoped lang="scss">
  .jt-table-toolbar {
    position: relative;
    .sync {
      position: absolute;
      right: 0;
    }
  }
</style>
