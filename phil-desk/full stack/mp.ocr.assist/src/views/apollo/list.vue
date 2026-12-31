<template>
    <div class="page-main">
        <div class="page-content">
            <pageTitle />
            <div class="pageManage">
                <div class="page-search">
                    <el-form :inline="true" :model="formData" class="demo-form-inline" label-width="130px">
                        <el-form-item label="应用ID">
                            <el-select v-model="formData.appId" placeholder="请选择应用ID" clearable class="form-control">
                                <el-option v-for="item in appIdOptions" :key="item.value" :label="item.label"
                                    :value="item.value" />
                            </el-select>
                        </el-form-item>
                        <el-form-item label="配置Key">
                            <el-input v-model="formData.key" placeholder="请输入配置Key" clearable class="form-control"
                                @keyup.enter="getApolloConfigList" />
                        </el-form-item>
                    </el-form>
                </div>
                <div style="padding-left: 156px">
                    <el-button round type="primary" plain :icon="Search" @click="getApolloConfigList">查询</el-button>
                    <el-button round @click="resetSearchForm">重置</el-button>
                </div>

                <!-- 表格区域 -->
                <div class="page-table">
                    <div class="table-container">
                        <el-table :data="tableData" style="width: 100%" v-loading="loading"
                            element-loading-text="正在加载配置列表...">
                            <el-table-column prop="appId" label="应用ID" show-overflow-tooltip />
                            <el-table-column prop="key" label="配置Key" min-width="150" show-overflow-tooltip />
                            <el-table-column prop="value" label="配置值" show-overflow-tooltip />
                            <el-table-column prop="comment" label="配置描述" min-width="200" show-overflow-tooltip />
                            <el-table-column prop="dataChangeLastModifiedBy" label="修改人" width="120" />
                            <el-table-column prop="dataChangeLastModifiedTime" label="修改时间" width="160">
                                <template #default="scope">
                                    {{ formatDate(scope.row.dataChangeLastModifiedTime) }}
                                </template>
                            </el-table-column>
                            <el-table-column label="操作" width="100" fixed="right">
                                <template #default="scope">
                                    <div class="table-btns">
                                        <el-button type="primary" link size="large" @click="handleEdit(scope.row)">
                                            编辑
                                        </el-button>
                                    </div>
                                </template>
                            </el-table-column>
                        </el-table>
                    </div>
                </div>
            </div>
        </div>

        <!-- 编辑配置弹窗 -->
        <el-dialog v-model="editDialogVisible" title="编辑配置" width="600px">
            <el-form ref="editFormRef" :model="editForm" :rules="editRules" label-width="100px">
                <el-form-item label="配置Key">
                    <el-input v-model="editForm.key" disabled />
                </el-form-item>
                <el-form-item label="配置值" prop="value">
                    <el-input v-model="editForm.value" type="textarea" :rows="4" placeholder="请输入配置值" />
                </el-form-item>
                <div class="hidden-char-tip">
                    <span>注意：隐藏字符（空格，换行符，制表符Tab，中文符号）容易导致配置出错，如果需要检测配置值中隐藏字符，请点击</span>
                    <el-button type="primary" link @click="detectHiddenCharacters">检测隐藏字符</el-button>
                </div>
                <el-form-item label="配置描述">
                    <el-input v-model="editForm.comment" type="textarea" :rows="2" disabled />
                </el-form-item>
                <el-form-item label="发布描述" prop="releaseComment">
                    <el-input v-model="editForm.releaseComment" type="textarea" :rows="2" placeholder="请输入发布描述"
                        maxlength="200" show-word-limit />
                </el-form-item>
            </el-form>

            <template #footer>
                <span class="dialog-footer">
                    <el-button @click="editDialogVisible = false">取消</el-button>
                    <el-button type="primary" @click="handleSubmitEdit" :loading="editLoading"> 提交 </el-button>
                </span>
            </template>
        </el-dialog>
    </div>
</template>

<script setup lang="ts">
import { onMounted, ref, reactive } from 'vue'
import pageTitle from '@/components/pageTitle.vue'
import { Search } from '@element-plus/icons-vue'
import { getApolloConfigs, updateApolloConfig } from '@/api/apollo'
import { ElMessage, ElMessageBox } from 'element-plus'
import type { FormInstance } from 'element-plus'

// 搜索表单数据
const formData = reactive({
    appId: '',
    key: ''
})

// 应用ID选项
const appIdOptions = [
    { label: 'mc.photobonus.service', value: 'mc.photobonus.service' },
    { label: 'mc.photobonus.api.mp', value: 'mc.photobonus.api.mp' },
    { label: 'mc.photobonus.api', value: 'mc.photobonus.api' },
    { label: 'mc.photobonus.task', value: 'mc.photobonus.task' }
]

// 表格数据
const tableData = ref([])
const loading = ref(false)

// 编辑弹窗状态
const editDialogVisible = ref(false)
const editLoading = ref(false)
const editFormRef = ref<FormInstance>()

