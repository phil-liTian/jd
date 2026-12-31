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
                  <el-select :value="searchData.mallId" @input="val => searchData.mallId = val" clearable filterable placeholder="请选择" style="width: 100%">
                    <el-option v-for="item in data.mallList" :key="item.value" :label="item.label" :value="item.value" />
                  </el-select>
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
            <el-table-column prop="mallName" width="300" label="项目名称" />
            <el-table-column prop="userId" width="300" label="用户名" />
            <el-table-column prop="email" width="300" label="邮箱" />
            <el-table-column prop="timeAndUser" width="310" label="操作时间/操作人" />
          </el-table>
          <EmptyArea v-if="table.emptyShow" />
        </div>
        <div class="mg-pagination-box">
          <Pagination v-if="table.total > 0" :total="table.total" :autoScroll="false" :page="table.pageIndex" :limit="table.pageSize" @pagination="paginationFuncOrder" />
        </div>
      </div>
    </div>
    <el-dialog title="解绑" :visible.sync="unbindModel" width="30%" @close="unbindCancel">
      <el-form :model="unbindData">
        <el-row :gutter="24">
          <el-col :span="26">
            <el-form-item label="项目">
              <el-select :value="unbindData.mallId" @input="val => unbindData.mallId = val" clearable filterable placeholder="请选择">
                <el-option v-for="item in data.mallList" :key="item.value" :label="item.label" :value="item.value" />
              </el-select>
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
            <div class="unbind-txt cen">当前该项目无可解绑账号</div>
          </template>
          <template v-else>
            <div class="unbind-txt">项目：{{ unbindData.mallName }}/{{ unbindData.mallId }}</div>
            <div class="unbind-txt">用户名：{{ unbindData.userId }}</div>
            <div class="unbind-txt">
              提示：解绑执行后无法恢复绑定关系，被解绑账号历史创建的问卷 不再支持进入问卷网后台进行管理及统计数据查看，且历史问卷的
              奖励结果不再继续发放，请确保历史问卷信息已完成收集及保留。
            </div>
          </template>
        </template>
      </el-form>
      <template slot="footer" v-if="unbindDataMallModel && checkPermission('AccountUnbinding')">
        <div class="unbind-txt tip">谨慎操作</div>
        <span class="dialog-footer">
          <el-button type="primary" @click="unbind">确认解绑</el-button>
          <el-button @click="unbindCancel">取消</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { getUnbindingList, addUnbindingConfirm, getUnbindingSelect, refreshEntMemberList , getMallList} from '@/api/survey'
import { Message } from 'element-ui'
import store from '@/store'
import config from '@/utils/config'

export default {
  name: 'SurveyManage',
  components: {
    Pagination,
    EmptyArea
  },
  data() {
    return {
      data: {
        mallList: []
      },
      unbindModel: false,
      unbindDataMallModel: false,
      searchData: {
        mallId: ''
      },
      unbindData: {
        mallId: '',
        mallName: '',
        userId: '',
        email: '',
        isNoUnbindAcc: false
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: false,
        emptyShow: false
      }
    }
  },
  mounted() {
    // 初始进入后加载数据
    this.getMallData()
    this.getList()
  },
  methods: {
    paginationFuncOrder(e) {
      this.table.pageIndex = e.page
      this.table.pageSize = e.limit
      this.getList()
    },
    
    searchFuc() {
      this.table.pageIndex = 1
      this.getList()
    },
    
    // 获取项目数据
    async getMallData() {
      const res = await getMallList({})
      if (res.d && res.d.bizCode == 1) {
        const result = res.d.data || []
        this.data.mallList = result.map((item) => {
          return {
            value: item.id,
            label: `[${item.id}]${item.name}`,
          }
        })
      }
    },
    
    // 导出
    listExport() {
      var req = {
        ...this.searchData,
        ...{ mallID: store.getters.mallId, pageSize: this.table.pageSize, pageIndex: this.table.pageIndex, prePageIndex: this.table.pageIndex },
      }
      location.href = `${config.mpBase}/api/wenjuan/Operate/getUnbindingListExport${this.obj2Param(req)}`
    },
    
    // 把参数拼接成url
    obj2Param(obj) {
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
    },
    
    //查询主订单列表
    async getList() {
      this.table.emptyShow = false
      this.table.listLoading = true
      var req = {
        ...this.searchData,
        ...{ pageSize: this.table.pageSize, pageIndex: this.table.pageIndex, prePageIndex: this.table.pageIndex },
      }
      var res = await getUnbindingList(req)
      this.table.listLoading = false
      if (res.m == 1 && res.d.bizCode == 1) {
        var orderList = res.d.data.data
        orderList.forEach((ele) => {
          ele.timeAndUser = ele.updateTime + '/' + ele.updatorName
        })
        this.table.pageData = orderList
        this.table.total = res.d.data.totalCount
      }
      this.table.emptyShow = !this.table.pageData.length
    },
    
    //解绑查询
    async getUnbindingSelectInfo() {
      const res = await getUnbindingSelect({
        mallId: this.unbindData.mallId,
      })
      if (res.d && res.d.bizCode == 1) {
        this.unbindData.mallId = res.d.data.mallId
        this.unbindData.mallName = res.d.data.mallName
        this.unbindData.userId = res.d.data.userId
        this.unbindData.email = res.d.data.email
        this.unbindData.isNoUnbindAcc = !res.d.data.userId
        this.unbindDataMallModel = true
      } else {
        Message.error(res.d ? res.d.msg : '操作失败')
      }
    },
    
    //解绑
    async unbind() {
      const res = await addUnbindingConfirm({
        mallId: this.unbindData.mallId,
        userId: this.unbindData.userId,
        email: this.unbindData.email,
      })
      if (res.d && res.d.bizCode == 1) {
        this.unbindCancel()
        this.getList()
      } else {
        Message.error(res.d ? res.d.msg : '操作失败')
      }
    },
    
    //更新企业成员列表
    async refreshMemberList() {
      const res = await refreshEntMemberList({})
      res.d && res.d.bizCode == 1 ? Message.success('更新成功！') : Message.error(res.d ? res.d.msg : '更新失败')
    },
    
    unbindCancel() {
      this.unbindData.mallId = ''
      this.unbindData.mallName = ''
      this.unbindData.userId = ''
      this.unbindData.email = ''
      this.unbindData.isNoUnbindAcc = false
      this.unbindDataMallModel = false
    }
  }
}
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
