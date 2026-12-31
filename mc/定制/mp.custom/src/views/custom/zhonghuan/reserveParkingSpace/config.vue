<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>
            <div class="mg-con-box">
                <div class="mg-edit-box">
                    <el-form ref="formData" :model="formData" label-width="200px" v-if="tab == 1">
                        <el-form-item label="停车场代码：" prop="ParkCode" class="wd-600"
                            :rules="[{ required: true, message: '请填写停车场代码', trigger: 'blur' }]">
                            <el-input v-model="formData.ParkCode" placeholder="请填写停车场代码"></el-input>
                        </el-form-item>
                        <el-form-item label="停车场名称：" prop="ParkName" class="wd-600"
                            :rules="[{ required: true, message: '请填写停车场名称', trigger: 'blur' }]">
                            <el-input v-model="formData.ParkName" placeholder="请填写停车场名称"></el-input>
                        </el-form-item>
                        <el-form-item label="预定区域编号：" prop="BookingPlaceId" class="wd-600">
                            <el-input v-model="formData.BookingPlaceId" placeholder="请填写预定区域编号"></el-input>
                        </el-form-item>
                        <el-form-item label="预定区域名称：" prop="BookingPlaceName" class="wd-600">
                            <el-input v-model="formData.BookingPlaceName" placeholder="请填写预定区域名称"></el-input>
                        </el-form-item>
                        <el-form-item label="联系电话：" prop="CustomerServicePhone" class="wd-600">
                            <el-input v-model="formData.CustomerServicePhone" placeholder="请填写联系电话"></el-input>
                            <div style="font-size: 14px;color: #999;margin-left: 10px;display: inline-block;">
                                多个联系电话使用“,”隔开</div>
                        </el-form-item>
                        <el-form-item label="服务内容：" prop="ServiceContent" class="wd-600">
                            <el-input v-model="formData.ServiceContent" placeholder="请填写服务内容" type="textarea"
                                :rows="2"></el-input>
                        </el-form-item>
                        <el-form-item label="使用条款：" prop="UseAgreement"
                            :rules="[{ required: true, message: '请填写使用条款', trigger: 'change' }]">
                            <quill-editor id="UseAgreement" ref="UseAgreement" v-model="formData.UseAgreement"
                                class="myQuillEditor wd-800" :height="220">
                            </quill-editor>
                        </el-form-item>
                        <el-form-item prop="CardTypeIds" label="限定卡等级：">
                            <el-checkbox-group v-model="formData.CardTypeIds">
                                <el-checkbox v-for="item in memberCardConfigData" :key="item.ID" :label="item.ID">
                                    {{ item.Title }}
                                </el-checkbox>
                            </el-checkbox-group>
                        </el-form-item>
                        <el-form-item label="会员单日限预约车辆数量：" prop="PlateLimitByPerson" class="wd-600" :rules="[
                            { required: true, message: '会员单日限预约车辆数量', trigger: 'blur' }
                        ]">
                            <el-input-number v-model="formData.PlateLimitByPerson" placeholder=""
                                style="width:150px" :min="0" :step="1" :precision="0"></el-input-number>
                            <div style="font-size: 14px;color: #999;margin-left: 10px;display: inline-block;">每个自然日每个会员限制预约的车辆数量，0不限制</div>
                        </el-form-item>
                        <el-form-item label="轮播图" prop="BannerInfo">
                            <el-button type="primary" @click="addBanner()">添加轮播图</el-button>
                        </el-form-item>
                        <el-form-item label="" prop="BannerInfo" style="width: 1200px">
                            <el-table :data="formData.BannerInfo" style="width: 100%">
                                <el-table-column prop="Title" label="标题"> </el-table-column>
                                <el-table-column prop="Picture" label="缩略图">
                                    <template slot-scope="{ row }">
                                        <img :src="formatImgUrl(row.Picture, 0, 0)" style="width: 80px" />
                                    </template>
                                </el-table-column>
                                <el-table-column prop="SystemDesc" label="打开内容">
                                    <template slot-scope="{ row }">
                                        {{ row.SystemDesc || row.Url }}
                                    </template>
                                </el-table-column>
                                <el-table-column label="位置顺序">
                                    <template slot-scope="{ $index }">
                                        <el-button type="primary" icon="el-icon-top" circle :disabled="$index == 0"
                                            @click="moveUpFuncItem($index, formData.BannerInfo)"></el-button>
                                        <el-button type="primary" icon="el-icon-bottom" circle
                                            :disabled="$index == formData.BannerInfo.length - 1"
                                            @click="moveDownFuncItem($index, formData.BannerInfo)"></el-button>
                                    </template>
                                </el-table-column>
                                <el-table-column label="操作">
                                    <template slot-scope="{ row, $index }">
                                        <el-button type="text" size="small"
                                            @click="editBanner(row, $index)">编辑</el-button>
                                        <el-button type="text" size="small"
                                            @click="formData.BannerInfo.splice($index, 1)">删除</el-button>
                                    </template>
                                </el-table-column>
                            </el-table>
                        </el-form-item>
                        <el-form-item style="margin-top: 20px">
                            <el-button size="medium" type="primary" @click="submitForm">保存</el-button>
                            <!-- <el-button size="medium" type="primary" @click="nextTab(2)">下一步</el-button> -->
                        </el-form-item>
                    </el-form>
                </div>
            </div>
            <el-dialog :visible.sync="dialogVisible" :title="editItemData.dialogTile" v-if="dialogVisible">
                <el-form :model="editItemData" label-position="right" label-width="180px" ref="editItemData">
                    <el-form-item label="标题：" prop="Title" style="width: 85%">
                        <el-input v-model="editItemData.Title"></el-input>
                    </el-form-item>
                    <el-form-item label="图片：" prop="Picture"
                        :rules="[{ required: true, message: '请选择图片', trigger: 'blur' }]">
                        <customUpload :ShowSty="{ width: 150, height: 75 }" :height="300" :width="750" :check="true"
                            fKey="Picture" v-model="editItemData">
                        </customUpload>
                    </el-form-item>
                    <el-form-item label="打开内容：" prop="systemId">
                        <custom-system ref="editSys" :sysId="editItemData.SystemId"
                            v-model="editItemData.SystemId"></custom-system>
                    </el-form-item>
                    <el-form-item>
                        <el-button type="primary" size="small" @click="saveEdit()">保存</el-button>
                        <el-button size="small" @click="dialogVisible = false">取消</el-button>
                    </el-form-item>
                </el-form>
            </el-dialog>
        </div>
    </div>
