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
                <el-form-item label="产品使用状态">
                  <el-select v-model="searchData.prodStatus" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="0" label="未开始"></el-option>
                    <el-option :value="1" label="正常"></el-option>
                    <el-option :value="2" label="预警"></el-option>
                    <el-option :value="3" label="手动停用"></el-option>
                    <el-option :value="4" label="过期停用"></el-option>
                    <el-option :value="5" label="过期占用信用"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="首次开通时间">
                  <el-date-picker
                    v-model="firstTime"
                    @change="onDatePick"
                    type="daterange"
                    range-separator="至"
                    style="width: 80%"
                    value-format="YYYY-MM-DD HH:mm:ss"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="客户运营区域">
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
              <el-col :span="8">
                <el-form-item label="客户运营经理">
                  <el-select-v2 v-model="searchData.custManagerId" :options="cmsUserList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24" v-if="!mallid">
              <el-col :span="8">
                <el-form-item label="项目">
                  <el-select-v2 v-model="searchData.mallId" :options="mallList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="项目使用环境">
                  <el-select v-model="searchData.mallEntType" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="1" label="正式"></el-option>
                    <el-option :value="2" label="测试"></el-option>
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
        <div class="mg-operation-box">
          <el-button plain size="small" type="primary" v-if="checkPermission('CheckPmsChargeMaintEnable') && !mallid" @click="changeStatus(1)">启用</el-button>
          <el-button plain size="small" type="primary" v-if="checkPermission('CheckPmsChargeMaintEnable') && !mallid" @click="changeStatus(2)">禁用</el-button>
          <el-button plain size="small" type="primary" v-if="table.pageData.length && checkPermission('CheckPmsChargeMaintExport')" @click="listExport"
            >导出数据</el-button
          >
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
            <el-table-column prop="mallId" width="160" label="项目ID" v-if="!mallid" />
            <el-table-column prop="mallName" width="160" label="项目名称" v-if="!mallid" />
            <el-table-column width="120" label="项目使用环境" v-if="!mallid">
              <template v-slot="scope">
                <span v-if="scope.row.mallEntType == 1">正式</span>
                <span v-else-if="scope.row.mallEntType == 2">测试</span>
              </template>
            </el-table-column>
            <el-table-column width="120" label="产品使用状态">
              <template v-slot="scope">
                <span v-if="scope.row.prodStatus == 0">未开始</span>
                <span v-else-if="scope.row.prodStatus == 1">正常</span>
                <span v-else-if="scope.row.prodStatus == 2">预警</span>
                <span v-else-if="scope.row.prodStatus == 3">手动停用</span>
                <span v-else-if="scope.row.prodStatus == 4">过期停用</span>
                <span v-else-if="scope.row.prodStatus == 5">过期占用信用</span>
              </template>
            </el-table-column>
            <el-table-column prop="totalEffectCount" width="160" label="产品剩余有效抵扣点数" />
            <el-table-column prop="creditCountResidue" width="160" label="产品信用额度剩余抵扣点数" />
            <el-table-column prop="creditCount" width="300" label="当前分配信用额度点数" />
            <el-table-column prop="firstTime" width="160" label="首次开通时间" />
            <el-table-column prop="optArea" width="160" label="客户运营区域" />
            <el-table-column prop="custManager" width="160" label="客户运营经理" />
            <el-table-column label="操作" width="320" fixed="right" v-if="!mallid">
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
                    <el-button type="text" size="small"
                      >更多<el-icon class="el-icon--right">
                        <ArrowDown /> </el-icon
                    ></el-button>
                  </template>
                </el-popover>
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
    <el-dialog v-model="updateDialogVisible" :title="updateForm.type === 0 ? '设置预警额度' : '调整信用额度'" width="35%" @close="updateDialogCancel">
      <el-form :model="updateForm" ref="updateRuleRef" :rules="updateRules" class="order-form">
        <el-form-item label="设置预警额度" prop="alertCount" label-width="220px" v-if="updateForm.type === 0">
          <el-input-number v-model="updateForm.alertCount" placeholder="填写预警额度" :controls="false" :min="0" style="width: 100%" />
        </el-form-item>
        <el-form-item label="当前分配信用额度点数" label-width="220px" v-if="updateForm.type === 1">
          <el-text>{{ updateForm.creditCountBase }}</el-text>
        </el-form-item>
        <el-form-item label="调整信用额度" prop="creditCount" label-width="220px" v-if="updateForm.type === 1">
          <el-input-number v-model="updateForm.creditCount" placeholder="填写信用额度" :controls="false" :min="0" style="width: 100%" />
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="updateDialogCancel">取消</el-button>
          <el-button type="primary" @click="update(updateRuleRef)">确定</el-button>
        </span>
      </template>
    </el-dialog>
    <el-dialog title="操作记录" v-model="dialogHistoryVisible" width="45%" @close="dialogHistoryVisible = false">
      <el-table :data="historyTable.pageData">
        <el-table-column prop="opTime" label="操作时间" width="200" />
        <el-table-column prop="opName" label="操作人" width="200" />
        <el-table-column prop="opTypeName" label="操作类型" width="180" />
        <el-table-column prop="opRemark" label="操作内容" width="250" />
      </el-table>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogHistoryVisible = false">取消</el-button>
          <el-button type="primary" @click="dialogHistoryVisible = false">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { getMaintPagerList, maintUpdateAlert, maintUpdateCredit, maintDisable, maintEnable, getMaintPagerListMall } from '@/api/charge'
import { getProductBirList } from '@/api/order/product'
import { getHistoryList } from '@/api/order/index'
import { getMallList, getGroupList, getProjectList, getBasicData, getCmsUserList, getRegionListByLevel } from '@/api/service/index'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { ElMessage } from 'element-plus'
import { useRoute } from 'vue-router'
import checkPermission from '@/utils/permission'
const router = useRoute()
const mallid = router.query.mallID //项目层

