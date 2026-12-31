<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pm-con">
        <div class="mg-search-box">
          <el-form ref="searchDataRef" :model="searchData" label-width="150px" size="large" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="产品">
                  <el-select v-model="searchData.prodId" style="width: 80%" clearable filterable placeholder="请选择">
                    <el-option v-for="item in productBirList" :key="item.id" :value="item.id" :label="item.prodName"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="产品类型">
                  <el-select v-model="searchData.prodLable" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="1" label="项目层产品"></el-option>
                    <el-option :value="2" label="集团层产品"></el-option>
                    <el-option :value="3" label="BI项目组产品"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="定价模式">
                  <el-select v-model="searchData.prodPricingModel" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="1" label="时长定价"></el-option>
                    <el-option :value="2" label="用量定价"></el-option>
                    <el-option :value="3" label="人天定价"></el-option>
                    <el-option :value="4" label="按单定价"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="项目">
                  <el-select-v2 v-model="searchData.mallId" :options="mallList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="集团">
                  <el-select-v2 v-model="searchData.groupId" :options="groupList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="BI项目组">
                  <el-select-v2 v-model="searchData.projectId" :options="projectList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="使用到期时间" class="timepicker">
                  <el-date-picker
                    v-model="useEndTime"
                    @change="onDatePick($event, 1)"
                    type="daterange"
                    range-separator="至"
                    style="width: 80%"
                    value-format="YYYY-MM-DD"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="续保最晚应签约时间" class="timepicker">
                  <el-date-picker
                    v-model="nextMaintTime"
                    @change="onDatePick($event, 2)"
                    type="daterange"
                    range-separator="至"
                    style="width: 80%"
                    value-format="YYYY-MM-DD"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="产品使用状态">
                  <el-select v-model="searchData.maintStatus" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="0" label="未开始"></el-option>
                    <el-option :value="1" label="正常"></el-option>
                    <el-option :value="2" label="即将过期"></el-option>
                    <el-option :value="3" label="已延期"></el-option>
                    <el-option :value="4" label="已过期"></el-option>
                    <el-option :value="5" label="已停用"></el-option>
                    <el-option :value="99" label="待上线维保确认"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="当前使用订单类型">
                  <el-select v-model="searchData.orderType" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="1" label="首签"></el-option>
                    <el-option :value="2" label="维保"></el-option>
                    <el-option :value="3" label="延期"></el-option>
                    <el-option :value="4" label="试用"></el-option>
                    <el-option :value="5" label="赠送"></el-option>
                    <el-option :value="10" label="在线订单"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="运营区域">
                  <el-select v-model="searchData.optAreaId" style="width: 80%" clearable placeholder="请选择">
                    <el-option v-for="item in optAreaList" :key="item.OptAreaID" :value="item.OptAreaID" :label="item.Name"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="客户主责区域">
                  <el-select v-model="searchData.signAreaId" style="width: 80%" clearable placeholder="请选择">
                    <el-option v-for="item in signAreaList" :key="item.SignAreaID" :value="item.SignAreaID" :label="item.Name"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="项目使用环境">
                  <el-select v-model="searchData.mallEntType" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="1" label="正式"></el-option>
                    <el-option :value="2" label="测试"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="当前订单开始时间" class="timepicker">
                  <el-date-picker
                    v-model="startTime"
                    @change="onDatePick($event, 3)"
                    type="daterange"
                    range-separator="至"
                    style="width: 80%"
                    value-format="YYYY-MM-DD"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="当前订单结束时间" class="timepicker">
                  <el-date-picker
                    v-model="endTime"
                    @change="onDatePick($event, 4)"
                    type="daterange"
                    range-separator="至"
                    style="width: 80%"
                    value-format="YYYY-MM-DD"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="项目经理">
                  <el-select-v2 v-model="searchData.projectManagerId" :options="cmsUserList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="运营经理">
                  <el-select-v2 v-model="searchData.custManagerId" :options="cmsUserList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="首签项目经理">
                  <el-select-v2
                    v-model="searchData.firstProjectManagerId"
                    :options="cmsUserList"
                    clearable
                    filterable
                    placeholder="请选择"
                    style="width: 80%"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="项目所属城市">
                  <el-select-v2 v-model="searchData.mallCityId" :options="cityList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button size="small" icon="search" round @click="searchFuc">查询</el-button>
              <el-button size="small" round @click="resetSearchData">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button plain size="small" type="primary" v-if="checkPermission('EnablePmsMaint')" @click="changeStatus(1)">启用</el-button>
          <el-button plain size="small" type="primary" v-if="checkPermission('EnablePmsMaint')" @click="changeStatus(2)">禁用</el-button>
          <el-button plain size="small" type="primary" v-if="table.pageData.length && checkPermission('PmsMaintExport')" @click="listExport"
            >导出订单</el-button
          >
          <el-button plain size="small" type="primary" v-if="checkPermission('ForceEnableMaint')" @click="forceEnable">紧急复苏</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData" @selection-change="handleSelectionChange">
            <el-table-column type="selection" width="55"> </el-table-column>
            <el-table-column prop="prodId" width="100" label="产品ID" />
            <el-table-column prop="prodName" width="180" label="产品名称" />
            <el-table-column width="110" label="产品类型">
              <template v-slot="scope">
                <span v-if="scope.row.prodLable == 1">项目层产品</span>
                <span v-else-if="scope.row.prodLable == 2">集团层产品</span>
                <span v-else-if="scope.row.prodLable == 3">BI项目组产品</span>
              </template>
            </el-table-column>
            <el-table-column width="100" label="定价模式">
              <template v-slot="scope">
                <span v-if="scope.row.prodPricingModel == 1">时长定价</span>
                <span v-else-if="scope.row.prodPricingModel == 2">用量定价</span>
                <span v-else-if="scope.row.prodPricingModel == 3">人天定价</span>
                <span v-else-if="scope.row.prodPricingModel == 4">按单定价</span>
              </template>
            </el-table-column>
            <el-table-column prop="malls" width="160" label="项目ID" />
            <el-table-column width="120" label="项目使用环境">
              <template v-slot="scope">
                <span v-if="scope.row.mallEntType == 1">正式</span>
                <span v-else-if="scope.row.mallEntType == 2">测试</span>
              </template>
            </el-table-column>
            <el-table-column prop="groups" width="160" label="集团ID" />
            <el-table-column prop="projects" width="160" label="BI组项目组ID" />
            <el-table-column prop="startEndTime" width="300" label="当前订单时段" />
            <!-- <el-table-column prop="maintStartEndTime" width="300" label="维保明细时段" /> -->
            <el-table-column width="300" label="维保明细时段">
              <template v-slot="scope">
                <el-tooltip placement="top">
                  <template #content
                    ><span style="white-space: pre-wrap">{{ scope.row.maintStartEndTimes }}</span></template
                  >
                  <span class="table-colum-longtxt">{{ scope.row.maintStartEndTime }}</span>
                </el-tooltip>
              </template>
            </el-table-column>
            <el-table-column prop="useExpireTime" width="160" label="使用到期时间" />
            <el-table-column width="160" label="产品使用状态">
              <template v-slot="scope">
                <span v-if="scope.row.maintStatus == 0">未开始</span>
                <span v-else-if="scope.row.maintStatus == 1">正常</span>
                <span v-else-if="scope.row.maintStatus == 2">即将过期</span>
                <span v-else-if="scope.row.maintStatus == 3">已延期</span>
                <span v-else-if="scope.row.maintStatus == 4">已过期</span>
                <span v-else-if="scope.row.maintStatus == 5">已停用</span>
                <span v-else-if="scope.row.maintStatus == 99">待上线维保确认</span>
              </template>
            </el-table-column>
            <el-table-column width="160" label="当前使用订单类型">
              <template v-slot="scope">
                <span v-if="scope.row.orderType == 1">首签</span>
                <span v-else-if="scope.row.orderType == 2">续保</span>
                <span v-else-if="scope.row.orderType == 3">延期</span>
                <span v-else-if="scope.row.orderType == 4">试用</span>
                <span v-else-if="scope.row.orderType == 5">赠送</span>
                <span v-else-if="scope.row.orderType == 10">在线订单</span>
              </template>
            </el-table-column>
            <el-table-column prop="nextMaintTime" width="160" label="续保最晚应签约时间" />
            <el-table-column prop="firstTime" width="160" label="上线时间" />
            <el-table-column prop="signArea" width="160" label="客户主责区域" />
            <el-table-column prop="optArea" width="160" label="运营区域" />
            <el-table-column prop="mallCity" width="160" label="项目所属城市" />
            <el-table-column prop="firstManager" width="160" label="首签项目经理" />
            <el-table-column prop="projectManagerStr" width="160" label="项目经理" />
            <el-table-column prop="custManagerStr" width="160" label="运营经理" />
            <el-table-column prop="alertDays" width="160" label="维保到期预警（天）" />
            <el-table-column prop="remake" width="160" label="备注" />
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
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { getMaintPageList, changeMaintStatus, getProductBirList, getExportMaintListCountV2, ForceEnable } from '@/api/order/product'
import { getMallList, getGroupList, getProjectList, getBasicData, getCmsUserList, getRegionListByLevel } from '@/api/service/index'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { ElMessage } from 'element-plus'
import { useRoute } from 'vue-router'
const router = useRoute()

