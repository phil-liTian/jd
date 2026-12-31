//页面组件基类
function BasePageItem(pageItem, name) {
    this.Data = pageItem;
    this.name = name;

    //-----public functions
    this.hello = function () {
        console.log(this.name + ' hello');
    }

    this.handle = null;
    this.editPageItem = null;
    this.valid = null;
}

