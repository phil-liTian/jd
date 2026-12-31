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
        size="small"
        clearable
        placeholder="请输入关键字"
        prefix-icon="el-icon-search"
        v-model="tagkeywords"
        @input="tagInput"
      ></el-input>
      <ul class="tag-list">
        <li v-for="subItem in showTagList" :key="subItem.id" :class="{ isdisabled: subItem.disabled }" @click="checkItem(subItem)">
          <span>{{ subItem.label }}</span>
          <b v-if="subItem.isGroupLabel">跨项目</b>
        </li>
      </ul>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted, watch } from 'vue'
import _ from 'lodash'

const props = defineProps(['labelOptions', 'proptag'])
const emit = defineEmits(['nodeClick', 'checkItem'])

const treeData = ref([])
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
    x.disabled = isTagChecked(x)
    return x
  })
  getFilterTagList()
}

const tagInput = _.debounce(() => {
  getFilterTagList()
}, 500)

const getFilterTagList = async () => {
  if (tagkeywords.value) {
    showTagList.value = tagValueList.value.filter((x) => {
      return x.label.toLowerCase().includes(tagkeywords.value.toLowerCase())
    })
  } else {
    showTagList.value = _.cloneDeep(tagValueList.value)
  }
}

const isTagChecked = (item) => {
  const tags = props.proptag.tags
  const issame = tags.find((x) => item.id == x.id)
  return issame ? true : false
}

const checkItem = (item) => {
  if (item.disabled) return
  emit('checkItem', item)
}

const exportTags = () => {
  let param = []
  showTagList.value.forEach((x) => {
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
  })

  return param
}

onMounted(() => {
  init()
})

watch(tagkeywords, () => {
  tagInput()
})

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
    .tag-list {
      margin-top: 15px;
      height: calc(100% - 50px);
      overflow-y: auto;
      li {
        padding-left: 10px;
        line-height: 26px;
        cursor: pointer;
        display: flex;
        align-items: center;
        &:hover {
          span {
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
            @include high_color1($highcolor-cheng);
          }
        }
        &.isdisabled {
          span {
            @include high_color1($highcolor-cheng);
          }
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
    }
    :deep(.el-collapse) {
      margin-top: 15px;
      border: none;
      height: calc(100% - 50px);
      overflow-y: auto;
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
