<!--拦截记录-->
<template>
  <div class="">
    <div class="mg-search-box">
      <el-form ref="formDataRef" :model="formData" label-width="100px" size="large">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="拦截点：" prop="interceptPoint">
              <el-select v-model="formData.interceptPoint" class="wd-320"
                clearable
                filterable
                default-first-option
                :reserve-keyword="false" 
                placeholder="请选择拦截点">
                <el-option v-for="(item, index) in optionsintercept" :key="item.id" :value="item.id" :label="item.name"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="拦截类型：" prop="interceptType">
              <el-select v-model="formData.interceptType" class="wd-320"
                clearable
                filterable
                default-first-option
                :reserve-keyword="false"
                placeholder="请选择拦截类型"
              >
                <el-option v-for="item in optionsintertype" :key="item.id" :label="item.name" :value="item.id"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="手机号国别：" prop="mobilePrefix	">
              <el-input class="wd-320" v-model="formData.mobilePrefix	" clearable placeholder="请输入手机号国别" />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="用户手机号：" prop="mobile">
              <el-input class="wd-320" v-model="formData.mobile" clearable placeholder="请输入用户手机号" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="用户ID：" prop="userId">
              <el-input class="wd-320" v-model="formData.userId" clearable placeholder="请输入用户ID" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="会员卡号：" prop="cardNo">
              <el-input class="wd-320" v-model="formData.cardNo" clearable placeholder="请输入会员卡号" />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="发生环境：" prop="sourceType">
              <el-select v-model="formData.sourceType" class="wd-320" 
                clearable
                filterable
                default-first-option
                :reserve-keyword="false" 
                placeholder="请选择发生环境">
                <el-option v-for="(item, index) in optionssourceType" :key="item.id" :value="item.id" :label="item.name"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="发生时间：" prop="startTime">
              <div class="wd-320">
                <el-date-picker
                  style="width:100%"
                  class="custom-el-date-picker"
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
      <template v-if="checkPermission(qyPermisstion.RiskInterceptRuleConfig)">
        <el-button plain type="primary" @click="setrule">黑名单规则配置</el-button>
      </template>
      <template v-if="checkPermission(qyPermisstion.RiskInterceptRecordExport)">
        <el-button v-if="loading" type="primary" plain loading>导出中</el-button>
        <el-button plain type="primary" @click="handleExport" v-else>拦截记录导出</el-button>
      </template>
    </div>
    <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 100%;">
      <el-table-column label="拦截点" width="180" prop="interceptpoint"></el-table-column>
      <el-table-column label="拦截类型" width="180" prop="interceptName"></el-table-column>
      <el-table-column label="手机号国别" min-width="180" prop="mobilePrefix"></el-table-column>
      <el-table-column label="用户手机号" width="200" prop="mobile"></el-table-column>
      <el-table-column label="用户ID" width="180" prop="userId"></el-table-column>
      <el-table-column label="会员卡号" width="180" prop="cardNo"></el-table-column>
      <el-table-column label="发生环境" width="180" prop="sourceName"></el-table-column>
      <el-table-column label="发生时间" width="180" prop="createTime"></el-table-column>
      <el-table-column fixed="right" label="操作" min-width="150">
        <template v-slot="scope" v-if="checkPermission(qyPermisstion.RiskWhiteListManage)">
          <el-button link type="primary" size="small" @click="joinlist(scope.row.mobile)" v-if="!scope.row.inWhiteList">加入白名单</el-button>
        </template>
      </el-table-column>
    </el-table>
    <div class="mg-pagination-box">
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </div>

    <!--添加白名单-->
    <el-dialog v-model="showModel" title="添加白名单" width="600px">
        <div class="marb30">请确认是否将 {{joinlistdata.mobile}} 手机号添加至白名单?</div>
        <el-form-item label="添加原因：" prop="reason">
          <el-input
            type="input"
            v-model="joinlistdata.reason"
            placeholder="输入添加原因，不超过10个字，用户不可见"
            maxlength="10"
            show-word-limit
          ></el-input>
        </el-form-item>
        <template #footer>
          <div class="dialog-footer">
            <el-button type="primary" @click="handlesave">保存</el-button>
            <el-button type="primary" plain @click="showModel = !showModel">关闭</el-button>
          </div>
        </template>
    </el-dialog>

    <!--黑名单规则配置-->
    <el-dialog title="黑名单规则配置" width="900px" v-model="showRuleModel" @close="handleCancel">
      <template #header="{ titleId, titleClass }">
        <div class="my-header">
          <header :id="titleId" :class="titleClass">
            <span class="marr10">黑名单规则配置</span>
            <el-switch v-model="ruledata.openIntercept"></el-switch>
            <el-text class="errortip" type="danger">（微信小程序版本需2.73.0及以上，支付宝小程序版本需1.0.201及以上）</el-text>
          </header>
        </div>
      </template>
      <el-form ref="ruleDataRef" :model="ruledata" :rules="ruleDataRules">
        <template v-if="ruledata.openIntercept">
          <el-form-item label="拦截节点：" prop="interceptPointList1" label-width='130px'>
            <el-checkbox-group v-model="ruledata.interceptPointList1" text-color="#000">
              <el-checkbox v-for="item in optionsintercept" :key="item.id" :label="item.name"></el-checkbox>
            </el-checkbox-group>
          </el-form-item>
          <div class="memotip">将在配置的用户操作节点，对符合的黑名单的用户进行的对应行为进行拦截。只有项目操作人员将其移出黑名单或加入白名单后，才能正常使用。</div>
          
          <el-form-item label="号段拦截：" prop="numSegmentIntercept" label-width='130px'>
            <el-switch v-model="ruledata.numSegmentIntercept"></el-switch>
          </el-form-item>
          <div class="memotip">开启后，针对中国大陆地区手机号指定号段进行拦截</div>
          
          <template v-if="ruledata.numSegmentIntercept">
            <el-form-item label="拦截号段：" prop="allNumSegmentList" label-width='130px'>
              <el-checkbox-group v-model="ruledata.numberSegment" text-color="#000">
                <el-checkbox v-for="item in ruledata.allNumSegmentList" :key="item" :label="item">{{item}}</el-checkbox>
              </el-checkbox-group>
            </el-form-item>
            <div class="memotip">
              <div>以上列出均为黑产较常使用<strong>虚拟手机号号段</strong>。</div>
              <div>并且黑产倒卖权益较多的项目，虚拟号段注册用户占比<strong>显著高于</strong>其他项目。</div>
              <div>虚拟号段管控将有助于防治黑产，但可能存在部分合法使用虚拟号段用户被误杀。</div>
            </div>

            <el-form-item label="自定义拦截号段：" label-width='130px'>
              <el-button type="primary" size="small" @click="addCustomSegment" :icon="Plus">新增号段</el-button>
            </el-form-item>
            <el-table :data="ruledata.customizeInterceptSegment" class="custom-segment-table" style="width:calc(100% - 130px);margin-left:130px;margin-bottom:10px;" v-if="ruledata.customizeInterceptSegment && ruledata.customizeInterceptSegment.length>0">
              <el-table-column label="手机号国别" min-width="200">
                <template v-slot="scope">
                  <div class="seg-cell">
                    <el-select v-model="scope.row.internationalMobileID" filterable placeholder="请选择国别" style="width:100%">
                      <template v-if="mobileCodeGrouped">
                        <el-option-group v-for="group in mobileCodeGroups" :key="group.label" :label="group.label">
                          <el-option v-for="code in group.options" :key="code.id" :label="code.name + ' (+' + code.code + ')'" :value="code.id"></el-option>
                        </el-option-group>
                      </template>
                      <el-option v-else v-for="code in mobileCodeList" :key="code.id" :label="code.name + ' (+' + code.code + ')'" :value="code.id"></el-option>
                    </el-select>
                    <div class="seg-tip" v-if="scope.row.countryError">{{scope.row.countryError}}</div>
                  </div>
                </template>
              </el-table-column>
              <el-table-column label="号码前缀" min-width="180">
                <template v-slot="scope">
                  <div class="seg-cell">
                    <el-input v-model="scope.row.numberPrefix" v-input.num placeholder="请输入号码前缀" maxlength="8" @blur="checkprefix(scope.$index)"></el-input>
                    <div class="seg-tip" v-if="scope.row.prefixError">{{scope.row.prefixError}}</div>
                  </div>
                </template>
              </el-table-column>
              <el-table-column label="说明" min-width="220">
                <template v-slot="scope">
                  <el-input v-model="scope.row.remark" placeholder="请输入说明" maxlength="50" show-word-limit></el-input>
                </template>
              </el-table-column>
              <el-table-column label="操作" width="100">
                <template v-slot="scope">
                  <el-button link type="primary" size="small" @click="removeCustomSegment(scope.$index)">删除</el-button>
                </template>
              </el-table-column>
            </el-table>
            <div class="memotip">号码前缀仅支持数字，长度 2-8 位，不支持通配符或正则。国别选择中"其他"分组为当前项目未支持的国际区号，仅用于拦截规则配置。</div>

            <el-form-item label="拦截方式：" prop="interceptMethod" label-width='130px'>
              <el-radio-group v-model="ruledata.interceptMethod">
                <el-radio v-for="item in optionmethod" :key="item.id" :label="item.id">{{item.name}}</el-radio>
              </el-radio-group>
            </el-form-item>
            <div class="memotip">
              <div><strong>禁止：</strong>用户将无法在对应节点下完成操作，将引导用户必须前往客服台，由客服人员添加至白名单。</div>
              <div><strong>必须使用小程序授权组件获取手机号：</strong>将引导指定号段用户必须使用微信小程序手机号授权组件或微信会员卡组件授权手机号才能完成配置的拦截节点的操作</div>
            </div>

            <el-form-item label="客服电话：" prop="serviceMobile" label-width='130px'>
              <el-input class="wd-320" v-model="ruledata.serviceMobile" clearable placeholder="请输入客服电话" />
            </el-form-item>
            <div class="memotip">可填写一个客服电话，在用户被拦截时提示，用户可拨打此电话寻求帮助。如不配置则不会在客户端展示。</div>
          </template>
          
          <el-form-item label="指定手机号拦截：" prop="mobileIntercept" label-width='130px'>
            <el-switch v-model="ruledata.mobileIntercept"></el-switch>
          </el-form-item>
          <div class="memotip">开启后，在黑名单中的手机号将在拦截节点处被拦截，无法进行响应操作。具体手机号请在：黑名单手机号管理 中进行配置</div>
        </template>
        <div class="taC" v-else>请开启开关后配置黑名单拦截能力</div>
      </el-form>
      <template #footer>
        <div class="dialog-footer">
          <el-button type="primary" @click="handlerulesave">保存</el-button>
          <el-button type="primary" plain  @click="handleCancel">关闭</el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, ref, reactive, watchEffect } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import { Search, Plus } from '@element-plus/icons-vue'
