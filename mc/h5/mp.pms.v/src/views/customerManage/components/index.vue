<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pm-con">
        <div class="mg-search-box">
          <el-form ref="searchDataRef" :model="searchData" label-width="130px" size="large" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="客户">
                  <el-input v-model="searchData.name" placeholder="请输入客户名称或者ID" style="width: 80%" clearable maxlength="15"></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8" v-if="!isCustomer">
                <el-form-item label="使用环境">
                  <el-select v-model="searchData.customerEntType" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="1" label="正式"></el-option>
                    <el-option :value="2" label="测试"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8" v-if="!isCustomer">
                <el-form-item label="关联项目">
                  <el-select-v2 v-model="searchData.mallId" :options="mallList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24" v-if="!isCustomer">
              <el-col :span="8">
                <el-form-item label="创建人">
                  <el-select-v2 v-model="searchData.userId" :options="cmsUserList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="创建日期">
                  <el-date-picker
                    v-model="createTime"
                    @change="onDatePick"
                    type="daterange"
                    range-separator="至"
                    style="width: 80%"
                    value-format="YYYY-MM-DD"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <!-- <el-col :span="8">
                <el-form-item label="创建人所属区域">
                  <el-select v-model="searchData.areaId" style="width: 80%" clearable placeholder="请选择">
                    <el-option v-for="item in optAreaList" :key="item.OptAreaID" :value="item.OptAreaID" :label="item.Name"></el-option>
                  </el-select>
                </el-form-item>
              </el-col> -->
            </el-row>
            <el-form-item>
              <el-button size="small" icon="search" round @click="searchFuc">查询</el-button>
              <el-button size="small" round @click="resetSearchData">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box" v-if="!isCustomer">
          <el-button plain size="small" type="primary" v-if="checkPermission('CustomerEdit')" @click="add">新增</el-button>
          <el-button plain size="small" v-if="table.pageData.length && checkPermission('GetCustomerListExport')" type="primary" @click="listExport"
            >导出数据</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="id" width="150" label="客户ID" />
            <el-table-column prop="customerName" width="200" label="客户名称" />
            <el-table-column width="180" label="使用环境">
              <template v-slot="scope">
                <span v-if="scope.row.customerEntType == 1">正式</span>
                <span v-else-if="scope.row.customerEntType == 2">测试</span>
              </template>
            </el-table-column>
            <el-table-column prop="mallIds" min-width="300" label="关联项目" />
            <el-table-column prop="creator" min-width="200" label="创建人" v-if="!isCustomer" />
            <el-table-column prop="createTime" min-width="200" label="创建时间" v-if="!isCustomer" />
            <!-- <el-table-column prop="createArea" width="100" label="创建人所属区域" /> -->
            <el-table-column prop="customManagerName" min-width="250" label="客户运营经理" v-if="!isCustomer" />
            <!-- <el-table-column prop="customManagerArea" width="180" label="客户运营经理所属区域" /> -->
            <el-table-column label="操作" :width="isCustomer ? '80' : '240'" fixed="right">
              <template v-slot="scope">
                <el-button type="text" size="small" v-if="!isCustomer && checkPermission('CustomerEdit')" @click="cusRelation(1, scope)">关联项目</el-button>
                <el-button type="text" size="small" v-if="!isCustomer && checkPermission('CustomerEdit')" @click="cusRelation(2, scope)"
                  >关联客户账号</el-button
                >
                <el-button type="text" size="small" v-if="!isCustomer" @click="getHistoryListData(scope.row.id)">操作记录</el-button>
                <el-button type="text" size="small" v-if="isCustomer" @click="gotoCustomerRecharge(scope.row.id)">访问</el-button>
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
    <el-dialog title="操作记录" v-model="dialogHistoryVisible" width="45%" @close="dialogHistoryVisible = false">
      <el-table :data="historyTable.pageData">
        <el-table-column prop="opTime" label="操作时间" width="200" />
        <el-table-column prop="opName" label="操作人" width="200" />
        <el-table-column prop="opTypeName" label="操作类型" width="180" />
        <el-table-column prop="opRemark" label="操作内容" width="250" />
      </el-table>
      <template #footer>
        <span class="dialog-footer">
          <el-button type="primary" @click="dialogHistoryVisible = false">关闭</el-button>
        </span>
      </template>
    </el-dialog>
    <el-dialog
      :title="formData.releaseType == 1 ? '关联项目' : '关联账号'"
      v-model="dialogRelationVisible"
      v-if="dialogRelationVisible"
      width="30%"
      @close="dialogClose"
    >
      <el-form :model="formData" ref="relationRuleRef" :rules="rules" class="order-form" @click="dialogClick">
        <el-form-item :label="formData.releaseType == 1 ? '选择关联项目' : '选择关联账号'" :prop="formData.releaseType == 1 ? 'mallList' : 'releaseIdList'">
          <el-cascader-v2
            ref="cascaderRef"
            v-if="formData.releaseType == 1"
            :options="mallListOptions"
            v-model="formData.mallList"
            clearable
            filterable
            :props="elcProps"
            placeholder="选择项目"
            width="80"
          >
          </el-cascader-v2>
          <el-select-v2
            v-if="formData.releaseType == 2"
            v-model="formData.releaseIdList"
            :options="cmsRelationList"
            clearable
            filterable
            multiple
            :reserve-keyword="reserveKeyword"
            placeholder="请选择"
            style="width: 80%"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer" @click="dialogClick">
          <el-button @click="dialogClose">取消</el-button>
          <el-button type="primary" @click="relationSubmit(relationRuleRef)" :loading="loadingSubmit">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import elCascaderV2 from '@/components/cascaderV2/index.vue'
