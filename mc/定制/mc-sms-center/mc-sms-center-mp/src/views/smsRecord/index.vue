<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }} <span style="display:inline-block; font-weight: normal;color: #606266;font-size: 14px;padding-left: 10px;">2023年12月13日之前的日志请前往<el-link type="primary" @click="goOldPage">旧版日志</el-link></span></h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="120px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="商场" prop="categoryId" :rules="{ required: true, message: '请选择商场', trigger: 'blur' }">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.MallId"
                    filterable
                    remote
                    reserve-keyword
                    clearable
                    placeholder="请输入关键词"
                    default-first-option
                    :loading="selectLoading"
                  >
                    <el-option v-for="item in mallList" :key="item.MallID" :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input v-model="searchData.Mobile" placeholder="手机号" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="发送类型">
                  <el-select style="width: 100%" v-model="searchData.SmsSendType" clearable placeholder="发送类型">
                    <el-option :value="item.Value" :label="item.Value" v-for="(item, index) in enumDataDict.SmsSendTypeEnum" :key="index"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="是否成功">
                  <el-select style="width: 100%" v-model="searchData.IsSuccess" clearable placeholder="是否成功">
                    <el-option :value="true" label="是"></el-option>
                    <el-option :value="false" label="否"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="请求时间">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="StartTime" endKey="EndTime" :value="searchData"></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="default" :icon="Search" round @click="searchFuc">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
           
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column label="结果" width="80" align="center">
              <template v-slot="{ row }">
                <el-icon v-if="row.IsSuccess" color="#009933" :size="20"><Select /></el-icon>
                <el-icon v-else color="red" :size="20"> <CloseBold /></el-icon>
              </template>
            </el-table-column>
            <el-table-column prop="MallID" label="商场ID" width="80"></el-table-column>
            <el-table-column prop="SmsSendType" label="发送类型"></el-table-column>
            <el-table-column prop="UserId" label="账户" width="100" show-overflow-tooltip></el-table-column>
            <el-table-column prop="SmsType" label="短信类型" width="100"></el-table-column>
            <el-table-column prop="Owner" label="所属" width="140"></el-table-column>
            <el-table-column prop="Supplier" label="供应商" width="150"></el-table-column>
            <!-- <el-table-column prop="Sign" label="签名" width="100"></el-table-column>-->
            <el-table-column prop="Method" label="耗时毫秒" width="150">
              <template v-slot="{ row }"> {{ row.Mills }}</template>
            </el-table-column> 
            <el-table-column prop="Mobile" label="手机号" width="160"> </el-table-column>
            <el-table-column prop="Content" label="短信内容" width="160" show-overflow-tooltip> </el-table-column>
            <el-table-column prop="TracingId" label="TracingID" width="180"> 
              <template v-slot="{ row }">
                <el-button type="text" size="small" @click="goTracing(row.TracingId)">{{ row.TracingId }}</el-button>
              </template>
            </el-table-column>
            <el-table-column prop="Exception" label="异常" width="160" show-overflow-tooltip> </el-table-column>
            <el-table-column prop="Timestamp" label="请求时间" width="180"> </el-table-column>
            <el-table-column prop="operation" label="操作" fixed="right" width="100">
              <template v-slot="{ row }">
                <el-button type="text" size="small" @click="detail(row)">查看详情</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination v-show="table.total > 0" :total="table.total" :page="table.pageIndex" :limit="table.pageSize" @pagination="paginationFunc" />
        </div>
      </div>
    </div>
    <el-dialog v-model="detailDialog" title="接口请求详情" style="width: 90%" width="1000px" v-if="detailDialog">
      <el-form :model="detailData" label-width="100px" size="large">
        <el-row>
          <el-col :span="8">
            <el-form-item label="是否成功:" label-width="80px" class="el-custom-form-item">
              <el-icon v-if="detailData.IsSuccess" color="#009933" :size="20"><Select /></el-icon>
              <el-icon v-else color="red" :size="20"> <CloseBold /></el-icon>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="商场ID:" class="el-custom-form-item">
              {{ detailData.MallID }}
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="方法类型(毫秒):" label-width="120px" class="el-custom-form-item">
              {{ detailData.Method }}({{ detailData.Mills }}ms)
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="8">
            <el-form-item label="发送类型:" label-width="80px" class="el-custom-form-item">
              {{ detailData.SmsSendType }}
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="异常信息:" class="el-custom-form-item">
              {{ detailData.Exception }}
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="请求时间:" label-width="120px" class="el-custom-form-item">
              {{ detailData.Timestamp }}
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item label="请求地址:" label-width="80px" class="el-custom-form-item">
          {{ detailData.Url }}
        </el-form-item>
        <el-row>
          <el-col :span="12">
            <el-form-item label="请求参数:" label-width="80px" class="el-custom-form-item">
              <el-link type="primary" @click="copyJson($event, detailData.Request)">复制</el-link>
            </el-form-item>
            <el-form-item label="" label-width="0px">
              <pre :class="detailData.requestFormat">
                <code v-hljs :class="detailData.requestFormat">{{ detailData.Request }}</code>
              </pre>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="返回数据:" label-width="80px" class="el-custom-form-item">
              <el-link type="primary" @click="copyJson($event, detailData.Response)">复制</el-link>
            </el-form-item>
            <el-form-item label="" label-width="20px">
              <!-- <pre v-html="syntaxHighlight(detailData.Response)" class="custom-json-pre"></pre> -->
              <pre :class="detailData.requestFormat">
                <code v-hljs :class="detailData.requestFormat">{{ detailData.Response }}</code>
              </pre>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
    </el-dialog>
  </div>
