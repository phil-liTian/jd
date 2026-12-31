<template>
    <div class="app-container" v-loading="loading">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>
                    {{ this.pageTitle }}
                </h1>
            </div>

            <div class="mg-con-box">
                <el-form ref="formData" :rules="rules" :model="formData" label-width="180px" v-if="!loading">
                    <el-form-item label="场馆名称：" prop="title" style="width: 700px">
                        <el-input v-model="formData.title" placeholder="例如：老公寄存处" type="text" maxlength="20"
                            show-word-limit></el-input>
                    </el-form-item>
                    <!-- <el-form-item label="场馆副标题：" prop="subTitle" style="width: 700px">
                        <el-input v-model="formData.subTitle" placeholder="场馆副标题" type="text" maxlength="20"
                            show-word-limit></el-input>
                    </el-form-item> -->
                    <el-form-item label="退订时效：" prop="timeLimitNear" style="width: 700px">
                        <el-input type="number" min="0" minlength="1" v-model="formData.timeLimitNear"
                            placeholder="请输入到场时间前多少分钟可退订"></el-input>
                    </el-form-item>
                    <el-form-item label="每半小时消耗积分：" prop="integralRatio" style="width: 700px">
                        <el-input type="number" min="0" minlength="1" v-model="formData.integralRatio"
                            placeholder="请输入每半小时所需积分"></el-input>
                    </el-form-item>
                    <el-form-item label="客服电话：" prop="telephone" style="width: 700px">
                        <el-input v-model="formData.telephone" placeholder="请输入客服电话" type="text" maxlength="20"
                            show-word-limit></el-input>
                    </el-form-item>
                    <el-form-item label="客服手机：" prop="mobile" style="width: 700px">
                        <el-input v-model="formData.mobile" placeholder="请输入客服手机号码" type="text" maxlength="20"
                            show-word-limit></el-input>
                    </el-form-item>
                    <el-form-item label="场馆可预约时间：" prop="startTime">
                        <el-time-select placeholder="起始时间" v-model="formData.startTime" :picker-options="{
                            start: '00:30',
                            step: '00:30',
                            end: '23:30'
                        }">
                        </el-time-select>
                        至
                        <el-time-select placeholder="结束时间" v-model="formData.endTime" :picker-options="{
                            start: '00:30',
                            step: '00:30',
                            end: '23:30',
                            minTime: formData.startTime
                        }">
                        </el-time-select>
                    </el-form-item>
                    <el-form-item label="适用卡级：" prop="mallCardIDs" style="width: 700px">
                        <el-checkbox :indeterminate="isIndeterminate" v-model="checkAll"
                            @change="handleCheckAllChange">全选</el-checkbox>
                        <div style="margin: 15px 0;"></div>
                        <el-checkbox-group v-model="formData.mallCardIDs" @change="handleCheckedMemberCardChange">
                            <el-checkbox v-for="memberCard in memberCardList" :label="memberCard.id" :key="memberCard.id">{{
                                memberCard.title }}</el-checkbox>
                        </el-checkbox-group>
                    </el-form-item>
                    <el-form-item label="列表图：" prop="listImage">
                        <custom-upload :height="320" :width="686" :check="true" :ShowSty="{
                            width: 228,
                            height: 106
                        }" fKey="listImage" v-model="formData"></custom-upload>
                        <!-- <span class="el-upload__tip"
                            style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议上传尺寸为686*320PX的图片</span> -->
                    </el-form-item>

                    <el-form-item label="详情图：" prop="detailImage">
                        <custom-upload :height="350" :width="750" :check="true" :ShowSty="{
                            width: 250,
                            height: 116
                        }" fKey="detailImage" v-model="formData"></custom-upload>
                        <!-- <span class="el-upload__tip"
                            style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议上传尺寸为750*350PX的图片</span> -->
                    </el-form-item>

                    <el-form-item label="场馆描述及使用须知：" prop="description">
                        <quill-editor id="ydg01" ref="text" maxlength="5000" :value="formData.description"
                            v-model="formData.description" class="myQuillEditor wd-700" />
                    </el-form-item>

                    <!-- <el-form-item label="场馆使用须知：" prop="notice">
                        <quill-editor id="ydg01" ref="text" maxlength="5000" :value="formData.notice"
                            v-model="formData.notice" class="myQuillEditor wd-700" />
                    </el-form-item> -->

                    <el-form-item label="权重：" prop="rank">
                        <el-input-number v-model="formData.rank" :min="1" label="请输入权重"></el-input-number>
                    </el-form-item>

                    <el-form-item style="margin-top: 20px">
                        <el-button size="medium" class="wd-80" type="primary" @click="submitForm()">保存</el-button>
                        <el-button size="medium" class="wd-80" @click="$router.go(-1)">取消</el-button>
                    </el-form-item>
                </el-form>
            </div>
        </div>
    </div>
</template>
<script>
import QuillEditor from "@/components/QuillEditor";
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";

import { formatImgUrl } from "@/utils";
import { mapGetters } from "vuex";
import {
    GetMemberCardConfig
} from "@/api/hj-api";

