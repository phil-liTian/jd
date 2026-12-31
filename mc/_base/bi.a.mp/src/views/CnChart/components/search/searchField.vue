<template>
  <!--  字段  -->
  <div ref="searchfieldref" class="searchItem search-field" :style="{ height: `calc(100% - ${eventList.length * 30 + 73}px)` }">
    <div v-if="fieldList && fieldList.length" class="search-title">
      <h3>字段</h3>
    </div>
    <div
      class="field-list"
      :class="{ 'field-list-attribute': analysistype == 'attribute' || (showFieldList && showFieldList.length == 1) }"
      v-if="(showFieldList && showFieldList.length) || keywords"
    >
      <el-input v-model="keywords" clearable placeholder="请输入关键字" @input="filtKeyup" />
      <el-collapse v-model="collapseNames">
        <div class="list-item" v-for="(listItem, listidx) in showFieldList" :key="listidx">
          <el-collapse-item
            class="title-collapse"
            :title="listItem.groupName"
            :name="listidx"
            :class="{ nonecollapse: showFieldList.length == 1 }"
            :disabled="showFieldList.length == 1"
          >
            <div class="childs" v-for="(childItem, cidx) in listItem.child" :key="cidx">
              <VueDraggable
                v-model="childItem.properties"
                :group="childItem.options.group"
                :filter="childItem.options.filter"
                :sort="childItem.options.sort"
                :forceFallback="childItem.options.forceFallback"
                :fallbackClass="childItem.options.fallbackClass"
                animation="300"
                @start="(ev) => moveStart(ev, listidx, cidx)"
                @end="(ev) => moveEnd(ev, listidx, cidx)"
                class="dragArea"
              >
                <template v-for="fieldType in ['NumValueType', 'DateType', 'StringType']">
                  <div
                    class="dragfielditem"
                    v-for="(fieldItem, fieldidx) in childItem.showProperties[fieldType].showlist"
                    :key="fieldItem.code"
                    :field-code="fieldItem.code"
                    :class="{ undraggable: fieldItem.isDetailData }"
                  >
                    <i v-if="fieldItem.isDetailData" class="iconfont">[ ]</i>
                    <i v-if="!fieldItem.isDetailData" class="iconfont" :class="dataTypeIconDicts[fieldItem.dataType] || 'iconAa'" />
                    <el-tooltip
                      v-if="fieldItem.description"
                      v-model="fieldItem.showTooltip"
                      :key="fieldItem.fieldidx"
                      class="field-tooltip"
                      popper-class="search-field-popper"
                      placement="right-start"
                      :show-after="0"
                      :hide-after="0"
                      :transition="null"
                    >
                      <template #content>{{ fieldItem.description }}</template>
                      <span @mouseleave="fieldItem.showTooltip = false">{{ fieldItem.name }}</span>
                    </el-tooltip>
                    <span v-if="!fieldItem.description">{{ fieldItem.name }}</span>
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
                      :show-after="0"
                      :hide-after="0"
                      :transition="null"
                    >
                      <template #content>{{ fieldItem.description }}</template>
                      <span @mouseleave="fieldItem.showTooltip = false">{{ fieldItem.name }}</span>
                    </el-tooltip>
                    <span v-if="!fieldItem.description">{{ fieldItem.name }}</span>
                  </div>
                  <div class="undraggable expendbtn" v-if="childItem.showProperties[fieldType].unCommonProperties.length">
                    <span @click="childItem.showProperties[fieldType].isExpandCommon = !childItem.showProperties[fieldType].isExpandCommon"
                      >{{ childItem.showProperties[fieldType].isExpandCommon ? '收起' : '更多'
                      }}<i :class="childItem.showProperties[fieldType].isExpandCommon ? 'el-icon-arrow-up' : 'el-icon-arrow-down'"></i
                    ></span>
                  </div>
                </template>
              </VueDraggable>
            </div>
          </el-collapse-item>
        </div>
      </el-collapse>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, watch, computed, onMounted, onBeforeUnmount } from 'vue'
import _ from 'lodash'
import { VueDraggable } from 'vue-draggable-plus'
import bus from '@/plugin/bus.ts'
import datajs from '@/jsondatas/staticdata'
import searchJs from './searchjs'
import comV3Js from '@/components/search/com_v3'

const dataTypeIconDicts = datajs.dataTypeIconDicts
/**
 * 字段组件
 * 展示所有已选事件的字段集合，每次事件修改后，得到最新的字段展示数据
 */

