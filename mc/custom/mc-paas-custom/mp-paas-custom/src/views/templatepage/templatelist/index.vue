<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ $route.meta.title }}</h1>
            </div>

            <customTable ref="customTab" v-model="searchData" :SearchFun="searchList" rowkey="id">
                <template #SearchContent>
                    <el-form ref="form" label-width="170px" size="large">
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="模板名称">
                                    <el-input v-model="searchData.name" filterable clearable autocomplete="off"
                                        placeholder="请输入模板名称"></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="模板状态">
                                    <el-select clearable :style="{ width: '100%' }" v-model="searchData.status"
                                        placeholder="请选择模板状态">
                                        <el-option v-for="item in status" :key="item.value" :label="item.label"
                                            :value="item.value">
                                        </el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                        </el-row>
                    </el-form>
                </template>

                <template #ActionBtn>
                    <el-button plain @click="add()" type="primary">新增</el-button>

                </template>

                <template #TableContent>
                    <el-table-column prop="id" width="100" label="ID"></el-table-column>

                    <el-table-column width="260" prop="name" label="模板名称"></el-table-column>
                    <el-table-column width="100" prop="templateImg" label="模板图片">
                        <template #default="{ row }">
                            <el-image
                                :preview-src-list="getOriginalImageUrl(row.templateImg)"
                                v-if="row.templateImg" :src="formatImgUrl(row.templateImg, 100, 100)"
                                :preview-teleported="true">
                            </el-image>
                        </template>
                    </el-table-column>
                    <el-table-column width="100" prop="status" label="模板状态">
                        <template #default="{ row }">
                            <span>
                                {{status?.find(x => x.value == row.status)?.label || '未知'}}
                            </span>
                        </template>
                    </el-table-column>
                    <el-table-column width="100" prop="moduleNum" label="模块数量">

                    </el-table-column>
                    <el-table-column width="150" prop="description" label="页面描述">
                        <template #default="{ row }">
                            <el-tooltip effect="dark" :content="row.description || ''" placement="top">
                                <div>
                                    {{ ellipsis(row.description) }}
                                </div>
                            </el-tooltip>

                        </template>
                    </el-table-column>
                    <el-table-column prop="applyTimeStr" width="280" label="创建人/创建时间">
                        <template #default="{ row }">
                            <span> {{ row.creator }}<br />{{ row.createTime }} </span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="applyTimeStr" width="280" label="最后修改人/修改时间">
                        <template #default="{ row }">
                            <span> {{ row.updator }}<br />{{ row.updateTime }} </span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="applyTimeStr" label="操作">
                        <template #default="{ row }">
                            <el-button @click="editmodule(row)" type="text" size="small">编辑模块</el-button>
                            <el-button type="text" v-show="row.status == 1 || row.status == 4" @click="Online(row.id)" size="small">
                                上线
                            </el-button>
                            <el-button type="text" v-show="row.status == 2 || row.status == 1" @click="Offline(row.id)" size="small">
                                下线
                            </el-button>
                            <el-button type="text" v-if="checkPermission('CustomPageUpdate')" @click="add(row)"
                                size="small">
                                编辑
                            </el-button>
                            <el-button type="text" v-if="checkPermission('CustomPageUpdate')" @click="del(row)"
                                size="small">
                                删除
                            </el-button>
                        </template>
                    </el-table-column>
                </template>
            </customTable>
            <el-dialog title="编辑模板" v-model="showEdit">
                <el-form ref="editForm" label-position="right" label-width="130px" :model="formData" :rules="formRules">
                    <el-form-item label="模板名称" prop="name">
                        <el-input v-model="formData.name" autocomplete="off" placeholder="请输入模板名称" style="width: 50%">
                        </el-input>
                    </el-form-item>
                    <el-form-item label="模板编号" prop="configNo">
                        <el-input :disabled="formData.id > 0 && formData.configNo" v-model="formData.configNo"
                            autocomplete="off" placeholder="请输入模板编号" style="width: 50%">
                        </el-input>
                    </el-form-item>
                    <el-form-item label="使用默认图片">
                        <el-switch v-model="formData.defaultTemplateImg"></el-switch>
                    </el-form-item>
                    <el-form-item v-if="!formData.defaultTemplateImg" label="模板图" prop="icon">
                        <div class="upload-container">
                            <div class="template-upload-wrapper">
                                <el-upload
                                    class="template-uploader"
                                    action="#"
                                    :show-file-list="false"
                                    :http-request="customUpload"
                                    :before-upload="beforeUpload"
                                    accept=".jpg,.jpeg,.png">
                                    <div v-if="formData.templateImg" class="image-container">
                                        <img :src="getOriginalImageUrl(formData.templateImg)" class="template-image" />
                                    </div>
                                    <el-icon v-else class="template-uploader-icon"><Plus /></el-icon>
                                </el-upload>
                                <el-icon
                                    v-if="formData.templateImg"
                                    class="delete-icon"
                                    @click="removeImage">
                                    <Close />
                                </el-icon>
                            </div>
                            <div class="upload-tip">请上传图片；图片格式支持：PNG、JPG、JPEG；最大支持4M</div>
                        </div>
                    </el-form-item>
                    <el-form-item label="模块数量" prop="moduleNum">
                        <el-input-number style="width: 50%" :controls="false" placeholder="请输入模块数量"
                            v-model="formData.moduleNum" :min="1"></el-input-number>
                    </el-form-item>
                    <el-form-item label="页面描述" prop="description">
                        <el-input type="textarea" :rows="3" style="width: 50%" placeholder="请输入页面描述"
                            v-model="formData.description" :min="1"></el-input>
                    </el-form-item>
                    <el-form-item v-if="!formData.defaultTemplateImg" label="预览地址" prop="previewLink">
                        <el-input type="text" placeholder="请输入预览地址" v-model="formData.previewLink"></el-input>
                    </el-form-item>
                </el-form>

                <template #footer>
                    <div class="dialog-footer">
                        <el-button @click="showEdit = false">取 消</el-button>
                        <el-button type="primary" @click="save">确 定</el-button>
                    </div>
                </template>
            </el-dialog>
            <el-dialog title="开发配置" v-model="showdevConfig">
                <el-form label-position="right" label-width="130px" :model="devConfig">
                    <el-form-item label="更新推送地址">
                        <el-input v-model="devConfig.updatePushUrl" autocomplete="off" placeholder="请输入更新推送地址"
                            style="width: 50%">
                        </el-input>
                    </el-form-item>


                </el-form>

                <template #footer>
                    <div class="dialog-footer">
                        <el-button @click="showdevConfig = false">取 消</el-button>
                        <el-button type="primary" @click="saveDevConfigpage">确 定</el-button>
                    </div>
                </template>
            </el-dialog>
            <!-- <el-dialog title="复制模板" v-model="showCopy">
                <el-form label-position="right" label-width="130px" :model="copySource">
                    <el-form-item label="目标商场">
                        <el-select v-model="copySource.targetMallId" multiple filterable allow-create
                            default-first-option placeholder="请选择目标商场">
                        </el-select>
                    </el-form-item>
                </el-form>
                <template #footer>
                    <div class="dialog-footer">
                        <el-button @click="showCopy = false">取 消</el-button>
                        <el-button type="primary" @click="saveCopy">确 定</el-button>
                    </div>
                </template>
            </el-dialog> -->
            <el-dialog title="操作日志" v-model="showLogs">
                <el-descriptions class="margin-top" :column="1" :colon="false" v-if="logs && logs.length > 0">
                    <el-descriptions-item v-for="item, index in logs" :key="index">
                        {{ item.logId }}
                        【{{ item.operatorTime }}】
                        【{{ item.operatorName }}】
                        {{ item.remarks }}
                        <el-divider v-if="index != logs.length - 1" direction="vertical"></el-divider>
                        <el-button v-if="index != logs.length - 1" type="text" @click="diff(index, item)"
                            size="small">修改内容</el-button>
                        <el-divider v-if="checkPermission('CustomPageUpdate') && index != 0"
                            direction="vertical"></el-divider>
                        <el-button v-if="checkPermission('CustomPageUpdate') && index != 0" type="text"
                            @click="rollback(item)" size="small">退回此版本</el-button>
                    </el-descriptions-item>
                </el-descriptions>
                <div v-else class="empty-logs">
                    <el-empty description="暂无操作日志" />
                </div>
                <el-dialog width="90%" :title="diffTitle" v-model="showdiff" append-to-body>
                    <div class="center">
                        <pre>{{ oldStr }}</pre>
                        <hr />
                        <pre>{{ newStr }}</pre>
                    </div>
                </el-dialog>
            </el-dialog>
        </div>
        <time-dialog ref="refTimeDialog" @event-time="eventTime" />
    </div>
