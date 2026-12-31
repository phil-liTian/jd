<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" :model="searchData" label-width="170px" size="large" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="账号状态：">
                  <el-select v-model="searchData.status" style="width: 100%" clearable placeholder="请选择账号状态" filterable>
                    <el-option label="全部" :value="null" />
                    <el-option label="正常" :value="1" />
                    <el-option label="停用" :value="2" />
                    <el-option label=" 待激活" :value="3" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="账号：" prop="">
                  <el-input v-model="searchData.keyword" placeholder="请输入账号" clearable />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号码：" prop="">
                  <el-input v-model="searchData.mobile" placeholder="请输入手机号码" clearable />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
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
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchFuc">搜索</el-button>
              <!-- <el-button type="text" round @click="clearSearchFuc">清空</el-button> -->
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button v-if="checkPermission('CMSUserAdd')" type="primary" plain size="small"
            @click="addHandle()">新增成员</el-button>
          <el-button v-if="checkPermission('CMSUserList')" type="primary" plain @click="doExport()">导出账号</el-button>
          <el-button v-if="checkPermission('CMSUserAdd')" type="primary" plain
            @click="gotoShopUserInvitePage()">批量邀请</el-button>
        </div>
        <div class="mg-result-box hasloading">
          <LoadingArea v-show="table.listLoading" />
          <transition name="fade">
            <el-table v-if="table.pageData && table.pageData.length" ref="multipleTable" :data="table.pageData" stripe>
              <el-table-column prop="id" label="ID" label-width="180" />
              <el-table-column prop="name" label="账号" label-width="180" />
              <el-table-column prop="realName" label="姓名" label-width="180" />
              <el-table-column prop="mobile" label="手机号码" label-width="280" />
              <el-table-column prop="userTypeDesc" label="账号类型" label-width="180" />
              <el-table-column prop="mallName" label="所属项目" label-width="280" />
              <el-table-column prop="shopName" label="所属商户" label-width="180" />
              <el-table-column prop="RoleName" label="角色" label-width="180" show-overflow-tooltip>
                <template slot-scope="scope">
                  <span v-if="scope.row.RoleName === ''" />
                  <span v-else>{{ scope.row.roleName }}</span>
                </template>
              </el-table-column>
              <el-table-column prop="createTime" label="创建时间" label-width="200" />
              <el-table-column prop="lastLoginTime" label="上次登录时间" label-width="280" />

              <el-table-column prop="statusDesc" label="状态" label-width="180">
                <template slot-scope="scope">
                  <el-tag type="info" v-if="scope.row.status === 0 && scope.row.isActivation != 1">删除</el-tag>
                  <el-tag type="warning" v-if="scope.row.isActivation == 1">待激活</el-tag>
                  <el-tag type="success" v-if="scope.row.status === 1 && scope.row.isActivation != 1">已激活</el-tag>
                  <el-tag type="danger" v-if="scope.row.status === 2 && scope.row.isActivation != 1">停用</el-tag>
                </template>
              </el-table-column>
              <el-table-column prop="operation" label="操作" label-width="200">
                <template slot-scope="scope">
                  <template v-if="scope.row.status !== 0">
                    <el-button v-if="scope.row.canEdit" type="text" size="small"
                      @click="editHandle(scope.row)">编辑</el-button>
                    <el-button v-if="scope.row.canDelete" type="text" size="small"
                      @click="deleteUser(scope.row)">删除</el-button>
                  </template>
                  <template v-if="!(scope.row.status == 0 || (scope.row.status === 1 && scope.row.isActivation == 1))">
                    <el-button v-if="scope.row.status == 1" type="text" size="small"
                      @click="btnsHandler('stopa', scope.row)">停用账号</el-button>
                    <el-button v-if="scope.row.status == 2" type="text" size="small"
                      @click="btnsHandler('reseta', scope.row)">恢复账号</el-button>
                  </template>
                </template>
              </el-table-column>
            </el-table>
          </transition>
          <EmptyArea v-show="!table.listLoading && !table.pageData.length" />
        </div>
        <div class="mg-pagination-box">
          <el-pagination v-show="table.total > 0" :total="table.total" :page.sync="table.pageIndex"
            layout="total, prev, pager, next,jumper" :limit.sync="table.pageSize" :current-page.sync="table.pageIndex"
            @current-change="paginationFunc" />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import projectSetting from './components/projectSetting'
