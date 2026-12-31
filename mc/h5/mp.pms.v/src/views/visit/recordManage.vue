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
                <el-form-item label="任务">
                  <el-input v-model="searchData.jobName" style="width: 80%" placeholder="请输入任务ID或任务名称" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="拜访类型">
                  <el-select v-model="searchData.visitType" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="1" label="任务拜访"></el-option>
                    <el-option :value="2" label="自主拜访"></el-option>
                    <el-option :value="3" label="系统派发"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="拜访对象">
                  <el-select v-model="searchData.visitObj" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="1" label="项目拜访"></el-option>
                    <el-option :value="2" label="集团拜访"></el-option>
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
                <el-form-item label="实际拜访时间">
                  <el-date-picker
                    v-model="visitTime"
                    @change="onDatePick($event, 1)"
                    type="daterange"
                    range-separator="至"
                    style="width: 80%"
                    value-format="YYYY-MM-DD"
                    :default-time="defaultTime"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="任务结束时间">
                  <el-date-picker
                    v-model="endTime"
                    @change="onDatePick($event, 2)"
                    type="daterange"
                    range-separator="至"
                    style="width: 80%"
                    value-format="YYYY-MM-DD"
                    :default-time="defaultTime"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="记录提交时间">
                  <el-date-picker
                    v-model="commitTime"
                    @change="onDatePick($event, 3)"
                    type="daterange"
                    range-separator="至"
                    style="width: 80%"
                    value-format="YYYY-MM-DD"
                    :default-time="defaultTime"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="拜访人">
                  <el-select-v2 v-model="searchData.cmsUserId" :options="cmsUserList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="运营区域">
                  <el-select v-model="searchData.areaId" style="width: 80%" clearable placeholder="请选择">
                    <el-option v-for="item in areaList" :key="item.areaId" :value="item.areaId" :label="item.name"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="拜访状态">
                  <el-select v-model="searchData.visitStatus" style="width: 80%" clearable placeholder="请选择">
                    <el-option value="1" label="待提交"></el-option>
                    <el-option value="2" label="已提交"></el-option>
                    <el-option value="3" label="已过期"></el-option>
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
          <el-button plain size="small" type="primary" @click="addRecord()">新增自主拜访记录</el-button>
          <el-button plain size="small" type="primary" v-if="table.pageData.length && checkPermission('CheckVisitNoteExport')" @click="listExport"
            >导出订单</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="id" width="100" label="记录ID" />
            <el-table-column width="110" label="记录状态">
              <template v-slot="scope">
                <span v-if="scope.row.visitStatus == 1">待提交</span>
                <span v-else-if="scope.row.visitStatus == 2">已提交</span>
                <span v-else-if="scope.row.visitStatus == 3">已过期</span>
              </template>
            </el-table-column>
            <el-table-column width="110" label="拜访类型">
              <template v-slot="scope">
                <span v-if="scope.row.visitType == 1">任务派发</span>
                <span v-else-if="scope.row.visitType == 2">自主访问</span>
                <span v-else-if="scope.row.visitType == 3">系统派发</span>
              </template>
            </el-table-column>
            <el-table-column width="110" label="拜访状态">
              <template v-slot="scope">
                <span v-if="scope.row.visitStatus == 1">待提交</span>
                <span v-else-if="scope.row.visitStatus == 2">已提交</span>
                <span v-else-if="scope.row.visitStatus == 3">已过期</span>
              </template>
            </el-table-column>
            <el-table-column prop="visitTitle" width="180" label="本次拜访议题" />
            <el-table-column width="110" label="拜访对象">
              <template v-slot="scope">
                <span v-if="scope.row.visitObj == 1">项目拜访</span>
                <span v-else-if="scope.row.visitObj == 2">集团拜访</span>
              </template>
            </el-table-column>
            <el-table-column prop="mallName" width="160" label="拜访项目" />
            <el-table-column prop="groupName" width="160" label="拜访集团" />
            <el-table-column prop="area" width="160" label="运营区域" />
            <el-table-column prop="visitTime" width="160" label="实际拜访时间" />
            <el-table-column prop="startTime" width="160" label="执行开始时间" />
            <el-table-column prop="endTime" width="160" label="执行结束时间" />
            <el-table-column prop="questionCount" width="160" label="挖掘问题数量" />
            <el-table-column prop="questionToDemandCount" width="160" label="问题转需数量" />
            <el-table-column prop="jobId" width="160" label="任务ID" />
            <el-table-column prop="jobName" width="160" label="任务名称" />
            <el-table-column prop="cmsUserName" width="160" label="拜访人" />
            <el-table-column prop="commitTime" width="160" label="记录提交时间" />
            <el-table-column label="操作" width="180" fixed="right">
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
                      >更多<el-icon class="el-icon--right"><ArrowDown /></el-icon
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
    <el-dialog title="更换拜访人" v-model="visitUserModel" width="30%" @close="cancelVisitUserData">
      <el-form ref="visitUserDataRef" :model="visitUserData" :rules="visitUserDataRules" label-width="170px" hide-required-asterisk>
        <el-form-item label="选择拜访人">
          <el-select-v2
            v-model="visitUserData.cmsUserData"
            :options="cmsUserListWithName"
            @change="userChange"
            clearable
            filterable
            placeholder="请选择"
            style="width: 80%"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="cancelVisitUserData">取消</el-button>
          <el-button type="primary" @click="saveVisitUserData(visitUserDataRef)">确定</el-button>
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
import { getNotePagerList, noteChangeVisitUser, jobGetOwnJob } from '@/api/visit'
import { getMallList, getGroupList, getCmsUserList, getBasicData } from '@/api/service/index'
import { getHistoryList } from '@/api/order/index'
import { onMounted, ref, reactive, onActivated } from 'vue'
import checkPermission from '@/utils/permission'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRoute, useRouter } from 'vue-router'
import type { ElForm } from 'element-plus'
type FormInstance = InstanceType<typeof ElForm>
type FormRules = InstanceType<typeof ElForm>
const use_Router = useRouter()
const router = useRoute()
const defaultTime: [Date, Date] = [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 2, 1, 23, 59, 59)]

