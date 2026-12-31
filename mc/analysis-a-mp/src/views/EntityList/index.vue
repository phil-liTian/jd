<template>
  <div class="home entity">
    <div class="home-top" style="width:100%">
      <h2>用户列表</h2>
    </div>
    <div class="entitymain">
      <div class="badges" style="display: none;">
        <el-tabs v-model="tabName" @tab-click="onTabChanged">
          <el-tab-pane v-if="this.actor == 'shop'" label="店铺列表" name="listTag">
            <span slot="label">店铺列表</span>
          </el-tab-pane>
          <el-tab-pane v-if="this.actor == 'user'" label="用户列表" name="listTag">
            <span slot="label">用户列表</span>
          </el-tab-pane>
          <!-- <el-tab-pane
            v-if="this.actor == 'user' && this.uniqueID"
            label="属性分布"
            name="attrTag"
          >
            <span slot="label">属性分布</span>
          </el-tab-pane> -->
          <!-- <el-tab-pane v-if="this.actor == 'user' && this.uniqueID" label="属性分布" name="source">
            <span slot="label">来源分布</span>
          </el-tab-pane> -->
          <!-- <el-tab-pane
            v-if="this.actor == 'user'"
            label="偏好分析"
            name="prefeTag"
          >
            <span slot="label">偏好分析</span>
          </el-tab-pane> -->
        </el-tabs>
      </div>

      <div class="conditions" v-if="tabName == 'listTag'">
        <div class="condition">
          <div class="labelValue">
            <el-input
              size="large"
              class="input_round"
              clearable
              placeholder="请输入关键字"
              prefix-icon="el-icon-search"
              v-model="filter.val"
              @input="onInput"
            ></el-input>
          </div>
        </div>
        <!-- <div class="condition" v-if="malls.length > 1">
          <el-select
            :class="{ 'mosaic-set': needMosaic }"
            v-model="filter.mallId"
            filterable
            size="large"
            @change="onMallChange"
            type="text"
            placeholder="请选择"
          >
            <el-option :class="{ 'mosaic-set': needMosaic }" v-for="item in malls" :key="item.id" :label="item.name" :value="item.id"> </el-option>
          </el-select>
          <i style="margin-left: 10px" class="wenhao iconfont iconwenhao4"
            ><span>项目组中，用户的部分属性与单项目绑定，如“是否关注微信”、“车牌号”、“最近消费时间”等，因此用户列表中展示的部分属性基于所选项目展示。</span></i
          >
        </div> -->
      </div>

      <div class="btn-box" v-if="tabName == 'listTag'">
        <el-button class="count" type="text" size="medium">总计：{{ entityTotal }}{{ unitMapper[actor] }}</el-button>
        <!-- <el-button
          v-if="
            !['tag', 'tagmirror'].includes(source) &&
              uniqueID &&
              $commonJs._point('BI_F0102')
          "
          type="text"
          size="medium"
          @click.native.prevent="saveTag()"
          >打标签</el-button
        > -->
        <el-popover placement="bottom" width="600" trigger="manual" v-model="fieldSettingPop.visible">
          <div class="columnmain">
            <div class="columnBox">
              <div class="search-label">
                <el-input size="small" clearable placeholder="请输入关键字" prefix-icon="el-icon-search" v-model="fieldSettingPop.keywords"></el-input>
              </div>
              <div class="columnBox-item">
                <div class="columnBox-top">
                  <span>用户基本信息</span>
                </div>
                <div class="columnBox-list">
                  <el-checkbox v-model="fieldSettingPop.allchecked" style="display: block;">全选</el-checkbox>
                  <el-checkbox v-for="(field, index) in fieldSettingPop.fields" v-model="field.checked" :key="index">{{ field.name }}</el-checkbox>
                </div>
              </div>
              <div class="columnBox-item" v-if="fieldSettingPop.fields_mall && fieldSettingPop.fields_mall.length">
                <div class="columnBox-top">
                  <span>用户项目信息（{{ currentMall.name }}）</span>
                </div>
                <div class="columnBox-list">
                  <el-checkbox v-model="fieldSettingPop.allchecked_mall" style="display: block;">全选</el-checkbox>
                  <el-checkbox v-for="(field, index) in fieldSettingPop.fields_mall" v-model="field.checked" :key="index">{{ field.name }}</el-checkbox>
                </div>
              </div>
            </div>
            <div class="columnBox-btn">
              <el-button size="small" @click="popoverCancel">取消</el-button>
              <el-button size="small" type="primary" @click="popoverOk">确认</el-button>
            </div>
          </div>

          <el-button type="text" size="medium" @click="fieldSettingPop.visible = !fieldSettingPop.visible" slot="reference">列目展示</el-button>
        </el-popover>

        <el-button type="text" size="medium" v-if="uniqueID && $commonJs._point('BI_F0103')" @click.native.prevent="exportVisible = true">导出表格</el-button>
        <el-dialog class="thmemBottomMenu" title="选择文件格式" :visible.sync="exportVisible" width="25%">
          <div class="export-radio">
            <el-radio v-if="entityTotal <= 1048576" v-model="filetype" label="excel">excel</el-radio>
            <el-radio v-model="filetype" label="csv">csv</el-radio>
          </div>
          <div class="dialog-footer">
            <el-button class="cancel" size="small" round @click="exportVisible = false">取消</el-button>
            <el-button type="primary" size="small" round @click="onExport()">确认</el-button>
          </div>
        </el-dialog>
      </div>

      <div class="table" v-if="tabName == 'listTag'">
        <el-table :data="paging.tableData" :max-height="maxTableHeight" size="small" stripe style="width: 100%" border>
          <el-table-column label-class-name="ones" label="ONE ID信息">
            <el-table-column
              resizable
              show-overflow-tooltip
              :min-width="colwidth(field.name)"
              v-for="(field, index) in columnFields.filter(x => x.checked && !x.projectIDs.length)"
              :prop="field.code"
              :label="field.name"
              :key="index"
              :fixed="field.name == firstColumn.name"
            >
              <template slot-scope="scope">
                <el-button v-if="field.name == firstColumn.name" type="text" size="medium" @click.native.prevent="onRedirectEntityDetail(scope.row)">
                  {{ scope.row[field.code] }}
                </el-button>
                <span
                  v-if="field.name != firstColumn.name"
                  :class="{
                    'mosaic-set': mosaicFields.includes(field.code),
                  }"
                  >{{ formatDisplay(scope.row[field.code], field) }}</span
                >
              </template>
            </el-table-column>
          </el-table-column>
          <!-- <el-table-column label-class-name="malls" :label="`用户项目信息（${currentMall.name}）`" v-if="mallFields && mallFields.length">
            <el-table-column
              resizable
              show-overflow-tooltip
              :min-width="colwidth(field.name)"
              v-for="(field, index) in mallFields"
              :prop="field.code"
              :label="field.name"
              :key="index"
              :fixed="field.name == firstColumn.name"
            >
              <template slot-scope="scope">
                <el-button v-if="field.name == firstColumn.name" type="text" size="medium" @click.native.prevent="onRedirectEntityDetail(scope.row)">
                  {{ scope.row[field.code] }}
                </el-button>
                <span
                  v-if="field.name != firstColumn.name"
                  :class="{
                    'mosaic-set': mosaicFields.includes(field.code),
                  }"
                  >{{ formatDisplay(scope.row[field.code], field) }}</span
                >
              </template>
            </el-table-column>
          </el-table-column> -->
        </el-table>
        <el-pagination
          @size-change="onSizeChanged"
          @current-change="onPageChanged"
          :total="paging.total"
          :page-size="paging.size"
          :page-sizes="sizes"
          :current-page="paging.index + 1"
          layout="total, sizes, prev, pager, next"
        ></el-pagination>
      </div>
      <template v-if="tabName == 'attrTag'">
        <prefe-dashboard
          key="attrTag"
          v-if="attrData"
          :extendCodes="extendCodes"
          :prefedata="attrData"
          :prefetype="'attrTag'"
          :uniqueID="uniqueID"
          :style="{
            'max-height': maxTableHeight + 120 + 'px',
          }"
        ></prefe-dashboard>
      </template>
      <template v-if="tabName == 'prefeTag'">
        <prefe-dashboard
          key="prefeTag"
          v-if="prefeData"
          :prefedata="prefeData"
          :prefetype="'prefeTag'"
          :uniqueID="uniqueID"
          :style="{
            'max-height': maxTableHeight + 120 + 'px',
          }"
        ></prefe-dashboard>
      </template>
      <template v-if="tabName == 'source'">
        <SourceScater :uniqueID="uniqueID" @saveAreaTag="saveeArtag" />
      </template>
    </div>

    <!-- 打标签 -->
    <el-dialog
      class="label-dialog thmemBottomMenu"
      width="600px"
      title="保存为标签"
      :visible.sync="visible"
      :append-to-body="true"
      :close-on-click-modal="false"
    >
      <div class="dialog-body">
        <el-form :model="spec" :rules="rules" ref="ruleForm" label-position="left" label-width="80px">
          <el-form-item prop="nameCN" label="标签名称">
            <el-input size="medium" autocomplete="off" maxlength="30" placeholder="30字以内" v-model="spec.nameCN"></el-input>
          </el-form-item>
          <el-form-item prop="labelCategoryID" label="标签分类">
            <el-cascader
              v-model="spec.labelCategoryID"
              :options="labelCategories"
              :props="{
                label: 'name',
                value: 'id',
                emitPath: false,
              }"
              clearable
              style="display: block;"
            ></el-cascader>
          </el-form-item>
          <el-form-item label="标签描述">
            <el-input
              :rows="3"
              size="small"
              type="textarea"
              class="textarea"
              maxlength="100"
              placeholder="可输入备注信息，100字以内"
              v-model="spec.content"
            ></el-input>
          </el-form-item>
        </el-form>
      </div>

      <div class="dialog-footer">
        <el-button size="small" class="cancel" @click="visible = false">取消</el-button>
        <el-button size="small" type="primary" @click="save('ruleForm')">保存</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import {
  postUserProps,
  getEntityFields,
  getEntityList,
  postTag,
  updateFields,
  updateV2Fields,
  exportFile,
  getDashboards,
  postbzlog,
  getProjectSingleMalls,
} from '@/api/bi'
import { getAttrDashboards } from '@/api/userport'
import { getAttrMetadata } from '@/api/attributeApi'
import { getCategoryCascading } from '@/api/tagtree'
import BI_config from '@/utils/config'
import SourceScater from './sourceScater.vue'
import _ from 'lodash'
import vueechart from './vueechart'
import prefeDashboard from './dashboard/dashboard'

