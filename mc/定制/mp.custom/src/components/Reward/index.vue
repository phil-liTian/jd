<template>
    <el-popover placement="top-start" width="400" trigger="hover"
        :content="`${selectReward ? selectReward.rewardDescription : '请选择奖励'}`">
        <el-select :disabled="$attrs.disabled" @change="RewardChange" slot="reference" :style="{width:$attrs.width}" value-key="id" v-model="selectReward"
            filterable clearable placeholder="请选择奖励">
            <el-option v-for="item in RewardBRList" :key="item.id" :label="item.configName" :value="item">
            </el-option>
        </el-select>
    </el-popover>

</template>
<script>
import { searchRewardBRList } from "@/api/reward";
import { mapGetters } from "vuex";
export default {
    data() {
        return {
            RewardBRList: [],
            selectReward: null
        };
    },
    watch: {
        value: function (val) {
            if (!this.selectReward) {
                this.selectReward = this.RewardBRList.find(x => x.id == val)
            }
        }
    },
    mounted() {
        console.info()
    },
    async created() {
        searchRewardBRList({}).then(res => {
            if (res.m === 1 && res.d.bizCode == 1) {
                this.RewardBRList = res.d.data
                if (this.value) {
                    this.selectReward = this.RewardBRList.find(x => x.id == this.value)
                }
            } else {
                this.$message.error(res.e || res.d.msg)
            }
        })
    },

    computed: {
        ...mapGetters(["mallId"]),
    },
    methods: {
        RewardChange(v1) {
            this.$emit("input", v1.id);
        }
    },
    props: {
        value: {
            require: true
        }
    }
};
</script>