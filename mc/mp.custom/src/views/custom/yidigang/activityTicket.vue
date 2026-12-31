<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>

            <customTable ref="customTab" v-model="searchData" :SearchFun="getActivityTicketList" :ResetFun="resetFun">
                <template #SearchContent>
                    <el-form ref="form" label-width="170px" size="large">
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="活动ID：" prop="activityID">
                                    <el-input placeholder="活动ID" v-model="searchData.activityID" clearable></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="活动名称：" prop="activityName">
                                    <el-input placeholder="活动名称" v-model="searchData.activityName" clearable></el-input>
                                </el-form-item>
                            </el-col>
                        </el-row>
                    </el-form>
                </template>

                <template #ActionBtn>
                    <el-button plain size="small" @click="addActivityConfig()" type="primary">新增活动配置</el-button>
                </template>

                <template #TableContent>
                    <el-table-column prop="id" width="150" label="ID"></el-table-column>

                    <el-table-column prop="ticketEventID" label="售票活动ID"></el-table-column>
                    <el-table-column prop="ticketEventTitle" label="售票活动名称"></el-table-column>

                    <el-table-column prop="ticketEventStartTime" label="售票活动时间">
                        <template slot-scope="{ row }">
                            <span>{{ row.ticketEventStartTime }}<br />{{ row.ticketEventEndTime }}</span>
                        </template>
                    </el-table-column>

                    <!-- <el-table-column prop="bonus" label="购票送积分"></el-table-column> -->

                    <el-table-column prop="shopCode" label="商户自定义编号"></el-table-column>

                    <el-table-column prop="signEventID" label="报名活动ID"></el-table-column>
                    <el-table-column prop="signEventTitle" label="报名活动名称"></el-table-column>

                    <el-table-column prop="signEventStartTime" label="报名活动时间">
                        <template slot-scope="{ row }">
                            <span>{{ row.signEventStartTime }}<br />{{ row.signEventEndTime }}</span>
                        </template>
                    </el-table-column>

                    <el-table-column prop="createTimeStr" width="160" label="最新操作人">
                        <template slot-scope="{ row }">
                            <span>{{ row.updator }},<br />{{ row.updateTime }}</span>
                        </template>
                    </el-table-column>

                    <el-table-column prop="operation" width="200" label="操作">
                        <template slot-scope="{ row }">
                            <el-button type="text" size="small" @click=" editActivityConfig(row)">编辑
                            </el-button>

                            <el-button type="text" size="small" @click="delConfig(row.id)">删除
                            </el-button>

                        </template>
                    </el-table-column>
                </template>
            </customTable>
        </div>

        <el-dialog :visible.sync="dialogEditConfigVisible" title="编辑售票活动配置" v-if="dialogEditConfigVisible">
            <el-form :model="editConfigModel" v-loading="confirmEditItemLoading" label-position="right" label-width="180px"
                ref="editConfigModel" :rules="editItemRules">

                <el-form-item label="售票活动：" prop="" label-width="170px" style="width: 85%">
                    <el-button size="small" type="primary" plain @click="showSelectActivityDialog(1)">选择活动</el-button>
                </el-form-item>

                <el-form-item label="售票活动ID：" prop="ticketEventID" label-width="170px" style="width: 85%">
                    <el-input type="text" disabled v-model="editConfigModel.ticketEventID" placeholder="售票活动ID"></el-input>
                </el-form-item>

                <el-form-item label="售票活动名称：" prop="ticketEventTitle" label-width="170px" style="width: 85%">
                    <el-input type="text" disabled v-model="editConfigModel.ticketEventTitle" placeholder="售票活动名称"></el-input>
                </el-form-item>

                <!-- <el-form-item label="购票奖励积分：" prop="bonus" label-width="170px" style="width: 85%">
                    <el-input type="text" v-model="editConfigModel.bonus" placeholder="购票奖励积分"></el-input>
                </el-form-item> -->

                <el-form-item label="商户自定义编号：" prop="shopCode" label-width="170px" style="width: 85%">
                    <el-input type="text" v-model="editConfigModel.shopCode" placeholder="商户自定义编号"></el-input>
                </el-form-item>

                <el-form-item label="报名活动：" prop="" label-width="170px" style="width: 85%">
                    <el-button size="small" type="primary" plain @click="showSelectActivityDialog(2)">选择活动</el-button>
                </el-form-item>

                
                <el-form-item label="报名活动ID：" prop="signEventID" label-width="170px" style="width: 85%">
                    <el-input type="text" disabled v-model="editConfigModel.signEventID" placeholder="报名活动ID"></el-input>
                </el-form-item>

                <el-form-item label="报名活动名称：" prop="signEventTitle" label-width="170px" style="width: 85%">
                    <el-input type="text" disabled v-model="editConfigModel.signEventTitle" placeholder="报名活动名称"></el-input>
                </el-form-item>

                <el-form-item>
                    <el-button type="primary" size="small" @click="saveEdit()">保存</el-button>
                    <el-button size="small" @click="cancelEdit()">取消</el-button>
                </el-form-item>
            </el-form>
        </el-dialog>


        <select-activity :visible="showSelectActivity" v-if="showSelectActivity" @SelectRow="doSelectActivity"
            @Close="showSelectActivity = false"></select-activity>



    </div>
