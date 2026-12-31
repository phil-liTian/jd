<template>
  <div class="searchItem search-event" :class="{ 'empty-search-item': !(conditionTemp && conditionTemp.length) }">
    <div class="search-title">
      <h3>数据源</h3>
      <i class="iconfont iconjia2 highcolor1" @click="dialogVisible = !dialogVisible">
        <div v-if="!conditionTemp.length" class="custom-tooltip-dashed">
          点击 + 添加数据源
          <div class="custom-toolip-arrow"></div>
        </div>
      </i>
    </div>
    <div class="event-list">
      <div class="item" :class="{ selected: item.selected }" v-for="(item, index) in conditionTemp" :key="item.id">
        <div class="name">
          <b class="eventname" v-if="item.metaType == 'event'">事件</b>
          <b class="entityname" v-if="item.metaType == 'entity'">主体</b>
          <b class="bookmarkname" v-if="item.metaType == 'bookmark'">卡片</b>
          <el-tooltip
            :disabled="!(item.name && item.name.length > 12)"
            :enterable="false"
            effect="dark"
            :content="item.name"
            placement="right"
            offset="70"
            :show-after="0"
            :hide-after="0"
            :transition="null"
          >
            <span class="wordellipsis" @click="activeItem(item, index)">{{ item.name }}</span>
          </el-tooltip>
          <div class="right-btns">
            <el-icon><Close @click="delEvent(index)" /></el-icon>
            <el-popover v-model:visible="item.eventvisible" popper-class="eventope-pop nopadding" placement="bottom" :hide-after="0" width="55" trigger="click">
              <div v-if="item.chartSetting" class="event-oprates">
                <div class="ope-item">
                  <el-popover
                    v-model:visible="item.renamevisible"
                    popper-class="rename-pop "
                    :teleported="false"
                    placement="right-start"
                    width="330"
                    trigger="click"
                  >
                    <div class="event-item" v-if="item">
                      <div class="field-item">
                        <label>重命名</label>
                        <el-input v-model="item.chartSetting.eventSet.rename.renameValue" />
                      </div>
                      <div class="field-item">
                        <label>原名</label>
                        <span>{{ item.chartSetting.eventSet.rename.originalValue }}</span>
                      </div>
                    </div>
                    <div class="align_r">
                      <el-button size="small" type="primary" round @click="submitRename(index)">确定</el-button>
                    </div>
                    <template #reference>
                      <div class="dis_flex">
                        <span> 重命名 </span>
                        <el-icon><ArrowRight /></el-icon>
                      </div>
                    </template>
                  </el-popover>
                </div>
                <div class="ope-item">
                  <span @click="copyEvent(item)">复制</span>
                </div>
                <div class="ope-item" v-if="item.metaType == 'bookmark'">
                  <span @click="updateBookmark(item)">更新</span>
                </div>
                <div class="ope-item" v-if="item.metaType == 'bookmark'">
                  <span @click="edit(item)">编辑</span>
                </div>
              </div>
              <template #reference>
                <el-icon><CaretBottom /></el-icon>
              </template>
            </el-popover>
          </div>
        </div>
      </div>
    </div>
  </div>

  <el-dialog class="unbodypadding" v-model="dialogVisible" title="选择数据源" :width="800" trigger="click">
    <dataSource ref="dataSourceRef" v-if="dialogVisible" />
    <template #footer>
      <div class="dialog-footer">
        <el-button @click="dialogVisible = false" round>取 消</el-button>
        <el-button type="primary" @click="submit" round>确 定</el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import _ from 'lodash'
import { useRouter, useRoute } from 'vue-router'
import bus from '@/plugin/bus.ts'
import BI_config from '@/utils/config'
import { getComplexreportMetadataDetail } from '@/api/biapi'
import dataSource from './dataSource.vue'
import storeSheet from '@/stores/sheet'
const sheetStore = storeSheet()
const route = useRoute()

const props = defineProps<{
  propsCnChartOption?: any
}>()
const emit = defineEmits(['namechange', 'eventchange'])

const dialogVisible = ref(false)
const conditionTemp = ref([])
const dataSourceRef = ref()