export default {
  name: 'entityList',
  components: {
    vueechart,
    prefeDashboard,
    SourceScater,
  },
  data() {
    var vm = this
    return {
      timer: null,
      fieldSettingPop: {
        keywords: '',
        get allchecked() {
          return vm.fieldSettingPop.fields.length > 0 && vm.fieldSettingPop.fields.every(x => x.checked)
        },
        set allchecked(value) {
          vm.fieldSettingPop.fields.forEach(x => (x.checked = value))
        },
        visible: false,
        get fields() {
          if (vm.fieldSettingPop.keywords && vm.fieldSettingPop.keywords.trim().length > 0) {
            return vm.fields.filter(x => x.name.includes(vm.fieldSettingPop.keywords) && !x.projectIDs.length)
          } else {
            return vm.fields.filter(x => !x.projectIDs.length)
          }
        },

        get allchecked_mall() {
          return vm.fieldSettingPop.fields_mall.length > 0 && vm.fieldSettingPop.fields_mall.every(x => x.checked)
        },
        set allchecked_mall(value) {
          vm.fieldSettingPop.fields_mall.forEach(x => (x.checked = value))
        },
        get fields_mall() {
          if (vm.fieldSettingPop.keywords && vm.fieldSettingPop.keywords.trim().length > 0) {
            return vm.fields.filter(
              x => x.name.includes(vm.fieldSettingPop.keywords) && x.projectIDs && vm.currentMall && x.projectIDs.includes(vm.currentMall.id)
            )
          } else {
            return vm.fields.filter(x => x.projectIDs && vm.currentMall && x.projectIDs.includes(vm.currentMall.id))
          }
        },
      },
      currentMall: '',
      filter: {
        val: '',
        mallId: '',
      },
      entityList: null,
      entities: [],
      entityTotal: 0,
      paging: {
        size: 0,
        index: 0,
        total: 0,
        tableData: [],
      },
      tabName: '',
      fields: [],
      malls: [],
      columnFields: [],
      originFields: [],
      mallFields: [],
      sizes: [20, 50, 100],
      pageTitle: '',
      firstColumn: null,
      echartOptions: null,
      uniqueID: '',
      source: '',
      actor: '',
      projectID: '',
      query: {},
      filetype: 'excel',
      exportVisible: false,
      behaviorTimeRange: {},

      attrData: null,
      prefeData: null,
      extendCodes: [],
      attrTagKey: 0,
      unitMapper: {
        user: '人',
        cvr: '张',
        shop: '个',
        groupon: '笔',
        activity: '个',
      },

      maxTableHeight: 0,
      entitylistquery: '',

      needMosaic: false,
      mosaicFields: [],
      saveTag: _.debounce(
        () => {
          this.onSaveTag()
        },
        300,
        {
          trailing: true,
        }
      ),
      saveeArtag: _.debounce(
        areas => {
          this.saveAreaTag(areas)
        },
        300,
        {
          trailing: true,
        }
      ),

      mapArea: '',
      visible: false,
      labelCategories: [],
      spec: {},
      save: _.debounce(
        formName => {
          this.onSaveDebounce(formName)
        },
        300,
        {
          trailing: true,
        }
      ),
      rules: {
        nameCN: [{ required: true, message: '标签名称不能为空', trigger: 'blur' }],
        labelCategoryID: [{ required: true, message: '请选择标签分类', trigger: 'blur' }],
      },
    }
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      news: state => state.news,
      projectMalls: state => state.projectMalls,
    }),
    checkedfiledCodes: function() {
      return this.fields.filter(x => x.checked).map(x => x.code)
    },
  },
  watch: {
    'basicInfo.project.mainColor': function() {
      this.attrTagKey++
    },
    news: {
      handler() {
        this.getMaxHeight()
      },
      deep: true,
      immediate: true,
    },
  },
  methods: {
    formatDisplay(value, field) {
      if (!value && value !== 0) return '-'
      if (value === 0) return value
      if (field.isExtend) {
        if (value[this.filter.mallId] == '0' || value[this.filter.mallId] == 0) {
          value = value[this.filter.mallId]
        } else if (!value[this.filter.mallId] && value[this.filter.mallId] !== 0) {
          value = '-'
        } else {
          value = value[this.filter.mallId]
        }
      }
      if (field.dataType != 'Double') return value
      const formatval = this.$commonJs.formatDisplay(value, field.displayType)
      return formatval || formatval === 0 ? formatval : '-'
    },
    popoverCancel() {
      this.$set(this.fieldSettingPop, 'visible', false)
      this.fields = _.cloneDeep(this.originFields)
    },
    async popoverOk() {
      this.$nextTick(function() {
        this.$set(this.fieldSettingPop, 'visible', false)
      })
      let prefix = this.actor == 'user' ? '__user_' : '__shop_'
      let param = {
        category: this.actor,
        mallID: this.filter.mallId,
        fields: this.fields.filter(x => x.checked).map(x => x.code.replace(prefix, '')),
      }
      await updateFields(param)
      await this.getFields()
    },
    async getFields() {
      let result = await getEntityFields(this.actor, {
        mallID: this.filter.mallId,
      })
      if (this.actor == 'user') {
        this.firstColumn = result.data.find(x => x.code == '_user_mid')
      } else if (this.actor == 'shop') {
        this.firstColumn = result.data.find(x => x.code == '_shop_mid')
      }
      this.firstColumn.checked = true
      let data = result.data.filter(x => x.code != this.firstColumn.code && x.dataType != 'Tag' && x.dataType != 'Medal')
      this.fields = _.cloneDeep(data)
      this.originFields = _.cloneDeep(data)
      this.columnFields = [this.firstColumn, ...data]
      this.filterMallFields()
    },
    filterMallFields() {
      this.mallFields = this.columnFields.filter(x => x.checked && x.projectIDs.includes(this.filter.mallId))
    },
    async getEntityLists() {
      let rule = null
      let reference = this.source
      let source_api = this.source

      if (this.source == 'behavior') {
        rule = {
          contrastType: this.query.contrastType,
          eventID: this.query.eventID,
          groups: this.query.groups,
          filter: this.query.filter,
          prefilter: this.query.prefilter,
          timeRanges: this.query.timeRanges,
        }
      } else if (this.source == 'attribute') {
        rule = {
          groups: this.query.groups,
          filter: this.query.filter,
          prefilter: this.query.prefilter,
        }
      } else if (this.source == 'segment') {
        rule = { uniqueID: this.query.uniqueID }
      } else if (this.source == 'tag') {
        rule = {
          group: this.query.group,
          value: this.query.value,
          labelID: this.query.labelID,
          checkAll: this.query.checkAll,
        }
      } else if (this.source == 'template') {
        rule = this.query
      } else if (this.source == 'tagmirror') {
        rule = {
          group: this.query.group,
          value: this.query.value,
          cycleDay: this.query.cycleDay,
          labelID: this.query.labelID,
          checkAll: this.query.checkAll,
        }
      } else if (this.source == 'feature') {
        rule = { group: String(this.query.group), name: this.query.tagName }
      } else if (this.source == 'rfm') {
        rule = this.query
      } else if (this.source == 'cdp') {
        reference = this.query.reference
        source_api = 'cdp/segment'
        if (this.query.reference == 'cdp_segment') {
          rule = {
            id: this.query.id,
          }
        }
        if (this.query.reference == 'cdp_segment_mirror') {
          rule = {
            id: this.query.id,
            cycleDay: this.query.cycleDay,
          }
        }
      }
      if (this.query.computeFields) {
        rule.computeFields = this.query.computeFields
      }

      let data = {
        reference: reference,
        category: this.actor,
        projectID: this.projectID,
        rule: rule,
      }
      this.entitylistquery = data
      let result = await getEntityList(source_api, data)
      let { uniqueID, rows, start, end, count } = result.data
      if (this.source == 'behavior') {
        this.behaviorTimeRange = { start, end }
      }
      this.uniqueID = uniqueID
      this.entityList = rows
      this.entityTotal = count
      this.entities = [...this.entityList]
      this.paging.total = this.entities.length
      // 如果人数超过 1048576 只有csv的导出选项
      if (this.entityTotal > 1048576) {
        this.filetype = 'csv'
      }
      this.filterData()
      this.pagingData()
    },

    async getUserProperty() {
      let param = {
        reference: this.source == 'tag' ? 'tag' : 'analysis',
      }
      if (param.reference == 'tag') {
        param.tag = {
          group: this.query.group,
          value: this.query.value,
        }
      } else {
        param.uniqueID = this.uniqueID
      }
      let result = await postUserProps(param)
      let echartOptions = []
      result.data.forEach(item => {
        let legendData = item.values.map(x => x.group)
        let seriesData = item.values.map(x => ({
          value: x.count,
          name: x.group,
        }))
        let option = {
          name: item.name,
          tooltip: {
            trigger: 'item',
            formatter: '{a} <br/>{b}: {c} ({d}%)',
          },
          legend: {
            type: 'scroll',
            bottom: 10,
            left: 'center',
            data: legendData,
          },
          series: [
            {
              name: item.name,
              type: 'pie',
              radius: ['50%', '70%'],
              avoidLabelOverlap: false,
              data: seriesData,
            },
          ],
        }
        echartOptions.push(option)
      })

      this.echartOptions = echartOptions
    },
    async getAttrData() {
      const metadata = (await getAttrMetadata()).data
      const extendCodes = metadata
        .find(x => x.code == this.actor)
        .entities.filter(x => x.isExtend)
        .map(x => x.code)
      this.extendCodes = extendCodes
      const result = await getAttrDashboards()
      this.attrData = result.data
    },
    async getPrefeData() {
      const result = await getDashboards()
      this.prefeData = result.data
    },
    onRedirectEntityDetail(row) {
      if (!this.$commonJs._point('BI_F0104')) {
        this.$alert(`您的权限不足, 无法查看详情`, '提示', {
          confirmButtonText: '我知道了',
        })
        return false
      }
      if (this.actor == 'user') {
        let routes = this.$router.resolve({
          path: `${BI_config.analysisProxy}/user/${this.projectID}`,
          query: {
            ...this.$route.query,
            userID: row[this.firstColumn.code],
          },
        })
        window.open(routes.href)
      }
    },
    async onExport() {
      this.exportVisible = false
      // 事件分析 开始时间-结束时间-指标名称-分组值-用户|店铺列表
      // 属性分析 属性分析-分组值-用户|店铺列表
      // 分群分析 名称--分群用户|店铺列表
      // 标签 属性分析17年8月份-用户列表-500-20200304.xlsx  标签名称-用户|店铺列表-项目id-时间
      let buildFileName = filename => {
        let groups = this.query.groups || []
        if (groups.length > 0) {
          groups.forEach(g => (filename += '-' + g.value))
        } else {
          filename += '-总体'
        }
        filename += this.actor == 'user' ? '-用户列表' : '-店铺列表'
        return filename
      }
      let filename = ''
      let reference = 'analysis'
      if (this.source == 'attribute') {
        filename = buildFileName('主体分析')
      } else if (this.source == 'behavior') {
        filename = this.behaviorTimeRange.start + '-' + this.behaviorTimeRange.end
        filename += `_${this.query.eventName}`
        filename = buildFileName(filename)
      } else if (this.source == 'segment') {
        filename = this.query.segmentName + '-分群' + (this.actor == 'user' ? '用户列表' : '店铺列表')
      } else if (this.source == 'tag') {
        reference = 'tag'
        filename = this.query.tagName + '-' + (this.actor == 'user' ? '用户列表' : '店铺列表') + '-' + this.projectID + '-' + this.moment().format('YYYYMMDD')
      } else if (this.source == 'tagmirror') {
        reference = 'tagmirror'
        filename = this.query.tagName + '-' + (this.actor == 'user' ? '用户列表' : '店铺列表') + '-' + this.projectID + '-' + this.moment().format('YYYYMMDD')
      } else if (this.source == 'template') {
        filename = this.query.name + '-' + (this.actor == 'user' ? '用户列表' : '店铺列表')
      }
      let data = {
        reference: reference,
        category: this.actor,
        uniqueID: this.uniqueID,
        mallID: this.filter.mallId,
        columns: [
          {
            code: this.firstColumn.code,
            name: this.firstColumn.name,
          },
          ...this.fields.filter(x => x.checked).map(x => ({ code: x.code, name: x.name })),
        ],
        filetype: this.filetype,
        filename: `${filename}.${this.filetype == 'excel' ? 'xlsx' : 'csv'}`,
      }
      if (this.source == 'tag') {
        data.tag = {
          group: this.query.group,
          value: this.query.value,
        }
        delete data.uniqueID
      }
      if (this.source == 'tagmirror') {
        data.tagMirror = {
          group: this.query.group,
          value: this.query.value,
          cycleDay: this.query.cycleDay,
          labelID: this.query.labelID,
        }
        delete data.uniqueID
      }
      let res = await exportFile(data)
      setTimeout(() => {
        if (res.data) {
          const h = this.$createElement
          this.$msgbox({
            title: '提示',
            message: h('div', null, [h('div', null, '下载任务创建成功，稍后请在下载中心查看！ '), h('div', null, '(超过Excel行数上限自动导出CSV格式)')]),
            confirmButtonText: '确定',
            type: 'warning',
            callback: () => {
              window.open(BI_config.bigmanage + `${BI_config.manageProxy}/manage/downCenter/list/${this.projectID}?projectID=${this.$route.query.projectID}`)
            },
          })
        }
      }, 500)
      postbzlog({
        operation: 'export_table',
        collection: this.actor == 'user' ? 'EntityList_User_Export' : 'EntityList_Shop_Export',
        content: { url: window.location.href },
      })
    },
    async onSaveTag(item) {
      if (!this.uniqueID) return
      this.mapArea = item
      this.visible = true
    },
    onSaveDebounce(formName) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          let label = {
            actor: this.actor,
            nameCN: this.spec.nameCN,
            content: this.spec.content,
            labelCategoryID: this.spec.labelCategoryID,
            labelSource: 'List',
            labelType: 'Custom',
            referer: this.query.referer,
            uniqueID: this.uniqueID,
            definition: {},
          }
          if (this.mapArea) {
            label.mapSelectArea = this.mapArea
          }
          postTag(label).then(res => {
            this.visible = false
            if (res.code == 200) {
              this.$message({
                message: '保存成功！',
                type: 'success',
              })
            } else {
              this.$message({
                message: res.message,
                type: 'error',
              })
            }
          })
        }
      })
    },
    saveAreaTag(item) {
      this.onSaveTag(item)
    },
    onTabChanged(tab) {
      this.tabName = tab.name
      if (this.tabName == 'listTag' && !this.entityList) {
        this.getEntityLists()

        this.getMaxHeight()
      }
      if (this.tabName == 'attrTag' && !this.echartOptions) {
        this.getAttrData()
      }
      if (this.tabName == 'prefeTag' && !this.prefeData) {
        this.getPrefeData()
      }
      this.$trackView({
        system: 'BI',
        module: '用户画像',
        pageName: tab.label,
        path: this.$route.path,
      })
    },
    onSizeChanged(size) {
      this.paging.size = size
      this.paging.index = 0
      this.pagingData()
    },
    onPageChanged(page) {
      this.paging.index = page - 1
      this.pagingData()
    },
    colwidth(v) {
      let $span = document.createElement('span')
      document.body.appendChild($span)
      $span.innerText = v
      let w = $span.offsetWidth + 42
      document.body.removeChild($span)
      return w > 120 ? w : 120
    },
    getMaxHeight() {
      const height = document.documentElement.clientHeight
      this.maxTableHeight = this.news && this.news.isShow && this.news.detailUrl ? height - 310 : height - 270
    },

    async getProjectMalls() {
      const res = await getProjectSingleMalls()
      this.malls = res.data
      if (this.malls.length > 0) {
        this.filter.mallId = this.malls[0].id
      }
      this.currentMall = this.malls.find(x => x.id == this.filter.mallId)
    },

    onInput() {
      if (this.timer != null) clearTimeout(this.timer)
      this.timer = setTimeout(() => {
        this.paging.index = 0
        this.filterData()
        this.pagingData()
      }, 1000)
    },

    onMallChange(item) {
      this.currentMall = this.malls.find(x => x.id == item)
      let keywords = this.filter.val
      if (keywords && keywords.trim().length > 0) {
        this.filterData()
        this.pagingData()
      }
      this.filterMallFields()
    },

    filterData() {
      let keywords = this.filter.val
      if (keywords && keywords.trim().length > 0) {
        keywords = keywords.trim()
        let codes = [this.firstColumn.code, ...this.checkedfiledCodes]
        let mallId = this.filter.mallId
        this.entities = this.entityList
          .filter(row =>
            codes.some(code => row[code] && (row[code].toString().includes(keywords) || (row[code][mallId] && row[code][mallId].toString().includes(keywords))))
          )
          .map(x => x)
      } else {
        this.entities = [...this.entityList]
      }
      this.paging.total = this.entities.length
    },
    initLabels(list = []) {
      return list.map(node => {
        if (node.children.length) {
          const children = this.initLabels(node.children)
          return {
            ...node,
            children,
          }
        } else {
          return {
            ...node,
            children: null,
          }
        }
      })
    },

    pagingData() {
      this.paging.tableData = this.entities.slice(this.paging.index * this.paging.size, (this.paging.index + 1) * this.paging.size)
    },
  },
  async created() {
    let hash = this.$route.hash
    this.query = this.$commonJs.getUrl(hash)
    this.actor = this.$route.params.actor
    this.source = this.$route.params.analysisType
    this.projectID = this.$route.params.projectID
    this.tabName = 'listTag'
    this.paging.size = this.sizes[0]
    if (this.actor == 'user') {
      this.pageTitle = '用户列表'
    } else if (this.actor == 'shop') {
      this.pageTitle = '店铺列表'
    }
    await this.getProjectMalls()
    await this.getFields()
    this.onTabChanged({
      name: this.tabName,
      label: this.pageTitle,
    })

    const param = {
      actor: this.actor,
      labelType: 'custom',
    }
    let labelCategories = await getCategoryCascading(param)
    this.labelCategories = this.initLabels(labelCategories.data)
  },
  mounted() {
    let _this = this
    this.needMosaic = this.basicInfo.project.needMosaic
    this.mosaicFields = this.basicInfo.project.mosaicFields || []

    window.addEventListener('resize', function() {
      // 变化后需要做的事
      _this.getMaxHeight()
    })
  },
}
</script>

