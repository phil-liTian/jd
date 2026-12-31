<template>
  <div class="label-table">
    <div class="conditions">
      <div class="condition">
        <el-input size="small" clearable placeholder="请输入关键字" prefix-icon="el-icon-search" v-model="criteria.keywords" @input="onInput"></el-input>
        <div class="condition" v-if="labelInfo.code == 'Custom'">
          <el-select v-model="criteria.labelSources" multiple collapse-tags size="small" clearable placeholder="创建方式" @change="pageData">
            <el-option v-for="option in labelSourcesOptions" :key="option.value" :label="option.label" :value="option.value"></el-option>
          </el-select>
        </div>
        <div class="condition" v-if="['Default'].includes(labelInfo.code)">
          <el-select v-model="criteria.updateMode" size="small" clearable placeholder="更新方式" @change="filterList">
            <el-option v-for="option in updateModesOptions" :key="option.value" :label="option.label" :value="option.value"></el-option>
          </el-select>
        </div>
        <div class="condition" v-if="labelInfo.code == 'Custom'">
          <el-select v-model="criteria.updateMode" size="small" clearable placeholder="更新方式" @change="pageData">
            <el-option v-for="option in updateModesOptions" :key="option.value" :label="option.label" :value="option.value"></el-option>
          </el-select>
          <el-select v-model="criteria.isGroupLabel" size="small" clearable placeholder="标签属性" @change="pageData">
            <el-option label="集团标签" :value="true"></el-option>
            <el-option label="项目标签" :value="false"></el-option>
          </el-select>
        </div>
      </div>
      <div class="actions">
        <div class="add-tags" v-if="labelInfo.code == 'Custom' && $commonJs._point('BI_F0022')">
          <el-button class="outline" size="mini" round @click="createMethod(false)"> <i class="plusicon">+</i>项目标签 </el-button>
          <el-button class="outline" size="mini" round @click="createMethod(true)"> <i class="plusicon">+</i>集团标签 </el-button>
        </div>
        <!-- <el-popover placement="bottom" width="100" trigger="click" :close-delay="0">
          <ul class="add-tags">
            <li @click="redirectToBuild(false)">项目标签</li>
            <li @click="redirectToBuild(true)">集团标签</li>
          </ul>
          <el-button slot="reference" v-if="labelInfo.code == 'Custom' && $commonJs._point('BI_F0022')" class="outline" size="mini" round>
            <i class="plusicon">+</i>自定义标签
          </el-button>
        </el-popover> -->
      </div>
    </div>
    <div class="table">
      <el-table :data="showTableData" :max-height="maxHeight" stripe border size="mini" style="width: 100%;">
        <el-table-column v-if="['Default', 'Custom'].includes(labelInfo.code)" prop="id" label="标签ID" width="90">
          <template slot-scope="scope">
            <el-button
              :disabled="!['Tag', 'Custom', 'Basic', 'FL', 'Preference', 'Rfm'].includes(scope.row.labelSource) && !scope.row.referer"
              v-if="$commonJs._point('BI_F0023') && labelInfo.code != 'Default'"
              type="text"
              size="medium"
              @click.native.prevent="onRedirect(scope.row)"
            >
              {{ scope.row.id }}
            </el-button>
            <span v-else>{{ scope.row.id }}</span>
          </template>
        </el-table-column>
        <el-table-column v-if="['ThirdParty'].includes(labelInfo.code)" prop="value" label="标签名称" align="left" width="300">
          <template slot-scope="scope">
            <div class="tag" :style="{ background: scope.row.color }" :title="scope.row.value">{{ scope.row.value }}</div>
          </template>
        </el-table-column>
        <el-table-column v-if="['Default', 'Custom'].includes(labelInfo.code)" prop="labelName" label="标签名称" max-width="220" min-width="180" align="left">
          <template slot-scope="scope">
            <div
              class="tag"
              style="display: inline-block;"
              :style="{ background: scope.row.color, 'max-width': scope.row.content ? 'calc(100% - 30px)' : '' }"
              :title="scope.row.labelName"
            >
              {{ scope.row.labelName }}
            </div>
            <el-popover v-if="scope.row.content" popper-class="wenhao-pop" placement="top-start" title="" width="300" trigger="click">
              {{ scope.row.content }}
              <i class="wenhao iconfont iconwenhao4" slot="reference" style="margin-top: 5px;margin-left: 5px;font-size: 14px;cursor: pointer;"></i>
            </el-popover>
          </template>
        </el-table-column>

        <el-table-column v-if="['ThirdParty'].includes(labelInfo.code)" prop="labelCategoryID" label="标签分类" max-width="200" min-width="100" align="left">
          <template slot-scope="scope">
            <span>{{ scope.row.group }}</span>
          </template>
        </el-table-column>
        <el-table-column v-if="['Default', 'Custom'].includes(labelInfo.code)" prop="labelCategoryID" label="标签分类" min-width="220" align="left">
          <template slot-scope="scope">
            <div v-for="(t, tidx) in labelDicts[labelInfo.code][scope.row.labelCategoryID]">
              <span v-if="tidx > 0" style="white-space:nowrap">{{ t }}</span>
              <span v-if="tidx > 0 && tidx < labelDicts[labelInfo.code][scope.row.labelCategoryID].length - 1">/ </span>
            </div>
          </template>
        </el-table-column>
        <el-table-column prop="isGroupLabel" label="标签属性" max-width="200" width="100" align="left">
          <template slot-scope="scope">
            <div>{{ scope.row.isGroupLabel ? '集团标签' : '项目标签' }}</div>
          </template>
        </el-table-column>
        <el-table-column prop="labelSource" label="创建方式" width="120">
          <template slot-scope="scope">
            <div>{{ labelSources[scope.row.labelSource] || (labelInfo.code == 'Default' && '规则创建') || '手动打标' }}</div>
          </template>
        </el-table-column>
        <el-table-column prop="updateMode" label="更新方式" width="100">
          <template slot-scope="scope">
            <div>{{ updateModes[scope.row.updateMode] || '手动' }}</div>
          </template>
        </el-table-column>
        <el-table-column
          v-if="['Default', 'Custom'].includes(labelInfo.code)"
          prop="lastExecution"
          label="最后一次执行时间"
          max-width="170"
          min-width="155"
        ></el-table-column>
        <el-table-column
          v-if="['Default', 'Custom'].includes(labelInfo.code)"
          prop="updateTime"
          label="标签定义更新时间"
          max-width="170"
          min-width="155"
        ></el-table-column>
        <el-table-column v-if="['Custom'].includes(labelInfo.code)" prop="updater" label="更新人" max-width="170" min-width="120"></el-table-column>
        <el-table-column v-if="['Default', 'Custom'].includes(labelInfo.code)" prop="labelStage" label="标签状态" fixed="right">
          <template slot-scope="scope">
            <span v-if="scope.row.labelStage == 'Success'">已更新</span>
            <span v-else-if="scope.row.labelStage == 'Failure'" class="tag_error">更新失败</span>
            <span v-else class="tag_stageing">更新中</span>
          </template>
        </el-table-column>
        <el-table-column prop="usageRate" label="使用率" fixed="right" width="100">
          <template slot="header" slot-scope="scope">
            <span style="display: flex;align-items: center;">
              <span>使用率</span>
              <el-popover popper-class="wenhao-pop" placement="top-start" title="" width="500" trigger="click">
                <div>
                  <p>“使用率” = 标签使用次数 / 所有标签使用次数</p>
                  <p>“标签使用次数” 即当前标签在 BI 卡片 以及 MA 营销计划中的使用次数</p>
                </div>
                <i
                  class="wenhao iconfont iconwenhao4"
                  slot="reference"
                  style="margin-left: 5px;margin-right: 0;font-size: 14px;cursor: pointer;"
                ></i> </el-popover
            ></span>
          </template>
          <template slot-scope="scope">
            <span>{{ (scope.row.usageRate * 100).toFixed(2) }}%</span>
          </template>
        </el-table-column>
        <el-table-column prop="usageRate" label="覆盖率" fixed="right" width="100">
          <template slot="header" slot-scope="scope">
            <span style="display: flex;align-items: center;">
              <span>覆盖率</span>
              <el-popover popper-class="wenhao-pop" placement="top-start" title="" width="500" trigger="click">
                <div>
                  <p>标签对象如果是 "用户" ，则 “覆盖率” = 标签用户数 / 项目总用户数</p>
                </div>
                <i class="wenhao iconfont iconwenhao4" slot="reference" style="margin-left: 5px;margin-right: 0;font-size: 14px;cursor: pointer;"></i>
              </el-popover>
            </span>
          </template>
          <template slot-scope="scope">
            <span>{{ (scope.row.userCoverage * 100).toFixed(2) }}%</span>
          </template>
        </el-table-column>
        <el-table-column prop="count" :label="labelNumName" fixed="right" width="115">
          <template slot-scope="scope" v-if="scope.row.labelStage == 'Success' || ['ThirdParty'].includes(labelInfo.code)">
            <el-popover v-if="scope.row.count > 0 && $commonJs._point('BI_F0021')" placement="right" width="180" trigger="click">
              <ul class="detail-btns">
                <li v-if="$commonJs._point('BI_F1005')" @click="onRedirectList(scope.row)">查看用户明细</li>
                <li v-if="$commonJs._point('BI_F1006')" @click="onRedirectionInsight(scope.row)">查看用户画像</li>
              </ul>
              <el-button slot="reference" type="text" size="medium"> {{ scope.row.count }} </el-button>
            </el-popover>
            <span v-else>
              {{ scope.row.count }}
            </span>
          </template>
        </el-table-column>
        <el-table-column
          v-if="(['Default'].includes(labelInfo.code) && $commonJs._point('BI_F0021')) || (['Custom'].includes(labelInfo.code) && $commonJs._point('BI_F0024'))"
          label="操作"
          fixed="right"
          width="190"
        >
          <template slot-scope="scope">
            <el-button type="text" @click.native.prevent="onRedirectDetail(scope.row)" size="medium">标签详情</el-button>
            <!-- <el-button type="text" v-if="scope.row.hasHistory" @click.native.prevent="onRedirectHistory(scope.row)" size="medium">查看历史数据</el-button> -->
            <el-button
              v-if="
                ['Tag', 'Custom', 'Basic', 'FL', 'Preference', 'Rfm'].includes(scope.row.labelSource) &&
                  $commonJs._point('BI_F0022') &&
                  labelInfo.code != 'Default'
              "
              type="text"
              @click.native.prevent="createCopy(scope.row)"
              size="medium"
              >创建副本
            </el-button>
            <el-button
              v-if="(scope.row.labelStage == 'Success' || scope.row.labelStage == 'Failure') && labelInfo.code != 'Default'"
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

    <!-- 标签模型 -->
    <el-dialog class=" thmemBottomMenu" title="标签模型" :visible.sync="createMethodVisible">
      <labelCreateMethod ref="labelcreatemethodRef" />
      <div class="dialog-footer">
        <el-button class="cancel" size="small" @click="createMethodVisible = false">取 消</el-button>
        <el-button type="primary" size="small" @click="redirectToBuild">下一步</el-button>
      </div>
    </el-dialog>

    <!-- 标签详情 -->
    <el-drawer
      title="标签详情"
      custom-class="tag-detail-drawer"
      :visible.sync="tagDetailDrawer"
      direction="rtl"
      :modal-append-to-body="true"
      size="80%"
      @close="tagDetailInfo = ''"
    >
      <tagDetail
        v-if="tagDetailDrawer && tagDetailInfo"
        :key="tagDetailInfo.id"
        :propinfo="tagDetailInfo"
        :labelInfo="labelInfo"
        :labelDicts="labelDicts"
        :labelSources="labelSources"
      />
    </el-drawer>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import BI_config from '@/utils/config'
