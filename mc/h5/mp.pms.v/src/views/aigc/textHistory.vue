<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-search-box">
        <el-form ref="searchDataRef" :rules="settingFormRules" :model="searchData" label-width="130px" size="large"
          class="search-form">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="场景ID">
                <el-input v-model="searchData.scenarioIdNo" style="width: 80%" placeholder="请输入场景ID"
                  clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="手机号">
                <el-input v-model="searchData.mobile" style="width: 80%" placeholder="请输入手机号" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="商场" prop="mallId"
                :rules="searchData.mallId ? [{ required: true, message: '输入商场名查询请选择商场', trigger: 'blur' }] : [{ required: false }]">
                <el-select-v2 v-model="searchData.mallId" :options="dataList.mallList" clearable filterable
                  placeholder="请选择商场" style="width: 80%" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="用户ID">
                <el-input v-model="searchData.userId" style="width: 80%" placeholder="请输入用户ID" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="会话ID">
                <el-input v-model="searchData.sessionID" style="width: 80%" placeholder="请输入会话ID" clearable></el-input>
              </el-form-item>
            </el-col>

            <el-col :span="8">
              <el-form-item label="时间范围" prop="timeRange">
                <el-date-picker v-model="searchData.timeRange" type="datetimerange" start-placeholder="开始时间"
                  end-placeholder="结束时间" :default-time="defaultTimeRange" value-format="YYYY-MM-DD HH:mm:ss" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="编号">
                <el-input v-model="searchData.id" style="width: 80%" placeholder="请输入编号" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="接口调用耗时">
                <el-col :span="10" style="padding-left:0px;">
                  <el-input v-model.trim="searchData.elapsedStartTime" placeholder="毫秒" clearable></el-input>
                </el-col>
                <el-col class="line" :span="4" style="text-align: center">-</el-col>
                <el-col :span="10" style="padding-right: 0px">
                  <el-input v-model.trim="searchData.elapsedEndTime" placeholder="毫秒" clearable></el-input>
                </el-col>
              </el-form-item>
            </el-col>
          </el-row>

          <el-form-item>
            <el-button size="small" icon="search" round @click="searchFuc(searchDataRef)">查询</el-button>
            <el-button size="small" round @click="resetSearchData">重置</el-button>
          </el-form-item>
        </el-form>
      </div>


      <div class="mg-result-box">
        <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
          <el-table-column prop="id" label="编号" width="230" />
          <el-table-column prop="scenarioIdNo" label="场景ID" width="100" />
          <el-table-column prop="userId" label="用户ID" width="100" />
          <el-table-column prop="mallId" label="商场" width="210" />
          <el-table-column prop="sessionID" label="会话ID" width="160" />
          <el-table-column prop="userInput" label="用户提问内容" width="300" />
          <el-table-column width="130" label="是否使用索引">
            <template v-slot="scope">
              <el-text v-if="scope.row.useIndex == true" type="warning">使用</el-text>
              <el-text v-else-if="scope.row.useIndex == false" type="warning">不使用</el-text>
            </template>
          </el-table-column>
          <el-table-column prop="elapsedTime" label="接口调用总耗时(ms)" width="160" />
          <el-table-column prop="createTime" label="创建时间" width="180" />
          <el-table-column label="操作" width="100" fixed="right">
            <template v-slot="scope">
              <el-button type="text" size="small" @click="detailClick(scope)">查看详情</el-button>
            </template>
          </el-table-column>
        </el-table>
        <EmptyArea v-if="table.emptyShow" />
      </div>
      <div class="mg-pagination-box">
        <Pagination v-if="table.total > 0" :total="table.total" :autoScroll="false" :page.sync="table.pageIndex"
          :limit.sync="table.pageSize" @pagination="paginationFuncOrder" />
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import {
  getTextHistoryList
} from '@/api/aigc/index'
import { onMounted, ref, reactive } from 'vue'
import type { ElForm } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
import { getMallList } from '@/api/service/index'
type FormInstance = InstanceType<typeof ElForm>
type FormRules = InstanceType<typeof ElForm>
const searchDataRef = ref<FormInstance>()

