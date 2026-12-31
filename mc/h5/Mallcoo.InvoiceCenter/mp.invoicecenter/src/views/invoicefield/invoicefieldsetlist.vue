<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ $route.meta.title }}</h1>
            </div>
            <div class="mg-con-box">
                <div class="mg-operation-box">
                    <el-button plain v-if="checkPermission('BasicDataConfig')" :icon="Plus"
                        @click="addBasicConfigData(0)" type="primary">新增</el-button>
                    <!-- v-if="checkPermission('SyncToProd')" -->
                    <el-button plain :icon="Switch" v-if="checkPermission('SyncToProdForTest')" @click="syncToProd()" type="primary">开票字段同步</el-button>
                </div>
                <div class="mg-result-box">
                    <el-table :data="table.pageData" stripe v-loading="table.listLoading">
                        <el-table-column prop="sort" label="序号" width="80"></el-table-column>
                        <el-table-column prop="fieldTypeName" label="字段类型"></el-table-column>
                        <el-table-column prop="fieldName" label="字段名称"></el-table-column>
                        <el-table-column prop="fieldCode" label="字段编码"></el-table-column>
                        <el-table-column label="是否必填(选)" width="150">
                            <template #default="{ row }">
                                <span type="primary">{{ row.must ? '是' : '否' }}</span>
                            </template>
                        </el-table-column>
                        <el-table-column prop="placeHolder" label="提示词"></el-table-column>
                        <el-table-column label="默认值" width="150">
                            <template #default="{ row }">
                                <span v-if="row.fieldType == 1" type="primary">{{
                    row.defVal
                }}</span>
                                <span v-else>
                                    <el-link @click="showDefList(row)" type="primary">查看</el-link>
                                </span>
                            </template>
                        </el-table-column>
                        <el-table-column prop="createTime" label="创建时间"></el-table-column>
                        <el-table-column prop="updateTime" label="最后修改时间"></el-table-column>
                        <el-table-column prop="updator" label="最后修改人"></el-table-column>
                        <el-table-column label="操作">
                            <template #default="{ row }">
                                <el-link :icon="Edit" type="primary" v-if="checkPermission('BasicDataConfig')"
                                    @click="addBasicConfigData(row.id)">编辑</el-link>
                                <el-link :icon="Close" type="danger" v-if="checkPermission('BasicDataConfig')"
                                    @click="delBasicData(row.id)">删除</el-link>
                            </template>
                        </el-table-column>
                    </el-table>
                </div>
                <!-- <div class="mg-pagination-box">
                    <el-pagination v-show="table.total > 0" :total="table.total" v-model:page="table.pageIndex"
                        v-model:limit="table.pageSize" layout="total, prev, pager, next, jumper"
                        @current-change="paginationFunc" />
                </div> -->
            </div>
        </div>

        <el-dialog v-model="dialogVisible" width="40%" title="开票字段">
            <el-form @submit.native.prevent="submitForm" :model="formData" ref="formDataRef" size="large" clearable
                label-width="200px">
                <!-- allFieldList -->
                <el-form-item label="字段名称" prop="fieldName"
                    :rules="{ required: true, message: '请输入字段名称', trigger: 'blur' }">
                    <el-autocomplete v-model="formData.fieldName" :fetch-suggestions="searchField" value-key="fieldName"
                        placeholder="请输入字段" clearable @select="handleSelect" />
                </el-form-item>
                <el-form-item label="字段类型" prop="fieldType"
                    :rules="{ required: true, message: '请选择字段类型', trigger: 'blur' }">
                    <el-select v-model="formData.fieldType" class="wd-200" placeholder="请选择字段类型">
                        <el-option label="文本" :value="1"></el-option>
                        <el-option label="选择项" :value="2"></el-option>
                    </el-select>
                </el-form-item>

                <el-form-item v-if="formData.fieldType==2" label="是否支持多选" prop="supportMutiSelect"
                    :rules="{ required: true, message: '请选择是否支持多选', trigger: 'blur' }">
                    <el-select v-model="formData.supportMutiSelect" class="wd-200" placeholder="请选择是否支持多选">
                        <el-option label="单选" :value="false"></el-option>
                        <el-option label="多选" :value="true"></el-option>
                    </el-select>
                </el-form-item>

                <el-form-item label="字段代码" prop="fieldCode"
                    :rules="{ required: true, message: '请输入字段代码', trigger: 'blur' }">
                    <el-input class="wd-400" v-model="formData.fieldCode" placeholder="请输入字段代码"></el-input>
                </el-form-item>

                <el-form-item label="字段提示词" prop="placeHolder">
                    <el-input class="wd-400" v-model="formData.placeHolder" placeholder="请输入字段提示词"></el-input>
                </el-form-item>
                <el-form-item label="显示序号" prop="sort">
                    <el-input-number class="wd-400" v-model="formData.sort" :precision="0" :step="1" :min="0"
                        :max="100" />
                </el-form-item>
                <el-form-item label="默认值" prop="defVal" v-if="formData.fieldType == 1">
                    <el-input class="wd-400" v-model="formData.defVal" placeholder="请输入默认值"></el-input>
                </el-form-item>

                <el-form-item label="默认值" v-if="formData.fieldType == 2">
                    <el-button plain :icon="Plus" @click="addParam" type="primary">增加默认值</el-button>
                </el-form-item>
                <el-form-item v-if="formData.fieldType == 2">
                    <el-table :data="formData.defOpts" stripe class="wd-600" empty-text="暂未配置默认值">
                        <el-table-column prop="Name" label="名称" width="250">
                            <template #default="{ row }">
                                <el-input v-model="row.name" placeholder="请输入名称"></el-input>
                            </template>
                        </el-table-column>
                        <el-table-column prop="Value" label="值" width="250">
                            <template #default="{ row }">
                                <el-input v-model="row.value" placeholder="请输入值"></el-input>
                            </template>
                        </el-table-column>
                        <el-table-column label="操作" width="100">
                            <template v-slot="{ row, $index }">
                                <el-button type="text" @click="delParam($index)">
                                    删除
                                </el-button>
                            </template>
                        </el-table-column>
                    </el-table>
                </el-form-item>

                <el-form-item label="是否必填(选)字段">
                    <el-switch v-model="formData.must" />
                </el-form-item>

                <el-form-item label="是否条件展示">
                    <el-switch v-model="formData.hasRelatedField" />
                </el-form-item>

                <el-form-item label="" prop="relatedField" v-if="formData.hasRelatedField">
                    <el-select v-model="formData.relatedField.name" style="width:180px;" placeholder="请选择字段">
                        <el-option v-for="item in allFieldList" :key="item.fieldCode" :label="item.fieldName"
                            :value="item.fieldCode">
                        </el-option>
                    </el-select>
                    =
                    <el-input placeholder="字段值" style="width:180px;" v-model="formData.relatedField.value">
                    </el-input>
                </el-form-item>
                
                <el-form-item label="是否有注释说明">
                    <el-switch v-model="formData.hasNote" />
                </el-form-item>

                <el-form-item label="注释说明" prop="hasNote" v-if="formData.hasNote">
                    <el-input class="wd-400" v-model="formData.note" placeholder="请输入注释说明"></el-input>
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

        <el-dialog v-model="dialogData.dialog2Visible" width="32%" title="默认值">

            <el-table :data="dialogData.items" stripe empty-text="暂未配置默认值">
                <el-table-column prop="name" label="名称">
                </el-table-column>
                <el-table-column prop="value" label="值">
                </el-table-column>
            </el-table>
            <template #footer>
                <span class="dialog-footer">
                    <el-button @click="dialogData.dialog2Visible = false">关闭</el-button>
                </span>
            </template>
        </el-dialog>

        <el-dialog v-model="syncDialogVisible" width="40%" title="开票字段同步">
            <el-form @submit.native.prevent="syncSubmitForm" :model="syncDialogData" size="large" clearable
                label-width="200px">

                <el-form-item label="同步至MallID" prop="toMallID"
                    :rules="{ required: true, message: '请输入需要同步到的MallID', trigger: 'blur' }">
                    <el-input class="wd-400" v-model="syncDialogData.toMallID" placeholder="请输入需要同步到的MallID"></el-input>
                </el-form-item>

                <el-form-item>
                    <el-button type="primary" native-type="submit"> 同 步 </el-button>
                </el-form-item>
            </el-form>
            <template #footer>
                <span class="dialog-footer">
                    <el-button @click="syncDialogVisible = false">关闭</el-button>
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
import { Search, Plus, Edit, Close, Switch } from '@element-plus/icons-vue'
import {
    getBasicFieldConfigPage, getMallInvoiceFieldSetList,
    delMallInvoiceFieldSet, getMallInvoiceFieldSet, saveMallInvoiceFieldSet,
    copyMallFieldSet
}
    from '@/api/basicdata'
