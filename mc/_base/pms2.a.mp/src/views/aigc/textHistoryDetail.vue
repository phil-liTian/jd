<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">        
        <el-form ref="settingFormRef" :model="settingForm" :rules="settingFormRules"  label-width="170px" size="large">
           
          <el-form-item label=" 用户提问内容：" class="el-form-item-table" style="width: 100%">
            <div>
              <el-table :data="settingForm.userInput" style="width: 99%" :show-header=false >
                <el-table-column prop="content" label="用户问题" width="1500">
                </el-table-column>
              </el-table>
            </div>
          </el-form-item>
 
          <el-form-item label=" 接口调用内容：" prop="param"   v-if="checkPermission('scenarioDebugInfo')">
            <json-viewer :value="settingForm.param" :expand-depth="5" style="width: 99%" copyable boxed></json-viewer>
          </el-form-item>

          <el-form-item label=" chatgpt返回内容" prop="param">
            <json-viewer :value="settingForm.choiceList" :expand-depth="5" style="width: 99%" copyable boxed></json-viewer>
          </el-form-item>
 
          <!-- <el-form-item label="chatgpt返回内容：" class="el-form-item-table" style="width: 100%">
            <div>
              <el-table :data="settingForm.choiceList" style="width: 100%" :show-header=false >
                <el-table-column prop="text" label="回答" width="1500" >
                </el-table-column>
            </el-table>
            </div>
          </el-form-item>

          <el-form-item label="chatgpt函数返回：" class="el-form-item-table" style="width: 100%">
            <div>
              <el-table :data="settingForm.choiceList" style="width: 100%" :show-header=false >
                <el-table-column prop="functionCall" label="名称" width="1500" >
                  <template v-slot="scope">
                    {{ JSON.stringify(scope.row.functionCall) }}
                  </template>
                </el-table-column>
            </el-table>
            </div>
          </el-form-item> -->

          <!-- <el-form-item label="更正内容：" class="el-form-item-table" style="width: 100%">
            <div >
              <el-table :data="settingForm.choiceList" style="width: 100%" :show-header=false>
                <el-table-column prop="updateText" label="更正内容" width="1500" >
                </el-table-column>
              </el-table>
            </div>
          </el-form-item> -->
        </el-form>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { ElMessage, ElLoading } from 'element-plus'
import { Upload } from '@element-plus/icons-vue'
import type { ElForm } from 'element-plus'
import { getMallList } from '@/api/service/index'
import { getHistoryDetail } from '@/api/aigc/index'
import { useRoute, useRouter } from 'vue-router'
import JsonViewer from 'vue-json-viewer'
 

const router = useRoute()
const use_Router = useRouter()
type FormInstance = InstanceType<typeof ElForm>
type FormRules = InstanceType<typeof ElForm>
const settingFormRef = ref<FormInstance>()
 
let mallList = reactive([])

let settingForm = reactive({
  id: '',
  userInput: [],
  choiceList: [],
  param: '',
  payload:'',

})
const settingFormRules = reactive<FormRules>({
  
}) 

// 获取项目数据
const getMallData = async () => {
  const res: any = await getMallList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.map((item: any) => {
      mallList.push({
        value: item.id,
        label: `[${item.id}]${item.name}`,
      })
    })
  }
}

 
const getTextHistoryInfo = async () => {
  const res: any = await getHistoryDetail({ id: settingForm.id })
  if (res.d.bizCode === 1) {
    settingForm.userInput = res.d.data.userInput || []
    if(res.d.data.success){
      settingForm.choiceList = res.d.data.choiceList || []
      //兼容v1和v2版本显示
      if(res.d.data.choiceV2List){
        settingForm.choiceList = res.d.data.choiceV2List;
      }
    }
    else{
      try{
        settingForm.choiceList = JSON.parse(res.d.data.errMsg);
      } catch(error){
        settingForm.choiceList = res.d.data.errMsg;
      }
    }
    if(res.d.data.payload){
      settingForm.param = JSON.parse(res.d.data.payload)
    }
    else{
      settingForm.param = JSON.parse(JSON.stringify(res.d.data.param))
    }
  } else {
    ElMessage.error(res.d.msg)
  }
}

onMounted(() => {
 
  // 初始进入后加载数据
  settingForm.id = router.query.id || '' 
  getMallData()
  if (settingForm.id) {
    getTextHistoryInfo()
  }
})
</script>
<style lang="scss" scoped>
.grey {
  color: #999;
  font-size: 14px;
}
.uploadtips {
  font-size: 13px;
  color: #909399;
}
</style>
