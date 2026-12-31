<template>
  <div class="page-content detailList">
    <div class="home-top dis_flex" :style="{ width: closeLeft ? 'calc(100% - 40px)' : 'calc(100% - 290px)' }">
      <h2>订阅管理</h2>
    </div>
    <div class="page-container">
      <div class="page-search">
        <el-select size="small" clearable v-model="enableval" @change="stateSelected" placeholder="订阅状态">
          <el-option :value="true" label="启用"></el-option>
          <el-option :value="false" label="禁用"></el-option>
        </el-select>
        <el-input size="medium" clearable placeholder="请输入关键字" prefix-icon="el-icon-search" v-model="keywords" @input="debounce"></el-input>
      </div>
      <!-- <div v-if="$commonJs._point('BI_F0037')" class="actions">
        <el-button class="outline" size="small" round @click="add"><i class="plusicon">+</i>报表订阅计划</el-button>
      </div> -->
      <subscribeTable :key="tablekey" class="page-table" :tableData="tableData" :pagings="paging" @edit="edit" @changetable="changetable" />
    </div>

    <el-drawer
      :title="islook ? '查看订阅计划' : currow ? '编辑订阅计划' : '新建订阅计划'"
      custom-class="elplandrawer"
      :visible.sync="plandrawer"
      direction="rtl"
      :modal-append-to-body="true"
      :size="550"
      :wrapperClosable="false"
      @close="drawerclose"
    >
      <!-- <subscribePlan
        v-if="plandrawer"
        ref="planref"
        class="drawer-main"
        :currow="currow"
        :islook="islook"
        :dashboard="dashboard"
        :projectMalls="projectMalls"
        :msginfo="msginfo"
      /> -->
      <div class="footbtns">
        <el-button class="cancel" size="small" @click="plandrawer = false">取 消</el-button>
        <el-button type="primary" size="small" @click="save">保 存</el-button>
      </div>
    </el-drawer>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import subscribeTable from './subscribeTable.vue'
import { postSubscriptionList, postSubscription, putSubscription, getDashboardBookmarks } from '@/api/subscrip'
import BI_config from '@/utils/config'

export default {
  name: 'subscribe',
  components: { subscribeTable },
  data() {
    return {
      keywords: '',
      enableval: '',

      tablekey: 0,
      tableData: [],
      paging: {},

      plandrawer: false,
      islook: false,
      currow: '',

      dashboard: {},
      msginfo: {},
      debounce: _.debounce(
        () => {
          this.onInput()
        },
        300,
        {
          trailing: true,
        }
      ),
    }
  },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
      basicInfo: state => state.basicInfo,
      projectMalls: state => state.projectMalls,
    }),
  },
  async created() {
    this.init()
    this.msginfo = {
      emailoptions: {
        createtpllink: `${BI_config.mpUrl}/a/email/tpllist`,
      },
    }
  },
  methods: {
    async init() {
      await this.getList()
    },
    stateSelected() {
      this.paging = {
        size: 10,
        index: 1,
      }
      this.getList()
    },
    onInput() {
      this.paging = {
        size: 10,
        index: 1,
      }
      this.getList()
    },
    async getList(item) {
      let paging = {
        size: item ? item.size : 10,
        index: item ? item.index - 1 : 0,
      }
      const params = {
        keywords: this.keywords,
        enable: this.enableval,
        paging,
      }
      const listres = await postSubscriptionList(params)
      this.tableData = listres.data.list
      this.paging = listres.data.paging
      this.paging.index++
      this.tablekey++
    },

    add() {
      this.plandrawer = true
    },
    async edit(item) {
      if (item.lookup) {
        this.islook = true
      }
      this.currow = item.row
      const bookmarks = await getDashboardBookmarks(item.row.dashboardID)
      this.dashboard.bookmarks = bookmarks
      this.plandrawer = true
    },
    changetable(paging) {
      this.getList(paging)
    },
    save() {
      const params = this.$refs['planref'].exportParam()
      if (params) {
        if (params.planID) {
          putSubscription(params).then(v => {
            this.$message({
              message: '更新成功',
              type: 'success',
            })
            this.plandrawer = false
            this.getList()
          })
        } else {
          postSubscription(params).then(v => {
            this.$message({
              message: '创建成功',
              type: 'success',
            })
            this.plandrawer = false
            this.getList()
          })
        }
      }
    },

    drawerclose() {
      this.currow = ''
      this.plandrawer = false
    },
  },
}
</script>

<style lang="scss" scoped>
.detailList {
  height: 100%;
  .page-container {
    height: calc(100% - 20px);
    .page-table {
    }
  }
}
</style>
<style lang="scss">
.el-drawer {
  &.elplandrawer {
    width: 550px !important;
  }
  .el-drawer__header {
    padding-bottom: 10px;
    margin-bottom: 15px;
    border-bottom: 1px solid #ebeef5;
  }
}
</style>