</template>
<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Close } from '@element-plus/icons-vue'
import customTable from "@/components/customTableV2/index.vue"
import timeDialog from "../components/time-dialog.vue"
import { formatImgUrl } from "@/utils/img"
import { UpLoad } from "@/api/upload"
import {
    templateList,
    saveTemplate,
    updateTemplate,
    delTemplate,
    copyTemplate,
    templateOnline,
    templateOffline,
    saveDevConfig,
    rollbackTemplate,
    gettempLogs
} from "@/api/custompage-api"

// 组件引用
const customTab = ref()
const form = ref()
const editForm = ref()
const refTimeDialog = ref()
// 路由和状态管理
const route = useRoute()
const router = useRouter()
const store = useStore()

// 响应式数据
const formData = ref({
    id: null,
    moduleNum: null,
    name: null,
    templateImg: null,
    configNo: null,
    defaultTemplateImg: false,
    description: null,
    previewLink: '',
})

const searchData = ref({
    name: null,
    status: null
})

const showEdit = ref(false)
const showdevConfig = ref(false)
const showCopy = ref(false)
const showLogs = ref(false)
const showdiff = ref(false)

const status = ref([
    {
        label: "初始",
        value: 0
    },
    {
        label: "草稿-上线",
        value: 1
    },
    {
        label: "上线",
        value: 2
    },
    {
        label: "下线",
        value: 3
    },
    {
        label: "草稿-下线",
        value: 4
    }
])

