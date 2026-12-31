<template>
  <!--  字段  -->
  <div ref="searchfieldref" class="searchItem search-field" :style="{ height: `calc(100% - ${fieldList.length * 30 + 73}px)` }">
    <div v-if="fieldList && fieldList.length" class="search-title" style="padding-right: 8px;">
      <h3>字段</h3>
      <el-popover popper-class="calculate-popper" title="添加计算字段" placement="bottom-start" width="880" trigger="manual" v-model="popVisible">
        <div v-if="popVisible" class="popover-content">
          <calculateField ref="expressionref" :analysistype="analysistype" :fieldList="fieldList" :customEventData="customEventData" />
          <div class="popover-btns">
            <el-button size="mini" round @click="cancelExpression">取消</el-button>
            <el-button size="mini" round @click="saveExpression" type="primary"> 确定</el-button>
          </div>
        </div>
        <el-tooltip popper-class="light-tooltip-simple" content="添加计算字段" placement="bottom-start" effect="light" slot="reference">
          <i class="highcolor1 curpointer el-icon-plus" @click="addcustommea" />
        </el-tooltip>
      </el-popover>
    </div>
    <div
      class="field-list"
      :class="{ 'field-list-attribute': analysistype == 'attribute' || (showFieldList && showFieldList.length == 1) }"
      v-if="(showFieldList && showFieldList.length) || keywords"
    >
      <el-input v-model="keywords" size="small" clearable placeholder="请输入关键字" @input="filtKeyup" />
      <el-collapse v-model="collapseNames">
        <div class="list-item" v-for="(listItem, index) in showFieldList" :key="index">
          <el-collapse-item
            class="title-collapse"
            :title="listItem.groupName"
            :name="index"
            :class="{ nonecollapse: showFieldList.length == 1 }"
            :disabled="showFieldList.length == 1"
          >
            <!-- <h4>{{ listItem.groupName }}</h4> -->
            <div class="childs" v-for="(childItem, cidx) in listItem.child" :key="cidx">
              <!-- <el-collapse-item :title="childItem.groupName" :name="index + '-' + cidx"> -->
              <draggable
                :list="childItem.properties"
                :options="childItem.options"
                animation="300"
                @start="ev => moveStart(ev, index, cidx)"
                @end="ev => moveEnd(ev, index, cidx)"
                class="dragArea"
              >
                <template v-for="fieldType in ['NumValueType', 'DateType', 'StringType', 'DetailType']">
                  <div
                    class="dragfielditem"
                    v-for="(fieldItem, fieldidx) in childItem.showProperties[fieldType].showlist"
                    :key="fieldItem.code"
                    :field-code="fieldItem.code"
                    :class="{ undraggable: fieldItem.isDetailData }"
                  >
                    <template>
                      <i v-if="fieldItem.formula" class="iconfont icona-ziduanleixingshuzhiziduanzhuangtaijisuan" style="color: #fa6400;" />
                      <i v-else-if="fieldItem.isDetailData" class="iconfont">[ ]</i>
                      <i v-else-if="!fieldItem.isDetailData" class="iconfont" :class="dataTypeIconDicts[fieldItem.dataType] || 'iconAa'" />
                    </template>
                    <el-tooltip
                      v-if="fieldItem.description"
                      v-model="fieldItem.showTooltip"
                      :key="fieldItem.fieldidx"
                      class="field-tooltip"
                      popper-class="search-field-popper"
                      placement="right-start"
                      :open-delay="0"
                      :close-delay="0"
                      :transition="null"
                    >
                      <div slot="content">{{ fieldItem.description }}</div>
                      <span class="field-name" @mouseleave="fieldItem.showTooltip = !fieldItem.showTooltip">{{ fieldItem.name }}</span>
                    </el-tooltip>
                    <span class="field-name" v-if="!fieldItem.description">{{ fieldItem.name }}</span>

                    <el-popover popper-class="down-popover" placement="bottom-end" width="60" trigger="click" v-model="fieldItem.computeFieldVisible">
                      <ul>
                        <li @click="editField(fieldItem, index, cidx, fieldidx)"><i class="iconfont iconbianji"></i>编辑</li>
                        <li @click="delField(fieldItem, index, cidx, fieldidx)"><i class="iconfont iconshanchu"></i>删除</li>
                      </ul>
                      <i v-if="fieldItem.formula" class="field-i iconfont iconsandian-down-copy" slot="reference" />
                    </el-popover>
                  </div>
                  <div
                    v-show="childItem.showProperties[fieldType].isExpandCommon"
                    class="dragfielditem"
                    v-for="(fieldItem, fieldidx) in childItem.showProperties[fieldType].unCommonProperties"
                    :key="fieldItem.code"
                    :field-code="fieldItem.code"
                  >
                    <i class="iconfont" :class="dataTypeIconDicts[fieldItem.dataType] || 'iconAa'" />
                    <el-tooltip
                      v-if="fieldItem.description"
                      v-model="fieldItem.showTooltip"
                      :key="fieldItem.fieldidx"
                      class="field-tooltip"
                      popper-class="search-field-popper"
                      placement="right-start"
                      :open-delay="0"
                      :close-delay="0"
                      :transition="null"
                    >
                      <div slot="content">{{ fieldItem.description }}</div>
                      <span @mouseleave="fieldItem.showTooltip = !fieldItem.showTooltip">{{ fieldItem.name }}</span>
                    </el-tooltip>
                    <span class="field-name" v-if="!fieldItem.description">{{ fieldItem.name }}</span>
                  </div>
                  <div class="undraggable expendbtn" v-if="childItem.showProperties[fieldType].unCommonProperties.length">
                    <span @click="childItem.showProperties[fieldType].isExpandCommon = !childItem.showProperties[fieldType].isExpandCommon"
                      >{{ childItem.showProperties[fieldType].isExpandCommon ? '收起' : '更多'
                      }}<i :class="childItem.showProperties[fieldType].isExpandCommon ? 'el-icon-arrow-up' : 'el-icon-arrow-down'"></i
                    ></span>
                  </div>
                </template>
              </draggable>
              <!-- </el-collapse-item> -->
            </div>
          </el-collapse-item>
        </div>
      </el-collapse>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import draggable from 'vuedraggable'