import {
    GetVenueDetail,
    SaveVenueConfig
} from "@/api/ifc-api";

export default {
    components: {
        customUpload,
        QuillEditor,
        customDateTime
    },
    data() {
        return {
            pageTitle: "",
            memberCardList: null,
            checkAll: false,
            isIndeterminate: false,
            formData: {
                id: 0,
                venueNo: "",
                title: "",
                subTitle: null,
                listImage: "",
                detailImage: "",
                detailImages: [],
                description: null,
                notice: null,
                timeLimitNear: null,
                mallCardIDs: [],
                integralRatio: null,
                telephone: "",
                mobile: "",
                startTime: null,
                endTime: null,
                rank: 1
            },
            loading: true,

            rules: {
                 title: [{ required: true, message: "请输入场馆名称", trigger: "blur" }],
                 timeLimitNear: [{ required: true, message: "请输入到场时间前可退订时效", trigger: "blur" }],
                integralRatio: [{ required: true, message: "请输入每半小时所需积分", trigger: "blur" }],
                telephone: [{ required: true, message: "请输入客服电话", trigger: "blur" }],
                startTime: [{ required: true, message: "请输入场馆可预约时间", trigger: "blur" }],
                endTime: [{ required: true, message: "请输入场馆可预约截止时间", trigger: "blur" }],
                listImage: [{ required: true, message: "请上传列表图片", trigger: "blur" }],
                mallCardIDs: [{ required: true, message: "请选择可用卡级", trigger: "blur" }],
                // cardDetail: [{ required: true, message: "请输入详情", trigger: "blur" }],
                // useStartTime: [{ required: true, message: "请选择使用开始时间", trigger: "blur" }],
                // useEndTime: [{ required: true, message: "请选择使用截止时间", trigger: "blur" }],
                // startTime: [{ required: true, message: "请选择购买开始时间", trigger: "blur" }],
                // endTime: [{ required: true, message: "请选择购买截止时间", trigger: "blur" }]
            }
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
        this.formData.id = this.$route.query.id || "0";
        this.pageTitle = this.formData.id > 0 ? "编辑场馆" : "新增场馆";
        document.title = this.pageTitle;
        this.getMemberCardConfig();
        this.getVenueDetail();
    },
    methods: {
        handleCheckAllChange(val) {
            debugger;
            var cardList = [];
            this.memberCardList.forEach(e => cardList.push(e.id));
            this.formData.mallCardIDs = val ? cardList : [];
            this.isIndeterminate = false;
        },
        handleCheckedMemberCardChange(value) {
            debugger;
            let checkedCount = value.length;
            this.checkAll = checkedCount === this.memberCardList.length;
            this.isIndeterminate = checkedCount > 0 && checkedCount < this.memberCardList.length;
        },
        getMemberCardConfig() {
            var self = this;
            GetMemberCardConfig({}).then(response => {
                self.loading = false;
                if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
                    self.memberCardList = response.d.data;
                    let checkedCount = self.formData.mallCardIDs.length;
                    self.checkAll = checkedCount === self.memberCardList.length;
                    self.isIndeterminate = checkedCount > 0 && checkedCount < self.memberCardList.length;
                }
            });
        },
        formatImgUrl(path, width, height) {
            return formatImgUrl(path, width, height);
        },
        getVenueDetail() {
            var self = this;
            if (self.formData.id <= 0) {
                this.loading = false;
                return;
            }
            GetVenueDetail({ id: self.formData.id }).then(response => {
                this.loading = false;
                if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
                    var model = response.d.data;
                    model.detailImage = "";
                    if (response.d.data.detailImages.length > 0) {
                        model.detailImage = response.d.data.detailImages[0];
                    }
                    self.formData = model;

                    let checkedCount = self.formData.mallCardIDs.length;
                    self.checkAll = checkedCount === self.memberCardList.length;
                    self.isIndeterminate = checkedCount > 0 && checkedCount < self.memberCardList.length;
                }
            });
        },

        submitForm() {
            debugger
            this.$refs.formData.validate(valid => {
                if (valid) {

                    if(this.formData.endTime == null){
                        this.$message.error("请输入场馆可预约截止时间");
                        return false;
                    }
                    this.loading = true;
                    this.formData.mallID = this.mallId;
                    if (this.formData.detailImage != null && this.formData.detailImage != "") {
                        this.formData.detailImages = [];
                        this.formData.detailImages.push(this.formData.detailImage);
                    }
                    debugger;
                    SaveVenueConfig(this.formData).then(res => {
                        this.loading = false;
                        if (res.m == 1) {
                            if (res.d.bizCode == 1) {
                                this.$message({
                                    message: "保存成功",
                                    type: "success",
                                    onClose: () => {
                                        this.$router.go(-1);
                                    }
                                });
                            } else {
                                this.$message.error(res.d.msg);
                            }
                        } else {
                            this.$message.error(res.m);
                        }
                    });
                } else {
                    return false;
                }
            });
        }
    }
};
</script>
  
<style lang="scss" scoped></style>