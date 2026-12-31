<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" :SearchFun="queryList">
            <template #SearchContent>
                <el-form ref="Searchform" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="用户身份">
                                <el-select v-model="searchData.type" placeholder="请选择" clearable style="width: 100%">
                                    <el-option label="普通用户" :value="0"></el-option>
                                    <el-option label="非普通用户" :value="1"></el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="月租类型">
                                <el-input placeholder="月租类型" v-model="searchData.typeName" clearable></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="用户组ID">
                                <el-input placeholder="用户组ID" v-model="searchData.groupId" clearable></el-input>
                            </el-form-item>
                        </el-col>
                    </el-row>
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="白名单">
                                <el-select v-model="searchData.white" placeholder="请选择" clearable style="width: 100%">
                                    <el-option label="是" :value="true"></el-option>
                                    <el-option label="否" :value="false"></el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="状态">
                                <el-select v-model="searchData.status" placeholder="请选择" clearable style="width: 100%">
                                    <el-option label="启用" :value="1"></el-option>
                                    <el-option label="禁用" :value="2"></el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>
            <template #ActionBtn>
                <el-button plain size="small" @click="edit()" type="primary">新增月租车类型</el-button>
                <el-button plain size="small" @click="showGlobalConfig = true" type="primary">全局配置</el-button>
            </template>

            <template #TableContent>
                <el-table-column width="50" prop="id" label="id"></el-table-column>
                <el-table-column prop="type" label="用户身份">
                    <template slot-scope="{ row }">
                        {{ row.type == 0 ? '普通用户' : '非普通用户' }}
                    </template>
                </el-table-column>
                <el-table-column prop="typeName" label="月租类型"></el-table-column>
                <el-table-column prop="usergroupId" label="用户分组">
                    <template slot-scope="{ row }">
                        <el-tooltip class="item" effect="dark" :content="row.usergroupId" placement="top-start">
                            <p>{{ row.groupName }}</p>
                        </el-tooltip>
                    </template>
                </el-table-column>
                <!-- <el-table-column prop="groupName" label="分组名称"></el-table-column> -->
                <el-table-column width="300" prop="mobile" label="办理日期">
                    <template slot-scope="{ row }">
                        {{ (row.effective == null || row.expiration == null) ? '-' : `${row.effective}~${row.expiration}` }}
                    </template>
                </el-table-column>
                <el-table-column prop="mobile" label="单价单位">
                    <template slot-scope="{ row }">
                        {{ unitTxt(row.unit, false) }}
                    </template>
                </el-table-column>
                <el-table-column prop="price" label="价格"></el-table-column>


                <el-table-column prop="mobile" label="办理时长">
                    <template slot-scope="{ row }">
                        {{ (row.unit == 2 ? "-" : row.integerVal + unitTxt(row.unit, true)) }} </template>
                </el-table-column>
                <el-table-column width="300" prop="begin" label="用户生效时段">
                    <template slot-scope="{ row }">
                        {{ (row.begin == null || row.end == null) ? '-' : `${row.begin}~${row.end}` }}
                    </template>
                </el-table-column>
                <el-table-column prop="bizStatus" label="状态">
                    <template slot-scope="{ row }">
                        {{ row.bizStatus == 1 ? '启用' : '禁用' }}
                    </template>
                </el-table-column>
                <el-table-column prop="operation" label="操作">
                    <template slot-scope="{ row }">
                        <el-button type="text" size="small" @click="edit(row, true)">查看</el-button>
                        <el-button type="text" v-if="row.bizStatus != 1" size="small" @click="edit(row)">编辑</el-button>
                        <el-button type="text" size="small" @click="changeStaut(row.id, row.bizStatus == 1 ? 2 : 1)">
                            {{ row.bizStatus == 1 ? "禁用" : "启用" }}</el-button>
                    </template>
                </el-table-column>
            </template>
        </customTable>

        <el-dialog :visible.sync="showformData" width="60%" title="月租车类型">
            <el-form label-position="right" ref="formData" :model="formData" :rules="rules">
                <el-form-item label="用户身份:" label-width="200px" prop="type">
                    <el-select :disabled="!!formData.id" v-model="formData.type" placeholder="请选择" style="width: 70%">
                        <el-option label="普通用户" :value="0"></el-option>
                        <el-option label="非普通用户" :value="1"></el-option>
                    </el-select>
                </el-form-item>
                <el-form-item label="月租类型名称:" label-width="200px" prop="typeName">
                    <el-input v-model="formData.typeName" autocomplete="off" style="width: 70%">
                    </el-input>
                </el-form-item>
                <el-form-item label="白名单类型:" label-width="200px" prop="white">
                    <el-checkbox v-model="formData.white"></el-checkbox>

                </el-form-item>
                <el-form-item label="车场用户组ID:" label-width="200px" prop="usergroupId">
                    <el-select v-model="formData.usergroupId" filterable placeholder="请选择" style="width: 70%">
                        <el-option v-for="item in userGroup" :key="item.usergroupId" :label="item.groupName"
                            :value="item.usergroupId">
                        </el-option>
                    </el-select>
                </el-form-item>
                <el-form-item label="办理日期:" label-width="200px" prop="effective">
                    <custom-date-time ref="custom_effective_expiration" style="width: 70% !important;" v-model="formData"
                        beginKey="effective" endKey="expiration"></custom-date-time>
                </el-form-item>
                <el-form-item label="价格单位:" label-width="200px">
                    <el-select v-model="formData.unit" placeholder="请选择" style="width: 70%">
                        <el-option v-for="item in unitType" :key="item.val" :label="item.txt" :value="item.val">
                        </el-option>
                    </el-select>
                </el-form-item>
                <el-form-item label="单价:" label-width="200px" prop="price">
                    <el-input-number :min="0.01" v-model="formData.price" :controls="false"
                        style="width: 70%"></el-input-number>
                    <span>
                        元
                    </span>
                </el-form-item>

                <el-form-item v-if="formData.unit == 2" label="固定日期" label-width="200px" prop="begin">
                    <custom-date-time :useTime="false" ref="custombeginEnd" style="width: 70% !important;"
                        v-model="formData" beginKey="begin" endKey="end"></custom-date-time>
                </el-form-item>
                <el-form-item v-show="showintegerVal" :label="integerVallabel" label-width="200px" prop="integerVal">
                    <el-input-number :min="1" v-model="formData.integerVal" :controls="false"
                        style="width: 70%"></el-input-number>
                    <span>
                        {{ formData.unit == 0 ? "天" : "月" }}
                    </span>
                </el-form-item>
                <el-form-item v-if="formData.type == 1" label="公司编号:" label-width="200px" prop="selectCompany">
                    <el-tooltip class="item" effect="dark"
                        :content="formData.selectCompany.map(k => k.companyName).join('、')" placement="top-start">
                        <el-link @click="$refs.CompanySelect.open()" type="primary">选择公司</el-link>
                    </el-tooltip>
                </el-form-item>
                <el-form-item label="协议:" label-width="200px" prop="agreementManager">
                    <quill-editor id="ydg03" ref="text" v-model="formData.agreementManager" class="myQuillEditor  wd-700" />
                </el-form-item>

            </el-form>
            <span slot="footer" class="dialog-footer" v-if="!islook">
                <el-button type="primary" @click="save()">确认</el-button>
                <el-button @click="showformData = false">取消</el-button>
            </span>
        </el-dialog>
        <multiple_dialog @OK="CompanySelectOK" ref="CompanySelect" :group="true" title="选择公司"
            v-model="formData.selectCompany" :source="Companys" :kv="{
                key: 'companyId', value: 'companyName', gkey: 'buildid', gvalue: 'buildName'
            }">
        </multiple_dialog>

        <el-dialog :visible.sync="showGlobalConfig" @open="GlobalConfigOpen" width="60%" title="月租车全局配置">
            <el-form label-position="right" :model="GlobalConfig">
                <!-- <el-form-item label="单次最大续租时长" label-width="170px" prop="durationMonth">
                    <el-input type="number" :min="1" v-model="GlobalConfig.durationMonth" style="width:150px"></el-input>
                    &nbsp;&nbsp;个月
                </el-form-item> -->
                <el-form-item label="月租车业务头图" label-width="170px" prop="topPhoto">
                    <custom-upload :height="712" :width="750" :Iconfontsize="60" :ShowSty="{
                        width: 150,
                        height: 140
                    }
                        " fKey="topPhoto" v-model="GlobalConfig"></custom-upload>
                </el-form-item>
                <el-form-item label="每月解绑车牌次数" label-width="170px" prop="unbindTime">
                    <el-input-number style="width: 70%" v-model="GlobalConfig.unbindTime" placeholder="每月解绑车牌次数"
                        :controls="false" :min="0"></el-input-number>
                </el-form-item>

            </el-form>
            <span slot="footer" class="dialog-footer">
                <el-button type="primary" @click="saveGlobalConfig()">确认</el-button>
                <el-button @click="showGlobalConfig = false">取消</el-button>
            </span>
        </el-dialog>

    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import QuillEditor from "@/components/QuillEditor";
