<!--白名单管理-->
<template>
  <div class="">
    <div class="mg-search-box">
      <el-form ref="formDataRef" :model="formData" label-width="100px" size="large">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="用户手机号：" prop="mobile">
              <el-input class="wd-320" v-model="formData.mobile" clearable placeholder="请输入用户手机号" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="会员卡号：" prop="cardNo">
              <el-input class="wd-320" v-model="formData.cardNo" clearable placeholder="请输入会员卡号" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="添加方式：" prop="addMethod">
              <el-select v-model="formData.addMethod" class="wd-320" 
                clearable
                filterable
                default-first-option
                :reserve-keyword="false" 
                placeholder="请选择添加方式">
                <el-option v-for="(item, index) in admothodtypes" :key="item.id" :value="item.id" :label="item.name"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="状态：" prop="whiteListStatus">
              <el-select v-model="formData.whiteListStatus" class="wd-320" 
                clearable
                filterable
                default-first-option
                :reserve-keyword="false" 
                placeholder="请选择状态">
                <el-option v-for="(item, index) in statetypes" :key="item.id" :value="item.id" :label="item.name"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="用户ID：" prop="userId">
              <el-input class="wd-320" v-model="formData.userId" clearable placeholder="请输入用户ID" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="添加时间：" prop="startTime">
              <div class="wd-320">
                <el-date-picker
                  class="custom-el-date-picker"
                  style="width:100%"
                  v-model="formData.startTime"
                  format="YYYY-MM-DD HH:mm:ss"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  type="datetimerange"
                  range-separator="-"
                  start-placeholder="开始时间"
                  end-placeholder="结束时间"
                  :default-time="defaultTime"
                />
              </div>
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item>
          <el-button size="default" plain type="primary" @click="submitForm" :icon="Search">查询</el-button>
          <el-button size="default" plain type="default" @click="resetForm(formDataRef)">重置</el-button>
        </el-form-item>
      </el-form>
    </div>
    <div class="mg-operation-box">
      <el-button plain type="primary" @click="manuallist">手动添加</el-button>
      <el-button plain type="primary" @click="exporttable">导入excel表格</el-button>
    </div>
    <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 100%;" v-loading="tableData.loading">
      <el-table-column label="用户手机号" width="200" prop="mobile"></el-table-column>
      <el-table-column label="用户ID" width="180" prop="uid"></el-table-column>
      <el-table-column label="会员卡号" width="180" prop="cardNo"></el-table-column>
      <el-table-column label="添加方式" width="180" prop="methodname"></el-table-column>
      <el-table-column label="添加原因" width="180" prop="addReason"></el-table-column>
      <el-table-column label="状态" width="180" prop="interceptstatus"></el-table-column>
      <el-table-column label="添加时间" width="180" prop="createTime"></el-table-column>
      <el-table-column label="添加人" width="180" prop="creator"></el-table-column>
      <el-table-column label="最后操作时间" width="180" prop="updateTime"></el-table-column>
      <el-table-column label="最后操作人" width="180" prop="updator"></el-table-column>
      <el-table-column fixed="right" label="操作" min-width="150">
        <template v-slot="scope">
          <el-button link type="primary" size="small" @click="removeItem(scope.row.mobile)" v-if="scope.row.whiteListStatus==1">移除</el-button>
        </template>
      </el-table-column>
    </el-table>
    <div class="mg-pagination-box">
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </div>

    <!--手动添加手机号-->
    <el-dialog v-model="showModel" title="手动添加手机号" width="700px" @close="resetData">
      <el-form ref="searchDataRef" :model="searchData">
        <div class="marb30">支持中国大陆11位手机号，或选择国际区号后输入对应号码，不可含有空格或任何符号、字母、汉字。</div>
        <div class="seachlist">
          <el-row :gutter="20" class="mg-b-20" v-for="(item,index) in searchData.mobileList" :key="index">
            <el-form-item>
              <el-col :span="12">
                <el-input
                  v-model.trim="item.mobile"
                  placeholder="输入手机号"
                  :maxlength="item.countryCode === defaultCountryCode ? 11 : 15"
                  @blur="checkmobile(item.mobile,index,item.countryCode)"
                >
                  <template #prepend>
                    <el-select
                      v-model="item.countryCode"
                      filterable
                      placeholder="区号"
                      style="width:80px"
                    >
                      <el-option
                        v-for="code in mobileCodeList"
                        :key="code.id"
                        :label="'+' + code.code"
                        :value="code.code"
                      >
                        <span>{{ code.name }}</span>
                        <span style="float:right;color:#8492a6;font-size:12px">+{{ code.code }}</span>
                      </el-option>
                    </el-select>
                  </template>
                </el-input>
                <template v-if="searchData.errorlist.length>0">
                  <el-text class="mx-1 errortip" type="danger" v-if="searchData.errorlist[index]?.failMsg">{{ searchData.errorlist[index].failMsg }}</el-text>
                </template>
              </el-col> 
              <el-col :span="12">
                <el-input
                  class="wd-250"
                  v-model="searchData.mobileList[index].reason"
                  placeholder="输入添加原因，不超过10个字"
                  maxlength="10"
                ></el-input>
              </el-col>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" size="small" @click="deleteItem(index)">删除</el-button>
            </el-form-item>
          </el-row>
          <el-row>
            <el-button type="primary" size="small" @click="addItem" :icon="Plus">添加</el-button>
          </el-row>
        </div>
      </el-form>
      <template #footer>
        <div class="dialog-footer">
          <el-button type="primary" @click="handlesave">保存</el-button>
          <el-button type="primary" plain @click="showModel = !showModel">关闭</el-button>
        </div>
      </template>
    </el-dialog>

    <!--导入excel-->
    <el-dialog v-model="showExcelpop" title="导入excel表格" width="700px">
      <div class="seartxt">
        <div>请将需要添加的手机号放置在表格A列，A2单元格开始，每个单元格一个手机号。如果手机号已经在白名单中，将不会重复添加。</div>
        <div>支持中国大陆11位手机号（直接填写，如 13812345678），或国际手机号（含区号前缀，仅支持1-2025551234）。不可含有空格或汉字。</div>
        <div>上传表格仅支持 xls、xlsx、csv 格式。可下载 <el-link type="primary" @click="downloadExcel">示例表格</el-link></div>
      </div>
      <el-form-item label="添加原因：">
        <el-input
          v-model="excelreason"
          placeholder="输入添加原因，不超过10个字"
          maxlength="10"
          clearable
        ></el-input>
      </el-form-item>
      <el-upload class="upload-demo" :auto-upload="false" :limit="1" :on-remove="upremove" :on-exceed="handleExceed" :on-change="upexcel" :file-list="fileList" :accept="'.xls,.xlsx,.csv'">
        <el-button size="small" type="primary">上传表格</el-button>
      </el-upload>
      <div class="upinfor" v-if="excelData.totalCount">
        <div>上传表格共：{{excelData.totalCount}}条</div> 
        <div>校验通过手机号：{{excelData.validCount}}条</div> 
        <div>不通过即将舍弃手机号：{{excelData.errorCount}}条</div> 
        <div class="uptable" v-if="excelData.errorList.length>0">
          <el-table :data="excelData.errorList" ref="multipleTable" stripe style="width:700px;max-width:100%;" v-if="excelData.errorList">
            <el-table-column label="行数" width="330" prop="rowNo">
              <template v-slot="scope">第{{ scope.row.rowNo }}行</template></el-table-column>
            <el-table-column label="手机号" width="330" prop="mobile"></el-table-column>
          </el-table>
        </div>
      </div> 
      <template #footer>
        <div class="dialog-footer">
          <el-button type="primary" @click="handlesaveexcel">保存</el-button>
          <el-button type="primary" plain @click="showExcelpop = !showExcelpop">关闭</el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, ref, reactive, watchEffect } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { TabsPaneContext,UploadExcel } from 'element-plus'
