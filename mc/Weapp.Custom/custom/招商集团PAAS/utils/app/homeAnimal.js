const homeAnimal = {
  execute:(page)=>{
    const dom = page.selectComponent('#animalHome')
    if(dom){
      dom.computedAnimal()
    }
  },
}
module.exports = homeAnimal