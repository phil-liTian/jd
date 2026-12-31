
<template>
    <el-form @submit.native.prevent="submitForm" :model="formData" ref="formDataRef" size="large" clearable
        label-width="200px">
        <el-form-item label="AppKey" prop="secret" :rules="{ required: true, message: '请输入身份标识', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.secret" placeholder="请输入身份标识"></el-input>
        </el-form-item>
        <el-form-item label="纳税人识别号" prop="salesTaxNo" :rules="{ required: true, message: '请输入纳税人识别号', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.salesTaxNo" placeholder="请输入纳税人识别号"></el-input>
        </el-form-item>
        <el-form-item label="销方名称" prop="salesTaxName" :rules="{ required: true, message: '请输入销方名称', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.salesTaxName" placeholder="请输入销方名称"></el-input>
        </el-form-item>
        <el-form-item label="企业经营地址" prop="company.address"
            :rules="{ required: true, message: '请输入企业经营地址', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.address" placeholder="请输入企业经营地址"></el-input>
        </el-form-item>
        <el-form-item label="销方电话" prop="company.linkMobile"
            :rules="{ required: true, message: '请输入销方电话', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.linkMobile" placeholder="请输入销方电话"></el-input>
        </el-form-item>
        <el-form-item label="开票人姓名" prop="company.linkMan"
            :rules="{ required: true, message: '请输入开票人姓名', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.linkMan" placeholder="请输入开票人姓名"></el-input>
        </el-form-item>
        <el-form-item label="销方银行账户" prop="company.bankNo">
            <el-input class="wd-400" v-model="formData.company.bankNo" placeholder="请输入销方银行账户"></el-input>
        </el-form-item>
        <el-form-item label="收款人姓名" prop="company.skrName">
            <el-input class="wd-400" v-model="formData.company.skrName" placeholder="请输入收款人姓名"></el-input>
        </el-form-item>
        <el-form-item label="复核人姓名" prop="company.fhrName">
            <el-input class="wd-400" v-model="formData.company.fhrName" placeholder="请输入复核人姓名"></el-input>
        </el-form-item>
        <el-form-item label="开票设备" prop="company.taxControlType"
            :rules="{ required: true, message: '请选择开票设备', trigger: 'blur' }">
            <el-select v-model="formData.company.taxControlType" :style="{ width: '400px' }" placeholder="请选择开票设备">
                                <el-option v-for="(item, index) in taxControlTypeEnums" :label="item.value"
                                    :value="item.key"></el-option>
                            </el-select>
        </el-form-item>
        <el-form-item v-if="formData.company.taxControlType == 3" label="税控盘小智机器IP" prop="company.taxControlUrl">
            <el-input class="wd-400" v-model="formData.company.taxControlUrl" placeholder="使用税空盒子必填,其他设备为空"></el-input>
        </el-form-item>

        <el-form-item>
            <el-button type="primary" native-type="submit">保 存</el-button>
        </el-form-item>
    </el-form>
</template>

<script lang="ts">
import { defineComponent, ref, onMounted, watch } from 'vue';
import { getInvoiceConfig, enumList } from '@/api/invoice'


export default defineComponent({
    props: {
        data: {
            type: Object,
            required: true
        },
        mallid: {
            type: Number,
            required: true
        }
    },
    name: 'PlatForm5',
    setup(props, context) {
        const formData = ref({
            company: {} as any
        } as any)
        const formDataRef = ref<any>(null)
        const taxControlTypeEnums = ref([])

        const submitForm = (flag) => {
            formDataRef.value.validate((valid: any, fields: any) => {
                // 触发父组件的提交事件
                    context.emit('invoiceCheckHandle', formData.value,valid,flag);
            })

        }

        onMounted(async () => {
            console.log('onMounted', props.data)
            var bte: any = await enumList({ enumName: "BWSHTaxControlTypeEnum" })
            taxControlTypeEnums.value = bte.d.data

            let result: any = await getInvoiceConfig({ ...props.data, mallid: props.mallid })
            if (result.m == 1 && result.d.bizCode) {
                formData.value = result.d.data
            }
            context.emit('invoiceInitHandle', result.d.data,formDataRef.value);
        })

        watch(() => props.data, (newValue) => {
            // 监听实时变化
            // console.log(newValue.platform)
        }, { immediate: true, deep: true });

        return {
            formData,
            submitForm,
            formDataRef,
            taxControlTypeEnums
        };
    },
});
</script>

<style scoped>
.avatar-uploader .avatar {
    width: 178px;
    height: 178px;
    display: block;
}
</style>
<style>
.avatar-uploader .el-upload {
    border: 1px dashed #ccc;
    border-radius: 6px;
    cursor: pointer;
    position: relative;
    overflow: hidden;
    transition: var(--el-transition-duration-fast);
}

.avatar-uploader .el-upload:hover {
    border-color: var(--el-color-primary);
}

.el-icon.avatar-uploader-icon {
    font-size: 28px;
    color: #8c939d;
    width: 178px;
    height: 178px;
    text-align: center;
}
</style>
