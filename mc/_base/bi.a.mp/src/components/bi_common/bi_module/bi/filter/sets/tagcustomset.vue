<template>
  <el-popover popper-class="tagset" placement="bottom" width="800" :visible="tagitem.visible">
    <div class="tagsetPop" :key="popkey">
      <div class="tagsetcustom">
        <div class="qiebox" style="display: none" v-show="tagitem && tagitem.tagCombinations && tagitem.tagCombinations.length > 1">
          <div class="qieboxin"><span>且</span></div>
        </div>
        <div v-for="(column, colidx) in tagitem.tagCombinations" :key="colidx" class="column">
          <el-select v-model="column.operator" @change="taginchange">
            <el-option label="在...之间" value="tag_in"></el-option>
            <el-option label="不在...之间" value="tag_not_in"></el-option>
          </el-select>
          <div class="rowbox">
            <span v-for="(row, rowidx) in column.tags" :key="rowidx" class="row">
              <span class="rowtg">{{ row.group == row.value ? row.group : `${row.group}:${row.value}` }}<s @click="delrow(row, colidx, rowidx)">删除</s></span>
              <i>或</i>
            </span>

            <el-popover
              v-if="column.tags.length == 0"
              popper-class="batchpop"
              title="添加标签"
              placement="bottom"
              width="600"
              trigger="click"
              v-model:visible="column.tagpopvisible"
            >
              <div class="batchpopbox">
                <addtaglayer
                  v-if="column.tagpopvisible"
                  :ref="(el) => setRef(el, 'addtaglayerref')"
                  :key="tagLabelKey + '1'"
                  tagSetType="tagCombinations"
                  :labelOptions="labelOptions"
                  :proptag="column"
                />
                <div class="popover-btns">
                  <el-button size="mini" round @click="column.tagpopvisible = false">取消</el-button>
                  <el-button size="mini" round @click="savetag(colidx, 'addtaglayerref')" type="primary">确定</el-button>
                </div>
              </div>
              <template #reference>
                <el-button class="button-space-between" style="width: 250px; color: #c0c4cc !important">
                  <span>请选择标签</span><el-icon><ArrowDown /></el-icon>
                </el-button>
              </template>
            </el-popover>
            <div v-if="column.tags.length > 0" class="huo">
              <el-popover popper-class="batchpop" title="添加标签" placement="bottom" width="600" trigger="click" v-model:visible="column.huopopover">
                <div class="batchpopbox">
                  <addtaglayer
                    v-if="column.huopopover"
                    :ref="(el) => setRef(el, 'addtaglayerhuoref')"
                    :key="tagLabelKey + '2'"
                    tagSetType="tagCombinations"
                    :labelOptions="labelOptions"
                    :proptag="column"
                  />
                  <div class="popover-btns">
                    <el-button size="mini" round @click="column.huopopover = false">取消</el-button>
                    <el-button size="mini" round @click="savetag(colidx, 'addtaglayerhuoref')" type="primary">确定</el-button>
                  </div>
                </div>
                <template #reference>
                  <el-button key="1">或</el-button>
                </template>
              </el-popover>
            </div>
            <div v-if="column.tags.length > 0 && colidx + 1 == tagitem.tagCombinations.length" class="qie">
              <el-popover popper-class="batchpop" title="添加标签" placement="bottom" width="600" trigger="click" v-model:visible="column.qiepopover">
                <div class="batchpopbox">
                  <addtaglayer
                    v-if="column.qiepopover"
                    :ref="(el) => setRef(el, 'addtaglayerqieref')"
                    :key="tagLabelKey + '3'"
                    tagSetType="tagCombinations"
                    :labelOptions="labelOptions"
                    :proptag="column"
                  />
                  <div class="popover-btns">
                    <el-button size="mini" round @click="column.qiepopover = false">取消</el-button>
                    <el-button size="mini" round @click="savetag(colidx, 'addtaglayerqieref', 'qie')" type="primary">确定</el-button>
                  </div>
                </div>
                <template #reference>
                  <el-button key="2">且</el-button>
                </template>
              </el-popover>
            </div>
          </div>
        </div>
      </div>
      <div class="dialog-footer" @click="popclick">
        <el-button @click="cancel">取消</el-button>
        <el-button type="primary" @click="savetime">确定</el-button>
      </div>
    </div>
    <template #reference>
      <i @click="tagitem.visible = !tagitem.visible" class="setbtn">设置</i>
    </template>
  </el-popover>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, nextTick, computed } from 'vue'