import datajs from '@/jsondatas/staticdata.js'
import searchJs from './searchjs'
import comV3Js from '@/components/search/com_v3'
import calculateField from '@/componentsv3/calculateField/index.vue'
/**
 * 字段组件
 * 展示所有已选事件的字段集合，每次事件修改后，得到最新的字段展示数据
 */

export default {
  props: ['chartoption', 'analysistype'],
  data() {
    return {
      keywords: '',
      fieldList: [],
      showFieldList: [],
      collapseNames: [],
      dataTypeIconDicts: datajs.dataTypeIconDicts,

      mouseovertimer: null,
      maxHeight: 0,
      debounce: _.debounce(
        () => {
          this.filtKeyup()
        },
        300,
        {
          trailing: true,
        }
      ),

      popVisible: false,
      customEventData: {},

      // 计算字段
      computeFieldVisible: false,
      computeFields: [],
    }
  },
  components: { draggable, calculateField },
  computed: {
    ...mapState({
      // behaviorMeta: (state) => state.behaviorMeta,
    }),
  },
  async created() {
    this.computeFields = this.chartoption?.searchParam?.computeFields || []
  },
  destroyed() {},
  methods: {
    init() {},
    eventChange(item) {
      this.keywords = ''
      const oldids = this.fieldList.map(x => x.id)
      const addevent = item.find(x => !oldids.includes(x.id))
      this.fieldList = searchJs.initFields(item)
      if (this.computeFields.length) {
        this.computeFields.forEach(x => {
          if (!x.aggregations) {
            x.isCommon = true
            x.isComputedField = true
            x.displayType = 'INTEGER'
            x.usages = ['Measure', 'Group', 'Filter']
            x.aggregations = [
              {
                code: 'sum',
                name: '总和',
              },
              {
                code: 'average',
                name: '均值',
              },
              {
                code: 'max',
                name: '最大值',
              },
              {
                code: 'min',
                name: '最小值',
              },
              {
                code: 'uniqueAvg',
                name: '人均值',
                target: 'user',
              },
              {
                code: 'uniqueAvg',
                name: '店均值',
                target: 'shop',
              },
              {
                code: 'dayAvg',
                name: '日均',
              },
              {
                code: 'monthAvg',
                name: '月均',
              },
            ]
          }
        })
        this.fieldList = searchJs.initComputeFields(this.fieldList, this.computeFields, this.analysistype)
      }
      this.filtKeyup()
      if (!addevent) return
      setTimeout(() => {
        this.addFirstField(addevent)
      }, 20)
    },
    filtKeyup() {
      let copyList = _.cloneDeep(this.fieldList)
      if (this.keywords) {
        const lowercaseKeywords = this.keywords.toLowerCase()
        copyList = copyList.filter(x => {
          x.child = x.child.filter(c => {
            c.properties = c.properties.filter(p => {
              if (p.detailEventProperties && p.detailEventProperties.length) {
                p.detailEventProperties = p.detailEventProperties.filter(
                  dp =>
                    dp.name.toLowerCase().includes(lowercaseKeywords) ||
                    String(p.code)
                      .toLowerCase()
                      .includes(lowercaseKeywords)
                )
                return (
                  p.name.toLowerCase().includes(lowercaseKeywords) ||
                  String(p.code)
                    .toLowerCase()
                    .includes(lowercaseKeywords) ||
                  p.detailEventProperties.length
                )
              } else {
                return (
                  p.name.toLowerCase().includes(lowercaseKeywords) ||
                  String(p.code)
                    .toLowerCase()
                    .includes(lowercaseKeywords)
                )
              }
            })
            return c && c.properties.length
          })
          return x && x.child.length
        })
      }
      this.initFieldList(copyList)
    },
    initFieldList(copyList) {
      this.collapseNames = []
      // 处理数据 得到公有属性
      const publicList = comV3Js.getPublicList(this, copyList)
      this.showFieldList = publicList.map((x, idx) => {
        this.collapseNames.push(idx)
        this.collapseNames.push(idx + '-' + 0)
        let newitem = {}
        // 筛选出明细属性 根据是否有 isDetailData detailEventID
        const filterdetailchild = x.child.filter(c => c.isDetailData || c.detailEventID)
        const unfilterdetailchild = x.child.filter(c => !c.isDetailData && !c.detailEventID)

        // 按数值/!String && !Date 分类，日期/Date，文本/String ，每一类单独计算是否有更多
        const NumValueProperties = unfilterdetailchild.filter(p => ['ID', 'Int', 'Double'].includes(p.dataType))
        const DateProperties = unfilterdetailchild.filter(p => p.dataType == 'Date')
        const StringProperties = unfilterdetailchild.filter(p => !['Date', 'ID', 'Int', 'Double'].includes(p.dataType))

        const numShowList = NumValueProperties.filter(p => this.keywords || p.isCommon)
        const numUnShowList = NumValueProperties.filter(p => !this.keywords && !p.isCommon)
        const dateShowList = DateProperties.filter(p => this.keywords || p.isCommon)
        const dateUnShowList = DateProperties.filter(p => !this.keywords && !p.isCommon)
        const stringShowList = StringProperties.filter(p => this.keywords || p.isCommon)
        const stringUnShowList = StringProperties.filter(p => !this.keywords && !p.isCommon)

        newitem.showProperties = {
          NumValueType: {
            showlist: numShowList,
            unCommonProperties: numUnShowList,
            isExpandCommon: false,
          },
          DateType: {
            showlist: dateShowList,
            unCommonProperties: dateUnShowList,
            isExpandCommon: false,
          },
          StringType: {
            showlist: stringShowList,
            unCommonProperties: stringUnShowList,
            isExpandCommon: false,
          },
          DetailType: {
            showlist: comV3Js.getDetailProperties(filterdetailchild),
            unCommonProperties: [],
            isExpandCommon: false,
          },
        }
        newitem.properties = [
          ...newitem.showProperties.NumValueType.showlist,
          ...newitem.showProperties.NumValueType.unCommonProperties,
          ...newitem.showProperties.DateType.showlist,
          ...newitem.showProperties.DateType.unCommonProperties,
          ...newitem.showProperties.StringType.showlist,
          ...newitem.showProperties.StringType.unCommonProperties,
          ...newitem.showProperties.DetailType.showlist,
        ]
        newitem.properties.forEach(p => {
          p.id = x.id
        })
        newitem.options = {
          group: { name: 'article' + idx + '-' + 0, pull: 'clone' },
          filter: '.undraggable',
          sort: false,
          dragClass: 'dragpointer',
          forceFallback: true,
          fallbackClass: true,
        }
        x.child = [newitem]
        return x
      })
    },
    //开始拖拽
    moveStart(ev, idx, cidx) {
      document.body.classList.add('sortable-chosen')
      this.showFieldList[idx].child[cidx].properties.forEach(x => {
        this.$set(x, 'showTooltip', false)
      })
      // 开始拖拽 触发目标方法
      // 找到拖拽属性
      const fieldcode = ev.item.attributes['field-code'].value
      const findpropertie = this.showFieldList[idx].child[cidx].properties.find(x => x.code == fieldcode)
      const dragStartObj = {
        id: this.showFieldList[idx].id,
        eventname: this.showFieldList[idx].groupName,
        field: findpropertie,
        options: this.showFieldList[idx].child[cidx].options,
      }
      this.Event.$emit('drag-start-measure', dragStartObj)
      this.Event.$emit('drag-start-group', dragStartObj)
    },
    //拖拽结束 //已拖拽到list2的 禁止拖拽
    async moveEnd(ev, idx, cidx) {
      document.body.classList.remove('sortable-chosen')
      // 找到拖拽属性
      const fieldcode = ev.item.attributes['field-code'].value
      const findpropertie = this.showFieldList[idx].child[cidx].properties.find(x => x.code == fieldcode)

      // 拖拽目标类型
      const dragtotype = ev.to.__vue__.$attrs.dragtotype

      const dragStartObj = {
        id: this.showFieldList[idx].id,
        eventname: this.showFieldList[idx].groupName,
        field: findpropertie,
        options: this.showFieldList[idx].child[cidx].options,
        dragtotype,
      }
      this.Event.$emit('drag-end-measure', dragStartObj)
      this.Event.$emit('drag-end-group', dragStartObj)
    },
    // 新增事件 自动增加第一个指标
    addFirstField(event) {
      let findfield = _.cloneDeep(this.showFieldList.find(x => x.id == event.id || !x.id))
      findfield.id = event.id
      findfield.groupName = event.name
      if (!findfield) return
      const firstitem = findfield['child'][0]['properties'][0]
      firstitem.id = event.id
      const dragStartObj = {
        addtype: 'custom',
        id: event.id,
        eventname: findfield.groupName,
        field: firstitem,
      }
      this.Event.$emit('drag-end-measure', dragStartObj)
    },
    // 属性更多收起
    changeExpend(listItem, childItem) {
      childItem.isExpandCommon = !childItem.isExpandCommon
    },

    // 计算字段
    addcustommea() {
      const customMea = this.showFieldList.filter(x => x.code == 'compute')
      this.customEventData = {
        title: '计算字段' + (customMea.length + 1),
      }
      this.popVisible = !this.popVisible
    },
    cancelExpression() {
      this.popVisible = false
    },
    editField(fieldItem, index, cidx, fieldidx) {
      this.propinfo = _.cloneDeep(fieldItem)
      this.popVisible = true
      fieldItem.computeFieldVisible = false
      this.customEventData = {
        code: fieldItem.code,
        title: fieldItem.name,
        formula: fieldItem.formula,
        desc: fieldItem.description,
        eventID: fieldItem.id,
        category: fieldItem.category,
      }
    },
    delField(fieldItem, index, cidx, fieldidx) {
      const findIndex = this.computeFields.findIndex(x => x.code == fieldItem.code)
      this.computeFields.splice(findIndex, 1)
      this.fieldList = searchJs.initComputeFields(this.fieldList, this.computeFields, this.analysistype)
      this.filtKeyup()
      // 删除计算字段时 指标 分组 筛选等 同步删除
      this.Event.$emit('del-computeField', this.computeFields)
    },
    async saveExpression() {
      const expression = await this.$refs['expressionref'].getExpression()
      if (!expression) return
      if (!expression.formula || expression.formula.includes()) {
        this.$message.error('计算字段表达式不能为空！')
        return
      }
      if (!expression.title) {
        this.$message.error('显示名称不能为空！')
        return
      }
      const newitem = {
        name: expression.title,
        code: expression.code || this.getRandomCode(),
        eventID: expression.eventID,
        formula: expression.formula,
        description: expression.desc,
        isCommon: true,
        isComputedField: true,
        dataType: 'Double',
        displayType: 'INTEGER',
        fieldType: 'property',
        category: this.analysistype == 'attribute' ? this.fieldList[0].code : 'event',
        usages: ['Measure', 'Group', 'Filter'],
        aggregations: [
          {
            code: 'sum',
            name: '总和',
          },
          {
            code: 'average',
            name: '均值',
          },
          {
            code: 'max',
            name: '最大值',
          },
          {
            code: 'min',
            name: '最小值',
          },
          {
            code: 'uniqueAvg',
            name: '人均值',
            target: 'user',
          },
          {
            code: 'uniqueAvg',
            name: '店均值',
            target: 'shop',
          },
          {
            code: 'dayAvg',
            name: '日均',
          },
          {
            code: 'monthAvg',
            name: '月均',
          },
        ],
      }
      // 如果有code 更新
      if (expression.code) {
        this.computeFields.forEach((x, i) => {
          if (x.code == newitem.code) {
            this.computeFields[i] = newitem
          }
        })
      } else {
        this.computeFields.push(newitem)
        this.Event.$emit('change-computeFields', this.computeFields)
      }

      this.fieldList = searchJs.initComputeFields(this.fieldList, this.computeFields, this.analysistype)
      this.filtKeyup()

      this.popVisible = false
    },
    getRandomCode() {
      const characters = 'abcdefghijklmnopqrstuvwxyz'
      const randomIndex = Math.floor(Math.random() * characters.length)
      const randomNumber = Math.floor(Math.random() * 900) + 100
      return characters[randomIndex] + randomNumber
    },
    exportComputeFields() {
      return this.computeFields
    },
  },
  mounted() {
    this.Event.$on('event-change', item => {
      this.eventChange(item)
    })
  },
  destroyed() {
    this.Event.$off('event-change')
  },
}
</script>

<style lang="scss" scoped></style>
<style lang="scss">
.dragpointer {
  background: none !important;
  &:active {
    background: none !important;
  }
}
.nonecollapse {
  .el-collapse-item__header {
    cursor: pointer !important;
    .el-collapse-item__arrow {
      display: none;
    }
  }
  .el-collapse-item__wrap {
    .el-collapse-item__arrow {
      display: block;
    }
  }
}
.expendbtn {
  display: flex;
  align-items: center;
  justify-content: flex-start;
  padding-left: 23px;
  margin-bottom: 5px;
  span {
    font-size: 12px;
    color: #7b829e;
    cursor: pointer;
  }
}

.field-list-attribute {
  .el-collapse-item__header {
    display: none;
  }
}
.el-popover__title {
  color: #244159;
}
.el-form-item__error {
  color: #dd4a3a;
}
.calculate-popper {
  i {
    margin-right: 10px;
  }
}
</style>
