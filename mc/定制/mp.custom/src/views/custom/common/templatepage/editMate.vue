<template>
    <el-dialog @open="MateDataOpen" :close-on-click-modal="false" title="编辑属性" append-to-body width="600px"
        :visible.sync="show">
        <el-form :model="mateData" ref="mateData" label-width="100px" class="mateData">
            <el-form-item label="属性英文名">
                <el-tooltip class="item" effect="dark" content="属性英文名为该属性的唯一标识，同一元素请勿使用相同的英文名" placement="top">
                    <el-input v-if="checkPermission('CustomPageUpdate')" v-model="mateData.en_name" filterable clearable
                        autocomplete="off" placeholder="请输入属性英文名称">
                    </el-input>
                    <span v-else>{{ mateData.en_name }}</span>
                </el-tooltip>
            </el-form-item>
            <el-form-item label="属性名">
                <el-input v-model="mateData.name" filterable clearable autocomplete="off" placeholder="请输入属性名称">
                </el-input>
            </el-form-item>
            <el-form-item label="类型">
                <el-select @change="typeChange" :style="{ width: '100%' }" v-model="mateData.type" filterable
                    placeholder="请选择">
                    <el-option v-for="item in mateDataType" :key="item.txt" :label="item.txt" :value="item.val">
                    </el-option>
                </el-select>
            </el-form-item>
            <el-form-item label="值">
                <el-input v-if="mateData.type === 1" v-model="mateData.value" filterable clearable autocomplete="off"
                    placeholder="请输入属性值">
                </el-input>
                <el-input v-if="mateData.type === 2" type="textarea" :rows="3" v-model="mateData.value" filterable
                    clearable autocomplete="off" placeholder="请输入属性值">
                </el-input>
                <el-date-picker v-if="mateData.type === 3" value-format="yyyy-MM-dd HH:mm:ss"
                    format="yyyy-MM-dd HH:mm:ss" v-model="mateData.value" type="datetime" placeholder="选择日期时间"
                    align="right" :picker-options="pickerOptions">
                </el-date-picker>
                <div v-if="mateData.type === 4">
                    <customUpload :Iconfontsize="48" :customOnload="customOnload" :ShowSty="mateImgSty" :check="false"
                        fKey="value" v-model="mateData">
                    </customUpload>
                </div>
                <el-color-picker v-if="mateData.type === 5" v-model="mateData.value" show-alpha>
                </el-color-picker>
            </el-form-item>
            <el-form-item label="属性说明">
                <el-input v-if="checkPermission('CustomPageUpdate')" type="textarea" :rows="3"
                    v-model="mateData.explain" filterable clearable autocomplete="off" placeholder="请输入属性说明">
                </el-input>
                <span v-else>{{ mateData.explain }}</span>
            </el-form-item>
        </el-form>
        <div slot="footer" class="dialog-footer">
            <el-button @click="$emit('cancel')">取 消</el-button>
            <el-button type="primary" @click="MateDataOk">确 定</el-button>
        </div>
    </el-dialog>
</template>
<script>
import customUpload from "@/components/customUpload";
export default {
    components: {
        customUpload
        // customDateTime
    },
    props: {
        mateData: {
            type: Object
        },
        show: {
            type: Boolean,
            default: false
        }
    },
    data() {
        return {
            mateDataType: [
                {
                    txt: "文本框",
                    val: 1
                },
                {
                    txt: "多行文本",
                    val: 2
                },
                {
                    txt: "时间",
                    val: 3
                },
                {
                    txt: "图片",
                    val: 4
                },
                {
                    txt: "颜色",
                    val: 5
                }
            ],
            pickerOptions: {
                shortcuts: [{
                    text: '今天',
                    onClick(picker) {
                        picker.$emit('pick', new Date());
                    }
                }, {
                    text: '昨天',
                    onClick(picker) {
                        const date = new Date();
                        date.setTime(date.getTime() - 3600 * 1000 * 24);
                        picker.$emit('pick', date);
                    }
                }, {
                    text: '一周前',
                    onClick(picker) {
                        const date = new Date();
                        date.setTime(date.getTime() - 3600 * 1000 * 24 * 7);
                        picker.$emit('pick', date);
                    }
                }]
            },
        }
    },
    methods: {
        MateDataOpen() {
            this.mateImgSty = { width: 400, height: 200 }
        },
        MateDataOk() {
            let temp = { ...this.mateData }
            this.$emit("MateDataOk", temp)
        },
        typeChange() {
            this.mateData.value = null
        },

        customOnload(img, resolve) {
            if (img.width < this.mateImgSty.width) {
                this.mateImgSty.width = img.width
            }
            if (img.height < this.mateImgSty.height) {
                this.mateImgSty.height = img.height
            }
            resolve(true)
        }
    }

}
</script>