const devConfig = ref<any>({
    updatePushUrl: ""
})

const copySource = ref({
    id: 0,
    targetMallId: []
})

const logs = ref([])
const oldStr = ref("")
const newStr = ref("")
const diffTitle = ref("")

var validatorPreviewLink = (rule, value, callback) => {
    const pattern = /^(https?:\/\/)?([\w-]+\.)+[\w-]+(:\d+)?(\/[\w\-\.\/?%&=]*)?$/i;
    //  const pattern = /^(https?:\/\/)?([\da-z\.-]+)\.([a-z\.]{2,6})([\/\w \.-]*)*\/?$/i;
    if (!value) {
        callback(new Error('请输入预览地址'))
    } else if (!pattern.test(value)) {
        callback(new Error('请输入正确的预览地址!'))
    } else {
        callback()
    }
}
// 表单验证规则
const formRules = ref({
    name: [
        { required: true, message: '请输入模板名称', trigger: 'blur' },
        { min: 1, max: 50, message: '模板名称长度在 1 到 50 个字符', trigger: 'blur' }
    ],
    configNo: [
        { required: true, message: '请输入模板编号', trigger: 'blur' },
        { min: 1, max: 20, message: '模板编号长度在 1 到 20 个字符', trigger: 'blur' }
    ],
    moduleNum: [
        { required: true, message: '请输入模块数量', trigger: 'blur' },
        { type: 'number', min: 1, message: '模块数量必须大于0', trigger: 'blur' }
    ],
    previewLink: [
        { required: true, validator: validatorPreviewLink, message: '请输入预览地址', trigger: 'blur' },
    ]
})