import { Search, Plus } from '@element-plus/icons-vue'
import { downLoadFile } from '@/utils'
import * as XLSX from 'xlsx'
import { saveAs } from 'file-saver'
const route = useRoute()
const use_Router = useRouter()
const mallID = ref(route.query.mallID || '10365')
import type { FormInstance } from 'element-plus'
import axios from 'axios'
const formDataRef = ref<FormInstance>()
const searchDataRef = ref<FormInstance>()
const showModel = ref(false)
const showExcelpop = ref(false)
import config from '@/utils/config'
const now_envbase = config.mpBase
const excelData = ref({
  totalCount:'',
  validCount:'',
  errorCount:'',
  errorList:[],
})
const defaultTime = [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 2, 1, 23, 59, 59)]
const fileList = ref([])
const formData = ref({
  addMethod:'',
  mobile:'',
  whiteListStatus:'',
  startTime:'',
  endTime:'',
  userId:'',
  cardNo:'',
})
const excelreason = ref('')
// 国际区号列表
const mobileCodeList = ref<any[]>([])
// 默认中国大陆区号
const defaultCountryCode = '86'
let searchData = ref({
  mobileList:[{
    mobile:'',
    reason:'',
    countryCode: defaultCountryCode,
  }],
  errorlist:[{
    failMsg:''
  }],
})
let admothodtypes = reactive([
  {
    id: 1,
    name: '手动添加',
  },
  {
    id: 2,
    name: 'excel导入',
  },
  {
    id: 3,
    name: '拦截中添加',
  },
  {
    id: 4,
    name: '黑名单添加',
  },
])
let statetypes = reactive([
  {
    id: 1,
    name: '生效中',
  },
  {
    id: 2,
    name: '已移除',
  },
])
let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  loading:false,
})


