<template>
  <customLayout :customTitle="`定制页面配置:${templateDetail.name}`">
    <div>
      <el-row>
        <el-col :span="8" class="content templateImgdiv">
          <el-image v-if="showImg" class="templateImg"
            :src="showImg.startsWith('http') ? showImg : getOriginalImageUrl(showImg)"></el-image>
          <div v-else>
            <iframe src="https://mem-mp-t.shenyejituan.com/" frameborder="0"></iframe>
          </div>
        </el-col>
        <el-col :span="16" class="content">
          <div class="moduleContent">
            <vuedraggable v-model="templateDetail.modules" v-if="templateDetail.modules && templateDetail.modules.length > 0" item-key="id">
              <template #item="{ element: module, index }">
                <div @mouseleave="moduleout($event)" @mouseenter="moduleover(module)" class="module">
                <div class="module-head">
                  <el-row>
                    <el-col :span="20" class="module-head-col">
                      <el-tooltip effect="dark" :content="`${module.show ? '展示' : '隐藏'}模块`" placement="top-start">
                        <el-switch v-model="module.show"> </el-switch>
                      </el-tooltip>
                      <el-tooltip effect="dark" :content="`模块id:${module.moduleId}`" placement="top-start">
                        <div>
                          <span v-if="!module.nameEdit" @click="module.nameEdit = true" class="module-name">{{
    module.name }}</span>
                          <el-input class="input" v-if="module.nameEdit" placeholder="请输入模块名" :style="{ width: '50%' }"
                            v-model="module.name">
                            <template #append>
                              <el-button @click="nameEditClick(module)">
                                <el-icon><CircleCheck /></el-icon>
                              </el-button>
                            </template>
                          </el-input>
                        </div>
                      </el-tooltip>
                    </el-col>

                    <el-col :span="4" style="display: flex;justify-content: flex-end;">
                      <el-tooltip v-if="module.showAddEle" class="item" effect="dark"
                        content="每个模块可包含多个元素,建议同一模块元素的结构相同" placement="top">
                        <el-button type="primary" @click="addelement(module)">添加元素</el-button>
                      </el-tooltip>
                      <div style="display: flex;margin-left: 10px;white-space: nowrap;">
                        <el-link class="more_setting" v-if="checkPermission('CustomPageUpdate')"
                          @click="more_setting(module)"><el-icon>
                            <Setting />
                          </el-icon>更多设置
                        </el-link>
                      </div>
                    </el-col>
                    <!-- <el-col :span="2">
                      
                    </el-col> -->
                  </el-row>
                </div>
                <div class="table">
                  <div class="table-header">
                    <div class="table-row">
                      <div class="table-col table-title" style="width: 50px;">
                      </div>
                      <div class="table-col table-title" style="width: 180px;">
                        元素名称
                      </div>
                      <div class="table-col table-title" style="width: 480px;">
                        {{ module.showLink ? "跳转链接" : "" }}
                      </div>
                      <div class="table-col table-title" style="width: 210px;">
                        操作
                      </div>
                    </div>
                  </div>
                  <vuedraggable v-model="module.elementList" item-key="id">
                    <template #item="{ element: row, index: $index }">
                      <div class="table-item">
                      <div class="table-row">
                        <div class="table-col" style="width: 50px;" @click="setRowExtend(row, !row.extend)">
                          <el-icon :class="{ 'down': row.extend }" class="arrow-icon">
                            <ArrowRight />
                          </el-icon>
                        </div>
                        <div class="table-col" style="width: 180px;">
                          <el-input v-model="module.elementList[$index].name" :id="`${module.moduleId}_${computeWeight(
    row,
    module.elementList.length - $index
  )}`
    " autocomplete="off" placeholder="请输入元素名称">
                          </el-input>
                        </div>
                        <div class="table-col" style="width: 480px;">
                          <el-tooltip v-if="module.showLink" class="item" effect="dark"
                            :disabled="row.linkConfig && row.linkConfig.Url == null || row.linkConfig && row.linkConfig.Url == ''"
                            :content="row.linkConfig && row.linkConfig.ResDesc" placement="top">
                            <el-link @click="editLink(index, $index)" type="primary">{{ row.linkConfig &&
    row.linkConfig.Url ? row.linkConfig.Url : "选择链接" }}
                            </el-link>
                          </el-tooltip>
                        </div>
                        <div class="tabel-col" style="width: 210px;">
                          <el-link v-if="module.showDelEle" @click="delElement(index, $index)" type="primary">
                            删除元素
                          </el-link>
                        </div>
                      </div>
                      <div class="table-extend" v-if="row.extend">
                        <el-link v-if="checkPermission('CustomPageUpdate')" class="addMateLink"
                          @click="addMeta(index, $index)">
                          <el-icon><DocumentAdd /></el-icon>添加属性
                        </el-link>
                        <el-table class="module-meta" :data="row.metaDatas" style="width: 100%"
                          :row-class-name="tableRowClassName">
                          <el-table-column prop="name" label="属性名" width="180">
                          </el-table-column>
                          <el-table-column prop="type" label="属性类型" width="180">
                            <template #default="{ row }">
                              {{ gettypeName(row.type) }}
                            </template>
                          </el-table-column>
                          <el-table-column prop="value" label="属性值" width="280">
                            <template #default="{ row }">
                              <el-tooltip :content="row.explain" placement="top">
                                <el-image v-if="row.type === 4" :src="formatImgUrl(row.value, 100, 100)" fit="fill">
                                </el-image>
                                <el-color-picker v-else-if="row.type === 5" v-model="row.value"
                                  show-alpha></el-color-picker>
                                <div v-else-if="row.type === 7" v-html="row.value"></div>
                                <span v-else>
                                  {{ row.value }}
                                </span>
                              </el-tooltip>
                            </template>
                          </el-table-column>
                          <el-table-column label="操作">
                            <template #default="slotProps">
                              <el-link @click="editMeta(slotProps.row, index, $index, slotProps.$index)"
                                type="primary">编辑
                              </el-link>
                              <el-divider v-if="checkPermission('CustomPageUpdate')" direction="vertical"></el-divider>
                              <el-link v-if="checkPermission('CustomPageUpdate')"
                                @click="delMeta(index, $index, slotProps.$index)" type="primary">删除
                              </el-link>
                              <el-divider v-if="CustomPageUpdate" direction="vertical"></el-divider>
                              <el-tooltip v-if="CustomPageUpdate" content="是否权限控制" placement="top">
                                <el-switch
                                  @change="PermissionChange(module.elementList, slotProps.row, slotProps.$index)"
                                  v-model="slotProps.row.hasPermission">
                                </el-switch>
                              </el-tooltip>
                            </template>
                          </el-table-column>
                        </el-table>
                      </div>
                    </div>
                    </template>
                  </vuedraggable>
                </div>
              </div>
              </template>
            </vuedraggable>
            <div v-else class="empty-modules">
              <el-empty description="暂无模块数据，请检查模板配置" />
            </div>
          </div>
        </el-col>
      </el-row>
      <el-row type="flex" justify="end">
        <el-col :span="6">
          <el-button type="" @click="Cancel">取消</el-button>
          <el-button type="primary" @click="Save({isSaveDraft:true})">保存草稿</el-button>
          <el-button type="primary" v-show="templateDetail.status == 1 || templateDetail.status == 3 || templateDetail.status == 4" @click="submitRelease">保存并发布</el-button>
        </el-col>
      </el-row>

    </div>
    <el-dialog title="选择链接" v-model="showlinkConfig">
      <system ref="editSys" :sysRes="linkConfig" :isEdit="false" :mallID="mallId" :isSelect="false"></system>
      <template #footer>
        <div class="dialog-footer">
          <el-button @click="showlinkConfig = false">取 消</el-button>
          <el-button type="primary" @click="linkConfigOk">确 定</el-button>
        </div>
      </template>
    </el-dialog>

    <el-dialog @close="MateDataclose" @open="MateDataOpen" title="编辑属性" width="600px" v-model="showMateData">
      <el-form :model="mateData" ref="mateDataForm" label-width="100px" class="mateData">
        <el-form-item label="属性英文名">
          <el-tooltip class="item" effect="dark" content="属性英文名为该属性的唯一标识，同一元素请勿使用相同的英文名" placement="top">
            <el-input v-if="checkPermission('CustomPageUpdate')" v-model="mateData.en_name" filterable clearable
              autocomplete="off" placeholder="请输入属性英文名称">
            </el-input>
            <span v-else>{{ mateData.en_name }}</span>
          </el-tooltip>
        </el-form-item>
        <el-form-item label="属性名">
          <el-input v-model="mateData.name" filterable clearable autocomplete="off" placeholder="请输入属性名称">
          </el-input>
        </el-form-item>
        <el-form-item label="类型">
          <el-select :style="{ width: '100%' }" @change="mateDataTypeChange" v-model="mateData.type" filterable
            placeholder="请选择">
            <el-option v-for="item in mateDataType" :key="item.txt" :label="item.txt" :value="item.val">
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="值">
          <el-input v-if="mateData.type === 1" v-model="mateData.value" filterable clearable autocomplete="off"
            placeholder="请输入属性值">
          </el-input>
          <el-input v-if="mateData.type === 2" type="textarea" :rows="3" v-model="mateData.value" filterable clearable
            autocomplete="off" placeholder="请输入属性值">
          </el-input>
          <el-date-picker v-if="mateData.type === 3" :style="{ width: '100%' }" value-format="yyyy-MM-dd HH:mm:ss"
            format="yyyy-MM-dd HH:mm:ss" v-model="mateData.value" type="datetime" placeholder="选择日期时间" align="right"
            :picker-options="pickerOptions">
          </el-date-picker>
          <div v-if="mateData.type === 4">
            <div class="upload-container">
                <div class="template-upload-wrapper">
                    <el-upload
                        class="template-uploader"
                        action="#"
                        :show-file-list="false"
                        :http-request="customUpload"
                        :before-upload="beforeUpload"
                        accept=".jpg,.jpeg,.png">
                        <div v-if="mateData.value" class="image-container">
                            <img :src="getOriginalImageUrl(mateData.value)[0]" class="template-image" />
                        </div>
                        <el-icon v-else class="template-uploader-icon"><Plus /></el-icon>
                    </el-upload>
                    <el-icon
                        v-if="mateData.value"
                        class="delete-icon"
                        @click="removeImage">
                        <Close />
                    </el-icon>
                </div>
                <div class="upload-tip">请上传图片；图片格式支持：PNG、JPG、JPEG；最大支持4M</div>
            </div>
          </div>
          <el-color-picker :style="{ width: '100%' }" v-if="mateData.type === 5" v-model="mateData.value"
            show-alpha></el-color-picker>
          <el-date-picker :style="{ width: '100%' }" v-if="mateData.type === 6" value-format="yyyy-MM-dd HH:mm:ss"
            v-model="mateData.value" type="datetimerange" range-separator="至" start-placeholder="开始日期"
            end-placeholder="结束日期">
          </el-date-picker>
          <quill-editor id="ydg01" ref="text" v-if="mateData.type === 7" v-model="mateData.value"
            class="myQuillEditor wd-450" :height="220"></quill-editor>
          <div v-if="mateData.type === 8">
            <VideoUpload
              :setting="uploadSetting"
              @change="handleVideoChange"
            />
          </div>
        </el-form-item>
        <el-form-item label="属性说明">
          <el-input v-if="checkPermission('CustomPageUpdate')" type="textarea" :rows="3" v-model="mateData.explain"
            filterable clearable autocomplete="off" placeholder="请输入属性说明">
          </el-input>
          <span v-else>{{ mateData.explain }}</span>
        </el-form-item>
         <!-- <el-form-item label="开启电商模块">
            <el-switch  v-model="mateData.isCommerce"></el-switch>
          </el-form-item> -->
      </el-form>
      <template #footer>
        <div class="dialog-footer">
          <el-button @click="showMateData = false">取 消</el-button>
          <el-button type="primary" @click="MateDataOk">确 定</el-button>
        </div>
      </template>
    </el-dialog>

    <el-dialog title="更多设置" v-model="more_setting_show" width="30%">
      <el-form :model="currmore_setting">
        <el-form-item label="模块ID">
          <el-input class="input" placeholder="模块ID" :style="{ width: '50%' }"
            v-model="currmore_setting.moduleId"></el-input>
        </el-form-item>
        <el-form-item label="是否展示链接">
          <el-switch v-model="currmore_setting.showLink"></el-switch>
        </el-form-item>
        <el-form-item label="是否展示添加元素按钮">
          <el-switch v-model="currmore_setting.showAddEle"></el-switch>
        </el-form-item>
        <el-form-item label="是否展示删除元素按钮">
          <el-switch v-model="currmore_setting.showDelEle"></el-switch>
        </el-form-item>
        <el-form-item label="模块样图">
          <div class="upload-container">
            <div class="template-upload-wrapper">
              <el-upload
                class="template-uploader"
                action="#"
                :show-file-list="false"
                :http-request="(options) => customUpload(options, true)"
                :before-upload="beforeUpload"
                accept=".jpg,.jpeg,.png">
                <div v-if="currmore_setting.moduleImg" class="image-container">
                  <img :src="getOriginalImageUrl(currmore_setting.moduleImg)[0]" class="template-image" />
                </div>
                <el-icon v-else class="template-uploader-icon"><Plus /></el-icon>
              </el-upload>
              <el-icon
                v-if="currmore_setting.moduleImg"
                class="delete-icon"
                @click="removeModuleImage">
                <Close />
              </el-icon>
            </div>
            <div class="upload-tip">请上传模块样图；图片格式支持：PNG、JPG、JPEG；最大支持4M</div>
          </div>
        </el-form-item>
      </el-form>
      <template #footer>
        <div class="dialog-footer">
          <el-button type="primary" @click="more_setting_show = false">确 定</el-button>
        </div>
      </template>
    </el-dialog>
    <!-- 上线时间组件 -->
     <time-dialog ref="refTimeDialog" @event-time="eventTime" />
  </customLayout>
</template>
<script setup lang="ts">
import { ref, reactive, computed, onMounted, watch, nextTick } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Setting, CircleCheck, ArrowRight, DocumentAdd } from '@element-plus/icons-vue'
import customLayout from "@/components/customLayout/index.vue"
import { GetSysfunctionUrlByObj } from '@/api/sysfunction'
import QuillEditor from "@/components/QuillEditor/index.vue"
import Sortable from "sortablejs"

import { formatImgUrl } from "@/utils/img"
import vuedraggable from "vuedraggable"
import { templateDetail as getTemplateDetail, saveTemplateModule } from "@/api/custompage-api"
import VideoUpload from '@/components/VideoUpload/index.vue'
import timeDialog from "../components/time-dialog.vue"
import { UpLoad } from "@/api/upload"

// 组件引用
const editSys = ref()
const mateDataForm = ref()
const text = ref()
const refTimeDialog = ref()

// 路由和状态管理
const route = useRoute()
const router = useRouter()
const store = useStore()

// 响应式数据
const CustomPageUpdate = ref(false)
const pickerOptions = ref({
  shortcuts: [
    {
      text: "今天",
      onClick(picker: any) {
        picker.$emit("pick", new Date())
      }
    },
    {
      text: "昨天",
      onClick(picker: any) {
        const date = new Date()
        date.setTime(date.getTime() - 3600 * 1000 * 24)
        picker.$emit("pick", date)
      }
    },
    {
      text: "一周前",
      onClick(picker: any) {
        const date = new Date()
        date.setTime(date.getTime() - 3600 * 1000 * 24 * 7)
        picker.$emit("pick", date)
      }
    }
  ]
})

const showlinkConfig = ref(false)
const templateDetail = ref<any>({
  templateImg: null,
  name: "",
  modules: []
})

const linkConfig = ref(null)
const linkConfigIndex = ref({
  moduleIndex: 0,
  elementIndex: 0
})

const mateDataIndex = ref<any>(null)
const mateData = ref<any>({
  en_name: null,
  name: null,
  type: null,
  value: null,
  explain: null,
  // isCommerce:false
})
const uploadSetting = ref({
  fileList: [],
  size: 50, // 文件大小限制（MB）
  limit: 1, // 上传数量限制
  folder: 'sp_mall', // 上传文件夹
  tip: '支持 MP4、AVI、MOV 等格式，文件大小不超过50MB',
  disabled: false,
})

const showMateData = ref(false)
const mateDataType = ref([
  {
    txt: "文本框",
    val: 1
  },
  {
    txt: "多行文本",
    val: 2
  },
  {
    txt: "时间",
    val: 3
  },
  {
    txt: "图片",
    val: 4
  },
  {
    txt: "颜色",
    val: 5
  },
  {
    txt: "时间区间",
    val: 6
  },
  {
    txt: "富文本框",
    val: 7
  },
  {
    txt: "视频",
    val: 8
  }
])

const more_setting_show = ref(false)
const currmore_setting = ref<any>({})
const moduleImg = ref("")

// 计算属性
const mallId = computed(() => store.getters.mallId)

const showImg = computed(() => {
  let tempImg = null
  if (templateDetail.value.defaultTemplateImg) {
    tempImg = "https://i1.mallcoo.cn/sp_mall/73r2u7d1-4e8b-403c-abe9-c86131e4ed0b.jpg"
  } else {
    tempImg = moduleImg.value || templateDetail.value.templateImg
  }
  return tempImg
})

// 监听器
watch(() => mateData.value.en_name, (newval, oldval) => {
  if (!/^[a-z,A-Z]+[0-9 , a-z,A-Z]*$/.test(newval)) {
    mateData.value.en_name = newval.match(/[a-z,A-Z]+[0-9 , a-z,A-Z]*/)?.[0] || ''
  }
  if (mateDataIndex.value != null && !isNaN(mateDataIndex.value.metaIndex)) {
    for (let item of templateDetail.value.modules[mateDataIndex.value.moduleIndex].elementList) {
      item.metaDatas[mateDataIndex.value.metaIndex].en_name = mateData.value.en_name
    }
  }
})

watch(() => mateData.value.explain, (newval, oldval) => {
  if (mateDataIndex.value != null && !isNaN(mateDataIndex.value.metaIndex)) {
    for (let item of templateDetail.value.modules[mateDataIndex.value.moduleIndex].elementList) {
      item.metaDatas[mateDataIndex.value.metaIndex].explain = mateData.value.explain
    }
  }
})

// 获取原图URL（用于弹框中的图片显示）
const getOriginalImageUrl = (templateImg: string) => {
    if (!templateImg) return ''
    
    // 直接构建原图URL，不设置任何尺寸参数，使用图片原始尺寸
    const config = { pic: `${import.meta.env.VITE_pic}` }
    
    // 解析原始路径并构建原图URL
    const arr = templateImg.toString().split('/')
    const folders = arr[arr.length - 1].split('.')
    const _folder = folders[folders.length - 1] // 保持原始格式
    folders.pop()
    arr[arr.length - 1] = folders.join('')
    
    let _imgUrl = ''
    for (var i = arr.length - 1; i >= 0; i--) {
        if (i >= arr.length - 4) {
            _imgUrl = arr[i] + _imgUrl
        } else {
            _imgUrl = arr[i] + '/' + _imgUrl
        }
    }
    
    // 构建原图URL（完全不添加尺寸参数）
    const originalUrl = `${config.pic}/${_imgUrl}.${_folder}`
    
    return [originalUrl]
}

// 上传前验证
const beforeUpload = (file: any) => {
    const isValidType = ['image/jpeg', 'image/jpg', 'image/png'].includes(file.type)
    const isLt4M = file.size / 1024 / 1024 < 4

    if (!isValidType) {
        ElMessage.error('上传图片只能是 JPG/PNG 格式!')
        return false
    }
    if (!isLt4M) {
        ElMessage.error('上传图片大小不能超过 4MB!')
        return false
    }
    return true
}

// 删除图片
const removeImage = () => {
    mateData.value.value = null
}

// 删除模块样图
const removeModuleImage = () => {
    currmore_setting.value.moduleImg = ''
}

// 自定义上传方法
const customUpload = async (options: any, isModuleImg = false) => {
    const { file } = options
    
    try {
        const param = new FormData()
        param.append('file', file)
        param.append('folder', 'sp_mall')
        param.append('UpLoadFileType', '1')
        
        const response = await UpLoad(param)
        
        if (response && response.filePath) {
            const fullPath = `sp_mall/${response.filePath}`
            
            if (isModuleImg) {
                currmore_setting.value.moduleImg = fullPath
            } else {
                mateData.value.value = fullPath
            }
        }
    } catch (error) {
        console.error('❌ 上传失败:', error)
    }
}

// 方法
const PermissionChange = (elementList: any[], row: any, index: number) => {
  for (let i = 0; i < elementList.length; i++) {
    if (index == i) {
      continue
    }
    for (let item of elementList[i].metaDatas) {
      console.info(item)
      if (item.en_name === row.en_name) {
        item.hasPermission = row.hasPermission
      }
    }
  }
}

const tableRowClassName = (row: any, index: number) => {
  if (row.row.hasPermission && !CustomPageUpdate.value) {
    return "hidden-row"
  }
  return ""
}

const gettypeName = (typeid: number) => {
  let t = mateDataType.value.filter(x => {
    return x.val == typeid
  })
  if (t.length == 1) {
    return t[0].txt
  }
  return ""
}

const setRowExtend = (row: any, extend: boolean) => {
  row.extend = extend
}

const addelement = (module: any) => {
  let metaDatas: any[] = []
  if (module.elementList.length > 0) {
    metaDatas = JSON.parse(JSON.stringify(module.elementList[0].metaDatas))
    for (let item of metaDatas) {
      item.value = null
    }
  }
  module.elementList.unshift({
    expand: [],
    linkConfig: {
      ID: null,
      MallID: null,
      CmsType: null,
      Url: null,
      OptionType: null,
      OptionTypeName: null,
      OptionLevel1: null,
      OptionLevel1Name: null,
      OptionLevel2: null,
      OptionLevel2Name: null,
      CategoryID: null,
      SubCategoryID: null,
      RefID: null,
      RefName: null,
      JsEvent: null,
      CategoryValue: null,
      Miniprogram: {
        AppID: null,
        Path: null,
        ExtraData: null
      }
    },
    metaDatas: metaDatas,
    name: null,
    weight: null
  })
}

const editLink = (moduleIndex: number, elementIndex: number) => {
  linkConfigIndex.value.moduleIndex = moduleIndex
  linkConfigIndex.value.elementIndex = elementIndex
  linkConfig.value = templateDetail.value.modules[linkConfigIndex.value.moduleIndex].elementList[
    linkConfigIndex.value.elementIndex
  ].linkConfig
  showlinkConfig.value = true
}

const linkConfigOk = () => {
  let config = editSys.value.getData()
  config.MallID = mallId.value
  GetSysfunctionUrlByObj(config).then(res => {
    if (res.success) {
      config.Url = res.data.Url
    } else {
      config.Url = ""
    }
    showlinkConfig.value = false
    templateDetail.value.modules[linkConfigIndex.value.moduleIndex].elementList[
      linkConfigIndex.value.elementIndex
    ].linkConfig = { ...config }
  })
}

const delElement = (moduleIndex: number, elementIndex: number) => {
  templateDetail.value.modules[moduleIndex].elementList.splice(elementIndex, 1)
}

const addMeta = (moduleIndex: number, elementIndex: number) => {
  let en_name =
    templateDetail.value.modules[moduleIndex].moduleId +
    "ele" +
    templateDetail.value.modules[moduleIndex].elementList[elementIndex].metaDatas.length
  mateData.value = {
    en_name: en_name,
    name: null,
    type: null,
    value: null
  }
  mateDataIndex.value = {
    moduleIndex: moduleIndex,
    elementIndex: elementIndex
  }
  showMateData.value = true
}

const editMeta = (row: any, moduleIndex: number, elementIndex: number, metaIndex: number) => {
  mateData.value = row
  mateDataIndex.value = {
    moduleIndex: moduleIndex,
    elementIndex: elementIndex,
    metaIndex: metaIndex
  }
  if (mateData.value.type == 6 && mateData.value.value) {
    mateData.value.value = mateData.value.value.split("~")
  }
  showMateData.value = true
}

const delMeta = (moduleIndex: number, elementIndex: number, metaIndex: number) => {
  for (let item of templateDetail.value.modules[moduleIndex].elementList) {
    item.metaDatas.splice(metaIndex, 1)
  }
}

const MateDataOk = () => {
  if (!mateData.value.value) {
    showMateData.value = false
  }
  if (mateDataIndex.value != null) {
    for (let index in templateDetail.value.modules[mateDataIndex.value.moduleIndex].elementList[
      mateDataIndex.value.elementIndex
    ].metaDatas) {
      if (index != mateDataIndex.value.metaIndex) {
        let item = templateDetail.value.modules[mateDataIndex.value.moduleIndex].elementList[
          mateDataIndex.value.elementIndex
        ].metaDatas[index]
        if (item.en_name == mateData.value.en_name) {
          ElMessage.warning(`已存在${item.en_name}属性,同一元素中属性英文名不可重复`)
          return
        }
      }
    }
    if (isNaN(mateDataIndex.value.metaIndex)) {
      templateDetail.value.modules[mateDataIndex.value.moduleIndex].elementList[
        mateDataIndex.value.elementIndex
      ].metaDatas.push(mateData.value)
    }
    for (let index in templateDetail.value.modules[mateDataIndex.value.moduleIndex].elementList) {
      if (index != mateDataIndex.value.elementIndex && isNaN(mateDataIndex.value.metaIndex)) {
        templateDetail.value.modules[mateDataIndex.value.moduleIndex].elementList[
          index
        ].metaDatas.push({
          en_name: mateData.value.en_name,
          name: mateData.value.name,
          type: mateData.value.type,
          explain: mateData.value.explain
        })
      }
    }
  }
  showMateData.value = false
}

const mateDataTypeChange = () => {
  mateData.value.value = null
}
const Cancel = () => {
  router.go(-1)
}
const Save = ({ onlineDate,isSaveDraft}:any) => {
  if (validate()) {
    const { modules, ...rest } = templateDetail.value
    const templateDetailToSave = {
      ...rest,
      isSaveDraft: isSaveDraft,
      modules: modules.map(({ elementList, ...r }: any, i: number) => ({
        ...r,
        elementList: elementList.map((m: any, j: number) => ({
          ...m,
          // weight: elementList.length - j
          weight: j
        })),
        index: i
      }))
    }
    if (onlineDate) {
      templateDetailToSave.onlineDate = onlineDate
    }
    saveTemplateModule(templateDetailToSave).then(res => {
      if (res.d.bizCode == 1 && res.d.data) {
        ElMessage.success("保存成功")
        setTimeout(() => {
          router.go(-1)
        }, 500)
      } else {
        ElMessage.warning(res.d.msg)
      }
    })
  }
}
const submitRelease = () =>{
  const id = route.query.id
  refTimeDialog.value.open({ id })
}
const eventTime = async ({ time = '', id }) => {
  Save({onlineDate:time,isSaveDraft:false})
}
const validate = () => {
  for (let mo of templateDetail.value.modules) {
    if (!mo.name) {
      ElMessage.error(`ID为${mo.moduleId}的模块名称为空`)
      return false
    }
    let eleIndex = 0
    for (let ele of mo.elementList) {
      eleIndex += 1
      if (!ele.name) {
        ElMessage.error(`${mo.name}模块中第${eleIndex}个元素名称为空`)
        return false
      }
      for (let mate of ele.metaDatas) {
        let tempele = ele.metaDatas.filter((x: any) => mate.en_name == x.en_name)
        if (tempele.length > 1) {
          ElMessage.error(
            `${mo.name}模块中第${eleIndex + 1}个元素包含重复的英文属性名${mate.en_name}`
          )
          return false
        }
      }
    }
  }
  return true
}

const nameEditClick = (m: any) => {
  if (m.name) {
    m.nameEdit = false
  } else {
    ElMessage.error("请输入模块名称")
  }
}

const MateDataOpen = () => {
  // 弹框打开时的初始化操作
}

const MateDataclose = () => {
  if (mateData.value.type == 6) {
    mateData.value.value = mateData.value.value[0] + "~" + mateData.value.value[1]
  }
}

const computeWeight = (row: any, weight: number) => {
  row.weight = weight
  return row.weight
}

const spliceWeight = (module: any, x: number, y: number) => {
  module.elementList.splice(
    x - 1,
    1,
    ...module.elementList.splice(y - 1, 1, module.elementList[x - 1])
  )
}

const more_setting = (module: any) => {
  currmore_setting.value = module
  more_setting_show.value = true
}

const moduleout = (e: Event) => {
  if (!showMateData.value) {
    moduleImg.value = ""
  }
}

const moduleover = (module: any) => {
  if (moduleImg.value !== module.moduleImg) {
    moduleImg.value = module.moduleImg
  }
}

// 权限检查方法
const checkPermission = (permission: string) => {
  // 这里需要根据项目的权限检查逻辑进行调整
  return true
}
const handleVideoChange = (files) => {
  if (files.length === 0){
    mateData.value.value = ''
  }else {
    mateData.value.value = files[0].url
  }
}

// 生命周期
onMounted(() => {
  CustomPageUpdate.value = checkPermission("CustomPageUpdate")
  if (!route.query.id) {
    router.go(-1)
    return
  }
  
  getTemplateDetail({ id: route.query.id }).then(res => {
    for (let item of res.d.data.modules) {
      item.nameEdit = false
    }
    templateDetail.value = res.d.data
    nextTick(() => {
      // rowDrop()
    })
  }).catch(error => {
    console.error('获取模板详情失败:', error)
  })
})
</script>
<style lang="scss" scoped>
.templateImgdiv {
  overflow-y: scroll;
  height: 720px;
}

.content {
  .templateImg {
    margin: 20px;
    width: 88%;
  }

  .moduleContent {
    height: 720px;
    overflow-y: scroll;
    margin: 20px;

    .module {
      margin-top: 16px;

      .module-head {
        margin: 6px;
      }

      .module-head-col {
        display: flex;
      }

      .addMateLink {
        margin-bottom: 8px;
      }

      .module-name {
        font-size: 18px;
      }

      .el-divider--horizontal {
        margin-top: 3px;
        margin-bottom: 3px;
      }

      .more_setting {
        // position: absolute;
        //top: 6px;
      }

      .module-content {
        .module-meta {
          .hidden-row {
            display: none;
          }
        }
      }
    }
  }
}

.module-head-col {
  display: flex;
  align-items: center;
  height: 32px;

  .input,
  .module-name {
    min-width: 200px;
    margin-left: 10px;
  }
}

.module-meta .hidden-row {
  display: none;
}

.table {
  border-bottom: 1px solid #dcdfe6;
}

.table-item {
  border-top: 1px solid #dcdfe6;
}

.table-col {
  display: flex;
  min-height: 50px;
  align-items: center;
  text-align: left;
  padding-left: 20px;
}

.table-header .table-col {
  justify-content: unset;
}

.table-row {
  display: flex;
  height: 50px;
  align-items: center;
  border-left: 1px solid #dcdfe6;
  border-right: 1px solid #dcdfe6;
}

.table-extend {
  border-top: 1px solid #dcdfe6;
  /* border-bottom: 1px solid #dcdfe6; */
  border-left: 1px solid #dcdfe6;
  border-right: 1px solid #dcdfe6;
  padding: 20px;
}

.table-header {
  background: #f5f7fa;
  border-top: 1px solid #dcdfe6;
}

.arrow-icon {
  transition: all 0.3s ease;
  margin: auto;
}

.down {
  transform: rotate(90deg);
}


.upload-container {
    .template-upload-wrapper {
        position: relative;
        display: inline-block;
    }
    
    .template-uploader {
        border: 1px dashed #d9d9d9;
        border-radius: 6px;
        cursor: pointer;
        position: relative;
        overflow: hidden;
        transition: border-color 0.2s;
        width: 200px;
        height: 200px;
        
        &:hover {
            border-color: #409eff;
        }
        
        // 覆盖 Element Plus 默认样式，确保垂直居中
        :deep(.el-upload) {
            width: 100%;
            height: 100%;
            display: flex;
            align-items: center;
            justify-content: center;
        }
    }
    
    .image-container {
        width: 100%;
        height: 100%;
        display: flex;
        align-items: center;
        justify-content: center;
    }
    
    .template-image {
        max-width: 100%;
        max-height: 100%;
        display: block;
        object-fit: contain;
    }
    
    .template-uploader-icon {
        font-size: 28px;
        color: #8c939d;
        width: 200px;
        height: 200px;
        text-align: center;
        line-height: 200px;
    }
    
    .delete-icon {
        position: absolute;
        top: 5px;
        right: 5px;
        font-size: 16px;
        color: #fff;
        background: rgba(0, 0, 0, 0.5);
        border-radius: 50%;
        width: 24px;
        height: 24px;
        display: flex;
        align-items: center;
        justify-content: center;
        cursor: pointer;
        transition: background-color 0.2s;
        
        &:hover {
            background: rgba(0, 0, 0, 0.7);
        }
    }
    
    .upload-tip {
        margin-top: 8px;
        font-size: 12px;
        color: #999;
        line-height: 1.4;
    }
}
</style>