// 计算属性
const mallId = computed(() => store.getters.mallId)

// 方法
const ellipsis = (value: string) => {
    if (!value) return ''
    if (value.length > 10) {
        return value.slice(0, 10) + '...'
    }
    return value
}

// API 调用获取模板列表
const searchList = async (params) => {
    try {
        const requestParams = {
            name: params?.name ?? null,
            status: params?.status ?? null,
            pageIndex: params?.pageIndex ?? 1,
            pageSize: params?.pageSize ?? 10,
            MallID: mallId.value
        }

        const response = await templateList(requestParams)
        return response
    } catch (error) {
        return { m: 0, d: { data: { data: [], totalCount: 0 } } }
    }
}

const add = (row?: any) => {
    if (row) {
        formData.value = { ...row }
    } else {
        formData.value = {
            id: null,
            moduleNum: null,
            name: null,
            templateImg: '',
            configNo: null,
            defaultTemplateImg: false,
            description: null,
            status: 0, // 新增默认为下架状态
            previewLink: '',
        }
    }
    showEdit.value = true

    // 清除表单验证状态
    setTimeout(() => {
        if (editForm.value) {
            editForm.value.clearValidate()
        }
    }, 100)
}

const del = (row: any) => {
    ElMessageBox.confirm('是否删除该模板, 是否继续?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
    }).then(async () => {
        try {
            const response = await delTemplate({ id: row.id })
            if (response.d && response.d.data) {
                customTab.value?.getList()
                ElMessage({
                    type: 'success',
                    message: '删除成功!'
                })
            }
        } catch (error) {
            console.error('删除失败:', error)
        }
    }).catch(() => {
        ElMessage({
            type: 'info',
            message: '已取消删除'
        })
    })
}

// const copy = (row: any) => {
//     showCopy.value = true
//     copySource.value.id = row.id
//     copySource.value.targetMallId = []
// }

// const saveCopy = () => {
//     ElMessageBox.confirm('确定复制到目标商场?', '提示', {
//         confirmButtonText: '确定',
//         cancelButtonText: '取消',
//         type: 'warning'
//     }).then(async () => {
//         try {
//             const response = await copyTemplate(copySource.value)
//             showCopy.value = false
//             if (response.d && response.d.data) {
//                 ElMessage({
//                     type: 'success',
//                     message: '复制成功!'
//                 })
//             }
//         } catch (error) {
//             console.error('复制失败:', error)
//         }
//     }).catch(() => {
//         ElMessage({
//             type: 'info',
//             message: '已取消复制'
//         })
//     })
// }

const editmodule = (row: any) => {
    router.push({
        path: "/a/paas-custom/templatepage/templatemodule",
        query: { mallId: mallId.value, id: row.id }
    })
}

const save = async () => {
    // 表单验证
    if (!editForm.value) return

    try {
        const valid = await editForm.value.validate()
        if (!valid) {
            ElMessage.warning('请完善必填信息')
            return
        }

        let response
        if (formData.value.id && formData.value.id > 0) {
            // 更新模板
            response = await updateTemplate(formData.value)
        } else {
            // 新增模板
            response = await saveTemplate(formData.value)
        }

        if (response.d && response.d.data) {
            ElMessage.success("保存成功")
            showEdit.value = false
            customTab.value?.getList()
        } else {
            ElMessage.error(response.d?.msg || '保存失败')
        }
    } catch (error) {
        if (error === false) {
            // 验证失败
            ElMessage.warning('请完善必填信息')
        } else {
            console.error('保存失败:', error)
        }
    }
}

