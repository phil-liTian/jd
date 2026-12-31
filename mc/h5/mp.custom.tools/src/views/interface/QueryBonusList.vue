<template>
    <customLayout>
        <el-form class="form" ref="form" :model="form" label-width="200px" size="large">
            <el-row>
                <el-col :span="10">
                    <el-form-item label="商场" prop="MallID"
                        :rules="{ required: true, message: '请选择商场', trigger: 'blur' }">
                        <el-select style="width: 100%" v-model="form.MallID" placeholder="请选择" clearable filterable>
                            <el-option v-for="item in mallList" :key="item.MallID"
                                :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID">
                            </el-option>
                        </el-select>
                    </el-form-item>
                </el-col>
                <el-col :span="10">
                    <el-form-item label="查询类型" prop="QueryType"
                        :rules="{ required: true, message: '请输入接口名称', trigger: 'blur' }">
                        <el-select style="width: 100%" v-model="form.QueryType" placeholder="请选择" clearable filterable>
                            <el-option label="手机号" :value="0"></el-option>
                            <el-option label="会员卡号" :value="1"></el-option>
                        </el-select>
                    </el-form-item>
                </el-col>
            </el-row>
            <el-row>
                <el-col :span="10">
                    <el-form-item label="查询信息" prop="ValueArgs">
                        <el-input v-model="form.Query" clearable></el-input>
                    </el-form-item>
                </el-col>
                <el-col :span="10">
                    <el-form-item label="明细类型" prop="ValueArgs">
                        <el-select style="width: 100%" v-model="form.BonusListType" placeholder="请选择" clearable
                            filterable>
                            <el-option label="积分" :value="0"></el-option>
                            <el-option label="消费" :value="1"></el-option>
                        </el-select>
                    </el-form-item>
                </el-col>
            </el-row>
            <el-row>
                <el-col :span="10">
                    <el-form-item label="开始时间" prop="ValueArgs">
                        <el-date-picker style="width:100%" v-model="form.StartTime" type="date" placeholder="选择日期">
                        </el-date-picker>
                    </el-form-item>
                </el-col>
                <el-col :span="10">
                    <el-form-item label="结束时间" prop="ValueArgs">
                        <el-date-picker style="width:100%" v-model="form.EndTime" type="date" placeholder="选择日期">
                        </el-date-picker>
                    </el-form-item>
                </el-col>
            </el-row>
            <el-row>
                <el-col :span="10">
                    <el-form-item label="分页大小" prop="ValueArgs">
                        <el-input v-model="form.PageSize" clearable></el-input>
                    </el-form-item>
                </el-col> <el-col :span="10">
                    <el-form-item label="页码" prop="ValueArgs">
                        <el-input v-model="form.PageIndex" clearable></el-input>
                    </el-form-item>
                </el-col>
            </el-row>
            <el-form-item>
                <el-button type="primary" @click="onSubmit">调用</el-button>
            </el-form-item>
            <el-row>
                <el-col :span="18">
                    <el-form-item label-width="5px" label="" prop="ValueArgs">
                        <div class="code">
                            <codeFormatter v-show="response.d.Code == 1" :code="response.d.Json">
                            </codeFormatter>
                            <div style="color: red;">{{ response.d.Message }}</div>
                        </div>
                    </el-form-item>
                </el-col>
            </el-row>
        </el-form>
    </customLayout>
</template>

<script>

import { QueryBonusList } from "@/api/interface"
import { GetMallList } from "@/api/customtools";
import customLayout from "@/components/customLayout";
import CustomCode from "@/components/code";
import codeFormatter from "@/components/code/codeFormatter";

