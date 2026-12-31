<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>邀请商户</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="searchForm" :model="searchData" label-width="120px" size="large" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="状态：">
                  <el-select v-model="searchData.inviteStatus" style="width: 100%" clearable placeholder="请选择状态">
                    <el-option label="全部" :value="null" />
                    <el-option label="邀请中" :value="0" />
                    <el-option label="已激活" :value="1" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="所属项目：">
                  <el-select v-model="searchData.mallId" filterable @change="getMerchantList" style="width: 100%"
                    clearable placeholder="请选择所属项目">
                    <el-option v-for="item in mallList" :key="item.id" :label="item.name" :value="item.id" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="所属商户：">
                  <el-select v-model="searchData.shopId" filterable style="width: 100%" clearable placeholder="请选择所属商户">
                    <el-option v-for="item in merchantList" :key="item.id" :label="item.name" :value="item.id" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="邀请人账号：">
                  <el-input v-model="searchData.inviteUserName" placeholder="请输入邀请人账号" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="被邀请人账号：">
                  <el-input v-model="searchData.inviteesUserName" placeholder="请输入被邀请人账号" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号码：">
                  <el-input v-model="searchData.mobile" placeholder="请输入手机号码" />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item>
                  <el-button size="medium" icon="el-icon-search" type="primary" @click="searchFuc">查询</el-button>
                  <el-button size="medium" @click="resetForm">重置</el-button>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>

        <div class="mg-result-box hasloading">
          <div style="margin-bottom: 20px;">
            <el-button @click="gotoInvitePage" type="primary" plain>新增邀请</el-button>
            <el-button type="primary" @click="exportInactiveAccounts" plain>导出未激活账号</el-button>
          </div>
          <LoadingArea v-show="table.listLoading" />
          <transition name="fade">
            <el-table v-if="table.pageData && table.pageData.length" :data="table.pageData" stripe>
              <el-table-column prop="id" label="编号" width="80" />
              <el-table-column prop="inviteesUserName" label="被邀请人账号" width="150" />
              <el-table-column prop="inviteUserName" label="邀请人账号" />
              <el-table-column prop="userType" label="账号类型">
                <template slot-scope="scope">
                  {{ scope.row.userType === 3 ? '商户账号' : '其他' }}
                </template>
              </el-table-column>
              <el-table-column prop="roleName" label="角色" />
              <el-table-column prop="mallName" label="项目名称" />
              <el-table-column prop="shopName" label="商户名称" />
              <el-table-column prop="mobile" label="手机号码">
                <template slot-scope="scope">
                  {{ scope.row.mobileAreaCode }} {{ scope.row.mobile }}
                </template>
              </el-table-column>
              <el-table-column prop="inviteStatus" label="状态" width="100">
                <template slot-scope="scope">
                  <el-tag :type="scope.row.inviteStatus === 0 ? 'warning' : 'success'">
                    {{ scope.row.inviteStatus === 0 ? '邀请中' : '已激活' }}
                  </el-tag>
                </template>
              </el-table-column>
              <el-table-column label="操作" fixed="right" width="200">
                <template slot-scope="scope">
                  <el-button type="text" v-if="scope.row.inviteStatus != 1" size="small"
                    @click="copyInviteLink(scope.row)">复制邀请链接</el-button>
                  <el-button type="text" v-if="scope.row.inviteStatus != 1" size="small"
                    @click="resendInviteSMS(scope.row)">重发邀请短信</el-button>
                     <el-button type="text" v-if="scope.row.inviteStatus ===  0" size="small"
                    @click="deleteHandler(scope.row)">删除</el-button>
                </template>
              </el-table-column>
            </el-table>
          </transition>
          <EmptyArea v-show="!table.listLoading && !table.pageData.length" />
        </div>
        <div class="mg-pagination-box">
          <el-pagination v-show="table.total > 0" :total="table.total" :page.sync="table.pageIndex"
            :limit.sync="table.pageSize" @current-change="paginationFunc" layout="total, prev, pager, next, jumper" />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import LoadingArea from '@/components/loading'
