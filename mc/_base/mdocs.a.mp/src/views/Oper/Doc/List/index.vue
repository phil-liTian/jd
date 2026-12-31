<template>
  <div class="doclist">
    <leftnav :key="menukey" class="leftnav" />
    <div class="listdetail">
      <Breadcrumb v-if="docmenuslen" :key="tablekey" />
      <el-button type="primary" @click="add('folder')">新增类目</el-button>
      <el-button type="primary" @click="add('article')">新增文章</el-button>
      <edittable v-if="routeprojectID" :key="tablekey" @deploydocs="deploydocs" @editrow="editrow" />
    </div>
  </div>
  <transfer v-if="addvisible" :addVisible="addvisible" :addType="addType" :docinfo="info" @savedoclist="savedoclist" @closedialog="closedialog" />
</template>

<script setup lang="ts">
import { reactive, toRefs, onMounted, computed, watch } from 'vue'
import { useStore } from 'vuex'
import { useRoute, useRouter } from 'vue-router'
import Breadcrumb from '@/components/Breadcrumb.vue'
import leftnav from './leftnav.vue'
import edittable from './edit.vue'
import transfer from './transfer.vue'

// 1：产品更新 ，2：使用说明，3：运营指南，4：常见问题，5：API文档，16：内部文档

const route = useRoute()
const router = useRouter()
const store = useStore()

const init = async () => {
  if (!route.query.docType) {
    router.push({ path: '/a/mdocs/Oper/doclist', query: { docType: 1 } })
  }
}

const state = reactive({
  addvisible: false,
  info: null as any,
  addType: '',
  docTitle: '',
  menukey: 0,
  tablekey: 0,
  docmenuslen: false,
})

const add = (type: string) => {
  state.addType = type
  state.addvisible = true
}

const deploydocs = (item: any) => {
  state.info = item
  state.addvisible = true
  state.docTitle = item.title
}

const editrow = () => {
  state.menukey++
}

const savedoclist = () => {
  state.menukey++
  state.tablekey++
}

const closedialog = () => {
  state.info = null
  state.addvisible = false
}

const routeprojectID = computed(() => route.query.docType)
const routedocID = computed(() => route.query.docID)
const docmenus = computed(() => store.state.about.docmenus)

watch(routeprojectID, () => {
  init()
  state.menukey++
  state.tablekey++
})

watch(docmenus, (newValue) => {
  if (newValue && newValue.length > 0) {
    state.docmenuslen = true
  }
})

watch(routedocID, () => {
  state.tablekey++
})

onMounted(async () => {
  init()
})

const { addvisible, info, addType, docTitle, menukey, tablekey, docmenuslen } = toRefs(state)
</script>

<style lang="scss" scoped>
.doclist {
  height: calc(100% - 10px);
  position: relative;
  display: flex;
  margin: 0 10px 10px;
  padding-top: 10px;
  .listdetail {
    width: calc(100% - 410px);
    min-height: 100%;
    margin-left: 10px;
    height: 100%;
    background: #fff;
    box-shadow: 0px 2px 32px 0px rgba(0, 0, 0, 0.06);
    .el-button {
      font-size: 14px;
      color: #1989fa;
      background: #ecf5ff;
      border: 1px solid #a5d1fd;
      border-radius: 3px;
      margin-left: 20px;
    }
    ul {
      li {
        line-height: 32px;
        cursor: pointer;
      }
    }
  }
}
</style>
<style lang="scss">
.add-doc {
  ul {
    li {
      line-height: 24px;
      cursor: pointer;
      &:hover {
        color: #1989fa;
      }
    }
  }
}
</style>
