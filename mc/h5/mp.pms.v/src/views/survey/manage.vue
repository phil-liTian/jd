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
                <el-form-item label="项目">
                  <el-select-v2 v-model="searchData.mallId" :options="data.mallList" clearable filterable placeholder="请选择" style="width: 100%" />
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="search" round @click="searchFuc">查询</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button plain size="small" type="primary" v-if="checkPermission('AccountUnbinding')" @click="unbindModel = true">解绑</el-button>
          <el-button plain size="small" type="primary" v-if="checkPermission('UnbindingListExport')" @click="listExport">导出</el-button>
          <el-button plain size="small" type="primary" v-if="checkPermission('RefreshEntMemberList')" @click="refreshMemberList">企业成员列表更新</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="id" width="250" label="ID" />
            <el-table-column prop="mallId" width="150" label="MallID" />
            <el-table-column prop="mallName" width="300" label="商场名称" />
            <el-table-column prop="userId" width="300" label="用户名" />
            <el-table-column prop="email" width="300" label="邮箱" />
            <el-table-column prop="timeAndUser" width="310" label="操作时间/操作人" />
          </el-table>
          <EmptyArea v-if="table.emptyShow" />
        </div>
        <div class="mg-pagination-box">
          <Pagination v-if="table.total > 0" :total="table.total" :autoScroll="false" :page.sync="table.pageIndex" :limit.sync="table.pageSize" @pagination="paginationFuncOrder" />
        </div>
      </div>
    </div>
    <el-dialog title="解绑" v-model="unbindModel" width="30%" @close="unbindCancel">
      <el-form :model="unbindData">
        <el-row :gutter="24">
          <el-col :span="26">
            <el-form-item label="项目">
              <el-select-v2 v-model="unbindData.mallId" :options="data.mallList" clearable filterable placeholder="请选择" />
            </el-form-item>
          </el-col>
          <el-col :span="8" class="unbind-ser">
            <el-form-item>
              <el-button size="small" icon="search" round @click="getUnbindingSelectInfo">查询</el-button>
            </el-form-item>
          </el-col>
        </el-row>
        <template v-if="unbindDataMallModel">
          <template v-if="unbindData.isNoUnbindAcc">
            <div class="unbind-txt cen">当前该商场无可解绑账号</div>
          </template>
          <template v-else>
            <div class="unbind-txt">商场：{{ unbindData.mallName }}/{{ unbindData.mallId }}</div>
            <div class="unbind-txt">用户名：{{ unbindData.userId }}</div>
            <div class="unbind-txt">
              提示：解绑执行后无法恢复绑定关系，被解绑账号历史创建的问卷 不再支持进入问卷网后台进行管理及统计数据查看，且历史问卷的
              奖励结果不再继续发放，请确保历史问卷信息已完成收集及保留。
            </div>
          </template>
        </template>
      </el-form>
      <template #footer v-if="unbindDataMallModel && checkPermission('AccountUnbinding')">
        <div class="unbind-txt tip">谨慎操作</div>
        <span class="dialog-footer">
          <el-button type="primary" @click="unbind">确认解绑</el-button>
          <el-button @click="unbindCancel">取消</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { onMounted, ref, reactive } from 'vue'
import { getMallList } from '@/api/service/index'
import { getUnbindingList, addUnbindingConfirm, getUnbindingSelect, refreshEntMemberList } from '@/api/survey'
import { ElMessage } from 'element-plus'
import { useRoute } from 'vue-router'

const router = useRoute()
let data = reactive({
  mallList: [],
})
let unbindModel = ref(false)
let unbindDataMallModel = ref(false)
const searchData = reactive({
  mallId: '',
})
const unbindData = reactive({
  mallId: '',
  mallName: '',
  userId: '',
  email: '',
  isNoUnbindAcc: false,
})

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
  getList()
}

const searchFuc = () => {
  table.pageIndex = 1
  getList()
}

// 获取商场数据
const getMallData = async () => {
  const res: any = await getMallList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    data.mallList = result.map((item: any) => {
      return {
        value: item.id,
        label: `[${item.id}]${item.name}`,
      }
    })
  }
}

// 导出
const listExport = () => {
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, prePageIndex: table.pageIndex },
  }
  location.href = `${process.env.VUE_APP_LOCAL}api/wenjuan/Operate/getUnbindingListExport${obj2Param(req)}`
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
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, prePageIndex: table.pageIndex },
  }
  var res: any = await getUnbindingList(req)
  table.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    var orderList = res.d.data.data
    orderList.forEach((ele) => {
      ele.timeAndUser = ele.updateTime + '/' + ele.updatorName
    })
    table.pageData = orderList
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}

//解绑查询
const getUnbindingSelectInfo = async () => {
  const res: any = await getUnbindingSelect({
    mallId: unbindData.mallId,
  })
  if (res.d.bizCode === 1) {
    unbindData.mallId = res.d.data.mallId
    unbindData.mallName = res.d.data.mallName
    unbindData.userId = res.d.data.userId
    unbindData.email = res.d.data.email
    unbindData.isNoUnbindAcc = !res.d.data.userId
    unbindDataMallModel.value = true
  } else {
    ElMessage.error(res.d.msg)
  }
}

//解绑
const unbind = async () => {
  const res: any = await addUnbindingConfirm({
    mallId: unbindData.mallId,
    userId: unbindData.userId,
    email: unbindData.email,
  })
  if (res.d.bizCode === 1) {
    unbindCancel()
    getList()
  } else {
    ElMessage.error(res.d.msg)
  }
}

//更新企业成员列表

const refreshMemberList = async () => {
  const res: any = await refreshEntMemberList({})
  res.d.bizCode === 1 ? ElMessage.success('更新成功！') : ElMessage.error(res.d.msg)
}

const unbindCancel = () => {
  unbindData.mallId = ''
  unbindData.mallName = ''
  unbindData.userId = ''
  unbindData.email = ''
  unbindData.isNoUnbindAcc = false
  unbindDataMallModel.value = false
}

onMounted(() => {
  // 初始进入后加载数据
  getMallData()
  getList()
})
</script>
<style lang="scss" scoped>
.unbind-ser {
  margin-top: 5px;
}
.unbind-txt {
  margin-top: 10px;
  font-size: 15px;
  &.cen {
    margin: 30px 0;
    margin-left: 50%;
    transform: translateX(-50%);
  }
  &.tip {
    color: red;
    margin: 0 82px 2px 0;
  }
}
.pm-con {
  padding: 0 20px;
}
</style>
