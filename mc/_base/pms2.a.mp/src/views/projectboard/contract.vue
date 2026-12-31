<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pm-con">
        <div class="mg-operation">
          <el-button plain size="small" type="primary" v-if="table.pageData.length && checkPermission('CheckMallContractExport')" @click="listExport">导出数据</el-button>
        </div>
        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="id" width="100" label="序号" />
            <el-table-column prop="contractNo" width="180" label="合同编号" />
            <el-table-column prop="contractName" width="180" label="合同名称" />
            <el-table-column prop="contractDecimal" width="180" label="合同金额" />
            <el-table-column width="160" label="甲方合同主体">
              <template v-slot="scope">
                <el-tooltip placement="top">
                  <template #content>{{ scope.row.partyFirsts }}</template>
                  <span class="table-colum-longtxt">{{ scope.row.partyFirsts }}</span>
                </el-tooltip>
              </template>
            </el-table-column>
            <el-table-column prop="partySecondName" width="160" label="乙方合同主体" />
            <el-table-column prop="signTime" width="160" label="实际签约时间" />
            <el-table-column prop="startTime" width="160" label="合同开始时间" />
            <el-table-column prop="endTime" width="160" label="合同结束时间" />
            <el-table-column prop="creater" width="160" label="首次录入人" />
            <el-table-column prop="createTime" width="160" label="首次录入时间" />
            <el-table-column prop="initialOrderCount" width="160" label="关联首签主订单数量(单)" />
            <el-table-column prop="maintOrderCount" width="160" label="关联维保主订单数量(单)" />
            <el-table-column label="操作" width="260" fixed="right">
              <template v-slot="scope">
                <template v-for="(item, index) in scope.row.operate" :key="item.type">
                  <el-button v-if="index < 2" type="text" size="small" @click="operate(item.name, scope)">{{ item.name }}</el-button>
                </template>
                <el-popover placement="bottom-end" :width="150" trigger="hover" v-if="scope.row.operate.length > 2">
                  <div class="popover-bts">
                    <template v-for="(item, index) in scope.row.operate" :key="item.type">
                      <el-button v-if="index >= 2" type="text" size="small" @click="operate(item.name, scope)">{{ item.name }}</el-button>
                    </template>
                  </div>
                  <template #reference>
                    <el-button type="text" size="small">更多<el-icon class="el-icon--right">
                        <ArrowDown />
                      </el-icon></el-button>
                  </template>
                </el-popover>
              </template>
            </el-table-column>
          </el-table>
          <EmptyArea v-if="table.emptyShow" />
        </div>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import EmptyArea from '@/components/MP/empty.vue'
import { getContractListByMall } from '@/api/order/index'
import { onMounted, ref, reactive } from 'vue'
import { useRoute } from 'vue-router'
import { obj2Param } from '../order/components/util/orderUtil'
import { downloadFile } from '@/utils/download'
const router = useRoute()

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
})
// 导出
const listExport = async () => {
  var req = { mallId: router.query.mallId }
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/order/contract/export${obj2Param(req)}`
}
const getListString = (list: any[]) => {
  if (!list || list.length == 0) {
    return ''
  }
  let str = ''
  list.forEach((ele, index) => {
    str += list.length === index + 1 ? ele.name : ele.name + ','
  })
  return str
}
//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  var res: any = await getContractListByMall({ mallId: router.query.mallId })
  table.listLoading = false
  if (res.m === 1 && res.d.bizCode === 1) {
    var orderList = res.d.data
    orderList.forEach((element) => {
      element.partyFirsts = getListString(element.partyFirstList)
      element.operate = []
      element.operate.push({
        type: 1,
        name: '查看关联首签主订单',
      })
      element.operate.push({
        type: 2,
        name: '查看关联维保主订单',
      })
      if (element.fileList && element.fileList.length > 0) {
        element.operate.push({
          type: 3,
          name: '下载合同附件',
        })
      }
    })
    table.pageData = orderList
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}
const operate = (name: string, scope: { row: { contractNo: string; fileList: any } }) => {
  switch (name) {
    case '查看关联首签主订单':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/order/manage?contractNo=${scope.row.contractNo}&orderType=1`)
      break
    case '查看关联维保主订单':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/order/manage?contractNo=${scope.row.contractNo}&orderType=2`)
      break
    case '下载合同附件':
      downloadFiles(scope.row.fileList)
      break
  }
}
const downloadFiles = (files) => {
  if (files && files.length) {
    files.forEach((f) => {
      const { url, name } = f
      downloadFile(url, name)
    })
  }
}

onMounted(() => {
  // 初始进入后加载数据
  getList()
})
</script>
<style lang="scss" scoped>
.popover-bts {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
}
.table-colum-longtxt {
  display: inline-block;
  white-space: nowrap;
  width: 100%;
  overflow: hidden;
  text-overflow: ellipsis;
}
.pm-con {
  padding: 0 20px;
}
.mg-operation {
  margin: 20px 20px 20px 0px;
}
</style>
