<template>
    <div class="page-main">
        <div class="page-content">
            <pageTitle />
            <div class="pageManage">
                <div class="page-search">
                    <el-form :inline="true" :model="formData" class="demo-form-inline" label-width="130px" >
                        <el-form-item label="标注识别单号">
                        <el-input v-model="formData.markNo" placeholder="请输入" clearable class="form-control"></el-input>
                        </el-form-item>

                        <el-form-item label="消费票据单号">
                        <el-input v-model="formData.orderNo" placeholder="请输入" clearable class="form-control"></el-input>
                        </el-form-item>

                        <el-form-item label="AI识别单号">
                        <el-input v-model="formData.aiFormNo" placeholder="请输入" clearable class="form-control"></el-input>
                        </el-form-item>

                        <el-form-item label="人工识别单号">
                        <el-input v-model="formData.manualFormNo" placeholder="请输入" clearable class="form-control"></el-input>
                        </el-form-item>

                        <el-form-item label="标注单生成时间">
                            <el-date-picker
                                v-model="formData.submitTimeRange"
                                type="daterange"
                                range-separator="~"
                                start-placeholder="开始日期"
                                end-placeholder="结束日期"
                                value-format="YYYY-MM-DD"
                                :picker-options="pickerOptions"
                                class="form-control"
                            >
                                <template #prefix>
                                <i class="el-icon">
                                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1024 1024">
                                    <path fill="currentColor" d="M128 384v512h768V192H768v32a32 32 0 1 1-64 0v-32H320v32a32 32 0 0 1-64 0v-32H128v128h768v64H128zm192-256h384V96a32 32 0 1 1 64 0v32h160a32 32 0 0 1 32 32v768a32 32 0 0 1-32 32H96a32 32 0 0 1-32-32V160a32 32 0 0 1 32-32h160V96a32 32 0 0 1 64 0v32zm-32 384h64a32 32 0 0 1 0 64h-64a32 32 0 0 1 0-64zm0 192h64a32 32 0 1 1 0 64h-64a32 32 0 1 1 0-64zm192-192h64a32 32 0 0 1 0 64h-64a32 32 0 0 1 0-64zm0 192h64a32 32 0 1 1 0 64h-64a32 32 0 1 1 0-64zm192-192h64a32 32 0 1 1 0 64h-64a32 32 0 1 1 0-64zm0 192h64a32 32 0 1 1 0 64h-64a32 32 0 1 1 0-64z"></path>
                                    </svg>
                                </i>
                                </template>
                            </el-date-picker>
                        </el-form-item>

                        <el-form-item label="审核状态">
                            <el-select v-model="formData.reviewStatus" placeholder="请选择" class="form-control">
                            <el-option label="全部" value=""></el-option>
                            <el-option label="待审核" value="1"></el-option>
                            <el-option label="已审核" value="2"></el-option>
                            </el-select>
                        </el-form-item>
                        
                        <el-form-item label="来源类型" >
                            <el-select v-model="formData.sourceType" placeholder="请选择" class="form-control">
                            <el-option label="全部" value=""></el-option>
                            <el-option label="平台审核" value="1"></el-option>
                            <el-option label="商场审核" value="2"></el-option>
                            <el-option label="AI识别" value="3"></el-option>
                            </el-select>
                        </el-form-item>

                        <el-form-item label="用户ID">
                        <el-input v-model="formData.userId" placeholder="请输入" clearable class="form-control"></el-input>
                        </el-form-item>

                        <el-form-item label="ai识别状态">
                            <el-select v-model="formData.aiIdentificationStatus" placeholder="请选择" class="form-control">
                            <el-option label="全部" value=""></el-option>
                            <el-option label="识别通过" value="1"></el-option>
                            <el-option label="识别驳回" value="3"></el-option>
                            </el-select>
                        </el-form-item>

                        <el-form-item label="人工识别状态">
                            <el-select v-model="formData.manualIdentificationStatus" placeholder="请选择" class="form-control">
                            <el-option label="全部" value=""></el-option>
                            <el-option label="待识别" value="0"></el-option>
                            <el-option label="识别中" value="2"></el-option>
                            <el-option label="识别完成" value="1"></el-option>
                            </el-select>
                        </el-form-item>

                        <el-form-item label="审核差异" >
                            <el-select 
                                v-model="formData.selectedResults"
                                placeholder="请选择审核差异"
                                class="form-control"
                                multiple
                                clearable
                                collapse-tags
                                collapse-tags-tooltip
                            >
                                <el-option key="amount" label="金额不一致" value="amount"></el-option>
                                <el-option key="shop" label="商户不一致" value="shop"></el-option>
                                <el-option key="date" label="日期不一致" value="date"></el-option>
                                <el-option key="time" label="时间不一致" value="time"></el-option>
                                <el-option key="serialNo" label="流水号不一致" value="serialNo"></el-option>
                            </el-select>
                        </el-form-item>


                    </el-form>

                    
                </div>
                <div style="padding-left: 156px">
                    <el-button type="primary" plain :icon="Search" round @click="getList">查询</el-button>
                    <el-button round @click="reset">重置</el-button>
                </div>
                <div class="page-table">
                <el-table :data="tableData" style="width: 100%" :row-style="rowStyle">
                    <el-table-column prop="markNo" label="标注识别单号" min-width="200" />
                    <el-table-column prop="aiFormNo" label="ai识别单号" min-width="200" />
                    <el-table-column prop="manualFormNo" label="人工识别单号" min-width="220" />
                    <el-table-column prop="userId" label="用户ID" min-width="120" />
                    <el-table-column prop="aiIdentificationStatus" label="ai识别状态" min-width="120" >
                        <template #default="{ row }">
                            {{ {  1: '识别通过', 3: '识别驳回'}[row.aiIdentificationStatus] }}
                        </template>
                    </el-table-column>
                    <el-table-column prop="manualIdentificationStatus" label="人工识别状态" min-width="120">
                        <template #default="{ row }">
                            {{ {  1: '识别通过', 3: '识别驳回'}[row.manualIdentificationStatus] }}
                        </template>
                    </el-table-column>
                    <el-table-column prop="reviewStatus" label="审核状态" min-width="100">
                        <template #default="{ row }">
                            {{ { 1: '待审核', 2: '已审核'}[row.reviewStatus] }}
                        </template>
                    </el-table-column>
                    <el-table-column prop="sourceType" label="来源类型" min-width="100">
                        <template #default="{ row }">
                            {{ { 1: '平台审核', 2: '商场审核'}[row.sourceType] }}
                        </template>
                    </el-table-column>
                    <el-table-column label="金额" min-width="90">
                        <template #default="{ row }">
                            <el-popover
                                placement="top"
                                trigger="hover"
                                :disabled="!row.amountIdentification"
                                popper-class="custom-popover"
                                :width="autoResizerProps"
                            >
                                <template #reference>
                                    <el-tag :type="row.amountIdentification ? 'danger' : 'success'" size="small">
                                        {{ row.amountIdentification ? '不一致' : '一致' }}
                                    </el-tag>
                                </template>
                                    <div class="popover-content" v-if="row.amountIdentification">
                                        <div class="serialno-comparison">
                                            <div class="serialno-item">
                                                <div class="normalno-label">ai识别金额:</div>
                                                <div class="serialno-value">{{row.aiReceiptInfo.amount}}</div>
                                            </div>
                                            <div class="serialno-item">
                                                <div class="normalno-label">人工识别金额:</div>
                                                <div class="serialno-value">{{row.manualReceiptInfo.amount}}</div>
                                            </div>
                                        </div>
                                    </div>
                            </el-popover>
                        </template>
                    </el-table-column>
                    
                    <el-table-column label="商户" min-width="90">
                        <template #default="{ row }">
                            <el-popover
                                placement="top"
                                trigger="hover"
                                :disabled="!row.shopIdentification"
                                popper-class="custom-popover"
                                :width="autoResizerProps"
                            >
                                <template #reference>
                                    <el-tag :type="row.shopIdentification ? 'danger' : 'success'" size="small">
                                        {{ row.shopIdentification ? '不一致' : '一致' }}
                                    </el-tag>
                                </template>
                                    <div class="popover-content" v-if="row.shopIdentification">
                                        <div class="serialno-comparison">
                                            <div class="serialno-item">
                                                <div class="normalno-label">ai识别商户:</div>
                                                <div class="serialno-value">{{row.aiReceiptInfo.shopName}}</div>
                                            </div>
                                            <div class="serialno-item">
                                                <div class="normalno-label">人工识别商户:</div>
                                                <div class="serialno-value">{{row.manualReceiptInfo.shopName}}</div>
                                            </div>
                                        </div>
                                    </div>
                            </el-popover>
                        </template>
                    </el-table-column>

                        <el-table-column label="日期" min-width="90">
                        <template #default="{ row }">
                            <el-popover
                                placement="top"
                                trigger="hover"
                                :disabled="!row.dateIdentification"
                                popper-class="custom-popover"
                                :width="autoResizerProps"
                            >
                                <template #reference>
                                    <el-tag :type="row.dateIdentification ? 'danger' : 'success'" size="small">
                                        {{ row.dateIdentification ? '不一致' : '一致' }}
                                    </el-tag>
                                </template>
                                    <div class="popover-content" v-if="row.dateIdentification">
                                        <div class="serialno-comparison">
                                            <div class="serialno-item">
                                                <div class="normalno-label">ai识别日期:</div>
                                                <div class="serialno-value">{{row.aiReceiptInfo.tradeDate}} </div>
                                            </div>
                                            <div class="serialno-item">
                                                <div class="normalno-label">人工识别日期:</div>
                                                <div class="serialno-value">{{row.manualReceiptInfo.tradeDate}} </div>
                                            </div>
                                        </div>
                                    </div>
                            </el-popover>
                        </template>
                    </el-table-column>

                    <el-table-column label="时间" min-width="90">
                        <template #default="{ row }">
                            <el-popover
                                placement="top"
                                trigger="hover"
                                :disabled="!row.timeIdentification"
                                popper-class="custom-popover"
                                :width="autoResizerProps"
                            >
                                <template #reference>
                                    <el-tag :type="row.timeIdentification ? 'danger' : 'success'" size="small">
                                        {{ row.timeIdentification ? '不一致' : '一致' }}
                                    </el-tag>
                                </template>
                                    <div class="popover-content" v-if="row.timeIdentification">
                                        <div class="serialno-comparison">
                                            <div class="serialno-item">
                                                <div class="normalno-label">ai识别时间:</div>
                                                <div class="serialno-value">{{row.aiReceiptInfo.tradeTime}}</div>
                                            </div>
                                            <div class="serialno-item">
                                                <div class="normalno-label">人工识别时间:</div>
                                                <div class="serialno-value">{{row.manualReceiptInfo.tradeTime}}</div>
                                            </div>
                                        </div>
                                    </div>
                            </el-popover>
                        </template>
                    </el-table-column>
                    
                    <el-table-column label="流水号" min-width="100">
                        <template #default="{ row }">
                            <el-popover
                                placement="top"
                                trigger="hover"
                                :disabled="!row.serialNoIdentification"
                                popper-class="custom-popover"
                                :width="autoResizerProps"
                            >
                                <template #reference>
                                    <el-tag :type="row.serialNoIdentification ? 'danger' : 'success'" size="small">
                                        {{ row.serialNoIdentification ? '不一致' : '一致' }}
                                    </el-tag>
                                </template>
                                    <div class="popover-content" v-if="row.serialNoIdentification">
                                        <div class="serialno-comparison">
                                            <div class="serialno-item">
                                                <div class="serialno-label">AI识别流水号:</div>
                                                <div class="serialno-value">{{ row.aiReceiptInfo.serialNo }}</div>
                                            </div>
                                            <div class="serialno-item">
                                                <div class="serialno-label">人工识别流水号:</div>
                                                <div class="serialno-value">{{ row.manualReceiptInfo.serialNo }}</div>
                                            </div>
                                        </div>
                                    </div>
                            </el-popover>
                        </template>
                    </el-table-column>
                    <el-table-column prop="createTime" label="创建时间" min-width="180" />
                            <el-table-column 
                                fixed="right"
                                label="操作"
                                width="120"
                            >
                                <template #default="{ row }">
                                    <el-button 
                                        type="primary" 
                                        size="small" 
                                        @click="showImage(row)"
                                        :disabled="!row.imgUrl"
                                    >
                                        <el-icon><Picture /></el-icon>
                                        查看图片
                                    </el-button>
                                </template>
                    </el-table-column>
                </el-table>
                <el-pagination v-model:current-page="pageing.page" v-model:page-size="pageing.size" :page-sizes="pageing.sizes" :small="true"
                    layout="total, sizes, prev, pager, next, jumper" :total="pageing.total" @size-change="sizeChange" @current-change="currentChange" />
                </div>
            </div>
        </div>
        <el-dialog 
            v-model="imageDialogVisible" 
            title="图片预览"
            width="60%" 
            top="5vh"
            center
            destroy-on-close
            class="image-preview-dialog"
        >
            <div class="image-preview-container">
                <!-- 左侧图片预览区域 -->
                <div class="image-section">
                    <div class="image-controls">
                        <el-button-group>
                            <el-button @click="zoomIn">
                                <el-icon><ZoomIn /></el-icon>
                            </el-button>
                            <el-button @click="zoomOut">
                                <el-icon><ZoomOut /></el-icon>
                            </el-button>
                            <el-button @click="rotateLeft">
                                <el-icon><RefreshLeft /></el-icon>
                            </el-button>
                            <el-button @click="rotateRight">
                                <el-icon><RefreshRight /></el-icon>
                            </el-button>
                            <el-button @click="resetTransform">
                                <el-icon><Refresh /></el-icon>
                                重置
                            </el-button>
                        </el-button-group>
                        <div class="zoom-level">
                            缩放: {{ (zoomLevel * 100).toFixed(0) }}%
                        </div>
                        <div class="rotation-level">
                            旋转: {{ currentRotation }}°
                        </div>
                    </div>
                    
                    <div class="image-wrapper" @mousedown="startDrag" @wheel="handleWheel">
                        <div 
                            class="image-transform-container"
                            :style="{
                                transform: `translate(${offset.x}px, ${offset.y}px) scale(${zoomLevel}) rotate(${currentRotation}deg)`,
                                transformOrigin: 'center center'
                            }"
                        >
                            <el-image 
                                :src="currentImageUrl" 
                                fit="contain"
                                class="preview-image"
                            >
                                <template #error>
                                    <div class="image-error">
                                        <el-icon><Picture /></el-icon>
                                        <span>图片加载失败</span>
                                    </div>
                                </template>
                            </el-image>
                        </div>
                    </div>
                </div>
                
                <div class="info-section">
                    <div class="info-header">
                        <h3>识别信息</h3>
                    </div>
                    
                    <div class="info-content">
                        <!-- 金额信息 -->
                        <div class="info-group">
                            <div class="info-label">金额</div>
                            <div class="info-value">
                                <div v-if="currentRow.amountIdentification">
                                    <div class="info-subgroup">
                                        <div class="info-sub-label">AI:</div>
                                        <div class="info-sub-value">{{ currentRow.aiReceiptInfo.amount || '未识别'}}</div>
                                    </div>
                                    <div class="info-subgroup">
                                        <div class="info-sub-label">人工:</div>
                                        <div class="info-sub-value">{{ currentRow.manualReceiptInfo.amount || '未识别'}}</div>
                                    </div>
                                </div>
                                <div v-else>
                                    <div class="info-subgroup">
                                        <div class="info-sub-value">{{ currentRow.aiReceiptInfo.amount || currentRow.manualReceiptInfo.amount || '未识别' }}</div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        
                        <!-- 商户信息 -->
                        <div class="info-group">
                            <div class="info-label">商户</div>
                            <div class="info-value">
                                <div v-if="currentRow.shopIdentification">
                                    <div class="info-subgroup">
                                        <div class="info-sub-label">AI:</div>
                                        <div class="info-sub-value">{{ currentRow.aiReceiptInfo.shopName || '未识别'}}</div>
                                    </div>
                                    <div class="info-subgroup">
                                        <div class="info-sub-label">人工:</div>
                                        <div class="info-sub-value">{{ currentRow.manualReceiptInfo.shopName || '未识别'}}</div>
                                    </div>
                                </div>
                                <div v-else>
                                    <div class="info-subgroup">
                                        <div class="info-sub-value">{{ currentRow.aiReceiptInfo.shopName || '未识别'}}</div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        
                        <!-- 日期信息 -->
                        <div class="info-group">
                            <div class="info-label">日期</div>
                            <div class="info-value">
                                <div v-if="currentRow.dateIdentification">
                                    <div class="info-subgroup">
                                        <div class="info-sub-label">AI:</div>
                                        <div class="info-sub-value">{{ currentRow.aiReceiptInfo.tradeDate || '未识别'}}</div>
                                    </div>
                                    <div class="info-subgroup">
                                        <div class="info-sub-label">人工:</div>
                                        <div class="info-sub-value">{{ currentRow.manualReceiptInfo.tradeDate || '未识别'}}</div>
                                    </div>
                                </div>
                                <div v-else>
                                    <div class="info-subgroup">
                                        <div class="info-sub-value">{{ currentRow.aiReceiptInfo.tradeDate || '未识别'}}</div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        
                        <!-- 时间信息 -->
                        <div class="info-group">
                            <div class="info-label">时间</div>
                            <div class="info-value">
                                <div v-if="currentRow.timeIdentification">
                                    <div class="info-subgroup">
                                        <div class="info-sub-label">AI:</div>
                                        <div class="info-sub-value">{{ currentRow.aiReceiptInfo.tradeTime || '未识别'}}</div>
                                    </div>
                                    <div class="info-subgroup">
                                        <div class="info-sub-label">人工:</div>
                                        <div class="info-sub-value">{{ currentRow.manualReceiptInfo.tradeTime || '未识别'}}</div>
                                    </div>
                                </div>
                                <div v-else>
                                    <div class="info-subgroup">
                                        <div class="info-sub-value">{{ currentRow.aiReceiptInfo.tradeTime || '未识别'}}</div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        
                        <!-- 流水号信息 -->
                        <div class="info-group">
                            <div class="info-label">流水号</div>
                            <div class="info-value">
                                <div v-if="currentRow.serialNoIdentification">
                                    <div class="info-subgroup">
                                        <div class="info-sub-label">AI:</div>
                                        <div class="info-sub-value">{{ currentRow.aiReceiptInfo.serialNo || '未识别'}}</div>
                                    </div>
                                    <div class="info-subgroup">
                                        <div class="info-sub-label">人工:</div>
                                        <div class="info-sub-value">{{ currentRow.manualReceiptInfo.serialNo || '未识别'}}</div>
                                    </div>
                                </div>
                                <div v-else>
                                    <div class="info-subgroup">
                                        <div class="info-sub-value">{{ currentRow.aiReceiptInfo.serialNo || '未识别'}}</div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    
                    </div>
                </div>
            </div>
            
            <template #footer>
                <el-button type="primary" @click="imageDialogVisible = false">关闭</el-button>
            </template>
        </el-dialog>
    </div>