const init = () => {
  conditionTemp.value = props.propsCnChartOption.map((x) => {
    x.eventvisible = false
    x.name = x.chartSetting.nameCN || x.name
    return x
  })
  const findSelected = conditionTemp.value.find((x) => x.selected)
  if (!findSelected) {
    setTimeout(() => {
      emitEvent()
    }, 50)
  }
}
const changeEvent = (idx: number) => {}
const delEvent = (idx: any) => {
  conditionTemp.value.splice(idx, 1)
  emitEvent()
}
const submit = ({ type, item }) => {
  const getCheckEvent = type == 'copy' ? _.cloneDeep(item) : dataSourceRef.value.exportCheckEvent()
  if (!getCheckEvent) return
  if (getCheckEvent) {
    let customid = ''
    if (getCheckEvent.metaType === 'event') {
      customid = `${getCheckEvent.metaType}_${getCheckEvent.id}_${Date.now()}`
    }
    if (getCheckEvent.metaType === 'entity') {
      customid = `${getCheckEvent.metaType}_${getCheckEvent.code}_${Date.now()}`
    }
    if (getCheckEvent.metaType === 'bookmark') {
      const id = getCheckEvent.customid ? getCheckEvent.customid.split('_')[1] : getCheckEvent.id
      customid = `${getCheckEvent.metaType}_${id}_${Date.now()}`
    }

    conditionTemp.value.forEach((x) => (x.selected = false))
    getCheckEvent.selected = true
    getCheckEvent.customid = customid
    if (type == 'copy') {
      getCheckEvent.name = getCheckEvent.name + '_副本'
      if (getCheckEvent.metaType !== 'bookmark') {
        getCheckEvent.searchParam = null
        getCheckEvent.searchRes = null
      }
      const rename = getCheckEvent.chartSetting.eventSet.rename
      getCheckEvent.chartSetting.eventSet.rename = {
        originalValue: rename.originalValue,
        renameValue: rename.renameValue + '_副本',
      }
      getCheckEvent.chartSetting.nameCN = rename.renameValue + '_副本'
    } else {
      getCheckEvent.chartSetting = {
        nameCN: '',
        eventSet: {
          rename: {
            originalValue: getCheckEvent.name,
            renameValue: getCheckEvent.name,
          },
        },
        ...getCheckEvent.chartSetting,
      }
    }
    conditionTemp.value.push(getCheckEvent)
  }
  dialogVisible.value = false
  emitEvent()
}
const activeItem = _.debounce(
  (item, idx) => {
    const findIndex = conditionTemp.value.findIndex((x) => x.selected)
    if (findIndex === idx) return
    conditionTemp.value.forEach((x, i) => {
      x.selected = i === idx
    })
    emitEvent()
  },
  200,
  {
    trailing: true,
  },
)
const submitRename = (idx: number) => {
  conditionTemp.value[idx].renamevisible = false
  conditionTemp.value[idx].eventvisible = false
  conditionTemp.value[idx].name = conditionTemp.value[idx].chartSetting.eventSet.rename.renameValue
  conditionTemp.value[idx].chartSetting.nameCN = conditionTemp.value[idx].chartSetting.eventSet.rename.renameValue

  emit('namechange', { item: _.cloneDeep(conditionTemp.value), idx })
}
const copyEvent = (item) => {
  item.eventvisible = false
  submit({ type: 'copy', item })
}
const edit = (item) => {
  const id = item.customid.split('_')[1]
  const url = `${BI_config.analysisUrl}${BI_config.analysisProxy}/${item.category}/${route.query.projectID}/${id}`
  window.open(url, '_blank')
}
const updateBookmark = (item) => {
  const id = item.customid.split('_')[1]
  getComplexreportMetadataDetail(id).then((v) => {
    const info = { ...v.data, metaType: 'bookmark' }
    const definition = JSON.parse(info.definition)
    item.chartSetting = {
      ...definition.settings,
      eventSet: item.chartSetting.eventSet,
      nameCN: item.chartSetting.nameCN,
    }
    item.searchParam = definition.parameter
    conditionTemp.value.forEach((x) => {
      x.selected = false
      x.eventvisible = false
    })
    item.selected = true
    emitEvent(true)
  })
}

const emitEvent = (isUpdate?: any) => {
  let findselected = conditionTemp.value.find((x) => x.selected)
  if (!findselected && conditionTemp.value[0]) {
    conditionTemp.value[0].selected = true
    findselected = conditionTemp.value[0]
  }
  emit('eventchange', { item: _.cloneDeep(conditionTemp.value), isinit: false, isUpdate })
  if (findselected && findselected.metaType !== 'bookmark') {
    bus.emit('event-change', conditionTemp.value)
  }

  // 更新卡片 同步卡片定义参数
  if (isUpdate) {
    const cnChartOptions = sheetStore.cnCardData
    let finditem = cnChartOptions.find((x) => x.customid == findselected.customid)
    finditem.searchParam = findselected.searchParam
    finditem.chartSetting = findselected.chartSetting
    bus.emit('sync-cnparams', cnChartOptions)
  }
}

onMounted(() => {
  init()
})
</script>

<style lang="scss" scoped>
.search-event {
  .event-list {
    .item {
      &.selected .name {
        background: #ebeef5;
      }
      &:hover {
        .name {
          background: #ebeef5;
          .right-btns {
            opacity: 1;
          }
        }
      }
      .name {
        width: 100%;
        justify-content: space-between;
        background: #fff;
        cursor: pointer;
        padding-left: 0;
        padding-right: 5px;
        span {
          flex: 1;
        }
        .el-icon {
          color: #999;
          &:hover {
            @include high_color1($highcolor-cheng);
          }
        }
        b {
          border-radius: 15px;
          border: 1px solid #67c23a;
          color: #67c23a;
          padding: 0 5px;
          font-size: 12px;
          height: 20px;
          line-height: 19px;
          font-weight: normal;
          margin-right: 4px;
          background: #fff;
          &.eventname {
            border: 1px solid #409eff;
            color: #409eff;
            transform: scale(0.88);
          }
          &.entityname {
            border: 1px solid #67c23a;
            color: #67c23a;
            transform: scale(0.88);
          }
          &.bookmarkname {
            border: 1px solid #ff8500;
            color: #ff8500;
            transform: scale(0.88);
          }
        }
        .right-btns {
          position: absolute;
          right: 10px;
          opacity: 0;
          background: #ebeef5;
          border-radius: 20px;
          padding-right: 5px;
          display: flex;
          align-items: center;
        }
      }
    }
  }
}
.rename-pop {
  .event-item {
    .field-item {
      display: flex;
      align-items: center;
      line-height: 36px;
      label {
        flex-shrink: 0;
        width: 60px;
      }
    }
  }
}
</style>

<style lang="scss">
.eventope-pop {
  min-width: 90px !important;
  .event-oprates {
    padding: 10px 0;
    .ope-item {
      padding: 0 10px;
      &:hover {
        @include high_color1($highcolor-cheng);
      }
      span {
        cursor: pointer;
        height: 32px;
        line-height: 32px;
        display: block;
        width: 100%;
      }
    }
  }
}
</style>