import { CustomerGetList, GetCustomerBirList, CustomerRelation, GetOpList } from '@/api/customer'
import { getBasicData, getMallList, getCmsUserList, getAllCmsUserList } from '@/api/service/index'
import { GetMallBriList } from '@/api/applys'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { ElMessage } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
const router = useRoute()
const use_Router = useRouter()
const isCustomer = router.query.isCustomer == 1
const cascaderRef = ref(null)
let createTime = ref('')
const mallList = reactive([])
const cmsUserList = reactive([])
let cmsRelationList = reactive([])
const optAreaList = reactive([])
let mallListOptions: any = ref([])
let dialogHistoryVisible = ref(false)
let dialogRelationVisible = ref(false)
let loadingSubmit = ref(false)
let reserveKeyword = ref(false)
const mallTypeOptions = {
  1: '正式',
  2: '测试',
}
const elcProps = {
  multiple: true,
}

const relationRuleRef = ref()

const searchData = reactive({
  name: '',
  customId: '',
  mallId: '',
  userId: '',
  createStartTime: '',
  createEndTime: '',
  customerEntType: '',
  areaId: '',
  useType: isCustomer ? 1 : '',
})

let table = reactive({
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
const formData: any = reactive({
  mallList: [],
  releaseIdList: [],
  mallItems: [],
  customerId: '',
  releaseType: '',
})
const rules = reactive({
  releaseIdList: [{ required: true, trigger: 'blur', message: '请选择关联账号' }],
  mallList: [{ required: true, trigger: 'blur', message: '请选择关联项目' }],
})
const paginationFuncOrder = (e: any) => {
  table.pageIndex = e.page
  table.pageSize = e.limit
  getList()
}

const searchFuc = () => {
  table.pageIndex = 1
  getList()
}
// 获取经理下拉列表
const getCmsList = async () => {
  const res: any = await getCmsUserList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      cmsUserList.push({
        value: item.id,
        label: `[${item.name}]${item.realName?.length <= 0 ? (item.nickName?.length <= 0 ? '' : item.nickName) : item.realName}`,
      })
    })
  }
}
const getCmsRelationList = async () => {
  const res: any = await getAllCmsUserList({ allUser: 1 })
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      cmsRelationList.push({
        value: item.id,
        label: `[${item.name}]${item.realName?.length <= 0 ? (item.nickName?.length <= 0 ? '' : item.nickName) : item.realName}`,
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
      optAreaList.push({
        OptAreaID: item.code,
        Name: item.name,
      })
    })
  }
}

