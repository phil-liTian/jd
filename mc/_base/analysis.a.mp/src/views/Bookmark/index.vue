<template>
  <div class="home bookmark">
    <div class="home-top dis_flex" :style="{ width: closeLeft ? '100%' : '100%' }">
      <h2>卡片管理</h2>
    </div>

    <div class="body">
      <div class="badges" v-if="badges">
        <el-tabs v-model="criteria.category" @tab-click="onTabChanged">
          <el-tab-pane v-for="(badge, index) in badges" :key="index" :name="badge.category" :label="badge.name">
            <span slot="label">{{ badge.name }}({{ badge.count }})</span>
          </el-tab-pane>
        </el-tabs>
      </div>

      <div class="conditions">
        <div class="condition">
          <el-input
            size="large"
            clearable
            placeholder="请输入关键字"
            prefix-icon="el-icon-search"
            v-model="criteria.keywords"
            @input="onInput"
            @keyup.enter.native="onEnter"
          ></el-input>
          <el-select size="large" placeholder="所在数据面板" clearable v-model="criteria.dashboardID" @change="getList">
            <el-option v-for="item in dashboards" :key="item.id" :label="item.name" :value="item.id"></el-option>
          </el-select>
        </div>
        <div class="condition" v-if="needActor">
          <el-select size="large" multiple placeholder="研究对象" v-model="criteria.actors" @change="getList">
            <el-option v-for="actor in actors" :key="actor.code" :label="actor.name" :value="actor.code"></el-option>
          </el-select>
        </div>
        <div class="condition" v-if="isTemplate">
          <el-select size="large" multiple placeholder="选择模板" v-model="criteria.templateIDs" @change="getList">
            <el-option v-for="template in templates" :key="template.id" :label="template.name" :value="template.id"></el-option>
          </el-select>
        </div>
      </div>

      <div class="table" v-if="list && paging">
        <el-table :data="list" stripe border :max-height="maxHeight">
          <el-table-column prop="id" label="卡片ID" width="90">
            <template slot-scope="scope">
              <el-button type="text" size="medium" @click.native.prevent="onRedirect(scope.row)">{{ scope.row.id }}</el-button>
            </template>
          </el-table-column>
          <el-table-column label="研究对象" width="100" v-if="needActor">
            <template slot-scope="scope">
              <span v-text="actorDictionary[scope.row.actor]"></span>
            </template>
          </el-table-column>
          <el-table-column prop="nameCN" label="中文标题" align="left"></el-table-column>
          <el-table-column prop="nameEN" label="英文标题" align="left"></el-table-column>
          <el-table-column prop="content" label="描述" align="left"></el-table-column>
          <el-table-column prop="dashboard" label="所在数据面板" align="left" width="200">
            <template slot-scope="scope">
              <div v-for="dash in scope.row.dashboards" :key="dash.id">{{ dash.nameCN }}({{ dash.id }})</div>
            </template>
          </el-table-column>
          <el-table-column label="所属模版" align="left" v-if="isTemplate">
            <template slot-scope="scope">{{ getTemplateName(scope.row.referenceID) }}</template>
          </el-table-column>
          <el-table-column prop="createTime" label="创建时间" width="103"></el-table-column>
          <el-table-column prop="updateTime" label="更新时间" width="103"></el-table-column>
          <el-table-column prop="updater" label="更新人" width="140"></el-table-column>
          <el-table-column label="操作" fixed="right" :width="editwidth()">
            <template slot-scope="scope">
              <el-button v-if="isSegment && $commonJs._point('BI_F0101')" type="text" size="medium" @click.native.prevent="onToEntityList(scope.row)"
                >查看明细</el-button
              >
              <el-button v-if="$commonJs._point('BI_F0005')" type="text" size="medium" @click.native.prevent="onDelete(scope.row)">删除</el-button>
              <el-button v-if="$commonJs._point('BI_F0100')" type="text" size="medium" @click.native.prevent="onEnableLock(scope.row)">{{
                scope.row.lock ? '解锁' : '锁定'
              }}</el-button>

              <el-button
                v-if="apivisible && !['advance', 'combination'].includes(criteria.category)"
                type="text"
                size="medium"
                @click.native.prevent="copyapiid(scope.row)"
                >API ID</el-button
              >
              <el-button type="text" size="medium" @click.native.prevent="createCopy(scope.row)">创建副本</el-button>
            </template>
          </el-table-column>
        </el-table>
        <el-pagination
          small
          layout="total, sizes, prev, pager, next, jumper"
          :total="paging.availCnt"
          :page-size="paging.size"
          :page-sizes="sizes"
          :current-page="paging.index + 1"
          @size-change="onSizeChanged"
          @current-change="onPageChanged"
        ></el-pagination>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
import {
  getActors,
  getBookmarkBadges,
  getBookmarkList,
  deleteBookmark,
  getReferencedTemplates,
  dashboardSearch,
  lockBookmark,
  unLockBookmark,
  getApiId,
  getDashboardTrees,
  postBookmark,
  getBookmark,
} from '@/api/bi'