// 编辑表单数据
const editForm = reactive({
    appId: '',
    key: '',
    value: '',
    comment: '',
    releaseComment: ''
})

// 编辑表单验证规则
const editRules = reactive({
    releaseComment: [
        { required: true, message: '请输入发布描述', trigger: 'blur' }
    ]
})

// 格式化日期
const formatDate = (date: any) => {
    if (!date) return ''
    const d = new Date(date)
    return d.toLocaleString('zh-CN', {
        year: 'numeric',
        month: '2-digit',
        day: '2-digit',
        hour: '2-digit',
        minute: '2-digit',
        second: '2-digit'
    })
}

// 获取Apollo配置列表
const getApolloConfigList = async () => {
    loading.value = true
    try {
        const params = {
            appId: formData.appId || undefined,
            key: formData.key || undefined
        }
        const res: any = await getApolloConfigs(params)
        const list = res.data || []
        tableData.value = list
    } catch (error) {
        console.error('获取配置列表失败:', error)
        ElMessage.error('获取配置列表失败')
    } finally {
        loading.value = false
    }
}

// 重置搜索表单
const resetSearchForm = () => {
    formData.appId = ''
    formData.key = ''
    getApolloConfigList()
}

// 处理编辑按钮点击
const handleEdit = (row: any) => {
    editForm.appId = row.appId
    editForm.key = row.key
    editForm.value = row.value
    editForm.comment = row.comment
    editForm.releaseComment = ''
    editDialogVisible.value = true
}

// 处理提交编辑
const handleSubmitEdit = async () => {
    if (!editFormRef.value) return

    await editFormRef.value.validate(async (valid) => {
        if (valid) {
            editLoading.value = true
            try {
                const params = {
                    appId: editForm.appId,
                    key: editForm.key,
                    value: editForm.value,
                    releaseComment: editForm.releaseComment
                }
                await updateApolloConfig(params)
                ElMessage.success('配置更新成功')
                editDialogVisible.value = false
                getApolloConfigList()
            } catch (error) {
                console.error('更新配置失败:', error)
                ElMessage.error('更新配置失败')
            } finally {
                editLoading.value = false
            }
        }
    })
}

// 检测隐藏字符
const detectHiddenCharacters = () => {
    const value = editForm.value
    if (!value) {
        ElMessage.warning('请先输入配置值')
        return
    }

    const hiddenCharPatterns = {
        space: / /g,
        tab: /\t/g,
        newline: /\n/g,
        carriage_return: /\r/g,
        chinese_space: /\u3000/g,
        full_width_space: /\u00a0/g,
        chinese_comma: /[，。；：？！]/g,
        other_symbols: /[（）【】『』「」『』]/g
    }

    let hasHiddenChar = false
    let detectionResult = '检测结果：\n'

    if (hiddenCharPatterns.space.test(value)) {
        detectionResult += '• 检测到普通空格\n'
        hasHiddenChar = true
    }
    if (hiddenCharPatterns.tab.test(value)) {
        detectionResult += '• 检测到制表符(Tab)\n'
        hasHiddenChar = true
    }
    if (hiddenCharPatterns.newline.test(value)) {
        detectionResult += '• 检测到换行符\n'
        hasHiddenChar = true
    }
    if (hiddenCharPatterns.carriage_return.test(value)) {
        detectionResult += '• 检测到回车符\n'
        hasHiddenChar = true
    }
    if (hiddenCharPatterns.chinese_space.test(value)) {
        detectionResult += '• 检测到中文空格\n'
        hasHiddenChar = true
    }
    if (hiddenCharPatterns.full_width_space.test(value)) {
        detectionResult += '• 检测到全角空格\n'
        hasHiddenChar = true
    }
    if (hiddenCharPatterns.chinese_comma.test(value)) {
        detectionResult += '• 检测到中文符号（中文句号、逗号等）\n'
        hasHiddenChar = true
    }
    if (hiddenCharPatterns.other_symbols.test(value)) {
        detectionResult += '• 检测到其他中文括号符号\n'
        hasHiddenChar = true
    }

    if (hasHiddenChar) {
        ElMessageBox.alert(detectionResult, '检测到隐藏字符', {
            confirmButtonText: '确定',
            type: 'warning'
        }).catch(() => {})
    } else {
        ElMessage.success('未检测到隐藏字符，配置值安全')
    }
}

// 页面加载时获取数据
onMounted(() => {
    getApolloConfigList()
})
</script>

<style scoped lang="scss">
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
        width: 300px;
        height: 30px;
    }
}

:deep(.el-table__body tr) {
    height: 54px;
}

.hidden-char-tip {
    display: flex;
    align-items: center;
    padding: 10px 0 10px 100px;
    font-size: 12px;
    color: #f56c6c;
    line-height: 1.5;

    span {
        margin-right: 8px;
    }

    :deep(.el-button) {
        padding: 0;
        font-size: 12px;
    }
}
</style>