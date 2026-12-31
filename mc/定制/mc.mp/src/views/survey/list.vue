<template>
  <div class="app-container">
    <div class="mg-box">
      <el-link class="wj-tips" :href="supportPage" target="_blank" type="danger">问卷管理全新升级，点此查看详情</el-link>
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
        <div class="wj-btns">
          <el-button plain icon="el-icon-plus" v-if="userInfo.isNeedAdd && checkPermission('SurveyAccount')" @click="userAdd" class="mar">创建账号</el-button>
          <el-button plain icon="el-icon-plus" v-if="checkPermission('SurveyAwardEdit') && userInfo.userName" @click="wenJuanAdd" class="mar">新增</el-button>
          <el-button plain icon="el-icon-refresh" v-if="userInfo.isShowRefreshButton && checkPermission('SurveyList')" @click="listRefresh" class="mar">刷新</el-button>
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
              <template slot-scope="scope">
                <el-text v-if="scope.row.enterpriseSpace === 0">个人</el-text>
                <el-text v-else-if="scope.row.enterpriseSpace === 1">企业</el-text>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="370" fixed="right">
              <template slot-scope="scope">
                <el-button type="text" size="small" icon="el-icon-edit" v-if="scope.row.isShowCopyButton && checkPermission('SurveyList')" @click="copy(scope.row.copyUrl, scope.row.isCopyTips, scope.row.copyTipsMsg)">复制地址</el-button>
                <el-button type="text" size="small" icon="el-icon-edit" v-if="scope.row.isShowEditButton && checkPermission('SurveyAwardEdit')" @click="gotoWenJuanPage(scope.row.editUrl)">编辑</el-button>
                <el-button type="text" size="small" icon="el-icon-edit" v-if="checkPermission('RewardSetting')" @click="gotoReward(scope.row.id)">奖励</el-button>
                <el-button type="text" size="small" icon="el-icon-edit" v-if="scope.row.isShowStatButton && checkPermission('SurveyAwardEdit')" @click="gotoWenJuanPage(scope.row.statUrl)">统计</el-button>
                <el-button type="text" size="small" icon="el-icon-edit" v-if="checkPermission('SurveyList')" @click="gotoRewardList(scope.row.id)">领奖列表</el-button>
              </template>
            </el-table-column>
          </el-table>
          <EmptyArea v-if="table.emptyShow" />
        </div>
        <div class="mg-pagination-box">
          <Pagination v-if="table.total > 0" :total="table.total" :autoScroll="false" :page="table.pageIndex" :limit="table.pageSize" @pagination="paginationFuncOrder" />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { getSurveyList, refreshOrderList, registerAccount, getUserInfo } from '@/api/survey'
import { Message, MessageBox } from 'element-ui'
import store from '@/store'
import config from '@/utils/config'

export default {
  name: 'SurveyList',
  components: {
    Pagination,
    EmptyArea
  },
  data() {
    return {
      supportPage: `${config.mpBase}/a/mdocs/Support/Detail?docType=3&docID=1441`,
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: false,
        emptyShow: false,
      },
      userInfo: {
        isMember: false,
        isNeedAdd: false,
        isShowRefreshButton: false,
        userName: '',
        wenJuanUrl: '',
      }
    }
  },
  methods: {
    paginationFuncOrder(e) {
      this.table.pageIndex = e.page
      this.table.pageSize = e.limit
      this.getList()
    },

    gotoWenJuanPage(url) {
      window.open(url, '_blank')
    },

    gotoReward(id) {
      this.$router.push({
        path: '/a/home/survey/awards',
        query: {
          id: id,
          mallid: store.getters.mallId,
        },
      })
    },

    gotoRewardList(id) {
      this.$router.push({
        path: '/a/home/survey/awardList',
        query: {
          id: id,
          mallid: store.getters.mallId,
        },
      })
    },

    copy(url, isCopyTips, copyTipsMsg) {
      // 创建临时文本区域
      const textarea = document.createElement('textarea')
      textarea.value = url
      document.body.appendChild(textarea)
      textarea.select()
      
      try {
        document.execCommand('copy')
        if (isCopyTips) {
          MessageBox.alert(copyTipsMsg, '复制成功', {
            confirmButtonText: '我已了解',
            callback: (action) => {},
          })
          return
        }
        Message.success('复制成功！')
      } catch (e) {
        console.error(e)
        Message.error('复制失败！')
      } finally {
        document.body.removeChild(textarea)
      }
    },

    //创建账号
    async userAdd() {
      try {
        var req = {
          mallID: store.getters.mallId,
        }
        var res = await registerAccount(req)
        if (res && res.m == 1) {
          if (res.d && res.d.bizCode == 1) {
            Message.success('创建成功！')
            this.getInfo()
          } else {
            Message.error(res.d ? res.d.msg : '未知错误')
          }
        } else {
          Message.error('请求失败')
        }
      } catch (error) {
        console.error('创建账号失败:', error)
        Message.error('创建账号失败')
      }
    },

    // 新增
    wenJuanAdd() {
      window.open(this.userInfo.wenJuanUrl, '_blank')
    },

    //刷新
    async listRefresh() {
      try {
        var req = {
          mallID: store.getters.mallId,
        }
        this.table.listLoading = true
        var res = await refreshOrderList(req)
        this.table.listLoading = false
        if (res && res.m == 1 && res.d && res.d.bizCode == 1) {
          this.table.pageData = res.d.data ? res.d.data.data : []
        } else {
          Message.error('刷新失败')
        }
      } catch (error) {
        console.error('刷新失败:', error)
        this.table.listLoading = false
        Message.error('刷新失败')
      }
    },

    //查询账号信息
    async getInfo() {
      try {
        var req = {
          mallID: store.getters.mallId,
        }
        var res = await getUserInfo(req)
        if (res && res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          this.userInfo.isMember = res.d.data.isMember || false
          this.userInfo.isNeedAdd = res.d.data.isNeedAdd || false
          this.userInfo.isShowRefreshButton = res.d.data.isShowRefreshButton || false
          this.userInfo.userName = res.d.data.userName || ''
          this.userInfo.wenJuanUrl = res.d.data.wenJuanUrl || ''
        } else {
          console.warn('获取用户信息失败或无数据')
        }
      } catch (error) {
        console.error('获取用户信息失败:', error)
        Message.error('获取用户信息失败')
      }
    },

    //查询列表
    async getList() {
      try {
        this.table.emptyShow = false
        this.table.listLoading = true
        var req = {
          mallID: store.getters.mallId,
          pageSize: this.table.pageSize,
          pageIndex: this.table.pageIndex,
          prePageIndex: this.table.pageIndex,
        }
        var res = await getSurveyList(req)
        this.table.listLoading = false
        debugger
        if (res && res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          this.table.pageData = res.d.data.data || []
          this.table.total = res.d.data.totalCount || 0
        } else {
          console.warn('获取问卷列表失败或无数据')
          this.table.pageData = []
          this.table.total = 0
        }
        this.table.emptyShow = !this.table.pageData.length
      } catch (error) {
        console.error('获取问卷列表失败:', error)
        this.table.listLoading = false
        this.table.pageData = []
        this.table.emptyShow = true
        Message.error('获取问卷列表失败')
      }
    }
  },
  mounted() {
    // 初始进入后加载数据
    this.getList()
    this.getInfo()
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
.uploadtips {
  font-size: 13px;
  color: #909399;
}
.pm-con {
  padding: 0 20px;
}
.wj-btns {
  position: absolute;
  left: 125px;
  margin-top: 12px;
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