</template>
    
    
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import SelectActivity from "@/components/SelectActivity";
import moment from "moment";

import { mapGetters } from "vuex";
import { GetActivityTicketList, GetActivityTicketConfig, SaveActivityTicketConfig, DeleteActivityTicketConfig } from "@/api/yidigang-api";

export default {
    components: {
        customTable,
        SelectActivity,
        customDateTime
    },
    data() {
        return {
            searchData: {
                activityID: "",
                activityName: ""
            },
            dialogEditConfigVisible: false,
            confirmEditItemLoading: false,
            showSelectActivity: false,
            activityType: 0,
            editConfigModel: {
                id: 0,
                ticketEventID: "",
                ticketEventTitle: "",
                ticketEventStartTime: "",
                ticketEventEndTime: "",
                signEventID: "",
                signEventTitle: "",
                signEventStartTime: "",
                signEventEndTime: "",
                bonus: "",
                shopCode:""
            },
            editItemRules: {
                ticketEventID: [{ required: true, message: "请选择售票活动", trigger: "blur" }],
                // shopCode: [{ required: true, message: "请输入虚拟商户外部编号", trigger: "blur" }],
                // signEventID: [{ required: true, message: "请选择报名活动", trigger: "blur" }]
            },
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {

    },
    methods: {
        getActivityTicketList: GetActivityTicketList,
        addActivityConfig() {
            this.editConfigModel = {
                id: 0,
                ticketEventID: "",
                ticketEventTitle: "",
                ticketEventStartTime: "",
                ticketEventEndTime: "",
                signEventID: "",
                signEventTitle: "",
                signEventStartTime: "",
                signEventEndTime: "",
                bonus: "",
                shopCode: ""
            };
            this.dialogEditConfigVisible = true;
        },
        showSelectActivityDialog(type) {
            this.showSelectActivity = true;
            this.activityType = type;
        },
        doSelectActivity(row) {
            if (row) {
                console.log(row);
                if (this.activityType == 1) {
                    if(this.editConfigModel.signEventID == row.ID){
                        this.$message.error("售票活动和报名活动不能相同");
                        return false;
                    }
                    this.editConfigModel.ticketEventID = row.ID;
                    this.editConfigModel.ticketEventTitle = row.Name;
                    this.editConfigModel.ticketEventStartTime = moment(row.StartTime).format("YYYY-MM-DD HH:mm:ss");
                    this.editConfigModel.ticketEventEndTime = moment(row.EndTime).format("YYYY-MM-DD HH:mm:ss");
                } else if (this.activityType == 2) {
                    if(this.editConfigModel.ticketEventID == row.ID){
                        this.$message.error("售票活动和报名活动不能相同");
                        return false;
                    }
                    this.editConfigModel.signEventID = row.ID;
                    this.editConfigModel.signEventTitle = row.Name;
                    this.editConfigModel.signEventStartTime = moment(row.StartTime).format("YYYY-MM-DD HH:mm:ss");
                    this.editConfigModel.signEventEndTime = moment(row.EndTime).format("YYYY-MM-DD HH:mm:ss");
                }
                this.showSelectActivity = false;
            } else {
                this.$message.error("请选择活动");
            }
        },
        delConfig(cid) {
            this.$confirm("此操作将会删除该配置吗, 是否确认删除?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            })
                .then(() => {
                    DeleteActivityTicketConfig({ id: cid }).then(res => {
                        if (res.m == 1) {
                            if (res.d.bizCode == 1 && res.d.data) {
                                this.$message({
                                    message: "删除成功",
                                    type: "success",
                                    onClose: () => {
                                        this.$refs.customTab.getList();
                                    }
                                });

                            } else {
                                this.$message.error(res.d.msg);
                            }
                        } else {
                            this.$message.error(res.e);
                        }

                    });

                })
                .catch(() => { });



        },
        editActivityConfig(row, index) {
            this.editConfigModel = row;
            this.editConfigModel.update = true;
            this.editConfigModel.index = index;
            this.dialogEditConfigVisible = true;
        },
        cancelEdit() {
            this.dialogEditConfigVisible = false;
        },
        saveEdit() {
            this.$refs.editConfigModel.validate(valid => {
                if (valid) {

                    this.editConfigModel.mallId = this.mallId

                    SaveActivityTicketConfig(this.editConfigModel).then(res => {
                        if (res.m == 1) {
                            if (res.d.bizCode == 1 && res.d.data) {
                                this.dialogEditConfigVisible = false;

                                this.$message({
                                    message: "保存成功",
                                    type: "success",
                                    onClose: () => {
                                        this.$refs.customTab.getList();
                                    }
                                });

                            } else {
                                this.$message.error(res.d.msg);
                            }
                        } else {
                            this.$message.error(res.e);
                        }
                    });
                }
            });
        },
        resetFun(){
            this.searchData = {
                activityID: "",
                activityName: ""
            };
        }
    }
};
</script>
<style lang="scss" scoped>
.hidden-row {
    display: none;
    background-color: yellow;
}
</style>