const router = useRoute()
const use_Router = useRouter()
let drawer = ref(false)
let mallIdsAll: any = []

const settingFormRules = reactive<FormRules>({
  timeRange: [{ required: true, message: '请输入时间范围', trigger: 'blur' }],

})

const defaultTimeRange = ref([new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 2, 1, 23, 59, 59)])
var moment = require('moment');
// 默认时间范围5天
let strDate = new Date();
strDate.setDate(strDate.getDate() - 4)
strDate.setHours(0);
strDate.setMinutes(0);
strDate.setSeconds(0);
strDate = moment(strDate).format('YYYY-MM-DD HH:mm:ss')
let endDate = new Date();
endDate.setHours(23);
endDate.setMinutes(59);
endDate.setSeconds(59);
endDate = moment(endDate).format('YYYY-MM-DD HH:mm:ss')

const searchFuc = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('success!')
      search()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const searchData = reactive({
  scenarioIdNo: '',
  mobile: '',
  userId: '',
  sessionID: '',
  timeRange: [strDate, endDate],
  startTime: strDate,
  endTime: endDate,
  mallId: '',
  id: "",
  elapsedStartTime: "",
  elapsedEndTime: "",
})

const dataList = reactive({
  mallList: [],
})

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
})

const resetSearchData = () => {
  Object.assign(searchData, {
    scenarioIdNo: '',
    mobile: '',
    userId: '',
    sessionID: '',
    timeRange: [strDate, endDate],
    mallId: '',
  })
  // seniorClear()
  search()
}

const search = () => {

  table.pageIndex = 1
  table.listLoading = true
  drawer.value = false
  getList()
}


const paginationFuncOrder = (e: any) => {
  table.pageIndex = e.page
  table.pageSize = e.limit
  table.listLoading = true
  getList()
}

// 获取商场数据
const getMallData = async () => {
  const res: any = await getMallList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    mallIdsAll = result
    dataList.mallList = result.map((item: any) => {
      return {
        value: item.id,
        label: `[${item.id}]${item.name}`,
      }
    })
  }
}

//查询列表
const getList = async () => {
  //如果没有获取到商场数据，重新拉一下
  if (mallIdsAll.length == 0) {
    const res: any = await getMallList({})
    if (res.d.bizCode === 1) {
      const result = res.d.data || []
      mallIdsAll = result
    }
  }

  table.emptyShow = false
  table.listLoading = true
  searchData.startTime = searchData.timeRange[0]
  searchData.endTime = searchData.timeRange[1]
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  var res: any = await getTextHistoryList(req)
  table.listLoading = false

  if (res.m == 1 && res.d.bizCode == 1) {
    var textHistoryList = res.d.data.data
    textHistoryList.map(m => {
      const obj = mallIdsAll.find(f => f.id === m.mallId)
      m.mallId = obj ? [`[${obj.id}]${obj.name}`] : []
    })
    table.pageData = textHistoryList
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}


const detailClick = (scope: { row: { id: number; orderNo: any; orderType: any } }) => {
  // 跳转到新页面
  const url = use_Router.resolve({
    path: '/a/pms2/aigc/textHistoryDetail',
    query: {
      id: scope.row.id,
    }
  }).href
  window.open(url, '_blank')
}

onMounted(() => {
  // 初始进入后加载数据
  let urlStartTime = router.query.startTime || strDate
  let urlEndTime = router.query.endTime || endDate
  Object.assign(searchData, {
    scenarioIdNo: router.query.sidNo || '',
    mobile: router.query.mobile || '',
    userId: router.query.userId || '',
    sessionID: router.query.sessionID || '',
    timeRange: [urlStartTime, urlEndTime],
    mallId: '',
  })


  getMallData()
  getList()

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