export default {
  name: 'bookmark',
  data() {
    return {
      list: null,
      paging: null,
      badges: null,
      criteria: {
        actors: [],
        category: '',
        keywords: '',
        templateIDs: [],
        paging: {},
        dashboardID: null,
      },
      dashboards: [],

      timer: 0,
      sizes: [20, 50, 100],
      actors: [],
      actorDictionary: {},
      templates: [],

      maxHeight: 0,
    }
  },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
      basicInfo: state => state.basicInfo,
    }),
    needActor: function() {
      return ['segment', 'attribute'].includes(this.criteria.category)
    },
    isSegment: function() {
      return this.criteria.category == 'segment'
    },
    isTemplate: function() {
      return this.criteria.category == 'template'
    },
    apivisible: function() {
      return !this.$EnvIsMallcoo || this.basicInfo.authInfo.isInternal || this.basicInfo.authInfo.IsSuperAdmin
    },
  },
  async created() {
    await this.getActors()
    await this.getBadges()
    this.getReferencedTemplates()
    const findItem = this.badges.find(x => x.category == this.$route.params.category)
    if (findItem) {
      this.criteria.category = this.$route.params.category
    } else {
      this.criteria.category = this.badges[0].category
    }
    this.criteria.paging = {
      size: this.sizes[0],
    }
    await this.initdashboard()
    const tab = this.badges.find(x => x.category == this.criteria.category)
    this.onTabChanged({ name: tab.category, label: tab.name })
  },
  methods: {
    async initdashboard() {
      const res = await getDashboardTrees()
      const trees = res?.data?.trees ?? []
      let treearr = []
      trees.forEach(x => {
        if (x.nodeType == 'Page') {
          const list = {
            id: x.id,
            name: x.name,
          }
          treearr.push(list)
        }
        if (x.nodeType == 'Folder') {
          const list = x.children.map(c => {
            return {
              id: c.id,
              name: c.name,
            }
          })
          treearr = treearr.concat(list)
        }
      })
      this.dashboards = treearr
    },
    async getList() {
      let param = this.criteria
      if (!param.dashboardID) {
        param.dashboardID = null
      }
      let result = await getBookmarkList(param)
      this.list = result.data.list
      this.paging = result.data.paging
    },
    async getBadges() {
      let result = await getBookmarkBadges()
      let authpoints = { behavior: 'BI_M0001', attribute: 'BI_M0002', segment: 'BI_M0003', template: 'BI_M0004', advance: 'BI_M0105', combination: 'BI_M0106' }
      this.badges = result.data.filter(x => !authpoints[x.category] || this.$commonJs._point(authpoints[x.category]))
    },
    async getReferencedTemplates() {
      let result = await getReferencedTemplates()
      this.templates = result.data
    },
    async getActors() {
      let result = await getActors()
      this.actors = result.data
      this.actors.forEach(x => {
        this.actorDictionary[x.code] = x.name
      })
    },
    getTemplateName(id) {
      var match = this.templates.find(x => x.id == id)
      return match ? match.name : ''
    },
    onDelete(row) {
      if (row.lock) {
        this.$alert('该卡片已被锁定，不允许当前操作~', '提示', {
          confirmButtonText: '确定',
        })
        return
      }
      this.$confirm(`即将删除卡片 ${row.nameCN}, 是否继续?`, '确认', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        await deleteBookmark(row.id)
        this.$message.success('删除成功')
        this.getBadges()
        this.getList()
      })
    },
    async onEnableLock(row) {
      if (row.lock) {
        await unLockBookmark(row.id)
      } else {
        await lockBookmark(row.id)
      }
      this.$set(row, 'lock', !row.lock)
    },
    async copyapiid(row) {
      let res = await getApiId(row.id)
      let input = document.createElement('input')
      input.value = res.data
      document.body.appendChild(input)
      input.select()
      document.execCommand('Copy')
      document.body.removeChild(input)
      this.$message({
        message: '已复制到剪贴板',
        type: 'success',
      })
    },
    async createCopy(row) {
      if (row.lock) {
        this.$alert('该卡片已被锁定，不允许当前操作~', '提示', {
          confirmButtonText: '确定',
        })
        return
      }
      if (!this.$commonJs._point('BI_F0004')) {
        this.$alert(`您的权限不足, 无法创建副本`, '提示', {
          confirmButtonText: '我知道了',
        })
        return false
      }
      const res = await getBookmark(row.id)
      const bookmark = res.data
      let olddef = JSON.parse(bookmark.definition)
      olddef.settings.nameCN = bookmark.nameCN + '的副本'
      let definition = {
        parameter: olddef.parameter,
        settings: olddef.settings,
      }
      let param = {
        nameCN: bookmark.nameCN + '的副本',
        nameEN: bookmark.nameEN,
        content: bookmark.content,
        category: bookmark.category,
        enableRealtimeRefresh: bookmark && bookmark.enableRealtimeRefresh,
        definition,
      }
      if (bookmark.actor) {
        param.actor = bookmark.actor
      }
      if (bookmark.referenceID) {
        param.referenceID = bookmark.referenceID
      }
      this.$confirm(`是否确定创建副本?`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
        closeOnClickModal: false,
        customClass: 'theme_message',
      }).then(async () => {
        postBookmark(param).then(v => {
          this.$message({
            message: '已成功创建副本到当前卡片列表',
            type: 'success',
          })
          this.getList()
        })
      })
    },
    onRedirect(row) {
      if (row.lock) {
        this.$alert('该卡片已被锁定，不允许当前操作~', '提示', {
          confirmButtonText: '确定',
        })
        return
      }
      if (!this.$commonJs._point('BI_F0004')) {
        this.$alert(`您的权限不足, 无法编辑卡片`, '提示', {
          confirmButtonText: '我知道了',
        })
        return false
      }
      // 如果是事件分析 且 v3新版 跳转新事件分析新地址
      if (row.category === 'behavior' && this.basicInfo.project.analysisVersion == '3.0') {
        const analysisProxy = BI_config.analysisProxy
        // this.$router.push({
        //   path: `${analysisProxy}/v3/${row.category}/${this.$route.params.projectID}/${row.id}`,
        // })
        location.href = `${BI_config.dashboardUrl}${BI_config.analysisProxy}/v3/${row.category}/${this.$route.params.projectID}/${row.id}?projectID=${this.$route.query.projectID}`
      } else {
        // this.$router.push({
        //   path: `${BI_config.analysisProxy}/${row.category}/${this.$route.params.projectID}/${row.id}`,
        // })
        location.href = `${BI_config.dashboardUrl}${BI_config.analysisProxy}/${row.category}/${this.$route.params.projectID}/${row.id}?projectID=${this.$route.query.projectID}`
      }
    },
    async onToEntityList(row) {
      if (!this.$commonJs._point('BI_F0101')) {
        this.$alert(`您的权限不足, 无法查看明细`, '提示', {
          confirmButtonText: '我知道了',
        })
        return false
      }
      let actor = this.actors.find(x => x.code == row.actor).code
      let query = {}

      const loading = this.$loading({
        lock: true,
        text: '',
        spinner: 'el-icon-loading',
        background: 'rgba(0, 0, 0, 0.7)',
      })
      let res = await dashboardSearch({ id: row.id })
      if (res.data.rows[0][`${actor}_count`] === 0) {
        this.$message(`该分群下暂无${row.actor}`)
        loading.close()
        return
      }
      query.actor = actor
      query.uniqueID = res.data.uniqueID
      query.segmentName = row.nameCN
      let urlquery = this.$commonJs.setUrl(query)
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/segment/entityList/${this.$route.params.projectID}/${query.actor}`,
        hash: urlquery,
      })
      window.open(routes.href)
      loading.close()
    },
    onTabChanged(tab) {
      this.list = null
      this.criteria.category = tab.name
      this.criteria.paging.index = 0
      this.getBadges()
      this.getList()
      const newpath = `${BI_config.analysisProxy}/bookmark/${this.$route.params.projectID}/${this.criteria.category}`
      if (this.$route.path != newpath) {
        this.$router.replace({
          path: newpath,
          query: this.$route.query,
        })
      }
      this.$trackView({
        system: 'BI',
        module: '分析模型',
        pageName: '卡片管理_' + tab.label,
        path: this.$route.path,
      })
    },
    onSizeChanged(size) {
      this.criteria.paging.size = size
      this.getList()
    },
    onPageChanged(page) {
      this.criteria.paging.index = page - 1
      this.getList()
    },

    onInput() {
      let that = this
      clearTimeout(that.timer)
      that.timer = setTimeout(function() {
        that.getList()
      }, 1000)
    },
    onEnter() {
      clearTimeout(this.timer)
      this.getList()
    },
    editwidth() {
      let w = 20
      if (this.isSegment) {
        w += 70
      }
      if (this.$commonJs._point('BI_F0005')) {
        w += 40
      }
      if (this.$commonJs._point('BI_F0100')) {
        w += 40
      }
      if (!['advance', 'combination'].includes(this.criteria.category)) {
        w += 50
      }
      w += 70
      return w
    },
    initHeight() {
      let height = document.documentElement.clientHeight
      this.maxHeight = height - 330
    },
  },
  mounted() {
    const _this = this
    _this.initHeight()
    window.onresize = function() {
      _this.initHeight()
    }
  },
}
</script>

<style lang="scss" scoped>
.home {
  width: calc(100% - 40px) !important;
  height: 100%;
  margin: 0 20px;
  .home-top {
    position: relative !important;
    border-radius: 10px 10px 0 0;
  }
  .body {
    background: #fff;
    padding: 20px;
    z-index: 222;
    border-top: 1px solid #e8ecf6;
    border-radius: 0 0 10px 10px;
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
        width: 250px;
        margin-right: 10px;
      }
    }
  }

  .table {
    margin-top: 5px;

    .el-button {
      padding: 0;
    }
  }

  .el-pagination {
    margin-top: 20px;
  }
}
</style>

<style lang="scss">
.el-input--prefix .el-input__inner {
  border-radius: 30px;
}
.bookmark .badges {
  .el-tabs {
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
  .el-table td,
  .el-table th {
    padding: 10px 0;
  }
}

.el-message-box.delete-bookmark {
  width: 600px;
}
</style>