let multipleSelection = ref([])
let useEndTime = ref('')
let nextMaintTime = ref('')
let startTime = ref('')
let endTime = ref('')
let productBirList = reactive([])
let mallList = reactive([])
let groupList = reactive([])
let projectList = reactive([])
let optAreaList = reactive([])
let signAreaList = reactive([])
let cmsUserList = reactive([])
let cityList = reactive([])

const searchData = reactive({
  prodId: '',
  prodLable: '',
  prodPricingModel: '',
  useEndTime1: '',
  useEndTime2: '',
  nextMaintTime1: '',
  nextMaintTime2: '',
  maintStatus: '',
  mallId: '',
  groupId: '',
  projectId: '',
  orderType: '',
  optAreaId: '',
  signAreaId: '',
  mallEntType: '',
  startTime1: '',
  startTime2: '',
  endTime1: '',
  endTime2: '',
  projectManagerId: '',
  custManagerId: '',
  firstProjectManagerId: '',
  mallCityId: '',
})

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
})

const onDatePick = (data: string[], type: number) => {
  switch (type) {
    case 1:
      searchData.useEndTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.useEndTime2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 2:
      searchData.nextMaintTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.nextMaintTime2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 3:
      searchData.startTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.startTime2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 4:
      searchData.endTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.endTime2 = data ? data[1] + ' 23:59:59' : ''
      break
  }
}

