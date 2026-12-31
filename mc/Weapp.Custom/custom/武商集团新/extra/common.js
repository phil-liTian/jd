function dateFormat(timestamp = null, formats = 'Y-m-d') {
  var zero = function(value) {
    if (value < 10) {
      return '0' + value
    }
    return value
  }

  var myDate = timestamp ? new Date(timestamp) : new Date()

  var year = myDate.getFullYear()
  var month = zero(myDate.getMonth() + 1)
  var day = zero(myDate.getDate())

  var hour = zero(myDate.getHours())
  var minite = zero(myDate.getMinutes())
  var second = zero(myDate.getSeconds())

  return formats.replace(/Y|m|d|H|i|s/gi, function(matches) {
    return {
      Y: year,
      m: month,
      d: day,
      H: hour,
      i: minite,
      s: second,
    }[matches]
  })
}
function thousandSeparator(num) {
  return (
    num &&
    (num.toString().indexOf('.') !== -1
      ? num.toString().replace(/(\d)(?=(\d{3})+\.)/g, function($1, $2) {
          return $2 + ','
        })
      : num.toString().replace(/(\d)(?=(\d{3})+\b)/g, function($1, $2) {
          return $2 + ','
        }))
  )
}
module.exports = {
  dateFormat,
  thousandSeparator,
}
