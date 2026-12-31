<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>
            <el-form :model="entity" :rules="rules" ref="entity" label-width="100px" class="form">

                <el-form-item label="用户类型" prop="EmployeeType">
                    <el-select v-model="entity.EmployeeType" clearable placeholder="请选择">
                        <el-option :value="1" label="新城员工"></el-option>
                    </el-select>
                </el-form-item>

                <el-form-item label="姓名" prop="UserName">
                    <el-input v-model="entity.UserName" placeholder="请输入姓名"></el-input>
                </el-form-item>
                <el-form-item label="手机号" prop="Mobile">
                    <el-input v-model="entity.Mobile" placeholder="请输入手机号"></el-input>
                </el-form-item>
                <el-form-item label="工号" prop="XXAccount">
                    <el-input v-model="entity.XXAccount" placeholder="请输入工号"></el-input>
                </el-form-item>
                <el-form-item label="标签" prop="Tag">
                    <el-input v-model="entity.Tag" placeholder="请输入标签"></el-input>
                </el-form-item>
                 <el-form-item label="工作地点" prop="WorkPlace">
                    <el-input v-model="entity.WorkPlace" placeholder="请输入工作地点"></el-input>
                </el-form-item>
                 <el-form-item label="所属组织单元" prop="RelatedOrg">
                    <el-input v-model="entity.RelatedOrg" placeholder="请输入所属组织单元"></el-input>
                </el-form-item>
                <el-form-item>
                    <el-button @click="Save" type="primary">提交</el-button>
                    <el-button @click="CancleForm()">取消</el-button>
                </el-form-item>
            </el-form>
        </div>
    </div>
</template>

<script>
import { SaveEmployee, GetEmployee } from "@/api/wuyeu-api";
import { mapGetters } from "vuex";

export default {
    components: {
    },
    data() {
        return {
            rules: {
                UserName: [{ required: true, message: "请输入员工名称", trigger: "blur" }],
                Mobile: [{ required: true, message: "请输入手机号", trigger: "blur" }],
                XXAccount: [{ required: true, message: "请输入工号", trigger: "blur" }],
                EmployeeType:[{ required: true, message: "请选择用户类型", trigger: "blur" }],
                Tag:[{ required: true, message: "请输入标签", trigger: "blur" }],
            },
            entity: {
                UserName: null,
                EmployeeType:1,
                Mobile: null,
                XXAccount: null,
                Tag:null,
                RelatedOrg:null,
                WorkPlace:null
            }
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
        if (this.$route.query.ID) {
            GetEmployee({ ID: this.$route.query.ID }).then(res => {
                this.entity = res.d;
                console.log(this.entity)
            });
        }
    },
    methods: {
        CancleForm() {
            this.$router.go(-1);
        },
        Save() {
            let then = this;
            this.$refs.entity.validate(valid => {
                if (valid) {
                    // 手机号合法性校验
                    var mrule = /^[1]([3-9])[0-9]{9}$/;
                    if (!mrule.test(this.entity.Mobile)) {
                        this.$message({
                            message: "手机号不合法",
                            type: "error",
                            duration: 1500
                        });
                        return;
                    }
                    SaveEmployee(this.entity).then(res => {
                        this.$message.success({
                            message: "保存成功！",
                            onClose: () => {
                                setTimeout(() => {
                                    then.$router.go(-1);
                                }, 100);
                            }
                        });
                    });
                } else {
                    console.log("error submit!!");
                    return false;
                }
            });
        }
    }
};
</script>
<style scoped>
.form {
    margin-left: 60px;
    margin-top: 20px;
    width: 680px;
}

.line {
    position: relative;
}
</style>