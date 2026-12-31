
<template>
    <el-form @submit.native.prevent="submitForm" :model="formData" ref="formDataRef" size="large" clearable
        label-width="200px">
        <el-form-item label="纳税人识别号" prop="salesTaxNo" :rules="{ required: true, message: '请输入纳税人识别号', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.salesTaxNo" placeholder="请输入纳税人识别号"></el-input>
        </el-form-item>
        <el-form-item label="企业名称" prop="salesTaxName" :rules="{ required: true, message: '请输入企业名称', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.salesTaxName" placeholder="请输入企业名称"></el-input>
        </el-form-item>
        <el-form-item label="法人名称" prop="company.legalName"
            :rules="{ required: true, message: '请输入法人名称', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.legalName" placeholder="请输入法人名称"></el-input>
        </el-form-item>
        <el-form-item label="区域选择" prop="company.regionCode" :rules="{ required: true, message: '请选择区域', trigger: 'blur' }">
            <el-select style="width:198px;" v-model="formData.company.regionCode" @change="selectCitys" placeholder="选择省">
                <el-option v-for="item in provinces" :key="item.regionCode" :label="item.areaName"
                    :value="item.regionCode" />
            </el-select>
            &nbsp;
            <el-select style="width:198px;" v-model="formData.company.cityName" placeholder="选择城市">
                <el-option v-for="item in citys" :key="item.areaName" :label="item.areaName" :value="item.areaName" />
            </el-select>
        </el-form-item>

        <el-form-item label="联系人名称" prop="company.linkMan"
            :rules="{ required: true, message: '请输入联系人名称', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.linkMan" placeholder="请输入联系人名称"></el-input>
        </el-form-item>
        <el-form-item label="联系人邮箱" prop="company.linkEmail"
            :rules="{ required: true, message: '请输入联系人邮箱', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.linkEmail" placeholder="请输入联系人邮箱"></el-input>
        </el-form-item>
        <el-form-item label="联系人手机" prop="company.linkMobile"
            :rules="{ required: true, message: '请输入联系人手机', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.linkMobile" placeholder="请输入联系人手机"></el-input>
        </el-form-item>
        <el-form-item label="企业经营地址" prop="company.address"
            :rules="{ required: true, message: '请输入企业经营地址', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.address" placeholder="请输入企业经营地址"></el-input>
        </el-form-item>

        <el-form-item label="税务登记证图片" prop="company.photo"
            :rules="{ required: true, message: '请上传税务登记证图片', trigger: 'blur' }">
            <el-upload :http-request="uploadFile" action="#" class="avatar-uploader" :before-upload="beforeUpload"
                :auto-upload="true" :multiple="false" :show-file-list="false">
                <img v-if="formData.company.photo" :src="formatImgUrl(formData.company.photo, 128, 128)" class="avatar" />
                <el-icon v-else class="avatar-uploader-icon">
                    <Plus />
                </el-icon>
                <template #tip>
                    <div class="el-upload__tip">
                        图片格式为JPG、PNG、JPEG，最大尺寸4096*4096，5M以内
                    </div>
                </template>
            </el-upload>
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
        <el-form-item label="备用字段" prop="invoiceDesc">
            <el-input class="wd-400" v-model="formData.invoiceDesc" placeholder="用于开票时同步传送至开票商"></el-input>
        </el-form-item>

        <el-form-item>
            <el-button type="primary" native-type="submit">保 存</el-button>
        </el-form-item>
    </el-form>
</template>

<script lang="ts">
import { defineComponent, ref, onMounted, watch } from 'vue';
import { getInvoiceConfig, regionList } from '@/api/invoice'
import { formatImgUrl, uploadSuccess,base64Image } from '@/utils/img'
import { ElMessage } from 'element-plus'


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
    name: 'PlatForm2',
    setup(props, context) {
        const formData = ref({
            company: {} as any
        } as any)
        const provinces = ref([] as any)
        const citys = ref([] as any)
        const formDataRef = ref<any>(null)

        const submitForm = (flag) => {
            formDataRef.value.validate((valid: any, fields: any) => {
                if (valid) {
                    // 触发父组件的提交事件
                    base64Image(formatImgUrl(formData.value.company.photo, 128, 128),function(bs)
                    {
                        formData.value.company.PhotoBase64 = bs
                        context.emit('invoiceCheckHandle', formData.value,valid,flag);
                    })
                }
                else{
                    context.emit('invoiceCheckHandle', formData.value,valid,flag);
                }
            })

        }

        let selectCitys = async () => {
            // 父节点
            if (formData.value.company.regionCode) {
                // 换取areacode
                var ps = provinces.value.filter(p => p.regionCode == formData.value.company.regionCode)
                let cis: any = await regionList({ ParentID: ps[0].areaCode })

                if (cis.m == 1 && cis.d.bizCode) {
                    citys.value = cis.d.data
                    // 判断当前选中项(默认取第一个)
                    var selIs = cis.d.data.filter(c => c.areaName == formData.value.company.cityName)
                    if (selIs == null || selIs.length == 0) {
                        formData.value.company.cityName = cis.d.data[0].areaName
                    }
                }
            }
        }

        let beforeUpload = (file) => {
            // 图片格式为JPG、PNG、JPEG，最大尺寸4096*4096，5M以内
            const isLtXM = file.size / (1024 * 1024) < 5; //最大5M
            var type = file.type.split("/")[1];
            var target = type.toUpperCase();
            if (
                target != "JPEG" &&
                target != "JPG" &&
                target != "PNG"
            ) {
                ElMessage({
                            type: 'error',
                            message: "上传图片类型不对!"
                        })
                return false;
            }
            if (!isLtXM) {
                ElMessage({
                            type: 'error',
                            message: "上传图片大小不能超过5M!"
                        })
                return false;
            }
            return true;
        }

        let uploadFile = async (data) => {
            console.log(data);
            var result = await uploadSuccess(data, { size: 5 });
            if (result && result.path) {
                formData.value.company.photo = result.path;
                console.log(formData.value.company)
            }
        }

        onMounted(async () => {
            console.log('onMounted', props.data)
            // 省市区加载
            let pros: any = await regionList({ AreaLevel: 1 })
            if (pros.m == 1 && pros.d.bizCode) {
                provinces.value = pros.d.data
            }

            let result: any = await getInvoiceConfig({ ...props.data, mallid: props.mallid })
            if (result.m == 1 && result.d.bizCode) {
                formData.value = result.d.data
            }
            context.emit('invoiceInitHandle', result.d.data,formDataRef.value);

            await selectCitys()
        })

        watch(() => props.data, (newValue) => {
            // 监听实时变化
            // console.log(newValue.platform)
        }, { immediate: true, deep: true });

        return {
            formData,
            submitForm,
            formDataRef,
            provinces,
            citys,
            selectCitys,
            formatImgUrl,
            beforeUpload,
            uploadFile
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
