<template>
  <div class="page-content detailList">
    <div class="home-top dis_flex" :style="{ width: closeLeft ? 'calc(100% - 40px)' : 'calc(100% - 290px)' }">
      <h2>预警管理</h2>
    </div>
    <div class="page-container">
      <el-tabs v-model="warncode" @tab-click="onTabChanged">
        <el-tab-pane v-for="(item, index) in warntabs" :key="index" :name="item.code" :label="item.name">
          <span slot="label">{{ item.name }}</span>
        </el-tab-pane>
      </el-tabs>
      <template v-if="warncode == 'api'"> <apitable /></template>
      <template v-if="warncode == 'card'"> </template>
    </div>

    <!-- <el-drawer
      :title="islook ? '查看订阅计划' : currow ? '编辑订阅计划' : '新建订阅计划'"
      custom-class="elplandrawer"
      :visible.sync="plandrawer"
      direction="rtl"
      :modal-append-to-body="true"
      :size="550"
      :wrapperClosable="false"
      @close="drawerclose"
    >
      <subscribePlan v-if="plandrawer" ref="planref" class="drawer-main" :currow="currow" :islook="islook" :projectMalls="projectMalls" />
      <div class="footbtns">
        <el-button class="cancel" size="small" @click="plandrawer = false">取 消</el-button>
        <el-button type="primary" size="small" @click="save">保 存</el-button>
      </div>
    </el-drawer> -->
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import apitable from './apitable.vue'
import { postSubscription, putSubscription } from '@/api/subscrip'

export default {
  name: 'subscribe',
  components: { apitable },
  data() {
    return {
      warncode: 'api',
      warntabs: [],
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
  },
  methods: {
    async init() {
      this.warntabs = [
        {
          name: 'API数据异常预警',
          code: 'api',
        },
        // {
        //   name: '卡片预警',
        //   code: 'card',
        // },
      ]
    },

    onTabChanged() {},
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