</template>
<script>
import customUpload from "@/components/customUpload/customCropper";
import customDateTime from "@/components/customDateTimeV2";
import QuillEditor from "@/components/QuillEditor";
import { mapGetters } from "vuex";
import { getReserveParkingSpaceConfig, updateReserveParkingSpaceConfig } from "@/api/zhonghuan-api";
import { MemberCardConfig } from "@/api/common";
import customSystem from "@/components/custom-system";
import { formatImgUrl } from "@/utils";

export default {
    components: {
        customUpload,
        customDateTime,
        QuillEditor,
        customSystem
    },
    data() {
        return {
            tab: 1,
            formData: {
                ID: 0,
                Name: "",
                Background: "",
                Rule: "",
                Rank: 0,
                Picture: "",
                Pictures: [],
                MainPicture: "",
                ReceiveReward: {
                    HasRewardBonus: false,
                    HasRewardCoupon: false,
                    RewardBonus: "",
                    CouponRuleList: [],
                    HasRewardGame: false,
                    RewardGameList: [],
                    Count: 1,
                    RewardUpperLimit: ""
                },
                WriteOffReward: {
                    HasRewardBonus: false,
                    HasRewardCoupon: false,
                    RewardBonus: "",
                    CouponRuleList: [],
                    HasRewardGame: false,
                    RewardGameList: [],
                    Count: 1,
                    RewardUpperLimit: ""
                },
                PlateLimitByPerson:0,
            },
            objConfig: {
                url:
                    process.env.VUE_APP_COUPON_MP +
                    "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
                    this.$store.getters.mallId +
                    "&platformsToShow=1&orgurl="
            },
            shopData: [],
            showSelectCouponVisible: false,
            selectCouponType: 0,
            selectCouponIndex: null,
            selectGameType: 0,
            modifyDialogVisible: false,
            modifyFormData: {
                count: 0
            },
            dialogGameInfoVisible: false,
            iframeSrc:
                process.env.VUE_APP_IFRAME_GAME_SRC +
                "?mallID=" +
                this.$store.getters.mallId +
                "&channelNo=23",
            gameSelected: null,
            memberCardConfigData: [],
            dialogVisible: false,
            editItemData: {},
        };
    },
    mounted() {
        this.getConfig();
        this.getMemberCardConfig()
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        formatImgUrl(path, width, height) {
            return formatImgUrl(path, width, height);
        },
        saveEdit() {
            this.$refs.editItemData.validate(async valid => {
                if (valid) {
                    var sysData = await this.$refs.editSys.getSysfunctionData()
                    this.editItemData.Url = sysData.Url;
                    this.editItemData.SystemId = sysData.SysId;
                    if (sysData.ResDesc && !sysData.ResDesc.includes('undefined')) {
                        this.editItemData.SystemDesc = sysData.ResDesc;
                    }
                    var banner = { ...this.editItemData };
                    var bannerInfo = this.formData.BannerInfo || [];
                    if (this.editItemData.index != null) {
                        bannerInfo[this.editItemData.index] = banner;
                    } else {
                        bannerInfo.push(banner);
                    }
                    this.formData.BannerInfo = _.cloneDeep(bannerInfo);
                    this.dialogVisible = false;
                }
            });
        },
        editBanner(row, index) {
            //this.getSelectTag();
            this.editItemData = _.cloneDeep({
                ...row,
                index: index,
            });
            this.dialogVisible = true;
        },
        addBanner() {
            //this.getSelectTag();
            this.editItemData = _.cloneDeep({
                Title: "",
                Picture: "",
                SystemId: "",
                dialogTile: "编辑图片",
                index: null,
            });
            this.dialogVisible = true;
        },
        moveUpFuncItem(index, data) {
            data[index] = data.splice(index - 1, 1, data[index])[0];
        },
        moveDownFuncItem(index, data) {
            data[index] = data.splice(index + 1, 1, data[index])[0];
        },
        getMemberCardConfig() {
            MemberCardConfig({}).then(res => {
                if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
                    this.memberCardConfigData = res.d.data.sort((a, b) => {
                        return a.CardLevel - b.CardLevel;
                    });
                }
            });
        },
        formatNumber(value) {
            return value.replace(/[^\d]/g, "");
        },
        parseNumber(value) {
            return value.replace(/[^\d]/g, "");
        },
        getConfig() {
            getReserveParkingSpaceConfig({ MallID: this.mallId })
                .then(response => {
                    if (response.m == 1) {
                        if (response.d.bizCode == 1 && response.d.data) {
                            this.formData = response.d.data;
                        } else {
                            this.$message.error(response.d.msg);
                        }
                    } else {
                        this.$message.error(response.e);
                    }
                })
                .catch(() => { });
        },
        submitForm() {
            this.$refs.formData.validate(valid => {
                if (valid) {
                    this.formData.mallId = this.mallId;
                    updateReserveParkingSpaceConfig(this.formData).then(res => {
                        if (res.m == 1) {
                            if (res.d.bizCode == 1) {
                                this.$message({
                                    message: "保存成功",
                                    type: "success",
                                    onClose: () => {
                                        this.getConfig();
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
<style scoped>
hr {
    height: 1px;
    border: 0;
    background: #e9e9e9;
    margin: 16px 0;
    clear: both;
}

.imgBlock {
    display: block;
    width: 133px;
    height: 142px;
    float: left;
    margin-right: 10px;
    position: relative;
}

.imgBlock .el-icon-delete {
    cursor: pointer;
    position: absolute;
    right: 0px;
    top: 0px;
    background: #fff;
    opacity: 0.6;
}
</style>
