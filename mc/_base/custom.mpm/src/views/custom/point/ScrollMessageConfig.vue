<template>
    <div class="app-container" v-loading="loading">
        <div class="mg-box" v-if="!loading">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>
            <div class="mg-con-box">
                <el-form :model="formData" label-width="150px" ref="formData">
                    <el-form-item label="是否开启：" prop="HasShow">
                        <el-switch v-model="formData.HasShow">
                        </el-switch>
                    </el-form-item>
                    <el-form-item label="消息内容：" prop="Message" 
                        :rules="[{ required: true, message: '消息内容', trigger: 'blur' }]"  class="wd-600">
                        <el-input v-model="formData.Message" type="textarea" :rows="3"></el-input>
                    </el-form-item>

                    <el-form-item label="打开内容：" prop="SystemId">
                        <custom-system ref="editSys" :sysId="formData.SystemId" v-model="formData.SystemId">
                        </custom-system>
                    </el-form-item>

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
import QuillEditor from "@/components/QuillEditor";
import customSystem from "@/components/custom-system";
import customUpload from "@/components/customUpload";
import { mapGetters } from "vuex";
import { formatImgUrl } from "@/utils";
import { getScrollMessageConfig, updateScrollMessageConfig } from "@/api/point-api";

export default {
    components: {
        QuillEditor,
        customSystem,
        customUpload
    },
    data() {
        return {
            formData: {
                HasShow: false,
                Message: "",
                Url: "",
                SystemId: ""
            },
            editItemData: {},
            loading: false,
            dialogVisible: false
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
        this.getConfig();
    },
    methods: {
        getConfig() {
            this.loading = true;
            getScrollMessageConfig({ MallID: this.mallId }).then(res => {
                if (res.m == 1) {
                    if (res.d.bizCode == 1) {
                        if (res.d.data) {
                            this.formData = _.cloneDeep(res.d.data);
                        }
                        this.loading = false;
                    } else {
                        this.$message.error(res.d.msg);
                    }
                } else {
                    this.$message.error(res.m);
                }
            });
        },
        async submitForm() {
            var sysData = await this.$refs.editSys.getSysfunctionData();
            this.formData.Url = sysData.Url;
            this.formData.SystemId = sysData.SysId;
            this.MallID=this.mallId;
            this.$refs.formData.validate(async valid => {
                if (valid) {
                    updateScrollMessageConfig(this.formData).then(res => {
                        if (res.m == 1) {
                            if (res.d.bizCode == 1) {
                                this.$message.success("保存成功");
                                this.getConfig();
                            } else {
                                this.$message.error(res.d.msg);
                            }
                        } else {
                            this.$message.error(res.m);
                        }
                    });
                }
            });
        }
    }
};
</script>
<style lang="scss" scoped>

</style>
