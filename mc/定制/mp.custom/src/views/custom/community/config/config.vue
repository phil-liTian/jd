<template>
    <div class="app-container" v-loading="loading">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>
            <div class="mg-con-box" v-if="!loading">
                <el-form ref="ruleForm" :model="formData" label-width="250px">
                    <el-form-item label="频道热力值公式：" prop="TagBanners">
                        单个频道下所有帖的热力值总和
                    </el-form-item>
                    <el-form-item label="塘热力值公式：" prop="TagBanners">
                        塘里所有帖子热力值的总和
                    </el-form-item>
                    <el-form-item label="塘帖热力值公式：" prop="ArticleThermalValue"
                        :rules="[{ validator: validateArticleThermalValue, message: '请填写公式', trigger: 'blur' }]">
                        收藏量&nbsp;&nbsp;X&nbsp;&nbsp;<el-input style="width: 50px" min="0" max="100" type="number" oninput="if(!/^[0-9]+$/.test(value)) value=value.replace(/\D/g,'');if(value>100)value=100;if(value<0)value=null"
                            v-model="formData.ArticleThermalValue.CollectionCount"
                            class="custom-input"></el-input>&nbsp;&nbsp;+&nbsp;&nbsp;
                        点赞量&nbsp;&nbsp;X&nbsp;&nbsp;<el-input style="width: 50px" min="0" max="100" type="number" oninput="if(!/^[0-9]+$/.test(value)) value=value.replace(/\D/g,'');if(value>100)value=100;if(value<0)value=null"
                            v-model="formData.ArticleThermalValue.LikeCount"
                            class="custom-input"></el-input>&nbsp;&nbsp;+&nbsp;&nbsp;
                        阅读量&nbsp;&nbsp;X&nbsp;&nbsp;<el-input style="width: 50px" min="0" max="100" type="number" oninput="if(!/^[0-9]+$/.test(value)) value=value.replace(/\D/g,'');if(value>100)value=100;if(value<0)value=null"
                            v-model="formData.ArticleThermalValue.ReadCount"
                            class="custom-input"></el-input>&nbsp;&nbsp;+&nbsp;&nbsp;
                        评论量&nbsp;&nbsp;X&nbsp;&nbsp;<el-input style="width: 50px" min="0" max="100" type="number" oninput="if(!/^[0-9]+$/.test(value)) value=value.replace(/\D/g,'');if(value>100)value=100;if(value<0)value=null"
                            v-model="formData.ArticleThermalValue.CommentCount"
                            class="custom-input"></el-input>&nbsp;&nbsp;+&nbsp;&nbsp;
                        转发量&nbsp;&nbsp;X&nbsp;&nbsp;<el-input style="width: 50px" min="0" max="100" type="number" oninput="if(!/^[0-9]+$/.test(value)) value=value.replace(/\D/g,'');if(value>100)value=100;if(value<0)value=null"
                            v-model="formData.ArticleThermalValue.ShareCount" class="custom-input"></el-input>
                    </el-form-item>
                    <el-row :span="24">
                        <el-col :span="8">
                            <el-form-item label="活动推荐图：" prop="ActivityPlaceholder.Picture">
                                <custom-upload :height="750" :width="750" :check="false" :ShowSty="{
                                    width: 187,
                                    height: 187
                                }" fKey="Picture" v-model="formData.ActivityPlaceholder"></custom-upload>
                            </el-form-item>
                        </el-col>
                        <el-col :span="13">
                            <el-form-item label="跳转配置：" prop="ActivityPlaceholder.SystemId">
                                <custom-system ref="editActivitySys" :sysId="formData.ActivityPlaceholder.SystemId"
                                    v-model="formData.ActivityPlaceholder.SystemId"></custom-system>
                            </el-form-item>
                        </el-col>
                    </el-row>
                    <el-row :span="24">
                        <el-col :span="8">
                            <el-form-item label="优惠推荐图：" prop="PromotionPlaceholder.Picture">
                                <custom-upload :height="750" :width="750" :check="false" :ShowSty="{
                                    width: 187,
                                    height: 187
                                }" fKey="Picture" v-model="formData.PromotionPlaceholder"></custom-upload>
                            </el-form-item>
                        </el-col>
                        <el-col :span="13">
                            <el-form-item label="跳转配置：" prop="PromotionPlaceholder.SystemId">
                                <custom-system ref="editPromotionSys" :sysId="formData.PromotionPlaceholder.SystemId"
                                    v-model="formData.PromotionPlaceholder.SystemId"></custom-system>
                            </el-form-item>
                        </el-col>
                    </el-row>
                    <el-row :span="24">
                        <el-col :span="8">
                            <el-form-item label="团购推荐图：" prop="TuanPlaceholder.Picture">
                                <custom-upload :height="750" :width="750" :check="false" :ShowSty="{
                                    width: 187,
                                    height: 187
                                }" fKey="Picture" v-model="formData.TuanPlaceholder"></custom-upload>
                            </el-form-item>
                        </el-col>
                        <el-col :span="13">
                            <el-form-item label="跳转配置：" prop="TuanPlaceholder.SystemId">
                                <custom-system ref="editTuanSys" :sysId="formData.TuanPlaceholder.SystemId"
                                    v-model="formData.TuanPlaceholder.SystemId"></custom-system>
                            </el-form-item>
                        </el-col>
                    </el-row>
                    <el-form-item style="margin-top: 20px">
                        <el-button type="primary" @click="submitForm()">保存</el-button>
                        <el-button @click="getConfig()">取消</el-button>
                    </el-form-item>
                </el-form>
            </div>
        </div>
    </div>