let visitTime = ref('')
let endTime = ref('')
let commitTime = ref('')
let mallList = reactive([])
let groupList = reactive([])
let cmsUserList = reactive([])
let cmsUserListWithName = reactive([])
let areaList = reactive([])
let visitUserModel = ref(false)
let dialogHistoryVisible = ref(false)

const visitUserData = reactive({
  cmsUserData: '',
  cmsUserId: '',
  cmsUserName: '',
  noteId: '',
  isLoading: false,
})

const visitUserDataRef = ref<FormInstance>()
const visitUserDataRules = reactive<FormRules>({
  cmsUserId: [{ required: true, message: '请选择拜访人', trigger: 'blur' }],
})

const cancelVisitUserData = () => {
  visitUserModel.value = false
  visitUserData.cmsUserId = ''
  visitUserData.cmsUserName = ''
  visitUserData.noteId = ''
  visitUserData.isLoading = false
}

const searchData = reactive({
  areaId: '',
  cmsUserId: '',
  commitTime1: '',
  commitTime2: '',
  endTime1: '',
  endTime2: '',
  groupId: '',
  jobName: '',
  mallId: '',
  visitObj: '',
  visitTime1: '',
  visitTime2: '',
  visitType: '',
  visitStatus: '',
})

let historyTable = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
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
      searchData.visitTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.visitTime2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 2:
      searchData.endTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.endTime2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 3:
      searchData.commitTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.commitTime2 = data ? data[1] + ' 23:59:59' : ''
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
    areaId: '',
    cmsUserId: '',
    commitTime1: '',
    commitTime2: '',
    endTime1: '',
    endTime2: '',
    groupId: '',
    jobName: '',
    mallId: '',
    visitObj: '',
    visitTime1: '',
    visitTime2: '',
    visitType: '',
    visitStatus: '',
  })
  commitTime.value = ''
  visitTime.value = ''
  endTime.value = ''
  searchFuc()
}

