<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>
            <el-form :model="formData" ref="entity" label-width="120px" class="form">
                <el-row v-for="item in formData.scheduleConfigs" :key="item.cardId">
                    <el-col :span="2">
                        {{ item.cardName }}
                    </el-col>
                    <el-col :span="5">
                        <el-form-item label="门槛值">
                            <el-input placeholder="请输入内容" v-model="item.start" clearable>
                            </el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="5">
                        <el-form-item label="升级值">
                            <el-input placeholder="请输入内容" v-model="item.end" clearable>
                            </el-input>
                        </el-form-item>
                    </el-col>
                </el-row>
                <el-form-item>
                    <el-col :offset="6" :span="11">
                        <el-button type="primary" @click="submitForm">保存</el-button>
                    </el-col>
                </el-form-item>
            </el-form>
        </div>
    </div>
</template>

<script>
import { getcardScheduleConfig, savecardScheduleConfig } from "@/api/wushang";
import { mapGetters } from "vuex";

export default {
    data() {
        return {
            formData: {

            }
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
        this.search();
    },
    methods: {
        submitForm() {
            for (let item of this.formData.scheduleConfigs) {
                if (item.end < item.start) {
                    this.$message.warning(`${item.cardName}等级门槛值不能大于升级值`);
                    return
                }
            }
            savecardScheduleConfig(this.formData).then(res => {
                if (res.d.data) {
                    this.$message.success("保存成功");
                    this.search();
                }
            })
        },
        search() {
            getcardScheduleConfig({}).then(res => {
                this.formData = res.d.data
            })
        }
    }
};
</script>
<style scoped>
.form {
    margin-left: 60px;
    margin-top: 20px;
    width: 1000px;
}

.line {
    position: relative;
}
</style>