</template>

<script setup lang="ts">
import { onMounted, ref, reactive, computed } from 'vue'
import pageTitle from '@/components/pageTitle.vue'
import { getMarkorderInfoList } from '@/api/markorder'
import storGlobal from '@/stores/global'
import { useRoute, useRouter } from 'vue-router'
import { Search, Picture, ZoomIn, ZoomOut, RefreshLeft, RefreshRight, Refresh } from '@element-plus/icons-vue'
import { autoResizerProps } from 'element-plus'
import { auditOperate } from '@/api/projects'


const globalStore = storGlobal()
const checkPermission = (val: any) => {
  return globalStore.checkPermission(val)
}
const route = useRoute()
const router = useRouter()
const initialFormData = {
  mallId: '',
  groupId: '',
  markNo:'',
  orderNo:'',
  aiFormNo:'',
  manualFormNo:'',
  reviewStatus:'',
  sourceType:'',
  userId:'',
  aiIdentificationStatus:'',
  manualIdentificationStatus:'',
  submitTimeStart:'',
  submitTimeEnd:'',
  amountIdentification:false,
  shopIdentification:false,
  dateIdentification:false,
  timeIdentification:false,
  serialNoIdentification:false,
  submitTimeRange: [],
  selectedResults: []
}

// 表单数据
const formData = reactive({ ...initialFormData })