const paginationFuncOrder = (e: { page: number; limit: number }) => {
  table.pageIndex = e.page
  table.pageSize = e.limit
  getList()
}

const searchFuc = () => {
  table.pageIndex = 1
  getList()
}

const resetSearchData = () => {
  Object.assign(searchData, {
    prodId: '',
    prodLable: '',
    prodPricingModel: '',
    useEndTime1: '',
    useEndTime2: '',
    nextMaintTime1: '',
    nextMaintTime2: '',
    prodStatus: '',
    mallId: '',
    groupId: '',
    projectId: '',
    orderType: '',
    optAreaId: '',
    signAreaId: '',
    mallEntType: '',
    startTime1: '',
    startTime2: '',
    endTime1: '',
    endTime2: '',
    projectManagerId: '',
    custManagerId: '',
    firstProjectManagerId: '',
    mallCityId: '',
  })
  useEndTime.value = ''
  nextMaintTime.value = ''
  startTime.value = ''
  endTime.value = ''
  searchFuc()
}

// 获取商场数据
const getMallData = async () => {
  const res: any = await getMallList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      mallList.push({
        value: item.id,
        label: `[${item.id}]${item.name}`,
      })
    })
  }
}

// 获取商场数据
const getGroupData = async () => {
  const res: any = await getGroupList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      groupList.push({
        value: item.id,
        label: `[${item.id}]${item.name}`,
      })
    })
  }
}

// 获取BI数据
const getProjectData = async () => {
  const res: any = await getProjectList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      projectList.push({
        value: item.id,
        label: `[${item.id}]${item.name}`,
      })
    })
  }
}

// 获取区域数据
const getMultipleData = async () => {
  const res: any = await getBasicData({ code: '1' })
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      signAreaList.push({
        SignAreaID: item.code,
        Name: item.name,
      })
      optAreaList.push({
        OptAreaID: item.code,
        Name: item.name,
      })
    })
  }
}

// 获取产品下拉列表
const getProductBirData = async () => {
  const res: any = await getProductBirList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      productBirList.push({
        id: item.id,
        prodCode: item.prodCode,
        prodName: item.prodName,
      })
    })
  }
}

