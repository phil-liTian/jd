
<template>
    <el-form @submit.native.prevent="submitForm" :model="formData" ref="formDataRef" size="large" clearable
        label-width="200px">
        <el-form-item label="企业应用标识" prop="account" :rules="{ required: true, message: '请输入企业应用标识', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.account" placeholder="请输入企业应用标识"></el-input>
        </el-form-item>
        <el-form-item label="开票终端代码" prop="company.deviceNo"
            :rules="{ required: true, message: '请输入开票终端代码', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.deviceNo" placeholder="请输入开票终端代码"></el-input>
        </el-form-item>
        <el-form-item label="纳税人识别号" prop="salesTaxNo" :rules="{ required: true, message: '请输入纳税人识别号', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.salesTaxNo" placeholder="请输入纳税人识别号"></el-input>
        </el-form-item>
        <el-form-item label="销方名称" prop="salesTaxName" :rules="{ required: true, message: '请输入销方名称', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.salesTaxName" placeholder="请输入销方名称"></el-input>
        </el-form-item>
        <el-form-item label="开票人编号" prop="company.regionCode"
            :rules="{ required: true, message: '请输入开票人编号', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.regionCode" placeholder="请输入开票人编号"></el-input>
        </el-form-item>
        <el-form-item label="销方地址" prop="company.address" :rules="{ required: true, message: '请输入销方地址', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.address" placeholder="请输入销方地址"></el-input>
        </el-form-item>
        <el-form-item label="销方电话" prop="company.linkMobile"
            :rules="{ required: true, message: '请输入销方电话', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.linkMobile" placeholder="请输入销方电话"></el-input>
        </el-form-item>
        <el-form-item label="销方银行及账号" prop="company.bankNo">
            <el-input class="wd-400" v-model="formData.company.bankNo" placeholder="请输入销方银行账号"></el-input>
        </el-form-item>

        <el-form-item label="优惠政策标识" prop="company.taxDiskNo"
            :rules="{ required: true, message: '请选择优惠政策标识', trigger: 'blur' }">
            <el-select v-model="formData.company.taxDiskNo" :style="{ width: '400px' }" placeholder="请选择优惠政策标识">
                <el-option label="不使用" value="1"></el-option>
                <el-option label="使用优惠政策" value="0"></el-option>
            </el-select>
        </el-form-item>

        <el-form-item v-if="formData.company.taxDiskNo == 0" label="增值税特殊管理" prop="company.invoiceTerminalCode">
            <el-select v-model="formData.company.invoiceTerminalCode" :style="{ width: '400px' }" placeholder="请选择">
                <el-option label="免税" value="免税"></el-option>
                <el-option label="100%先征后退" value="100%先征后退"></el-option>
                <el-option label="50%先征后退" value="50%先征后退"></el-option>
                <el-option label="不征税" value="不征税"></el-option>
                <el-option label="先征后退" value="先征后退"></el-option>
                <el-option label="即征即退100%" value="即征即退100%"></el-option>
                <el-option label="即征即退30%" value="即征即退30%"></el-option>
                <el-option label="即征即退50%" value="即征即退50%"></el-option>
                <el-option label="即征即退70%" value="即征即退70%"></el-option>
                <el-option label="按3%易征收" value="按3%易征收"></el-option>
                <el-option label="按5%简易征收" value="按5%简易征收"></el-option>
                <el-option label="按5%简易征收减按1.5%计征" value="按5%简易征收减按1.5%计征"></el-option>
                <el-option label="稀土产品" value="稀土产品"></el-option>
                <el-option label="简易征收" value="简易征收"></el-option>
                <el-option label="超税负12%即征即退" value="超税负12%即征即退"></el-option>
                <el-option label="超税负3%即征即退" value="超税负3%即征即退"></el-option>
                <el-option label="超税负6%即征即退" value="超税负6%即征即退"></el-option>
                <el-option label="超税负8%即征即退" value="超税负8%即征即退"></el-option>
            </el-select>
        </el-form-item>

        <el-form-item label="特定约束类型" prop="company.photo">
            <el-select v-model="formData.company.photo" :style="{ width: '400px' }" placeholder="请选择特定约束类型">
                <el-option label="正常发票" :value="'00'"></el-option>
                <el-option label="不动产经营租赁服务" :value="'06'"></el-option>
            </el-select>
        </el-form-item>
        <div v-if="formData.company.photo == '06'">
            <el-form-item label="不动产地址" prop="company.devAppKey">
                <el-input class="wd-400" v-model="formData.company.devAppKey" placeholder="请输入不动产地址"></el-input>
            </el-form-item>
            <el-form-item label="不动产详细地址" prop="company.legalName">
                <el-input class="wd-400" v-model="formData.company.legalName" placeholder="请输入不动产详细地址"></el-input>
            </el-form-item>
            <el-form-item label="跨地市标识" prop="company.cityName">
                <el-select v-model="formData.company.cityName" :style="{ width: '400px' }" placeholder="请选择跨地市标识">
                    <el-option label="否" :value="'N'"></el-option>
                    <el-option label="是" :value="'Y'"></el-option>
                </el-select>
            </el-form-item>
            <el-form-item label="产权证书号" prop="company.linkMan">
                <el-input class="wd-400" v-model="formData.company.linkMan" placeholder="请输入产权证书号"></el-input>
            </el-form-item>
            <el-form-item label="单位" prop="company.linkEmail">
                <el-select v-model="formData.company.linkEmail" :style="{ width: '400px' }" placeholder="请选择单位">
                    <el-option label="平方千米" :value="'平方千米'"></el-option>
                    <el-option label="平方米" :value="'平方米'"></el-option>
                    <el-option label="公顷" :value="'公顷'"></el-option>
                    <el-option label="亩" :value="'亩'"></el-option>
                    <el-option label="h㎡" :value="'h㎡'"></el-option>
                    <el-option label="k㎡" :value="'k㎡'"></el-option>
                    <el-option label="㎡" :value="'㎡'"></el-option>
                </el-select>
            </el-form-item>
        </div>

        <el-form-item>
            <el-button type="primary" native-type="submit">验证账号</el-button>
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
    name: 'PlatForm19',
    setup(props, context) {
        const formData = ref({
            company: { photo: '' } as any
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
