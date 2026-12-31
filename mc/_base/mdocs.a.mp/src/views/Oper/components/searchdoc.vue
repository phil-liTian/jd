<template>
  <div class="searchdoc">
    <div class="searchinput" :class="{ hasbtn: keyword !== '' }">
      <el-input v-model="keyword" :prefix-icon="Search" placeholder="搜索文档" />
      <el-button v-if="keyword !== ''" type="primary" @click.stop="querySearch">搜索</el-button>
    </div>
    <div v-if="showbox" class="searchbox" v-loading="loading" @click.stop>
      <template v-if="searchdoclist && searchdoclist.length > 0">
        <el-tree
          :data="searchdoclist"
          node-key="id"
          :props="treeprops"
          default-expand-all
          @node-click="handleClick"
          :expand-on-click-node="false"
          draggable
          :allow-drop="allowDrop"
          :allow-drag="allowDrag"
        >
          <template #default="{ node, data }">
            <span class="custom-tree-node">
              <el-icon size="14" v-if="![1, 2, 3, 4, 5, 16].includes(data.type) && data.id">
                <Folder v-if="data.category === 'folder'" />
                <Document v-if="data.category === 'article'" />
              </el-icon>
              <img v-if="[1, 2, 3, 4, 5, 16].includes(data.type) && !data.id" src="@/assets/images/logo2.png" alt="" style="width: 24px; margin-right: 3px" />
              <span class="wordellipsis">{{ node.label }}</span>
            </span>
          </template>
        </el-tree>
      </template>
      <template v-else>
        <div class="nodata">暂无数据</div>
      </template>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted } from 'vue'
import { Search, Folder, Document } from '@element-plus/icons-vue'
import { useStore } from 'vuex'
import { useRouter } from 'vue-router'
import { PostOpersearch } from '@/api/docapi'

// 定义组件发出的事件
const emit = defineEmits(['changedoc'])

const router = useRouter()
const store = useStore()

// 定义响应式状态
const keyword = ref('')
const searchdoclist = ref([])
const treeprops = { label: 'title' }
const loading = ref(false)
const showbox = ref(false)

// 搜索文档
const menuTypes = [
  { title: '产品更新', type: 1 },
  { title: '使用说明', type: 2 },
  { title: '运营指南', type: 3 },
  { title: '常见问题', type: 4 },
  { title: 'API文档', type: 5 },
  { title: '内部文档', type: 16 },
]
const querySearch = async () => {
  if (keyword.value !== '') {
    showbox.value = true
  }
  loading.value = true
  try {
    const res: any = await PostOpersearch({ keyword: keyword.value })
    searchdoclist.value = menuTypes
      .map((x) => {
        return {
          ...x,
          children: res.filter((c) => c.majorType == x.type),
        }
      })
      .filter((x) => x.children.length > 0)
  } catch (error) {
    console.error('搜索文档失败:', error)
    searchdoclist.value = []
  } finally {
    loading.value = false
  }
}

// 处理点击节点
const handleClick = (draggingNode: any) => {
  if (!draggingNode.id) return
  showbox.value = false
  emit('changedoc')
  router.push({
    path: '/a/mdocs/Oper/doclist',
    query: {
      docType: draggingNode.majorType,
      docID: draggingNode.id,
    },
  })
}

// 允许拖放的条件
const allowDrop = (_draggingNode: any, _dropNode: any, _type: string) => {
  return true
}

// 允许拖动的条件
const allowDrag = (_draggingNode: any) => {
  return true
}

// 组件挂载时添加点击事件监听
onMounted(() => {
  document.addEventListener('click', () => {
    // 点击空白处隐藏弹窗
    showbox.value = false
  })
})

// 确保在组件卸载时移除事件监听器
onUnmounted(() => {
  document.removeEventListener('click', () => {
    showbox.value = false
  })
})
</script>

<style lang="scss" scoped>
.searchdoc {
  width: 100%;
  position: relative;
  .searchinput {
    display: flex;
    :deep(.el-input) {
      .el-input__inner {
        font-size: 14px;
      }
      .el-input__prefix {
        left: 15px;
        font-size: 14px;
      }
    }
    .el-button {
      flex-shrink: 0;
      height: 32px;
    }
    &.hasbtn {
      :deep(.el-input) {
        .el-input__wrapper {
          border-radius: 4px 0 0 4px;
        }
      }
      .el-button {
        border-radius: 0 4px 4px 0;
      }
    }
  }
  .searchbox {
    position: absolute;
    top: 42px;
    left: 0;
    z-index: 2;
    width: 100%;
    min-height: 100px;
    max-height: 400px;
    overflow-y: auto;
    background: #fff;
    border: 1px solid #dcdfe6;
    padding: 10px;
    border-radius: 4px;
    box-shadow: 0 0 11px 0 rgb(0 0 0 / 12%);
    :deep(.el-tree) {
      .active {
        color: #38adff;
      }
      .custom-tree-node {
        display: flex;
        align-items: center;
        font-size: 14px;
        .el-icon {
          margin-right: 2px;
        }
        .wordellipsis {
          display: inline-block;
        }
      }
      > .el-tree-node {
        > .el-tree-node__content {
          padding-left: 20px !important;
          > i {
            display: none;
          }
          > .custom-tree-node {
            span {
              font-weight: bold;
            }
          }
        }
      }
      .active {
        color: #38adff;
      }
    }
    .nodata {
      width: 100%;
      height: 100px;
      display: flex;
      align-items: center;
      justify-content: center;
      color: #aaa;
    }
  }
}
</style>
