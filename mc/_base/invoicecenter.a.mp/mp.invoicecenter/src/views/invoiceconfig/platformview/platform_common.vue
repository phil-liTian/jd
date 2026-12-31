<template>
    <el-form @submit.native.prevent="submitForm" :model="formData" ref="formDataRef" size="large" clearable
        label-width="200px">

        <div v-for="(field,index) in fields" :key="index">
            <div v-if="!field.hasRelatedField || (field.hasRelatedField&&formData[field.relatedField.name]==field.relatedField.value)">
            <el-form-item :label="field.fieldName"  v-if="field.fieldType==1" :prop="field.fieldCode" 
                :rules="{ required: field.must, message: field.placeHolder, trigger: 'blur' }">
                <el-input class="wd-400" v-model="formData[field.fieldCode]" :placeholder="field.placeHolder"></el-input>
                <div style="padding-left: 10px;color: #a0a0a0;" v-if="field.hasNote">注：{{field.note}}</div>
            </el-form-item>

            <el-form-item :label="field.fieldName"  v-else :prop="field.fieldCode" :rules="{ required: field.must, message: field.placeHolder, trigger: 'blur' }">
                <el-select :multiple="field.supportMutiSelect" v-model="formData[field.fieldCode]" :style="{ width: '400px' }" :placeholder="field.placeHolder">
                    <el-option v-for="(item,opti) in field.defOpts" :key="opti" :label="item.name" :value="item.value"></el-option>
                </el-select>
                <div style="padding-left: 10px;color: #a0a0a0;" v-if="field.hasNote">注：{{field.note}}</div>
            </el-form-item>
            </div>
        </div>

        <el-form-item>
            <el-button type="primary" native-type="submit">保 存</el-button>
        </el-form-item>
    </el-form>
</template>

<script lang="ts">
import { defineComponent, ref, onMounted, watch } from 'vue';
import { getInvoiceConfig } from '@/api/invoice'
import { getMallInvoiceFieldSetList } from '@/api/basicdata'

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
    name: 'PlatFormCommon',
    setup(props, context) {
        const formData = ref({
        } as any)

        const fields  = ref({} as any)
        const formDataRef = ref<any>(null)

        const submitForm = (flag) => {
            formDataRef.value.validate((valid: any, fields: any) => {
                // 触发父组件的提交事件
                context.emit('invoiceCheckHandle', flattenObject(formData.value), valid, flag);
            })

        }

        let flattenObject = (dotNotationObj) => {
            const nestedObject = {};
            for (const key in dotNotationObj) {
                if (dotNotationObj.hasOwnProperty(key)) {
                    const keys = key.split('.');
                    let currentObj = nestedObject;

                    // 遍历所有键，除了最后一个
                    for (let i = 0; i < keys.length - 1; i++) {
                        const k = keys[i];
                        if (!currentObj[k]) {
                            currentObj[k] = {};
                        }
                        currentObj = currentObj[k];
                    }

                    // 最后一个键是属性名，直接设置在当前对象上
                    currentObj[keys[keys.length - 1]] = dotNotationObj[key];
                }
            }
            return nestedObject;
        }

        let getFields = async () => {
            let res: any = await getMallInvoiceFieldSetList({ pageIndex: 1, pageSize: 100 })
            fields.value = res?.d?.data?.data
            // 重置 formData
            if(fields.value)
            {
                var formDatas = {}
                fields.value.forEach(item => {
                    formDatas[item.fieldCode]=item.defVal
                })
                formData.value = formDatas
            }
        }

        let nestedObjectToDotNotation = (nestedObj)=>{
            const flatObj = {};
            function convert(obj, parentKey = '') {
                for (const key in obj) {
                    if (obj.hasOwnProperty(key)) {
                        const newKey = parentKey ? `${parentKey}.${key}` : key;
                        if (typeof obj[key] === 'object' && obj[key] !== null && !Array.isArray(obj[key])) {
                        // 如果值是一个对象，递归调用函数
                        convert(obj[key], newKey);
                        }
                        else if(Array.isArray(obj[key])){
                            flatObj[newKey] = obj[key].map(number => number.toString());
                            console.log(flatObj[newKey])
                        }
                        else {
                        // 否则，创建一个新的扁平属性
                        flatObj[newKey] = obj[key];
                        }
                    }
                }
            }
            convert(nestedObj);
            return flatObj;
        }

        onMounted(async () => {
            await getFields();
            let result: any = await getInvoiceConfig({ ...props.data, mallid: props.mallid })
            if (result.m == 1 && result.d.bizCode) {
                // 解析配置字段与数据库保存字段的映射关系
                formData.value = nestedObjectToDotNotation(result.d.data)
            }
            console.log(formData.value)
            context.emit('invoiceInitHandle', result.d.data, formDataRef.value);
        })

        watch(() => props.data, (newValue, oldValue) => {
            // 监听实时变化

        }, { immediate: true, deep: true });

        return {
            formData,
            submitForm,
            formDataRef,
            fields
        };
    },
});
</script>
