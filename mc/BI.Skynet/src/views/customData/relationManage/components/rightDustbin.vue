<template>
  <div class="dustbinlist">
    <el-button v-if="checkedFields" type="text" @click="searchSQL">查看SQL语句</el-button>
    <dust-column :dustlist="dustlist" :checkedFields="checkedFields" @droped="handleDrop" @savecolumn="savecolumn" :isfirst="true" />

    <el-dialog custom-class="sqldialog" v-model="dialogVisible" title="查看SQL语句" width="80%">
      <div class="sqlbox" v-if="dialogVisible">
        <Codemirror ref="sqlcodemirror" v-model:value="sqlvalue" :options="cmOptions" border />
      </div>
      <template #footer>
        <span class="dialog-footer">
          <el-button type="primary" round @click="dialogVisible = false">关闭</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import { useDrop } from 'vue3-dnd'
import { computed, unref, ref } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { toRefs } from '@vueuse/core'

import Codemirror from 'codemirror-editor-vue3'
// language
import 'codemirror/mode/javascript/javascript.js'
// theme
import 'codemirror/theme/dracula.css'
import sqlFormatter from 'sql-formatter'

import dustColumn from './dustColumn.vue'
import { getViewStatement } from '@/api/dataGather'

const route = useRoute()
const props = defineProps<{
  viewinfos: any
  checksheet: []
  checkedFields: any
  onDrop: (item: any) => void
  getRelation: () => any
}>()
const emit = defineEmits(['droped'])

let dustlist: any = ref([])
dustlist.value = props.checksheet
const handleDrop = (item: any) => {
  emit('droped', item)
}
const savecolumn = (item: any) => {
  // emit('droped', item)
  dustlist.value = item
}

const dialogVisible = ref(false)
const sqlcodemirror = ref(null)
const cmOptions = {
  mode: 'text/javascript', // Language mode
  theme: 'dracula', // Theme
  lineNumbers: true, // Show line number
  smartIndent: true, // Smart indent
  indentUnit: 2, // The smart indent unit is 2 spaces in length
  foldGutter: true, // Code folding
  styleActiveLine: true, // Display the style of the selected row
  readOnly: true,
  cursorHeight: 1,
  indentWithTabs: true,
  matchBrackets: true,
}
let sqlvalue = ref()
const searchSQL = async () => {
  let relation = props.getRelation()
  const statementRes: any = await getViewStatement(relation)
  dialogVisible.value = true
  // sqlvalue.value = statementRes.replace(/,t/g, ',\nt')
  setTimeout(() => {
    const cminstance = sqlcodemirror.value.cminstance
    cminstance.setValue(sqlFormatter.format(statementRes))
  }, 100)
}
</script>

<style lang="scss" scoped>
.dustbinlist {
  width: 100%;
  margin-bottom: 10px;
  overflow: auto;
  border-bottom: 1px solid #e8ecf6;
  > .el-button {
    margin-left: 10px;
  }
  .sqlbox {
    border: 1px solid #e8ecf6;
    min-height: 150px;
    height: 100%;
    > textarea {
      width: 100%;
      height: 100%;
    }
  }
}
</style>
<style lang="scss">
.sqldialog {
  height: 80%;
  margin-top: 3%;
  .el-dialog__body {
    height: calc(100% - 120px);
  }
}
</style>