import checkPermission from '@/utils/permission'
export default defineComponent({
    setup(props, context) {
        const store = useStore()
        const router = useRouter()
        let mallId: number = store.getters.mallId
        let Searchform = reactive({
            DataType: null,
        })

        const formDataRef = ref<any>(null)

        let formData: any = ref({
            fieldType: 1,
            defOpts: [],
            placeHolder: "请输入",
            sort: 0,
            hasRelatedField: false,
            relatedField: {},
            must: false,
            supportMutiSelect:false
        })

        let table = reactive({
            pageIndex: 1,
            pageSize: 100,
            total: 0,
            pageData: [] as any,
            listLoading: true,
        })

        let allFieldList = ref([])

        let dialogVisible = ref(false)

        let dialogData = ref({} as any)

        let paginationFunc = (cur: number) => {
            table.pageIndex = cur
            getList()
        }

        let getAllFieldList = async () => {
            let { pageIndex, pageSize } = table
            let data: any = { pageIndex, pageSize }
            let res: any = await getBasicFieldConfigPage(data)
            allFieldList.value = res?.d?.data?.data
        }


        let getList = async () => {
            let { pageIndex, pageSize } = table
            let data: any = { ...Searchform, pageIndex, pageSize, mallId: mallId }
            table.listLoading = true
            let res: any = await getMallInvoiceFieldSetList(data)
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
                fieldType: 1,
                defOpts: [],
                placeHolder: "请输入",
                sort: (table.pageData.length + 1),
                hasRelatedField: false,
                relatedField: {},
                must: false
            }
            if (id && id > 0) {
                let result: any = await getMallInvoiceFieldSet({ ID: id })
                if (result.m == 1 && result.d.bizCode == 1) {
                    formData.value = result.d.data
                    console.log(formData.value)
                }
            }
            dialogVisible.value = true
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
                    let result: any = await delMallInvoiceFieldSet({ ID: id, Status: -1 })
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
            await getAllFieldList()
        })

        const submitForm = () => {
            formDataRef.value.validate(async (valid: any, fields: any) => {
                if (valid) {
                    let data: any = { ...formData.value, MallID: mallId }

                    let result: any = await saveMallInvoiceFieldSet(data)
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

        let showDefList = (row) => {
            dialogData.value = { dialog2Visible: true, items: row.defOpts }
        }

        let addParam = () => {
            if (!formData.value.defOpts) {
                formData.value.defOpts = [];
            }
            formData.value.defOpts.push({ name: "", value: "" });
        }

        let delParam = (index) => {
            formData.value.defOpts.splice(index, 1);
        }

        const createFilter = (queryString: string) => {
            return (item: any) => {
                return (
                    item.fieldName.indexOf(queryString) === 0
                )
            }
        }

        let timeout: ReturnType<typeof setTimeout>
        let searchField = (queryString: string, cb: (arg: any) => void) => {
            var currentFields = allFieldList.value
            if (table.pageData != null) {
                currentFields = currentFields.filter(item => !table.pageData.some(otherItem => otherItem.fieldCode === item.fieldCode));
            }
            const results = queryString
                ? currentFields.filter(createFilter(queryString))
                : currentFields
            clearTimeout(timeout)
            timeout = setTimeout(() => {
                cb(results)
            }, 500 * Math.random())
        }

        const handleSelect = (item: any) => {
            if (item) {
                formData.value.fieldCode = item.fieldCode
                formData.value.fieldType = item.fieldType
                formData.value.placeHolder = item.placeHolder
                formData.value.fieldCode = item.fieldCode
                formData.value.defVal = item.defVal
                formData.value.defOpts = item.defOpts
            }
            console.log(item)
        }

        let syncDialogVisible = ref(false)

        let syncDialogData = ref({} as any)
        const syncToProd = () => {
            syncDialogData.value = {
                toMallID: "",
                toSession: ""
            }
            syncDialogVisible.value = true
        }

        const syncSubmitForm = async () => {
            let result: any = await copyMallFieldSet(syncDialogData.value)
            ElMessage({
                type: 'success',
                message: '同步完成',
                duration: 1500,
                onClose: () => {
                    syncDialogVisible.value = false
                }
            })
        }

        return {
            Switch,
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
            submitForm,
            checkPermission,
            showDefList,
            dialogData,
            addParam,
            delParam,
            allFieldList,
            searchField,
            handleSelect,
            syncToProd,
            syncSubmitForm,
            syncDialogVisible,
            syncDialogData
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