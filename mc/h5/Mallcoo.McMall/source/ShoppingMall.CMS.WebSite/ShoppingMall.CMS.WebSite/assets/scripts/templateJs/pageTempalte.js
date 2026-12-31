var pageUtil = {
    data() {
        return {
            pageIndex: 1,
            pageSize: 10,
            pageCount: 0,
            total: 0,
            lastIndex: 0,
            firstIndex: 0,
        }
    },
    template: "#pager",
    props: ['pindex', 'psize', 'ptotal'],
    created() {
        this.calculate();
    },
    watch: {
        "ptotal": {
            deep: true, //深度监听设置为 true
            handler: function (newV, oldV) {
                this.calculate();
            }
        },
        'pindex': function (oldVal, newVal) {
            if (oldVal != newVal) {
                this.calculate();
            }
        }


    },
    methods: {
        getPageList(index) {
            this.pageIndex = index;
            this.pageCount = 1;
            this.$parent.getList(index)
        },
        calculate() {
            this.pageIndex = this.pindex;
            this.pageSize = this.psize;
            this.total = this.ptotal;
            this.pageCount = parseInt(this.ptotal / this.pageSize);
            if (this.pageCount == 0) {
                this.pageCount = 1;
            }
            if (this.pageCount * this.pageSize < this.ptotal) this.pageCount++;
            if (this.pageIndex < 1) { this.pageIndex = 1; }
            else if (this.pageIndex > this.pageCount) { this.pageIndex = this.pageCount; }
            this.firstIndex = this.pageIndex - 5;
            this.lastIndex = this.pageIndex + 5;
            if (this.firstIndex < 1) { this.firstIndex = 1; }
            if (this.pageIndex < 7) { this.lastIndex = 10; }
            if (this.lastIndex > this.pageCount) { this.lastIndex = this.pageCount; }
        }
    }
}