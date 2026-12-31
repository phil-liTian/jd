<template>
  <el-dialog v-model="dialogTableVisible" width="60%" draggable :destroy-on-close="true">
    <template #header>
      <el-text class="drawer-title">版本日志</el-text>
    </template>
    <div class="drawer-main centent">
      <div class="input-s">
        <el-input class="input_round" size="large" v-model.trim="keyword" clearable placeholder="输入关键字" @change="onInput">
          <template #prefix>
            <el-icon class="el-input__icon">
              <search />
            </el-icon> </template
        ></el-input>
      </div>
      <el-table :data="tableData" border style="width: 100%" max-height="500">
        <el-table-column prop="operationType" label="操作类型" width="160"></el-table-column>
        <el-table-column prop="operator" label="操作人" width="165"> </el-table-column>
        <el-table-column prop="operationTime" label="操作时间" width="165"> </el-table-column>
        <el-table-column prop="description" label="备注">
          <template #default="scope">
            <p v-html="scope.row.description"></p>
          </template>
        </el-table-column>
      </el-table>
      <el-pagination
        class="pagination"
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
        :current-page="page.index"
        :page-sizes="page.sizes"
        :page-size="page.size"
        layout="total, sizes, prev, pager, next, "
        :total="page.total">
      </el-pagination>
    </div>
    <div class="footbtns foot">
      <el-button type="primary" round @click="close">关闭</el-button>
    </div>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import _ from 'lodash'
import { getVersionLogs } from '@/api/version'

const tableData = reactive([] as any)

const dialogTableVisible = ref(true)
const keyword = ref('')
const close = () => {
  dialogTableVisible.value = false
}

const page = reactive({
  sizes: [10, 20, 30, 50, 100],
  size: 10,
  index: 1,
  total: 10,
})

const handlePaging = () => {}

const handleSizeChange = (size: number) => {
  page.index = 1
  page.size = size
  getLogs()
}

const handleCurrentChange = (index: number) => {
  page.index = index
  getLogs()
}

const onInput = () => {
  page.index = 1
  getLogs()
}

const getLogs = async () => {
  const params = {
    keyword: keyword.value,
    paging: { index: page.index, size: page.size },
  }
  let response = (await getVersionLogs(params)) as any
  let list = response.list
  list.forEach((x: any) => {
    if (x.operationType == 'PUBLISH') {
      x.operationType = '发布'
    } else if (x.operationType == 'DELETE_DATA') {
      x.operationType = '删除'
    } else if (x.operationType == 'SWITCH_DATA') {
      x.operationType = '数据切换'
    } else if (x.operationType == 'UPGRADE_PATCH') {
      x.operationType = '刷新'
    } else if (x.operationType == 'ONLINE_PROD') {
      x.operationType = '上线'
    } else if (x.operationType == 'ROLLBACK_PRE') {
      x.operationType = '预发回滚'
    } else if (x.operationType == 'ROLLBACK_PROD') {
      x.operationType = '正式回滚'
    } else if (x.operationType == 'INVALIDATE') {
      x.operationType = '作废'
    } else if (x.operationType == 'RESET_DATA') {
      x.operationType = '操作重置'
    }
  })
  page.total = response.paging.availCnt
  tableData.splice(0)
  tableData.push(...list)
}
onMounted(() => {
  getLogs()
})
</script>

<style scoped lang="scss">
.foot {
  display: flex;
  flex-direction: row-reverse;
}
.pagination {
  margin-top: 15px;
}
.input-s {
  width: 200px;
  float: left;
  margin-bottom: 12px;
}
</style>