const multipleSelection = reactive([])
const firstTime = ref('')
const productBirList = reactive([])
const mallList = reactive([])
const optAreaList = reactive([])
const signAreaList = reactive([])
const cmsUserList = reactive([])
const dialogHistoryVisible = ref(false)
const updateDialogVisible = ref(false)
const updateRuleRef = ref()

const searchData = reactive({
  custManagerId: '',
  firstTime1: '',
  firstTime2: '',
  mallEntType: '',
  mallId: '',
  optAreaId: '',
  prodId: '',
  prodStatus: '',
  signAreaId: '',
})

const table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
})
let historyTable = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
})
const updateForm = reactive({
  id: '',
  alertCount: 0,
  creditCount: 0,
  creditCountBase: 0,
  type: 0, //0设置预警额度 1调整信用额度
})

const updateRules = reactive({
  alertCount: [{ required: true, trigger: 'blur', message: '请填写预警额度' }],
  creditCount: [{ required: true, trigger: 'blur', message: '请填写信用额度' }],
})

const onDatePick = (data: string[]) => {
  searchData.firstTime1 = data ? data[0] : ''
  searchData.firstTime2 = data ? data[1] : ''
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
    custManagerId: '',
    firstTime1: '',
    firstTime2: '',
    mallEntType: '',
    mallId: '',
    optAreaId: '',
    prodId: '',
    prodStatus: '',
    signAreaId: '',
  })
  firstTime.value = ''
  searchFuc()
}

// 获取项目数据
const getMallData = async () => {
  const res: any = await getMallList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      mallList.push({
        value: item.id + '',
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
  const res: any = await getProductBirList({
    pricingModel: 2,
  })
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      productBirList.push({
        id: item.id + '',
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

const update = async (updateRuleRef: any) => {
  await updateRuleRef.validate(async (valid: boolean, fields: any) => {
    if (valid) {
      let data = {
        id: updateForm.id,
        alertCount: updateForm.type === 0 ? updateForm.alertCount : '',
        creditCount: updateForm.type === 1 ? updateForm.creditCount : '',
      }
      const res: any = updateForm.type === 0 ? await maintUpdateAlert(data) : await maintUpdateCredit(data)
      if (res.m === 1 && res.d.bizCode === 1) {
        updateDialogCancel()
        getList()
      } else {
        ElMessage.error(res.d.msg)
      }
    } else {
      console.log('error submit!', fields)
    }
  })
}

const updateDialogCancel = () => {
  updateDialogVisible.value = false
  updateForm.alertCount = 0
  updateForm.creditCount = 0
  updateForm.creditCountBase = 0
  updateForm.id = ''
  updateForm.type = 0
}

const handleSelectionChange = (val: () => IterableIterator<never>) => {
  multipleSelection.values = val
}

const changeStatus = async (status: number) => {
  if (multipleSelection.values.length === 0) {
    ElMessage.error('请选择至少一个产品')
    return
  }
  let idList: any[] = []
  multipleSelection.values.forEach((ele: { id: number }) => {
    idList.push(ele.id)
  })
  var req = {
    idList: idList,
  }
  var res: any = status === 1 ? await maintEnable(req) : await maintDisable(req)
  if (res.m === 1 && res.d.bizCode === 1) {
    ElMessage(status === 1 ? '启用成功' : '禁用成功')
    getList()
    return
  }
  ElMessage.error(status === 1 ? '启用失败' : '禁用失败')
}

// 导出
const listExport = async () => {
  searchData.mallId = mallid ? mallid : searchData.mallId
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/chargemaint/${mallid ? 'mall/' : ''}export${obj2Param(req)}`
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
//获取操作记录
const getHistoryListData = async (id: number) => {
  const res: any = await getHistoryList({
    refId: id,
    refType: 9,
  })
  if (res.d.bizCode === 1) {
    dialogHistoryVisible.value = true
    historyTable.pageData = res.d.data
  }
}

//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  searchData.mallId = mallid ? mallid : searchData.mallId
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }

  var res: any = mallid ? await getMaintPagerListMall(req) : await getMaintPagerList(req)
  table.listLoading = false
  if (res.m === 1 && res.d.bizCode === 1) {
    var orderList = res.d.data.data
    for (let index = 0; index < orderList.length; index++) {
      const element = orderList[index]
      element.operate = []
      if (checkPermission('CheckPmsChargeMaintAlert')) {
        element.operate.push({
          name: '设置预警额度',
        })
      }
      if (checkPermission('CheckPmsChargeMaintCredit')) {
        element.operate.push({
          name: '调整信用额度',
        })
      }
      if (checkPermission('CheckPmsChargeOrderGet')) {
        element.operate.push({
          name: '调整记录',
        })
      }
    }
    table.pageData = orderList
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}
const operate = (name: string, scope: { row: { id: any; creditCount: any } }) => {
  switch (name) {
    case '设置预警额度':
      updateForm.id = scope.row.id
      updateForm.type = 0
      updateDialogVisible.value = true
      break
    case '调整记录':
      getHistoryListData(scope.row.id)
      break
    case '调整信用额度':
      updateForm.id = scope.row.id
      updateForm.type = 1
      updateForm.creditCountBase = scope.row.creditCount
      updateDialogVisible.value = true
      break
  }
}
onMounted(() => {
  // 初始进入后加载数据
  getMallData()
  getMultipleData()
  getProductBirData()
  getCmsList()
})
onActivated(() => {
  searchData.mallId = router.query.mid ? router.query.mid : searchData.mallId
  searchData.prodId = router.query.prodId ? router.query.prodId : searchData.prodId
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
</style>