<style lang="scss" scoped>
.home {
  width: calc(100% - 30px);
  min-width: 800px;
  height: calc(100% - 70px);
  .home-top {
    color: #244159;
    padding: 16px 15px 0 20px;
    transition: 0.3s ease-in-out;
    border-bottom: 1px solid #e8ecf6;
    border-radius: 10px 10px 0 0;
  }
  .entitymain {
    height: 100%;
    z-index: 222;
    padding: 8px 15px 20px;
  }
  .conditions {
    display: flex;
    margin-top: 5px;

    .condition {
      .el-select {
        width: 230px;
      }
      display: flex;
      align-items: center;
      //margin-right: 20px;
      .label {
        font-size: 14px;
        font-weight: bold;
        text-align: right;
        margin-right: 10px;
      }
      .labelValue {
        margin-right: 30px;
      }
    }
  }
  .btn-box {
    display: flex;
    justify-content: flex-end;
    height: 20px;
    margin-top: -21px;
    .count {
      font-size: 13px;
      margin-right: 20px;
      color: #606266;
    }
    .el-button,
    .el-popover {
      margin-left: 10px;
    }
    .el-dialog {
      .export-radio {
        display: flex;
        .el-radio {
          margin-left: 20px;
          margin-right: 10px;
        }
      }
    }
  }
  .table {
    margin-top: 21px;
    .el-button {
      padding: 0;
    }
    .el-pagination {
      margin-top: 20px;
    }
  }
  .echart-box {
    margin-left: -10px;
    margin-right: -10px;
    overflow-y: scroll !important;
    .echart-item {
      width: calc(33.3% - 20px);
      float: left;
      margin: 10px;
      .box-card {
        height: 460px;
        .card-body {
          width: 100%;
          height: 400px;
        }
        .card-title {
          color: #244159;
          font-size: 18px;
          text-align: left;
        }
      }
    }
  }
}
@media screen and (min-width: 950px) and (max-width: 1250px) {
  .echart-box .echart-item {
    width: calc(50% - 20px) !important;
  }
}
@media screen and (min-width: 1600px) {
  .echart-box .echart-item {
    width: calc(25% - 20px) !important;
  }
}
</style>
<style lang="scss">
.entity {
  .table {
    .el-table td,
    .el-table th {
      padding: 10px 0;
      .cell {
        line-height: 36px;
      }
    }
  }
  .echart-item {
    > .el-card {
      > .el-card__header {
        padding: 7px 15px;
        border-bottom: 0;
      }
      .el-card__body {
        padding-top: 0;
      }
    }
  }
  .badges {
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
}

.el-popper {
  .columnmain {
    height: 400px;
  }
  .columnBox {
    display: flex;
    flex-direction: column;
    width: 100%;
    height: 366px;
    overflow: auto;
    z-index: 999;
    background: #fff;
    .search-label {
      padding: 10px;
      > .el-input {
        width: 178px;
      }
    }
    .columnBox-top {
      display: flex;
      padding: 0 10px 10px 10px;
      justify-content: space-between;
    }
    .columnBox-list {
      padding: 0 10px 10px 10px;
      .el-checkbox {
        margin: 2px 0;
        display: inline-block;
        width: 33%;
      }
    }
  }
  .columnBox-btn {
    display: flex;
    padding: 10px;
    justify-content: flex-end;
    .el-button {
      width: 50px;
      border-radius: 20px;
      padding: 5px 0;
    }
  }
}

.el-message-box.delete-tag {
  width: 600px;
}
.label-dialog {
  .el-select {
    width: 100%;
  }
  .dialog-body {
    margin: 0 auto;
    padding: 0 20px !important;
  }
}
.el-table thead th.el-table__cell {
  &.ones {
    background: #5dd8d0 !important;
    .cell {
      color: #fff;
    }
  }
  &.malls {
    background: #95de64 !important;
    .cell {
      color: #fff;
    }
  }
}
</style>
