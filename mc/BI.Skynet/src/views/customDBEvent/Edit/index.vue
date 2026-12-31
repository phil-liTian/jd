<template>
  <div class="pageitem page-m">
    <div class="page-top dis_flex">
      <h2 v-text="antvDef && antvDef.baseEvent ? '数据集关系管理' : '数据集关系管理'"></h2>
      <div class="page-top-r">
        <el-button @click="cancel">关闭</el-button>
        <el-button v-if="!route.query.islookup" @click="save" type="primary">保存</el-button>
      </div>
    </div>
    <div class="page-main">
      <div class="page-search dis_flex">
        <h3 v-text="(antvDef && antvDef.name) || 'DB事件名称'" />
        <!-- <el-input
          ref="dbnameref"
          v-if="editdbname"
          v-model="dbname"
          :autofocus="editdbname"
          @blur="editdbname = false" />
        <el-icon v-if="!editdbname" class="icon_i" @click="editname"><EditPen /></el-icon> -->
      </div>
      <div class="page-content">
        <editantv v-if="isantvshow || !route.query.id" ref="editantvref" :antvDef="antvDef" />
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { ref, unref, reactive, onMounted, nextTick } from 'vue'
import { useStore } from 'vuex'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
import editantv from './editantv.vue'
import dbeventJS from './dbevent'
import { getEtlEvent, putEtlEventDefinition } from '@/api/etl'
const store = useStore()

const router = useRouter()
const route = useRoute()

// 初始数据
let editdbname = ref(false)
let dbnameref = ref(null)
let editantvref = ref(null)
let antvDef: any = ref(null)
let isantvshow: any = ref(false)

// 获取详情
const getEtlDetail = () => {
  getEtlEvent(route.query.id).then((v) => {
    antvDef.value = v
    isantvshow.value = true
  })
}
getEtlDetail()

const editname = () => {
  editdbname.value = true
  nextTick(() => {
    dbnameref.value.focus()
  })
}
const cancel = () => {
  router.push({ path: '/baseevent/etl' })
}
const save = () => {
  // 保存时 根据节点对象和 节点绑定数据 得到接口需要的定义 ，回显时根据定义 得到节点对象和节点绑定对应数据
  const cellJson = editantvref.value.exportJson()
  const nodeDatas = store.state.dbEventNodeData
  const { styleSettings, definition } = dbeventJS.cellToParams(cellJson, nodeDatas)
  if (!styleSettings && !definition) {
    return
  }
  let param = {
    baseEvent: route.query.id,
    styleSettings,
    definition,
  }
  ElMessageBox.confirm(`确认保存配置？`)
    .then(async () => {
      putEtlEventDefinition(param).then((v: any) => {
        ElMessage.success('保存成功')
      })
    })
    .catch(() => {})
}

let maxHeight = ref()
const getMaxHeight = () => {
  let height = document.documentElement.clientHeight
  maxHeight.value = height - 230
}
onMounted(() => {
  getMaxHeight()
})
window.onresize = function () {
  getMaxHeight()
}
</script>

<style lang="scss" scoped>
.caozuo {
  display: flex;
}
.icon_i {
  color: #5f99ff;
  cursor: pointer;
  margin-right: 10px;
}
.pageitem {
  .page-main {
    height: 100%;
    background: #fff;
    padding: 15px;
    .page-search {
      margin-bottom: 5px;
      h3 {
        font-weight: normal;
        margin-right: 10px;
        line-height: 32px;
      }
    }
  }
}
.page-content {
  width: 100%;
  height: calc(100% - 80px);
  border: 1px solid #ebeef5;
  display: flex;
}
</style>
