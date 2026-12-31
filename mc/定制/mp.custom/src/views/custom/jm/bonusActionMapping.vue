<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>

            <customTable ref="customTab" v-model="searchData"
                downloadUrl="/jm/jmBounActionMappingListExport" :SearchFun="searchList">
                <template #SearchContent>
                    <el-form ref="form" label-width="170px" size="large">
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="猫酷积分类型">
                                    <el-select style="width:100%" filterable v-model="searchData.mallcooActionKey" clearable placeholder="请选择">
                                        <el-option v-for="item, value in mallcoobonusType" :key="item" :label="item"
                                            :value="value">
                                        </el-option>
                                    </el-select>
                                </el-form-item>

                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="大会员积分类型id">
                                    <el-input-number style="width:100%" v-model="searchData.taskId" :controls="false">
                                    </el-input-number>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="大会员积分账户id">
                                    <el-input-number style="width:100%" v-model="searchData.accountId" :controls="false">
                                    </el-input-number>
                                </el-form-item>
                            </el-col>
                        </el-row>
                    </el-form>
                </template>

                <template #ActionBtn>
                    <el-button plain size="small" v-if="checkPermission('JM_AddBonusActionMapping')" @click="showAdd = true" type="primary">添加猫酷积分类型</el-button>
                </template>

                <template #TableContent>
                    <el-table-column prop="id" width="100" label="ID"></el-table-column>
                    <el-table-column prop="mallcooActionName" width="200" label="猫酷积分类型">
                        <template slot-scope="{ row }">
                            <span> {{ row.mallcooActionName }}{{ row.channelName ? "-" : "" }}{{ row.channelName }}
                            </span>
                        </template>
                    </el-table-column>
                    <el-table-column label="增减类型" width="80">
                        <template slot-scope="{ row }">
                            {{ row.changeMethod == 1 ? "增加" : "减少" }}
                        </template>
                    </el-table-column>
                    <el-table-column prop="taskId" width="140" label="大会员积分类型id"></el-table-column>
                    <el-table-column prop="accountId" width="140" label="大会员积分账户id"></el-table-column>
                    <el-table-column prop="createTime" label="创建人/创建时间">
                        <template slot-scope="{ row }">
                            【{{ row.creator }}】{{ row.createTime }}
                        </template>
                    </el-table-column>
                    <el-table-column prop="createTime" label="修改人/修改时间">
                        <template slot-scope="{ row }">
                            【{{ row.updator }}】{{ row.updateTime }}
                        </template>
                    </el-table-column>
                    <el-table-column prop="createTime" label="操作">
                        <template slot-scope="{ row }">
                            <el-link @click="editData = row; showEdit = true;" type="primary">编辑</el-link>
                            &nbsp;
                            <el-link @click="logs(row)" type="primary">日志</el-link>
                        </template>
                    </el-table-column>
                </template>
            </customTable>
            <el-dialog title="添加猫酷积分类型" width="30%" :visible.sync="showAdd">
                <el-form label-position="right" label-width="180px" :model="formData">
                    <el-form-item label="猫酷积分类型">
                        <el-select v-model="formData.mallcooActionKey" filterable clearable placeholder="请选择">
                            <el-option v-for="item, value in mallcoobonusType" :key="item" :label="item" :value="value">
                            </el-option>
                        </el-select>
                    </el-form-item>

                    <el-form-item label="积分增减类型">
                        <el-select v-model="formData.changeMethod" clearable placeholder="请选择">
                            <el-option label="增加" :value="1"></el-option>
                            <el-option label="减少" :value="0"></el-option>
                        </el-select>
                    </el-form-item>
                    <el-form-item v-show="formData.mallcooActionKey == '1'" label="猫酷积分渠道">
                        <el-select filterable v-model="formData.channelId" clearable placeholder="请选择">
                            <el-option v-for="item, value in mallcooConsBonusOrigin" :key="item" :label="item"
                                :value="value">
                            </el-option>
                        </el-select>
                    </el-form-item>

                </el-form>

                <div slot="footer" class="dialog-footer">
                    <el-button @click="showAdd = false">取 消</el-button>
                    <el-button type="primary" @click="add">确 定</el-button>
                </div>
            </el-dialog>

            <el-dialog title="编辑映射关系" width="30%" @open="showEditOpen" :visible.sync="showEdit">
                <el-form label-position="right" label-width="180px" :model="editData">
                    <el-form-item label="猫酷积分类型">
                        <el-select disabled v-model="editData.mallcooActionKey" clearable placeholder="请选择">
                            <el-option v-for="item, value in mallcoobonusType" :key="item" :label="item" :value="value">
                            </el-option>
                        </el-select>
                    </el-form-item>
                    <el-form-item label="积分增减类型">
                        <el-select disabled v-model="editData.changeMethod" clearable placeholder="请选择">
                            <el-option label="增加" :value="1"></el-option>
                            <el-option label="减少" :value="0"></el-option>
                        </el-select>
                    </el-form-item>
                    <el-form-item v-if="editData.channelName" label="猫酷积分渠道">
                        <el-select disabled v-model="editData.channelId" clearable placeholder="请选择">
                            <el-option v-for="item, value in mallcooConsBonusOrigin" :key="item" :label="item"
                                :value="value">
                            </el-option>
                        </el-select>
                    </el-form-item>

                    <el-form-item label="大会员积分类型id">
                        <el-input-number class="w100P" v-model="editData.taskId" :controls="false"></el-input-number>
                    </el-form-item>
                    <el-form-item label="大会员积分账户id">
                        <el-input-number class="w100P" v-model="editData.accountId" :controls="false"></el-input-number>
                    </el-form-item>



                </el-form>

                <div slot="footer" class="dialog-footer">
                    <el-button @click="showEdit = false">取 消</el-button>
                    <el-button type="primary" @click="save">确 定</el-button>
                </div>
            </el-dialog>
            <el-dialog title="日志" width="30%" :visible.sync="showLog">
                <div v-for="item, index in showlogs" :key="index" class="log-change-list">
                    {{ item.log.operatorTime }}&nbsp;<span>{{ item.log.operatorName }}</span>修改映射
                    <div class="log-change-detail">
                        大会员积分类型id <span>{{ item.historyobj.taskId ? item.historyobj.taskId : "null" }}</span>-><span>{{
                                item.currobj.taskId
                        }}</span>
                        <br />
                        大会员积分账户id <span>{{ item.historyobj.accountId ? item.historyobj.accountId : "null"
                        }}</span>-><span>{{ item.currobj.accountId }}</span>
                    </div>
                </div>
            </el-dialog>
        </div>
    </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";