const pageing = reactive({
  page: 1,
  size: 10,
  sizes: [10, 20, 30],
  total: 0,
  lastId: 0,
  prePageIndex: 1,
})
const sizeChange = (item: any) => {
  getList()
}
const currentChange = (item: any) => {
  getList()
}


const pickerOptions = reactive({
  disabledDate(time:any) {
    // 禁用今天之后的日期
    return time.getTime() > Date.now();
  },
  shortcuts: [
    {
      text: '最近一周',
      onClick(picker:any) {
        const end = new Date();
        const start = new Date();
        start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
        picker.$emit('pick', [start, end]);
      }
    },
    {
      text: '最近一个月',
      onClick(picker:any) {
        const end = new Date();
        const start = new Date();
        start.setTime(start.getTime() - 3600 * 1000 * 24 * 30);
        picker.$emit('pick', [start, end]);
      }
    },
    {
      text: '最近三个月',
      onClick(picker:any) {
        const end = new Date();
        const start = new Date();
        start.setTime(start.getTime() - 3600 * 1000 * 24 * 90);
        picker.$emit('pick', [start, end]);
      }
    }
  ]
});

// table 动态高度
let maxHeight = ref()
const getMaxHeight = () => {
  let height = document.documentElement.clientHeight
  maxHeight.value = height - 315
}