// 导出
const listExport = async () => {
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/visit/note/export${obj2Param(req)}`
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

const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  var res: any = await getNotePagerList(req)
  table.listLoading = false
  if (res.m === 1 && res.d.bizCode === 1) {
    var list = res.d.data.data
    list.forEach((ele) => {
      ele.operate = []
      if (ele.visitStatus === 1) {
        if (checkPermission('CheckSaveVisitNote') && ele.canCommit) {
          ele.operate.push({
            type: 1,
            name: '填写拜访记录',
          })
        }
        if (checkPermission('CheckChangeVisitUser')) {
          ele.operate.push({
            type: 2,
            name: '更换拜访人',
          })
        }
      }
      if (ele.visitStatus === 2 && checkPermission('CheckVisitNoteGet')) {
        ele.operate.push({
          type: 3,
          name: '查看拜访记录',
        })
      }
      if (checkPermission('CheckVisitUserOplog')) {
        ele.operate.push({
          type: 4,
          name: '操作记录',
        })
      }
    })

    table.pageData = list
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}
// 获取商场数据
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
      cmsUserListWithName.push({
        value: `${item.id}|${item.realName?.length <= 0 ? (item.nickName?.length <= 0 ? '' : item.nickName) : item.realName}`,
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
      areaList.push({
        areaId: item.code + '',
        name: item.name,
      })
    })
  }
}

const addRecord = async () => {
  const res: any = await jobGetOwnJob({})
  if (res.d.bizCode === 1) {
    use_Router.push({
      path: '/a/pms2/visit/recordCreate',
    })
  } else {
    ElMessage.error(res.d.msg)
  }
}

const userChange = (val) => {
  visitUserData.cmsUserId = val.split('|')[0]
  visitUserData.cmsUserName = val.split('|')[1]
}
let saveVisitUserData = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid: boolean, fields: any) => {
    if (valid) {
      changeVisitUser()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const changeVisitUser = async () => {
  if (visitUserData.isLoading) {
    return
  }
  visitUserData.isLoading = true
  const res: any = await noteChangeVisitUser({
    noteId: visitUserData.noteId,
    cmsUserId: visitUserData.cmsUserId,
    cmsUserName: visitUserData.cmsUserName,
  })
  if (res.d.bizCode === 1) {
    ElMessage('更换成功')
    getList()
  } else {
    ElMessage.error(res.d.msg)
  }
  visitUserData.isLoading = false
}

//获取操作记录
const getHistoryListData = async (id: number) => {
  const res: any = await getHistoryList({
    refId: id,
    refType: 6,
  })
  if (res.d.bizCode === 1) {
    dialogHistoryVisible.value = true
    historyTable.pageData = res.d.data
  }
}

const operate = (name: string, scope: { row: { id: number; visitType: number } }) => {
  switch (name) {
    case '填写拜访记录':
      use_Router.push({
        path: '/a/pms2/visit/recordCreate',
        query: {
          id: scope.row.id,
          visitType: scope.row.visitType,
        },
      })
      break
    case '更换拜访人':
      visitUserData.noteId = scope.row.id
      visitUserModel.value = true
      break
    case '查看拜访记录':
      use_Router.push({
        path: '/a/pms2/visit/recordInfo',
        query: {
          id: scope.row.id,
        },
      })
      break
    case '操作记录':
      getHistoryListData(scope.row.id)
      break
  }
}
onMounted(() => {
  // 初始进入后加载数据
  getMallData()
  getGroupData()
  getCmsList()
  getMultipleData()
})
onActivated(() => {
  searchData.jobName = router.query.id ? router.query.id : searchData.jobName
  searchData.areaId = router.query.areaId ? router.query.areaId : searchData.areaId
  searchData.mallId = router.query.mallId ? router.query.mallId : searchData.mallId
  searchData.visitStatus = router.query.status ? router.query.status : searchData.visitStatus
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
