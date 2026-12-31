<template>
  <div class="app-container" style="background: none">
    <el-row :gutter="12">
      <el-col :span="4">
        <div class="grid-content bg-purple mg-t-10" :style="{ height: treeHeightValue + 'px' }">
          <div class="mg-tit-bar">
            <h1>FAQ问答</h1>
          </div>
          <div>
            <el-input v-model.trim="filterText" placeholder="搜索目录名称" clearable />
            <div class="el-treecon" :style="{ height: treeHeightValue - 129 + 'px' }">
              <el-tree
                ref="treeRef"
                class="filter-tree"
                :data="departmentData"
                :props="defaultProps"
                highlight-current
                accordion
                :filter-node-method="filterNode"
                default-expand-all
                @node-click="handleNodeClick"
                :style="{ height: treeHeightValue - 250 + 'px' }"
              >
                <template #default="{ node, data }">
                  <div class="el-tree-node__label" :title="node.label">
                    <div v-if="!data.id" class="mg-r-8">
                      <img
                        style="vertical-align: sub"
                        width="16"
                        src="data:image/png;base64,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"
                        alt=""
                      />
                    </div>
                    <div v-else class="mg-r-8">
                      <img
                        style="vertical-align: middle"
                        width="13"
                        src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAMgAAADICAYAAACtWK6eAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAU7SURBVHhe7dzhahxHFIRRv7nz5gnzI2BMUZq7ycjdPedAQSRQst2zH4sd0A8AAAAAAAAAAAD+iL9etp+//DN86Xqj/P3SwZcEAoVAoBAIFAKBQiBQCAQKgUAhECgEAoVAoBAIFJ8EsqJTzsFiBAKFQKAQCBQCgUIgUAgECoFAIRAoBAKFQKAQCBQC2d919j+5X38Z33fvcdd/JL152lZ0yjk+kc72hglkQCDvm0AGBPK+CWRAIO+bQAYE8r4JZEAg75tABgTyvglk4Pq7+PRa206RzvaGCWTAJ8j7JpABgbxvAhkQyPsmkAF/BnnfBDLgE+T+vuWN9YH0WtsEMiCQ+xPIgED2l87WJpABgewvna1NIAMC2V86W5tABgSyv3S2NoEMCGR/6WxtAhkQyP7S2doEMiCQ/aWztQlkQCD7S2drE8iAQPaXztYmkAGB7C+drU0gA5+8sa6f+T/3+y8e+/QXkaXX2naKdLa2665WlF5r27ec45M31ik7RTpbm0AGBLK/dLY2gQwIZH/pbG0CGRDI/tLZ2gQyIJD9pbO1CWRAIPtLZ2sTyIBA9pfO1iaQAYHsL52t7fr/TCtKr7VNIA/vFOlsbT5BBgSyv3S2NoEMCGR/6WxtAhkQyP7S2dr8GWQxn0TIfen+2nyCLEYgz0r31yaQxQjkWen+2gSyGIE8K91fm0AWI5BnpftrE8hiBPKsdH9tAlmMQJ6V7q9NIIsRyLPS/bUJZDECeVa6vzaBLEYgz0r31yaQxQjkWen+2gSyGIE8K91fm0AWI5Bnpftru57Hn1r7JYHptbZdP3OETw7Pfen+3jCBcEu6vzdMINyS7u8NEwi3pPt7wwTCLen+3jCBcEu6vzdMINyS7u8NEwi3pPt7wwTCLen+3jCBcEu6vzdMINyS7u8NEwi3pPt7wwTCMtIzajvmzfsdBLK/9IzaBDIgkP2lZ9QmkAGB7C89ozaBDAhkf+kZtQlkQCD7S8+oTSADAtlfekZtAhkQyP7SM2oTyIBA9peeUZtABgSyv/SM2gQyIJD9pWfUJpABgewvPaM2gQwIZH/pGbUJZEAg+0vPqE0gAwLZX3pGbQIZEMj+0jNqE8iAQPaXnlGbQAYEsr/0jNoEMiCQ/aVn1CaQAYHsLz2jNoEMCGR/6Rm1CWRAIPtLz6hNIAMC2V96Rm0CGRDI/tIzahPIgED2l55R2zGBfPLmPWXcl+6vTSAHjPvS/bUJ5IBxX7q/NoEcMO5L99cmkAPGfen+2gRywLgv3V+bQA4Y96X7axPIAeO+dH9tAjlg3Jfur00gB4z70v21CeSAcV+6vzaBHDDuS/fX9upArp9Zcem1tnFfur+263kc4ZQ3lkCele6vTSCLEciz0v21CWQxAnlWur82gSxGIM9K99cmkMUI5Fnp/toEshiBPCvdX5tAFiOQZ6X7axPIYgTyrHR/bQJZjECele6vTSCLEciz0v21CWQxAnlWur82gSxGIM9K99cmkMV8cg57bgJZjEDWmkAWI5C1JpDFCGStCWQxAllrAlmMQNaaQBYjkLUmkMUIZK0JZDECWWsCWYxA1ppAFiOQtSaQxQhkrQlkMZ+c4/qZf/czfJ2+177+93vp+78v/bvS9379ercd4TpIevO0reiUc7AYgUAhECgEAoVAoDjljXX9jU96rW3wJZ8gUAgECoFAccoby59BeIRPECgEAsUnb6xTBl8SCBQCgUIgUAgECoFAIRAoBAKFQKAQCBQCgUIgUFyB/Nd99QvPvvr6Tw0AAAAAAAAAAAAY+fHjH7ZPUTzSm5waAAAAAElFTkSuQmCC"
                        alt=""
                      />
                    </div>
                    <div class="el-tree_labelname">{{ node.label }}</div>
                    <el-dropdown class="el-tree_dropdown" v-if="data.id" @command="handleCommandTree">
                      <img
                        style="margin-right: 10px"
                        width="16"
                        src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAMgAAADICAYAAACtWK6eAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAhQSURBVHhe7d3BahNRFMZxF1279BUEV6Wv4StUhnZhTRVKkVAQKaJZdNMW3AiCy4ALN9JFfAHF4kpwX/AFxE0UCh3vp2dkTE5zb8YJ3En/PzgQknPPzeKEpDNnptcAAAAAAAAAAACARSjLcvXiorxzcvJ+cHDw4o1Cj/WcXrM04GoITb8yGn16Mhg8f7u5+eDb+vrdclYoR7lao7VWBlg+ocFv9/vPPngfhJTQWtWwcsDyGA5HR17TNwnVsrJA9+3tNf/WuCxU08oD3eU1d5th2wDdc3z8aug1dZuhPWw7oDt0qNZr6EWE9rJtgfzpSJPXyLOiKHrj3d3HnxV67OXMCo5uoRNCo66kH8rdOj89/fowrLlpy//Sc3pNOf7af8MOAXOeBHnTCT2vgSej33/6MTT0DVt2KeUo16sxGdrblgF52t8/euc1bz0OD1++tvRkWuPVqof2tnQgTxsb9797zVtFUdz7Gb4Vrlt6Mq3RWq9mFdrb0oH8hCZe8xq3HmdnP3qWPjet9WrWQ+/B0oG8aALXa9p6BLcsfW5a69Wsh96DpQN5iZ37KIrtsaU2phpe7So4J4Js6VoOr2mr2Nl59MVSG1MNr3YVeg+WCuQl9gHRSUBLbUw1vNpV8AFBtuI/sXot/MSafZadn1jIVuIf6VNnzVNprVezHvyRjmyFBl71mrYeGh+x9Ln9GT3x61ah92DpQH7i15lvnYcmjo6YTNKa2FyW9rZ0IE+6wYLXvPXQbJWlJ0uZx9Lelg7kKXVYUbNV4VshOnKinJQ5LAXDisheaOjkcXfNVml8JKyZOruu5/RabP6qCsbd0RmhURtcMLU91klARexsuRfa07YH8tfmbX5iwW2A0EmLuN3PZHD7H3Sa19Rthm0DdNcibv/D7X6wVGJzWvME81ZYSjrSlH7Hk+mwQ7kcrcLyCg3++98f6AYLsevXFcpRrtZorZUBrobQ9GuawNXPJl3LodBjPafXLA0AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAD4T2VZrl5clHdOTt4PDg5evFHosZ7Ta5YGXA2h6VdGo09PBoPnbzc3H3xbX79bzgrlKFdrtNbKAMsnNPjtfv/ZB++DkBJaqxpWDlgew+HoyGv6JqFaVhbovr295t8al4VqWnmgu7zmbjNsG6B7jo9fDb2mbjO0h20HdIcO1XoNvYjQXrYtkD8dafIaeVYURW+8u/v4s0KPvZxZwdEtdEJo1JX0Q7lb56enXx+GNTdt+V96Tq8px1/7b9ghYM6TIG86oec18GT0+08/hoa+YcsupRzlejUmQ3vbMiBP+/tH77zmrcfh4cvXlp5Ma7xa9dDelg7kaWPj/neveasoins/w7fCdUtPpjVa69WsQntbOpCf0MRrXuPW4+zsR8/S56a1Xs166D1YOpAXTeB6TVuP4Jalz01rvZr10HuwdCAvsXMfRbE9ttTGVMOrXQXnRJAtXcvhNW0VOzuPvlhqY6rh1a5C78FSgbzEPiA6CWipjamGV7sKPiDIVvwnVq+Fn1izz7LzEwvZSvwjfeqseSqt9WrWgz/Ska3QwKte09ZD4yOWPrc/oyd+3Sr0HiwdyE/8OvOt89DE0RGTSVoTm8vS3pYO5Ek3WPCatx6arbL0ZCnzWNrb0oE8pQ4rarYqfCtER06UkzKHpWBYEdkLDZ087q7ZKo2PhDVTZ9f1nF6LzV9Vwbg7OiM0aoMLprbHOgmoiJ0t90J72vZA/tq8zU8suA0QOmkRt/uZDG7/g07zmrrNsG2A7lrE7X+43Q+WSmxOa55g3gpLSUea0u94Mh12KJejVVheocF///sD3WAhdv26QjnK1RqttTLA1RCafk0TuPrZpGs5FHqs5/SapQEAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAD/qSzL1YuL8s7JyfvBwcGLNwo91nN6zdKAqyE0/cpo9OnJYPD87ebmg2/r63fLWaEc5WqN1loZYPmEBr/d7z/74H0QUkJrVcPKActjOBwdeU3fJFTLygLdt7fX/FvjslBNKw90l9fcbYZtA3TP8fGrodfUbYb2sO2A7tChWq+hFxHay7YF8qcjTV4jz4qi6I13dx9/VuixlzMrOLqFTgiNupJ+KHfr/PT068Ow5qYt/0vP6TXl+Gv/DTsEzHkS5E0n9LwGnox+/+nH0NA3bNmllKNcr8ZkaG9bBuRpf//onde89Tg8fPna0pNpjVerHtrb0oE8bWzc/+41bxVFce9n+Fa4bunJtEZrvZpVaG9LB/ITmnjNa9x6nJ396Fn63LTWq1kPvQdLB/KiCVyvaesR3LL0uWmtV7Meeg+WDuQldu6jKLbHltqYani1q+CcCLKlazm8pq1iZ+fRF0ttTDW82lXoPVgqkJfYB0QnAS21MdXwalfBBwTZiv/E6rXwE2v2WXZ+YiFbiX+kT501T6W1Xs168Ec6shUaeNVr2npofMTS5/Zn9MSvW4Xeg6UD+YlfZ751Hpo4OmIySWtic1na29KBPOkGC17z1kOzVZaeLGUeS3tbOpCn1GFFzVaFb4XoyIlyUuawFAwrInuhoZPH3TVbpfGRsGbq7Lqe02ux+asqGHdHZ4RGbXDB1PZYJwEVsbPlXmhP2x7IX5u3+YkFtwFCJy3idj+Twe1/0GleU7cZtg3QXYu4/Q+3+8FSic1pzRPMW2Ep6UhT+h1PpsMO5XK0CssrNPjvf3+gGyzErl9XKEe5WqO1Vga4GkLTr2kCVz+bdC2HQo/1nF6zNAAAAAAAAAAAAKBF1679AjvbwNP+LX2DAAAAAElFTkSuQmCC"
                        alt=""
                      />
                      <template #dropdown>
                        <el-dropdown-menu v-if="checkPermission(qyPermisstion.KnowledgeBaseEdit)">
                          <el-dropdown-item :command="{ cid: 1, id: data.id }">修改目录</el-dropdown-item>
                          <el-dropdown-item :command="{ cid: 2, id: data.id }">删除目录</el-dropdown-item>
                        </el-dropdown-menu>
                      </template>
                    </el-dropdown>
                  </div>
                </template>
              </el-tree>
              <el-button
                v-if="checkPermission(qyPermisstion.KnowledgeBaseEdit)"
                :icon="Plus"
                style="display: block; width: 95%; margin: 0 auto"
                size="default"
                @click="handleEditFolder('')"
                >新建目录</el-button
              >
            </div>
          </div>
        </div>
      </el-col>
      <el-col :span="20">
        <div ref="rightCon" class="mg-box">
          <div class="mg-tit-bar">
            <h1>所有问答</h1>
          </div>
          <div class="mg-search-box">
            <el-form ref="searchFormRef" :model="searchForm" label-width="0" size="large" :inline="true" style="margin-left: 20px" @submit.native.prevent>
              <el-form-item label="" prop="question">
                <el-input class="wd-320" v-model.trim="searchForm.question" clearable placeholder="请输入问题名称" />
              </el-form-item>
              <el-form-item>
                <el-button size="default" round type="primary" @click="submitForm" :icon="Search">查询</el-button>
              </el-form-item>
            </el-form>
          </div>
          <div class="mg-operation-box">
            <el-button v-if="checkPermission(qyPermisstion.KnowledgeBaseEdit)" plain type="primary" @click="gotoEdit('')" style="margin-right: 10px"
              >新增问答</el-button
            >
            <el-button
              v-if="checkPermission(qyPermisstion.KnowledgeBaseEdit)"
              plain
              type="default"
              :loading="isExecution"
              @click="executionAsync"
              style="margin-right: 10px"
              >同步知识库</el-button
            >
            <el-dropdown @command="handleCommand">
              <el-button plain type="default"
                ><el-icon><MoreFilled /></el-icon
              ></el-button>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item v-if="checkPermission(qyPermisstion.KnowledgeBaseExport)" command="1">批量导出</el-dropdown-item>
                  <el-dropdown-item v-if="checkPermission(qyPermisstion.KnowledgeBaseUpload)" command="2">批量导入</el-dropdown-item>
                  <el-dropdown-item v-if="checkPermission(qyPermisstion.KnowledgeBaseUpload)" command="3">批量替换</el-dropdown-item>
                  <el-dropdown-item v-if="checkPermission(qyPermisstion.KnowledgeBaseExport)" command="4">导出索引文件</el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
          </div>
          <div class="mg-result-box">
            <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 1500px; max-width: 100%" v-loading="tableData.listLoading">
              <el-table-column label="ID" width="100" prop="id"></el-table-column>
              <el-table-column label="问题" width="180" prop="question"></el-table-column>
              <el-table-column label="问答所属目录" width="150" prop="contentDirectoryName"></el-table-column>
              <el-table-column label="问答类型" min-width="150" prop="aqtype">
                <template v-slot="scope">
                  {{ scope.row.aqtype && scope.row.aqtype.join(';') }}
                </template>
              </el-table-column>
              <el-table-column label="回答内容" min-width="200" prop="answerContent">
                <template v-slot="scope">
                  <el-popover :width="375">
                    <template #reference>
                      <div style="white-space: nowrap; overflow: hidden; text-overflow: ellipsis">
                        <template v-for="(item, index) in scope.row.answerContent" :key="index" v-if="scope.row.answerContent">
                          <span v-if="scope.row.aqtype && scope.row.aqtype[index] === '图片'">
                            <img :src="item" width="50" height="50" />
                          </span>
                          <span v-else>{{ item }}</span>
                          {{ scope.row.answerContent?.length > 1 && index != scope.row.answerContent.length - 1 ? '；' : '' }}
                        </template>
                      </div>
                    </template>
                    <template #default>
                      <div style="max-height: 400px; overflow-y: auto">
                        <template v-for="(item, index) in scope.row.answerContent" :key="index" v-if="scope.row.answerContent">
                          <span v-if="scope.row.aqtype && scope.row.aqtype[index] === '图片'">
                            <img :src="item" width="50" height="50" />
                          </span>
                          <span v-else>{{ item }}</span>
                          {{ scope.row.answerContent?.length > 1 && index != scope.row.answerContent.length - 1 ? '；' : '' }}
                        </template>
                      </div>
                    </template>
                  </el-popover>
                </template></el-table-column
              >
              <el-table-column label="更新时间" min-width="160" prop="updateTime"></el-table-column>
              <el-table-column label="最近修改人" min-width="180" prop="updator"></el-table-column>
              <el-table-column fixed="right" label="操作" min-width="150">
                <template v-slot="scope">
                  <template v-if="checkPermission(qyPermisstion.KnowledgeBaseEdit)">
                    <el-button link type="primary" size="small" @click="gotoEdit(scope.row.id)">编辑</el-button>
                    <el-button link type="primary" size="small" @click="handleDelete(scope.row.id)">删除</el-button>
                  </template>
                </template>
              </el-table-column>
            </el-table>
          </div>
          <div class="mg-pagination-box">
            <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
          </div>
        </div>
      </el-col>
    </el-row>
  </div>

  <el-dialog v-model="showModel" title="新增目录" :before-close="() => (showModel = false)" width="500px">
    <el-form ref="formDataRef" :model="formData" :rules="formDataRules" @submit.native.prevent>
      <el-form-item label="目录标题：" prop="name">
        <el-input class="wd-320" v-model.trim="formData.name" maxlength="20" show-word-limit placeholder="请输入目录名称" />
      </el-form-item>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button size="default" type="default" @click="showModel = false">取消</el-button>
        <el-button type="primary" @click="submitFormData(formDataRef)" :disabled="isSubmit">确定</el-button>
      </span>
    </template>
  </el-dialog>

  <UploadFolder v-model="showModel2" :type="1" :uploadType="uploadType" @confirm="handleConfirmUpload"></UploadFolder>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive, watch, nextTick } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage, ElTree, ElMessageBox } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import UploadFolder from '../components/UploadFolder/index.vue'
