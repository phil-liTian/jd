<template>
  <div class="addtag-layer">
    <div class="left-tree">
      <el-tree
        ref="treeList"
        :data="treeData"
        :props="defaultProps"
        node-key="id"
        :expand-on-click-node="false"
        auto-expand-parent
        :default-expanded-keys="expandedKeys"
        @node-click="nodeClick"
      >
        <template #default="{ node, data }">
          <div :class="{ 'active-node': labelInfo.id == data.id && labelInfo.label == data.label }">
            <span>
              {{ data.label }}
            </span>
          </div>
        </template>
      </el-tree>
    </div>
    <div class="layer-right">
      <el-input
        v-if="tagValueList.length || tagkeywords"
        clearable
        placeholder="请输入关键字"
        prefix-icon="el-icon-search"
        v-model="tagkeywords"
        @input="tagInput"
      ></el-input>
      <el-collapse v-model="checkedIds" @change="handleChange">
        <template v-for="item in showTagList">
          <div class="tag-value-single" v-if="item.isSingleValue">
            <el-checkbox v-model="item.checked" @change="handleCheckboxChange"></el-checkbox>
            <span>{{ item.label }}</span>
            <b v-if="item.isGroupLabel">跨项目</b>
          </div>
          <el-collapse-item v-if="!item.isSingleValue" :title="item.label" :name="item.id">
            <template #title>
              <span>{{ item.label }}</span>
              <b v-if="item.isGroupLabel">跨项目</b>
            </template>
            <div class="tag-value-list" :key="item.collapseKey">
              <el-input
                v-if="item.showList.length || item.keywords"
                size="mini"
                clearable
                placeholder="请输入关键字"
                prefix-icon="el-icon-search"
                v-model="item.keywords"
                @input="onInput(item.id, item.keywords)"
                style="width: 200px; margin-bottom: 5px"
              ></el-input>
              <div v-for="(subItem, index) in item.showList" :key="index">
                <el-checkbox v-model="subItem.checked" @change="handleCheckboxChange"></el-checkbox>
                <span>{{ subItem.label }}</span>
              </div>
            </div>
          </el-collapse-item>
        </template>
      </el-collapse>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, computed, watch } from 'vue'
import _ from 'lodash'
import { postLabelValueList } from '@/api/common'

const props = defineProps(['tagSetType', 'labelOptions', 'proptag'])

const treeData = ref([])
const leftTreeData = ref([])
const defaultProps = reactive({
  children: 'children',
  label: 'label',
})
const defaultId = reactive({
  default: -101,
  thirdParty: -102,
  thirdparty: -102,
  custom: -103,
})
const expandedKeys = ref([])
const labelInfo = ref('')
const showTagList = ref([])
const tagValueList = ref([])
const tagkeywords = ref('')
const copyCheckedIds = ref([])
const checkedIds = ref([])
const allValues = ref({})

onMounted(() => {
  init()
})

const init = () => {
  treeData.value = addParentId(props.labelOptions)
}

const addParentId = (list = [], value, parentNode) => {
  return list.map((node) => {
    const children = addParentId(node.children, node.value || value, node)
    const newcode = node.value || value

    let id = node.id
    if (id == 0) {
      id = defaultId[newcode]
    }
    let tagChildren = children.filter((x) => x.isTag)
    let untagChildren = children.filter((x) => !x.isTag)
    return {
      ...node,
      children: untagChildren,
      tagChildren,
      id,
    }
  })
}

const getAllTagChildren = (node) => {
  let allTagChildren = [...(node.tagChildren || [])]
  if (node.children && node.children.length > 0) {
    node.children.forEach((child) => {
      allTagChildren = allTagChildren.concat(getAllTagChildren(child))
    })
  }
  return allTagChildren
}

const nodeClick = (node) => {
  labelInfo.value = node
  expandedKeys.value = [node.labelCategoryID]

  const allTagChildren = getAllTagChildren(node)
  tagValueList.value = allTagChildren.map((x) => {
    if (!x.showList) {
      x.showList = []
    }
    x.collapseKey = Date.now() + Math.floor(100000 + Math.random() * 900000)
    if (x.isSingleValue) {
      x.checked = isTagChecked({ id: x.id, group: x.label, value: x.label })
    }
    return x
  })
  getFilterTagList()
}

const getValueList = async (labelID, keywords) => {
  const param = {
    actor: 'user',
    labelID: labelID,
    fuzzyName: keywords || '',
    limit: 25,
  }
  const res = await postLabelValueList(param)
  return res && res.data
}