import config from '@/utils/config'
import {
  getlistApi, // 列表接口
  getCurrentMallApi, // 加载项目
  searchShopApi, // 加载商户
  getUserTypesApi, // 加载账户类型
  updateStatus, // 更改状态
  deleteUser, // 删除用户
  unbindAuthKey, //解绑用户授权令牌
  shopUserListAPI,
} from '@/api/account/list'
import { updateInnerStatusApi } from '@/api/mdmproject/index'
import { MessageBox } from 'element-ui'
export default {
  components: {
    projectSetting,
  },
  data () {
    return {
      dialogTableVisible: false,
      form: {},
      searchData: {
        keywordProject: '', keyword: '', status: null, mobile: "", mallId: null,
        shopId: null,
      },
      platFormSearchData: {
        pageIndex: 1,
        pageSize: 2000,
      },
      formData: {}, // 表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      mallList: [],
      merchantList: [],
      shopList: [],
      userTypes: [],
      statusClass: {
        0: 'status-green',
        1: 'status-red',
        2: 'status-green',
      },
    }
  },
  created () {
    // if (this.$store.getters.userType === 3) {
    //   this.$router.push({
    //     name: 'noauth',
    //   })
    // }
    this.getPageList()
    this.getMallList()
    this.getUserTypes()
  },
  methods: {
    gotoShopUserInvitePage () {
      this.$router.push({
        path: '/account/inviteMerchants'
      })
    },
    onSubmit () { },
    handleAvatarSuccess () { },
    async getPageList () {
      const requestData = {
        pageIndex: this.table.pageIndex,
        pageSize: this.table.pageSize,
        keywordProject: this.searchData.keywordProject,
        keyword: this.searchData.keyword,
        status: this.searchData.status,
        mobile: this.searchData.mobile,
        mallId: this.searchData.mallId,
        shopId: this.searchData.shopId
      }
      this.table.listLoading = true
      shopUserListAPI(requestData).then((res) => {
        if (res.d && res.d?.data) {
          this.table.pageData = res.d.data
          this.table.total = res.d.totalCount
        } else {
          this.table.listLoading = false
          this.table.pageData = []
          this.table.total = 0
        }
      })
      // try {
      //   const res = await shopUserListAPI(requestData)
      //   if (res.d && res.d.data) {
      //     this.table.pageData = res.d.data
      //     this.table.total = res.d.totalCount
      //   } else {
      //     this.table.total = 0
      //   }
      // } catch (e) {
      //   this.table.listLoading = false
      //   this.table.pageData = []
      //   this.table.total = 0
      // }
      this.table.listLoading = false
    },
    async searchFuc () {
      this.table.pageIndex = 1
      this.table.pageData = []
      this.getPageList()
    },
    async clearSearchFuc () {
      this.searchData = {}
    },
    paginationFunc (page) {
      this.table.pageIndex = page
      this.getPageList()
    },
    addHandle () {
      this.$router.push({
        name: 'accountEdit',
      })
    },
    batchHandle () {
      this.$router.push({
        name: 'accountBatch',
      })
    },
    hasBatch () {
      return this.$store.getters.userType === 6
    },
    editHandle (row) {
      window.localStorage.setItem('_user_id', JSON.stringify(row.id))
      window.localStorage.setItem('_user_name', row.name)
      this.$router.push({
        name: 'accountEdit',
      })
    },
    copyHandle (row) {
      window.localStorage.setItem('iscopy', JSON.stringify(true))
      window.localStorage.setItem('_user_id', JSON.stringify(row.id))
      window.localStorage.setItem('_user_name', JSON.stringify(row.name))
      this.$router.push({
        name: 'accountEdit',
      })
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
    async getMallList () {
      try {
        const res = await getCurrentMallApi(this.platFormSearchData)
        if (res.m === 1) {
          this.mallList = res.d
        }
      } catch (e) {
        this.mallList = []
      }
    },
    async getShopList () {
      try {
        this.platFormSearchData.mallIds = [this.searchData.mallId]
        const res = await searchShopApi(this.platFormSearchData)
        if (res.m === 1) {
          this.shopList = res.d
        }
      } catch (e) {
        this.shopList = []
      }
    },
    async getUserTypes () {
      try {
        const res = await getUserTypesApi()
        if (res.d) {
          this.userTypes = [{ code: 3, desc: '商户账号' }]
        }
      } catch (e) {
        this.userTypes = [{ code: 3, desc: '商户账号' }]
      }
    },
    doExport () {
      var params = '?a=1'
      if (this.searchData.mallId) {
        params += '&mid=' + this.searchData.mallId
      }
      if (this.searchData.shopId) {
        params += '&sid=' + this.searchData.shopId
      }
      if (this.searchData.status) {
        params += '&status=' + this.searchData.status
      }
      if (this.searchData.flag) {
        params += '&flag=' + this.searchData.flag
      }
      if (this.searchData.userType) {
        params += '&userType=' + this.searchData.userType
      }
      if (this.searchData.keyword) {
        params += '&keyword=' + this.searchData.keyword
      }
      var baseUrl = config.local
      var router = 'api/pmsn/account/export'
      var url = baseUrl + router + params
      window.location.href = url
    },
    async modifyStatus (data, status) {
      var optionDesc = status === 1 ? '【解冻】”' : '【冻结】'
      var confimStatusDesc = status === 1 ? '【正常】' : '【冻结】'
      var text = '确认要' + optionDesc + '用户【' + data.name + '】吗？确认后该用户将变成' + confimStatusDesc + '状态'
      this.$confirm(text, '用户状态变更', {
        confirmButtonText: '确认',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(async () => {
          try {
            const res = await updateStatus({
              userId: data.id,
              status: status,
            })
            if (res && res.d) {
              if (res.d.bizCode == 1) {
                this.getPageList()
              } else {
                MessageBox.alert(res.d.msg)
              }
            }
          } catch (e) {
            // doSomething
          }
        })
        .catch(() => { })
    },
    async deleteUser (data) {
      var text = '确认要【删除】用户【' + data.name + '】吗？删除后不可恢复！'
      this.$confirm(text, '删除用户', {
        confirmButtonText: '确认',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        try {
          const res = await deleteUser({
            userId: data.id,
          })
          if (res.d === true) {
            this.getPageList()
          }
        } catch (e) {
          // doSomething
        }
      })
    },
    async doUnbindAuthkey (data) {
      var text = '确认要解绑用户【' + data.name + '】的授权令牌吗？解绑后登录需重新扫码绑定！'
      this.$confirm(text, '令牌解绑', {
        confirmButtonText: '确认',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        try {
          const res = await unbindAuthKey({
            userId: data.id,
          })
          if (res.d === true) {
            this.$message({
              type: 'success',
              message: '解绑成功!',
            })
            this.getPageList()
          }
        } catch (e) {
          console.log(e)
          // doSomething
        }
      })
    },
    exportOpenUser (data) {
      var params = '?a=1'
      var mallId = ''
      if (data && data.mallIdList) {
        mallId = data.mallIdList[0]
      } else {
        mallId = this.searchData.mallId
      }
      if (!mallId) {
        this.$message({
          message: '请选择要导出的项目',
          type: 'warning',
        })
        return
      }
      params += '&mallId=' + mallId
      if (data) {
        params += '&userId=' + data.id
      }
      MessageBox.alert('正在下载开户二维码。。。')
      var baseUrl = config.local
      var router = 'api/pmsn/account/exportOpenUser'
      var url = baseUrl + router + params
      window.location.href = url
    },
    btnsHandler (type, item) {
      console.log('新增成员')
      if (type == 'reseta') {
        //恢复账号
        this.$confirm('确定恢复账号？', '确认', {
          confirmButtonText: '确认',
          cancelButtonText: '取消',
          type: 'warning',
        }).then(async () => {
          updateInnerStatusApi({ userId: item.id, status: 1 }).then((res) => {
            if (res?.m === 1 && res?.d) {
              this.$message.success('操作成功')
              this.getPageList()
            }
          })
        })
      } else if (type == 'stopa') {
        //停用账号
        this.$confirm('确定停用账号？', '确认', {
          confirmButtonText: '确认',
          cancelButtonText: '取消',
          type: 'warning',
        }).then(async () => {
          updateInnerStatusApi({ userId: item.id, status: 2 }).then((res) => {
            if (res?.m === 1 && res?.d) {
              this.$message.success('操作成功')
              this.getPageList()
            }
          })
        })
      } else if (type === 'delete') {
        //删除
        this.$confirm('确定删除账号？', '确认', {
          confirmButtonText: '确认',
          cancelButtonText: '取消',
          type: 'warning',
        }).then(async () => {
          updateInnerStatusApi({ userId: item.id, status: 0 }).then((res) => {
            if (res?.m === 1 && res?.d) {
              this.$message.success('操作成功')
              this.getPageList()
            }
          })
        })
      }
    },
  },
}
</script>
<style>
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}

.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}

.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}

.avatar {
  width: 120px;
  height: 120px;
  display: block;
}
</style>