import { Search, MoreFilled, Plus } from '@element-plus/icons-vue'
import config from '@/utils/config'
import {
  getKnowledgeBaseListApi,
  deleteKnowledgeBaseApi,
  saveContentDirectoryApi,
  getContentDirectoryListApi,
  deleteContentDirectoryApi,
  getContentDirectoryDetailApi,
  exportKnowledgeBaseListApi,
  exportQAKnowledgeBaseModelApi,
  synctoaigcKnowledgeBaseModelApi,
} from '@/api/wecom/content'

import { downLoadFile } from '@/utils'

interface Tree {
  id: number
  label: string
  value: number
  children?: Tree[]
}

const route = useRoute()
const use_Router = useRouter()
const mallID = ref(route.query.mallID || 0)
const searchFormRef = ref<FormInstance>()
const groupID = ref(route.query.mgroupID ? Number(route.query.mgroupID) : 0)
const filterText = ref('')
const treeRef = ref<InstanceType<typeof ElTree>>()
const rightCon = ref(null)
const treeHeightValue = ref('')
const showModel = ref(false)
const showModel2 = ref(false)
const loading = ref(false)
const loading2 = ref(false)
const uploadType = ref(0)
const isSubmit = ref(false)
const isExecution = ref(false)
const formDataRef = ref<FormInstance>()
const formDataRules = reactive<FormRules>({
  name: [{ required: true, message: '请输入问题', trigger: 'blur' }],
})

