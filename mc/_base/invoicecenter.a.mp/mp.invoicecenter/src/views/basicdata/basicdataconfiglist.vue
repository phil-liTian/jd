<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ $route.meta.title }}</h1>
            </div>
            <div class="mg-con-box">
                <div class="mg-search-box">
                    <el-form ref="searchform" label-width="120px" size="large" :model="Searchform">
                        <el-row :gutter="24">
                            <el-col :span="8">
                                <el-form-item label="数据类型">
                                    <el-select v-model="Searchform.DataType" clearable :style="{ width: '100%' }"
                                        placeholder="请选择数据类型">
                                        <el-option label="开票业务" value="1"></el-option>
                                        <el-option label="开票平台" value="2"></el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                        </el-row>

                        <el-form-item>
                            <el-button size="default" :icon="Search" round @click="searchHandle">搜索</el-button>
                        </el-form-item>
                    </el-form>
                </div>
                <div class="mg-operation-box">
                    <el-button plain  v-if="checkPermission('BasicDataConfig')" :icon="Download" @click="addBasicConfigData()" type="primary">新增</el-button>
                </div>
                <div class="mg-result-box">
                    <el-table :data="table.pageData" stripe v-loading="table.listLoading">
                        <el-table-column prop="id" label="序号" width="80"></el-table-column>
                        <el-table-column prop="dataTypeName" label="数据类型"></el-table-column>
                        <el-table-column prop="dataName" label="数据项名"></el-table-column>
                        <el-table-column prop="dataValue" label="数据项值"></el-table-column>
                        <el-table-column prop="trdMallID" label="3rd关联项目"></el-table-column>
                        <el-table-column label="适用项目" width="200">
                            <template #default="{ row }">
                                <span v-if="row.supportAllMall">所有项目</span>
                                <span v-else>{{ row.supportMalls }}</span>
                            </template>
                        </el-table-column>

                        <el-table-column prop="createTime" label="创建时间"></el-table-column>
                        <el-table-column prop="updateTime" label="最后修改时间"></el-table-column>
                        <el-table-column prop="updator" label="最后修改人"></el-table-column>
                        <el-table-column label="操作">
                            <template #default="{ row }">
                                <el-link :icon="Edit" type="primary" v-if="checkPermission('BasicDataConfig')"  @click="addBasicConfigData(row.id)">编辑</el-link>
                                <el-link :icon="Close" type="danger" v-if="checkPermission('BasicDataConfig')"  @click="delBasicData(row.id)">删除</el-link>
                            </template>
                        </el-table-column>
                    </el-table>
                </div>
                <div class="mg-pagination-box">
                    <el-pagination v-show="table.total > 0" :total="table.total" v-model:page="table.pageIndex"
                        v-model:limit="table.pageSize" layout="total, prev, pager, next, jumper"
                        @current-change="paginationFunc" />
                </div>
            </div>
        </div>

        <el-dialog v-model="dialogVisible" width="32%" title="开票项目">
            <el-form @submit.native.prevent="submitForm" :model="formData" ref="formDataRef" size="large" clearable
                label-width="200px">
                <el-form-item label="数据类型" prop="dataType" :rules="{ required: true, message: '请选择数据类型', trigger: 'blur' }">
                    <el-select v-model="formData.dataType" clearable :style="{ width: '100%' }" placeholder="请选择数据类型">
                        <el-option label="开票业务" :value="1"></el-option>
                        <el-option label="开票平台" :value="2"></el-option>
                    </el-select>
                </el-form-item>
                <el-form-item label="数据项名" prop="dataName" :rules="{ required: true, message: '请输入数据项名', trigger: 'blur' }">
                    <el-input class="wd-400" v-model="formData.dataName" placeholder="请输入数据项名"></el-input>
                </el-form-item>
                <el-form-item label="数据项值" prop="dataValue"
                    :rules="{ required: true, message: '请输入数据项值', trigger: 'blur' }">
                    <el-input class="wd-400" v-model="formData.dataValue" placeholder="请输入数据项值"></el-input>
                </el-form-item>
                <el-form-item label="适用所有项目" prop="supportAllMall">
                    <el-switch v-model="formData.supportAllMall" />
                    <span style="padding-left: 10px;color: #a0a0a0;">注：默认适用所有项目，选择后指定项目可用</span>
                </el-form-item>

                <el-form-item v-if="!formData.supportAllMall" label="适用项目" prop="mallIds"
                    :rules="{ required: true, message: '请选择适用项目', trigger: 'blur' }">
                    <el-select v-model="formData.mallIds" filterable multiple :style="{ width: '400px' }"
                        placeholder="请选择适用项目">
                        <el-option v-for="(item, index) in mallList" :label="getFormatLabel(item)"
                            :value="item.MallID"></el-option>
                    </el-select>
                </el-form-item>

                <el-form-item v-if="formData.dataType == 2" label="关联3rdMallID" prop="trdMallID"
                    :rules="{ required: true, message: '请输入关联3rd mallid', trigger: 'blur' }">
                    <el-input class="wd-400" v-model="formData.trdMallID" placeholder="请输入"></el-input>
                </el-form-item>

                <el-form-item>
                    <el-button type="primary" native-type="submit">保 存</el-button>
                </el-form-item>
            </el-form>
            <template #footer>
                <span class="dialog-footer">
                    <el-button @click="dialogVisible = false">关闭</el-button>
                </span>
            </template>
        </el-dialog>
    </div>