const handleChange = async (val) => {
  const addId = difference(val, copyCheckedIds.value)
  if (addId && addId.length) {
    copyCheckedIds.value.push(addId[0])
    const vals = await getValueList(addId[0])

    let findItem = tagValueList.value.find((x) => x.id == addId[0])
    findItem.showList = vals.map((x) => {
      return { label: x, checked: isTagChecked({ id: findItem.id, group: findItem.label, value: x }) }
    })
    let findShowItem = showTagList.value.find((x) => x.id == addId[0])
    findShowItem.showList = vals.map((x) => {
      return { label: x, checked: isTagChecked({ id: findItem.id, group: findItem.label, value: x }) }
    })
  }
}

const tagInput = _.debounce(() => {
  getFilterTagList()
}, 500)

const onInput = _.debounce((id, keywords) => {
  inputChange(id, keywords)
}, 500)

const getFilterTagList = () => {
  if (tagkeywords.value) {
    showTagList.value = tagValueList.value.filter((x) => {
      return x.label.toLowerCase().includes(tagkeywords.value.toLowerCase())
    })
  } else {
    showTagList.value = _.cloneDeep(tagValueList.value)
  }
}

const inputChange = async (id, keywords) => {
  const vals = await getValueList(id, keywords)
  let findItem = tagValueList.value.find((x) => x.id == id)
  findItem.showList = vals.map((x) => {
    return { label: x, checked: isTagChecked({ id: findItem.id, group: findItem.label, value: x }) }
  })
  let findShowItem = showTagList.value.find((x) => x.id == id)
  findShowItem.showList = vals.map((x) => {
    return { label: x, checked: isTagChecked({ id: findItem.id, group: findItem.label, value: x }) }
  })
}

const isTagChecked = (item) => {
  const tags = props.proptag.tags
  const issame = tags.find((x) => item.id == x.id && item.group == x.group && (item.value == x.value || !x.value))
  return issame ? true : false
}

const difference = (newarr, oldarr) => {
  return newarr.filter((item) => !oldarr.includes(item))
}

const handleCheckboxChange = () => {
  // 在 Vue 3 中，不再需要 $forceUpdate
}

const exportTags = () => {
  let param = []
  showTagList.value.forEach((x) => {
    if (x.isSingleValue && x.checked) {
      param.push({
        group: x.label,
        id: x.id,
        mode: 'current',
        value: '',
      })
    } else {
      x.showList.forEach((c) => {
        if (c.checked) {
          param.push({
            group: x.label,
            id: x.id,
            mode: 'current',
            value: c.label,
          })
        }
      })
    }
  })

  return param
}

// 如果需要暴露方法给父组件使用，可以使用 defineExpose
defineExpose({
  exportTags,
})
</script>

<style lang="scss" scoped>
.addtag-layer {
  height: 320px;
  overflow: auto;
  display: flex;
  .left-tree {
    flex-shrink: 0;
    width: 240px;
    height: calc(100% - 0px);
    overflow-y: auto;
    padding-right: 10px;
    border-right: 1px solid #e8ecf6;
    .el-tree {
      border: none;
    }
  }
  .layer-right {
    width: calc(100% - 260px);
    margin-left: 10px;
    height: 100%;
    :deep(.el-collapse) {
      margin-top: 15px;
      border: none;
      height: calc(100% - 50px);
      overflow-y: auto;
      .tag-value-single {
        line-height: 32px;
        .el-checkbox {
          margin-right: 5px;
        }
        b {
          flex-shrink: 0;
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
      .el-collapse-item {
        .el-collapse-item__header {
          position: relative;
          padding-left: 15px;
          height: 32px;
          line-height: 32px;
          border-bottom: none;
          .el-collapse-item__arrow {
            position: absolute;
            left: 0;
          }
          span {
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
          }
          b {
            flex-shrink: 0;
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
        .el-collapse-item__wrap {
          border: none;
          .el-collapse-item__content {
            padding-bottom: 5px;
            padding-left: 15px;
          }
        }
        .tag-value-list {
          .el-checkbox {
            margin-right: 5px;
          }
        }
      }
    }
  }
}
:deep(.el-tree) {
  .el-tree-node__content {
    position: relative;
    height: 36px;
    &:hover {
      .tag-set {
        display: inline-block;
      }
    }
  }
}
.active-node {
  @include high_color1($highcolor-cheng);
}
.tag-set {
  width: 20px;
  height: 20px;
  position: absolute;
  right: 0;
  cursor: pointer;
  display: none;
  font-size: 18px;
  &:hover {
    @include high_color1($highcolor-cheng);
  }
}
.setbox {
  width: 100px;
  position: fixed;
  z-index: 999;

  background: #fff;
  border-radius: 4px;
  border: 1px solid #ebeef5;
  padding: 12px;
}
.tag-set-btns {
  li {
    line-height: 28px;
    cursor: pointer;
    color: #666;
    &:hover {
      @include high_color1($highcolor-cheng);
    }
  }
}
</style>
