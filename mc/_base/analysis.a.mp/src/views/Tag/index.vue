<template>
  <div class="home taglist">
    <div class="home-top dis_flex" :style="{ width: closeLeft ? '100%' : '100%' }">
      <h2>标签列表</h2>
    </div>

    <div class="body">
      <div class="badges" v-if="badges">
        <el-tabs v-model="tagType" @tab-click="onTabChanged">
          <el-tab-pane v-for="(badge, index) in badges" :key="index" :name="badge.category" :label="badge.name">
            <span slot="label">{{ badge.name }}({{ badge.count }})</span>
          </el-tab-pane>
        </el-tabs>
      </div>

      <div class="conditions">
        <div class="condition">
          <el-input size="small" clearable placeholder="请输入关键字" prefix-icon="el-icon-search" v-model="criteria.keywords" @input="onInput"></el-input>
        </div>
        <div class="condition" v-if="['Custom', 'CRM'].includes(tagType)">
          <el-select size="small" multiple filterable collapse-tags @change="actorChange" v-model="criteria.actors" placeholder="标签对象">
            <el-option v-for="option in actors" :key="option.code" :label="option.name" :value="option.code"></el-option>
          </el-select>
        </div>
        <div class="condition" v-if="tagType == 'Default'">
          <el-select size="small" multiple filterable collapse-tags @change="labelGroupChange" v-model="criteria.labelGroupIDs" placeholder="标签分类">
            <el-option v-for="option in defaultLabelCategories" :key="option.id" :label="option.name" :value="option.id"></el-option>
          </el-select>
        </div>
        <div class="condition" v-if="tagType == 'CRM'">
          <el-select size="small" filterable multiple collapse-tags @change="crmgroupChange" v-model="selectedCrmgroups" placeholder="标签组">
            <el-option v-for="item in crmgroups" :key="item" :label="item" :value="item"></el-option>
          </el-select>
        </div>
        <div class="condition" v-if="tagType == 'Custom'">
          <el-select size="small" filterable multiple collapse-tags @change="labelGroupChange" v-model="criteria.labelCategoryIDs" placeholder="标签分类">
            <el-option v-for="option in customLabelCategories" :key="option.id" :label="option.name" :value="option.id"></el-option>
          </el-select>
        </div>
        <div class="condition" v-if="tagType == 'Custom'">
          <el-select size="small" filterable multiple collapse-tags @change="labelSourceChange" v-model="criteria.labelSources" placeholder="创建方式">
            <el-option v-for="item in labelSources" :key="item.valuevalue" :label="item.label" :value="item.value"></el-option>
          </el-select>
        </div>
      </div>

      <div class="actions">
        <el-button v-if="tagType == 'Custom' && $commonJs._point('BI_F0022')" class="outline" size="small" round @click="redirectToBuild"
          ><i class="plusicon">+</i>新建自定义标签</el-button
        >
      </div>

      <div class="table">
        <el-table :key="1" v-if="tagType == 'Default'" :data="tableData" stripe border size="small">
          <el-table-column prop="id" label="标签ID" width="90"></el-table-column>
          <el-table-column prop="labelName" label="标签名称" max-width="200" min-width="160" align="left">
            <template slot-scope="scope">
              <div class="tag" :style="{ background: scope.row.color }" :title="scope.row.labelName">{{ scope.row.labelName }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="content" label="标签描述" max-width="300" min-width="200" align="left">
            <template slot-scope="scope">
              <span class="label_content">{{ scope.row.content }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="updateTime" label="标签定义更新时间" max-width="170" min-width="155"></el-table-column>
          <el-table-column prop="lastExecution" label="最后一次执行时间" max-width="170" min-width="155"></el-table-column>
          <el-table-column prop="stage" label="标签状态">
            <template slot-scope="scope">
              <span v-if="isSuccess(scope.row)">已更新</span>
              <span v-else-if="isFailure(scope.row)" class="tag_error">更新失败</span>
              <span v-else>更新中</span>
            </template>
          </el-table-column>
          <el-table-column prop="count" label="标签明细" fixed="right">
            <template slot-scope="scope" v-if="isSuccess(scope.row)">
              <span v-if="scope.row.count == 0 || !$commonJs._point('BI_F0021')">{{ scope.row.count }}</span>
              <el-button
                v-else-if="scope.row.count > 0 && $commonJs._point('BI_F0021')"
                type="text"
                size="medium"
                @click.native.prevent="onRedirectList(scope.row)"
                >{{ scope.row.count }}</el-button
              >
            </template>
          </el-table-column>
          <el-table-column v-if="$commonJs._point('BI_F0021')" label="操作" fixed="right">
            <template slot-scope="scope">
              <el-button type="text" v-if="scope.row.hasHistory" @click.native.prevent="onRedirectHistory(scope.row)" size="medium">查看历史数据 </el-button>
            </template>
          </el-table-column>
        </el-table>

        <el-table :key="2" v-if="tagType == 'CRM'" :data="tableData" stripe border>
          <el-table-column prop="value" label="标签名称" align="left">
            <template slot-scope="scope">
              <div class="tag" :style="{ background: scope.row.color }" :title="scope.row.labelName">{{ scope.row.labelName }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="desc" label="标签描述" align="left"></el-table-column>
          <el-table-column prop="actorName" label="标签对象" width="100"></el-table-column>
          <el-table-column prop="count" label="标签明细" width="100">
            <template slot-scope="scope">
              <el-button v-if="scope.row.count > 0 && $commonJs._point('BI_F0021')" type="text" size="medium" @click.native.prevent="onRedirectList(scope.row)">
                {{ scope.row.count }}
              </el-button>
              <span v-else>{{ scope.row.count }}</span>
            </template>
          </el-table-column>
        </el-table>

        <el-table :key="3" v-if="tagType == 'Custom'" :data="tableData" stripe border>
          <el-table-column prop="id" label="标签ID" width="90">
            <template slot-scope="scope">
              <el-button
                :disabled="scope.row.labelSource != 'Tag' && !scope.row.referer"
                v-if="$commonJs._point('BI_F0023')"
                type="text"
                size="medium"
                @click.native.prevent="onRedirect(scope.row)"
                >{{ scope.row.id }}</el-button
              >
              <span v-else>{{ scope.row.id }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="labelName" label="标签名称" :show-overflow-tooltip="true" width="220" align="left">
            <template slot-scope="scope">
              <div class="tag" :style="{ background: scope.row.color }">{{ scope.row.labelName }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="content" label="标签描述" align="left"></el-table-column>
          <el-table-column label="标签分类">
            <template slot-scope="scope">{{ getCustomLabelCategoryName(scope.row.labelCategoryID) }}</template>
          </el-table-column>
          <el-table-column prop="actorName" label="标签对象" width="100"></el-table-column>
          <el-table-column prop="labelSource" label="创建方式" width="120">
            <template slot-scope="scope">
              <div>{{ labelSources.find(x => x.value == scope.row.labelSource).label }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="updater" label="更新人" width="140"></el-table-column>
          <el-table-column prop="updateTime" label="标签定义更新时间" width="155"></el-table-column>
          <el-table-column prop="lastExecution" label="最后一次执行时间" width="155"></el-table-column>
          <el-table-column prop="stage" label="标签状态" width="100">
            <template slot-scope="scope">
              <span v-if="isSuccess(scope.row)">已更新</span>
              <span v-else-if="isFailure(scope.row)" class="tag_error">更新失败</span>
              <span v-else>更新中</span>
            </template>
          </el-table-column>
          <el-table-column prop="count" label="标签明细" fixed="right" width="100">
            <template slot-scope="scope" v-if="isSuccess(scope.row)">
              <span v-if="scope.row.count == 0 || !$commonJs._point('BI_F0021')">{{ scope.row.count }}</span>
              <el-button
                v-else-if="scope.row.count > 0 && $commonJs._point('BI_F0021')"
                type="text"
                size="medium"
                @click.native.prevent="onRedirectList(scope.row)"
                >{{ scope.row.count }}</el-button
              >
            </template>
          </el-table-column>
          <el-table-column v-if="$commonJs._point('BI_F0024')" label="操作" fixed="right" :width="210">
            <template slot-scope="scope">
              <el-button type="text" v-if="scope.row.hasHistory" @click.native.prevent="onRedirectHistory(scope.row)" size="medium">查看历史数据 </el-button>
              <el-button
                v-if="scope.row.labelSource == 'Tag' && $commonJs._point('BI_F0022')"
                type="text"
                @click.native.prevent="createCopy(scope.row)"
                size="medium"
                >创建副本
              </el-button>
              <el-button v-if="isSuccess(scope.row) || isFailure(scope.row)" type="text" size="medium" @click.native.prevent="onDelete(scope.row)">
                删除
              </el-button>
            </template>
          </el-table-column>
        </el-table>

        <el-pagination
          layout="total, sizes, prev, pager, next"
          :total="paging.availCnt"
          :page-size="paging.size"
          :page-sizes="paging.sizes"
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
import { getActors, getLabelBadges, getProjectLabels, getCustomLabels, getDefaultLabels, deleteLabel } from '@/api/bi'
import _ from 'lodash'
let TagType = {
  Default: 'Default',
  CRM: 'CRM',
  Custom: 'Custom',
}
export default {
  name: 'taglist',
  data() {
    return {
      actors: [],
      paging: {
        availCnt: 0,
        sizes: [10, 20, 50, 100],
        size: 0,
        index: 0,
      },
      timer: null,
      badges: [],
      tagType: '',
      criteria: {
        actors: [],
        keywords: '',
        labelGroupIDs: [],
        labelCategoryIDs: [],
        labelSources: [],
      },
      tableData: [],
      origionData: [],
      customLabelCategories: [],
      defaultLabelCategories: [],
      categoryColors: [],
      selectedCrmgroups: [],
      crmgroups: [],
      labelSources: [
        { label: '规则创建', value: 'Tag' },
        { label: '明细列表保存', value: 'List' },
        { label: 'Excel上传', value: 'Excel' },
      ],
    }
  },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
    }),
  },
  methods: {
    redirectToBuild() {
      this.$router.push({ path: `${BI_config.analysisProxy}/tag/buildcustom/custom/${this.$route.params.projectID}` })
    },

    isSuccess: function(row) {
      return row.labelStage == 'Success'
    },
    isFailure: function(row) {
      return row.labelStage == 'Failure'
    },
    getCustomLabelCategoryName: function(id) {
      var match = this.customLabelCategories.find(x => x.id == id)
      return match ? match.name : ''
    },

    async getProjectLabels() {
      let result = await getProjectLabels()
      this.origionData =
        result.data.map(x => {
          return {
            count: x.count,
            groupName: x.group,
            groupValue: x.value,
            nameCN: x.value,
            actor: x.actor,
            actorName: x.actorName,
            fullName: `${x.group}:${x.value}`,
          }
        }) || []
      this.projectLabelsPaging()
      this.getCrmgroups()
    },

    getCrmgroups() {
      let options = new Set()
      this.origionData.forEach(x => {
        let strs = x.nameCN.split('：')
        if (strs.length > 0) {
          let value = `${x.groupName}:${strs[0]}`
          !options.has(value) && options.add(value)
        }
      })
      this.crmgroups.push(...options)
    },

    crmgroupChange() {
      this.projectLabelsPaging()
    },

    projectLabelsPaging() {
      let list = _.cloneDeep(this.origionData)
      let keywords = this.criteria.keywords || ''
      keywords = keywords.replace('CRM:', '')
      if (keywords) {
        list = list.filter(x => x.groupValue.includes(keywords))
      }
      if (this.selectedCrmgroups.length > 0) {
        list = list.filter(x => this.selectedCrmgroups.some(y => x.fullName.startsWith(y)))
      }
      if (this.criteria.actors.length > 0) {
        list = list.filter(x => this.criteria.actors.includes(x.actor))
      }

      this.paging.availCnt = list.length
      this.tableData = list.slice(this.paging.index * this.paging.size, (this.paging.index + 1) * this.paging.size)
      this.tableData.forEach(x => {
        x.color = '#dcb959'
        x.labelName = `${x.groupName}:${x.groupValue}`
      })
    },

    async getDefaultLabels(loading = true) {
      if (this.timer) clearTimeout(this.timer)
      let result = await getDefaultLabels(loading)
      let { categories, list } = result.data
      this.defaultLabelCategories = categories

      let categoryColors = _.uniq(list.map(x => x.labelCategoryID)).map(x => ({ ID: x, color: '' }))
      let colors = ['#84C085', '#F0B17E ', '#6EC4B9', '#DCB959', '#A9C66E', '#B2A9E9', '#79A6E2', '#78C5E2']
      for (var i = 0; i < categoryColors.length; i++) {
        categoryColors[i].color = colors[i % colors.length]
      }
      this.categoryColors = categoryColors

      list.forEach(x => {
        x.labelName = x.groupName == x.groupValue ? x.groupValue : x.groupName + ':' + x.groupValue
      })
      this.origionData = list || []
      this.defaultLabelsPaging()
    },

    defaultLabelsPaging() {
      if (this.timer) clearTimeout(this.timer)
      let list = _.cloneDeep(this.origionData)
      if (this.criteria.keywords) {
        list = list.filter(
          x =>
            (x.labelName && x.labelName.includes(this.criteria.keywords)) ||
            (x.content && x.content.includes(this.criteria.keywords)) ||
            (x.updater && x.updater.includes(this.criteria.keywords)) ||
            x.id == this.criteria.keywords
        )
      }
      if (this.criteria.labelGroupIDs.length > 0) {
        list = list.filter(x => this.criteria.labelGroupIDs.includes(x.labelGroupID))
      }
      this.paging.availCnt = list.length
      this.tableData = list.slice(this.paging.index * this.paging.size, (this.paging.index + 1) * this.paging.size)
      this.tableData.forEach(item => {
        let category = this.categoryColors.find(t => t.ID == item.labelCategoryID)
        item.color = category.color
      })
      if (this.tableData.some(x => x.count == 0 && x.labelStage != 'Failure' && x.labelStage != 'Success')) {
        this.timer = setTimeout(async () => {
          await this.getDefaultLabels(false)
        }, 1000 * 10)
      }
    },

    async getCustomLabels(loading = true) {
      if (this.timer) clearTimeout(this.timer)
      this.criteria.paging = { index: this.paging.index, size: this.paging.size }
      let result = await getCustomLabels(this.criteria, loading)
      let { categories, list, paging } = result.data
      this.customLabelCategories = categories

      let categoryColors = _.uniq(list.map(x => x.labelCategoryID)).map(x => ({ ID: x, color: '' }))
      let colors = ['#84C085', '#F0B17E ', '#6EC4B9', '#DCB959', '#A9C66E', '#B2A9E9', '#79A6E2', '#78C5E2']
      for (var i = 0; i < categoryColors.length; i++) {
        categoryColors[i].color = colors[i % colors.length]
      }
      this.categoryColors = categoryColors

      list.forEach(x => {
        x.labelName = x.groupName == x.groupValue ? x.groupValue : x.groupName + ':' + x.groupValue
        let category = this.categoryColors.find(t => t.ID == x.labelCategoryID)
        x.color = category.color
      })
      this.tableData = list
      this.paging.availCnt = paging.availCnt
      if (list.some(x => x.count == 0 && x.labelStage != 'Failure' && x.labelStage != 'Success')) {
        this.timer = setTimeout(async () => {
          await this.getCustomLabels(false)
        }, 1000 * 10)
      }
    },

    async getList() {
      this.criteria.actors = []
      this.criteria.keywords = null
      this.criteria.labelGroupIDs = []
      this.criteria.labelCategoryIDs = []
      this.paging.index = 0
      this.paging.availCnt = 0
      this.paging.size = this.paging.sizes[0]
      this.tableData = []
      this.origionData = []
      this.crmgroups = []
      this.selectedCrmgroups = []
      if (this.tagType == TagType.CRM) {
        await this.getProjectLabels()
      }
      if (this.tagType == TagType.Default) {
        await this.getDefaultLabels()
      }
      if (this.tagType == TagType.Custom) {
        await this.getCustomLabels()
      }
    },

    async getBadges() {
      let result = await getLabelBadges()
      let tagTyes = Object.values(TagType)
      this.badges = _.sortBy(result.data, item => tagTyes.findIndex(t => t == item.category))
    },

    async getActors() {
      let actors = ['user', 'shop']
      let result = await getActors()
      this.actors = result.data.filter(x => actors.includes(x.code))
    },

    onRedirectList(row) {
      let query = {
        group: row.groupName,
        value: row.groupValue,
        tagName: row.nameCN,
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/tag/entityList/${this.$route.params.projectID}/${row.actor}`,
        hash: this.$commonJs.setUrl(query),
      })
      window.open(routes.href)
    },

    onRedirectHistory(row) {
      let query = {
        actor: row.actor,
        actorName: row.actorName,
        groupValue: row.groupValue,
        groupName: row.groupName,
        tagName: row.nameCN,
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/tag/history/${this.$route.params.projectID}/${row.id}`,
        hash: this.$commonJs.setUrl(query),
      })
      window.open(routes.href)
    },
    createCopy(row) {
      if (row.labelStage == 'Executing') {
        this.$alert('标签正在更新中，请稍后再试~ ', '提示', {
          confirmButtonText: '确定',
        })
        return
      }

      if (row.labelSource == 'List') window.open(row.referer)
      if (row.labelSource == 'Tag') {
        this.$router.push({ path: `${BI_config.analysisProxy}/tag/buildcustom/custom/${this.$route.params.projectID}/${row.id}`, query: { iscopy: true } })
      }
    },

    async pageData() {
      if (this.tagType == TagType.CRM) {
        this.projectLabelsPaging()
      }
      if (this.tagType == TagType.Default) {
        this.defaultLabelsPaging()
      }
      if (this.tagType == TagType.Custom) {
        await this.getCustomLabels()
      }
    },

    actorChange() {
      this.paging.index = 0
      this.pageData()
    },

    labelGroupChange() {
      this.paging.index = 0
      this.pageData()
    },

    labelSourceChange() {
      this.paging.index = 0
      this.pageData()
    },

    onDelete(row) {
      this.$confirm(`即将删除自定义标签 ${row.labelName}, 是否继续?`, '确认', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        await deleteLabel(row.id)
        this.$message.success('删除成功')
        this.getBadges()
        this.getList()
      })
    },

    onRedirect(row) {
      if (row.labelStage == 'Executing') {
        this.$alert('标签正在更新中，请稍后再试~ ', '提示', {
          confirmButtonText: '确定',
        })
        return
      }

      if (row.labelSource == 'List') window.open(row.referer)
      if (row.labelSource == 'Tag') this.$router.push({ path: `${BI_config.analysisProxy}/tag/buildcustom/custom/${this.$route.params.projectID}/${row.id}` })
    },

    onTabChanged(tab) {
      this.tagType = tab.name !== '企微' ? tab.name : 'CRM'
      this.getList()
      this.$router.push({ path: `${BI_config.analysisProxy}/tag/list/${this.$route.params.projectID}/${this.tagType}` })

      this.$trackView({ system: 'BI', module: '标签管理', pageName: '标签列表_' + tab.label, path: this.$route.path })
    },

    onSizeChanged(size) {
      this.paging.size = size
      this.pageData()
    },

    onPageChanged(page) {
      this.paging.index = page - 1
      this.pageData()
    },

    onInput: _.debounce(function() {
      this.paging.index = 0
      this.pageData()
    }, 1000),
  },
  async created() {
    this.paging.size = this.paging.sizes[0]
    this.getActors()
    await this.getBadges()
    this.tagType = this.$route.params.tagType || this.badges[0].category
    const tab = this.badges.find(x => x.category == this.tagType)
    this.onTabChanged({ name: tab.category, label: tab.name })
  },
  beforeDestroy() {
    if (this.timer) clearTimeout(this.timer)
  },
}
</script>

<style lang="scss" scoped>
.home {
  width: calc(100% - 40px) !important;
  position: relative;
  margin: 0 20px;

  .body {
    background: #fff;
    margin-bottom: 20px;
    padding: 60px 20px 20px;
    z-index: 222;
    border-top: 1px solid #e8ecf6;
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
