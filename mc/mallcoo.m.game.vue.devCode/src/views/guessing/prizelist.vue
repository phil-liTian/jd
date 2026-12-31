<template>
    <div class="main">
        <div class="top-tip">温馨提示：请留意通知信息，避免错过中奖信息</div>
        <div class="btn-list">
            <div :class="{'btn-active': clickStatus == 1}" @click="changeClickStatus(1)">未开奖</div>
            <div :class="{'btn-active': clickStatus == 2}"  @click="changeClickStatus(2)">已开奖</div>
        </div>

        <!-- 列表页面 -->
        <div v-if="list.length > 0">
            <list :obj='item' v-for="(item, index) in list" :type='2' :status='2' :isPrize='true' :key="index"/>
        </div>
        <div class="no-data" v-if="list.length == 0">暂无数据</div>
        <!-- 底部固底 -->
        <div class="fix-bottom">
            <div class="left unactive" @click="gotoPage" data-url='/guessinglist'>
                <div><span class="iconfont font40">&#xe632;</span></div>
                <div>活动列表</div>
            </div>
            <div class="right active"><span class="iconfont font40">&#xe605;</span>竞猜记录</div>
        </div>

        <div class="prize-main" @click="gotoMinApp(`/lipstickmachine/winninglist/index?LotteryType=20`, 2)"><img src="https://i1.mallcoo.cn/sp_mall/68x4qe35-af38-49b7-a042-59f0cfb252f6.png" alt=""></div>
        
    </div>
</template>

<script>
import scroll from '@/utils/scroll.js'
import list from '@/views/task/components/list'

const wx = require('weixin-js-sdk')

export default {
    data() {
        return {
            PageIndex: 1,
            clickStatus: 1,
            list: []
        }
    },
    computed: {
      
    },
    components: {
        // mcRule,
        list
    },

    created() {
        document.documentElement.scrollTop = document.body.scrollTop = 0
        this.routeObj = this.$route.query
        this.list = []
        this.isAll = false
        this.a = 0
        this.getList()
    },
    mounted() {
        window.onscroll = null
        scroll.apply(this)
        document.title = '竞猜纪录'
    },
    destroyed() {
        window.onscroll = null
    },

    methods: {
        changeClickStatus(index) {
            this.clickStatus = index
            this.PageIndex = 1
            this.list = []
            this.isAll = false
            this.getList()
        },
        getList() {
            if(this.isAll) return;
            this.loading = this.$loading()
            let data = {
                MallID: this.routeObj.mallId,
                LotteryType: 20,
                PageIndex: this.PageIndex,
                PageSize: 10,
                ChoiseType: this.clickStatus
            }

            this.$http({
                url: '/api/fun/Lottery/V1/Guess/GetJoinLotteryList',
                data
            }).then(res => {
                // this.loading && this.loading.hideLoading()
                this.loadingClose()
                if(res.d) {
                    if(res.d.length < 10) {
                        this.isAll = true
                    }
                    this.list = [...this.list, ...res.d]
                }
            }).catch(() => {
                // this.loading && this.loading.hideLoading()
                this.loadingClose()
            })
        },
        gotoPage(e) {
            this.$router.replace({
                path: e.currentTarget.dataset.url,
                query: this.$route.query
            })
        },
        loadingClose() {
            document.querySelector('.alert') && document.querySelector('.alert').remove()
        },
        onReachBottom() {
            this.PageIndex++
            this.getList()
            console.log('触底')
        }
    }
}
</script>

<style lang='scss' scoped>
@import '@/assets/scss/task';
@import '@/assets/scss/index';
.main{
    padding-bottom: calc(1.15rem + env(safe-area-inset-bottom));
    padding-bottom: calc(1.15em + constant(safe-area-inset-bottom));
}
.prize-main{
    position: fixed;
    right: 0;
    top: .84rem;
    width: .48rem;
    img{
        width: 100%;
    }
}
</style>