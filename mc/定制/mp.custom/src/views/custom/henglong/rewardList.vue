<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>

            <customTable ref="customTab" v-model="searchData" :ResetFun="resetFun" :SearchFun="getRewardList">
                <template #SearchContent>
                    <el-form ref="form" label-width="150px" size="large">
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="奖赏名称：">
                                    <el-input placeholder="奖赏名称" v-model="searchData.rewardName" clearable></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="奖赏类型：">
                                    <el-select v-model="searchData.rewardType" clearable placeholder="请选择"
                                        style="width: 100%">
                                        <el-option v-for="item in rewardTypes" :key="item.value" :label="item.label"
                                            :value="item.value">
                                        </el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="状态：">
                                    <el-select v-model="searchData.statusCode" clearable placeholder="请选择"
                                        style="width: 100%">
                                        <el-option :label="'启用'" :value="100000001"></el-option>
                                        <el-option :label="'停用'" :value="100000002"></el-option>
                                        <el-option :label="'异常'" :value="100000003"></el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                        </el-row>
                    </el-form>
                </template>

                <template #ActionBtn>
                    <el-button plain size="small" v-if="checkPermission('HengLongMpRewardInfoEdit')" @click="addReward()" type="primary">新增奖赏</el-button>
                    <el-button plain size="small" v-if="checkPermission('HengLongMpRewardInfo')" @click="getAppIDConfig()" type="primary">开发者APPID</el-button>
                </template>

                <template #TableContent>
                    <el-table-column prop="id" width="100" label="奖赏ID"></el-table-column>
                    <el-table-column prop="mallcooRewardCode" width="150" label="奖赏编号"></el-table-column>
                    <el-table-column prop="rewardName" label="奖赏名称"></el-table-column>
                    <el-table-column prop="rewardType" width="150" label="奖赏类型">
                        <template slot-scope="{ row }">
                            <el-tag size="medium" effect="plain" type="success">{{
                                syncRewardTypeStrInit(row.rewardType)
                            }}</el-tag>
                        </template>
                    </el-table-column>
                    <el-table-column prop="inventoryQuantity" width="120" label="奖赏数量">
                        <template slot-scope="{ row }">
                            <el-link type="primary" icon="el-icon-edit-outline" @click="showEditQuantityDialog(row)">{{ row.inventoryQuantity }}</el-link>
                        </template>
                    </el-table-column>
                    <el-table-column prop="redempBeginDate" width="180" label="兑换时间">
                        <template slot-scope="{ row }">
                            <span>{{ row.redempBeginDate }}<br />{{ row.redempEndDate }}</span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="status" label="状态" width="130">
                        <template slot-scope="{ row }">
                            <el-button type="success" @click="changeStatus(row.id, 2)" v-if="row.crmSyncStatus == 1 && row.statusCode == 100000001">
                                启用
                            </el-button>
                            <el-button type="danger" @click="changeStatus(row.id, 1)" v-if="row.crmSyncStatus == 1 && (row.statusCode == 100000002 || row.statusCode == 100000000)">
                                停用
                            </el-button>
                            <el-button type="info" v-else-if="row.crmSyncStatus != 1">异常</el-button>
                        </template>
                    </el-table-column>
                    <el-table-column prop="createTime" width="150" label="创建时间/创建人">
                        <template slot-scope="{ row }">
                            <span>{{ row.createTime }}<br />{{ row.creator }}</span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="updateTime" width="150" label="修改时间/修改人">
                        <template slot-scope="{ row }">
                            <span>{{ row.updateTime }}<br />{{ row.updator }}</span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="operation" width="180" label="操作">
                        <template slot-scope="{ row }">
                            <el-button type="text" size="small" @click="addReward(row.id)">编辑 </el-button>
                            <el-button type="text" size="small" v-if="row.crmSyncStatus == 1 && (row.statusCode == null || row.statusCode == 100000000 ||row.statusCode == 100000002)"
                                @click=" changeStatus(row.id, -1)">删除
                            </el-button>
                        </template>
                    </el-table-column>
                </template>
            </customTable>
        </div>

        <!-- 弹框视图 -->
        <el-dialog :visible.sync="isShowAppIDConfigDialog" v-if="isShowAppIDConfigDialog" :title="'管理开发者APPID'">
            <el-form ref="formAPPID" label-width="140px" style="width: 85%" size="mini" v-loading="confirmLoading"
                label-position="right">
                <el-form-item label="APPID：" prop="appIDConfig" style="width: 85%"
                    :rules="[{ required: true, message: '请输入开发者APPID', trigger: 'blur' }]">
                    <el-input v-model="appIDConfig"></el-input>
                </el-form-item>
                <el-form-item>
                    <el-button type="primary" @click="updateAppIDConfig()">保存</el-button>
                    <el-button @click="isShowAppIDConfigDialog = false">关闭</el-button>
                </el-form-item>
            </el-form>
        </el-dialog>

        <!-- 修改奖赏数量 -->
        <el-dialog :visible.sync="isShowEditQuantityDialog" title="修改奖赏数量">
            <el-form :model="editQuantityModel" v-loading="confirmLoading" style="width: 85%" label-position="right"
                label-width="180px" ref="editQuantityModel">
                <el-form-item label="调整奖赏数量：">
                    <el-input-number v-model="editQuantityModel.numberChange"></el-input-number>
                    <span class="el-upload__tip"
                        style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">正数为增加数量,负数为减少数量</span>
                </el-form-item>

                <el-form-item>
                    <el-button type="primary" @click=" updateRewardInventory()">保存</el-button>
                    <el-button @click=" isShowEditQuantityDialog = false">取消</el-button>
                </el-form-item>
            </el-form>
        </el-dialog>

    </div>