import labelCreateMethod from './labelCreateMethod.vue'
import tagDetail from '@/views/Tag/detail/index.vue'
import { deleteLabel, putTagCategory, deleteTagCategory, getDefaultCategorySummaries } from '@/api/bi'
import {
  postFeature,
  getThirdPartyTags,
  getDefaultTags,
  getV3DefaultCategoryBadge,
  getValidateProjectAccess,
  getValidateEventAccess,
  getIsActive,
} from '@/api/tagtree'

export default {
  name: 'labeltable',
  props: ['actorsList', 'labelInfo'],
  components: { labelCreateMethod, tagDetail },
  data() {
    return {
      copyTableData: [],
      showTableData: [],
      paging: {
        availCnt: 0,
        size: 20,
        index: 0,
      },
      criteria: {
        keywords: '',
        updateMode: '',
        labelSources: [],
        isGroupLabel: '',
      },
      labelDicts: {},
      categoryColors: [],
      labelSourcesOptions: [
        { label: '规则创建', value: 'Tag' },
        { label: '明细列表保存', value: 'List' },
        { label: 'Excel上传', value: 'Excel' },
      ],
      updateModesOptions: [
        { label: '手动', value: 'immediate' },
        { label: '定时_每日', value: 'regular_day' },
        { label: '定时_每周', value: 'regular_week' },
        { label: '定时_每月', value: 'regular_month' },
        { label: '定时_每年', value: 'regular_year' },
      ],
      labelSources: {
        Tag: '规则创建',
        Custom: '规则创建',
        Basic: '规则创建',
        FL: '规则创建',
        Preference: '规则创建',
        Rfm: '规则创建',
        List: '明细列表保存',
        Excel: 'Excel上传',
      },
      updateModes: {
        immediate: '手动',
        regular_day: '定时_每日',
        regular_week: '定时_每周',
        regular_month: '定时_每月',
        regular_year: '定时_每年',
      },

      // 创建方式
      createMethodVisible: false,
      isGroupLabel: false,

      // 标签详情
      tagDetailDrawer: false,
      tagDetailInfo: '',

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
    createMethod(isGroupLabel) {
      this.createMethodVisible = true
      this.isGroupLabel = isGroupLabel
    },
    redirectToBuild() {
      const methodRadio = this.$refs['labelcreatemethodRef'].methodRadio
      this.$router.push({
        path: `${BI_config.analysisProxy}/tag/buildcustom/custom/${this.$route.params.projectID}`,
        query: { isGroupLabel: this.isGroupLabel, labelSource: methodRadio },
      })
    },
    init() {
      this.pageData()
    },
    async pageData() {
      if (this.labelInfo.code == 'Default') {
        const param = {
          actor: this.$route.query.actorCode,
          categoryID: this.labelInfo.labelCategoryID,
        }
        const result = await getDefaultTags(param)
        this.paging.availCnt = result.data.length
        this.copyTableData = _.cloneDeep(result.data)
        this.getCustomTags(this.copyTableData)
      }
      if (this.labelInfo.code == 'ThirdParty') {
        const param = {
          actor: this.$route.query.actorCode,
        }
        const result = await getThirdPartyTags(param)
        let filterResult = this.labelInfo.labelCategoryID ? result.data.filter(x => x.group == this.labelInfo.labelCategoryName) : result.data
        this.paging.availCnt = filterResult.length
        filterResult = filterResult.map(x => {
          return {
            ...x,
            count: x.count,
            groupName: x.group,
            groupValue: x.value,
            nameCN: x.value,
            fullName: `${x.group}:${x.value}`,
          }
        })
        this.copyTableData = _.cloneDeep(filterResult)
        this.getCustomTags(this.copyTableData)
      }
      if (this.labelInfo.code == 'Custom') {
        let param = {
          ...this.criteria,
          actor: this.$route.query.actorCode,
          labelCategoryID: this.labelInfo.labelCategoryID,
          paging: { index: this.paging.index, size: this.paging.size },
        }
        if (param.labelSources.includes('Tag') && !param.labelSources.includes('Custom')) {
          param.labelSources = param.labelSources.concat(['Custom', 'Basic', 'FL', 'Preference', 'Rfm'])
        }
        const result = await postFeature(param)
        let { list, paging } = result.data
        this.paging = paging
        this.copyTableData = _.cloneDeep(list)
        this.getCustomTags(this.copyTableData, true)
      }
      this.initHeight()
    },
    getCustomTags(list, isCustom) {
      let categoryColors = _.uniq(list.map(x => x.labelCategoryID)).map(x => ({ ID: x, color: '' }))
      let colors = ['#84C085', '#F0B17E', '#6EC4B9', '#DCB959', '#A9C66E', '#B2A9E9', '#79A6E2', '#78C5E2']
      for (var i = 0; i < categoryColors.length; i++) {
        categoryColors[i].color = colors[i % colors.length]
      }
      this.categoryColors = categoryColors
      let filterList = []
      list.forEach(x => {
        x.labelName = !x.groupValue && x.groupName ? x.groupName : x.groupName == x.groupValue ? x.groupValue : x.groupName + ':' + x.groupValue
        let category = this.categoryColors.find(t => t.ID == x.labelCategoryID)
        x.color = category.color
      })
      if (isCustom) {
        filterList = list
      } else {
        filterList = list.filter((x, i) => {
          return i >= this.paging.index * this.paging.size && i < (this.paging.index + 1) * this.paging.size
        })
      }
      this.showTableData = _.cloneDeep(filterList)
    },
    initLabelDicts() {
      this.labelDicts = {}
      this.addLabel(this.labelLeftTree, this.labelDicts)
    },
    addLabel(list = [], dicts) {
      return list.map(node => {
        if (!dicts[node.code]) {
          dicts[node.code] = {}
        }
        dicts[node.code][node.labelCategoryID] = node.parentNames
        this.addLabel(node.children, dicts)
      })
    },
    filterList() {
      if (this.criteria.keywords || this.criteria.updateMode) {
        this.showTableData = _.cloneDeep(this.copyTableData).filter(x => {
          return (
            (!this.criteria.keywords ||
              (x.nameCN && x.nameCN.includes(this.criteria.keywords)) ||
              (x.labelName && x.labelName.includes(this.criteria.keywords)) ||
              (x.value && x.value.includes(this.criteria.keywords)) ||
              (x.id && String(x.id).includes(this.criteria.keywords))) &&
            (!this.criteria.updateMode || x.updateMode == this.criteria.updateMode)
          )
        })
      } else {
        this.showTableData = _.cloneDeep(this.copyTableData)
      }
      this.paging.availCnt = this.showTableData.length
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
      if (this.labelInfo.code == 'Custom') {
        this.pageData()
      } else if (this.copyTableData && this.copyTableData.length) {
        this.filterList()
      }
    }, 1000),
    // 项目访问权限
    async isProjectAccess(row) {
      const res = await getValidateProjectAccess({ labelID: row.id })
      return res && res.data
    },
    // 事件访问权限
    async isEventAccess(row) {
      const res = await getValidateEventAccess({ labelID: row.id })
      return res && res.data
    },

    async onRedirect(row) {
      if (row.labelStage == 'Executing') {
        this.$alert('标签正在更新中，请稍后再试~ ', '提示', {
          confirmButtonText: '确定',
        })
        return
      }
      if (row.isGroupLabel && (await this.isProjectAccess(row))) {
      } else if (row.isGroupLabel) {
        this.$message.error('您未分配当前集团标签引用的项目权限，暂不支持编辑')
        return
      }
      if (row.isGroupLabel && (await this.isEventAccess(row))) {
      } else if (row.isGroupLabel) {
        this.$message.error('您未分配当前集团标签引用的事件权限，暂不支持编辑')
        return
      }

      if (row.labelSource == 'List') window.open(`${row.referer}?projectID=${this.$route.query.projectID}`)
      let tagquery = ''
      if (row.isGroupLabel) {
        tagquery = {
          isGroupLabel: true,
        }
      }
      if (['Tag', 'Custom', 'Basic', 'FL', 'Preference', 'Rfm'].includes(row.labelSource)) {
        this.$router.push({
          path: `${BI_config.analysisProxy}/tag/buildcustom/custom/${this.$route.params.projectID}/${row.id}`,
          query: { ...tagquery, labelCode: this.$route.query.labelCode, labelCategoryID: this.$route.query.labelCategoryID },
        })
      }
      if (['Custom', 'Basic', 'FL', 'Preference', 'Rfm'].includes(row.labelSource)) {
        this.$router.push({
          path: `${BI_config.analysisProxy}/tag/buildcustom/custom/${this.$route.params.projectID}/${row.id}`,
          query: { ...tagquery, labelSource: row.labelSource, labelCode: this.$route.query.labelCode, labelCategoryID: this.$route.query.labelCategoryID },
        })
      }
    },
    async onRedirectList(row) {
      if (row.isGroupLabel && (await this.isProjectAccess(row))) {
      } else if (row.isGroupLabel) {
        this.$message.error('您未分配当前集团标签引用的项目权限，暂不支持查看明细')
        return
      }

      let query = {
        group: row.groupName,
        value: row.groupValue,
        tagName: row.nameCN,
        labelID: row.id,
        checkAll: true,
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/tag/entityList/${this.$route.params.projectID}/${this.$route.query.actorCode}`,
        hash: this.$commonJs.setUrl(query),
        query: { projectID: this.$route.query.projectID },
      })
      window.open(routes.href)
    },
    onRedirectionInsight(row) {
      let query = {
        name: '',
        reference: 'tag',
        actor: 'user',
        rule: {
          group: row.groupName,
          value: row.groupValue,
          tagName: row.nameCN,
          labelID: row.id,
          checkAll: true,
        },
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/insight/detail/${this.$route.params.projectID}`,
        hash: this.$commonJs.setUrl(query),
        query: { projectID: this.$route.query.projectID },
      })
      window.open(routes.href)
    },
    onRedirectDetail(row) {
      this.tagDetailInfo = row
      setTimeout(() => {
        this.tagDetailDrawer = true
      }, 100)
    },
    onRedirectHistory(row) {
      let query = {
        actor: this.$route.query.actorCode,
        actorName: row.actorName,
        groupValue: row.groupValue,
        groupName: row.groupName,
        tagName: row.nameCN,
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/tag/history/${this.$route.params.projectID}/${row.id}`,
        hash: this.$commonJs.setUrl(query),
        query: { projectID: this.$route.query.projectID },
      })
      window.open(routes.href)
    },
    async createCopy(row) {
      if (row.labelStage == 'Executing') {
        this.$alert('标签正在更新中，请稍后再试~ ', '提示', {
          confirmButtonText: '确定',
        })
        return
      }
      if (row.isGroupLabel && (await this.isProjectAccess(row))) {
      } else if (row.isGroupLabel) {
        this.$message.error('您未分配当前集团标签引用的项目权限，暂不支持创建副本')
        return
      }
      if (row.isGroupLabel && (await this.isEventAccess(row))) {
      } else if (row.isGroupLabel) {
        this.$message.error('您未分配当前集团标签引用的事件权限，暂不支持创建副本')
        return
      }

      if (row.labelSource == 'List') window.open(`${row.referer}?projectID=${this.$route.query.projectID}`)
      let tagquery = ''
      if (row.isGroupLabel) {
        tagquery = {
          isGroupLabel: true,
        }
      }
      if (['Tag', 'Custom', 'Basic', 'FL', 'Preference', 'Rfm'].includes(row.labelSource)) {
        this.$router.push({
          path: `${BI_config.analysisProxy}/tag/buildcustom/custom/${this.$route.params.projectID}/${row.id}`,
          query: {
            iscopy: true,
            ...tagquery,
            labelSource: row.labelSource,
            labelCode: this.$route.query.labelCode,
            labelCategoryID: this.$route.query.labelCategoryID,
          },
        })
      }
    },
    async onDelete(row) {
      if (row.isGroupLabel && (await this.isProjectAccess(row))) {
      } else if (row.isGroupLabel) {
        this.$message.error('您未分配当前集团标签引用的项目权限，暂不支持删除')
        return
      }
      if (row.isGroupLabel && (await this.isEventAccess(row))) {
      } else if (row.isGroupLabel) {
        this.$message.error('您未分配当前集团标签引用的事件权限，暂不支持删除')
        return
      }

      this.$confirm(`删除可能会影响当前标签相关的卡片、营销计划, 是否确认删除?`, '提示', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确 定',
        cancelButtonText: '取 消',
        type: 'warning',
      }).then(async () => {
        await deleteLabel(row.id)
        this.$message.success('删除成功')
        this.pageData()
      })
    },

    initHeight() {
      let height = document.documentElement.clientHeight
      this.maxHeight = height - 300
    },
  },
  mounted() {
    this.init()
    this.initLabelDicts()
    const _this = this
    window.onresize = function() {
      _this.initHeight()
    }
    this.Event.$on('label-tree-change', () => {
      this.initLabelDicts()
    })
  },
  destroyed() {
    this.Event.$off('label-tree-change')
  },
}
</script>

<style lang="scss" scoped>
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
  display: flex;
  .el-button {
    margin-left: 10px;
  }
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
.tag-detail-drawer {
  .el-drawer__header {
    border-bottom: 1px solid #e8ecf6;
    padding-bottom: 10px;
    margin-bottom: 15px;
  }
}
</style>