import _ from 'lodash'
import { ArrowDown } from '@element-plus/icons-vue'
import { getLabelOptionsForFilter } from '@/api/common'
import addtaglayer from './addtaglayer.vue'

const props = defineProps(['tag'])
const emit = defineEmits(['changetag'])

const copytag = ref('')
const tagitem = ref({})
const historyDays = ref(null)
const popkey = ref(0)

const cascaderKey = ref(1)
const labelOptions = ref([])
const allLabels = reactive({})
const cascaderval = ref([])
const cascaderLoading = ref(false)
const cascaderProps = reactive({
  value: 'newvalue',
  label: 'label',
  children: 'children',
})
const tagLabelKey = ref(0)

// 组件 refs
const refs = reactive({
  addtaglayerref: ref(null),
  addtaglayerhuoref: ref(null),
  addtaglayerqieref: ref(null),
})
const setRef = (el, type) => {
  if (el) {
    refs[type] = el
  }
}

onMounted(async () => {
  tagitem.value = _.cloneDeep(props.tag)
  tagitem.value.tagCombinations =
    tagitem.value.tagCombinations && tagitem.value.tagCombinations.length > 0
      ? tagitem.value.tagCombinations.map((x) => {
          x.huopopover = false
          x.qiepopover = false
          return x
        })
      : [
          {
            operator: 'tag_in',
            tags: [],
            huopopover: false,
            qiepopover: false,
          },
        ]
  copytag.value = _.cloneDeep(tagitem.value)
  if (tagitem.value.dataType == 'Tag' && labelOptions.value.length == 0) {
    await getLabelOptions()
  }
})

const tagSearch = () => {}
const multSelect = () => {}

const popclick = () => {
  tagitem.value.tagCombinations.forEach((item) => {
    item.huopopover = false
    item.qiepopover = false
  })
  popkey.value++
}

const taginchange = () => {
  nextTick()
}

const tagSelect = (item, idx, type) => {
  if (item.length > 0) {
    let category = item[0]
    let fullName
    if (category == 'third') {
      let tag = item.pop()
      fullName = `${tag}`
    } else {
      fullName = item.join(':')
      fullName = allLabels[fullName]
    }
    addTag(fullName, idx, type)
  }
}

const addTag = (fullName, idx, type) => {
  let item = allLabels[fullName]
  if (!item) return
  let taglist = {
    mode: 'current',
    group: item.group,
    value: item.value,
  }
  taglist.id = item.id
  taglist.visible = false
  taglist.preset = 'current'
  item.disabled = true
  if (type) {
    const list = {
      operator: 'tag_in',
      tags: [taglist],
      huopopover: false,
      qiepopover: false,
    }
    tagitem.value.tagCombinations.push(list)
  } else {
    tagitem.value.tagCombinations[idx].tags.push(taglist)
  }
  tagitem.value.tagCombinations[idx].huopopover = false
  tagitem.value.tagCombinations[idx].qiepopover = false
  nextTick()
  popkey.value++
  cascaderval.value = []
}

const getLabelOptions = async () => {
  cascaderLoading.value = true
  let param = { actor: tagitem.value.category }
  let res = await getLabelOptionsForFilter(param)

  const processNode = (x) => {
    x.newvalue = x.group ? (x.value ? `${x.group}:${x.value}` : x.group) : x.value
    if (x.children && Array.isArray(x.children)) {
      x.children.forEach((c) => processNode(c))
    }
  }
  res.data.forEach((x) => processNode(x))

  labelOptions.value = res.data
  flatTag()
  tagitem.value.tagCombinations = tagitem.value.tagCombinations || []
  tagitem.value.tagCombinations.forEach((item) => {
    item.tags.forEach((tag) => {
      let fullName = getTagFullName(tag)
      if (allLabels[fullName]) {
        allLabels[fullName].disabled = true
      }
    })
  })
  cascaderLoading.value = false
}

