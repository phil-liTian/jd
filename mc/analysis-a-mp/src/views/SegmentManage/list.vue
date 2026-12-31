<template>
  <div class="home taglist">
    <div class="home-top dis_flex" :style="{ width: '100%' }">
      <h2>分群管理</h2>
    </div>
    <div class="page-main" v-if="actorsList && actorsList.length">
      <div class="badges">
        <el-tabs v-model="actorCode" @tab-click="onTabChanged">
          <el-tab-pane v-for="(badge, index) in actorsList" :key="index" :name="badge.code" :label="badge.name">
            <span slot="label">{{ badge.name }}</span>
          </el-tab-pane>
        </el-tabs>
      </div>
      <div class="tab-main" v-if="isok">
        <listTable :key="actorCode" :actorsList="actorsList || []" />
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import BI_config from '@/utils/config'
import { getActors } from '@/api/bi'
import listTable from './listTable.vue'

export default {
  name: 'taglist',
  data() {
    return {
      actorCode: this.$route.query.actorCode || '',
      actorsList: [],
      isok: false,
    }
  },
  components: { listTable },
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
    this.isok = true
  },
  methods: {
    async getActorsData() {
      let actors = ['user']
      let result = await getActors()
      this.actorsList = result.data.filter(x => actors.includes(x.code))
    },
    onTabChanged() {
      this.$router.push({
        path: this.$route.path,
        query: { ...this.$route.query, actorCode: this.actorCode },
      })
    },
  },
  beforeDestroy() {
    if (this.timer) clearTimeout(this.timer)
  },
  mounted() {},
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
    padding: 60px 20px 20px !important;
    z-index: 222;
    border-top: 1px solid #e8ecf6;
  }
  .tab-main {
    display: flex;
    width: 100%;
    height: calc(100% - 40px);
    .tab-left {
      flex-shrink: 0;
      width: 240px;
      max-height: 100%;
      border-right: 1px solid #e8ecf6;
      padding: 15px 0 15px 0;
      overflow: auto;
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
  margin-bottom: 15px;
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
</style>
