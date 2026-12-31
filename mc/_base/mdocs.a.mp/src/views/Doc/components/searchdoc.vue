<template>
  <div class="searchdoc">
    <div class="searchinput" :class="{ hasbtn: keyword !== '' }">
      <el-input v-model="keyword" :prefix-icon="Search" placeholder="搜索文档" />
      <el-button v-if="keyword !== ''" type="primary" @click.stop="querySearch">搜索</el-button>
    </div>
    <div v-if="showbox" class="searchbox" v-loading="loading" @click.stop>
      <template v-if="searchdoclist && searchdoclist.length > 0">
        <ul class="tabs">
          <li v-for="(item, index) in searchdoclist" :key="index" :class="{ active: item.majorType == curdocs.majorType }" @click="curdocs = item">
            {{ item.name }}
          </li>
        </ul>
        <template v-for="(item, index) in curdocs.list" :key="index">
          <div class="item" @click="checkdoc(item)">
            <h3 class="wordellipsis">{{ item.title }}</h3>
            <div class="detail wordellipsis">{{ item.content }}</div>
          </div>
        </template>
      </template>
      <template v-else>
        <div class="nodata">暂无数据</div>
      </template>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted } from 'vue'
import { Search } from '@element-plus/icons-vue'
import { useRouter } from 'vue-router'
import { PostDocsearch } from '@/api/supportapi'
import config from '@/utils/config'

// 路由实例
const router = useRouter()

// 响应式状态
const keyword = ref('')
const curdocs = ref<any>({})
const searchdoclist = ref<any[]>([])
const loading = ref(false)
const showbox = ref(false)

// 区分文档类型
const typeList = [
  {
    name: 'updateList',
    title: '产品更新',
    code: 1,
  },
  {
    name: 'instructionList',
    title: '使用说明',
    code: 2,
  },
  {
    name: 'opercaseList',
    title: '运营指南',
    code: 3,
  },
  {
    name: 'problemList',
    title: '常见问题',
    code: 4,
  },
  {
    name: 'apiList',
    title: 'API文档',
    code: 5,
  },
]

// 搜索文档
const querySearch = async () => {
  if (keyword.value) {
    showbox.value = true
  }
  loading.value = true
  try {
    const res: any = await PostDocsearch({ keyword: keyword.value })
    searchdoclist.value = res || []
    curdocs.value = searchdoclist.value[0] || {}
  } catch (error) {
    console.error('搜索文档失败:', error)
  } finally {
    loading.value = false
  }
}

// 查看文档详情
const checkdoc = (item: any) => {
  showbox.value = false
  if (item.majorType == 5) {
    router.push({ path: `/a/mdocs/Doc/Detail`, query: { docType: item.majorType, docID: item.id } })
  } else {
    window.location.href = `/a/mdocs/Support/Detail?docType=${item.majorType}&docID=${item.id}`
  }
}

// 点击文档外部关闭搜索框
const handleDocumentClick = () => {
  showbox.value = false
}

// 组件挂载时添加点击事件监听
onMounted(() => {
  document.addEventListener('click', handleDocumentClick)
})

// 组件卸载时移除事件监听器
onUnmounted(() => {
  document.removeEventListener('click', handleDocumentClick)
})
</script>

<style lang="scss" scoped>
.searchdoc {
  width: 400px;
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
    width: 400px;
    min-height: 100px;
    max-height: 400px;
    overflow: auto;
    background: #fff;
    border: 1px solid #dcdfe6;
    padding: 10px;
    border-radius: 4px;
    &::-webkit-scrollbar-thumb {
      background-color: #c2c2c2;
    }
    .tabs {
      display: flex;
      margin-bottom: 10px;
      li {
        width: 20%;
        text-align: center;
        line-height: 24px;
        color: #aaa;
        cursor: pointer;
        &.active {
          color: #38adff;
        }
        &:hover {
          color: #38adff;
        }
      }
    }
    .item {
      margin-bottom: 10px;
      cursor: pointer;
      &:hover {
        background: #fafafa;
        h3 {
          color: #38adff;
        }
        .detail {
          // color: #38adff;
        }
      }
      h3 {
        font-weight: normal;
        line-height: 28px;
      }
      .detail {
        width: 100%;
        color: #aaa;
        line-height: 18px;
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