const defaultProps = {
  children: 'children',
  label: 'label',
}
const defaultKeys = ref([])
const departmentData = ref<Tree[]>([
  {
    id: 0,
    value: 0,
    label: '所有',
    children: [],
  },
])
const searchForm = reactive({
  mallId: mallID.value,
  question: '',
  contentDirectoryId: '',
})

const formData = reactive({
  id: 0,
  mallId: mallID.value,
  type: 1,
  name: '',
})

const tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  listLoading: false,
})

watch(filterText, (val) => {
  treeRef.value!.filter(val)
})

const filterNode = (value: string, data: Tree, node: any) => {
  if (!value) {
    return true
  }
  let _array: any = []
  getReturnNode(node, _array, value)
  let result = false
  _array.forEach((item: any) => {
    result = result || item
  })
  return result
}

const getReturnNode = (node: any, _array: any, value: any) => {
  let isPass = node.data && node.data.label && node.data.label.indexOf(value) !== -1
  isPass ? _array.push(isPass) : ''
  if (!isPass && node.level != 1 && node.parent) {
    getReturnNode(node.parent, _array, value)
  }
}

const formatChildren = (data: any) => {
  const result = data.map((item: any) => {
    return {
      id: item.id,
      value: item.id,
      label: item.name,
      children: item.childrens ? formatChildren(item.childrens) : [],
    }
  })
  return result
}

