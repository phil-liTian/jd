<template>
  <div class="leftitem">
    <el-input v-model="searchval" placeholder="请输入内容" suffix-icon="Search" @input="onQueryChanged"></el-input>
    <div class="businesstreelist">
      <el-tree
        ref="treeRef"
        :key="treekey"
        :data="treedata"
        :props="treeprops"
        :filter-node-method="filterMethod"
        :height="208"
        node-key="value"
        size="small"
        :default-expanded-keys="expandedkeys"
        :default-checked-keys="checkedkey"
        @node-click="nodeClick" />
    </div>
    <div class="add-btn dis_flex_center">
      <el-button size="small" @click="add">+ 添加业务表</el-button>
    </div>
  </div>

  <!-- 添加业务表 -->
  <businessDrawer v-if="adddrawer" :adddrawer="adddrawer" @cancle="cancle" @submit="submit" />
</template>
<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import type { TreeNode, TreeNodeData } from 'element-plus/es/components/tree-v2/src/types'
import commJS from '@/scripts/common'
import businessDrawer from './businessDrawer'
import { getDatasetTable } from '@/api/dataGather'

const router = useRouter()
const route = useRoute()
const props = defineProps<{
  item: Array<{}>
}>()
const emit = defineEmits(['checktable', 'additem'])

// 业务表
interface Tree {
  value: number
  label: string
  children?: Tree[]
}
const treeprops = {
  value: 'value',
  label: 'label',
  children: 'children',
}
const treeRef = ref()
let treekey = ref(0)
let expandedkeys = ref([])
let checkedkey = ref([])

let treedata = props.item
const filterMethod = (query: string, node: TreeNode) => {
  return node.label!.includes(query)
}
const onQueryChanged = (query: string) => {
  treeRef.value!.filter(query)
}

const searchval = ref('')
const adddrawer = ref(false)

const add = () => {
  adddrawer.value = true
}
const cancle = () => {
  adddrawer.value = false
}
const submit = async () => {
  adddrawer.value = false
  emit('additem')
}

const getDatasetTables = async (id: any) => {
  const tableinfo = await getDatasetTable({ id })
  emit('checktable', tableinfo)
}

const nodeClick = async (data: TreeNodeData, node: TreeNode, e: MouseEvent) => {
  if (data.value > 0) {
    router.push({
      path: '',
      query: {
        tableId: data.value,
      },
    })
    setTimeout(() => {
      initHign()
    }, 20)
  }
}

const initHign = () => {
  if (route.query.tableId && treeRef.value.setChecked) {
    const id = Number(route.query.tableId)
    checkedkey.value = [id]
    setTimeout(() => {
      expandedkeys.value = treeRef.value.getCheckedKeys()
      getDatasetTables(id)
      treekey.value++
    }, 20)
  }
}

onMounted(() => {
  initHign()
})
</script>

<style lang="scss" scoped>
.leftitem {
  position: relative;
  height: 100%;
  > .el-input {
    margin: 10px;
    width: calc(100% - 20px);
  }
  .add-btn {
    width: 100%;
    height: 44px;
    position: absolute;
    bottom: 0;
    box-shadow: 0 0 8px 0 rgb(136 152 170 / 15%);
    > .el-button {
      border: 1px solid #5f99ff;
      color: #5f99ff;
      border-radius: 30px;
      min-width: 80px;
      background: none !important;
    }
  }
}
</style>
<style lang="scss">
.businesstreelist {
  height: calc(100% - 100px);
  overflow-y: auto;
  .el-tree {
    > .el-tree-node {
      .el-tree-node__content {
        height: 32px;
        line-height: 32px;
      }
      > .el-tree-node__children {
        > .el-tree-node {
          .el-tree-node__children {
            .el-icon {
              opacity: 0;
            }
            .is-checked {
              color: #5f99ff;
            }
          }
        }
      }
    }
  }
}
</style>