const flatTag = () => {
  let loop = (option, parentValue) => {
    if (option.children && option.children.length > 0) {
      let v = parentValue != null ? `${parentValue}:${option.newvalue}` : option.newvalue
      option.children.forEach((x) => loop(x, v))
    } else {
      let fullName = getTagFullName(option)
      allLabels[fullName] = option
      if (option.group != 'CRM' && option.group != '企微') {
        allLabels[`${parentValue}:${option.newvalue}`] = fullName
      }
    }
  }
  for (let option of labelOptions.value) {
    loop(option, null)
  }
}

const getTagFullName = (tag) => {
  if (tag.group == 'CRM' || tag.group == '企微') {
    return `${tag.group}:${tag.value}`
  } else {
    return tag.group == tag.value ? tag.value : `${tag.group}:${tag.value}`
  }
}

const istooltip = (item) => {
  const w = getWordsWidth2(item.label)
  return item.isGroupLabel ? w > 130 : w > 140
}

const getWordsWidth2 = (v) => {
  const w = String(v).replace(/[-._]/g, 'a')
  return w.replace(/[\u0391-\uFFE5]/g, 'aa').length * 6.6 + 10
}

const delrow = (item, colidx, rowidx) => {
  tagitem.value.tagCombinations[colidx].tags.splice(rowidx, 1)
  if (tagitem.value.tagCombinations[colidx].tags.length == 0 && tagitem.value.tagCombinations.length > 1) {
    tagitem.value.tagCombinations.splice(colidx, 1)
  }
  let fullName = item.group == item.value ? item.group : `${item.group}:${item.value}`
  let label = allLabels[fullName]
  if (label) {
    label.disabled = false
  }
  nextTick()
}

const formatlabels = () => {
  for (let label in allLabels) {
    if (allLabels[label].disabled) {
      allLabels[label].disabled = false
    }
  }
  tagitem.value.tagCombinations.forEach((item) => {
    item.tags.forEach((tag) => {
      let fullName = tag.group == tag.value ? tag.group : `${tag.group}:${tag.value}`
      let label = allLabels[fullName]
      if (label) {
        label.disabled = true
      }
    })
  })
  nextTick()
}

const savetag = (idx, layerref, type) => {
  const tags = refs[layerref] && refs[layerref].exportTags()

  let itemTags = tagitem.value.tagCombinations[idx]
  let newtags = []
  tags.forEach((x) => {
    const findSame = itemTags.tags.find((c) => c.id == x.id && c.group == x.group && (c.value == x.value || !x.value))
    if (!findSame) {
      let newTag = {
        mode: 'current',
        group: x.group,
        value: x.value,
        id: x.id,
        visible: false,
        preset: 'current',
      }
      const splitGroup = x.group && x.group != x.value && x.group.split(':')
      if (splitGroup) {
        newTag.newvalue = splitGroup ? (x.value ? `${splitGroup[0]}:${x.value}` : splitGroup[0]) : x.value
      }
      newtags.push(newTag)
    }
  })
  if (type) {
    const list = {
      operator: 'tag_in',
      tags: newtags,
      huopopover: false,
      qiepopover: false,
    }
    tagitem.value.tagCombinations.push(list)
  } else {
    itemTags.tags = itemTags.tags.concat(newtags)
  }
  tagitem.value.tagCombinations[idx].tagpopvisible = false
  tagitem.value.tagCombinations[idx].huopopover = false
  tagitem.value.tagCombinations[idx].qiepopover = false
  tagLabelKey.value++
  emit('changetag', tagitem.value)
}

const cancel = () => {
  tagitem.value = _.cloneDeep(copytag.value)
  tagitem.value.visible = false
  formatlabels()
}

const savetime = () => {
  tagitem.value.visible = false
  copytag.value = _.cloneDeep(tagitem.value)
}
</script>

