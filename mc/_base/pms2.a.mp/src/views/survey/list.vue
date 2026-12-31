<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
        <div class="wj-btns">
          <el-button plain :icon="Plus" v-if="userInfo.isNeedAdd && checkPermission('SurveyAccount')" @click="userAdd" class="mar">创建账号</el-button>
          <el-button plain :icon="Plus" v-if="checkPermission('SurveyAwardEdit') && userInfo.userName" @click="wenJuanAdd" class="mar">新增</el-button>
          <el-button plain :icon="Refresh" v-if="userInfo.isShowRefreshButton && checkPermission('SurveyList')" @click="listRefresh" class="mar"
            >刷新</el-button
          >
        </div>
      </div>
      <div class="wj-info" v-if="userInfo.userName && checkPermission('SurveyAccount')">
        问卷网绑定账号：{{ userInfo.userName }}{{ userInfo.isMember ? '（企业成员生效中）' : '' }}
      </div>
      <div class="mg-con-box pm-con">
        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="id" width="100" label="ID" />
            <el-table-column prop="title" width="260" label="标题" />
            <el-table-column prop="userName" width="200" label="问卷网账号" />
            <el-table-column prop="createTime" width="260" label="创建时间" />
            <el-table-column prop="respondentCount" width="120" label="填写数" />
            <el-table-column prop="statusRemark" width="150" label="状态" />
            <el-table-column width="150" label="问卷所属">
              <template v-slot="scope">
                <el-text v-if="scope.row.enterpriseSpace === 0">个人</el-text>
                <el-text v-else-if="scope.row.enterpriseSpace === 1">企业</el-text>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="370" fixed="right">
              <template v-slot="scope">
                <el-button
                  type="text"
                  size="small"
                  :icon="Edit"
                  v-if="scope.row.isShowCopyButton && checkPermission('SurveyList')"
                  @click="copy(scope.row.copyUrl, scope.row.isCopyTips, scope.row.copyTipsMsg)"
                  >复制地址</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  :icon="Edit"
                  v-if="scope.row.isShowEditButton && checkPermission('SurveyAwardEdit')"
                  @click="gotoWenJuanPage(scope.row.editUrl)"
                  >编辑</el-button
                >
                <el-button type="text" size="small" :icon="Edit" v-if="checkPermission('RewardSetting')" @click="gotoReward(scope.row.id)">奖励</el-button>
                <el-button
                  type="text"
                  size="small"
                  :icon="Edit"
                  v-if="scope.row.isShowStatButton && checkPermission('SurveyAwardEdit')"
                  @click="gotoWenJuanPage(scope.row.statUrl)"
                  >统计</el-button
                >
                <el-button type="text" size="small" :icon="Edit" v-if="checkPermission('SurveyList')" @click="gotoRewardList(scope.row.id)">领奖列表</el-button>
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
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { onMounted, ref, reactive } from 'vue'
import { getSurveyList, refreshOrderList, registerAccount, getUserInfo } from '@/api/survey'
import { Plus, Refresh, Edit } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRoute, useRouter } from 'vue-router'
import store from '@/store'
import useClipboard from 'vue-clipboard3'
import { Action } from 'element-plus/lib/components/message-box/src/message-box.type'
const { toClipboard } = useClipboard()
const use_Router = useRouter()
const router = useRoute()
const supportPage = ref(`${process.env.VUE_APP_LOCAL}a/mdocs/Support/Detail?docType=3&docID=1441`)

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
})

let userInfo = reactive({
  isMember: false,
  isNeedAdd: false,
  isShowRefreshButton: false,
  userName: '',
  wenJuanUrl: '',
})

const paginationFuncOrder = (e: any) => {
  table.pageIndex = e.page
  table.pageSize = e.limit
  getList()
}

const gotoWenJuanPage = (url: string) => {
  window.open(url, '_blank')
}

const gotoReward = (id: string) => {
  use_Router.push({
    path: '/a/pms2/survey/awards',
    query: {
      id: id,
      mallid: store.getters.mallId,
    },
  })
}
const gotoRewardList = (id: string) => {
  use_Router.push({
    path: '/a/pms2/survey/awardList',
    query: {
      id: id,
      mallid: store.getters.mallId,
    },
  })
}

const copy = async (url: string, isCopyTips: boolean, copyTipsMsg: string) => {
  try {
    await toClipboard(url)
    if (isCopyTips) {
      ElMessageBox.alert(copyTipsMsg, '复制成功', {
        confirmButtonText: '我已了解',
        callback: (action: Action) => {},
      })
      return
    }
    ElMessage.success('复制成功！')
  } catch (e) {
    console.error(e)
    ElMessage.error('复制失败！')
  }
}

//创建账号
const userAdd = async () => {
  var req = {
    mallID: store.getters.mallId,
  }
  var res: any = await registerAccount(req)
  if (res.m == 1) {
    if (res.d.bizCode == 1) {
      ElMessage.success('创建成功！')
      getInfo()
    } else {
      ElMessage.error(res.d.msg)
    }
  }
}

// 新增
const wenJuanAdd = () => {
  window.open(userInfo.wenJuanUrl, '_blank')
}

//刷新
const listRefresh = async () => {
  var req = {
    mallID: store.getters.mallId,
  }
  table.listLoading = true
  var res: any = await refreshOrderList(req)
  table.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    table.pageData = res.d.data.data
  }
}

//查询账号信息
const getInfo = async () => {
  var req = {
    mallID: store.getters.mallId,
  }
  var res: any = await getUserInfo(req)
  if (res.m == 1 && res.d.bizCode == 1) {
    userInfo.isMember = res.d.data.isMember
    userInfo.isNeedAdd = res.d.data.isNeedAdd
    userInfo.isShowRefreshButton = res.d.data.isShowRefreshButton
    userInfo.userName = res.d.data.userName
    userInfo.wenJuanUrl = res.d.data.wenJuanUrl
  }
}

//查询列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  var req = {
    mallID: store.getters.mallId,
    pageSize: table.pageSize,
    pageIndex: table.pageIndex,
    prePageIndex: table.pageIndex,
  }
  var res: any = await getSurveyList(req)
  table.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    table.pageData = res.d.data.data
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}
onMounted(() => {
  // 初始进入后加载数据
  getList()
  getInfo()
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
.uploadtips {
  font-size: 13px;
  color: #909399;
}
.pm-con {
  padding: 0 20px;
}
.wj-btns {
  margin-top: 12px;
  margin-right: auto;
  margin-left: 30px;
  display: flex;
  .mar {
    margin-right: 10px;
  }
}

.wj-tips {
  margin: 10px 0 0 20px;
  height: 15px;
}
.wj-info {
  margin: 20px;
}
</style>
