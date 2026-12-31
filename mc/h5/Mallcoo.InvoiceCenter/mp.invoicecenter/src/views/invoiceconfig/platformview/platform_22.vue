
<template>
    <el-form @submit.native.prevent="submitForm" :model="formData" ref="formDataRef" size="large" clearable
        label-width="200px">
        <el-form-item label="应用账号" prop="account" :rules="{ required: true, message: '请输入应用账号', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.account" placeholder="请输入应用账号"></el-input>
        </el-form-item>
        <el-form-item label="用户密匙" prop="secret" :rules="{ required: true, message: '请输入用户密匙', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.secret" placeholder="请输入用户密匙"></el-input>
        </el-form-item>
        <el-form-item label="应用Token" prop="company.devAppSecret">
            <el-input class="wd-400" v-model="formData.company.devAppSecret"  placeholder="请输入应用Token"></el-input>
        </el-form-item>
        <el-form-item label="销方税号" prop="salesTaxNo" :rules="{ required: true, message: '请输入销方税号', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.salesTaxNo" placeholder="请输入销方税号"></el-input>
        </el-form-item>
        <el-form-item label="销方名称" prop="salesTaxName" :rules="{ required: true, message: '请输入销方名称', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.salesTaxName" placeholder="请输入销方名称"></el-input>
        </el-form-item>
        <el-form-item label="销方地址" prop="company.address" :rules="{ required: true, message: '请输入销方地址', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.address" placeholder="请输入销方地址"></el-input>
        </el-form-item>
        <el-form-item label="销方电话" prop="company.linkMobile"
            :rules="{ required: true, message: '请输入销方电话', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.linkMobile" placeholder="请输入销方电话"></el-input>
        </el-form-item>
        <el-form-item label="销方银行账号及开户行" prop="company.bankNo"
            :rules="{ required: true, message: '请输入销方银行账号及开户行', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.bankNo" placeholder="请输入销方银行账号及开户行"></el-input>
        </el-form-item>
        <el-form-item label="开票人姓名" prop="company.kprName"
            :rules="{ required: true, message: '请输入开票人姓名', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.kprName" placeholder="请输入开票人姓名"></el-input>
        </el-form-item>
        <el-form-item label="收款人姓名" prop="company.skrName">
            <el-input class="wd-400" v-model="formData.company.skrName" placeholder="请输入收款人姓名"></el-input>
        </el-form-item>
        <el-form-item label="复核人姓名" prop="company.fhrName">
            <el-input class="wd-400" v-model="formData.company.fhrName" placeholder="请输入复核人姓名"></el-input>
        </el-form-item>

        <el-form-item label="发票接收方式" prop="company.invoicingTypes"
            :rules="{ required: true, message: '请选择发票接收方式', trigger: 'blur' }">
            <el-checkbox-group v-model="formData.company.invoicingTypes">
                <el-checkbox :label="1">电子普票</el-checkbox>
                <el-checkbox :label="2">增值税电子专用发票</el-checkbox>
            </el-checkbox-group>
        </el-form-item>
        <el-form-item label="特定约束类型" prop="company.photo">
            <el-select v-model="formData.company.photo" :style="{ width: '400px' }" placeholder="请选择特定约束类型">
                <el-option label="正常发票" :value="''"></el-option>
                <el-option label="不动产经营租赁服务" :value="'06'"></el-option>
            </el-select>
        </el-form-item>

        <el-form-item label="优惠政策标识" prop="company.preferentialMark" :rules="{ required: true, message: '请选择是否使用优惠政策', trigger: 'blur' }">
            <el-select v-model="formData.company.preferentialMark" :style="{ width: '400px' }" placeholder="请选择优惠政策标识">
                <el-option label="不使用优惠政策" :value="'0'"></el-option>
                <el-option label="使用优惠政策" :value="'1'"></el-option>
            </el-select>
        </el-form-item>

        <el-form-item v-if="formData.company.preferentialMark == 1" label="优惠政策类型" prop="company.invoiceTerminalCode">
            <el-select v-model="formData.company.invoiceTerminalCode" :style="{ width: '400px' }" placeholder="请选择">
                <el-option value="01" label="简易征收"></el-option>
                <el-option value="02" label="稀土产品"></el-option>
                <el-option value="03" label="免税"></el-option>
                <el-option value="04" label="不征税"></el-option>
                <el-option value="05" label="先征后退"></el-option>
                <el-option value="06" label="100%先征后退"></el-option>
                <el-option value="07" label="50%先征后退"></el-option>
                <el-option value="08" label="按3%简易征收"></el-option>
                <el-option value="09" label="按5%简易征收"></el-option>
                <el-option value="10" label="按5%简易征收减按1.5%计征"></el-option>
                <el-option value="11" label="即征即退30%"></el-option>
                <el-option value="12" label="即征即退50%"></el-option>
                <el-option value="13" label="即征即退70%"></el-option>
                <el-option value="14" label="即征即退100%"></el-option>
                <el-option value="15" label="超税负3%即征即退"></el-option>
                <el-option value="16" label="超税负8%即征即退"></el-option>
                <el-option value="17" label="超税负12%即征即退"></el-option>
                <el-option value="18" label="超税负6%即征即退"></el-option>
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
                    <el-option label="否" value="0"></el-option>
                    <el-option label="是" value="1"></el-option>
                </el-select>
            </el-form-item>
            <el-form-item label="产权证书号" prop="company.linkMan">
                <el-input class="wd-400" v-model="formData.company.linkMan" placeholder="请输入产权证书号"></el-input>
            </el-form-item>
            <el-form-item label="单位" prop="company.linkEmail">
                <el-select v-model="formData.company.linkEmail" :style="{ width: '400px' }" placeholder="请选择单位">
                    <el-option label="平方千米" value="1"></el-option>
                    <el-option label="平方米" value="2"></el-option>
                    <el-option label="公顷" value="3"></el-option>
                    <el-option label="亩" value="4"></el-option>
                    <el-option label="h㎡" value="5"></el-option>
                    <el-option label="k㎡" value="6"></el-option>
                    <el-option label="㎡" value="7"></el-option>
                </el-select>
            </el-form-item>
            <el-form-item label="数量" prop="realPropertyRentInfo.num">
                <el-input class="wd-400" v-model="formData.realPropertyRentInfo.num" placeholder="请输入发票票面展示数量"/>
                <div style="padding-left: 10px;color: #a0a0a0;">注：如配置数量则发票票面 “ 数量”将显示此配置数量，如不填写则由默认为合并开票的订单数</div>
            </el-form-item>
        </div>
        <el-form-item label="分机号" prop="company.regionCode">
            <el-input class="wd-400" v-model="formData.company.regionCode" placeholder="请输入分机号"></el-input>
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
    name: 'PlatForm22',
    setup(props, context) {
        const formData = ref({
            company: {} as any,
            realPropertyRentInfo: {} as any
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
                if (result.d.data.company && result.d.data.company.invoicingTypes == null) {
                    result.d.data.company.invoicingTypes = []
                }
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