// 获取拦截记录
const getdata = async () => {
  let postdata = {
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...formData.value,
    startTime: formData.value.startTime?formData.value.startTime[0]:'',
    endTime: formData.value.startTime?formData.value.startTime[1]:'',
  }
  const res: any = await getwhiteList({...postdata})
  if (res.bizCode === 1) {
    const result = res.data?.data ? res.data.data : []
    result.forEach((item)=>{
      item.methodname = getvalue(admothodtypes,item.addMethod)
      item.interceptstatus = getvalue(statetypes,item.whiteListStatus)
    })
    Object.assign(tableData, {
      data: result,
      totalCount: res.data?.totalCount ? res.data.totalCount : 0,
    })
  } else {
    Object.assign(tableData, {
      data: [],
      totalCount: 0,
    })
  }
}

//根据接口返回id获取name
const getvalue = (obj,item)=>{
  let val = obj.find((item2)=>{
    return item2.id == item
  })
  return val.name
}

//点击查询
const submitForm = () => {
  tableData.pageIndex = 1
  getdata()
}

//手动添加白名单
const manuallist =async() => {
  showModel.value = true
}

//移除白名单
const removeItem = async(mobile)=>{
  const res: any = await removewhiteList({
    mallId: mallID.value,
    mobile: mobile,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '移除成功',
      type: 'success',
    })
    showModel.value = false
    getdata()
  }else{
    ElMessage({
      message: res?.msg,
      type: 'error',
    })
  }
}

//导入excel
const exporttable = ()=>{
  showExcelpop.value = true
  excelreason.value = ''
  fileList.value=[]
  excelData.value.totalCount=''
}

