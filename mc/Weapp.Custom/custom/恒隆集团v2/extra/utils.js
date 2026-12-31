var obj = {
  toThousands(num) {
    return (num || 0).toString().replace(/(\d)(?=(?:\d{3})+$)/g, '$1,');
  }
}
module.exports = {
  toThousands: obj.toThousands
}