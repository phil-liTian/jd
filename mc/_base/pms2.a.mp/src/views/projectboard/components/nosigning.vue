<template>
  <div>
    <div class="tit-bar">
      <span class="txt"
        >尚未签约产品<span class="txt blue" v-if="table.total > 0">({{ table.total }})</span></span
      >
    </div>
    <div class="result-box">
      <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
        <el-table-column prop="id" width="400" label="产品ID" />
        <el-table-column prop="prodName" width="410" label="产品名称" />
        <el-table-column width="400" label="产品类型">
          <template v-slot="scope">
            <span v-if="scope.row.prodLabel == 1">项目层产品</span>
            <span v-else-if="scope.row.prodLabel == 2">集团层产品</span>
            <span v-else-if="scope.row.prodLabel == 3">BI项目组产品</span>
          </template>
        </el-table-column>
        <el-table-column width="400" label="定价模式">
          <template v-slot="scope">
            <span v-if="scope.row.pricingModel == 1">时长定价</span>
            <span v-else-if="scope.row.pricingModel == 2">用量定价</span>
            <span v-else-if="scope.row.pricingModel == 3">人天定价</span>
            <span v-else-if="scope.row.pricingModel == 4">按单定价</span>
          </template>
        </el-table-column>
      </el-table>
      <EmptyArea v-if="table.emptyShow" />
    </div>
    <div class="mg-pagination-box">
      <Pagination
        v-if="table.total > 0"
        :total="table.total"
        :autoScroll="false"
        :page.sync="table.pageIndex"
        :limit.sync="table.pageSize"
        @pagination="paginationFuncOrder"
      />
    </div>
  </div>
</template>
<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { getUnSignList } from '@/api/order/product'
import { useRoute } from 'vue-router'
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
const router = useRoute()
let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
})

const paginationFuncOrder = (e: { page: number; limit: number }) => {
  table.pageIndex = e.page
  table.pageSize = e.limit
  getList()
}
const getList = async () => {
  table.listLoading = true
  var req = { mallId: router.query.mallId, pageSize: table.pageSize, pageIndex: table.pageIndex }
  var res: any = await getUnSignList(req)
  table.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    table.pageData = res.d.data.data
    table.total = res.d.data.totalCount
    console.log(table.pageData)
  }
  table.emptyShow = !table.pageData.length
}

onMounted(() => {
  // 初始进入后加载数据
  getList()
})
</script>
<style scoped lang="scss">
.tit-bar {
  display: flex;
  padding: 47px 20px 20px 20px;
  background-color: #fff;
  align-items: center;
  .txt {
    margin: 0px;
    font-size: 18px;
    color: #303133;
    font-weight: 500;
    &.blue {
      color: #409eff;
    }
  }
}
.result-box {
  padding: 0 20px;
}
</style>