</template>
<script>
import { getConfig, updateThermalValue } from "@/api/community-api";
import customUpload from "@/components/customUpload";
import customSystem from "@/components/custom-system";
import { mapGetters } from "vuex";
export default {
    components: { customUpload, customSystem },
    data() {
        return {
            formData: {
                ArticleThermalValue: {
                    CommentCount: "",
                    LikeCount: "",
                    ReadCount: "",
                    CollectionCount: "",
                    ShareCount: ""
                },
                ActivityPlaceholder: {
                    Url: "",
                    Picture: "",
                    SystemId: ""
                },
                PromotionPlaceholder: {
                    Url: "",
                    Picture: "",
                    SystemId: ""
                },
                TuanPlaceholder: {
                    Url: "",
                    Picture: "",
                    SystemId: ""
                },
                SystemId: ""
            },
            loading: true
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
        this.getConfig()
    },
    methods: {
        validateArticleThermalValue(rule, value, callback) {
           if(value.CollectionCount==""||value.LikeCount==""||value.ReadCount==""||value.CollectionCount==""||value.ShareCount==""){
            callback(new Error("请填写公式"));
           }
           callback();
        },
        submitForm() {
            this.$refs["ruleForm"].validate(valid => {
                if (valid) {
                    this.loading = true
                    Promise.all([this.$refs.editActivitySys.getSysfunctionData(),
                    this.$refs.editPromotionSys.getSysfunctionData(), this.$refs.editTuanSys.getSysfunctionData()]).then(res => {
                        if (res[0]) {
                            this.formData.ActivityPlaceholder.SystemId = res[0].SysId
                            this.formData.ActivityPlaceholder.Url = res[0].Url
                        }
                        if (res[1]) {
                            this.formData.PromotionPlaceholder.SystemId = res[1].SysId
                            this.formData.PromotionPlaceholder.Url = res[1].Url
                        }

                        if (res[2]) {
                            this.formData.TuanPlaceholder.SystemId = res[2].SysId
                            this.formData.TuanPlaceholder.Url = res[2].Url
                        }
                        // 提交请求 AddOrEditAccount
                        updateThermalValue({ ...this.formData }).then(response => {
                            if (response.m == 1) {
                                this.$message.success("操作成功");
                                setTimeout(() => {
                                    this.getConfig()
                                }, 2000);
                            } else {
                                this.loading = false
                                this.$message.error(response.e);
                            }
                        });
                    }).catch(err => {

                    })
                } else {
                    console.log("error submit!!");
                    return false;
                }
            });
        },
        getConfig() {
            getConfig({ MallID: this.mallId }).then(res => {
                if (res.m == 1) {
                    if (res.d.bizCode == 1) {
                        if (res.d.data) {
                            var formData = _.cloneDeep(res.d.data);
                            formData.ArticleThermalValue = formData.ArticleThermalValue || {
                                CommentCount: "",
                                LikeCount: "",
                                ReadCount: "",
                                CollectionCount: "",
                                ShareCount: ""
                            }
                            formData.ActivityPlaceholder = formData.ActivityPlaceholder || {
                                Url: "",
                                Picture: "",
                                SystemId: ""
                            }
                            formData.PromotionPlaceholder = formData.PromotionPlaceholder || {
                                Url: "",
                                Picture: "",
                                SystemId: ""
                            }
                            formData.TuanPlaceholder = formData.TuanPlaceholder || {
                                Url: "",
                                Picture: "",
                                SystemId: ""
                            }
                            this.formData = _.cloneDeep(formData)
                        }

                        this.loading = false;
                    } else {
                        this.$message.error(res.d.msg);
                    }
                } else {
                    this.$message.error(res.m);
                }
            });
        }
    },
    watch: {
        isMuti() {
            //单个监控
            this.isShow = false;
            setTimeout(() => {
                this.isShow = true;
            }, 50);
        }
    }
};
</script>
<style scoped>
.custom-input /deep/ .el-input__inner {
    padding: 0 2px;
}
</style>