const saveDevConfigpage = async () => {
    try {
        const response = await saveDevConfig(devConfig.value)
        if (response.m === 1 && response.d && response.d.data) {
            ElMessage.success("保存成功")
            showdevConfig.value = false
            customTab.value?.getList()
        }
    } catch (error) {
        console.error('保存开发配置失败:', error)
    }
}

const Online = async (id: number) => {
   refTimeDialog.value.open({ id })
}
const eventTime = async ({ time, id }) => {
    try {
        const response = await templateOnline({ id: id ,onlineDate: time})
        if (response.d && response.d.bizCode === 1 && response.d.data) {
            ElMessage.success("上线成功")
            customTab.value?.getList()
        }
    } catch (error) {
        console.error('上线失败:', error)
    }
}

const Offline = async (id: number) => {
    ElMessageBox.confirm('确定要下线该模板吗?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
    }).then(async () => {
        try {
            const response = await templateOffline({ id: id })
            if (response.d && response.d.bizCode === 1 && response.d.data) {
                ElMessage.success("操作成功，状态将在1分钟内完成更新")
                customTab.value?.getList()
            }
        } catch (error) {
            console.error('下线失败:', error)
        }
    }).catch(() => {
        ElMessage({
            type: 'info',
            message: '已取消下线'
        })
    })
}
const diff = (index: number, log: any) => {
    showdiff.value = true
    diffTitle.value = `${log.logId}\t${log.operatorTime}\t${log.operatorName}\t${log.remarks}`

    // 安全检查并清理 metaDatas
    const nextLog = logs.value[index + 1]
    const currentLog = logs.value[index]

    if (nextLog?.record?.pageModules && Array.isArray(nextLog.record.pageModules)) {
        for (let item of nextLog.record.pageModules) {
            if (item?.elementList && Array.isArray(item.elementList)) {
                for (let temp of item.elementList) {
                    delete temp.metaDatas
                }
            }
        }
    }

    if (currentLog?.record?.pageModules && Array.isArray(currentLog.record.pageModules)) {
        for (let item of currentLog.record.pageModules) {
            if (item?.elementList && Array.isArray(item.elementList)) {
                for (let temp of item.elementList) {
                    delete temp.metaDatas
                }
            }
        }
    }

    oldStr.value = JSON.stringify(nextLog?.record || {}, null, 4)
    newStr.value = JSON.stringify(currentLog?.record || {}, null, 4)
}

const rollback = (log: any) => {
    ElMessageBox.confirm(`确定退回到${log.logId}, 是否继续?`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
    }).then(async () => {
        try {
            const response = await rollbackTemplate({
                id: log.record.id,
                logId: log.logId
            })
            if (response.d && response.d.data) {
                showdiff.value = false
                showLogs.value = false
                customTab.value?.getList()
                ElMessage({
                    type: 'success',
                    message: '退回成功!'
                })
            }
        } catch (error) {
            console.error('退回失败:', error)
        }
    }).catch(() => {
        ElMessage({
            type: 'info',
            message: '已取消退回'
        })
    })
}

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

// 自定义上传方法
const customUpload = async (options: any) => {
    const { file } = options
    
    try {
        const param = new FormData()
        param.append('file', file)
        param.append('folder', 'sp_mall')
        param.append('UpLoadFileType', '1')
        
        const response = await UpLoad(param)
        
        if (response.filePath) {
            formData.value.templateImg = `sp_mall/${response.filePath}`
        }
    } catch (error) {
        console.error('上传失败:', error)
    }
}

// 删除图片
const removeImage = () => {
    formData.value.templateImg = null
}

// 权限检查方法
const checkPermission = (permission: string) => {
    return true
}

// 生命周期
onMounted(() => {
    console.info(route.query)
})
</script>
<style lang="scss" scoped>
.img144 {
    .el-image {
        width: 80px;
        height: 80px;
    }
}

.center {
    max-height: 600px;
    overflow-y: auto;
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
