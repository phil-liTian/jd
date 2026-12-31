//抽象基类，如果要放入master作为filter，请使用此对象的实现类

/**
 * 
 var classA=IMaster.create();
 classA.prototype={
    initialize:function(page){
      console.log(page);
    }
  };

 */

var IMaster = {
  create:function(){
    return function(){
      //这边统一去catch异常，开发的时候暂时不加，上线之后要加上 
      this.initialize.apply(this,arguments);
    }
  }
}
module.exports={
  create: IMaster.create
};