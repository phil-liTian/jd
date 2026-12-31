<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-container-box" style="margin-top: 20px">
        <div style="margin-top: 20px">卡片推荐配置：</div>
        <div style="margin-top: 20px">
          <el-button type="primary" @click=";(dialogVisible = true), getPopList()">新增</el-button>
        </div>
        <el-table :data="tableData" style="width: 100%; margin-top: 20px" v-loading="loading">
          <el-table-column prop="MarketType" label="业务类型">
            <template #default="scope">
              <el-tag>{{ MarketType[scope.row.MarketType] }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="Name" label="业务名称" />
          <el-table-column prop="EffectTime" width="400" label="有效期" />
          <el-table-column prop="Status" label="状态">
            <template #default="scope">
              <el-tag v-if="scope.row.Status === MarketStatus['启用']" type="success">启用</el-tag>
              <el-tag v-else type="danger">禁用</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="content" label="操作" fixed="right">
            <template #default="scope">
              <el-popconfirm title="你确定要删除吗?" @confirm="handleDelete(scope.row)">
                <template #reference>
                  <el-button type="text">删除</el-button>
                </template>
              </el-popconfirm>
            </template>
          </el-table-column>
        </el-table>
        <div class="pagination-box">
          <pagination v-model:page="pageIndex" v-model:limit="pageSize" :total="total" @pagination="tablePageChange" />
        </div>
      </div>
    </div>
    <el-dialog v-model="dialogVisible" title="添加推荐" width="60%">
      <el-row>
        <el-col :span="12">
          <div class="mg-label">
            <div class="mg-label-title">名称</div>
            <el-input clearable v-model="name" placeholder="请输入名称" />
          </div>
        </el-col>
        <el-col :span="12">
          <div class="mg-label">
            <div class="mg-label-title">类型</div>
            <el-select v-model="type" clearable placeholder="请选择类型">
              <el-option :label="'活动'" :value="1"></el-option>
              <el-option :label="'优惠'" :value="2"></el-option>
              <el-option :label="'团购'" :value="3"></el-option>
              <el-option :label="'拼团'" :value="4"></el-option>
              <el-option :label="'秒杀'" :value="5"></el-option>
            </el-select>
          </div>
        </el-col>
      </el-row>
      <el-button type="primary" @click="getPopList">查询</el-button>
      <div style="margin-top: 20px">
        <el-table ref="popTableRef" @selection-change="handleSelectionChange" :data="popTableData" style="width: 100%; margin-top: 20px" v-loading="poploading">
          <el-table-column type="selection" width="55" />
          <el-table-column prop="MarketType" label="类型">
            <template #default="scope">
              <el-tag>{{ MarketType[scope.row.MarketType] }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="ID" label="ID" />
          <el-table-column prop="Name" label="名称" />
          <el-table-column prop="EffectTime" width="400" label="有效期" />
        </el-table>
        <div class="pagination-box">
          <pagination v-model:page="popPageIndex" v-model:limit="popPageSize" :total="popTotal" @pagination="popTablePageChange" />
        </div>
      </div>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="saveRecommend">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
let tableData = ref<any[]>([])
import { getRecommendList, deleteRecommendList, getPromotionList, saveRecommendList } from '@/api/assist'
let route = useRoute()
enum MarketType {
  '活动' = 1,
  '优惠' = 2,
  '团购' = 3,
  '拼团' = 4,
  '秒杀' = 5,
}
enum MarketStatus {
  '启用' = 1,
  '禁用' = 2,
}
let pageIndex = ref(1)
let pageSize = ref(10)
let loading = ref(false)
let total = ref(0)
let tablePageChange = (row: any) => {
  pageIndex.value = row.page
  pageSize.value = row.limit
  getList()
}
// 获取列表
let getList = async () => {
  loading.value = true
  let data = {
    mallId: Number(route.query.mallID),
    pageIndex: pageIndex.value,
    pageSize: pageSize.value,
    prePageIndex: pageIndex.value - 1,
  }
  try {
    let res = await getRecommendList<{ data: any[]; totalCount: number }>(data)
    console.log(res)
    tableData.value = res.data.data
    total.value = res.data.totalCount
  } catch (error) {
    console.log(error)
  } finally {
    loading.value = false
  }
}
// 删除
let handleDelete = async (row: any) => {
  console.log(row)
  try {
    let res = await deleteRecommendList({
      ids: [row.ID],
      mallId: Number(route.query.mallID),
    })
    if (res.bizCode === 1) {
      ElMessage.success('删除成功')
      getList()
    }
  } catch (error) {
    console.log(error)
  }
}
/**
 * 新增弹窗部分逻辑
 */
let dialogVisible = ref(false)
let name = ref('')
let type = ref(1)
let popTableData = ref<any[]>([])
let poploading = ref(false)
let popPageIndex = ref(1)
let popPageSize = ref(10)
let popTotal = ref(0)
let getPopList = async () => {
  poploading.value = true
  try {
    let res = await getPromotionList<{ data: any[]; totalCount: number }>({
      mallId: Number(route.query.mallID),
      pageIndex: popPageIndex.value,
      pageSize: popPageSize.value,
      prePageIndex: popPageIndex.value - 1,
      marketType: type.value ? type.value : null,
      name: name.value ? name.value : null,
    })
    popTableData.value = res.data.data
    popTotal.value = res.data.totalCount
  } catch (error) {
    console.log(error)
  } finally {
    poploading.value = false
  }
}
let popTablePageChange = (row: any) => {
  popPageIndex.value = row.page
  popPageSize.value = row.limit
  getPopList()
}
const popTableRef = ref<any>('')
let saveRecommend = async () => {
  let selectArray = popTableRef.value.getSelectionRows()
  let ids = selectArray.map((item: any) => {
    return item.ID
  })
  try {
    let res = await saveRecommendList({
      mallId: Number(route.query.mallID),
      name: name.value,
      type: type.value,
      ids: ids,
    })
    if (res.bizCode === 1) {
      ElMessage.success('保存成功')
      dialogVisible.value = false
      getList()
    }
  } catch (error) {
    console.log(error)
  }
}
let handleSelectionChange = (selection: any) => {
  console.log(selection)
}
onMounted(() => {
  getList()
})
</script>
<style scoped lang="scss">
.pagination-box {
  display: flex;
  justify-content: flex-end;
  margin-top: 20px;
}
.mg-tit-bar {
  display: flex;
  justify-content: space-between;
  height: 57px;
  line-height: 57px;
  padding: 0 20px;
  border-bottom: 1px solid #e4e7ed;
  background-color: #fff;

  h1 {
    margin: 0;
    font-size: 18px;
    color: #303133;
    line-height: 57px;
  }
}

.mg-container-box {
  margin: 20px 0 0 20px;
}
.mg-label {
  margin-bottom: 10px;
  display: flex;
  align-items: center;
  justify-content: space-between;
}
.mg-label-title {
  width: 60px;
  text-align: right;
  margin-right: 10px;
}
</style>