const props = defineProps<{
  analysistype?: any
}>()
const keywords = ref('')
const eventList = ref([])
const fieldList = ref([])
const showFieldList = ref([])
const collapseNames = ref([])
const eventChange = async (item: any) => {
  keywords.value = ''
  eventList.value = item
  const findevent = item.filter((x) => x.selected)
  fieldList.value = await searchJs.initFields(findevent)
  filtKeyup()
}
const filtKeyup = () => {
  let copyList = _.cloneDeep(fieldList.value)
  if (keywords.value) {
    copyList = copyList.filter((x) => {
      x.child = x.child.filter((c) => {
        c.properties = c.properties.filter((p) => p.name.includes(keywords.value) || String(p.code).includes(keywords.value))
        return c && c.properties.length
      })
      return x && x.child.length
    })
  }
  initFieldList(copyList)
}
const initFieldList = (copyList) => {
  collapseNames.value = []
  // 处理数据 得到公有属性
  const publicList = comV3Js.getPublicList(copyList)
  showFieldList.value = publicList.map((x, idx) => {
    collapseNames.value.push(idx)
    collapseNames.value.push(idx + '-' + 0)
    let newitem = {}
    // 按数值/!String && !Date 分类，日期/Date，文本/String ，每一类单独计算是否有更多
    const NumValueProperties = x.child.filter((p) => ['ID', 'Int', 'Double'].includes(p.dataType))
    const DateProperties = x.child.filter((p) => p.dataType == 'Date')
    const StringProperties = x.child.filter((p) => !['Date', 'ID', 'Int', 'Double'].includes(p.dataType))

    const numShowList = NumValueProperties.filter((p) => keywords.value || p.isCommon)
    const numUnShowList = NumValueProperties.filter((p) => !keywords.value && !p.isCommon)
    const dateShowList = DateProperties.filter((p) => keywords.value || p.isCommon)
    const dateUnShowList = DateProperties.filter((p) => !keywords.value && !p.isCommon)
    const stringShowList = StringProperties.filter((p) => keywords.value || p.isCommon)
    const stringUnShowList = StringProperties.filter((p) => !keywords.value && !p.isCommon)

    newitem.showProperties = {
      NumValueType: {
        showlist: comV3Js.getDetailProperties(numShowList),
        unCommonProperties: comV3Js.getDetailProperties(numUnShowList),
        isExpandCommon: false,
      },
      DateType: {
        showlist: comV3Js.getDetailProperties(dateShowList),
        unCommonProperties: comV3Js.getDetailProperties(dateUnShowList),
        isExpandCommon: false,
      },
      StringType: {
        showlist: comV3Js.getDetailProperties(stringShowList),
        unCommonProperties: comV3Js.getDetailProperties(stringUnShowList),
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
    ]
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
}

//开始拖拽
const moveStart = (ev, idx, cidx) => {
  document.body.classList.add('sortable-chosen')
  showFieldList.value[idx].child[cidx].properties.forEach((x) => {
    x.showTooltip = false
  })
  // 开始拖拽 触发目标方法
  // 找到拖拽属性
  const fieldcode = ev.item.attributes['field-code'].value
  const findpropertie = showFieldList.value[idx].child[cidx].properties.find((x) => x.code == fieldcode)
  const dragStartObj = {
    id: showFieldList.value[idx].id,
    eventname: showFieldList.value[idx].groupName,
    field: findpropertie,
    options: showFieldList.value[idx].child[cidx].options,
  }
  bus.emit('drag-start-measure', dragStartObj)
  bus.emit('drag-start-group', dragStartObj)
}
//拖拽结束 //已拖拽到list2的 禁止拖拽
const moveEnd = async (ev, idx, cidx) => {
  document.body.classList.remove('sortable-chosen')
  // 找到拖拽属性
  const fieldcode = ev.item.attributes['field-code'].value
  const findpropertie = showFieldList.value[idx].child[cidx].properties.find((x) => x.code == fieldcode)

  // 拖拽目标类型
  const dragtotype = ev.to.attributes.dragtotype && ev.to.attributes.dragtotype.value

  const dragStartObj = {
    id: showFieldList.value[idx].id,
    eventname: showFieldList.value[idx].groupName,
    field: findpropertie,
    options: showFieldList.value[idx].child[cidx].options,
    dragtotype,
  }
  bus.emit('drag-end-measure', dragStartObj)
  bus.emit('drag-end-group', dragStartObj)
}
// 属性更多收起
const changeExpend = (listItem, childItem) => {
  childItem.isExpandCommon = !childItem.isExpandCommon
}

onMounted(() => {
  bus.on('event-change', (item) => {
    eventChange(item)
  })
})
onBeforeUnmount(() => {
  bus.off('event-change')
})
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
    color: #999;
    cursor: pointer;
  }
}

.field-list-attribute {
  .el-collapse-item__header {
    display: none;
  }
}
</style>