import multiple_dialog from "@/components/multiple_dialog"
import customUpload from "@/components/customUpload";
import {
    getYDGUserTypes, queryUsergroup, getydgCompanys, saveYDGUserType, changeYDGUserTypeStatus,
    saveGlobalConfig,
    qryGlobalConfig,
} from "@/api/yidifangCompany";

import { mapGetters } from "vuex";

export default {
    components: {
        customLayout,
        customTable,
        customDateTime,
        QuillEditor,
        multiple_dialog,
        customUpload
    },
    watch: {
        "formData.usergroupId": function (v) {
            let temp_group = this.userGroup.filter(x => x.usergroupId == v)
            if (temp_group.length > 0) {
                this.formData.pmParkId = temp_group[0].pmParkId
                this.formData.groupName = temp_group[0].groupName
            }
        }
    },
    mounted: function () {
        queryUsergroup({}).then(res => {
            res.d.data = res.d.data.filter((currentValue, currentIndex, sourceArr) => {
                return sourceArr.findIndex(x => x.usergroupId === currentValue.usergroupId) === currentIndex
            });
            this.userGroup = res.d.data
        })
        getydgCompanys({}).then(res => {
            res.d.data.forEach(x => {
                x.companyId = x.id
                delete x.id
            })
            this.Companys = res.d.data
        })
    },
    data() {
        return {
            searchData: {
                type: null,
                typeName: null,
                groupId: null,
                white: null,
                status: null,
            },
            formData: {
                type: 0,
                typeName: "",
                pmParkId: "",
                groupName: "",
                usergroupId: "",
                effective: null,
                expiration: null,
                unit: 0,
                price: null,
                integerVal: null,
                begin: null,
                end: null,
                agreementManager: "",
                selectCompany: [],
                white: false
            },
            unitType: [{
                txt: "天",
                val: 0
            }, {
                txt: "月",
                val: 1
            }, {
                txt: "固定日期",
                val: 2
            }, {
                txt: "打包价",
                val: 3
            }],
            userGroup: [],
            Companys: [],
            showformData: false,
            showGlobalConfig: false,
            GlobalConfig: {
                durationMonth: 1,
                unbindTime: 0

            },
            islook: false
        };
    },
    computed: {
        ...mapGetters(["mallId"]),
        showintegerVal: function () {
            return this.formData.unit <= 1 || this.formData.unit == 3
        },
        integerVallabel: function () {
            if (this.formData.unit <= 1) {
                return "单次最大办理时长:";
            }
            if (this.formData.unit == 3) {
                return "固定时长";
            }
        },
        rules: function () {
            let _rules = {
                typeName: [
                    {
                        required: true,
                        message: '月租类型名称不能为空',
                        trigger: 'blur',
                    }
                ],
                usergroupId: [
                    {
                        required: true,
                        message: '请选择车场用户分组ID',
                        trigger: 'change',
                    }
                ],
                price: [
                    {
                        required: true,
                        message: '单价必填',
                        trigger: 'blur',
                    }
                ],

                agreementManager: [
                    {
                        required: true,
                        message: '协议必填',
                        trigger: 'blur',
                    }
                ]
            }
            if (this.formData.unit != 2) {
                _rules.integerVal = [
                    {
                        required: true,
                        message: (this.formData.unit == 0 || this.formData.unit == 1) ? '单次最大续租时长必填' : "固定时长必填",
                        trigger: 'blur',
                    }
                ]
            } else {
                _rules.begin = [
                    {
                        required: true,
                        message: '固定日期必填',
                        trigger: 'blur',
                    }
                ]
            }
            if (this.formData.type == 1) {
                _rules.selectCompany = [
                    {
                        required: true,
                        message: '请选择公司',
                        trigger: 'blur',
                    }
                ]
            }
            return _rules;
        }
    },
    methods: {
        edit(row, islook) {
            this.islook = islook
            if (row) {
                this.formData = row
            } else {
                this.formData = {
                    type: 0,
                    typeName: "",
                    pmParkId: "",
                    groupName: "",
                    usergroupId: "",
                    effective: null,
                    expiration: null,
                    unit: 0,
                    price: null,
                    integerVal: null,
                    begin: null,
                    end: null,
                    agreementManager: "",
                    selectCompany: [],
                    white: false
                }
            }
            this.showformData = true
        },
        save() {
            this.$refs.formData.validate(valid => {
                if (valid) {
                    saveYDGUserType(this.formData).then(res => {
                        if (res.m == 1 && res.d.data) {
                            this.$refs.customTab.getList()
                            this.showformData = false
                        }
                    })
                }
            })
        },
        queryList: getYDGUserTypes,
        unitTxt(val, convert) {
            let temp = this.unitType.filter(x => x.val == val);
            if (temp.length > 0) {
                if (val == 3 && convert) {
                    return "月";
                }
                return temp[0].txt
            }
        },
        changeStaut(id, status) {
            changeYDGUserTypeStatus({ id: id, status: status }).then(res => {
                if (res.d.data) {
                    this.$refs.customTab.getList();
                }
            })
        },
        CompanySelectOK(c) {
            this.formData.selectCompany = c;
        },
        GlobalConfigOpen() {
            qryGlobalConfig({}).then(res => {
                this.GlobalConfig = res.d.data
                this.GlobalConfig.internalUserMonthMoney = res.d.data.userTypeManagerTwo.monthMoney;
                this.GlobalConfig.internalUserusergroupId = res.d.data.userTypeManagerTwo.usergroupId;
                this.GlobalConfig.internalUserAgreementName = res.d.data.userTypeManagerTwo.agreementName;
                this.GlobalConfig.internalUserAgreementManager = res.d.data.userTypeManagerTwo.agreementManager;
                this.GlobalConfig.internalUserCompanyIds = res.d.data.userTypeManagerTwo.companyIds;

                this.GlobalConfig.ordinaryUserMonthMoney = res.d.data.userTypeManagerOne.monthMoney;
                this.GlobalConfig.ordinaryUserusergroupId = res.d.data.userTypeManagerOne.usergroupId;
                this.GlobalConfig.ordinaryUserAgreementName = res.d.data.userTypeManagerOne.agreementName;
                this.GlobalConfig.ordinaryUserAgreementManager = res.d.data.userTypeManagerOne.agreementManager;

                this.GlobalConfig.tenantUserMonthMoney = res.d.data.userTypeManagerThree.monthMoney;
                this.GlobalConfig.tenantUserusergroupId = res.d.data.userTypeManagerThree.usergroupId;
                this.GlobalConfig.tenantUserAgreementName = res.d.data.userTypeManagerThree.agreementName;
                this.GlobalConfig.tenantUserAgreementManager = res.d.data.userTypeManagerThree.agreementManager;
            })
        },
        saveGlobalConfig() {
            saveGlobalConfig(this.GlobalConfig).then(res => {
                if (res.m == 1 && res.d.data) {
                    this.showGlobalConfig = false;
                } else {
                    this.$message.error(res.d.msg)
                }
            })
        }
    }
};

</script>
<style scoped></style>
