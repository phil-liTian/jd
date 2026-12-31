<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-search-box">
        <el-form ref="searchDataRef" :model="searchData" label-width="130px" size="large" class="search-form">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="场景ID">
                <el-input v-model="searchData.idNo" style="width: 80%" placeholder="请输入场景ID" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="场景名">
                <el-input v-model="searchData.name" style="width: 80%" placeholder="请输入场景名" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="商场">
                <el-select-v2 v-model="searchData.mallId" :options="dataList.mallList" clearable filterable placeholder="请选择" style="width: 100%" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="状态">
                <el-select v-model="searchData.state" style="width: 80%" clearable placeholder="请选择">
                  <el-option :value="1" label="草稿"></el-option>
                  <el-option :value="2" label="已启用"></el-option>
                  <el-option :value="3" label="已禁用"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          

          <el-form-item>
            <el-button size="small" icon="search" round @click="searchFuc">查询</el-button>
            <el-button size="small" round @click="resetSearchData">重置</el-button>
          </el-form-item>
        </el-form>
      </div>

      <div class="mg-search-box">
        <el-form ref="searchDataRef" :model="searchData" label-width="130px" size="large" class="search-form">
          <el-form-item>
            <el-button size="small" round @click="addClick" v-if="checkPermission('scenarioEdit')">新增场景</el-button>
          </el-form-item>
        </el-form>
      </div>
      
      <div class="mg-result-box">
        <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">       
          <el-table-column prop="id" label="编号" width="100" />
          <el-table-column prop="idNo" label="场景ID" width="150" />
          <el-table-column prop="name" label="场景名" width="120" />
          <el-table-column width="120" label="商场">
            <template v-slot="scope">
              <el-text v-if="scope.row.mallSize == 0" type="warning">无</el-text>
              <el-text v-else-if="scope.row.mallSize > 0" type="warning">{{scope.row.mallSize}}个商场</el-text>
            </template>
          </el-table-column>
          <el-table-column width="200" label="是否使用索引">
            <template v-slot="scope">
              <el-text v-if="scope.row.useIndex == true" type="warning">使用</el-text>
              <el-text v-else-if="scope.row.useIndex == false" type="warning">不使用</el-text>
            </template>
          </el-table-column>
          <el-table-column width="120" label="状态">
            <template v-slot="scope">
              <el-text v-if="scope.row.state == 0" type="warning">none</el-text>
              <el-text v-else-if="scope.row.state == 1" type="warning">草稿</el-text>
              <el-text v-else-if="scope.row.state == 2" type="success">已启用</el-text>
              <el-text v-else-if="scope.row.state == 3" type="danger">已禁用</el-text>
            </template>
          </el-table-column>
          <el-table-column prop="updateTime" label="最后更新时间" width="400" />         
          <el-table-column label="操作" width="170" fixed="right">
            <template v-slot="scope">
              <el-button  type="text" size="small" @click="editClick(scope)">编辑</el-button>
              <el-button type="text" size="small" @click="doAllow(scope.row.state,scope)">
                <template #default v-if="scope.row.state === 1"> 启用 </template>
                <template #default v-else-if="scope.row.state == 3">启用</template>
                <template #default v-else>禁用 </template>
              </el-button>
              <el-button  type="text" size="small" @click="copyClick(scope)">复制</el-button>
              <el-button  type="text" size="small" :style="{ display: scope.row.state!=2?'':'none' }" @click="del(scope)">删除</el-button>
               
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
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import {
  getScenarioList,
  updateStatus,
  delScenario,
} from '@/api/aigc/index' 
import { onMounted, ref, reactive } from 'vue'
import type { ElForm } from 'element-plus'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
import { getMallList } from '@/api/service/index'
const use_Router = useRouter() 
let drawer = ref(false)
 

const searchData = reactive({
  idNo: '',
  name: '',
  state: '',
  mallId: '',
})

const dataList = reactive({
  mallList: [],
})

const resetSearchData = () => {
  Object.assign(searchData, {
    idNo: '',
    name: '',
    state: '',
    mallId: '',
  })
  // seniorClear()
  searchFuc()
}

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
})

 

const paginationFuncOrder = (e: any) => {
  table.pageIndex = e.page
  table.pageSize = e.limit
  table.listLoading = true
  getList()
}

const searchFuc = () => {
  
  table.pageIndex = 1
  table.listLoading = true
  drawer.value = false
  getList()
}

  
 

//查询列表
const getList = async () => {
   
  table.emptyShow = false
  table.listLoading = true
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  var res: any = await getScenarioList(req)
  table.listLoading = false
 
  if (res.m == 1 && res.d.bizCode == 1) {
    var scenarioList = res.d.data.data
    table.pageData = scenarioList
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}


const addClick = (scope: { row: { id: number; orderNo: any; orderType: any } }) => {
  use_Router.push({
    path: '/a/pms2/aigc/config',
    query: { 
      isCopy: true,
    },
  })
}
 
const editClick = (scope: { row: { id: number; orderNo: any; orderType: any } }) => {
  use_Router.push({
    path: '/a/pms2/aigc/config',
    query: {
      id: scope.row.id,
      isCopy: false,
    },
  })
}

const copyClick = (scope: { row: { id: number; orderNo: any; orderType: any } }) => {
  use_Router.push({
    path: '/a/pms2/aigc/config',
    query: {
      id: scope.row.id,
      isCopy: true,
    },
  })
}

const del = (scope: { row: { id: number} }) => {
  ElMessageBox.confirm(
    '此操作将永久删除该数据, 是否继续?',
    '提示',
    {
      confirmButtonText: '确认',
      cancelButtonText: '取消',
      type: 'warning',
    }
  )
    .then(() => {
      delClick(scope)
    })
    .catch(() => {})
}


const delClick = async (scope: { row: { id: number } }) => {
  const res: any = await delScenario({ id: scope.row.id })
  if (res.d.bizCode === 1) {
    ElMessage({
      message: '删除成功',
      type: 'success',
    }) 
    getList()
  } else {
    ElMessage.error(res.d.msg)
  }
}

const doAllow = (state: number, scope: { row: { id: number; state: any; orderType: any } }) => {
  debugger
  console.log(scope.row.state)  
  if (state == 1) {
    state = 2
  } else if(state == 2){
    state = 3
  }else{
    state = 2
  }

  // 发送请求更改数据
  updateStatus({ state, scenarioId: scope.row.id })
  // 重新渲染数据
  getList()
}



// 获取商场数据
const getMallData = async () => {
  const res: any = await getMallList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    dataList.mallList = result.map((item: any) => {
      return {
        value: item.id,
        label: `[${item.id}]${item.name}`,
      }
    })
  }
}

 

 
onMounted(() => {
  // 初始进入后加载数据
  getList()
  getMallData()
})
 
</script>
<style lang="scss" scoped>
.drawer-tit {
  font-size: 16px;
  color: #303133;
  font-weight: 400;
  padding: 4px 20px;
}
.drawer-form {
  margin-top: 20px;
}
.drawer-bottom {
  width: 100%;
  border-top: 1px solid #e9ecef;
  padding: 20px 50px 10px 0;
  position: absolute;
  bottom: 0;
  display: flex;
  justify-content: space-between;
  .txt {
    font-size: 14px;
    color: #909399;
    font-weight: 400;
  }
}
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
.uploadtips {
  font-size: 13px;
  color: #909399;
}
.box-number {
  color: #f56c6c;
  margin-left: 5px;
}
</style>