</template>
    
    
<script>
import customTable from "@/components/customTableV2";
import { mapGetters } from "vuex";
import { GetAppIDConfig, UpdateAppIDConfig, UpdateRewardInventory, GetRewardList, ChangeRewardStatus } from "@/api/henglong-api";

export default {
    components: {
        customTable
    },
    data() {
        return {
            statusTypes: [
                {
                    value: 100000001,
                    label: "启用"
                },
                {
                    value: 100000002,
                    label: "停用"
                }
            ],
            rewardTypes: [
                {
                    value: 100000000,
                    label: "礼品"
                },
                {
                    value: 100000001,
                    label: "现金券"
                },
                {
                    value: 100000002,
                    label: "服务"
                },
                {
                    value: 100000003,
                    label: "会员活动"
                },
                {
                    value: 100000004,
                    label: "体验"
                },
                {
                    value: 100000005,
                    label: "特权"
                },
                {
                    value: 100000006,
                    label: "促销奖励"
                },
                {
                    value: 100000007,
                    label: "其他"
                },
                {
                    value: 100000008,
                    label: "抽奖券"
                },
                {
                    value: 100000009,
                    label: "停车券"
                },
                {
                    value: 100000010,
                    label: "Mallcoo券"
                },
                {
                    value: 100000011,
                    label: "课堂分类1"
                },
                {
                    value: 100000012,
                    label: "课堂分类2"
                },
                {
                    value: 100000013,
                    label: "课堂分类3"
                },
                {
                    value: 100000014,
                    label: "Mallcoo抽奖"
                }
            ],
            searchData: {
                rewardName: null,
                statusCode: null,
                rewardType: null
            },
            isShowAppIDConfigDialog: false,
            appIDConfig: "",
            isShowEditQuantityDialog: false,
            editQuantityModel: {},
            confirmLoading: false,
            loading: false,
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {

    },
    methods: {
        getRewardList: GetRewardList,
        showEditQuantityDialog(rowModel){
            if(rowModel.crmSyncStatus == 1){
                this.isShowEditQuantityDialog = true;
                this.editQuantityModel = rowModel;
            }else{
                this.$message.error("状态异常，不可编辑奖赏数量");
            }
        },
        getAppIDConfig() {
            this.isShowAppIDConfigDialog = true;
            GetAppIDConfig({})
                .then(response => {
                    if (response.m == 1) {
                        if (response.d.bizCode == 1 && response.d.data) {
                            this.appIDConfig = response.d.data;
                        } 
                    }
                })
                .catch(() => { });
        },
        updateAppIDConfig() {
            UpdateAppIDConfig({ appID: this.appIDConfig })
                .then(response => {
                    if (response.m == 1) {
                        if (response.d.bizCode == 1 && response.d.data) {
                            this.isShowAppIDConfigDialog = false;
                        } else {
                            self.$message.error(response.d.msg);
                        }
                    } else {
                        self.$message.error(response.e);
                    }
                })
                .catch(() => { });
        },
        updateRewardInventory() {
            UpdateRewardInventory({ id: this.editQuantityModel.id, numberChange: this.editQuantityModel.numberChange }).then(res => {
                if (res.m == 1) {
                    if (res.d.bizCode == 1) {
                        this.$message({
                            message: "调整成功",
                            type: "success",
                            onClose: () => {
                                this.isShowEditQuantityDialog = false;
                                this.$refs.customTab.getList();
                            }
                        });
                    } else {
                        this.$message.error(res.d.msg);
                    }
                } else {
                    this.$message.error(res.m);
                }
            });
        },
        addReward(id) {
            if (id) {
                this.$router.push(`rewardDetail?mallid=${this.mallId}&id=${id}`);
            } else {
                this.$router.push(`rewardDetail?mallid=${this.mallId}`);
            }
        },
        resetFun() {
            this.searchData = {
                rewardName: null,
                statusCode: null,
                rewardType: null
            };
        },
        syncRewardTypeStrInit(typeID) {
            var label = "";
            this.rewardTypes.forEach(item => {
                if (item.value == typeID) {
                    label = item.label;
                }
            });
            return label;
        },
        changeStatus(rid, status) {
            var self = this;
            var message = "";
            if (status == 1) message = "启用";
            else if (status == 2) message = "冻结";
            else message = "删除";

            self
                .$confirm("此操作将会" + message + "该奖赏, 是否确认?", "提示", {
                    confirmButtonText: "确定",
                    cancelButtonText: "取消",
                    type: "warning"
                })
                .then(() => {
                    ChangeRewardStatus({ id: rid, status: status }).then(response => {
                        if (response.m == 1) {
                            if (response.d.bizCode == 1 && response.d.data) {
                                self.$message({
                                    message: message + "成功",
                                    type: "success",
                                    onClose: () => {
                                        this.$refs.customTab.getList();
                                    }
                                });
                            } else {
                                self.$message.error(response.d.msg);
                            }
                        } else {
                            self.$message.error(response.e);
                        }
                    });
                })
                .catch(() => { });
        }
    }
};
</script>
<style lang="scss" scoped></style>