const findPathbyId = (tree: Tree[] = [], id: number, path: number[] = []) => {
  for (var i = 0; i < tree.length; i++) {
    var tempPath = [...path]
    tempPath.push(tree[i].id)
    if (tree[i].id === id) {
      return tempPath
    }
    if (tree[i]?.children) {
      const result: any = findPathbyId(tree[i].children, id, tempPath)
      if (result) {
        return result
      }
    }
  }
}

const getData = async () => {
  tableData.listLoading = true
  try {
    const res: any = await getKnowledgeBaseListApi({
      pageIndex: tableData.pageIndex,
      pageSize: tableData.pageSize,
      groupId: groupID.value,
      ...searchForm,
    })
    if (res.bizCode === 1) {
      const result = res.data?.data || []
      Object.assign(tableData, {
        data: result,
        totalCount: res.data?.totalCount || 0,
        listLoading: false,
      })
    } else {
      Object.assign(tableData, {
        data: [],
        totalCount: 0,
        listLoading: false,
      })
    }
  } catch (e) {}

  // 设置高度
  await nextTick()
  treeHeightValue.value = rightCon.value?.offsetHeight

  tableData.listLoading = false
}

const getContentDirectoryList = async () => {
  const res: any = await getContentDirectoryListApi({
    mallId: mallID.value,
    type: 1,
    name: '',
  })
  if (res.bizCode === 1) {
    const data: any = formatChildren(res.data)
    departmentData.value = [
      {
        id: 0,
        value: 0,
        label: '所有',
        children: [...data],
      },
    ]
  }
}

