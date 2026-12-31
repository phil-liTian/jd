<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>

            <customTable ref="customTab" v-model="searchData" downloadUrl="/jm/ExportbonusConvertRecord"
                :SearchFun="searchList">
                <template #SearchContent>
                    <el-form ref="form" label-width="170px" size="large">
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="手机号码">
                                    <el-input v-model="searchData.mobile" filterable clearable autocomplete="off"
                                        placeholder="请输入手机号码"></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="会员卡号">
                                    <el-input v-model="searchData.cardNo" filterable clearable autocomplete="off"
                                        placeholder="请输入会员卡号"></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="操作时间">
                                    <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="begin"
                                        endKey="end"></custom-date-time>

                                </el-form-item>
                            </el-col>
                        </el-row>
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="操作结果">
                                    <el-select v-model="searchData.result" style="width:100%" clearable
                                        placeholder="请选择">
                                        <el-option :key="1" label="成功" :value="1">
                                        </el-option>
                                        <el-option :key="0" label="失败" :value="0">
                                        </el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                        </el-row>
                    </el-form>
                </template>

                <template #ActionBtn>
                    <el-button v-if="checkPermission('JM_JBConfig')" plain size="small" @click="showEdit = true"
                        type="primary">编辑配置</el-button>
                </template>

                <template #TableContent>
                    <el-table-column prop="mallName" label="商场名称"></el-table-column>
                    <el-table-column prop="id" width="100" label="ID"></el-table-column>
                    <el-table-column prop="cardNo" label="会员卡号">

                    </el-table-column>
                    <el-table-column prop="mobile" label="手机号码"></el-table-column>
                    <el-table-column prop="createTime" label="操作时间">

                    </el-table-column>
                    <el-table-column prop="operateResult" label="操作结果">
                        <template slot-scope="{ row }">
                            <span> {{ row.operateResult ? "成功" : "失败" }} </span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="remark" label="备注">
                    </el-table-column>
                </template>
            </customTable>
            <el-dialog title="积分转金贝配置" width="50%" @open="ActivationTimeOpen" :visible.sync="showEdit">
                <el-form label-position="right" label-width="200px" :model="formData">
                    <el-form-item label="积分转金贝激活icon图片">
                        <customUpload :Iconfontsize="48" :width="160" :height="160" :ShowSty="{ width: 90, height: 90 }"
                            checkTip="请上传160px*160px,大小在500KB以内的图片" :tipwidth="'50%'" fKey="icon" v-model="formData">
                        </customUpload>
                    </el-form-item>
                    <el-form-item label="积分转金贝页面背景图">
                        <customUpload :Iconfontsize="48" :customOnload="backgruondLoad"
                            :ShowSty="{ width: 125, height: 200 }" checkTip="请上传750px*(1192px~1624px),大小在4M以内的图片建议纯色底"
                            :tipwidth="'70%'" fKey="backGroundImg" v-model="formData">
                        </customUpload>
                    </el-form-item>
                    <el-form-item label="积分转金贝按钮显示截止日期">
                        <el-date-picker :style="{ width: '140px' }" value-format="yyyy-MM-dd HH:mm:ss"
                            v-model="formData.activationTime" type="date" placeholder="选择日期时间">
                        </el-date-picker>
                        <span class="tipmsg">
                            若配置为2022-12-31，则第二天零点2023-01-01 00:00:00首页将不会出现激活按钮。
                        </span>
                    </el-form-item>
                </el-form>

                <div slot="footer" class="dialog-footer">
                    <el-button @click="showEdit = false">取 消</el-button>
                    <el-button type="primary" @click="Saveconfig">确 定</el-button>
                </div>
            </el-dialog>
        </div>
    </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";

import { mapGetters } from "vuex";
import { getActivationTime, saveActivationTime, bonusConvertRecord } from "@/api/jm-api";


export default {
    components: {
        customTable,
        customDateTime,
        customUpload,
    },
    data() {
        return {
            formData: {
                activationTime: "",
                icon: null,
                backGroundImg: null
            },
            searchData: {
                medalId: null,
                name_en: null
            },
            showEdit: false
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        searchList: bonusConvertRecord,
        Saveconfig() {
            saveActivationTime(this.formData).then(res => {
                if (res.d.data) {
                    this.showEdit = false;
                    this.$message({
                        message: "保存成功",
                        type: "success"
                    });
                }
            });
        },
        ActivationTimeOpen() {
            getActivationTime({}).then(res => {
                if (res.d.data) {
                    this.formData = res.d.data
                } else {
                    this.formData = {
                        activationTime: "",
                        icon: null,
                        backGroundImg: null
                    }
                }
            })
        },
        backgruondLoad(img, resolve) {
            if (img.width != 750) {
                resolve(`上传的图片宽度必须是750`);
            }
            if (img.height < 1192 || img.height > 1624) {
                resolve(`上传的图片高度必须是大于1192且小于1624`);
            }
            resolve(true)

        }
    }
}
</script>
<style lang="scss" scoped>
.tipmsg {
    font-size: 10px;
    color: #909399;
}
</style>