import EmptyArea from '@/components/empty'
import { getInviteUserListAPI, resendInviteSMSAPI, exportInviteUserAPI, searchShopApi, getCurrentMallApi } from '@/api/account/list'
import { deleteInviteUserAPI } from "@/api/account/account";
export default {
  components: {
    LoadingArea,
    EmptyArea
  },
  data () {
    return {
      searchData: {
        mallId: null,
        shopId: null,
        inviteStatus: null,
        inviteUserName: '',
        inviteesUserName: '',
        mobile: ''
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: false
      },
      projectList: [], // 项目列表
      merchantList: [], // 商户列表
      mallList: [],
    }
  },
  created () {
    this.getPageList()
    this.getProjectList()
  },
  methods: {
    gotoInvitePage () {
      this.$router.push({
        name: 'batchInviteMerchants'
      })
    },
    async exportAccount () {

    },
    async getPageList () {
      this.table.listLoading = true
      try {
        const requestData = {
          mallId: this.searchData.mallId,
          shopId: this.searchData.shopId,
          inviteStatus: this.searchData.inviteStatus,
          inviteUserName: this.searchData.inviteUserName,
          inviteesUserName: this.searchData.inviteesUserName,
          mobile: this.searchData.mobile,
          pageIndex: this.table.pageIndex,
          pageSize: this.table.pageSize
        }
        const res = await getInviteUserListAPI(requestData)
        if (res.d && res.d.data) {
          this.table.pageData = res.d.data
          this.table.total = res.d.totalCount
        } else {
          this.table.pageData = []
          this.table.total = 0
        }
      } catch (e) {
        console.error(e)
        this.table.pageData = []
        this.table.total = 0
      } finally {
        this.table.listLoading = false
      }
    },
    searchFuc () {
      this.table.pageIndex = 1
      this.getPageList()
    },
    resetForm () {
      this.$refs.searchForm.resetFields()
      this.searchData.inviteStatus = null
      this.searchData.inviteUserName = ''
      this.searchData.inviteesUserName = ''
      this.searchData.mallId = null
      this.searchData.shopId = null
      this.searchData.mobile = ''
      this.searchFuc()
    },
    paginationFunc (page) {
      this.table.pageIndex = page
      this.getPageList()
    },
    async getProjectList () {
      try {
        const res = await getCurrentMallApi()
        if (res.m === 1) {
          this.mallList = res.d
        }
      } catch (error) {
        console.error('获取项目列表失败:', error)
        this.$message.error('获取项目列表失败')
      }
    },
    async getMerchantList () {
      if (!this.searchData.mallId) {
        this.merchantList = []
        return
      }
      try {
        const res = await searchShopApi({
          mallIds: [this.searchData.mallId], pageIndex: 1, pageSize: 200
        })
        if (res.m === 1) {
          this.merchantList = res.d
        }
      } catch (error) {
        console.error('获取商户列表失败:', error)
        this.$message.error('获取商户列表失败')
      }
    },
    copyInviteLink (row) {
      // 生成邀请链接（这里需要替换为实际的链接生成逻辑）
      const inviteLink = `${row.inviteUrl}`;

      // 复制邀请链接到剪贴板
      if (navigator.clipboard && navigator.clipboard.writeText) {
        navigator.clipboard.writeText(inviteLink)
          .then(() => {
            this.$message.success('邀请链接已复制到剪贴板');
          })
          .catch(err => {
            console.error('复制失败:', err);
            this.$message.error('复制邀请链接失败，请重试');
          });
      } else {
        // 兼容不支持 Clipboard API 的浏览器
        const textArea = document.createElement('textarea');
        textArea.value = inviteLink;
        document.body.appendChild(textArea);
        textArea.select();
        try {
          document.execCommand('copy');
          this.$message.success('邀请链接已复制到剪贴板');
        } catch (err) {
          console.error('复制失败:', err);
          this.$message.error('复制邀请链接失败，请重试');
        }
        document.body.removeChild(textArea);
      }
    },
    async resendInviteSMS (row) {
      // 重发邀请短信的方法
      let responseData = await resendInviteSMSAPI({ id: row.id })
      console.log(responseData)
      if (responseData.m == 1) {
        this.$message.success('邀请短信已重新发送')
      }

    },
    async deleteHandler (row) {
      this.$confirm('确定删除该邀请吗？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(async () => {
        let responseData = await deleteInviteUserAPI({ userId: row.id })
        if (responseData.m == 1) {
          this.$message.success('删除成功')
          this.getPageList()
        }
      });
    },
    async exportInactiveAccounts () {
      try {
        const data = {
          mallId: this.searchData.mallId,
          shopId: this.searchData.shopId,
          inviteStatus: this.searchData.inviteStatus,
          inviteUserName: this.searchData.inviteUserName,
          inviteesUserName: this.searchData.inviteesUserName
        }

        const response = await exportInviteUserAPI(data)

        // 检查响应类型是否为 blob
        if (!(response instanceof Blob)) {
          throw new Error('导出失败：响应不是一个有效的文件')
        }

        // 创建一个链接元素
        const url = window.URL.createObjectURL(response)
        const a = document.createElement('a')
        a.href = url
        a.download = `导出未激活账号_${Date.now()}.xlsx` // 设置下载文件的默认名
        document.body.appendChild(a)
        a.click()
        a.remove()
        window.URL.revokeObjectURL(url) // 释放 URL 对象

        this.$message.success('导出成功')
      } catch (error) {
        console.error('导出失败:', error)
        this.$message.error('导出失败: ' + (error.message || '未知错误'))
      }
    }
  }
}
</script>

<style scoped>
.search-form {
  margin-bottom: 20px;
}
</style>