import axios from 'axios'
const route = useRoute()
const use_Router = useRouter()
const mallID = ref(route.query.mallID || '10307')
const formDataRef = ref<FormInstance>()
const ruleDataRef = ref<FormInstance>()
const defaultTime = [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 2, 1, 23, 59, 59)]
const formData = ref({
  interceptPoint:'',
  mobilePrefix:'',
  mobile:'',
  interceptType:'',
  userId:'',
  cardNo:'',
  sourceType:'',
  startTime:'',
  endTime:'',
})
const ruleDataRules = reactive<FormRules>({
  interceptPointList1: [{ type: 'array',required: true, message: '请选择拦截节点', trigger: 'change'}],
  interceptMethod: [{ required: true, message: '请选择拦截方式', trigger: 'change' }],
})
const ruledata = ref({
  mainbtn:false,
  interceptPointList1:[],
  interceptMethod:'',
  numberSegment:[],
  openIntercept:false,
  numSegmentIntercept:false,
  allNumSegmentList:[],
  serviceMobile:'',
  mobileIntercept:false,
  customizeInterceptSegment:[] as any[],
  interceptPointList:[],
  openInterceptold:false,
})
// 国际区号列表（扁平）
const mobileCodeList = ref<any[]>([])
// 国际区号分组列表（后端返回分组时使用）
const mobileCodeGroups = ref<any[]>([])
// 是否启用分组渲染
const mobileCodeGrouped = ref(false)
const joinlistdata = ref({
  mallId:'',
  mobile:'',
  reason:'',
})
const optionsintercept = reactive([
  {
    id: 1,
    name: '注册',
  },
  {
    id: 2,
    name: '登录',
  },
])
const optionsintertype = reactive([
  {
    id: 1,
    name: '用户冻结',
  },
  {
    id: 20,
    name: '黑名单',
  },
  {
    id: 30,
    name: '号段',
  },
])
const optionmethod = reactive([
  {
    id: 1,
    name: '禁止',
  },
  {
    id: 2,
    name: '必须使用小程序授权组件获取手机号',
  }
])
const optionssourceType = reactive([])
const showModel = ref(false)
const showRuleModel = ref(false)
const loading = ref(false)
let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})
import config from '@/utils/config'
const now_env = config.mpBase
const exporturl = ref(`${now_env}/a/home/export/mlist?mallID=${mallID.value}`)
//切换一级tab
const handleClick = (tab: TabsPaneContext, event: Event) => {
  activeName.value = tab.props.name
  getdata()
}

