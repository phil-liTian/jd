<template>
  <div class="home taglist">
    <div class="home-top dis_flex" :style="{ width: closeLeft ? '100%' : '100%' }">
      <h2>标签列表</h2>
    </div>
    <div class="page-main">
      <div class="badges" v-if="actorsList && actorsList.length">
        <el-tabs v-model="actorCode" @tab-click="onTabChanged">
          <el-tab-pane v-for="(badge, index) in actorsList" :key="index" :name="badge.code" :label="badge.name">
            <span slot="label">{{ badge.name }}</span>
          </el-tab-pane>
        </el-tabs>
      </div>
      <div class="tab-main">
        <div class="tab-left">
          <listLeftTree :key="actorCode" :labelInfo="labelInfo" @nodeClick="nodeClick" />
        </div>
        <div class="tab-right">
          <labelTable
            v-if="labelInfo"
            :key="actorCode + labelInfo.code + labelInfo.labelCategoryID + labelInfo.labelCategoryName"
            :actorsList="actorsList || []"
            :labelInfo="labelInfo"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import BI_config from '@/utils/config'
import { getActors, getLabelBadges, getProjectLabels, getCustomLabels, getDefaultLabels, deleteLabel } from '@/api/bi'
import { getDefaultTags } from '@/api/tagtree'
import listLeftTree from './components/listLeftTree.vue'
import labelTable from './components/labelTable.vue'

let TagType = {
  Default: 'Default',
  CRM: 'CRM',
  Custom: 'Custom',
}

export default {
  name: 'taglist',
  data() {
    return {
      actorCode: this.$route.query.actorCode || '',
      actorsList: [],
      labelInfo: '',
    }
  },
  components: { listLeftTree, labelTable },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
    }),
  },
  async created() {
    await this.getActorsData()
    const actorCode = this.$route.query.actorCode || this.actorsList[0].code
    this.$router.push({
      path: this.$route.path,
      query: { ...this.$route.query, actorCode: actorCode },
    })
    this.actorCode = actorCode
  },
  methods: {
    async getActorsData() {
      let actors = ['user']
      let result = await getActors()
      this.actorsList = result.data.filter(x => actors.includes(x.code))
    },
    onTabChanged() {
      this.labelInfo = ''
      this.$router.push({
        path: this.$route.path,
        query: { ...this.$route.query, actorCode: this.actorCode },
      })
    },
    nodeClick(item) {
      this.labelInfo = item
      this.$router.push({
        path: this.$route.path,
        query: { ...this.$route.query, labelCode: item.code, labelCategoryID: item.labelCategoryID },
      })
    },
  },
  beforeDestroy() {
    if (this.timer) clearTimeout(this.timer)
  },
}
</script>

<style lang="scss" scoped>
.home {
  height: 100%;
  width: calc(100% - 40px) !important;
  position: relative;
  margin: 0 20px;
  .page-main {
    height: 100%;
    background: #fff;
    padding: 60px 20px 20px;
    z-index: 222;
    border-top: 1px solid #e8ecf6;
  }
  .tab-main {
    display: flex;
    height: calc(100% - 20px);
    .tab-left {
      flex-shrink: 0;
      width: 240px;
      max-height: 100%;
      border-right: 1px solid #e8ecf6;
      padding: 15px 0 15px 0;
      overflow: auto;
    }
    .tab-right {
      width: calc(100% - 220px);
      padding: 15px;
    }
  }

  .label_content {
    text-overflow: ellipsis;
    white-space: nowrap;
    overflow: hidden;
  }
  .conditions {
    display: flex;
    margin-bottom: 15px;

    .condition {
      display: flex;
      align-items: center;
      margin-right: 30px;

      .el-input,
      .el-select {
        width: 200px;
      }
    }
  }

  .actions {
    margin: 15px 0;
  }

  .table {
    .el-button {
      padding: 0;
    }
  }

  .el-pagination {
    margin-top: 20px;
  }
  .tag_error {
    color: red;
  }
}
</style>

<style lang="scss">
.taglist .badges {
  .el-tabs {
    .el-tabs__header {
      margin: 0;
    }
    .el-tabs__item {
      > span {
        display: flex;
        .el-badge {
          display: flex;
          align-items: center;
          margin-left: 5px;

          sup {
            height: 22px;
            line-height: 21px;
            padding: 0 10px;
            border: 1px solid #606266;
            font-weight: bold;
            color: #606266;
            background: #fff;
          }
        }
      }
    }
    .el-tabs__item.is-active {
      > span {
        .el-badge {
          sup {
            color: #fff;
            border: none;
            border: 1px solid #70b4fa;
            background: #70b4fa;
          }
        }
      }
    }
    .el-tabs__active-bar {
      height: 4px;
      border-radius: 3px;
    }
    .el-tabs__nav-wrap::after {
      height: 1px;
      background-color: #e8ecf6;
    }
  }
}

.table {
  .el-table th {
    padding: 10px 0;
  }
  .el-table td {
    padding: 6px 0;
    .cell {
      display: flex;
    }
  }
}

.el-message-box.delete-tag {
  width: 600px;
}
.table .tag {
  display: inline-block;
  color: #fff;
  margin: 4px 0;
  padding: 2px 10px;
  white-space: nowrap;
  border-radius: 20px;
  max-width: 100%;
  overflow: hidden;
  text-overflow: ellipsis;
}
</style>