onMounted(() => {
  getMaxHeight()
  getList()
})

const searchRef = ref(null)
const tableData = ref([])
const reset = () => {
      // 重置表单数据
    Object.assign(formData, initialFormData);
    
    // 重置表单验证状态
    if (searchRef.value) {
        searchRef.value.resetFields();
    }
    
    // 重置后不自动搜索，只清空表单
    console.log("表单已重置，搜索条件已清空");
}
const getList = async () => {
  if (formData.submitTimeRange && formData.submitTimeRange.length === 2) {
    formData.submitTimeStart = formData.submitTimeRange[0]+" 00:00:00";
    formData.submitTimeEnd = formData.submitTimeRange[1]+" 24:00:00";
  } else {
    formData.submitTimeStart = '';
    formData.submitTimeEnd = '';
  }
  if (Array.isArray(formData.selectedResults)) {
    formData.amountIdentification = formData.selectedResults.findIndex(x=>x=="amount") > -1;
    formData.shopIdentification = formData.selectedResults.findIndex(x=>x=="shop") > -1;
    formData.dateIdentification = formData.selectedResults.findIndex(x=>x=="date") > -1;
    formData.timeIdentification = formData.selectedResults.findIndex(x=>x=="time") > -1;
    formData.serialNoIdentification = formData.selectedResults.findIndex(x=>x=="serialNo") > -1;
    }
  Object.assign(formData, {
    pageIndex: pageing.page,
    pageSize: pageing.size,
  })
  const res: any = await getMarkorderInfoList(formData)
  tableData.value = res.data.data || []
  pageing.total = res.data.totalCount


}
const rowStyle = () => {
    return {
        height: '60px', // 设置行高为60px
        lineHeight: '40px', // 设置行内文本行高
    };
};


