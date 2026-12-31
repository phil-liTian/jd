<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ $route.meta.title }}</h1>
            </div>
            <div class="mg-con-box">
                <div class="mg-operation-box" style="border-top:0px;">
                    <el-button plain :icon="Plus" @click="addInvoiceConfig(0)" type="primary">新增</el-button>
                </div>
                <div class="mg-result-box">
                    <el-table :data="table.pageData" stripe v-loading="table.listLoading">
                        <el-table-column prop="businessType" label="开票业务" width="120"></el-table-column>
                        <el-table-column label="业务编号" width="120">
                            <template #default="{ row }"> {{ row.businessNumber || "" }} </template>
                        </el-table-column>
                        <el-table-column label="开票平台" prop="platform" width="200"> </el-table-column>
                        <el-table-column prop="statusStr" label="状态" width="100">
                            <template #default="{ row }">
                                <el-tag v-if="row.status == 0" type="info">{{ row.statusStr }}</el-tag>
                                <el-tag v-else-if="row.status == 1" type="success">{{ row.statusStr }}</el-tag>
                                <el-tag v-else type="info">{{ row.statusStr }}</el-tag>
                            </template>
                        </el-table-column>
                        <el-table-column label="卖方企业名称" prop="salesTaxName" width="300"> </el-table-column>
                        <el-table-column prop="salesTaxNo" label="卖方纳税人识别号" width="180"></el-table-column>
                        <el-table-column prop="shortName" label="卖方企业简称" width="180"></el-table-column>
                        <el-table-column prop="salesTaxPhone" label="联系电话" width="160"></el-table-column>
                        <el-table-column prop="createTime" label="创建时间" width="180"></el-table-column>
                        <el-table-column prop="updateTime" label="最后修改时间" width="180"></el-table-column>
                        <el-table-column prop="updator" label="最后修改人" width="180"></el-table-column>
                       
                        <el-table-column label="操作" min-width="150" fixed="right">
                            <template #default="{ row }">
                                <el-button type="text" @click="addInvoiceConfig(row.id)">
                                    编辑
                                </el-button>
                                <el-button type="text" v-if="row.status == 0" @click="changeStatus(row, 1)">
                                    启用
                                </el-button>
                                <el-button type="text" v-if="row.status == 0" @click="changeStatus(row, -1)">
                                    删除
                                </el-button>
                                <el-button type="text" v-if="row.status == 1" @click="changeStatus(row, 0)">
                                    冻结
                                </el-button>
                                <el-button type="text"  v-if="checkPermission('GoodsConfigManager') && row.businessTypeCode > 9" @click="manageGoodsCnf(row.id)">
                                    配置开票商品
                                </el-button>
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
        <el-dialog v-model="dialogVisible" width="40%" title="开票商品配置">
            <el-form @submit.native.prevent="submitForm" :model="formData" ref="formDataRef" size="large" clearable
                label-width="200px">
                <el-form-item label="商品分类编码" prop="classificationCode">
                    <el-input class="wd-400" v-model="formData.classificationCode" placeholder="请输入商品分类编码"></el-input>
                </el-form-item>
                <el-form-item label="商品编码" prop="goodsCode"
                    :rules="{ required: true, message: '请输入商品编码', trigger: 'blur' }">
                    <el-input class="wd-400" v-model="formData.goodsCode" placeholder="请输入商品编码"></el-input>
                </el-form-item>
                <el-form-item label="商品名称" prop="goodsName"
                    :rules="{ required: true, message: '请输入商品名称', trigger: 'blur' }">
                    <el-input class="wd-400" v-model="formData.goodsName" placeholder="请输入商品名称"></el-input>
                </el-form-item>
                <el-form-item label="税率" prop="taxRate"
                    :rules="{ required: true, message: '请输入税率', trigger: 'blur' }">
                    <el-input-number class="wd-200" v-model="formData.taxRate"  :step="0.01" :min="1"
                        :max="100" ></el-input-number>%
                </el-form-item>

                <el-form-item label="规格型号" prop="specificationModel">
                    <el-input class="wd-400" v-model="formData.specificationModel" placeholder="请输入规格型号"></el-input>
                </el-form-item>
                <el-form-item label="单位" prop="unit">
                    <el-input class="wd-400" v-model="formData.unit" placeholder="请输入单位"></el-input>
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
import { Plus } from '@element-plus/icons-vue'
//@ts-ignore
import checkPermission from '@/utils/permission'
//@ts-ignore
import { getInvoiceConfigPage, changeInvoiceConfigStatus,saveGoodsConfig,getGoodsConfig } from '@/api/invoice'

export default defineComponent({
    setup(props, context) {
        const store = useStore()
        const router = useRouter()
        let mallId: number = store.getters.mallId

        let table = reactive({
            pageIndex: 1,
            pageSize: 10,
            total: 0,
            pageData: [] as any,
            listLoading: true,
        })

        let paginationFunc = (cur: number) => {
            table.pageIndex = cur
            getList()
        }

        let getList = async () => {
            let { pageIndex, pageSize } = table
            let data: any = { pageIndex, pageSize, MallID: mallId }
            table.listLoading = true
            let res: any = await getInvoiceConfigPage(data)
            table.listLoading = false
            let d = res?.d?.data
            table.pageData = d?.data
            table.total = d?.totalCount
        }

        let searchHandle = () => {
            getList()
        }

        let changeStatus = async (row: any, status: any) => {
            var msg = status == 1 ? "确认启用该配置吗?" : "确认冻结该配置吗?"
            if (status == -1)//删除，二次确认
            {
                msg = "确认删除该配置吗?"
            }
            ElMessageBox.confirm(
                msg,
                '提示',
                {
                    confirmButtonText: '确认',
                    cancelButtonText: '取消',
                    type: 'warning',
                }
            )
                .then(async () => {
                    // 修改状态
                    var result: any = await changeInvoiceConfigStatus({ id: row.id, MallID: mallId, status: status })
                    if (result.m == 1 && result.d.bizCode) {
                        ElMessage({
                            type: 'success',
                            message: '操作成功',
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

        let addInvoiceConfig = (id)=>
        {
            router.push(`invoiceConfig?mallID=${mallId}&id=${id}`);
        }

        let dialogVisible = ref(false)
        let formData: any = ref({} as any)
        const formDataRef = ref<any>(null)
        let manageGoodsCnf=async (id)=>{
            dialogVisible.value = true
            let result: any = await getGoodsConfig({ ID: id })
                if (result.m == 1 && result.d.bizCode == 1) {
                    formData.value = result.d.data
                    console.log(formData.value)
                }
        }
        const submitForm = () => {
            formDataRef.value.validate(async (valid: any, fields: any) => {
                if (valid) {
                    let data: any = { ...formData.value, MallID: mallId }

                    let result: any = await saveGoodsConfig(data)
                    if (result.m == 1 && result.d.bizCode == 1) {
                        ElMessage({
                            type: 'success',
                            message: '保存成功',
                            duration: 1000,
                            onClose: () => {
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


        onMounted(() => {
            getList()
        })

        return {
            table,
            paginationFunc,
            changeStatus,
            checkPermission,
            Plus,
            addInvoiceConfig,
            manageGoodsCnf,
            dialogVisible,
            formData,
            formDataRef,
            submitForm
        }
    }
})
</script>
<style lang="scss"></style>
  