export default {
    components: {
        customLayout,
        CustomCode,
        codeFormatter
    },
    data() {
        return {
            codeKey: '',
            html: "",
            form: {
                MallID: null,
                Query: null,
                QueryType: 1,
                BonusListType: 0,
                PageSize: 10,
                PageIndex: 1
            },
            mallList: [],
            response: {
                "m": 1,
                "d": {
                    "Message": null,
                    "Code": 0,
                    "Json": ""
                },
                "e": ""
            },
            fieldDescription: {
                "MemberInfo": 'MemberInfo,会员',
                'MemberInfo.CardNo': 'String,会员卡卡号',
                'MemberInfo.DisplayCardNo': 'String,用于显示的会员卡号',
                'MemberInfo.VipGrade': 'String,会员卡等级',
                'MemberInfo.VipGradeName': 'String,会员卡等级名称',
                'MemberInfo.UserName': 'String,姓名',
                'MemberInfo.IDCard': 'String,证件号码',
                'MemberInfo.Mobile': 'String,手机号',
                'MemberInfo.ApplyTime': 'DateTime,开卡时间',
                'MemberInfo.Gender': 'String,性别(1男2女性)',
                'MemberInfo.Birthday': 'DateTime,生日',
                'MemberInfo.Email': 'String,邮箱',
                'MemberInfo.Addresse': 'String,居住地址',
                'MemberInfo.Bonus': 'Double,拥有积分',
                'MemberInfo.CarNo': 'String,车牌号',
                'MemberInfo.Password': 'String,CRM会员卡密码',
                'MemberInfo.IsEnable': 'bool,状态(启用/禁用)',
                'MemberInfo.Other': 'String,自定义字段',
                "Details": 'Details,积分明细',
                'Details.Type': 'String,积分类型名称(调整原因)',
                'Details.ShopName': 'String,店铺名称',
                'Details.Amount': 'Double,金额',
                'Details.ProductName': 'String,产品名称',
                'Details.TransactionTime': 'DateTime,交易时间',
                'Details.TransactionNo': 'String,交易流水号',
                'Details.Bonus': 'Double,兑换消耗积分',
                'Details.Other': 'String,其他信息',
                "Count": 'Int,记录数量',
                "Bonus": 'Double,总积分'
            }
        };
    },
    mounted() {
        GetMallList({}).then(response => {
            if (response.m == 1) {
                this.mallList = response.d;
            }
        });
    },
    methods: {
        onSubmit() {
            this.$refs["form"].validate(valid => {
                if (valid) {
                    QueryBonusList(this.form).then(res => {
                        let j = JSON.parse(res.d.Json)
                        res.d.Json = this.formatJson(j, 0, this.fieldDescription)
                        this.response = res
                    })

                }
            });
        },
        formatJson(data, indent = 0, comments = {}, path = '') {
            const indentStr = ' '.repeat(indent * 4);
            let formattedJson = '';

            if (Array.isArray(data)) {
                formattedJson += '[\n';
                data.forEach((item, index) => {
                    const newPath = path ? `${path}` : `[${index}]`;
                    formattedJson += indentStr + '    ' + this.formatJson(item, indent + 1, comments, newPath) + (index < data.length - 1 ? ',' : '') + '\n';
                });
                formattedJson += indentStr + ']';
            } else if (typeof data === 'object' && data !== null) {
                formattedJson += '{\n';
                const keys = Object.keys(data);
                keys.forEach((key, index) => {
                    const newPath = path ? `${path}.${key}` : key;
                    const comment = comments[newPath] ? ` // ${comments[newPath]}` : '';
                    formattedJson += indentStr + '    "' + key + '": ' + this.formatJson(data[key], indent + 1, comments, newPath) + (index < keys.length - 1 ? ',' : '') + comment + '\n';
                });
                formattedJson += indentStr + '}';
            } else {
                formattedJson += JSON.stringify(data);
            }
            return formattedJson;
        }
    },
    watch: {
    }
};
</script>

<style>
.form {
    margin-top: 10px;
}

.action {
    margin-top: 3px;
}

.action i {
    font-size: 25px;
    margin-bottom: 15px;
    color: #606266;
    transition: color .15s linear;
}

.code {
    margin-left: 10%;
    max-height: 700px;
    overflow-y: scroll;
}

.table {
    width: 100%;
    border-collapse: collapse;
    /* 合并边框 */
}

/* 设置表头样式 */
.table th {
    background-color: #f2f2f2;
    color: black;
    text-align: left;
    border: 1px solid #ddd;
}

/* 设置表格单元格样式 */
.table td {
    border: 1px solid #ddd;
}

/* 奇数行的背景色 */
.table tr:nth-child(odd) {
    background-color: #f9f9f9;
}

/* 偶数行的背景色 */
.table tr:nth-child(even) {
    background-color: #ffffff;
}

/* 鼠标悬停时的背景色 */
.table tr:hover {
    background-color: #f1f1f1;
}

.table tr td code {
    padding: 2px 4px;
    font-size: 90%;
    color: #c7254e;
    white-space: nowrap;
    background-color: #f9f2f4;
}

.el-form-item__content {
    line-height: 29px;
}
</style>