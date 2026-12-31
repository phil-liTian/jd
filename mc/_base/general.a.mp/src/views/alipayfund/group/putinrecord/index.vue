<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ route.meta.title }}</div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form v-model="searchForm" ref="searchFormRef" label-width="120px" >
            <el-row :gutter="24">
              <!-- <el-col :span="8">
                <el-form-item label="用户ID">
                  <el-input v-model="searchForm.userId" placeholder="请输入" clearable></el-input>
                </el-form-item>
              </el-col> -->
              <el-col :span="8">
                <el-form-item label="批次">
                  <el-input v-model="searchForm.batchNo" placeholder="请输入" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="模板ID">
                  <el-input type="number" v-model="searchForm.templateId" placeholder="请输入" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="searchForm.executeStatus" style="width: 100%" clearable placeholder="请选择">
                    <el-option :value="0" label="执行中"></el-option>
                    <el-option :value="1" label="成功"></el-option>
                    <el-option :value="2" label="失败"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button type="primary" plain :icon="Search" round @click="handleSearch" >查询</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="table.data" ref="multipleTable" stripe row-key="id">
            <el-table-column prop="batchNo" label="投放批次"> </el-table-column>
            <!-- <el-table-column prop="userId" label="用户ID"> </el-table-column> -->
            <el-table-column prop="templateId" label="模板ID" show-overflow-tooltip></el-table-column>
            <el-table-column prop="name" label="姓名" show-overflow-tooltip> </el-table-column>
            <el-table-column prop="mobile" label="手机号"> </el-table-column>
            <el-table-column prop="msg" label="说明"> </el-table-column>
            <el-table-column prop="executeStatus" label="状态" width="100">
              <template v-slot="scope">
                <el-button link :type="['warning', 'success', 'danger'][scope.row.executeStatus]">{{ ['执行中', '成功', '失败'][scope.row.executeStatus] }}</el-button>
              </template>
            </el-table-column>
            <!-- <el-table-column prop="operation" label="操作" width="200" fixed="right">
              <template v-slot="scope">
                <el-button v-if="scope.row.executeStatus == 2" :loading="isPuting" @click="rePutIn(scope.row.id, scope.row.cardTemplateId)">重试</el-button>
              </template>
            </el-table-column> -->
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination v-model:page="table.pageIndex" v-model:limit="table.pageSize" :total="table.totalCount" @pagination="paginationFunc" />
        </div>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { Search } from '@element-plus/icons-vue'
const route = useRoute()

// import { cardPutInRecard, cardRePutIn } from '@/api/prevaluecard'
const searchForm = ref({
  mallId: route.query.mallID || 0,
  groupId:route.query.mgroupID || '',
  batchNo: '',
  templateId: route.query.id || '',
  executeStatus: '',
  userId: '',
  pageIndex: 1,
  pageSize: 10,
})
const table = ref({ data: [], pageIndex: 1, pageSize: 10, totalCount: 0, listLoading: true, totalPage: 0 })
const isPuting = ref(false)

async function getList() {
  const res: any = await getPutInRecordsListAPI(searchForm.value)
  if (res?.bizCode === 1) {
    const { data, totalCount } = res.data
    table.value = res.data
  }
  table.value.listLoading = false
}
const handleSearch = () => {
  searchForm.value.pageIndex = 1
  table.value = {
    data: [],
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
    totalPage: 0,
    listLoading: true,
  }
  getList()
}
function rePutIn(id: string, tpid: string) {
  if (isPuting.value) {
    return
  }
  isPuting.value = true
  // let res = await xxx({})
  // if (res?.bizCode === 1) {
  //   ElMessage.success('重新投放成功')
  //   getList()
  // } else {
  //   ElMessage.error('保存失败：' + res.d.msg)
  // }
  // isPuting.value = false
}
function paginationFunc(e: any) {
  searchForm.value.pageIndex = e.page
  searchForm.value.pageSize = e.limit
  getList()
}
onMounted(() => {
  getList()
})

// beforeRouteLeave(to, from, next) {
//   if (to.name == 'cardtemp' || to.name == 'cardedit' || to.name == 'cardstyle') {
//     this.$store.dispatch('app/cacheComponent', [from.name])
//   } else {
//     this.$store.dispatch('app/cacheComponent', [])
//   }
//   next()
// },
</script>
<style lang="scss" scoped>
.upload-btn-container {
  display: flex;
}

.mg-l-20 {
  margin-right: 20px;
}
</style>