import { mapGetters } from "vuex";
import { jmBounActionMappingList, saveBounActionMapping, addBounActionMapping } from "@/api/jm-api";


export default {
    components: {
        customTable,
        customDateTime
    },
    data() {
        return {
            mallcoobonusType: {
                "1": "消费积分",
                "4": "手动调整",
                "5": "游戏发放积分",
                "6": "抽奖发放积分",
                "7": "签到发放积分",
                "26": "第三方签到积分",
                "8": "参与活动发放积分",
                "9": "参与团购发放积分",
                "10": "新用户奖励积分",
                "11": "手机验证奖励",
                "12": "完善个人资料",
                "13": "回答问卷",
                "14": "在线订座",
                "15": "在线点菜",
                "16": "排号奖励",
                "17": "发表评论",
                "18": "使用优惠券",
                "19": "使用团购券",
                "21": "礼品返还",
                "100": "微信合并会员卡",
                "1000": "礼品兑换",
                "1001": "电商",
                "2102": "电商积分退还",
                "1002": "活动扣积分",
                "1003": "积分游戏",
                "1004": "积分换停车券",
                "1005": "积分换现金券",
                "1006": "积分换电影票",
                "1007": "畅销商品预定",
                "1008": "服务预定",
                "1009": "积分抵停车费",
                "1010": "积分抵团购",
                "1011": "竞拍",
                "1022": "抽奖积分兑换",
                "2001": "线下积分",
                "2017":"停车缴费积分退还",
                "2100": "积分参加活动返还",
                "2101": "退货退积分",
                "1023": "积分清零",
                "1029": "积分换券",
                "23": "促销奖励",
                "24": "会员权益",
                "25": "任务奖励",
                "1025": "积分抵线下消费",
                "1027": "排号扣减积分",
                "2106": "排号退积分",
                "2020": "积分换电影票退还",
                "2024": "促销奖励退还",
                "27": "兑换获得金币",
                "2026": "兑换获得金币退还",
                "1033": "兑换金币",
                "2025": "兑换金币退还",
                "1034": "买单金额抵扣",
                "2027": "买单金额抵扣退还",
                "1035": "物品租借抵扣",
                "1036": "派样机抵扣",
                "101": "云闪付多倍积分",
                "1037": "云闪付多倍积分扣减",
                "2000": "其他",
            },
            mallcooConsBonusOrigin: {
                "2": "扫码积分",
                "3": "客服台积分",
                "4": "拍照积分",
                "5": "pos机",
                "6": "线下CRM",
                "1": "posbox",
                "8": "平安付",
                "7": "口碑",
                "9": "点评",
                "10": "天猫云Mall",
                "11": "微信商圈",
                "12": "积分商城",
                "13": "买单",
                "14": "云闪付商圈",
            },
            formData: {
                changeMethod: null,
                channelId: null,
                channelName: null,
                mallcooActionKey: null,
                mallcooActionName: null
            },
            editData: {},
            searchData: {
                medalId: null,
                name_en: null
            },
            showAdd: false,
            showEdit: false,
            showLog: false,
            showlogs: null
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        searchList: jmBounActionMappingList,
        add() {
            this.formData.channelName = this.mallcooConsBonusOrigin[this.formData.channelId]
            this.formData.mallcooActionName = this.mallcoobonusType[this.formData.mallcooActionKey]
            addBounActionMapping(this.formData).then(res => {
                if (res.d.data) {
                    this.showAdd = false;
                    this.$message({
                        message: "保存成功",
                        type: "success"
                    });
                    this.$refs.customTab.getList();
                    this.formData = {
                        changeMethod: null,
                        channelId: null,
                        channelName: null,
                        mallcooActionKey: null,
                        mallcooActionName: null
                    }
                } else {
                    this.$message({
                        message: res.d.msg,
                        type: "error"
                    })
                }
            });
        },
        showEditOpen() {
            this.editData.mallcooActionKey += "";
            this.editData.channelId += "";
        },
        save() {
            saveBounActionMapping(this.editData).then(res => {
                if (res.d.data) {
                    this.showEdit = false;
                    this.$message({
                        message: "保存成功",
                        type: "success"
                    });
                    this.$refs.customTab.getList();
                } else {
                    this.$message({
                        message: res.d.msg,
                        type: "error"
                    })
                }
            });
        },
        logs(row) {
            this.showlogs = [...row.logs].reverse()
            this.showlogs.forEach(x => {
                x.currobj = JSON.parse(x.curr)
                x.historyobj = JSON.parse(x.history)
                x.log.operatorTime = x.log.operatorTime.replace("T", " ").substr(0, 19)
            })
            this.showLog = true
        }
    }
}
</script>
<style lang="scss" scoped>
.w100P {
    width: 215px;
}

.log-change-list {
    .log-change-detail {
        margin-left: 300px;

        margin-bottom: 10px;
    }

    span {
        color: red;
    }
}
</style>