<style lang="scss" scoped>
.tagset {
  .tagsetPop {
    max-width: 900px;
    .tagsetcustom {
      height: auto;
      position: relative;
      margin-left: 10px;
      .qiebox {
        width: 18px;
        height: 100%;
        position: absolute;
        padding: 15px 0 20px;
        box-sizing: border-box;
        top: 0;
        left: 0;
        .qieboxin {
          width: 100%;
          height: 100%;
          border-left: 1px solid #ccc;
          span {
            width: 24px;
            height: 24px;
            display: inline-block;
            text-align: center;
            line-height: 24px;
            font-size: 12px;
            background: #efefef;
            border: 1px solid #ccc;
            position: absolute;
            top: 50%;
            left: -12px;
            margin-top: -15px;
          }
        }
      }
      .column {
        margin: 15px 0 0 20px;
        display: flex;
        &:nth-child(2) {
          margin-top: 5px;
        }
        > .el-select {
          margin-right: 10px;
          flex-shrink: 0;
          width: 190px;
        }
        .rowbox {
          display: flex;
          align-items: center;
          flex-wrap: wrap;
        }
        .row {
          display: flex;
          line-height: 24px;
          margin-bottom: 5px;
          align-items: center;
          .rowtg {
            display: inline-block;
            height: 30px;
            line-height: 30px;
            background: #e9f3ff;
            border: 1px solid #cdd6e1;
            color: #333;
            border-radius: 20px;
            font-size: 14px;
            padding: 0 8px;
            margin: 0 5px;
            white-space: nowrap;
            position: relative;
            cursor: pointer;
            s {
              display: none;
            }
            &:hover {
              s {
                display: inline-block;
                width: 100%;
                height: 30px;
                line-height: 28px;
                padding-top: 1px;
                border-radius: 20px;
                position: absolute;
                top: 0;
                left: 0;
                background: #ccc;
                text-align: center;
              }
            }
          }
          > i {
            flex-shrink: 0;
            display: inline-block;
            font-style: normal;
            height: 24px;
            line-height: 22px;
          }
          &:last-of-type {
            > i {
              display: none;
            }
          }
        }
        .huo,
        .qie {
          display: inline-block;
          position: relative;
          margin: 0 5px;
          margin-bottom: 5px;
          .el-tag {
          }
          :deep(.el-popover__reference-wrapper) {
            .el-button {
              padding: 8px 11px;
              @include high_bg1($highcolor-cheng);
              color: #fff;
            }
          }
          // .el-cascader {
          //   position: absolute;
          //   left: 0;
          //   z-index: 2;
          //   ::v-deep .el-input {
          //     width: 36px;
          //     opacity: 0;
          //     .el-input__suffix {
          //       width: 100%;
          //       right: 0;
          //     }
          //   }
          // }
        }
        .el-tag {
          margin: 0 1px 0 0;
          cursor: pointer;
          @include high_bg1($highcolor-cheng);
          color: #fff;
          border-radius: 4px;
          font-size: 14px;
        }
      }
    }
  }
}
:deep(.el-loading-mask) {
  .el-loading-spinner {
    margin-top: -14px;
    i {
      font-size: 20px;
      color: #999;
    }
  }
}
.setbtn {
  @include high_color1($highcolor-cheng);
  cursor: pointer;
  margin-top: 5px;
}
</style>
<style lang="scss">
.filter-string-cascader {
  .el-cascader-menu {
    .el-cascader-menu__wrap {
      .el-cascader-menu__list {
        .el-cascader-node {
          .el-cascader-node__label {
            width: 180px;
            padding: 0;
            display: flex;
            align-items: center;
            span {
              overflow: hidden;
              text-overflow: ellipsis;
              white-space: nowrap;
            }
            b {
              color: #468cff;
              background: rgba(70, 140, 255, 0.2);
              font-size: 12px;
              padding: 2px 5px;
              height: 20px;
              line-height: 20px;
              font-weight: normal;
              margin-left: 3px;
            }
          }
        }
      }
    }
  }
}
</style>