// 图片预览相关状态
const imageDialogVisible = ref(false); // 控制对话框显示
const currentImageUrl = ref(''); // 当前显示的图片URL
const zoomLevel = ref(1); // 缩放级别
const isDragging = ref(false); // 是否正在拖动
const dragStart = ref({ x: 0, y: 0 }); // 拖动起始位置
const offset = ref({ x: 0, y: 0 }); // 图片偏移量
const currentRotation = ref(0);
const initRotation = ref(0);
const currentRow:any = ref(null);
// 显示图片方法
const showImage = (row:any) => {
    if (row.imgUrl) {
        currentImageUrl.value = row.imgUrl;
        currentRow.value = row;
        
        // 计算初始旋转角度
        const manualAngle = row.manualRotateAngle || 0;
        const modelAngle = row.rotateAngle || 0;
        initRotation.value = manualAngle + modelAngle;
        currentRotation.value = manualAngle + modelAngle;
        
        // 重置其他变换状态
        zoomLevel.value = 1;
        offset.value = { x: 0, y: 0 };
        
        imageDialogVisible.value = true;
    } 
};
// 放大图片
const zoomIn = () => {
    zoomLevel.value = Math.min(zoomLevel.value + 0.1, 3);
};

// 缩小图片
const zoomOut = () => {
    zoomLevel.value = Math.max(zoomLevel.value - 0.1, 0.1);
};

