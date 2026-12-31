
<template>
    <el-form @submit.native.prevent="submitForm" :model="formData" ref="formDataRef" size="large" clearable
        label-width="200px">
        <el-form-item label="AppID" prop="account" :rules="{ required: true, message: '请输入AppID', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.account" placeholder="AppID，由平台提供"></el-input>
        </el-form-item>
        <el-form-item label="AppSecret" prop="secret" :rules="{ required: true, message: '请输入AppSecret', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.secret" placeholder="AppSecret，由平台提供"></el-input>
        </el-form-item>
       
        <el-form-item label="销方税号" prop="salesTaxNo" :rules="{ required: true, message: '请输入销方税号', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.salesTaxNo" placeholder="请输入销方税号"></el-input>
        </el-form-item>
        <el-form-item label="销方名称" prop="salesTaxName" :rules="{ required: true, message: '请输入销方名称', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.salesTaxName" placeholder="请输入销方名称"></el-input>
        </el-form-item>
        <el-form-item label="销方地址" prop="company.address">
            <el-input class="wd-400" v-model="formData.company.address" placeholder="请输入销方地址"></el-input>
        </el-form-item>
        <el-form-item label="销方电话" prop="company.linkMobile">
            <el-input class="wd-400" v-model="formData.company.linkMobile" placeholder="请输入销方电话"></el-input>
        </el-form-item>
        <el-form-item label="销方开户银行" prop="company.bankName">
            <el-input class="wd-400" v-model="formData.company.bankName" placeholder="请输入销方开户银行"></el-input>
        </el-form-item>
        <el-form-item label="销方银行账号" prop="company.bankNo">
            <el-input class="wd-400" v-model="formData.company.bankNo" placeholder="请输入销方银行账号"></el-input>
        </el-form-item>
        
        <el-form-item label="发票类型"  prop="company.invoicingTypes" :rules="{ required: true, message: '请选择发票类型', trigger: 'blur' }">
            <el-checkbox-group v-model="formData.company.invoicingTypes">
                <el-checkbox :label="1">增值税电子普票</el-checkbox>
                <el-checkbox :label="2">增值税电子专用发票</el-checkbox>
            </el-checkbox-group>
        </el-form-item>

        <el-form-item label="零税率选择" prop="company.taxDiskNo" :rules="{ required: true, message: '请选择是否使用零税率', trigger: 'blur' }">
            <el-select v-model="formData.company.taxDiskNo" :style="{ width: '400px' }" placeholder="请选择">
                <el-option label="非零税率" :value="'-1'"></el-option>
                <el-option label="出口零税" :value="'0'"></el-option>
                <el-option label="免税" :value="'1'"></el-option>
                <el-option label="不征税" :value="'2'"></el-option>
                <el-option label="普通零税率" :value="'3'"></el-option>
            </el-select>
        </el-form-item>

        <el-form-item label="优惠政策标识" prop="company.preferentialMark" :rules="{ required: true, message: '请选择是否使用优惠政策', trigger: 'blur' }">
            <el-select v-model="formData.company.preferentialMark" :style="{ width: '400px' }" placeholder="请选择优惠政策标识">
                <el-option label="不使用优惠政策" :value="'0'"></el-option>
                <el-option label="使用优惠政策" :value="'1'"></el-option>
            </el-select>
        </el-form-item>

        <el-form-item v-if="formData.company.preferentialMark == 1" label="优惠政策类型" prop="company.taxControlUrl">
            <el-select v-model="formData.company.taxControlUrl" :style="{ width: '400px' }" placeholder="请选择">
                <el-option value="出口零税" label="出口零税"></el-option>
                <el-option value="免税" label="免税"></el-option>
                <el-option value="不征税" label="不征税"></el-option>
                <el-option value="普通零税率" label="普通零税率"></el-option>
            </el-select>
        </el-form-item>

        <el-form-item label="开票人姓名" prop="company.kprName">
            <el-input class="wd-400" v-model="formData.company.kprName" placeholder="请输入开票人姓名"></el-input>
        </el-form-item>

        <el-form-item label="收款人姓名" prop="company.skrName">
            <el-input class="wd-400" v-model="formData.company.skrName" placeholder="请输入收款人姓名"></el-input>
        </el-form-item>

        <el-form-item label="复核人姓名" prop="company.fhrName">
            <el-input class="wd-400" v-model="formData.company.fhrName" placeholder="请输入复核人姓名"></el-input>
        </el-form-item>

        <el-form-item>
            <el-button type="primary" native-type="submit">保 存</el-button>
        </el-form-item>
    </el-form>
</template>

<script lang="ts">
import { defineComponent, ref, onMounted, watch } from 'vue';
import { getInvoiceConfig } from '@/api/invoice'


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
    name: 'PlatForm30',
    setup(props, context) {
        const formData = ref({
            company: {} as any
        } as any)
        const formDataRef = ref<any>(null)

        const submitForm = (flag) => {
            formDataRef.value.validate((valid: any, fields: any) => {
                // 触发父组件的提交事件
                    context.emit('invoiceCheckHandle', formData.value,valid,flag);
            })

        }

        onMounted(async () => {
            console.log('onMounted', props.data)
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
            formDataRef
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