const submitForm = () => {
  getData()
}

const handleNodeClick = (data: Tree) => {
  searchForm.contentDirectoryId = data.id || ''
  tableData.pageIndex = 1
  getData()
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

const gotoEdit = (id: any) => {
  let obj: any = {}
  if (id !== '') {
    obj.id = id
  }
  use_Router.push({
    path: '/a/wecom/content/knowledgeBase/detail',
    query: {
      mallID: mallID.value,
      ...obj,
    },
  })
}

const handleDelete = (id: any) => {
  ElMessageBox.alert('是否确认删除？', '提示', {
    confirmButtonText: '确定',
    beforeClose: async (action, instance, done) => {
      if (action === 'confirm') {
        instance.confirmButtonLoading = true
        const res: any = await deleteKnowledgeBaseApi({
          id,
        })
        if (res?.bizCode === 1) {
          ElMessage.success('删除成功')
          getData()
          done()
        }
        setTimeout(() => {
          instance.confirmButtonLoading = false
        }, 300)
      } else {
        done()
      }
    },
  }).then((action) => {})
}

const handleCommand = (e: any) => {
  if (e == 1) {
    if (tableData.data.length) {
      handleExport()
    } else {
      ElMessage.error('暂无数据')
    }
  } else if (e == 2 || e == 3) {
    uploadType.value = e
    showModel2.value = true
  } else if (e == 4) {
    exportFile()
  }
}

const handleExport = async () => {
  if (loading.value) return
  loading.value = true

  const res: any = await exportKnowledgeBaseListApi({
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...searchForm,
  })
  if (res?.bizCode === 1) {
    setTimeout(() => {
      window.open(`${config.mpBase}/a/home/export/mlist?mallID=${mallID.value}&groupID=6`)
      loading.value = false
    }, 2000)
  } else {
    loading.value = false
  }
}

const handleEditFolder = async (id: any) => {
  let name = ''
  if (id) {
    const res: any = await getContentDirectoryDetailApi({
      id,
    })
    if (res.bizCode === 1) {
      name = res.data?.name || ''
    }
  }
  Object.assign(formData, {
    name: name || '',
    id: id || 0,
  })
  showModel.value = true
}

const submitFormData = async (formEl: FormInstance | undefined) => {
  if (isSubmit.value) return
  isSubmit.value = true

  if (!formEl) return
  await formEl.validate(async (valid, fields) => {
    if (valid) {
      handleConfirmCreate()
    } else {
      isSubmit.value = false
    }
  })
}

const handleConfirmCreate = async () => {
  const { id, ...params } = formData
  const requestData = id ? formData : params
  const res: any = await saveContentDirectoryApi(requestData)
  if (res.bizCode === 1) {
    ElMessage.success('保存成功')
    showModel.value = false
    getContentDirectoryList()
  }
  isSubmit.value = false
}

const handleCommandTree = (e: any) => {
  const { cid, id } = e
  if (cid == 1) {
    handleEditFolder(id)
  } else if (cid == 2) {
    handleDeleteFolder(id)
  }
}

const handleDeleteFolder = async (id: any) => {
  const res: any = await deleteContentDirectoryApi({
    id,
  })
  if (res.bizCode === 1) {
    ElMessage.success('删除成功')
    getContentDirectoryList()
    getData()
  }
}

const handleConfirmUpload = () => {
  getData()
}

const executionAsync = async () => {
  isExecution.value = true
  const res: any = await synctoaigcKnowledgeBaseModelApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    ElMessage.success('同步成功')
  }
  isExecution.value = false
}