// 向左旋转
const rotateLeft = () => {
    currentRotation.value = (currentRotation.value - 90) % 360;
};

// 向右旋转
const rotateRight = () => {
    currentRotation.value = (currentRotation.value + 90) % 360;
};

// 重置变换
const resetTransform = () => {
    zoomLevel.value = 1;
    offset.value = { x: 0, y: 0 };
    currentRotation.value = initRotation.value;
};

// 开始拖动
const startDrag = (e:any) => {
    if (zoomLevel.value <= 1) return;
    
    isDragging.value = true;
    dragStart.value = {
        x: e.clientX - offset.value.x,
        y: e.clientY - offset.value.y
    };
    
    document.addEventListener('mousemove', dragImage);
    document.addEventListener('mouseup', stopDrag);
};

// 拖动图片
const dragImage = (e:any) => {
    if (!isDragging.value) return;
    
    offset.value = {
        x: e.clientX - dragStart.value.x,
        y: e.clientY - dragStart.value.y
    };
};

// 停止拖动
const stopDrag = () => {
    isDragging.value = false;
    document.removeEventListener('mousemove', dragImage);
    document.removeEventListener('mouseup', stopDrag);
};

// 鼠标滚轮缩放
const handleWheel = (e:any) => {
    e.preventDefault();
    if (e.deltaY < 0) {
        zoomIn();
    } else {
        zoomOut();
    }
};
</script>