const handleExport = async () => {
  loading.value = true

  const res: any = await getrecordExport({
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...formData.value,
    startTime: formData.value.startTime?formData.value.startTime[0]:'',
    endTime: formData.value.startTime?formData.value.startTime[1]:'',
  })

  if (res.bizCode === 1) {
    //跳转下载中心
    window.open(exporturl.value, '_blank')
    loading.value = false
  } else {
    loading.value = false
    ElMessage.error(res.msg)
  }
}

// 获取拦截记录
const getdata = async () => {
  const res: any = await getinterceptlist({
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...formData.value,
    startTime: formData.value.startTime?formData.value.startTime[0]:'',
    endTime: formData.value.startTime?formData.value.startTime[1]:'',
  })
  if (res.bizCode === 1) {
    const result = res.data?.data ? res.data.data : []
    if(result.length>0){
        result.forEach((item)=>{
        item.sourceName = getvalue(optionssourceType,item.sourceType)
        item.interceptName = getvalue(optionsintertype,item.interceptType)
        item.interceptpoint = getvalue(optionsintercept,item.interceptPoint)
      })
    }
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

// 获取发生来源枚举列表
const getsource = async () => {
  const res: any = await sourceTypeList({})
  if (res.bizCode === 1) {
    const result = res?.data ? res?.data : []
    let arr = Object.entries(result)
    arr.forEach((item)=>{
      optionssourceType.push({
        id: item[0],
        name: item[1],
      })
    })
  }
  getdata()
}

// 获取拦截配置
const getinterconfig = async () => {
  axios.post(`/api/userriskcontrol/risk/intercept/get/config?mallId=${mallID.value}`,{mallId: mallID.value})
  .then(response=>{
    if(response.data.d.bizCode == 1){
      const result = response.data.d.data
      //筛选出选中的拦截号段
      let arr = []
      result.allNumSegmentList.map((item1,idx1)=>{
        if(result.numSegmentList){
          result.numSegmentList.map((item2)=>{
            if(item1==item2){
              arr.push(item2)
            }
          })
          result.numberSegment = arr
        }else{
          result.numberSegment = []
        }
      })
      
      ruledata.value = result
      ruledata.value.openInterceptold = result.openIntercept
      //回显自定义拦截号段时，补齐前端校验字段
      if(result.customizeInterceptSegment && result.customizeInterceptSegment.length>0){
        ruledata.value.customizeInterceptSegment = result.customizeInterceptSegment.map((item:any)=>({
          ...item,
          prefixError:'',
        }))
      }else{
        ruledata.value.customizeInterceptSegment = []
      }

      let interarr = []
      optionsintercept.map((item1)=>{
        ruledata.value.interceptPointList.map((item2)=>{
          if(item1.id == item2){
            interarr.push(item1.name)
          }
        })
      })
      ruledata.value.interceptPointList1 = interarr
        
    }
  }).catch(response=>{
  })
}

//根据接口返回id获取name
const getvalue = (obj,item)=>{
  let val = obj.find((item2)=>{
    return item2.id == item
  })
  return val.name
}

//加入白名单
const joinlist =async (mobile: any) => {
  joinlistdata.value.mobile = mobile
  joinlistdata.value.mallId = mallID.value
  joinlistdata.value.reason = ''
  showModel.value = true
}

//保存白名单
const handlesave = async()=>{
  const res: any = await interceptaddwhiteList({...joinlistdata.value})
  if (res.bizCode === 1) {
    ElMessage.success('保存成功')
    showModel.value = false
    getdata()
  }else{
    ElMessage.error(res.msg)
  }
}

//显示黑名单拦截弹框
const setrule = async()=>{
  showRuleModel.value =true
  getinterconfig()
  getmobilecodelist()
}

//关闭黑名单弹框
const handleCancel = async()=>{
  showRuleModel.value =false
  if(ruledata.value.openInterceptold){
    ruledata.value.openIntercept = true
  }else{
    ruledata.value.openIntercept = ruledata.value.openInterceptold
    ruledata.value.numberSegment = ''
  }
  ruleDataRef.value.resetFields()
}

//获取国际手机号区号列表
const getmobilecodelist = async()=>{
  const res: any = await getinternationalmobilecode({ mallId:mallID.value})
  if (res.bizCode === 1) {
    const list = res.data || []
    //每条区号含 supportGlobalMobile：1=已支持国际区号，0=未支持（归入"其他"分组）
    const supported:any[] = []
    const others:any[] = []
    list.forEach((item:any)=>{
      if(item.supportGlobalMobile == 1){
        supported.push(item)
      }else{
        others.push(item)
      }
    })
    mobileCodeList.value = list
    mobileCodeGrouped.value = true
    mobileCodeGroups.value = [
      { label:'支持的国际区号', options: supported },
      { label:'其他（未支持的国际区号）', options: others },
    ]
  }else{
    ElMessage.error(res?.msg)
  }
}

//新增自定义拦截号段
const addCustomSegment = ()=>{
  if(!ruledata.value.customizeInterceptSegment){
    ruledata.value.customizeInterceptSegment = []
  }
  ruledata.value.customizeInterceptSegment.push({
    internationalMobileID:'',
    internationalMobileCode:'',
    numberPrefix:'',
    remark:'',
    prefixError:'',
    countryError:'',
  })
}

//删除自定义拦截号段
const removeCustomSegment = (index:number)=>{
  ruledata.value.customizeInterceptSegment.splice(index, 1)
}

//校验号码前缀：仅数字，长度2-8位
const checkprefix = (index:number)=>{
  const row = ruledata.value.customizeInterceptSegment[index]
  if(!row) return
  const val = row.numberPrefix
  if(!val){
    row.prefixError = '请输入号码前缀'
  }else if(!/^\d{2,8}$/.test(val)){
    row.prefixError = '仅支持数字，长度2-8位'
  }else{
    row.prefixError = ''
  }
}

//保存黑名单拦截配置
const handlerulesave = async()=>{
  //校验自定义拦截号段：国别必选，号码前缀仅数字2-8位
  if(ruledata.value.customizeInterceptSegment && ruledata.value.customizeInterceptSegment.length>0){
    let hasError = false
    ruledata.value.customizeInterceptSegment.forEach((item:any)=>{
      if(!item.internationalMobileID){
        hasError = true
        item.countryError = '请选择国别'
      }else{
        item.countryError = ''
      }
      if(!item.numberPrefix){
        item.prefixError = '请输入号码前缀'
        hasError = true
      }else if(!/^\d{2,8}$/.test(item.numberPrefix)){
        item.prefixError = '仅支持数字，长度2-8位'
        hasError = true
      }else{
        item.prefixError = ''
      }
    })
    if(hasError){
      ElMessage.error('请完善自定义拦截号段配置')
      return
    }
  }
  let postdata = {}
  let interarr = []
  if(ruledata.value.interceptPointList1.length>0){
    optionsintercept.map((item1)=>{
      ruledata.value.interceptPointList1.map((item2)=>{
        if(item1.name == item2){
          interarr.push(item1.id)
        }
      })
    })
  }
  //提交时剔除前端校验字段，并补全 internationalMobileCode
  const customList = (ruledata.value.customizeInterceptSegment || []).map((item:any)=>{
    const codeObj = mobileCodeList.value.find((c:any)=>c.id === item.internationalMobileID)
    return {
      internationalMobileID: item.internationalMobileID,
      internationalMobileCode: codeObj ? codeObj.code : item.internationalMobileCode,
      numberPrefix: item.numberPrefix,
      remark: item.remark,
    }
  })
  postdata = {
    ...ruledata.value,
    interceptPointList:interarr,
    numSegmentList: ruledata.value.numberSegment,
    customizeInterceptSegment: customList,
  }
  const res: any = await saveinterceptconfig({...postdata})
  if (res.bizCode === 1) {
    ElMessage.success('保存成功')
    showRuleModel.value = false
  }else{
    ElMessage.error(res.msg)
  }
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getdata()
}

//点击查询
const submitForm = () => {
  tableData.pageIndex = 1
  getdata()
}

//重置
const resetForm = (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
  getdata()
}

onMounted(async () => {
  getsource()
  getinterconfig()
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

:deep(.el-dialog__body){
  max-height:580px!important;
}

.mg-container-box {
  margin: 20px 0 0 20px;
}

.marb30{
  margin-bottom:30px;
}
.taC{text-align:center;}
.marr10{
  margin-right:24px;
}
.memotip{
  margin-left:130px;
  margin-top:-5px;
  margin-bottom:20px;
}
:deep(.custom-el-date-picker) {
  &.el-date-editor .el-range__icon {
    display: none;
  }
}
.errortip{margin-left:20px;}

// 自定义拦截号段表格：表头加背景色，去除边框
.custom-segment-table{
  :deep(.el-table__inner-wrapper),
  :deep(&.el-table){
    border:none;
  }
  :deep(.el-table__cell){
    border-right:none;
  }
  :deep(.el-table__row .el-table__cell){
    border-top:none;
  }
  :deep(.el-table__header-wrapper th.el-table__cell){
    background-color:#f5f7fa;
  }
  //单元格内容垂直顶部对齐，校验提示不挤压同行其它列
  :deep(.el-table__cell){
    vertical-align:top;
  }
}
// 校验提示统一行高，避免单行/多行错位
.seg-cell{
  .seg-tip{
    color:var(--el-color-danger);
    font-size:12px;
    line-height:18px;
    margin-top:4px;
  }
}

</style>