// 获取经理下拉列表
const getCmsList = async () => {
  const res: any = await getCmsUserList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      cmsUserList.push({
        value: item.id + '',
        label: `[${item.name}]${item.realName?.length <= 0 ? (item.nickName?.length <= 0 ? '' : item.nickName) : item.realName}`,
      })
    })
  }
}

// 获取城市列表
const getCityList = async () => {
  const res: any = await getRegionListByLevel({ level: 2 })
  if (res.d && res.d.d.bizCode === 1) {
    const result = res.d.d.data || []
    result.forEach((item) => {
      cityList.push({
        value: item.id + '',
        label: item.name,
      })
    })
  }
}

const handleSelectionChange = (val: { id: number }[]) => {
  multipleSelection.value = val
}

const changeStatus = async (status: number) => {
  if (multipleSelection.value.length === 0) {
    ElMessage.error('请选择至少一个产品')
    return
  }
  let idList: any[] = []
  multipleSelection.value.forEach((ele: { id: number }) => {
    idList.push(ele.id)
  })
  var req = {
    idList: idList,
    status: status,
  }
  var res: any = await changeMaintStatus(req)
  if (res.m === 1 && res.d.bizCode === 1) {
    ElMessage(status === 1 ? '启用成功' : '禁用成功')
    getList()
    return
  }
  ElMessage.error(status === 1 ? '启用失败' : '禁用失败')
}

// 导出
const listExport = async () => {
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  var res: any = await getExportMaintListCountV2(req)
  if (res.d.bizCode === 1 && res.d.data > 0) {
    location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/maint/exportMaintListV2${obj2Param(req)}`
  }
  if (res.d.bizCode != 1) {
    ElMessage.error(res.d.msg)
  }
}

// 把参数拼接成url
const obj2Param = (obj) => {
  var url = ''
  for (var key in obj) {
    if (obj[key] != null) {
      url += '&' + key + '=' + obj[key]
    }
  }
  if (url != '') {
    url.slice(0, 1)
    url = '?' + url
  }
  return url
}

//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  var res: any = await getMaintPageList(req)
  table.listLoading = false
  if (res.m === 1 && res.d.bizCode === 1) {
    var orderList = res.d.data.data
    for (let index = 0; index < orderList.length; index++) {
      const element = orderList[index]
      element.maintStartEndTime =
        element.maintenanceStartTime && element.maintenanceEndTime ? `${element.maintenanceStartTime} ~ ${element.maintenanceEndTime}` : ''
      element.startEndTime = element.startTime && element.endTime ? `${element.startTime} ~ ${element.endTime}` : ''
      element.malls = element.mallId && element.mallName ? `[${element.mallId}]${element.mallName}` : ''
      element.groups = element.groupId && element.groupName ? `[${element.groupId}]${element.groupName}` : ''
      element.projects = element.projectId && element.projectName ? `[${element.projectId}]${element.projectName}` : ''
      element.firstManager = element.firstProjectManagerId ? `[${element.firstProjectManager}]${element.firstProjectManagerName}` : ''
      element.projectManagerStr = element.projectManagerId ? `[${element.projectManager}]${element.projectManagerName}` : ''
      element.custManagerStr = element.custManagerId ? `[${element.custManager}]${element.custManagerName}` : ''

      if (element.planOrderList) {
        element.maintStartEndTimes = ''
        let leng = element.planOrderList.length
        element.planOrderList.forEach((ele, index) => {
          element.maintStartEndTimes += index < leng - 1 ? `${ele.startTime} ~ ${ele.endTime}\n` : `${ele.startTime} ~ ${ele.endTime}`
        })
      }
    }
    table.pageData = orderList
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}
onMounted(() => {
  // 初始进入后加载数据
  getMallData()
  getGroupData()
  getProjectData()
  getMultipleData()
  getProductBirData()
  getCmsList()
  getCityList()
})
onActivated(() => {
  searchData.custManagerId = router.query.customId ? router.query.customId : searchData.custManagerId
  getList()
})

const forceEnable = async () => {
  if (multipleSelection.value.length === 0) {
    ElMessage.error('请选择至少一个产品')
    return
  }
  const res: any = await ForceEnable({ idList: multipleSelection.value.map((m) => m.id) })
  if (res.m === 1 && res.d.bizCode === 1) {
    ElMessage.success('紧急复苏成功！')
    getList()
  } else {
    ElMessage.error(res.d.msg)
  }
}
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
:deep(.timepicker .el-form-item__content){
  display:inline!important;
}
</style>