<style lang="scss" scoped>
.pageManage {
  padding-top: 60px;
}
.demo-form-inline {
  .el-form-item {
    margin-right: 10px;
    --font-size: 14px;
    --el-form-label-font-size: var(--font-size);
    height: 30px;
    width: calc(33.33% - 10px);
    display: inline-flex;
    vertical-align: middle;
    margin-bottom: 18px;
  }
  .form-control {
    width: 270px;
    height: 30px;
}
}
.page-table{
  width: 100%;
  overflow-x: auto; /* 允许水平滚动 */
}
.image-preview-dialog {
  .el-dialog__body {
    padding: 15px;
  }
}

.image-preview-container {
  display: flex;
  height: 70vh;
  overflow: hidden;
  .image-section {
    flex: 3;
    display: flex;
    flex-direction: column;
    .image-controls {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 15px;
    padding: 10px;
    background-color: #f5f7fa;
    border-radius: 4px;

    .el-button-group {
        display: flex;
        gap: 5px;
    }

    .zoom-level {
        font-weight: bold;
        color: #409eff;
    }
    }
  }
.info-section {
    flex: 1;
    min-width: 320px;
    display: flex;
    flex-direction: column;
    border-left: 1px solid #ebeef5;
    padding-left: 20px;
    
    .info-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 15px;
      padding-bottom: 10px;
      border-bottom: 1px solid #ebeef5;
      
      h3 {
        font-size: 18px;
        font-weight: 600;
        color: #303133;
        margin: 0;
      }
    }
    
    .info-content {
      flex: 1;
      overflow-y: auto;
      padding-right: 10px;
    }
    
  .info-group {
    margin-bottom: 15px;
    border-bottom: 1px solid #ebeef5;
    padding-bottom: 15px;

    &:last-child {
    border-bottom: none;
    }
  }

    .info-label {
    font-weight: bold;
    color: #606266;
    margin-bottom: 8px;
    font-size: 14px;
    }

    .info-value {
    padding-left: 10px;
    }

    .info-subgroup {
    display: flex;
    margin-bottom: 8px;
    
    &:last-child {
        margin-bottom: 0;
    }
    }

    .info-sub-label {
    text-align: right;
    padding-right: 10px;
    width: 40px;
    color: #909399;
    font-size: 13px;
    }

    .info-sub-value {
    flex: 1;
    color: #303133;
    font-weight: 500;
    }

    .status-indicators {
    margin-top: 20px;
    padding-top: 15px;
    border-top: 1px solid #ebeef5;
    }

    .status-item {
    display: flex;
    align-items: center;
    margin-bottom: 10px;
    
    &:last-child {
        margin-bottom: 0;
    }
    }

    .status-label {
    width: 100px;
    font-size: 13px;
    color: #606266;
    }
    .info-label {
      font-size: 14px;
      color: #909399;
      font-weight: 500;
      margin-bottom: 5px;
    }
    
    .info-value {
      font-size: 14px;
      color: #303133;
      padding: 8px 12px;
      background: #f8f9fc;
      border-radius: 4px;
      border: 1px solid #ebeef5;
    }
    
    .tags-container {
      display: flex;
      flex-wrap: wrap;
      gap: 5px;
      margin-top: 5px;
    }
    
    .info-description {
      font-size: 14px;
      color: #606266;
      padding: 8px 12px;
      background: #f8f9fc;
      border-radius: 4px;
      border: 1px solid #ebeef5;
      line-height: 1.5;
    }
  }

  .image-wrapper {
    flex: 1;
    overflow: auto;
    border: 1px solid #ebeef5;
    border-radius: 4px;
    background-color: #f8f9fc;
    display: flex;
    justify-content: center;
    align-items: center;
    cursor: grab;
    
    &:active {
      cursor: grabbing;
    }
    
    .image-transform-container {
      transition: transform 0.2s ease;
      transform-origin: center center;
    }
    
    .preview-image {
      max-width: 100%;
      max-height: 100%;
      display: block;
    }
    
    .image-error {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      width: 100%;
      height: 300px;
      background-color: #f5f7fa;
      border-radius: 4px;
      color: #909399;
      
      .el-icon {
        font-size: 48px;
        margin-bottom: 15px;
      }
      
      span {
        font-size: 16px;
      }
    }
  }
}