// 下载示例表格
const downloadExcel =async()=> {
  const url = `${now_envbase}/a/userriskcontrol/static/example.xlsx`; // 替换为你的Excel文件的URL
  
  // 发起GET请求来获取Excel文件的二进制数据
  axios.get(url, { responseType: 'blob' })
    .then(response => {
      // 创建一个Blob对象
      const blob = new Blob([response.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
      
      // 使用FileSaver.js来保存文件
      saveAs(blob, '示例表格.xlsx');
    })
    .catch(error => {
      console.error('下载Excel文件失败：', error);
    });
}

//上传表格
const upexcel = async(file)=>{
  var testmsg = file.name.substring(file.name.lastIndexOf('.') + 1)
  if (['xls', 'xlsx','csv'].indexOf(testmsg.toLowerCase()) == -1) {
    ElMessage({
      message: '只能上传.XLS,.XLSX,.CSV格式的文件!',
      type: 'error',
    })
    fileList.value = []
    return
  }
  //将选取的文件拿到，这里需要根据自己业务来写
  fileList.value[0] = file.raw
  checkfile()
}

const handleExceed = async(file)=>{
  fileList.value=[]
  fileList.value[0] = file[0]
  checkfile()
}

//移除表格
const upremove = async()=>{
  excelData.value={}
}

const checkfile = async()=>{
  const res: any = await whiteListimportcheck({
    mallId: mallID.value,
    file:fileList.value[0],
  })
  if (res.bizCode === 1) {
    excelData.value = res.data
  }else{
    ElMessage({
      message: res?.msg,
      type: 'error',
    })
    fileList.value=[]
  }
}

//切换一级tab
const handleClick = (tab: TabsPaneContext, event: Event) => {
  activeName.value = tab.props.name
}

//删除
const deleteItem = (index: number) => {
  searchData.value.mobileList.splice(index, 1)
  searchData.value.errorlist.splice(index, 1)
}

//添加
const addItem = (index: number) => {
  searchData.value.mobileList.push({mobile:'',reason:'',countryCode: defaultCountryCode})
  searchData.value.errorlist.push({failMsg:''})
}

//保存手机号
const handlesave = async() => {
  let filterarr = searchData.value.errorlist.filter((item)=>{
    return item.failMsg!=''
  })
  if(filterarr.length>0){
    return
  }
  const res: any = await addwhiteList({
    mallId:mallID.value,
    mobileList:searchData.value.mobileList.map((item:any)=>({
      mobile:`${item.countryCode}-${item.mobile}`,
      reason:item.reason,
    })),
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '保存成功',
      type: 'success',
    })
    showModel.value = false
    getdata()
  }else{
    if(res.bizCode ==3){
      //请选择登录态
      ElMessage({
        message: res?.msg,
        type: 'error',
      })
    }else{
      let result = res?.data
      if(result?.length>0){
        searchData.value.errorlist.forEach((item,index)=>{
          item.failMsg = result[index].failMsg
        })
      }else{
        ElMessage({
          message: res?.msg,
          type: 'error',
        })
      }
    }
  }
}

//保存导入excel
const handlesaveexcel =async()=>{
  if(!fileList.value[0]){
    ElMessage({
      message: '请上传表格',
      type: 'error',
    })
    return
  }
  const res: any = await getimportexcel({
    mallId:mallID.value,
    reason:excelreason.value,
    file:fileList.value[0],
  })
  if (res.bizCode === 1) {
    tableData.loading=true
    setTimeout(() => {
      getdata()
      ElMessage({
        message: '保存成功',
        type: 'success',
      })
      tableData.loading=false
    }, 6000)
    showExcelpop.value = false
  }
}

//验证手机号
const checkmobile = async(value:any,index:any,countryCode?:any)=>{
  if(value){
    if(countryCode === defaultCountryCode){
      //中国大陆11位手机号
      let tMobile = /^1[0-9]\d{9}$/
      if(!value || !tMobile.test(value)){
        searchData.value.errorlist[index].failMsg='请输入正确的手机号'
      }else{
        searchData.value.errorlist[index].failMsg=''
      }
    }else{
      //国际号码：仅校验纯数字，长度4-15（E.164：含国家码最长15位）
      let tMobile = /^\d{4,15}$/
      if(!value || !tMobile.test(value)){
        searchData.value.errorlist[index].failMsg='请输入正确的手机号'
      }else{
        searchData.value.errorlist[index].failMsg=''
      }
    }
  }
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getdata()
}

const resetData = async()=>{
  showModel.value = false
  searchData.value = {
    mobileList:[{
      mobile:'',
      reason:'',
      countryCode: defaultCountryCode,
    }],
    errorlist:[{
      failMsg:''
    }]
  }
}

//重置
const resetForm = (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
  getdata()
}

//获取国际手机号区号列表
const getmobilecodelist = async()=>{
  const res: any = await getinternationalmobilecode({ mallId:mallID.value})
  if (res.bizCode === 1) {
    mobileCodeList.value = res.data || []
    //保证默认区号在列表中存在
    const hasDefault = mobileCodeList.value.some((item:any)=>item.code === defaultCountryCode)
    searchData.value.mobileList.forEach((item:any)=>{
      if(!item.countryCode){
        item.countryCode = hasDefault ? defaultCountryCode : (mobileCodeList.value[0]?.code || '')
      }
    })
  }else{
    ElMessage.error(res?.msg)
  }
}

onMounted(async () => {
  getdata()
  getmobilecodelist()
})

</script>
<style lang="scss" scoped>
.mg-tit-bar {
  display: flex;
  justify-content: space-between;
  height: 57px;
  line-height: 57px;
  padding: 0 20px;
  border-bottom: 1px solid #e4e7ed;
  background-color: #fff;
  h1 {
    margin: 0;
    font-size: 18px;
    color: #303133;
    line-height: 57px;
  }
}
.mg-b-20{
  margin-bottom:20px;
}

.errortip{
  position:absolute;bottom:-30px;left:10px;white-space:nowrap;
}

.mg-container-box {
  margin: 20px 0 0 20px;
}
.seachlist{margin-top:10px;}

.mg-b-30{margin-bottom:30px;}

.upinfor{
  margin-top:20px;
  border-top:1px #dcdfe6 solid;
  padding-top:20px;
}

.el-table--fit{
  border-right:1px #ebeef5 solid;
}
.uptable{
  margin-top:10px;
  max-height:300px;
  overflow-y:scroll;
}
:deep(.custom-el-date-picker) {
  &.el-date-editor .el-range__icon {
    display: none;
  }
}
.seartxt{
  text-indent:30px;
  margin-bottom:20px;
  a{text-indent:0;}
}
</style>
