<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>
                    <h1>{{ this.$route.meta.title }}</h1>
                </h1>
            </div>

            <div class="mg-con-box">
                <el-form ref="formData" :model="formData" label-width="180px">
                    <el-form-item v-for="item, index in  formData.cradBackGrounds" :key="index" :label="item.cardTitle"
                        prop="photo">
                        <custom-upload :height="177" :width="700" :ShowSty="{
                            width: 360,
                            height: 100
                        }" fKey="cradBackGround" v-model="formData.cradBackGrounds[index]"></custom-upload>
                    </el-form-item>
                    <el-form-item style="margin-top: 20px">
                        <el-button size="medium" type="primary" @click="submitForm()">保存</el-button>
                        <el-button size="medium" @click="$router.go(-1)">取消</el-button>
                    </el-form-item>
                </el-form>
            </div>
        </div>


    </div>
</template>
<script>
import customUpload from "@/components/customUpload";

import { mapGetters } from "vuex";

import {
    CradBackGroundList,
    SaveCradBackGround
} from "@/api/tianhuan-api";

export default {
    components: {
        customUpload
    },
    data() {
        return {
            formData: {
                cradBackGrounds: []
            }
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
        this.lodaData()
    },
    methods: {
        submitForm() {
            console.info(this.formData)
            SaveCradBackGround(this.formData).then(res => {
                if (res.m == 1 && res.d.data) {
                    this.lodaData()
                    this.$message.success("保存成功");
                }

            })
        },
        lodaData() {
            CradBackGroundList({}).then(res => {
                this.formData.cradBackGrounds = res.d.data
            })
        }
    }
};
</script>
<style lang="scss" scoped>
</style>