/* 固定列样式优化 */
:deep(.el-table) {
  /* 固定列样式 */
  .el-table__fixed-right {
    box-shadow: -2px 0 8px rgba(0, 0, 0, 0.08);
    z-index: 10;
    
    /* 固定列标题样式 */
    .el-table__fixed-header-wrapper {
      background-color: #f5f7fa;
      font-weight: bold;
    }
    
    /* 固定列单元格样式 */
    .el-table__fixed-body-wrapper {
      background-color: #fff;
      
      .el-table__row {
        background-color: #fff;
        
        &:hover {
          background-color: #f5f7fa;
        }
      }
    }
    
    /* 固定列右侧阴影 */
    &::before {
      content: "";
      position: absolute;
      left: -2px;
      top: 0;
      bottom: 0;
      width: 2px;
      background: linear-gradient(to right, rgba(0, 0, 0, 0.1), transparent);
      pointer-events: none;
    }
  }
}

/* 响应式调整 */
@media (max-width: 768px) {
  /* 小屏幕上调整固定列宽度 */
  :deep(.el-table__fixed-right) {
    width: 100px !important;
    
    .el-button {
      padding: 6px 8px;
      font-size: 12px;
    }
  }
  
  /* 对话框在小屏幕上全屏显示 */
  .el-dialog {
    width: 95% !important;
    margin-top: 2vh !important;
    
    .image-preview-container {
      height: 60vh;
    }
  }
  
  .image-controls {
    flex-direction: column;
    gap: 10px;
    
    .el-button-group {
      width: 100%;
      justify-content: center;
    }
    
    .zoom-level {
      text-align: center;
    }
  }
}
/* 标签悬停效果 */
.el-tag {
  transition: all 0.3s ease;
  font-size: 14px;
  padding: 8px 12px;
  
  &:hover {
    transform: scale(1.05);
    box-shadow: 0 2px 8px rgba(0, 0, 0, 0.15);
  }
}

/* 不一致标签悬停效果 */
.el-tag--danger:hover {
  background-color: #fde2e2;
  border-color: #f56c6c;
}
/* 一致标签悬停效果 */
.el-tag--success:hover {
  background-color: #e1f3d8;
  border-color: #67c23a;
}

/* 全局样式 - 自定义弹出框 */
.custom-popover {
  background-color: white !important;
  border: 1px solid #ebeef5;
  border-radius: 6px;
  box-shadow: 0 6px 16px rgba(0, 0, 0, 0.15);
  padding: 0;
  max-width: 400px;
  font-size: 14px;
  line-height: 1.6;
  color: #606266;
  
  
  /* 内容容器 */
  .popover-content {
    padding: 2px 2px;

  }
  
  /* 详情样式 */

  .serialno-comparison {
    display: flex;
    flex-direction: column;
    gap: 12px;
  }
  
  /* 流水号项样式 */
  .serialno-item {
    display: flex;
    align-items: flex-start;
  }
  
  /* 标签样式 */
  .normalno-label {
    width: 100px;
    text-align: right;
    padding-right: 10px;
    font-weight: bold;
    color: #606266;
    flex-shrink: 0;
  }
    /* 标签样式 */
  .serialno-label {
    width: 115px;
    text-align: right;
    padding-right: 10px;
    font-weight: bold;
    color: #606266;
    flex-shrink: 0;
  }
  
  /* 值样式 */
  .serialno-value {
    flex: 1;
    width:"autoResizerProps";
    font-family: monospace;
    font-size: 14px;
    font-weight: bold;
    color: #303133;
    word-break: break-all;
  }
  
}
</style>