</template>

<script lang="ts">
import Pagination from '@/components/Pagination/index.vue'
import { getList } from '@/api/project'
import { getSmsSendThirdLogPage } from '@/api/smsRecord'
import { getEnumDataDict, getAllMallListV2 } from '@/api/common'
import { useStore } from 'vuex'
import { useRouter } from 'vue-router'

import { defineComponent, ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, Edit, Plus } from '@element-plus/icons-vue'
import customDateTime from '@/components/customDateTimeV2/index.vue'
import moment from 'moment'
import Clipboard from 'clipboard'
import vkbeautify from 'vkbeautify'
import config from '@/utils/config'
export default defineComponent({
  components: { Pagination, customDateTime },
  setup() {
    const store = useStore()
    const router = useRouter()

    const end = new Date()
    const start = new Date()
    start.setTime(start.getTime())
    end.setTime(end.getTime() + 3600 * 1000 * 24 * 1)
    let searchData: any = reactive({
      StartTime: moment(start).format('YYYY-MM-DD 00:00:00'),
      EndTime: moment(end).format('YYYY-MM-DD 00:00:00'),
    })
    let table = reactive({
      pageIndex: 1,
      pageSize: 10,
      total: 20,
      pageData: [],
      listLoading: false,
    })
    let mallList: any = ref([])
    let tableData = ref([])
    let changeStockDialog = ref(false)
    let loading = ref(false)
    let changeRow: any = ref({})
    let incCount = ref(0)
    let enumDataDict: any = ref({})
    let selectLoading = ref(false)
    let getSmsRecord = async () => {
      if (!searchData.StartTime || !searchData.EndTime) {
        ElMessage.error('查询时间必须填写')
        return
      }
      if (!searchData.MallId) {
        ElMessage.error('商场必须选择')
        return
      }
      table.listLoading = true
      searchData.pageIndex = table.pageIndex
      searchData.pageSize = table.pageSize
      let response: any = await getSmsSendThirdLogPage(searchData)
      if (response.m == 1) {
        tableData.value = response.d.data.Data
        table.total = response.d.data.TotalCount
      }
      table.listLoading = false
    }

    let paginationFunc = async (e: any) => {
      table.pageIndex = e.page
      table.pageSize = e.limit
      await getSmsRecord()
    }

    let searchFuc = async () => {
      table.pageIndex = 1
      await getSmsRecord()
    }

    let getEnumDict = async () => {
      let response: any = await getEnumDataDict(reactive({ ClassName: 'SmsSendTypeEnum,Owner,SmsType,SmsState' }))
      if (response.m == 1 && response.d && response.d.data) {
        enumDataDict.value = { ...response.d.data }
      }
    }

    let detail = (row: any) => {
      // try {
      //   var jsonObj = JSON.parse(row.Content)
      //   if (jsonObj) {
      //     row.Content =vkbeautify.json(row.Content)
      //   }
      //   row.Content = JSON.stringify(JSON.parse(row.Content), null, '\t')
      // } catch (error) {
      //   try {
      //     const parser = new DOMParser()
      //     const xmlDoc = parser.parseFromString(row.Content, 'text/xml')
      //     if (xmlDoc.documentElement.tagName !== 'parsererror') {
      //       row.Content = vkbeautify.xml(row.Content, 2)
      //       row.requestFormat ="json xml"
      //     }
      //   } catch (error) {}
      // }
      row.requestFormat = 'json'
      try {
        var jsonObj = JSON.parse(row.Request)
        if (jsonObj) {
          row.Request = vkbeautify.json(row.Request)
        }
      } catch (error) {
        try {
          const parser = new DOMParser()
          const xmlDoc = parser.parseFromString(row.Request, 'text/xml')
          if (xmlDoc.documentElement.tagName !== 'parsererror') {
            row.Request = vkbeautify.xml(row.Request, 2)
            row.requestFormat = 'json xml'
          }
        } catch (error) {}
      }
      row.responseFormat = 'json'
      try {
        row.Response = JSON.stringify(JSON.parse(row.Response), null, '\t')
        var jsonObj = JSON.parse(row.Response)
        if (jsonObj) {
          row.Response = vkbeautify.json(row.Response)
        }
      } catch (error) {
        try {
          const parser = new DOMParser()
          const xmlDoc = parser.parseFromString(row.Response, 'text/xml')
          if (xmlDoc.documentElement.tagName !== 'parsererror') {
            row.Response = vkbeautify.xml(row.Response, 2)
            row.responseFormat = 'json xml'
          }
        } catch (error) {}
      }
      row.requestFormat = 'json'
      row.responseFormat = 'json'
      detailData.value = { ...row }
      detailDialog.value = true
    }
    let getMallList = async () => {
      let res: any = await getAllMallListV2()
      if (res.d) mallList.value = res.d
    }
    onMounted(async () => {
      // getSmsRecord()
      getMallList()
      getEnumDict()
    })

    //弹框
    let detailDialog = ref(false)
    let detailData: any = ref({})
    // let copy = (data: any) => {
    //   //创建input标签
    //   var input = document.createElement('input')
    //   //将input的值设置为需要复制的内容
    //   input.value = data
    //   //添加input标签
    //   document.body.appendChild(input)
    //   //选中input标签
    //   input.select()
    //   //执行复制
    //   document.execCommand('copy')
    //   //成功提示信息
    //   ElMessage.success('复制成功')
    //   //移除input标签
    //   document.body.removeChild(input)
    // }
    let copyJson = (e: any, json: any) => {
      copy(e.target, JSON.stringify(json))
    }

    let copy = (target: any, text: any) => {
      let clipboard = new Clipboard(target, { text: () => text })
      clipboard.on('success', function () {
        ElMessage.success('复制成功')
      })
      clipboard.on('error', function () {
        ElMessage.success('复制失败')
      })
    }
    let checkStringType = (inputString: any) => {
      try {
        const parsedJson = JSON.parse(inputString)
        return 'json'
      } catch (error) {
        try {
          const parser = new DOMParser()
          const xmlDoc = parser.parseFromString(inputString, 'text/xml')
          if (xmlDoc.getElementsByTagName('parsererror').length > 0) {
            return 'json'
          } else {
            return 'xml'
          }
        } catch (error) {
          return 'json'
        }
      }
    }
    let goOldPage=() => { 
      window.open(`${config.thirdApi_mp_domain}SmsSetting/SmsRecord`, '_blank');
    }
    let goTracing = (traceId:any) => { 
      window.open(`https://tracing.mallcoo.cn/?traceId=${traceId}`, '_blank');
    }
    return {
      searchData,
      Plus,
      Edit,
      table,
      changeStockDialog,
      tableData,
      changeRow,
      incCount,
      enumDataDict,
      getList,
      paginationFunc,
      detail,
      searchFuc,
      Search,
      loading,
      getSmsRecord,
      selectLoading,
      mallList,
      detailDialog,
      detailData,
      copyJson,
      checkStringType,
      goOldPage,
      goTracing
    }
  },
})
</script>
<style scoped lang="scss">
.el-custom-form-item {
  margin-bottom: 0px;
}
pre {
  width: 100%;
  display: block;
  padding: 0px 9.5px;
  font-size: 13px;
  line-height: 1.428571429;
  color: #333;
  word-break: break-all;
  word-wrap: break-word;
  background-color: #f5f5f5;
  border: 1px solid #ccc;
  max-height: 400px;
  overflow-y: auto;
}
pre code {
  background: none;
  border: 0;
  box-shadow: none;
  overflow: visible;
  padding: 0;
  font-size: inherit;
  white-space: pre-wrap;
}
</style>