const exportFile = async () => {
  if (loading2.value) return
  loading2.value = true
  const res: any = await exportQAKnowledgeBaseModelApi({
    mallId: mallID.value,
  })
  if (res) {
    downLoadFile({
      blobData: res,
      fileName: `QA索引文件`,
      fileType: 'text'
    })
  }
  loading2.value = false
}

onMounted(() => {
  getData()
  getContentDirectoryList()
})
</script>

<style lang="scss" scoped>
.node-childcount {
  font-size: 10px;
  color: #fff;
  background: #f56c6c;
  border-radius: 8px;
  min-width: 23px;
  display: inline-block;
  text-align: center;
  padding: 0px 4px;
}
.gu-con {
  display: flex;
  .gu-left {
    min-width: 225px;
    max-width: 230px;
    background-color: #fff;
    margin-top: 10px;
    margin-bottom: 10px;
  }
  .gu-right {
    width: 100%;
  }
  .mg-box {
    overflow: hidden;
  }
}
.el-treecon {
  overflow: auto;
}
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}
.avatar {
  width: 120px;
  height: 120px;
  display: block;
}

.grid-content {
  min-height: 100vh;
  background: #fff;
  overflow-x: auto;
  .el-select,
  .el-input {
    width: 100%;
    padding: 10px;
  }
}
.mg-box {
  margin-left: 0;
}

.left-tree {
  :deep(.el-tree-node__content) {
    overflow: hidden;
  }
  :deep(.el-tree-node__label) {
    display: flex;
    align-items: center;
    flex: 1;
    white-space: nowrap;
    text-overflow: ellipsis;
    overflow: hidden;
  }
}

:deep(.el-tree-node__content) {
  height: auto;
}
:deep(.el-tree-node__label) {
  flex: 1;
  display: flex;
  align-items: center;
  height: 50px;
  max-width: 90%;
}

.el-tree_dropdown {
  margin-left: auto;
}
.el-tree_labelname {
  flex: 1;
  min-width: 0;
  text-overflow: ellipsis;
  overflow: hidden;
  white-space: nowrap;
}
</style>
