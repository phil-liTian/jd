<!--坐席列表-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">积分换礼优惠配置</div>
      <!-- <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="170px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item class="el-form-item--custom" label="关键字：" prop="Keyword">
                  <el-input v-model="searchForm.Keyword" style="width: 240px" placeholder="礼品名称，编号" />
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="default" plain type="primary" @click="submitForm">
                <el-icon><Search /></el-icon>&nbsp;&nbsp;查询</el-button
              >
               <el-button size="default" plain type="default" @click="resetForm(searchFormRef)">重置</el-button> 
            </el-form-item>
          </el-form>
      </div>-->
    <div class="mg-operation-box">
        <!-- <el-button plain type="primary" @click="updateData(0)"
            ><el-icon><Plus /></el-icon>&nbsp;&nbsp;新增</el-button
          >
          <el-button plain type="primary" @click="refresh"
            ><el-icon><Refresh /></el-icon>&nbsp;&nbsp;刷新</el-button
          > -->
      </div> 
      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe>
          <el-table-column label="规则属性" prop="TypeName"></el-table-column>
          <el-table-column label="优惠规则名称" prop="RightName"></el-table-column>
          <el-table-column label="活动规则类型" prop="RightTypeName"></el-table-column>
          <el-table-column label="启用状态" prop="Name">
            <template v-slot="scope">
              <el-tag :class="getStatusExtCss(scope.row.Status)" 
               style="color: #fff; border-style: none" 
              @click="doUpdateStatus(scope.row)" >
                {{ scope.row.StatusName }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" width="180">
            <template v-slot="scope">
              <template v-if="scope.row.Href">
                <el-button link type="primary" size="small" @click="gotoConfig(scope.row.Href)"
                  ><el-icon><Edit /></el-icon>&nbsp;&nbsp;配置</el-button
                >
              </template>
            </template>
          </el-table-column>
        </el-table>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getPreferentialList,setDiscountSet } from '@/api/preferential'
import config from '@/utils/config'
import store from '@/store'
const use_Router = useRouter()
let mallId: number = store.getters.mallId

let tableData = reactive({
  data: [],
  loading: true,
})
//获取坐席列表
const getData = async () => {
  Object.assign(tableData, {
    loading: true,
  })
  const res: any = await getPreferentialList({
    MallID: mallId,
  })
  if (res.m === 1) {
    const result = res.d ? res.d : []
    Object.assign(tableData, {
      data: result,
      loading: false,
    })
  } else {
    Object.assign(tableData, {
      data: [],
      loading: false,
    })
  }
}
//获取状态的样式
const getStatusExtCss = (statusExt: number) => {
  if (statusExt == 0) {
    return 'label-warning'
  } else if (statusExt > 0) {
    return 'label-success'
  } else {
    return 'label-danger'
  }
}

const doUpdateStatus = (row: any) => {
  var message = ''
  switch (row.Status) {
    case 1:
      message = '确认要禁用【'+row.RightName+'】吗？'
      break
    case 0:
      message = '确认要启用【'+row.RightName+'】吗？'
      break
    default:
      break
  }
  if (!message) {
    ElMessage.error('参数异常')
    return
  }
  ElMessageBox.confirm(message, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(async () => {
      let res: any = await setDiscountSet({ ...row,MallID:mallId})
      if (res.m == 1) {
        getData()
      } else {
        ElMessage.error(res.e || '网络异常，请稍后重试')
      }
    })
    .catch(() => {})
}
const gotoConfig = (href: string) => {
  href=href.replace("{mallid}",`${mallId}`)
  href=href.replace(`${config.gift_old}/gift`,`${config.local}/a/console/gift`)
  //兼容老数据
  window.open(href)
}
onMounted(() => {
  getData()
})
</script>
<style lang="scss" scoped>
.label-info {
  background-color: #5bc0de;
}
.label-warning {
  background-color: #f0ad4e;
}
.label-danger {
  background-color: #dfba49;
}
.label-success {
  background-color: #5cb85c;
}
</style>
