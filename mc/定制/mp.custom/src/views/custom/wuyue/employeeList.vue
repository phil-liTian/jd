<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>
            <customTable ref="customTab" v-model="searchData" :SearchFun="EmployeeList">
                <template #SearchContent>
                    <el-form ref="form" label-width="170px" size="large">
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="姓名" prop="UserName">
                                    <el-input v-model="searchData.UserName" autocomplete="off"></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="手机号" prop="Mobile">
                                    <el-input v-model="searchData.Mobile" autocomplete="off"></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="工号" prop="XXAccount">
                                    <el-input v-model="searchData.XXAccount" autocomplete="off"></el-input>
                                </el-form-item>
                            </el-col>
                        </el-row>
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="标签名称" prop="Tag">
                                    <el-input v-model="searchData.Tag" autocomplete="off"></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="用户类型" prop="EmployeeType">
                                    <el-select  v-model="searchData.EmployeeType" clearable
                                        placeholder="全部">
                                        <el-option   :value="1" label="新城员工"></el-option>
                                        <!-- <el-option   :value="2" label="影院员工"></el-option> -->
                                    </el-select>
                                </el-form-item>
                            </el-col>
                        </el-row>
                    </el-form>
                </template>
                <template #ActionBtn>
                    <el-button plain icon="el-icon-plus" size="small" @click="editEmployee" type="primary">新增员工
                    </el-button>
                    <el-upload style="display: inline-block; margin-left: 10px; margin-right: 10px"
                        :action="uploadUrl + '?employeeType=1'" :on-success="excelSucc" :show-file-list="false">
                        <el-button plain icon="el-icon-top" size="small" type="primary">导入新城员工</el-button>
                    </el-upload>
                    <el-button plain icon="el-icon-bottom" size="small" type="primary"><a
                            href="https://oss.mallcoo.cn/public/737c5982-0a81-43bf-ac54-1ccad70f2c29.xlsx?alias=%e6%96%b0%e5%9f%8e%e5%91%98%e5%b7%a5%e5%af%bc%e5%85%a5%e6%a8%a1%e6%9d%bf.xlsx">下载模板</a>
                    </el-button>
                </template>
                <template #TableContent>
                    <el-table-column prop="UserName" label="姓名"></el-table-column>
                    <el-table-column prop="Mobile" label="手机号"></el-table-column>
                    <el-table-column prop="XXAccount" label="工号"></el-table-column>
                    <el-table-column prop="Tag" label="标签"></el-table-column>
                    <el-table-column prop="RelatedOrg" label="所属组织单元"></el-table-column>
                    <el-table-column prop="WorkPlace" label="工作地点"></el-table-column>
                    <el-table-column prop="Updator" label="更新人"></el-table-column>
                    <el-table-column prop="UpdateTime" label="更新时间"></el-table-column>
                    <el-table-column prop="operation" label="操作">
                        <template slot-scope="{ row }">
                            <el-button type="text" size="small" @click="editEmployee(row)">编辑</el-button>
                            <el-button type="text" size="small" @click="del(row)">删除</el-button>
                        </template>
                    </el-table-column>
                </template>
            </customTable>
        </div>
    </div>
</template>

<script>
import customTable from "@/components/customTable";

import { EmployeeList, ChangeMemberRightStatus, DelEmployee } from "@/api/wuyeu-api";
import { AuthBasegetCardsByMallid } from "@/api/custom";
import { mapGetters } from "vuex";
export default {
    components: {
        customTable
    },
    data() {
        return {
            CardList: [],
            searchData: {
                Mobile: null,
                UserName: null,
                XXAccount: "",
                EmployeeType:null,
                Tag:""
            },
            Status: {
                0: "禁用",
                1: "启用"
            }
        };
    },
    computed: {
        ...mapGetters(["mallId"]),
        uploadUrl() {
            return process.env.VUE_APP_Custom + "/WuYueEmployee/ImportEmployee";
        }
    },
    methods: {
        EmployeeList: EmployeeList,
        excelSucc(res, file, fileList) {
            if (res.d) {
                this.$message.success("导入成功");
                this.$refs.customTab.getList();
            } else {
                this.$message.warning(res.e);
            }
        },
        del(row) {
            let then = this;
            then
                .$confirm("是否删除该用户?", "提示", {
                    confirmButtonText: "确定",
                    cancelButtonText: "取消",
                    type: "warning"
                })
                .then(() => {
                    DelEmployee({ ID: row.ID }).then(res => {
                        if (res.d) {
                            this.$refs.customTab.getList();
                        }
                    });
                })
                .catch(() => { });
        },
        editEmployee(row) {
            if (row) {
                this.$router.push({ name: "employeeEdit", query: { mallid: this.mallId, ID: row.ID } });
            } else {
                this.$router.push({ name: "employeeEdit", query: { mallid: this.mallId } });
            }
        },
        changestatus(row, status) {
            ChangeMemberRightStatus({ ID: row.ID, Status: status }).then(res => {
                if (res.d) {
                    this.$refs.customTab.getList();
                }
            });
        }
    },
    mounted() {
        AuthBasegetCardsByMallid({}).then(res => {
            this.CardList = res.d;
        });
    }
};
</script>
<style scoped>
.addModel,
.GatherConfig {
    width: 60%;
}

.status {
    font-size: 28px;
    position: relative;
    top: 5px;
}

.status1 {
    color: green;
}

.status0 {
    color: red;
}
</style>