</template>
  
<script lang="ts">
import { defineComponent, onMounted, reactive, ref } from 'vue'
import { useStore } from 'vuex'
import { useRouter } from 'vue-router'
import { ElMessageBox, ElMessage } from 'element-plus'
import { Search, Plus, Download, View, Edit, Close, Refresh } from '@element-plus/icons-vue'
import { getBasicDataConfigPage, delBasicDataConfing, getBasicDataConfig, saveBasicDataConfig }
    from '@/api/basicdata'
import checkPermission from '@/utils/permission'
import { getMallList } from '@/api/invoice'
export default defineComponent({
    setup(props, context) {
        const store = useStore()
        const router = useRouter()

        let mallList = ref([])
        let Searchform = reactive({
            DataType: null,
        })

        const formDataRef = ref<any>(null)

        let formData: any = ref({
            dataType: 1,
            supportAllMall: true
        })

        let table = reactive({
            pageIndex: 1,
            pageSize: 10,
            total: 0,
            pageData: [] as any,
            listLoading: true,
        })

        let dialogVisible = ref(false)

        let paginationFunc = (cur: number) => {
            table.pageIndex = cur
            getList()
        }

        let getList = async () => {
            let { pageIndex, pageSize } = table
            let data: any = { ...Searchform, pageIndex, pageSize, MallID: 0 }
            table.listLoading = true
            let res: any = await getBasicDataConfigPage(data)
            table.listLoading = false
            let d = res?.d?.data
            table.pageData = d?.data
            table.total = d?.totalCount
        }

        let searchHandle = () => {
            getList()
        }

        let addBasicConfigData = async (id) => {
            formData.value = {
                dataType: 2,
                supportAllMall: true
            }
            if (id) {
                let result: any = await getBasicDataConfig({ ID: id })
                if (result.m == 1 && result.d.bizCode == 1) {
                    formData.value = result.d.data
                }
            }
            dialogVisible.value = true
        }

        let getFormatLabel = (item) => {
            return "[" + item.MallID + "]" + item.MallName
        }

        let delBasicData = (id) => {
            ElMessageBox.confirm(
                '确认删除改数据项吗?',
                '提示',
                {
                    confirmButtonText: '确认',
                    cancelButtonText: '取消',
                    type: 'warning',
                }
            )
                .then(async () => {
                    // 驳回
                    let result: any = await delBasicDataConfing({ ID: id, Status: -1 })
                    if (result.m == 1 && result.d.bizCode == 1) {
                        ElMessage({
                            type: 'success',
                            message: '删除成功',
                            duration: 1500,
                            onClose: () => {
                                // 刷新本条数据
                                getList();
                            }
                        })
                    } else {
                        ElMessage({
                            type: 'error',
                            message: result.d.msg,
                        })
                    }
                })
                .catch(() => {
                })
        }


        onMounted(async () => {
            getList()
            let cnf: any = await getMallList({})
            mallList.value = cnf.d.data
        })

        const submitForm = () => {
            formDataRef.value.validate(async (valid: any, fields: any) => {
                if (valid) {
                    let data: any = { ...formData.value }

                    let result: any = await saveBasicDataConfig(data)
                    if (result.m == 1 && result.d.bizCode == 1) {
                        ElMessage({
                            type: 'success',
                            message: '保存成功',
                            duration: 1500,
                            onClose: () => {
                                searchHandle();
                                dialogVisible.value = false
                            }
                        })

                    } else {
                        ElMessage({
                            type: 'error',
                            message: result.d.msg,
                        })
                    }
                }
            })

        }

        return {
            Search,
            Plus,
            Edit,
            Searchform,
            table,
            Close,
            searchHandle,
            paginationFunc,
            dialogVisible,
            delBasicData,
            addBasicConfigData,
            formData,
            formDataRef,
            mallList,
            getFormatLabel,
            submitForm,
            checkPermission
        }
    },
    components: {
    },
})
</script>
<style lang="scss">

.m-2 {
    text-decoration: underline;
    cursor: pointer;
}

.el-link {
    margin-right: 8px;
}
</style>
  