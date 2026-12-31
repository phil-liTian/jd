<template>
  <div class="page-main">
    <div class="page-content">
      <pageTitle />

      <div class="pageManage">
        <div class="page-search">
          <el-form :inline="true" :model="formData" class="demo-form-inline" label-width="130px">
            <el-form-item label="第三方用户ID">
              <el-input v-model="formData.refId" placeholder="请输入" clearable></el-input>
            </el-form-item>
            <el-form-item label="第三方用户名">
              <el-input v-model="formData.name" placeholder="请输入" clearable></el-input>
            </el-form-item>
            <el-form-item label="第三方用户手机号">
              <el-input v-model="formData.name" placeholder="请输入" clearable></el-input>
            </el-form-item>
          </el-form>
        </div>
        <div style="padding-left: 156px">
          <el-button type="primary" plain :icon="Search" round @click="getList">查询</el-button>
          <el-button round @click="reset">重置</el-button>
        </div>
        <div class="page-table">
          <el-table :data="tableData" style="width: 100%">
            <el-table-column prop="id" label="ID" width="80" />
            <el-table-column prop="contractId" label="授权ID" min-width="80" />
            <el-table-column prop="refId" label="第三方用户ID" min-width="120" />
            <el-table-column prop="name" label="第三方用户名" min-width="210" />
            <el-table-column prop="mobile" label="第三方手机号" min-width="150" />
            <el-table-column prop="mallId" label="平台商场ID" min-width="150" />
            <el-table-column prop="status" label="状态" min-width="80">
              <template #default="{ row }">
                {{ { 1: '启用', 2: '冻结', 3: '删除' }[row.status] }}
              </template>
            </el-table-column>
            <el-table-column prop="lastLoginTime" label="最新登录时间" min-width="155" />
            <el-table-column prop="updateTime" label="最新操作时间" min-width="155" />
            <el-table-column prop="updator" label="操作人" min-width="150" />
          </el-table>
          <el-pagination
            v-model:current-page="pageing.page"
            v-model:page-size="pageing.size"
            :page-sizes="pageing.sizes"
            :small="true"
            layout="total, sizes, prev, pager, next, jumper"
            :total="pageing.total"
            @size-change="sizeChange"
            @current-change="currentChange"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted, ref, reactive, computed } from 'vue'
import pageTitle from '@/components/pageTitle.vue'
import { Search } from '@element-plus/icons-vue'
import { getContractUserList } from '@/api/contract'

import storGlobal from '@/stores/global'
import { useRoute, useRouter } from 'vue-router'
import { BooleanEnum } from '@/scripts/options'

const globalStore = storGlobal()
const checkPermission = (val) => {
  return globalStore.checkPermission(val)
}
const route = useRoute()

const formData: any = reactive({
  contractId: route.query.contractId,
  mallId: route.query.mallId,
  refId: '',
  name: '',
})
const pageing = reactive({
  page: 1,
  size: 10,
  sizes: [10, 20, 30],
  total: 0,
  lastId: 0,
  prePageIndex: 1,
})
const sizeChange = (item: any) => {
  getList()
}
const currentChange = (item: any) => {
  getList()
}

// table 动态高度
let maxHeight = ref()
const getMaxHeight = () => {
  let height = document.documentElement.clientHeight
  maxHeight.value = height - 315
}

onMounted(() => {
  getMaxHeight()
  getList()
})

const searchRef = ref(null)
const tableData = ref([])
const reset = () => {
  searchRef.value?.reset()
}
const getList = async () => {
  Object.assign(formData, {
    pageIndex: pageing.page,
    pageSize: pageing.size,
  })
  const res: any = await getContractUserList(formData)
  tableData.value = res.data.data
  pageing.total = res.data.totalCount
}

</script>

<style lang="scss" scoped>
.pageManage {
  padding-top: 60px;
}
.demo-form-inline {
  .el-form-item {
    margin-right: 10px;
    min-width: calc(33.33% - 10px);
  }
}
</style>

