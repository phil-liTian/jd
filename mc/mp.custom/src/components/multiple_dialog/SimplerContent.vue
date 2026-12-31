<template>
    <div>
        <div class="header">
            <el-checkbox v-model="checkedAll" class="checkedAll" @change="CheckAll">{{ title }}</el-checkbox>
        </div>

        <el-checkbox-group v-model="selectData" @change="selectDataChange">
            <el-tooltip class="item" v-for="subitem in source" :key="subitem[kv.key]" effect="dark"
                :content="subitem[kv.value]" placement="top-start">
                <el-checkbox-button :label="subitem" :key="subitem[kv.key]" class="el-checkbox-button">
                    {{ subitem[kv.value] }}
                </el-checkbox-button>
            </el-tooltip>
        </el-checkbox-group>
    </div>
</template>
<script>
export default {
    data() {
        return {
            checkedAll: false,
            selectData: []
        };
    },
    props: {
        CheckSelectData: {
            type: Array,
            required: true
        },
        source: {
            type: Array,
            required: true
        },
        kv: {
            type: Object,
            required: true
        },
        title: {
            type: String,
            default: () => {
                return "全选";
            }
        },
        datagk: {
            type: Number,
        }
    },
    methods: {
        CheckAll(v1) {
            if (v1) {
                this.source.forEach(k => {
                    if (this.selectData.findIndex(x => x[this.kv.key] == k[this.kv.key]) < 0) {
                        this.selectData.push(k)
                    }
                })
            } else {
                this.selectData = []
            }
            this.selectDataChange(this.selectData)
        },
        selectDataChange(v1, checkEMIT) {
            let checkall = true;
            this.source.forEach(k => {
                if (v1.findIndex(x => x[this.kv.key] == k[this.kv.key]) < 0) {
                    checkall = false
                }

            })
            this.checkedAll = checkall
            if (checkEMIT === true || checkEMIT === undefined) {
                this.$emit("selectDataChange", v1, this.datagk)
            }
        },
        clear() {
            this.selectData = []
        },
        updateVal() {
            this.selectData = []
            this.selectData.push(...this.CheckSelectData)
            this.selectDataChange(this.selectData, false)
        }
    },
    mounted: function () {
        this.updateVal()
    },
    watch: {
        CheckSelectData: function () {
            this.updateVal()
        }
    }
}
</script>

<style scoped>
.el-checkbox-button {
    margin: 20px 0 0 20px;
}


.el-checkbox-button.is-checked /deep/ .el-checkbox-button__inner {
    color: #FFF;
    background-color: #409EFF;
    border-color: #409EFF;
    box-shadow: 0px 0 0 0 #8cc5ff;
}

.el-checkbox-button /deep/ .el-checkbox-button__inner {
    overflow: hidden;
    white-space: nowrap;
    text-overflow: ellipsis;
    width: 110px;
    display: inline-block;
    border: 1px solid #dcdfe6;
}

/* .el-checkbox-button /deep/ .el-checkbox-button__inner {
    overflow: hidden;
    white-space: nowrap;
    text-overflow: ellipsis;
    width: 110px;
    display: inline-block;
    border: 1px solid #dcdfe6;
} */

.checkedAll {
    margin-left: 2%;
    margin-top: 30px;
}
</style>
  