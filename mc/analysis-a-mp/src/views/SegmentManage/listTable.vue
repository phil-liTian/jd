<template>
  <div class="label-table">
    <div class="conditions">
      <div class="condition">
        <el-input size="small" clearable placeholder="请输入关键字" prefix-icon="el-icon-search" v-model="criteria.keywords" @input="onInput"></el-input>
        <div class="condition">
          <el-select v-model="criteria.source" size="small" clearable placeholder="创建方式" @change="pageData">
            <el-option v-for="option in labelSourcesOptions" :key="option.value" :label="option.label" :value="option.value"></el-option>
          </el-select>
        </div>
        <div class="condition">
          <el-select v-model="criteria.triggerMode" size="small" clearable placeholder="更新方式" @change="filterList">
            <el-option v-for="option in triggerModeOptions" :key="option.value" :label="option.label" :value="option.value"></el-option>
          </el-select>
        </div>
      </div>
      <div class="actions">
        <el-button slot="reference" v-if="$commonJs._point('BI_F1001')" class="outline" size="mini" round @click="add">
          <i class="plusicon">+</i>创建分群
        </el-button>
      </div>
    </div>
    <div class="table">
      <el-table :data="showTableData" :max-height="maxHeight" stripe border size="mini" style="width: 100%;">
        <el-table-column prop="id" label="分群ID" width="90">
          <template slot-scope="scope">
            <el-button
              v-if="$commonJs._point('BI_F1002') && ['Rule', 'MA'].includes(scope.row.source)"
              type="text"
              size="medium"
              @click.native.prevent="onRedirect(scope.row)"
            >
              {{ scope.row.id }}
            </el-button>
            <span v-else>{{ scope.row.id }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="name" label="名称" align="left" width="300" />

        <el-table-column prop="source" label="创建方式" width="120">
          <template slot-scope="scope">
            <div>{{ labelSources[scope.row.source] }}</div>
          </template>
        </el-table-column>
        <el-table-column label="更新方式" width="100">
          <template slot-scope="scope">
            <div>{{ updateModes[scope.row.triggerRule.triggerMode] || '例行' }}</div>
          </template>
        </el-table-column>
        <el-table-column prop="lastExecution" label="最后一次执行时间" max-width="180" min-width="160"></el-table-column>
        <el-table-column prop="updater" label="更新人" max-width="170" min-width="120"></el-table-column>
        <el-table-column prop="updateTime" label="更新时间" max-width="180" min-width="160"></el-table-column>
        <el-table-column prop="stage" label="更新状态" fixed="right">
          <template slot-scope="scope">
            <span v-if="scope.row.stage === 'Success'">已更新</span>
            <span v-if="scope.row.stage === 'Failure'" style="color: #DD4A3A">更新失败</span>
            <span v-if="['Pending', 'Executing'].includes(scope.row.stage)">更新中</span>
          </template>
        </el-table-column>
        <el-table-column :label="labelNumName" fixed="right" width="115">
          <template slot-scope="scope" v-if="scope.row.stage == 'Success' && scope.row.executionResult">
            <span v-if="scope.row.executionResult.count == 0 || !$commonJs._point('BI_F0021')">{{ scope.row.executionResult.count }}</span>
            <el-popover
              v-else-if="scope.row.executionResult.count > 0 && $commonJs._point('BI_F0021') && ($commonJs._point('BI_F1005') || $commonJs._point('BI_F1006'))"
              placement="right"
              width="180"
              trigger="click"
            >
              <ul class="detail-btns">
                <li v-if="$commonJs._point('BI_F1005')" @click="onRedirectList(scope.row)">查看用户明细</li>
                <li v-if="$commonJs._point('BI_F1006')" @click="onRedirectionInsight(scope.row)">查看用户画像</li>
              </ul>
              <el-button slot="reference" type="text" size="medium">
                {{ scope.row.executionResult.count }}
              </el-button>
            </el-popover>
            <span v-else>{{ scope.row.executionResult.count }}</span>
          </template>
        </el-table-column>
        <el-table-column label="覆盖率" fixed="right" width="100">
          <template slot="header" slot-scope="scope">
            <span style="display: flex;align-items: center;">
              <span>覆盖率</span>
              <el-popover popper-class="wenhao-pop" placement="top-start" title="" width="500" trigger="click">
                <div>
                  <p>若分群主体是 " 用户 " ，则 “ 覆盖率 “ = 分群覆盖的用户数 / 项目总用户数</p>
                </div>
                <i class="wenhao iconfont iconwenhao4" slot="reference" style="margin-left: 5px;margin-right: 0;font-size: 14px;cursor: pointer;"></i>
              </el-popover>
            </span>
          </template>
          <template slot-scope="scope">
            <span v-if="scope.row.executionResult">{{ (scope.row.executionResult.coverage * 100).toFixed(2) }}%</span>
          </template>
        </el-table-column>
        <el-table-column label="操作" fixed="right" width="250">
          <template slot-scope="scope">
            <el-button v-if="$commonJs._point('BI_F1007') && scope.row.source != 'List'" type="text" size="medium" @click.native.prevent="toDetail(scope.row)">
              分群详情
            </el-button>
            <el-button
              v-if="scope.row.source == 'Rule' && scope.row.triggerRule.triggerMode == 'immediate'"
              type="text"
              size="medium"
              @click.native.prevent="update(scope.row)"
            >
              更新
            </el-button>
            <el-button
              v-if="$commonJs._point('BI_F1004') && scope.row.source != 'List' && scope.row.source != 'MA'"
              type="text"
              @click.native.prevent="createCopy(scope.row)"
              size="medium"
            >
              创建副本
            </el-button>
            <el-button
              v-if="$commonJs._point('BI_F1003') && (scope.row.stage == 'Success' || scope.row.stage == 'Failure') && scope.row.source != 'MA'"
              type="text"
              size="medium"
              @click.native.prevent="onDelete(scope.row)"
            >
              删除
            </el-button>
          </template>
        </el-table-column>
      </el-table>
    </div>
    <el-pagination
      layout="total, sizes, prev, pager, next"
      :total="paging.availCnt"
      :page-size="paging.size"
      :page-sizes="[10, 20, 50, 100]"
      :current-page="paging.index + 1"
      @size-change="onSizeChanged"
      @current-change="onPageChanged"
    ></el-pagination>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import BI_config from '@/utils/config'
import { postCdpSegmentList, deleteCdpSegment, postCdpSegmentMirrorList, postCdpSegmentQueue, postCdpSegment } from '@/api/cdpapi'

export default {
  name: 'labeltable',
  props: ['actorsList'],
  data() {
    return {
      tableData: [],
      showTableData: [],
      paging: {
        availCnt: 0,
        size: 10,
        index: 0,
      },
      criteria: {
        keywords: '',
        triggerMode: '',
        source: '',
      },
      labelDicts: {},
      categoryColors: [],
      labelSourcesOptions: [
        { label: '规则创建分群', value: 'Rule' },
        { label: '直接保存为分群', value: 'List' },
        { label: 'MA加入分群', value: 'MA' },
      ],

      triggerModeOptions: [
        { label: '手动', value: 'immediate' },
        { label: '例行', value: 'regular' },
      ],
      updateModesOptions: [
        { label: '手动', value: 'immediate' },
        { label: '每日', value: 'day' },
        { label: '每周', value: 'week' },
        { label: '每月', value: 'month' },
        { label: '每年', value: 'year' },
      ],
      labelSources: {
        Rule: '规则创建分群',
        List: '直接保存为分群',
        MA: 'MA加入分群',
      },
      updateModes: {
        immediate: '手动',
        day: '每日',
        week: '每周',
        month: '每月',
        year: '每年',
      },

      maxHeight: 0,
    }
  },
  async created() {},
  computed: {
    ...mapState({
      labelLeftTree: state => state.labelLeftTree,
    }),
    actorCode: function() {
      return this.$route.query.actorCode
    },
    labelNumName: function() {
      const finditem = this.actorsList && this.actorsList.find(x => x.code == this.$route.query.actorCode)
      return (finditem && finditem.name + '数') || ''
    },
  },
  methods: {
    add() {
      this.$router.push({ path: `${BI_config.analysisProxy}/segmentManage/build/${this.$route.params.projectID}` })
    },
    init() {
      this.pageData()
    },
    async pageData() {
      const param = {
        ...this.criteria,
        actor: this.$route.query.actorCode,
        paging: { index: this.paging.index, size: this.paging.size },
      }
      const result = await postCdpSegmentList(param)
      let { list, paging } = result.data
      this.paging = paging
      this.getCustomTags(list, true)
      this.initHeight()
    },
    getCustomTags(list, isCustom) {
      let categoryColors = _.uniq(list.map(x => x.labelCategoryID)).map(x => ({ ID: x, color: '' }))
      let colors = ['#84C085', '#F0B17E', '#6EC4B9', '#DCB959', '#A9C66E', '#B2A9E9', '#79A6E2', '#78C5E2']
      for (var i = 0; i < categoryColors.length; i++) {
        categoryColors[i].color = colors[i % colors.length]
      }
      this.categoryColors = categoryColors
      if (isCustom) {
        this.tableData = list.map(x => {
          x.labelName = x.groupName == x.groupValue ? x.groupValue : x.groupName + ':' + x.groupValue
          let category = this.categoryColors.find(t => t.ID == x.labelCategoryID)
          x.color = category.color
          return x
        })
      } else {
        this.tableData = list
          .filter((x, i) => {
            return i >= this.paging.index * this.paging.size && i < (this.paging.index + 1) * this.paging.size
          })
          .map(x => {
            x.labelName = x.groupName == x.groupValue ? x.groupValue : x.groupName + ':' + x.groupValue
            let category = this.categoryColors.find(t => t.ID == x.labelCategoryID)
            x.color = category.color
            return x
          })
      }
      this.showTableData = _.cloneDeep(this.tableData)
    },
    filterList() {
      this.pageData()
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

    async onRedirect(row) {
      // if (row.stage == 'Executing') {
      //   this.$alert('标签正在更新中，请稍后再试~ ', '提示', {
      //     confirmButtonText: '确定',
      //   })
      //   return
      // }
      if (row.source == 'List') window.open(`${row.referer}?projectID=${this.$route.query.projectID}`)
      let tagquery = ''
      if (row.isGroupLabel) {
        tagquery = {
          isGroupLabel: true,
        }
      }
      if (row.source == 'Rule')
        this.$router.push({ path: `${BI_config.analysisProxy}/segmentManage/build/${this.$route.params.projectID}/${row.id}`, query: { ...tagquery } })
    },
    async onRedirectList(row) {
      let query = {
        id: row.id,
        reference: 'cdp_segment',
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/cdp/entityList/${this.$route.params.projectID}/${this.$route.query.actorCode}`,
        hash: this.$commonJs.setUrl(query),
        query: { projectID: this.$route.query.projectID },
      })
      window.open(routes.href)
    },
    onRedirectionInsight(row) {
      let query = {
        name: '',
        reference: 'cdp_segment',
        actor: 'user',
        rule: {
          id: row.id,
        },
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/insight/detail/${this.$route.params.projectID}`,
        hash: this.$commonJs.setUrl(query),
        query: { projectID: this.$route.query.projectID },
      })
      window.open(routes.href)
    },
    toDetail(row) {
      this.$router.push({
        path: `${BI_config.analysisProxy}/segmentManage/detail/${this.$route.params.projectID}/${row.id}`,
        query: { projectID: this.$route.query.projectID },
      })
    },
    update(row) {
      this.$confirm(`是否更新${row.name}?`, '提示', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确 定',
        cancelButtonText: '取 消',
        type: 'warning',
      }).then(async () => {
        await postCdpSegmentQueue(row.id)
        this.$message.success('更新成功')
        this.pageData()
      })
    },
    async createCopy(row) {
      if (row.stage == 'Executing') {
        this.$alert('标签正在更新中，请稍后再试~ ', '提示', {
          confirmButtonText: '确定',
        })
        return
      }

      if (row.source == 'List') window.open(`${row.referer}?projectID=${this.$route.query.projectID}`)
      let tagquery = ''
      if (row.isGroupLabel) {
        tagquery = {
          isGroupLabel: true,
        }
      }
      if (row.source == 'Tag') {
        this.$router.push({
          path: `${BI_config.analysisProxy}/tag/buildcustom/custom/${this.$route.params.projectID}/${row.id}`,
          query: { iscopy: true, ...tagquery },
        })
      }

      this.$confirm(`是否确定创建副本?`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
        closeOnClickModal: false,
        customClass: 'theme_message',
      }).then(async () => {
        const randomCode = this.generateRandomCode()
        const param = {
          name: row.name + '的副本' + randomCode,
          content: row.content,
          actor: row.actor,
          definition: JSON.parse(row.definition),
          source: row.source,
          triggerRule: row.triggerRule,
        }
        postCdpSegment(param).then(v => {
          this.$message({
            message: '已成功创建副本到当前卡片列表',
            type: 'success',
          })
          // this.pageData()
          this.pollSegmentStatus()
        })
      })
    },
    async onDelete(row) {
      this.$confirm(`删除可能会影响当前分群相关的卡片、营销计划，是否继续删除?`, '提示', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确 定',
        cancelButtonText: '取 消',
        type: 'warning',
      }).then(async () => {
        await deleteCdpSegment(row.id)
        this.$message.success('删除成功')
        this.pollSegmentStatus()
      })
    },
    generateRandomCode() {
      const letters = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz'
      let randomLetters = ''
      for (let i = 0; i < 2; i++) {
        const randomIndex = Math.floor(Math.random() * letters.length)
        randomLetters += letters[randomIndex]
      }
      return randomLetters
    },

    async pollSegmentStatus() {
      const pollInterval = 1000 // 1秒
      const maxAttempts = 10 // 最大尝试次数，防止无限循环

      const poll = async (attempt = 0) => {
        if (attempt >= maxAttempts) {
          return
        }

        const result = await postCdpSegmentList({
          ...this.criteria,
          actor: this.$route.query.actorCode,
          paging: { index: this.paging.index, size: this.paging.size },
        })

        const { list } = result.data
        const hasNonSuccessStage = list.some(item => ['Pending', 'Executing'].includes(item.stage))
        if (hasNonSuccessStage) {
          setTimeout(() => poll(attempt + 1), pollInterval)
        } else {
          this.pageData()
        }
      }

      poll()
    },

    initHeight() {
      let height = document.documentElement.clientHeight
      this.maxHeight = height - 300
    },
  },
  mounted() {
    this.init()
    const _this = this
    window.onresize = function() {
      _this.initHeight()
    }
  },
  destroyed() {},
}
</script>

<style lang="scss" scoped>
.label-table {
  width: 100%;
}
.conditions {
  display: flex;
  margin-bottom: 15px;
  justify-content: space-between;
  .condition {
    display: flex;
    align-items: center;
    .el-input,
    .el-select {
      margin-right: 15px;
      width: 150px;
    }
  }
}
.add-tags {
  li {
    line-height: 28px;
    cursor: pointer;
    &:hover {
      @include high_color1($highcolor-cheng);
    }
  }
}

.el-pagination {
  margin-top: 15px;
}
::v-deep .el-table {
  thead {
    th {
      .cell {
        color: #244159;
        font-weight: normal;
      }
    }
  }
  tbody {
    tr td .cell {
      flex-wrap: wrap;
      line-height: 40px;
    }
  }
  .el-button {
    padding: 0;
  }
  .tag_stageing {
    color: #84c085;
  }
  .tag_error {
    color: red;
  }
  .tag {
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
}
</style>

<style lang="scss">
.el-popper {
  .detail-btns {
    li {
      line-height: 26px;
      cursor: pointer;
      &:hover {
        @include high_color1($highcolor-cheng);
      }
    }
  }
}
</style>
