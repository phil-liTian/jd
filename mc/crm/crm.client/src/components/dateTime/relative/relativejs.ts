const relativeJS = {
  getDateTimeValue({ item, dateTimeType }) {
    if (!item || !item.type || item.value === undefined) {
      return null
    }
    let targetDate

    switch (item.type) {
      case 'day':
        targetDate = {
          unit: 'day',
          unitValue: item.value
        }
        break
      case 'week':
        targetDate = {
          unit: 'week',
          unitValue: item.value
        }
        break
      case 'month':
        targetDate = {
          unit: 'month',
          unitValue: item.value
        }
        break
      case 'year':
        targetDate = {
          unit: 'year',
          unitValue: item.value
        }
        break
      default:
        return null
    }

    return targetDate
  }
}

export default relativeJS