const getMallBriList = async () => {
  let groupIdList: any = []
  const res: any = await GetMallBriList({ groupIdList })
  if (res.m === 1 && res.d) {
    const list = res.d?.data || []
    const groupIds = [...new Set(list.map((m) => m.groupID))]
    mallListOptions.value = groupIds.map((f: any) => {
      let obj: any = {}
      obj.value = f
      obj.groupID = f
      obj.children = list
        .filter((l) => l.groupID === f)
        .map((m) => {
          obj.groupName = m.groupName
          obj.label = `[${m.groupID}]${m.groupName}`
          m.value = m.id
          m.label = `[${m.id}]${m.name}-${mallTypeOptions[m.mallType]}`
          return m
        })
      return obj
    })
  }
}
//获取操作记录
const getHistoryListData = async (id: number) => {
  const res: any = await GetOpList({
    refId: id,
    refType: 5,
  })
  if (res.m === 1) {
    dialogHistoryVisible.value = true
    historyTable.pageData = res.d
  }
}

const resetSearchData = () => {
  Object.assign(searchData, {
    name: '',
    customId: '',
    userId: '',
    createStartTime: '',
    createEndTime: '',
    customerEntType: '',
    mallId: '',
    areaId: '',
  })
  createTime.value = ''
  searchFuc()
}

const dialogClick = () => {
  if (cascaderRef.value) {
    cascaderRef.value.outClickSelectHandle()
  }
}

const dialogClose = () => {
  dialogRelationVisible.value = false
  if (cascaderRef.value) {
    cascaderRef.value.outClickSelectHandle()
  }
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

const onDatePick = (data: string[]) => {
  searchData.createStartTime = data ? data[0] + ' 00:00:00' : ''
  searchData.createEndTime = data ? data[1] + ' 23:59:59' : ''
}

const cusRelation = (type: any, scope: any) => {
  if (type == 1) {
    formData.mallList = []
    scope.row.mallItems.forEach((ele) => {
      let item = [ele.groupId, ele.mallId]
      formData.mallList.push(item)
    })
  }
  if (type == 2) {
    formData.releaseIdList = scope.row.userIdList
  }
  console.log(formData.mallList)
  formData.releaseType = type
  formData.customerId = scope.row.id
  dialogRelationVisible.value = true
}

const relationSubmit = async (relationRuleRef: any) => {
  await relationRuleRef.validate(async (valid: boolean, fields: any) => {
    if (valid) {
      if (formData.releaseType == 1) {
        formData.mallItems = []
        formData.mallList.forEach((ele) => {
          formData.mallItems.push({
            groupId: Number(ele[0]),
            mallId: Number(ele[1]),
            mallName: '',
          })
        })
      }
      loadingSubmit.value = true
      const res: any = await CustomerRelation(formData)
      loadingSubmit.value = false
      if (res.d.bizCode === 1) {
        dialogRelationVisible.value = false
        getList()
      } else {
        ElMessage.error(res.d.msg)
      }
    } else {
      console.log('error submit!', fields)
    }
  })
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
const gotoCustomerRecharge = (id: any) => {
  window.open(`${process.env.VUE_APP_LOCAL}a/pms2/customer/custOrder/customer/manage?customerid=${id}`)
}
//新增
const add = () => {
  window.open(`${process.env.VUE_APP_LOCAL}a/pms2/customerManage/apply`)
}

// 导出
const listExport = () => {
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/customer/export${obj2Param(req)}`
}

//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  var res: any = await CustomerGetList(req)
  table.listLoading = false
  if (res.m == 1) {
    table.pageData = res.d.data
    table.total = res.d.totalCount
  }
  table.emptyShow = !table.pageData.length
}

onMounted(() => {
  // 初始进入后加载数据
  getMallData()
  getCmsList()
  getMultipleData()
  getMallBriList()
  getCmsRelationList()
})
onActivated(() => {
  // 调用时机为首次挂载
  // 以及每次从缓存中被重新插入时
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
.blue-text {
  color: #409eff;
}
</style>
